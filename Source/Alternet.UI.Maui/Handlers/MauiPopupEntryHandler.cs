using System;
using System.Collections.Generic;
using System.Text;

using Alternet.Drawing;
using Alternet.Maui.Extensions;
using Alternet.UI;
using Alternet.UI.Extensions;

using Microsoft.Maui.Controls;

#if WINDOWS
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Input;
#endif

namespace Alternet.Maui
{
    /// <summary>
    /// Represents a handler for popup entry controls in a Maui application.
    /// It provides methods to manage popup entries, including closing all entries, closing active entries,
    /// checking for active entries, and showing new entries. This class implements
    /// the <see cref="IPopupEntryHandler"/> interface for handling popup entries in a Maui application.
    /// </summary>
    public partial class MauiPopupEntryHandler : IPopupEntryHandler
    {
        /// <summary>
        /// Gets or sets a value indicating whether the default behavior of selecting all text
        /// on focus is enabled for popup entry controls.
        /// </summary>
        public static bool DefaultSelectAllOnFocus { get; set; } = false;

        /// <summary>
        /// Gets default height of the popup entry control. This value is used when
        /// it is not possible to get height of the popup entry control dynamically.
        /// </summary>
        public static float DefaultPopupEntryHeight { get; set; } = 32;

        /// <summary>
        /// Gets dictionary of the popup entry heights. The key is the font.
        /// The value is the height of the popup entry control for the specified font.
        /// </summary>
        public static readonly BaseDictionary<Alternet.Drawing.Font, float> PopupEntryHeights = new();

        private readonly List<WeakReferenceValue<IMauiPopupEntry>> activeEntries = new();

        static MauiPopupEntryHandler()
        {
            if (App.IsAndroidOS)
            {
                DefaultSelectAllOnFocus = false;
            }
        }

        /// <inheritdoc/>
        public virtual bool CloseActivePopupEntry(ObjectUniqueId id, ModalResult result)
        {
            var removed = false;

            for (int i = activeEntries.Count - 1; i >= 0; i--)
            {
                var entry = activeEntries[i].Value;
                if (entry is not null && entry.Params.TargetControl?.UniqueId == id)
                {
                    entry.ResetEventActions();
                    entry.IsVisible = false;
                    entry.Params = new();

                    var view = entry as Microsoft.Maui.Controls.View;
                    (view?.Parent as AbsoluteLayout)?.Children.Remove(view);
                    activeEntries.RemoveAt(i);
                    removed = true;
                }
            }

            return removed;
        }

        /// <inheritdoc/>
        public virtual void CloseAllPopupEntries()
        {
            foreach (var entry in activeEntries)
            {
                var value = entry.Value;

                if (value is not null)
                {
                    value.ResetEventActions();
                    value.IsVisible = false;
                    value.Params = new();
                    var view = value as Microsoft.Maui.Controls.View;
                    (view?.Parent as AbsoluteLayout)?.Children.Remove(view);
                }
            }

            activeEntries.Clear();
        }

        /// <inheritdoc/>
        public virtual IPopupEntry? GetPopupEntry(ObjectUniqueId id)
        {
            for (int i = activeEntries.Count - 1; i >= 0; i--)
            {
                var entry = activeEntries[i].Value;
                if (entry is not null && entry.Params.TargetControl?.UniqueId == id)
                {
                    return entry;
                }
            }

            return null;
        }

        /// <inheritdoc/>
        public virtual bool HasActivePopupEntry(ObjectUniqueId id)
        {
            return GetPopupEntry(id) != null;
        }

        /// <inheritdoc/>
        public virtual float GetPopupEntryHeight(AbstractControl? control, Font font, bool hasBorder)
        {
            if (PopupEntryHeights.TryGetValue(font, out var height))
                return height;

            AbsoluteLayout? absLayout = null;

            absLayout = MauiUtils.GetObjectAbsoluteLayout(control);

            absLayout ??= MauiUtils.GetObjectAbsoluteLayout(MauiUtils.FirstWindow?.Page);

            if (absLayout is null)
                return DefaultPopupEntryHeight;

            var entry = MauiUtils.FindViewInContainer<MeasurementEntry>(absLayout);
            if (entry is null)
            {
                entry = new();
                entry.IsVisible = false;

                entry.SizeChangedAction = () =>
                {
                    PopupEntryHeights.Add(font, (float)entry.Height);
                };

                entry.Text = "Wg";
                RectD r = (-5000, -5000, -1, -1);
                MauiUtils.SetChildBoundsAbsoluteLayout(entry, r.ToMaui());
                absLayout.Children.Add(entry);
                entry.IsVisible = true;
            }
            else
            {
            }

            if (PopupEntryHeights.TryGetValue(font, out height))
                return height;

            return DefaultPopupEntryHeight;
        }

