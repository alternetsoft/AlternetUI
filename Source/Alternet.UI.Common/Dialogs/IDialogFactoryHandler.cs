using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Alternet.Drawing;

namespace Alternet.UI
{
    /// <summary>
    /// Contains methods and properties which create system dialogs.
    /// </summary>
    public interface IDialogFactoryHandler : IDisposable
    {
        /// <summary>
        /// Creates <see cref="ISelectDirectoryDialogHandler"/> interface provider.
        /// </summary>
        /// <param name="dialog">Owner.</param>
        /// <returns></returns>
        ISelectDirectoryDialogHandler CreateSelectDirectoryDialogHandler(SelectDirectoryDialog dialog);

        /// <summary>
        /// Creates <see cref="IOpenFileDialogHandler"/> interface provider.
        /// </summary>
        /// <param name="dialog">Owner.</param>
        /// <returns></returns>
        IOpenFileDialogHandler CreateOpenFileDialogHandler(OpenFileDialog dialog);

        /// <summary>
        /// Creates <see cref="ISaveFileDialogHandler"/> interface provider.
        /// </summary>
        /// <param name="dialog">Owner.</param>
        /// <returns></returns>
        ISaveFileDialogHandler CreateSaveFileDialogHandler(SaveFileDialog dialog);

        /// <summary>
        /// Creates <see cref="IFontDialogHandler"/> interface provider.
        /// </summary>
        /// <param name="dialog">Owner.</param>
        /// <returns></returns>
        IFontDialogHandler CreateFontDialogHandler(FontDialog dialog);

        /// <summary>
        /// Creates <see cref="IColorDialogHandler"/> interface provider.
        /// </summary>
        /// <param name="dialog">Owner.</param>
        /// <returns></returns>
        IColorDialogHandler CreateColorDialogHandler(ColorDialog dialog);

        /// <inheritdoc cref="MessageBox.ShowDefault(MessageBoxInfo)"/>
        void ShowMessageBox(MessageBoxInfo info);

        /// <inheritdoc cref="DialogFactory.GetTextFromUserAsync"/>
        void GetTextFromUserAsync(TextFromUserParams prm);

        /// <inheritdoc cref="DialogFactory.GetNumberFromUserAsync"/>
        void GetNumberFromUserAsync(LongFromUserParams prm);

        /// <summary>
        /// Displays an action sheet, allowing the application user to choose from several buttons.
        /// </summary>
        /// <param name="title">Title of the displayed action sheet.
        /// Can be <see langword="null"/> to hide the title.</param>
        /// <param name="cancel">Text to be displayed in the 'Cancel' button.
        /// Can be null to hide the cancel action.</param>
        /// <param name="destruction">Text to be displayed in the 'Destruct' button.
        /// Can be <see langword="null"/> to hide the destructive option.</param>
        /// <param name="onClose">Action to be invoked when the action sheet is closed.</param>
        /// <param name="buttons">Text labels for additional buttons.</param>
        /// <returns>A <see cref="Task"/> that displays an action sheet and
        /// returns the string caption of the button pressed by the user.</returns>
        /// <remarks>Developers should be aware that Windows line endings, CR-LF,
        /// only work on Windows systems, and are incompatible with iOS and Android.
        /// A particular consequence of this is that characters that appear after a CR-LF,
        /// (For example, in the title) may not be displayed on non-Windows platforms.
        /// Developers must use the correct line endings for each of the targeted systems.</remarks>
        public bool DisplayActionSheetAsync(
            string? title,
            string? cancel,
            string? destruction,
            Action<string> onClose,
            params string[] buttons);
    }
}
