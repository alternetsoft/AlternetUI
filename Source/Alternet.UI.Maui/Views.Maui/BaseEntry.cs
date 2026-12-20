using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Alternet.Maui.Extensions;

using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;

#if WINDOWS
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Input;
#endif

namespace Alternet.Maui
{
    /// <summary>
    /// Represents a custom entry control that extends the functionality of the <see cref="Entry"/> class.
    /// </summary>
    public partial class BaseEntry : Entry, Alternet.UI.IRaiseSystemColorsChanged
    {
        /// <summary>
        /// Gets or sets a value indicating whether the default behavior of setting caret colors
        /// is enabled for entry controls. If set to true, the caret color will be
        /// set to <see cref="DefaultCaretColor"/> when the control is focused.
        /// </summary>
        public static bool DefaultSetCaretColor { get; set; } = false;

        /// <summary>
        /// Gets or sets a value indicating whether the default behavior of setting handle colors
        /// is enabled for entry controls. If set to true, the handle color will be
        /// set to <see cref="DefaultHandleColor"/> when the control is in an appropriate state.
        /// </summary>
        public static bool DefaultSetHandleColor { get; set; } = false;

        /// <summary>
        /// Gets or sets the default caret color for entry controls.
        /// This color is used when <see cref="DefaultSetCaretColor"/> is set to true.
        /// </summary>
        public static Alternet.Drawing.ThemedColor DefaultCaretColor { get; set; } = new(
            Alternet.Drawing.Color.FromArgb(0xFF, 0x00, 0x00, 0x00),
            Alternet.Drawing.Color.FromArgb(0xFF, 0xFF, 0xFF, 0xFF));

        /// <summary>
        /// Gets or sets the default handle color for entry controls.
        /// This color is used when <see cref="DefaultSetHandleColor"/> is set to true.
        /// </summary>
        public static Alternet.Drawing.ThemedColor DefaultHandleColor { get; set; } = Alternet.Drawing.ThemedColors.Red;

        internal static Alternet.UI.WeakReferenceValue<InputView> focusedEntry = new();
        private bool wantTab;