        /// <inheritdoc/>
        public virtual bool ShowPopupEntry(PopupEntryParams prm)
        {
            var uiControl = prm.ItemContainer;

            if (uiControl is null)
                return false;

            var container = ControlView.GetContainer(uiControl);

            if (container is null)
                return false;

            var absLayout = MauiUtils.GetObjectAbsoluteLayout(uiControl);

            if (absLayout is null)
                return false;

            InputView? entry = prm.Multiline
                ? MauiUtils.FindViewInContainer<BasePopupEditor>(absLayout)
                : MauiUtils.FindViewInContainer<BasePopupEntry>(absLayout);

            IMauiPopupEntry? entryInterface = entry as IMauiPopupEntry;

            if (entry is null)
            {
                entry = prm.Multiline ? new BasePopupEditor(prm) : new BasePopupEntry(prm);

                entry.HandlerChanged += (s, e) =>
                {
                    (entry as IMauiPopupEntry)?.RemoveBorder();
                };

                entryInterface = entry as IMauiPopupEntry;
                if (entryInterface is not null)
                {
                    activeEntries.Add(new WeakReferenceValue<IMauiPopupEntry>(entryInterface));
                }
            }
            else
            {
                entryInterface?.Params = prm;
            }

            entry.ZIndex = int.MaxValue - 1;
            entry.IsVisible = false;

            if (entry.Parent is null)
            {
                absLayout.Children.Add(entry);
                entryInterface?.RemoveBorder();
            }
            else
            {
            }

            var absPosition = MauiUtils.GetAbsolutePositionInParent(container, absLayout);
            var r = prm.ItemRect;
            r.Offset(absPosition.X, absPosition.Y);

            if (prm.Multiline)
            {
            }
            else
            {
                r.Height = -1;
            }

            if (entryInterface is not null)
            {
                entryInterface.ResetEventActions();
                entryInterface.WantTab = true;

                // This is commented out because sometimes raises exceptions
                /* entry.SetFont(prm.Font); */

                entryInterface.WantEscape = true;
                entryInterface.SizeChangedAction = OnEntrySizeChanged;
                entryInterface.TextChangedAction = OnEntryTextChanged;
                entryInterface.CompletedAction = OnEntryCompleted;
                entryInterface.EscapeClickedAction = OnEntryEscapeClicked;
                entryInterface.TabClickedAction = OnEntryTabClicked;
                entryInterface.UnfocusedAction = OnEntryUnfocused;
            }


            var backColor = prm.BackColor?.GetColor(uiControl);
            var foreColor = prm.ForeColor?.GetColor(uiControl);

            if (foreColor is null || backColor is null)
            {
                foreColor = Alternet.Drawing.DefaultColors.ControlForeColor.GetColor(uiControl);
                backColor = Alternet.Drawing.DefaultColors.ControlBackColor.GetColor(uiControl);
            }

            entry.BackgroundColor = backColor.ToMaui();
            entry.TextColor = foreColor.ToMaui();

            var isDark = backColor.IsDark();

            entry.Text = prm.GetItemText?.Invoke();
            entry.Placeholder = prm.EmptyTextHint;

            if (entryInterface is not null)
            {
                entryInterface.SetCursorColors(isDark);
                entryInterface.SelectAllOnFocus = DefaultSelectAllOnFocus;
            }

            if (entry.Height > 0)
            {
                OnEntrySizeChanged();
            }
            else
            {
                MauiUtils.SetChildBoundsAbsoluteLayout(entry, r.ToMaui());
            }

            entry.IsVisible = true;
            entry.Focus();

            BaseObject.Post(() =>
            {
                if (DefaultSelectAllOnFocus)
                    entryInterface?.SelectAll();
            });

            return true;

            void OnEntryEscapeClicked()
            {
                prm.EscapePressed?.Invoke(KeyEventArgs.CreateWithKey(Key.Escape));
                if (!prm.HideOnEscape)
                    return;
                CloseEntry(ModalResult.Canceled);
            }

            void OnEntryTabClicked()
            {
                prm.TabPressed?.Invoke(KeyEventArgs.CreateWithKey(Key.Tab));
            }

            void CloseEntry(ModalResult result)
            {
                entryInterface.ResetEventActions();
                var id = prm.TargetControl?.UniqueId;
                if (id is not null)
                    CloseActivePopupEntry(id.Value, result);
            }

            void OnEntryUnfocused()
            {
                CloseEntry(ModalResult.Canceled);
            }

            void OnEntryCompleted()
            {
                prm.EnterPressed?.Invoke(KeyEventArgs.CreateWithKey(Key.Enter));
                if (!prm.HideOnEnter)
                    return;
                prm.SetItemText?.Invoke(entry.Text);
                CloseEntry(ModalResult.Accepted);
            }

            void OnEntryTextChanged(string oldText, string newText)
            {
                if (!prm.CommitTextOnKeyPress)
                    return;
                prm.SetItemText?.Invoke(newText);
            }

            void OnEntrySizeChanged()
            {
                var entryHeight = (float)entry.Height;
                prm.EntryHeightChanged?.Invoke(entryHeight);

                var itemHeight = prm.ItemRect.Height;

                r.Top -= (entryHeight - itemHeight) / 2;
                MauiUtils.SetChildBoundsAbsoluteLayout(entry, r.ToMaui());
            }
        }

