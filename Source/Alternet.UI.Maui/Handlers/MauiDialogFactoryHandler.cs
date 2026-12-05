using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Alternet.Drawing;
using Alternet.UI.Localization;

using Microsoft.Maui.Dispatching;

namespace Alternet.UI
{
    /// <summary>
    /// Represents a factory handler which provides methods to create and manage dialogs.
    /// This class is used in the <see cref="DialogFactory"/> class to create and manage dialogs.
    /// </summary>
    public partial class MauiDialogFactoryHandler : DisposableObject, IDialogFactoryHandler
    {
        /// <inheritdoc/>
        public virtual bool DisplayActionSheetAsync(
            string? title,
            string? cancel,
            string? destruction,
            Action<string> onClose,
            params string[] buttons)
        {
            var page = MauiUtils.GetFirstWindowPage();
            if (page is null)
            {
                return false;
            }

            page.Dispatcher.DispatchAsync(Fn);

            Task<string> Fn()
            {
                var task = page.DisplayActionSheetAsync(
                    title,
                    cancel,
                    destruction,
                    buttons);

                task.ContinueWith((s) =>
                {
                    var myResult = s.Result;
                    onClose(myResult);
                });

                return task;
            }

            return true;
        }

        /// <inheritdoc/>
        public virtual IColorDialogHandler CreateColorDialogHandler(ColorDialog dialog)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public virtual IFontDialogHandler CreateFontDialogHandler(FontDialog dialog)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public virtual IOpenFileDialogHandler CreateOpenFileDialogHandler(OpenFileDialog dialog)
        {
            return new BaseOpenFileDialogHandler();
        }

        /// <inheritdoc/>
        public virtual ISaveFileDialogHandler CreateSaveFileDialogHandler(SaveFileDialog dialog)
        {
            return new BaseSaveFileDialogHandler();
        }

        /// <inheritdoc/>
        public virtual ISelectDirectoryDialogHandler CreateSelectDirectoryDialogHandler(
            SelectDirectoryDialog dialog)
        {
            return new BaseSelectDirectoryDialogHandler();
        }

        /// <inheritdoc/>
        public virtual void GetNumberFromUserAsync(LongFromUserParams prm)
        {
        }

        /// <inheritdoc/>
        public virtual void GetTextFromUserAsync(TextFromUserParams prm)
        {
            var page = MauiApplicationHandler.GetParentPage(prm.Parent);
            if (page is null)
            {
                prm.RaiseActions(null);
                return;
            }

            page.Dispatcher.DispatchAsync(Fn);

            Task<string> Fn()
            {
                var task = page.DisplayPromptAsync(
                                    prm.SafeTitle,
                                    prm.Message,
                                    prm.SafeAcceptButtonText,
                                    prm.SafeCancelButtonText,
                                    placeholder: null,
                                    prm.MaxLength,
                                    Microsoft.Maui.Keyboard.Default,
                                    initialValue: prm.SafeDefaultValueAsString);

                task.ContinueWith((s) =>
                {
                    var myResult = s.Result;
                    prm.RaiseActions(myResult);
                });

                return task;
            }
        }

        /// <inheritdoc/>
        public virtual void ShowMessageBox(MessageBoxInfo info)
        {
            var page = MauiUtils.GetFirstWindowPage() ?? throw new Exception("Page of the main window is null");

            var strings = CommonStrings.Default;
            var caption = info.Caption ?? string.Empty;
            var text = info.Text?.ToString() ?? string.Empty;

            switch (info.Buttons)
            {
                case MessageBoxButtons.OK:
                    var t = page.DisplayAlertAsync(caption, text, strings.ButtonOk)
                    .ContinueWith((t) =>
                    {
                        Alternet.UI.App.Invoke(() =>
                        {
                            info.Result = DialogResult.OK;
                            info.OnClose?.Invoke(info);
                        });
                    });
                    return;
                case MessageBoxButtons.OKCancel:
                    ShowWithTwoButtons(
                        strings.ButtonOk,
                        strings.ButtonCancel,
                        DialogResult.OK,
                        DialogResult.Cancel);
                    return;
                case MessageBoxButtons.YesNo:
                    ShowWithTwoButtons(
                        strings.ButtonYes,
                        strings.ButtonNo,
                        DialogResult.Yes,
                        DialogResult.No);
                    return;
                case MessageBoxButtons.RetryCancel:
                    ShowWithTwoButtons(
                        strings.ButtonRetry,
                        strings.ButtonCancel,
                        DialogResult.Retry,
                        DialogResult.Cancel);
                    return;
                case MessageBoxButtons.AbortRetryIgnore:
                    ShowWithThreeButtons(
                        strings.ButtonAbort,
                        strings.ButtonRetry,
                        strings.ButtonIgnore,
                        DialogResult.Abort,
                        DialogResult.Retry,
                        DialogResult.Ignore);
                    return;
                case MessageBoxButtons.YesNoCancel:
                    ShowWithThreeButtons(
                        strings.ButtonYes,
                        strings.ButtonNo,
                        strings.ButtonCancel,
                        DialogResult.Yes,
                        DialogResult.No,
                        DialogResult.Cancel);
                    return;
                default:
                    break;
            }

            void ShowWithThreeButtons(
                string button1,
                string button2,
                string button3,
                DialogResult result1,
                DialogResult result2,
                DialogResult result3)
            {
                page.DisplayActionSheetAsync(text, null, null, button1, button2, button3)
                .ContinueWith((t) =>
                {
                    var result = t.Result;

                    Alternet.UI.App.Invoke(() =>
                    {
                        if(result == button1)
                            info.Result = result1;
                        else if (result == button2)
                            info.Result = result2;
                        else if (result == button3)
                            info.Result = result3;
                        else
                            info.Result = DialogResult.None;

                        info.OnClose?.Invoke(info);
                    });
                });
            }

            void ShowWithTwoButtons(string button1, string button2, DialogResult result1, DialogResult result2)
            {
                page.DisplayAlertAsync(caption, text, button1, button2)
                .ContinueWith((t) =>
                {
                    bool result = t.Result;

                    Alternet.UI.App.Invoke(() =>
                    {
                        info.Result = result ? result1 : result2;
                        info.OnClose?.Invoke(info);
                    });
                });
            }

            throw new NotImplementedException();
        }
    }
}