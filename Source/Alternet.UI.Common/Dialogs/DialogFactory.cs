using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Alternet.Drawing;
using Alternet.UI.Localization;

namespace Alternet.UI
{
    /// <summary>
    /// Represents a delegate that defines the signature for a method that displays a prompt to the user
    /// with a specified title and an optional default value, and invokes a callback with the user's input.
    /// </summary>
    /// <param name="title">The title of the prompt displayed to the user.</param>
    /// <param name="onApply">A callback action that is invoked with the user's input when the prompt is confirmed.
    /// The input is guaranteed to be non-null.</param>
    /// <param name="defaultValue">The default value pre-filled in the prompt. This parameter is optional
    /// and can be <see langword="null"/>.</param>
    public delegate void AskTextAsyncDelegate(string title, Action<string> onApply, string? defaultValue = default);

    /// <summary>
    /// Contains static methods which call standard dialogs.
    /// </summary>
    public static class DialogFactory
    {
        private static IDialogFactoryHandler? handler;

        /// <summary>
        /// Gets or sets <see cref="IDialogFactoryHandler"/> object used to create dialogs.
        /// </summary>
        public static IDialogFactoryHandler Handler
        {
            get
            {
                return handler ??= App.Handler.CreateDialogFactoryHandler();
            }

            set
            {
                handler = value;
            }
        }

        /// <summary>
        /// Displays an action sheet to the user with a specified title, cancel button,
        /// destruction button, and a list of buttons.
        /// </summary>
        /// <param name="title">The title of the action sheet.</param>
        /// <param name="cancel">The text for the cancel button.</param>
        /// <param name="destruction">The text for the destruction button.</param>
        /// <param name="onClose">A callback action that is invoked with the user's
        /// selection when the action sheet is closed.</param>
        /// <param name="buttons">An array of button texts to display in the action sheet.</param>
        /// <returns>A boolean value indicating whether the action sheet was successfully displayed.
        /// If <see langword="false"/>, the action sheet could not be displayed and you need to use other
        /// way to display it.</returns>
        public static bool DisplayActionSheetAsync(
                    string? title,
                    string? cancel,
                    string? destruction,
                    Action<string> onClose,
                    params string[] buttons)
        {
            return Handler.DisplayActionSheetAsync(title, cancel, destruction, onClose, buttons);
        }

        /// <summary>
        /// Displays a prompt to the user with a specified title and an optional default value,
        /// and invokes a callback with the user's input.
        /// </summary>
        /// <param name="title">The title of the prompt displayed to the user.</param>
        /// <param name="onApply">A callback action that is invoked with the user's
        /// input when the prompt is confirmed. The input is
        /// guaranteed to be non-null.</param>
        /// <param name="defaultValue">The default value pre-filled in the prompt.
        /// This parameter is optional and can be <see langword="null"/>.</param>
        public static void AskTextAsync(
            string title,
            Action<string> onApply,
            string? defaultValue = default)
        {
            TextFromUserParams prm = new()
            {
                Title = title,
                DefaultValue = defaultValue,
                OnApply = (s) =>
                {
                    if (s is not null)
                        onApply(s);
                },
            };
            GetTextFromUserAsync(prm);
        }

        /// <summary>
        /// Shows "Run terminal command" dialog.
        /// </summary>
        /// <param name="defaultValue"></param>
        public static void ShowRunTerminalCommandDlg(string? defaultValue = default)
        {
            TextFromUserParams prm = new()
            {
                Title = "Run terminal command",
                DefaultValue = defaultValue,
                OnApply = (s) =>
                {
                    if (s is null)
                        return;
                    AppUtils.OpenTerminalAndRunCommand(s);
                },
            };

            GetTextFromUserAsync(prm);
        }