        private partial class MeasurementEntry : BaseEntry
        {
            public MeasurementEntry()
            {
            }
        }

        private interface IMauiPopupEntry : IPopupEntry
        {
            event EventHandler? TabClicked;

            event EventHandler? EscapeClicked;

            PopupEntryParams Params { get; set; }

            bool IsVisible { get; set; }

            Action<Alternet.UI.KeyEventArgs>? KeyDownAction { get; set; }

            Action? SizeChangedAction { get; set; }

            Action? CompletedAction { get; set; }

            Action? TabClickedAction { get; set; }

            Action? EscapeClickedAction { get; set; }

            Action<string, string>? TextChangedAction { get; set; }

            Action? FocusedAction { get; set; }

            Action? UnfocusedAction { get; set; }

            bool SelectAllOnFocus { get; set; }

            bool WantTab { get; set; }

            bool WantEscape { get; set; }

            void SetCursorColors(bool? isDark = null);

            void SetCursorColors(Alternet.Drawing.Color? caretColor, Alternet.Drawing.Color? handleColor);

            void ResetEventActions();

            void SelectAll();

            void RemoveBorder();
        }

        private partial class BasePopupEditor : Editor, IMauiPopupEntry
        {
            private PopupEntryParams prm;

            public BasePopupEditor()
                : this(new PopupEntryParams())
            {
            }

            /// <summary>
            /// Finalizes an instance of the <see cref="BasePopupEditor"/> class.
            /// </summary>
            ~BasePopupEditor()
            {
                if (BaseEntry.focusedEntry.Value == this)
                    BaseEntry.focusedEntry.Value = null;
            }

