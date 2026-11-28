using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alternet.UI
{
    /// <summary>
    /// Implements multiline text editor.
    /// </summary>
    [ControlCategory(KnownControlCategory.Common)]
    public partial class MultilineTextBox : TextBox
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MultilineTextBox"/> class.
        /// </summary>
        /// <param name="parent">Parent of the control.</param>
        public MultilineTextBox(AbstractControl parent)
            : this()
        {
            Parent = parent;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MultilineTextBox"/> class.
        /// </summary>
        public MultilineTextBox()
        {
            WantTab = true;
            base.Multiline = true;
        }

        /// <summary>
        /// Always returns <c>false</c>.
        /// </summary>
        public override bool CanUserPaint => false;

        /// <summary>
        /// Always returns <c>true</c>.
        /// </summary>
        public override bool Multiline
        {
            get => true;

            set
            {
            }
        }

        /// <summary>
        /// Saves text of the control to a file using <see cref="SaveFileDialog"/>.
        /// User is prompted to select a file name and location for saving the text.
        /// </summary>
        public virtual void SaveFileWithDialog()
        {
            var dlg = SaveFileDialog.Default;
            dlg.Reset();
            dlg.Filter = FileMaskUtils.FileDialogFilterTextAndAllFiles;
            dlg.ShowAsync(() =>
            {
                var fileName = dlg.FileName;

                if (string.IsNullOrEmpty(fileName))
                    return;

                File.WriteAllText(fileName, Text);
            });
        }

        /// <summary>
        /// Opens file with text content using <see cref="OpenFileDialog"/> and sets the
        /// text of the control to the content of the file.
        /// User is prompted to select a file name and location for opening the text file.
        /// </summary>
        public virtual void OpenFileWithDialog()
        {
            var dlg = OpenFileDialog.Default;
            dlg.Reset();
            dlg.Filter = FileMaskUtils.FileDialogFilterTextAndAllFiles;
            dlg.ShowAsync(() =>
            {
                var fileName = dlg.FileName;

                if (string.IsNullOrEmpty(fileName))
                    return;

                string text = File.ReadAllText(fileName);
                Text = text;
            });
        }
    }
}
