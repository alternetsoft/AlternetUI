using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Alternet.Drawing;
using Alternet.UI.Localization;

namespace Alternet.UI
{
    /// <summary>
    /// Implements panel with <see cref="MultilineTextBox"/> and toolbar with
    /// text edit buttons.
    /// </summary>
    [ControlCategory(KnownControlCategory.Panels)]
    public partial class PanelMultilineTextBox : PanelWithToolBar
    {
        /// <summary>
        /// Gets or sets default margin for <see cref="MultilineTextBox"/> control in this panel.
        /// </summary>
        public static Thickness DefaultTextBoxMargin = 5;

        /// <summary>
        /// Gets or sets a value indicating whether to use the background
        /// color of the <see cref="MultilineTextBox"/> control
        /// as background color of the panel.
        /// </summary>
        public static bool UseTextBoxBackgroundColor = true;

        private readonly MultilineTextBox textBox = new();

        private SpeedButton buttonNew;
        private SpeedButton buttonOpen;
        private SpeedButton buttonSave;
        private SpeedButton buttonUndo;
        private SpeedButton buttonRedo;

        /// <summary>
        /// Initializes a new instance of the <see cref="PanelMultilineTextBox"/> class.
        /// </summary>
        /// <param name="parent">Parent of the control.</param>
        public PanelMultilineTextBox(AbstractControl parent)
            : this()
        {
            Parent = parent;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PanelMultilineTextBox"/> class.
        /// </summary>
#pragma warning disable
        public PanelMultilineTextBox()
#pragma warning restore       
        {
            textBox.HasBorder = false;
            textBox.VerticalAlignment = VerticalAlignment.Fill;
            textBox.Margin = DefaultTextBoxMargin;
            textBox.Parent = this;

            if (UseTextBoxBackgroundColor)
            {
                ParentBackColor = false;
                BackgroundColor = textBox.RealBackgroundColor;
            }
        }

        /// <summary>
        /// Occurs when 'New' button is clicked on the toolbar.
        /// This is a cancelable event. If the event is not handled, clears the text of the <see cref="TextBox"/> control.
        /// </summary>
        public event EventHandler<HandledEventArgs>? FileNewRequested;

        /// <summary>
        /// Occurs when 'Open' button is clicked on the toolbar.
        /// This is a cancelable event. If the event is not handled, opens a file using <see cref="OpenFileDialog"/>.
        /// </summary>
        public event EventHandler<HandledEventArgs>? FileOpenRequested;

        /// <summary>
        /// Occurs when 'Save' button is clicked on the toolbar.
        /// This is a cancelable event. If the event is not handled, it saves text of the <see cref="MultilineTextBox"/>
        /// control to a file using <see cref="SaveFileDialog"/>.
        /// </summary>
        public event EventHandler<HandledEventArgs>? FileSaveRequested;

        /// <summary>
        /// Gets the 'New' toolbar item.
        /// </summary>
        [Browsable(false)]
        public SpeedButton ButtonNew => buttonNew;

        /// <summary>
        /// Gets the 'Open' toolbar item.
        /// </summary>
        [Browsable(false)]
        public SpeedButton ButtonOpen => buttonOpen;

        /// <summary>
        /// Gets the 'Save' toolbar item.
        /// </summary>
        [Browsable(false)]
        public SpeedButton ButtonSave => buttonSave;

        /// <summary>
        /// Gets the 'Undo' toolbar item.
        /// </summary>
        [Browsable(false)]
        public SpeedButton ButtonUndo => buttonUndo;

        /// <summary>
        /// Gets the 'Redo' toolbar item.
        /// </summary>
        [Browsable(false)]
        public SpeedButton ButtonRedo => buttonRedo;

        /// <summary>
        /// Gets id of the 'New' toolbar item.
        /// </summary>
        [Browsable(false)]
        public ObjectUniqueId ButtonIdNew => buttonNew.UniqueId;

        /// <summary>
        /// Gets id of the 'Open' toolbar item.
        /// </summary>
        [Browsable(false)]
        public ObjectUniqueId ButtonIdOpen => buttonOpen.UniqueId;

        /// <summary>
        /// Gets id of the 'Save' toolbar item.
        /// </summary>
        [Browsable(false)]
        public ObjectUniqueId ButtonIdSave => buttonSave.UniqueId;

        /// <summary>
        /// Gets id of the 'Undo' toolbar item.
        /// </summary>
        [Browsable(false)]
        public ObjectUniqueId ButtonIdUndo => buttonUndo.UniqueId;

        /// <summary>
        /// Gets id of the 'Redo' toolbar item.
        /// </summary>
        [Browsable(false)]
        public ObjectUniqueId ButtonIdRedo => buttonRedo.UniqueId;

        /// <summary>
        /// Gets <see cref="MultilineTextBox"/> control used in this panel.
        /// </summary>
        [Browsable(false)]
        public MultilineTextBox TextBox => textBox;

        /// <inheritdoc/>
        [MemberNotNull(nameof(buttonNew), nameof(buttonOpen), nameof(buttonSave), nameof(buttonUndo), nameof(buttonRedo))]
        protected override void CreateToolbarItems()
        {
            buttonNew = ToolBar.AddSpeedBtnCore(KnownButton.New, OnFileNewClick);
            buttonOpen = ToolBar.AddSpeedBtnCore(KnownButton.Open, OnFileOpenClick);
            buttonSave = ToolBar.AddSpeedBtnCore(KnownButton.Save, OnFileSaveClick);
            buttonUndo = ToolBar.AddSpeedBtnCore(KnownButton.Undo, OnUndoClick);
            buttonRedo = ToolBar.AddSpeedBtnCore(KnownButton.Redo, OnRedoClick);
        }

        /// <inheritdoc/>
        protected override void OnSystemColorsChanged(EventArgs e)
        {
            base.OnSystemColorsChanged(e);

            if (UseTextBoxBackgroundColor)
            {
                ParentBackColor = false;
                BackgroundColor = textBox.RealBackgroundColor;
            }
        }

        /// <summary>
        /// Handles the 'Undo' button click event.
        /// </summary>
        /// <param name="sender">The event sender.</param>
        /// <param name="e">The event arguments.</param>
        protected virtual void OnUndoClick(object? sender, EventArgs e)
        {
            TextBox.Undo();
        }

        /// <summary>
        /// Handles the 'Redo' button click event.
        /// </summary>
        /// <param name="sender">The event sender.</param>
        /// <param name="e">The event arguments.</param>
        protected virtual void OnRedoClick(object? sender, EventArgs e)
        {
            TextBox.Redo();
        }

        /// <summary>
        /// Handles the 'New' button click event and raises the <see cref="FileNewRequested"/> event.
        /// If the event is not handled, clears the text of the <see cref="TextBox"/> control.
        /// </summary>
        /// <param name="sender">The event sender.</param>
        /// <param name="e">The event arguments.</param>
        protected virtual void OnFileNewClick(object? sender, EventArgs e)
        {
            if (FileNewRequested is not null)
            {
                var args = new HandledEventArgs();
                FileNewRequested.Invoke(this, args);
                if (args.Handled)
                    return;
            }

            TextBox.SelectAll();
            TextBox.Remove(TextBox.SelectionStart, TextBox.GetSelectionEnd());
        }

        /// <summary>
        /// Handles the 'Open' button click event and raises the <see cref="FileOpenRequested"/> event.
        /// If the event is not handled, opens a file using <see cref="OpenFileDialog"/>.
        /// </summary>
        /// <param name="sender">The event sender.</param>
        /// <param name="e">The event arguments.</param>
        protected virtual void OnFileOpenClick(object? sender, EventArgs e)
        {
            if (FileOpenRequested is not null)
            {
                var args = new HandledEventArgs();
                FileOpenRequested.Invoke(this, args);
                if (args.Handled)
                    return;
            }

            TextBox.OpenFileWithDialog();
        }

        /// <summary>
        /// Handles the 'Save' button click event and raises the <see cref="FileSaveRequested"/> event.
        /// If the event is not handled, it saves text of the <see cref="MultilineTextBox"/>
        /// control to a file using <see cref="SaveFileDialog"/>.
        /// </summary>
        /// <param name="sender">The event sender.</param>
        /// <param name="e">The event arguments.</param>
        protected virtual void OnFileSaveClick(object? sender, EventArgs e)
        {
            if (FileSaveRequested is not null)
            {
                var args = new HandledEventArgs();
                FileSaveRequested.Invoke(this, args);
                if (args.Handled)
                    return;
            }

            TextBox.SaveFileWithDialog();
        }
    }
}
