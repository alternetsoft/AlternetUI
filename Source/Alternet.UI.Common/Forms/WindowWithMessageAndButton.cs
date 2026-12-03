using System;

using Alternet.UI.Localization;

namespace Alternet.UI
{
    /// <summary>
    /// Represents a dialog window that displays multi-line message.
    /// </summary>
    /// <remarks>This window provides an appropriate control for displaying multi-line message
    /// and a "Close" button for dismissing the dialog. It is designed to be modal,
    /// centered relative to its owner, and configured
    /// with predefined settings such as size, padding, and top-most behavior.</remarks>
    public partial class WindowWithMessageAndButton : DialogWindow
    {
        private readonly XTreeView detailsView = new()
        {
            SelectionMode = TreeViewSelectionMode.None,
            HasBorder = false,
        };

        private readonly XButton copyButton = new()
        {
            Text = CommonStrings.Default.ButtonCopy,
            HorizontalAlignment = UI.HorizontalAlignment.Left,
            Margin = new Thickness(0, 10, 0, 0),
        };

        private readonly XButton closeButton = new()
        {
            Text = CommonStrings.Default.ButtonClose,
            HorizontalAlignment = UI.HorizontalAlignment.Right,
            Margin = new Thickness(0, 10, 0, 0),
            IsCancel = true,
            IsDefault = true,
        };

        /// <summary>
        /// Initializes a new instance of the <see cref="WindowWithMessageAndButton"/> class.
        /// </summary>
        public WindowWithMessageAndButton(string title, string details, DialogFlags flags = DialogFlags.None)
        {
            InitializeControls(title, details, flags);
        }

        /// <summary>
        /// Enumerates flags that can be used to customize the behavior of
        /// the <see cref="WindowWithMessageAndButton"/> dialog window.
        /// </summary>
        [Flags]
        public enum DialogFlags
        {
            /// <summary>
            /// Represents a value indicating that no specific option is selected.
            /// </summary>
            None = 0,

            /// <summary>
            /// Specifies that the text may contain new line characters.
            /// </summary>
            NewLineChars = 1,

            /// <summary>
            /// Specifies that the text can contain HTML bold tags.
            /// </summary>
            BoldTags = 2,
        }

        /// <summary>
        /// Gets the control that displays the message.
        /// </summary>
        public XTreeView MessageView => detailsView;

        /// <summary>
        /// Gets the button used to initiate a copy to clipboard operation.
        /// </summary>
        public XButton CopyButton => copyButton;

        /// <summary>
        /// Gets the button that closes the dialog.
        /// </summary>
        public XButton CloseButton => closeButton;

        /// <summary>
        /// Displays a dialog window with the specified title and details.
        /// If you need to show a non-modal window, use
        /// <see cref="ShowWindow(string, string, Action{WindowWithMessageAndButton}?, DialogFlags)"/> instead.
        /// </summary>
        /// <remarks>This method creates a dialog window and displays it asynchronously.
        /// The dialog is disposed of automatically after it is closed.
        /// Ensure that both <paramref name="title"/> and <paramref name="details"/>
        /// are valid strings to avoid unexpected behavior.</remarks>
        /// <param name="title">The title of the dialog window. Cannot be null or empty.</param>
        /// <param name="details">The details or message to display in the dialog window.
        /// Cannot be null or empty.</param>
        /// <param name="onCreate">The action to perform with the window instance after it is created.</param>
        /// <param name="flags">The flags to customize the behavior of the window.</param>
        public static void ShowDialog(
            string title,
            string details,
            Action<WindowWithMessageAndButton>? onCreate = null,
            DialogFlags flags = DialogFlags.None)
        {
            var window = new WindowWithMessageAndButton(title, details, flags);
            onCreate?.Invoke(window);
            window.ShowDialogAsync(null, (result) =>
            {
                window.Dispose();
            });
        }

        /// <summary>
        /// Displays a non-modal window with the specified title and details.
        /// If you need to show a modal dialog, use
        /// <see cref="ShowDialog(string, string, Action{WindowWithMessageAndButton}?, DialogFlags)"/> instead.
        /// </summary>
        /// <param name="title">The title of the dialog window. Cannot be null or empty.</param>
        /// <param name="details">The details or message to display in the dialog window.
        /// Cannot be null or empty.</param>
        /// <param name="onCreate">The action to perform with the window instance after it is created.</param>
        /// <param name="flags">The flags to customize the behavior of the window.</param>
        public static void ShowWindow(
            string title,
            string details,
            Action<WindowWithMessageAndButton>? onCreate = null,
            DialogFlags flags = DialogFlags.None)
        {
            var window = new WindowWithMessageAndButton(title, details, flags);
            onCreate?.Invoke(window);
            window.Show();
        }

        /// <summary>
        /// Initializes the controls and layout for the window, setting up its
        /// appearance and behavior.
        /// </summary>
        /// <remarks>This method configures the window with predefined settings,
        /// including size, padding, and  positioning. It creates a grid layout containing
        /// a read-only text box for displaying details and a "Close" button.
        /// The "Close" button is set as the default and cancel button for the window.</remarks>
        /// <param name="details">The text to display in the read-only
        /// details section of the window.</param>
        /// <param name="title">The text to display in title of the window.</param>
        /// <param name="flags">The flags to customize the behavior of the window.</param>
        protected virtual void InitializeControls(string title, string details, DialogFlags flags = DialogFlags.None)
        {
            BeginInit();
            Title = title;
            Padding = new Thickness(10);
            MinimizeEnabled = false;
            MaximizeEnabled = false;
            HasSystemMenu = false;
            CloseEnabled = false;
            StartLocation = WindowStartLocation.CenterOwner;
            TopMost = true;
            Size = (600, 500);

            Border border = new();
            border.VerticalAlignment = VerticalAlignment.Fill;

            var strings = StringUtils.Split(details);
            var root = new TreeViewRootItem();
            root.AddStrings(strings);

            if (flags.HasFlag(DialogFlags.BoldTags) || flags.HasFlag(DialogFlags.NewLineChars))
            {
                foreach(var item in root.Items)
                {
                    var labelFlags = item.LabelFlags;

                    if (flags.HasFlag(DialogFlags.BoldTags))
                         labelFlags |= Drawing.DrawLabelFlags.TextHasBold;
                    if (flags.HasFlag(DialogFlags.NewLineChars))
                        labelFlags |= Drawing.DrawLabelFlags.TextHasNewLineChars;
                    item.LabelFlags = labelFlags;
                }
            }

            detailsView.RootItem = root;
            detailsView.Parent = border;

            Layout = LayoutStyle.Vertical;
            border.Parent = this;

            var buttonPanel = new Panel();
            buttonPanel.Parent = this;
            buttonPanel.VerticalAlignment = VerticalAlignment.Bottom;

            copyButton.Click += (o, e) => Clipboard.SetText(details);
            copyButton.Parent = buttonPanel;

            closeButton.Click += (o, e) => Close();
            closeButton.Parent = buttonPanel;

            buttonPanel.Parent = this;
            EndInit();
        }
    }
}