        static BaseEntry()
        {
            if (Alternet.UI.App.IsAndroidOS)
            {
                DefaultSetCaretColor = true;
                DefaultSetHandleColor = true;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseEntry"/> class.
        /// </summary>
        public BaseEntry()
        {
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
                focusedEntry.Value = this;
                if (SelectAllOnFocus)
                    SelectAll();
                FocusedAction?.Invoke();
            };

            Unfocused += (s, e) =>
            {
                if (focusedEntry.Value == this)
                    focusedEntry.Value = null;
                UnfocusedAction?.Invoke();
            };

            HandlerChanged += (s, e) =>
            {
                if (Handler is null)
                {
                    if (focusedEntry.Value == this)
                        focusedEntry.Value = null;
                }
                else
                {
#if ANDROID
                    SetCursorColors();
#endif

#if IOS || MACCATALYST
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

        /// <summary>
        /// Finalizes an instance of the <see cref="BaseEntry"/> class.
        /// </summary>
        ~BaseEntry()
        {
            if (focusedEntry.Value == this)
                focusedEntry.Value = null;
        }

        /// <summary>
        /// Occurs when the Tab key is pressed while the entry is focused.
        /// </summary>
        public event EventHandler? TabClicked;

        /// <summary>
        /// Occurs when the Escape key is pressed while the entry is focused.
        /// </summary>
        public event EventHandler? EscapeClicked;

        /// <summary>
        /// Gets the currently focused <see cref="BaseEntry"/> instance, if any.
        /// </summary>
        public static InputView? FocusedEntry
        {
            get
            {
                return focusedEntry.Value;
            }
        }

        /// <summary>
        /// Called when a key is pressed while the entry is focused.
        /// </summary>
        public Action<Alternet.UI.KeyEventArgs>? KeyDownAction { get; set; }

        /// <summary>
        /// Called when size of the entry changes.
        /// </summary>
        public Action? SizeChangedAction { get; set; }

        /// <summary>
        /// Called when the entry is completed (e.g., when the user presses Enter).
        /// </summary>
        public Action? CompletedAction { get; set; }

        /// <summary>
        /// Called when the Tab key is pressed while the entry is focused.
        /// </summary>
        public Action? TabClickedAction { get; set; }

        /// <summary>
        /// Called when the Escape key is pressed while the entry is focused.
        /// </summary>
        public Action? EscapeClickedAction { get; set; }

        /// <summary>
        /// Called when text in the entry changes.
        /// </summary>
        public Action<string, string>? TextChangedAction { get; set; }

        /// <summary>
        /// Gets or sets an action which is invoked when the entry gains focus.
        /// </summary>
        public Action? FocusedAction { get; set; }

        /// <summary>
        /// Gets or sets an action which is invoked when the entry loses focus.
        /// </summary>
        public Action? UnfocusedAction { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether all text should be selected when
        /// the control gains focus.
        /// </summary>
        public virtual bool SelectAllOnFocus { get; set; } = true;

        /// <summary>
        /// Gets or sets a value indicating whether the entry should handle the Tab key.
        /// </summary>
        public virtual bool WantTab
        {
            get => wantTab;
            set
            {
                if (wantTab == value) return;
                wantTab = value;

#if ANDROID
#endif

#if IOS || MACCATALYST
#endif

#if WINDOWS
                var textBox = GetAsPlatformControl();
                if (textBox != null)
                {
                }
#endif
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the entry should handle the Escape key.
        /// </summary>
        public virtual bool WantEscape { get; set; }

        /// <summary>
        /// Sets the colors of the caret and selection handles in the entry control based on the specified theme.
        /// This method uses the default caret and handle colors defined in the class and applies
        /// them if the corresponding flags are set.
        /// Use <see cref="DefaultSetCaretColor"/>, <see cref="DefaultSetHandleColor"/>,
        /// <see cref="DefaultCaretColor"/>, and <see cref="DefaultHandleColor"/>
        /// in order to customize the default behavior for all instances of <see cref="BaseEntry"/>.  
        /// </summary>
        /// <param name="isDark">A value indicating whether the dark theme is applied.</param>
        public virtual void SetCursorColors(bool? isDark = null)
        {
            var drk = isDark ?? Alternet.UI.App.IsDark;

            Alternet.Drawing.Color? caretColor = DefaultSetCaretColor ? DefaultCaretColor.GetColor(drk) : null;
            Alternet.Drawing.Color? handleColor = DefaultSetHandleColor ? DefaultHandleColor.GetColor(drk) : null;
            SetCursorColors(caretColor, handleColor);
        }

        /// <summary>
        /// Removes the border from the entry control, if applicable.
        /// </summary>
        public virtual void RemoveBorder()
        {
            if (Handler is not Microsoft.Maui.Handlers.EntryHandler handler)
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
    handler.PlatformView.BorderStyle =
        UIKit.UITextBorderStyle.None;
    handler.PlatformView.Layer.BorderWidth = 0;
#endif
        }

        /// <summary>
        /// Sets the colors of the caret and selection handles in the entry control.
        /// Currently implemented only for Android platform.
        /// </summary>
        /// <param name="caretColor">The color of the caret.</param>
        /// <param name="handleColor">The color of the selection handles.</param>
        public virtual void SetCursorColors(
            Alternet.Drawing.Color? caretColor,
            Alternet.Drawing.Color? handleColor)
        {
#if ANDROID
            if (Handler?.PlatformView is not Android.Widget.EditText editText)
                return;

            Android.Graphics.Drawables.Drawable? TintDrawable(
                   Android.Graphics.Drawables.Drawable? drawable,
                   Alternet.Drawing.Color color)
            {
                if (drawable == null)
                    return null;

                drawable = drawable.Mutate();
                drawable.SetTint(color.ToMaui().ToPlatform());
                return drawable;
            }

            if (caretColor is not null)
            {
                editText.TextCursorDrawable = TintDrawable(
                        editText.TextCursorDrawable, caretColor);
            }

            if (handleColor is not null)
            {
                editText.TextSelectHandle = TintDrawable(
                    editText.TextSelectHandle, handleColor);
                editText.TextSelectHandleLeft = TintDrawable(
                    editText.TextSelectHandleLeft, handleColor);
                editText.TextSelectHandleRight = TintDrawable(
                    editText.TextSelectHandleRight, handleColor);
            }
#endif
        }

        /// <summary>
        /// Selects all the text in the entry field.
        /// Sets the cursor position to the start and the selection length to the full text length.
        /// </summary>
        public virtual void SelectAll()
        {
#if ANDROID
            if (Handler?.PlatformView is AndroidX.AppCompat.Widget.AppCompatEditText editText)
            {
                editText.SetSelection(0, editText.Text?.Length ?? 0);
            }
#endif

#if IOS || MACCATALYST
        if (Handler?.PlatformView is UIKit.UITextField textField)
        {
            var start = textField.BeginningOfDocument;
            var end = textField.EndOfDocument;
            textField.SelectedTextRange = textField.GetTextRange(start, end);
        }
#endif

#if WINDOWS
            var textBox = GetAsPlatformControl();
            textBox?.SelectAll();
#endif
        }

#if WINDOWS
        Microsoft.UI.Xaml.Controls.TextBox? GetAsPlatformControl()
            => Handler?.PlatformView as Microsoft.UI.Xaml.Controls.TextBox;
#endif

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

        /// <summary>
        /// Sets font properties for the entry control.
        /// </summary>
        /// <param name="font">The font to apply to the entry control.</param>
        public virtual void SetFont(Alternet.Drawing.Font? font)
        {
            MauiFontInfo fi = new(font);

            FontFamily = fi.FontFamily;
            FontSize = fi.FontSize;
            FontAttributes = fi.FontAttributes;
        }

        /// <inheritdoc/>
        protected override void OnTextChanged(string oldValue, string newValue)
        {
            base.OnTextChanged(oldValue, newValue);
            TextChangedAction?.Invoke(oldValue, newValue);
        }

        /// <inheritdoc/>
        public virtual void RaiseSystemColorsChanged()
        {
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
}
