using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using Alternet.UI.Integration.IntelliSense;
using Alternet.UI.Integration.IntelliSense.EventBinding;
using Alternet.UI.Integration.VisualStudio.Utils;
using Microsoft.VisualStudio;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.OLE.Interop;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.TextManager.Interop;
using IServiceProvider = System.IServiceProvider;

namespace Alternet.UI.Integration.VisualStudio.IntelliSense
{
    /// <summary>
    /// Handles key presses for the Alternet UI XAML intellisense completion.
    /// </summary>
    /// <remarks>
    /// Adds a command handler to text views and listens for keypresses which should cause a
    /// completion to be opened or comitted.
    /// 
    /// Yes, this is horrible, but it's apparently the official way to do this. Eurgh.
    /// </remarks>
    internal class XamlCompletionCommandHandler : IOleCommandTarget
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ICompletionBroker _completionBroker;
        private readonly IOleCommandTarget _nextCommandHandler;
        private readonly ITextView _textView;
        private ICompletionSession _session;

        public XamlCompletionCommandHandler(
            IServiceProvider serviceProvider,
            ICompletionBroker completionBroker,
            ITextView textView,
            IVsTextView textViewAdapter)
        {
            _serviceProvider = serviceProvider;
            _completionBroker = completionBroker;
            _textView = textView;

            documentOperations = new DocumentOperations(serviceProvider);

            // Add ourselves as a command to the text view.
            textViewAdapter.AddCommandFilter(this, out _nextCommandHandler);
        }

        public int QueryStatus(ref Guid pguidCmdGroup, uint cCmds, OLECMD[] prgCmds, IntPtr pCmdText)
        {
            ThreadHelper.ThrowIfNotOnUIThread();

            return _nextCommandHandler.QueryStatus(ref pguidCmdGroup, cCmds, prgCmds, pCmdText);
        }

        public static bool SkipCompletion = false;

        public int Exec(ref Guid pguidCmdGroup, uint nCmdID, uint nCmdexecopt, IntPtr pvaIn, IntPtr pvaOut)
        {
            ThreadHelper.ThrowIfNotOnUIThread();

            if (nCmdID == (uint)VSConstants.VSStd2KCmdID.TAB)
            {
                return _nextCommandHandler.Exec(
                        ref pguidCmdGroup,
                        nCmdID,
                        nCmdexecopt,
                        pvaIn,
                        pvaOut);
            }

            // If we're in an automation function, move to the next command.
            if (VsShellUtilities.IsInAutomationFunction(_serviceProvider))
            {
                return _nextCommandHandler.Exec(ref pguidCmdGroup, nCmdID, nCmdexecopt, pvaIn, pvaOut);
            }

            if (TryGetChar(ref pguidCmdGroup, nCmdID, pvaIn, out var c))
            {
                if (HandleSessionCompletion(c))
                {
                    return VSConstants.S_OK;
                }

                // HACK: in some cases on VS2019 double code completion list are displayed. See https://github.com/AvaloniaUI/AvaloniaVS/issues/85.
                int result;
                SkipCompletion = true;
                try
                {
                    result = _nextCommandHandler.Exec(ref pguidCmdGroup, nCmdID, nCmdexecopt, pvaIn, pvaOut);
                }
                finally
                {
                    SkipCompletion = false;
                }                

                if (HandleSessionStart(c))
                {
                    return VSConstants.S_OK;
                }

                if (HandleSessionUpdate(c))
                {
                    return VSConstants.S_OK;
                }

                return result;
            }

            return _nextCommandHandler.Exec(ref pguidCmdGroup, nCmdID, nCmdexecopt, pvaIn, pvaOut);
        }

        private bool HandleSessionStart(char c)
        {
            // If the pressed key is a key that can start a completion session.
            if (char.IsLetterOrDigit(c) ||
                c == '\a' || c == '<' || c == '.' || c == ' ' || c == ':' || c == '{')
            {
                if (_session == null || _session.IsDismissed)
                {
                    if (TriggerCompletion() && c != '<' && c != '.' && c != ' ')
                    {
                        _session?.Filter();
                    }

                    return true;
                }
                else
                {
                    _session.Filter();
                }
            }

            return false;
        }

        private bool HandleSessionUpdate(char c)
        {
            // Update the filter if there is a deletion.
            if (c == '\b')
            {
                if (_session != null && !_session.IsDismissed)
                {
                    _session.Filter();
                }

                return true;
            }

            return false;
        }

