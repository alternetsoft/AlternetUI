using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

using Alternet.Drawing;
using Alternet.UI.Extensions;

namespace Alternet.UI
{
    /// <summary>
    /// Represents a control that displays an editable text combined with a drop down
    /// list box, which enables the user
    /// to select items from the list or enter a new value.
    /// <see cref="EditableListPicker"/> behaves like a combo box, but it is <see cref="SpeedButton"/>
    /// descendant, so it can be used in toolbars and other places where a button is needed.
    /// <see cref="EditableListPicker"/> doesn't have an internal text box, but it uses
    /// a text box popup provided by the application handler.
    /// This text box is shown as a popup window when the user starts to edit the text.
    /// <see cref="EditableListPicker"/> is a generic control and is not attached to any native control of the
    /// operating system. It can be used in any environment where 
    /// a native combo box is not available or suitable.
    /// </summary>
    public partial class EditableListPicker : ListPicker, IReadOnlyStrings, IReadOnlyProperty
    {
        /// <summary>
        /// Gets or sets a value indicating whether the popup text box has a border.
        /// </summary>
        public static bool DefaultPopupTextBoxHasBorder = false;

        /// <summary>
        /// Gets or sets a value indicating whether the popup text box has an inner border.
        /// </summary>
        public static bool DefaultPopupTextBoxHasInnerBorder = false;

        private bool multiline;
        private float? popupEntryHeight;
        private FlagsAndAttributesStruct popupAttr = new();

        /// <summary>
        /// Initializes a new instance of the <see cref="EditableListPicker"/> class.
        /// </summary>
        public EditableListPicker()
        {
            Label.VerticalAlignment = VerticalAlignment.Stretch;
            IsGraphicControl = false;
            CanSelect = true;
            TabStop = true;
        }

        /// <summary>
        /// Occurs before the text is edited. In the event handler
        /// you can cancel the editing operation or modify popup text editor parameters.
        /// </summary>
        public event EventHandler<BaseCancelEventArgs<PopupEntryParams>>? BeforeEdit;

        /// <summary>
        /// Occurs when the text is edited. In the event handler
        /// you need to apply the new text to the item. The event is raised when the user presses Enter or
        /// when the editing is finished programmatically.
        /// </summary>
        public event EventHandler<StringEventArgs>? TextEdited;

        /// <summary>
        /// Occurs when the text is changed.
        /// </summary>
        public event EventHandler<StringEventArgs>? TextEditing;

        /// <summary>
        /// Occurs when the text is requested for the editor. In the event handler
        /// you need to provide the text which will be assigned to the text box editor.
        /// The event is raised when the user starts editing the text.   
        /// </summary>
        public event EventHandler<StringEventArgs>? EditorTextRequested;

        /// <summary>
        /// Occurs when the Tab key is pressed. In the event handler
        /// you can handle the Tab key press event.
        /// </summary>
        public event EventHandler<KeyEventArgs>? TabPressed;

        /// <summary>
        /// Occurs when the Enter key is pressed. In the event handler
        /// you can handle the Enter key press event.
        /// </summary>
        public event EventHandler<KeyEventArgs>? EnterPressed;

        /// <summary>
        /// Occurs when the Escape key is pressed. In the event handler
        /// you can handle the Escape key press event.
        /// </summary>
        public event EventHandler<KeyEventArgs>? EscapePressed;

        /// <summary>
        /// Occurs when a key is pressed in the inplace editor.
        /// </summary>
        public event EventHandler<KeyEventArgs>? EditorKeyDown;

        /// <summary>
        /// Gets or sets an action which is called when the text is changed.
        /// </summary>
        public Action<string?>? TextEditingAction { get; set; }