            public BasePopupEditor(PopupEntryParams prm)
            {
                this.prm = prm;

                SizeChanged += (s, e) =>
                {
                    SizeChangedAction?.Invoke();
                };

                Completed += (s, e) =>
                {
                    CompletedAction?.Invoke();
                };

                Focused += (s, e) =>
                {
                    BaseEntry.focusedEntry.Value = this;
                    if (SelectAllOnFocus)
                        SelectAll();
                    FocusedAction?.Invoke();
                };

                Unfocused += (s, e) =>
                {
                    if (BaseEntry.focusedEntry.Value == this)
                        BaseEntry.focusedEntry.Value = null;
                    UnfocusedAction?.Invoke();
                };

                HandlerChanged += (s, e) =>
                {
                    if (Handler is null)
                    {
                        if (BaseEntry.focusedEntry.Value == this)
                            BaseEntry.focusedEntry.Value = null;
                    }
                    else
                    {
#if ANDROID
                        // var nativeEditor = (Microsoft.Maui.Platform.MauiAppCompatEditText) editor.Handler.PlatformView;
                        SetCursorColors();
#endif

#if IOS || MACCATALYST
                        // var nativeEditor = (Microsoft.Maui.Platform.MauiTextView) editor.Handler.PlatformView;
#endif

#if WINDOWS
                    if (Handler.PlatformView is not Microsoft.UI.Xaml.Controls.TextBox platformView)
                        return;
                    platformView.PreviewKeyDown -= OnPlatformPreviewKeyDown;
                    platformView.PreviewKeyDown += OnPlatformPreviewKeyDown;
                    platformView.KeyDown -= OnPlatformKeyDown;
                    platformView.KeyDown += OnPlatformKeyDown;
                    platformView.KeyUp -= OnPlatformKeyUp;
                    platformView.KeyUp += OnPlatformKeyUp;
                    platformView.LosingFocus -= OnPlatformLosingFocus;
                    platformView.LosingFocus += OnPlatformLosingFocus;
#endif
                    }
                };

            }

            public PopupEntryParams Params
            {
                get => prm;
                set => prm = value;
            }
            public Action<KeyEventArgs>? KeyDownAction { get; set; }
            
            public Action? SizeChangedAction { get; set; }
                        
            public Action? CompletedAction { get; set; }
            
            public Action? TabClickedAction { get; set; }
            
            public Action? EscapeClickedAction { get; set; }
            
            public Action<string, string>? TextChangedAction { get; set; }
            
            public Action? FocusedAction { get; set; }
            
            public Action? UnfocusedAction { get; set; }
            
            public bool SelectAllOnFocus { get; set; }
            
            public bool WantTab { get; set; }
            
            public bool WantEscape { get; set; }
            
            public int? SelectionStart { get => CursorPosition; set => CursorPosition = value ?? 0; }
            
            public PointI? CaretPosition { get; set; }

            int? IPopupEntry.SelectionLength { get => SelectionLength; set => SelectionLength = value ?? 0; }

            public event EventHandler? TabClicked;            

            public event EventHandler? EscapeClicked;

            /// <inheritdoc/>
            protected override void OnTextChanged(string oldValue, string newValue)
            {
                base.OnTextChanged(oldValue, newValue);
                TextChangedAction?.Invoke(oldValue, newValue);
            }

            /// <summary>
            /// Raises the <see cref="EscapeClicked"/> event.
            /// </summary>
            public virtual void RaiseEscapeClicked()
            {
                EscapeClicked?.Invoke(this, EventArgs.Empty);
                EscapeClickedAction?.Invoke();
            }

            /// <summary>
            /// Raises the <see cref="TabClicked"/> event.
            /// </summary>
            public virtual void RaiseTabClicked()
            {
                TabClicked?.Invoke(this, EventArgs.Empty);
                TabClickedAction?.Invoke();
            }

            /// <summary>
            /// Sets all events actions to null, effectively removing any event handlers.
            /// </summary>
            public virtual void ResetEventActions()
            {
                SizeChangedAction = null;
                CompletedAction = null;
                TextChangedAction = null;
                FocusedAction = null;
                UnfocusedAction = null;
                TabClickedAction = null;
                EscapeClickedAction = null;
                KeyDownAction = null;
            }

            public void SelectAll()
            {
                base.CursorPosition = 0;
                base.SelectionLength = base.Text?.Length ?? 0;
            }

            public void SetCursorColors(bool? isDark = null)
            {
                var drk = isDark ?? Alternet.UI.App.IsDark;

                Alternet.Drawing.Color? caretColor = BaseEntry.DefaultSetCaretColor
                    ? BaseEntry.DefaultCaretColor.GetColor(drk) : null;
                Alternet.Drawing.Color? handleColor = BaseEntry.DefaultSetHandleColor
                    ? BaseEntry.DefaultHandleColor.GetColor(drk) : null;
                SetCursorColors(caretColor, handleColor);
            }