        private bool HandleSessionCompletion(char c)
        {
            // If the pressed key is a key that can commit a completion session.
            if (char.IsWhiteSpace(c) ||
                (char.IsPunctuation(c) && c != ':' && c != '/') ||
                c == '\n' || c == '\r' || c == '=' )
            {
                // And commit or dismiss the completion session depending its state.
                if (_session != null && !_session.IsDismissed)
                {
                    if (_session.SelectedCompletionSet.SelectionStatus.IsSelected)
                    {
                        var selected = _session.SelectedCompletionSet.SelectionStatus.Completion as XamlCompletion;

                        // If the spacebar is used to complete then it should be entered into the
                        // buffer, all other chars should be swallowed.
                        var skip = c != ' ';

                        _session.Commit();

                        if (selected?.CursorOffset > 0)
                        {
                            // Offset the cursor if necessary e.g. to place it within the quotation
                            // marks of an attribute.
                            var cursorPos = _textView.Caret.Position.BufferPosition;
                            var newCursorPos = cursorPos - selected.CursorOffset;
                            _textView.Caret.MoveTo(newCursorPos);
                        }

                        // If the inserted text is an XML attribute or attached property then pop up a new completion
                        // session to show the valid values for the attribute.
                        if (selected.InsertionText.EndsWith("=\"\"") || selected.InsertionText.EndsWith("."))
                        {
                            TriggerCompletion();
                        }

                        return skip;
                    }
                    else
                    {
                        _session.Dismiss();
                    }
                }
            }

            return false;
        }

        private bool TriggerCompletion()
        {
            // The caret must be in a non-projection location.
            var caretPoint = _textView.Caret.Position.Point.GetPoint(
                x => (!x.ContentType.IsOfType("projection")),
                PositionAffinity.Predecessor);

            if (!caretPoint.HasValue)
            {
                return false;
            }

            _session = _completionBroker.CreateCompletionSession(
                _textView,
                caretPoint?.Snapshot.CreateTrackingPoint(caretPoint.Value.Position, PointTrackingMode.Positive),
                true);

            // Subscribe to the Dismissed event on the session.
            _session.Dismissed += SessionDismissed;
            _session.Committed += Session_Committed;
            _session.Start();

            return true;
        }

        DocumentOperations documentOperations;

        PropertyInfo filterBufferTextPropertyInfo = typeof(Microsoft.VisualStudio.Language.Intellisense.CompletionSet).GetProperty(
            "FilterBufferText",
            BindingFlags.Instance | BindingFlags.NonPublic);

        private void Session_Committed(object sender, EventArgs e)
        {
            ThreadHelper.ThrowIfNotOnUIThread();

            var filterBufferText = (string)filterBufferTextPropertyInfo.GetValue(_session.SelectedCompletionSet);
            var completion = _session.SelectedCompletionSet.Completions.FirstOrDefault(x => x.InsertionText == filterBufferText);
            if (completion != null && completion.Properties.ContainsProperty(CompletionEngine.PropertyKeys.CreateNewEventHandler))
            {
                var uixmlPath = TextBufferHelper.GetTextBufferFilePath(_session.TextView.TextBuffer);
                var codeBehindPath = CodeBehindFileLocator.TryFindCodeBehindFile(uixmlPath);
                if (codeBehindPath == null)
                    return;

                var uixmlDocument = documentOperations.GetActiveDocument();

                documentOperations.OpenFile(codeBehindPath);

                var codeBehindDocument = documentOperations.GetTextDocumentFromDocument(documentOperations.GetActiveDocument());

                var codeBehindText = documentOperations.GetDocumentText(codeBehindDocument);

                var eventBinder = EventBinderProvider.GetEventBinder(LanguageDetector.DetectLanguageFromFileName(codeBehindPath));
                var @event = (MetadataEvent)completion.Properties[CompletionEngine.PropertyKeys.Event];
                
                var insertion = eventBinder.TryAddEventHandler(codeBehindText, @event, completion.InsertionText);
                if (insertion != null)
                {
                    var editPoint = codeBehindDocument.StartPoint.CreateEditPoint();
                    editPoint.MoveToLineAndOffset(insertion.Line + 1, 1);
                    editPoint.Insert(insertion.Text);
                }

                uixmlDocument.Activate();
            }
        }

        private void SessionDismissed(object sender, EventArgs e)
        {
            _session.Dismissed -= SessionDismissed;
            _session.Committed -= Session_Committed;
            _session = null;
        }

        private static bool TryGetChar(ref Guid pguidCmdGroup, uint nCmdID, IntPtr pvaIn, out char c)
        {
            c = '\0';

            if (pguidCmdGroup == VSConstants.VSStd2K)
            {
                switch ((VSConstants.VSStd2KCmdID)nCmdID)
                {
                    case VSConstants.VSStd2KCmdID.TYPECHAR:
                        c = (char)(ushort)Marshal.GetObjectForNativeVariant(pvaIn);
                        break;
                    case VSConstants.VSStd2KCmdID.RETURN:
                        c = '\n';
                        break;
                    case VSConstants.VSStd2KCmdID.TAB:
                        c = '\t';
                        break;
                    case VSConstants.VSStd2KCmdID.BACKSPACE:
                    case VSConstants.VSStd2KCmdID.DELETE:
                        c = '\b';
                        break;
                    // Translate Ctrl+Space into a '\a'.
                    case VSConstants.VSStd2KCmdID.COMPLETEWORD:
                        c = ' ';
                        break;
                }
            }

            return c != '\0';
        }
    }
}