        /// <summary>
        /// Gets or sets an action which is called when the text is edited.
        /// </summary>
        public Action<string?>? TextEditedAction { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the text in the control is editable.
        /// </summary>
        [Browsable(false)]
        public virtual bool IsEditable { get; set; } = true;

        /// <summary>
        /// Gets a value indicating whether the text in the control is currently being edited
        /// by <see cref="TextBox"/> control.
        /// </summary>
        [Browsable(false)]
        public virtual bool IsEditing
        {
            get
            {
                return ControlFactory.PopupEntryHandler?.HasActivePopupEntry(UniqueId) ?? false;
            }
        }

        /// <summary>
        /// Gets or sets text alignment for the <see cref="TextBox"/> control.
        /// </summary>
        /// <remarks>
        /// Default value is <see cref="TextHorizontalAlignment.Left"/>.
        /// </remarks>
        [DefaultValue(TextHorizontalAlignment.Left)]
        [Browsable(false)]
        public virtual TextHorizontalAlignment TextAlign
        {
            get
            {
                return Label.TextAlignmentHorizontal.AsTextHorizontalAlignment();
            }

            set
            {
                if (DisposingOrDisposed)
                    return;
                if (TextAlign == value)
                    return;
                Label.TextAlignmentHorizontal = value.AsHorizontalAlignment();
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating what happens when the popup text box loses focus.
        /// </summary>
        public virtual ModalResult? PopupLostFocusBehavior { get; set; } = ModalResult.Canceled;

        /// <summary>
        /// Gets or sets a value indicating whether the popup text box should be canceled and closed
        /// when the Escape key is pressed.
        /// </summary>
        public virtual bool CancelEditOnEscape { get; set; } = true;

        /// <summary>
        /// Gets or sets a value indicating whether the text in the control can be multiline.
        /// </summary>
        public virtual bool Multiline
        {
            get => multiline;
            set
            {
                if (multiline == value)
                    return;
                multiline = value;
                Label.WordWrap = multiline;
                Label.PreferredSizeMode = multiline ? PreferredSizeMode.Available : PreferredSizeMode.Content;
                CommitOnEnter = !multiline;
                UsePopupEntryHeight = !multiline;

                if (multiline)
                {
                    Label.VerticalAlignment = VerticalAlignment.Top;
                    Label.TextAlignmentVertical = VerticalAlignment.Top;
                    Label.TextElementVerticalAlignment = VerticalAlignment.Top;
                }
                else
                {
                    Label.VerticalAlignment = VerticalAlignment.Stretch;
                    Label.TextAlignmentVertical = VerticalAlignment.Center;
                    Label.TextElementVerticalAlignment = null;
                }

                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets a value specifying the style of the control.
        /// </summary>
        /// <returns>
        /// One of the <see cref="ComboBoxStyle" /> values.
        /// </returns>
        [Category(KnownMemberCategory.Appearance)]
        [DefaultValue(ComboBoxStyle.DropDown)]
        [RefreshProperties(RefreshProperties.Repaint)]
        [Browsable(false)]
        public override ComboBoxStyle DropDownStyle
        {
            get
            {
                if (IsEditable)
                    return ComboBoxStyle.DropDown;
                else
                    return ComboBoxStyle.DropDownList;
            }

            set
            {
                if (DropDownStyle == value)
                    return;
                switch (value)
                {
                    case ComboBoxStyle.DropDown:
                        IsEditable = true;
                        break;
                    case ComboBoxStyle.DropDownList:
                        IsEditable = false;
                        break;
                }
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the text in the control is read-only.
        /// </summary>
        [Browsable(false)]
        public virtual bool ReadOnly
        {
            get => !IsEditable;
            set => IsEditable = !value;
        }

        /// <inheritdoc/>
        public override SizeD MinimumSize
        {
            get
            {
                if (UsePopupEntryHeight && popupEntryHeight is not null)
                {
                    var baseResult = base.MinimumSize;
                    var height = MathF.Max(baseResult.Height, popupEntryHeight.Value);
                    return new SizeD(baseResult.Width, height);
                }

                return base.MinimumSize;
            }

            set => base.MinimumSize = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the control should update its height
        /// based on the height of the popup entry.
        /// </summary>
        [Browsable(false)]
        public virtual bool UsePopupEntryHeight { get; set; } = true;

        /// <summary>
        /// Gets or sets a value indicating whether the
        /// text in the control is committed on each key press.
        /// </summary>
        public virtual bool CommitOnKeyPress { get; set; } = true;

        /// <summary>
        /// Gets or sets a value indicating whether the text
        /// in the control is committed when the Enter key is pressed.
        /// </summary>
        public virtual bool CommitOnEnter { get; set; } = true;

        /// <summary>
        /// Gets or sets a value indicating whether the popup
        /// text box should be hidden when the Escape key is pressed.
        /// Default value is <c>false</c>.
        /// </summary>
        [Browsable(false)]
        public virtual bool HideEditorOnEscape { get; set; } = false;

        /// <summary>
        /// Gets or sets a value indicating whether the popup text box
        /// should be hidden when the parent control is clicked.
        /// Default value is <c>false</c>.
        /// </summary>
        [Browsable(false)]
        public virtual bool HideEditorOnParentClick { get; set; } = false;

        /// <summary>
        /// Gets or sets a value indicating whether the popup text box should process the Tab key.
        /// </summary>
        [Browsable(false)]
        public virtual bool WantTabInEditor { get; set; }

        /// <summary>
        /// Gets or sets empty text hint displayed in the control when the text is empty.
        /// </summary>
        public virtual string? EmptyTextHint
        {
            get
            {
                return Label.EmptyTextHint;
            }

            set
            {
                Label.EmptyTextHint = value;
            }
        }

        /// <summary>
        /// Sets minimal height of the control using <see cref="IPopupEntryHandler.GetPopupEntryHeight"/>.
        /// </summary>
        public virtual void MinHeightFromPopupEntry()
        {
            if (ControlFactory.PopupEntryHandler is null)
                return;
            Label.MinHeight = ControlFactory.PopupEntryHandler.GetPopupEntryHeight(Label, RealFont, hasBorder: true);
        }

        /// <inheritdoc/>
        public override void OnWindowSettingsChanged(WindowSettingsChangedEventArgs e)
        {
            base.OnWindowSettingsChanged(e);
        }

        /// <inheritdoc/>
        protected override void TogglePopupVisible(MouseEventArgs e)
        {
            if (!IsEditable || !Label.Bounds.Contains(e.Location))
            {
                CancelEdit();
                base.TogglePopupVisible(e);
            }
        }

        /// <inheritdoc/>
        protected override KnownTheme GetDefaultUseTheme()
        {
            return DefaultThemes.EditablePicker;
        }

        /// <inheritdoc/>
        public override bool SetFocus()
        {
            var result = base.SetFocus();
            return result;
        }

        /// <inheritdoc/>
        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);

            Post(() =>
            {
                if (IsEditable && CanFocus)
                {
                    BeginEdit();
                }
            });
        }

        /// <inheritdoc/>
        public override bool SetFocusIfPossible()
        {
            return base.SetFocusIfPossible();
        }

        /// <inheritdoc/>
        public override void ShowPopup()
        {
            if (ImageVisible)
                base.ShowPopup();
        }

        /// <summary>
        /// Sets the text when user has finished editing.
        /// This method is called when the user has finished editing in the popup text box.
        /// By default this method calls <see cref="TextEdited"/> event
        /// to update the text. If event is not assigned, the new text is assigned to the
        /// <c>Value</c> property.
        /// </summary>
        /// <param name="text">The new text.</param>
        protected virtual void RaiseTextEdited(string? text)
        {
            TextEditedAction?.Invoke(text);

            if (TextEdited != null)
            {
                var args = new StringEventArgs(text ?? string.Empty);

                TextEdited(this, args);
            }
            else
            {
                Value = text;
            }
        }

        /// <summary>
        /// Raises the <see cref="TextEditing"/> event when the text is changed.
        /// </summary>
        /// <param name="text">The new text.</param>
        protected virtual void RaiseTextEditing(string? text)
        {
            TextEditingAction?.Invoke(text);

            if (TextEditing != null)
            {
                var args = new StringEventArgs(text ?? string.Empty);

                TextEditing(this, args);
            }
        }

        /// <inheritdoc/>
        public override void UpdateBaseText()
        {
            base.UpdateBaseText();
        }

        /// <summary>
        /// Ends the editing of the text in the control and commits the changes.
        /// </summary>
        public virtual void ApplyEdit()
        {
            ControlFactory.PopupEntryHandler?.CloseActivePopupEntry(UniqueId, ModalResult.Accepted);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void CancelInplaceEditor()
        {
            CancelEdit();
            base.CancelInplaceEditor();
        }

        /// <summary>
        /// Cancels the editing of the text in the control.
        /// </summary>
        public virtual void CancelEdit()
        {
            ControlFactory.PopupEntryHandler?.CloseActivePopupEntry(UniqueId, ModalResult.Canceled);
        }

        /// <summary>
        /// Clears the text in the control.
        /// </summary>
        public virtual void Clear()
        {
            Text = string.Empty;
        }

        /// <summary>
        /// Starts editing the text in the control using popup text box.
        /// </summary>
        public void BeginEdit(bool selectAll = true)
        {
            BeginEdit(selectAll, null);
        }

        /// <summary>
        /// Starts editing the text in the control using popup text box.
        /// </summary>
        public virtual void BeginEdit(bool selectAll, Action<PopupEntryParams>? updateParams)
        {
            if (!IsEditable || !Enabled)
                return;

            var prm = CreatePopupEditorParams();

            if (prm is null)
                return;

            prm.SelectAll = selectAll;

            updateParams?.Invoke(prm);

            Post(() =>
            {
                if (BeforeEdit is not null)
                {
                    var e = new BaseCancelEventArgs<PopupEntryParams>(prm);
                    BeforeEdit(this, e);
                    if (e.Cancel)
                        return;
                }

                ControlFactory.PopupEntryHandler?.ShowPopupEntry(prm);
            });
        }

        /// <summary>
        /// Creates parameters for the popup text box editor.
        /// </summary>
        /// <returns>The parameters for the popup text box editor.</returns>
        protected virtual PopupEntryParams? CreatePopupEditorParams()
        {
            var backColor = GetBackColor(VisualControlState.Normal) ?? RealBackgroundColor;
            var foreColor = GetLabelTextColor(VisualControlState.Normal) ?? RealForegroundColor;

            backColor ??= DefaultColors.ControlBackColor;
            foreColor ??= DefaultColors.ControlForeColor;

            var s = RequestTextForItemEditor();

            PopupEntryParams prm = new()
            {
                DebugIdentifier = DebugIdentifier ?? Label.DebugIdentifier,
                BackColor = backColor,
                Font = Label.RealFont,
                ForeColor = foreColor,
                HideClickOnParent = HideEditorOnParentClick,
                WantTab = WantTabInEditor,
                TextAlign = this.TextAlign,
                CommitTextOnKeyPress = CommitOnKeyPress,
                HideOnEscape = HideEditorOnEscape,
                HideOnEnter = CommitOnEnter && !Multiline,
                CustomAttributes = popupAttr.FlagsAndAttributes,
                HasBorder = DefaultPopupTextBoxHasBorder,
                HasInnerBorder = DefaultPopupTextBoxHasInnerBorder,
                MoveToEndOfText = true,
                IsPassword = this.IsPassword,
                EmptyTextHint = this.EmptyTextHint,
                Multiline = this.Multiline,
                LostFocusBehavior = this.PopupLostFocusBehavior,
                TabPressed = (e) =>
                {
                    TabPressed?.Invoke(this, e);
                },
                EnterPressed = (e) =>
                {
                    EnterPressed?.Invoke(this, e);
                },
                EscapePressed = (e) =>
                {
                    EscapePressed?.Invoke(this, e);

                    if (CancelEditOnEscape)
                        CancelEdit();
                },
                EntryHeightChanged = OnPopupEntryHeightChanged,
                KeyDown = (s, e) => EditorKeyDown?.Invoke(this, e),
                GetItemText = () => s,
                TextChanged = text =>
                {
                    RaiseTextEditing(text);
                },
                SetItemText = text =>
                {
                    RaiseTextEdited(text);
                },
            };

            prm.SetTargetControl(this, () =>
            {
                var result = Label.Bounds;

                result.Left -= 2;
                result.Width += 4;
                return result;
            });

            return prm;
        }

        /// <summary>
        /// Gets text that can be used in the text box
        /// when user is editing the item. This method is called when
        /// the user starts editing.
        /// </summary>
        /// <returns>The text for the editor.</returns>
        protected virtual string? RequestTextForItemEditor()
        {
            var result = Text ?? string.Empty;

            if (EditorTextRequested is not null)
            {
                var e = new StringEventArgs(result);
                EditorTextRequested(this, e);
                result = e.Value;
            }

            return result;
        }

        /// <summary>
        /// This method is called when the height of the popup entry changes.
        /// </summary>
        /// <param name="itemHeight">The new height of the popup entry.</param>
        protected virtual void OnPopupEntryHeightChanged(float itemHeight)
        {
            if (UsePopupEntryHeight)
            {
                var oldMinHeight = MinHeight;
                popupEntryHeight = itemHeight + Padding.Vertical + Label.Margin.Vertical + Label.Top;
                if (oldMinHeight != MinHeight)
                {
                    PerformLayout();
                }
            }
            else
                popupEntryHeight = null;
        }

        /// <inheritdoc/>
        protected override void DisposeManaged()
        {
            CancelEdit();
            base.DisposeManaged();
        }

        /// <summary>
        /// Gets the active popup entry control used for editing the text in this control.
        /// </summary>
        /// <returns>The active popup entry control or <c>null</c> if none is active.</returns>
        protected IPopupEntry? GetActivePopupEntry()
        {
            return ControlFactory.PopupEntryHandler?.GetPopupEntry(UniqueId);
        }

        /// <summary>
        /// Reopens the popup entry for editing. This method cancels
        /// the current edit and starts a new edit session.
        /// </summary>
        protected virtual void ReopenPopupEntry()
        {
            var entry = GetActivePopupEntry();

            if (entry is not null)
            {
                var selectionStart = entry.SelectionStart;
                var selectionLength = entry.SelectionLength;
                var caretPosition = entry.CaretPosition;

                CancelEdit();

                BeginEdit(selectAll: false, updateParams: OnUpdateParams);

                void OnUpdateParams(PopupEntryParams prm)
                {
                    prm.SelectionStart = selectionStart;
                    prm.SelectionLength = selectionLength;
                    prm.CaretPosition = caretPosition;
                }
            }
            else
            {
                BeginEdit(selectAll: false);
            }
        }

        /// <inheritdoc/>
        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);

            if (!Enabled && IsEditing)
                CancelEdit();
        }

        /// <inheritdoc/>
        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            if (IsEditing)
            {
                Post(() =>
                {
                    ReopenPopupEntry();
                });
            }
        }

        /// <inheritdoc/>
        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (!Enabled)
                return;

            if (e.Button == MouseButtons.Left)
            {
                if (Label.Bounds.Contains(e.Location) && IsEditable)
                {
                    e.Handled = true;

                    ControlFactory.PopupEntryHandler?.CloseAllPopupEntries();

                    Post(() =>
                    {
                        BeginEdit();
                    });

                }
            }

            base.OnMouseDown(e);
        }
    }
}