        /// <summary>
        /// Shows critical message on the screen using any possible way.
        /// </summary>
        /// <param name="s">Message to show.</param>
        /// <param name="e">Exception information.</param>
        /// <param name="pressEnterToContinue">Indicates whether to prompt the user to press ENTER to continue.</param>
        public static void ShowCriticalMessage(string s, Exception? e = null, bool pressEnterToContinue = false)
        {
            try
            {
                LogUtils.DeleteLog();
                LogUtils.LogToFile(s);
                if (e is not null)
                    LogUtils.LogExceptionToFile(e);
                AppUtils.OpenLogFile();

                if (App.IsWindowsOS)
                {
                    try
                    {
                        var console = CustomWindowsConsole.Default;

                        console.BackColor = ConsoleColor.Black;
                        console.TextColor = ConsoleColor.White;
                        console.Clear();
                        console.WriteLine(s);
                        if (pressEnterToContinue)
                        {
                            Console.WriteLine($"Press ENTER to continue.");
                            Console.ReadLine();
                            Console.WriteLine($"ENTER pressed. Continuing...");
                        }
                    }
                    catch
                    {
                        AppUtils.OpenTerminalAndRunEcho(s);
                    }
                }
                else
                if (App.IsLinuxOS)
                {
                    AppUtils.OpenTerminalAndRunEcho(s);
                }
                else
                if (App.IsMacOS)
                {
                    AppUtils.OpenTerminalAndRunEcho(s);
                }
            }
            catch
            {
            }
        }

        /// <summary>
        /// Shows dialog which asks to enter the lightness value. Possible values are 0..200.
        /// </summary>
        /// <param name="defaultValue">Default value. Optional. If not specified, uses 100.</param>
        /// <param name="onApply">Action to call when 'Ok' button is pressed in the dialog.</param>
        public static void AskLightnessAsync(Action<byte> onApply, byte defaultValue = 100)
        {
            AskByteAsync("Lightness", onApply, 100, 200);
        }

        /// <summary>
        /// Shows dialog which asks to enter a <see cref="byte"/> value.
        /// </summary>
        /// <param name="title">Dialog title.</param>
        /// <param name="onApply">Action to call when 'Ok' button is pressed in the dialog.</param>
        /// <param name="defaultValue">Default value. Optional. If not specified, uses 0.</param>
        /// <param name="maxValue">Maximal value. Optional. If not specified, uses 255.</param>
        public static void AskByteAsync(
            string? title,
            Action<byte> onApply,
            byte defaultValue = 0,
            byte maxValue = 255)
        {
            ByteFromUserParams prm = new()
            {
                MaxValue = maxValue,
                Title = title,
                Message = $"{title} (0..{maxValue})",
                DefaultValue = defaultValue,
                OnApply = (v) =>
                {
                    if (v is not null)
                        onApply(Convert.ToByte(v.Value));
                },
            };

            GetNumberFromUserAsync(prm);
        }

        /// <summary>
        /// Shows dialog which asks to enter a year value. Possible values are 1..9999.
        /// </summary>
        /// <param name="onApply">Action to call when 'Ok' button is pressed in the dialog.</param>
        /// <param name="year">The year value. Optional. If not specified, uses the current year.</param>
        /// <param name="title">Dialog title. Optional. If not specified, uses a default title.</param>
        /// <param name="minValue">Minimal value. Optional. If not specified, uses 1.</param>
        /// <param name="maxValue">Maximal value. Optional. If not specified, uses 9999.</param>
        public static void AskYearAsync(
            Action<int> onApply,
            int? year = null,
            string? title = null,
            int? minValue = null,
            int? maxValue = null)
        {
            AskIntAsync(
                        title ?? BaseObject.Localized.WindowTitleSelectYear,
                        onApply,
                        year ?? DateTime.Now.Year,
                        minValue ?? DateOnly.MinValue.Year,
                        maxValue ?? DateOnly.MaxValue.Year);
        }

        /// <summary>
        /// Shows dialog which asks to enter a <see cref="byte"/> value.
        /// </summary>
        /// <param name="title">Dialog title.</param>
        /// <param name="onApply">Action to call when 'Ok' button is pressed in the dialog.</param>
        /// <param name="defaultValue">Default value. Optional. If not specified, uses 0.</param>
        /// <param name="minValue">Minimal value. Optional. If not specified, uses 0.</param>
        /// <param name="maxValue">Maximal value. Optional. If not specified, uses 255.</param>
        public static void AskIntAsync(
            string? title,
            Action<int> onApply,
            int defaultValue = 0,
            int minValue = 0,
            int maxValue = 255)
        {
            ByteFromUserParams prm = new()
            {
                MaxValue = maxValue,
                MinValue = minValue,
                Title = title,
                Message = $"{title} (0..{maxValue})",
                DefaultValue = defaultValue,
                OnApply = (v) =>
                {
                    if (v is not null)
                        onApply(Convert.ToInt32(v.Value));
                },
            };

            GetNumberFromUserAsync(prm);
        }