            public void SetCursorColors(Color? caretColor, Color? handleColor)
            {
            }

            /// <inheritdoc/>
            public virtual void RaiseSystemColorsChanged()
            {
            }

            public virtual void RemoveBorder()
            {
                if (Handler is not Microsoft.Maui.Handlers.EditorHandler handler)
                    return;

#if WINDOWS
                var textBox = handler.PlatformView;

                textBox.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);

                textBox.Resources["TextControlBorderThemeThickness"] =
                    new Microsoft.UI.Xaml.Thickness(0);

                textBox.Resources["TextControlBorderThemeThicknessFocused"] =
                    new Microsoft.UI.Xaml.Thickness(0);

#elif ANDROID
                handler.PlatformView.BackgroundTintList =
                    Android.Content.Res.ColorStateList.ValueOf(
                        Android.Graphics.Color.Transparent);

#elif IOS || MACCATALYST
                handler.PlatformView.Layer.BorderWidth = 0;
#endif
            }
#if WINDOWS

            /// <summary>
            /// Handles the LosingFocus event for the platform-specific view on Windows.
            /// </summary>
            /// <param name="sender">The source of the event.</param>
            /// <param name="args">The event data.</param>
            protected virtual void OnPlatformLosingFocus(UIElement sender, LosingFocusEventArgs args)
        {
            if (WantTab && args.InputDevice == FocusInputDeviceKind.Keyboard)
            {
                try
                {
                    args.Cancel = true;
                }
                catch
                {
                }
            }
        }

        /// <summary>
        /// Handles the PreviewKeyDown event for the platform-specific view on Windows.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        protected virtual void OnPlatformPreviewKeyDown(object sender, KeyRoutedEventArgs e)
        {
            if (WantTab && e.Key == Windows.System.VirtualKey.Tab)
            {
                RaiseTabClicked();
                e.Handled = true;
                return;
            }
        }

        /// <summary>
        /// Handles the KeyUp event for the platform-specific view on Windows.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        protected virtual void OnPlatformKeyUp(object sender, KeyRoutedEventArgs e)
        {
            if (WantEscape && e.Key == Windows.System.VirtualKey.Escape)
            {
                e.Handled = true;
                return;
            }

            if (WantTab && e.Key == Windows.System.VirtualKey.Tab)
            {
                e.Handled = true;
                return;
            }
        }

        /// <summary>
        /// Handles the KeyDown event for the platform-specific view on Windows.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        protected virtual void OnPlatformKeyDown(object sender, KeyRoutedEventArgs e)
        {
            if (KeyDownAction is not null)
            {
                var key = Alternet.UI.MauiKeyboardHandler.Default.Convert(e.Key);

                Alternet.UI.KeyStates keyStates = e.KeyStatus.WasKeyDown
                    ? Alternet.UI.KeyStates.Down : Alternet.UI.KeyStates.None;

                Alternet.UI.KeyEventArgs args = new(
                    sender,
                    key,
                    keyStates,
                    Alternet.UI.Keyboard.Modifiers,
                    e.KeyStatus.RepeatCount);

                KeyDownAction?.Invoke(args);
                e.Handled = args.Handled;
            }

            if (WantEscape && e.Key == Windows.System.VirtualKey.Escape)
            {
                RaiseEscapeClicked();
                e.Handled = true;
                return;
            }

            if (WantTab && e.Key == Windows.System.VirtualKey.Tab)
            {
                e.Handled = true;
                return;
            }
        }
#endif
        }

        private partial class BasePopupEntry : BaseEntry, IMauiPopupEntry
        {
            private PopupEntryParams prm;

            public BasePopupEntry()
            {
                this.prm = new();
            }

            public BasePopupEntry(PopupEntryParams prm)
            {
                this.prm = prm;
            }

            public PopupEntryParams Params
            {
                get => prm;
                set => prm = value;
            }

            int? IPopupEntry.SelectionStart
            {
                get;
                set;
            }

            int? IPopupEntry.SelectionLength
            {
                get;
                set;
            }

            PointI? IPopupEntry.CaretPosition
            {
                get;
                set;
            }
        }
    }
}