        /// <summary>
        /// Shows dialog which asks to enter the transparency value. Possible values are 0..255.
        /// </summary>
        /// <param name="onApply">Action to call when 'Ok' button is pressed in the dialog.</param>
        /// <param name="defaultValue">Default value.</param>
        public static void AskTransparencyAsync(Action<byte> onApply, byte defaultValue)
        {
            AskByteAsync("Transparency", onApply, defaultValue);
        }

        /// <summary>
        /// Shows dialog which asks to enter the brightness value. Possible values are 0..255.
        /// </summary>
        /// <param name="defaultValue">Default value. Optional. If not specified, uses 255.</param>
        /// <param name="onApply">Action to call when 'Ok' button is pressed in the dialog.</param>
        public static void AskBrightnessAsync(Action<byte> onApply, byte defaultValue = 255)
        {
            AskByteAsync("Brightness", onApply, defaultValue);
        }

        /// <summary>
        /// Popups a dialog box with a title, message and input box.
        /// The user may type in text and press 'OK' to return this text, or press 'Cancel'
        /// to return the empty string.
        /// </summary>
        /// <param name="prm">Dialog parameters.</param>
        public static void GetTextFromUserAsync(TextFromUserParams prm)
        {
            Handler.GetTextFromUserAsync(prm);
        }

        /// <summary>
        /// Shows a dialog asking the user for numeric input.
        /// </summary>
        /// <remarks>
        /// Minimal, maximal and default values specified in the dialog
        /// parameters must be positive.
        /// </remarks>
        /// <param name="prm">Dialog parameters.</param>
        public static void GetNumberFromUserAsync(LongFromUserParams prm)
        {
            Handler.GetNumberFromUserAsync(prm);
        }

        /// <summary>
        /// Converts a <see cref="MessageBoxButtons"/> enumeration value
        /// to an array of <see cref="KnownButton"/>
        /// values.
        /// </summary>
        /// <param name="buttons">The <see cref="MessageBoxButtons"/> value to convert.</param>
        /// <returns>An array of <see cref="KnownButton"/> values that correspond
        /// to the specified <paramref name="buttons"/>
        /// value.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if
        /// <paramref name="buttons"/> is not a valid
        /// <see cref="MessageBoxButtons"/> value.</exception>
        public static KnownButton[] ConvertButtons(MessageBoxButtons buttons)
        {
            switch (buttons)
            {
                case MessageBoxButtons.OK:
                    return new[] { KnownButton.OK };
                case MessageBoxButtons.OKCancel:
                    return new[] { KnownButton.OK, KnownButton.Cancel };
                case MessageBoxButtons.YesNoCancel:
                    return new[] { KnownButton.Yes, KnownButton.No, KnownButton.Cancel };
                case MessageBoxButtons.YesNo:
                    return new[] { KnownButton.Yes, KnownButton.No };
                case MessageBoxButtons.AbortRetryIgnore:
                    return new[] { KnownButton.Abort, KnownButton.Retry, KnownButton.Ignore };
                case MessageBoxButtons.RetryCancel:
                    return new[] { KnownButton.Retry, KnownButton.Cancel };
                default:
                    throw new ArgumentOutOfRangeException(nameof(buttons), buttons, null);
            }
        }

        /// <summary>
        /// Converts a <see cref="KnownButton"/> value to its corresponding <see cref="DialogResult"/>.
        /// </summary>
        /// <param name="button">The <see cref="KnownButton"/> value to convert.</param>
        /// <returns>A <see cref="DialogResult"/> that corresponds to the
        /// specified <paramref name="button"/>. If the button is
        /// not recognized, returns <see cref="DialogResult.None"/>.</returns>
        public static DialogResult ToDialogResult(KnownButton? button)
        {
            if (button == null)
                return DialogResult.None;

            return button.Value switch
            {
                KnownButton.OK => DialogResult.OK,
                KnownButton.Cancel => DialogResult.Cancel,
                KnownButton.Yes => DialogResult.Yes,
                KnownButton.No => DialogResult.No,
                KnownButton.Abort => DialogResult.Abort,
                KnownButton.Retry => DialogResult.Retry,
                KnownButton.Ignore => DialogResult.Ignore,
                _ => DialogResult.None,
            };
        }
    }
}
