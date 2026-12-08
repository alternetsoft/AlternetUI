using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Alternet.Drawing;

using Microsoft.Maui.Controls;

namespace Alternet.Maui
{
    /// <summary>
    /// Represents a color picker view that allows the user to select a color from a list of colors.
    /// </summary>
    public partial class ColorPickerView : ImageButton, Alternet.UI.IRaiseSystemColorsChanged
    {
        private Alternet.UI.PopupColorListBox? popup;

        private Alternet.Drawing.Color? selectedColor = Alternet.Drawing.Color.Black;

        /// <summary>
        /// Initializes a new instance of the <see cref="ColorPickerView"/> class.
        /// </summary>
        public ColorPickerView()
        {
            HeightRequest = 32;
            Clicked += OnClicked;

            UpdateColorImage();
        }

        /// <summary>
        /// Occurs when the selected index of the color picker changes.
        /// </summary>
        public event EventHandler? SelectedIndexChanged;

        /// <summary>
        /// Gets or sets the selected color.
        /// </summary>
        public virtual Alternet.Drawing.Color? SelectedColor
        {
            get => selectedColor;
            set
            {
                if (selectedColor != value)
                {
                    selectedColor = value;
                    UpdateColorImage();
                    SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        /// <summary>
        /// Gets the popup color list box.
        /// </summary>
        public Alternet.UI.PopupColorListBox Popup => popup ??= CreatePopup();

        /// <summary>
        /// Adds the specified color to the list if it is not already present.
        /// </summary>
        /// <param name="color">The color to add.</param>
        /// <returns>The index of the color in the list.</returns>
        public virtual int AddIfMissing(Color? color)
        {
            if (color is null)
            {
                return -1;
            }

            var index = GetColorIndex(color);
            if (index < 0)
                index = AddColor(color);

            return index;
        }

        /// <summary>
        /// Ensures the specified color is added to the list and selects it.
        /// </summary>
        /// <param name="color">The color to add and select.</param>
        public virtual void EnsureAddedAndSelect(Color? color)
        {
            var index = AddIfMissing(color);
            if (index >= 0)
                SelectedColor = color;
        }

        /// <summary>
        /// Gets the index of the specified color in the list of colors.
        /// </summary>
        /// <param name="color">The color to find the index of.</param>
        /// <returns>The index of the specified color, or -1 if the color is not found.</returns>
        public virtual int GetColorIndex(Color? color)
        {
            if (color is null)
                return -1;

            for (int i = 0; i < Popup.MainControl.Items.Count; i++)
            {
                var value = Popup.MainControl.Items[i].Value;

                if (value is not Color itemColor)
                    continue;

                if (itemColor.AsStruct == color.AsStruct)
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>
        /// Clears list of the colors.
        /// </summary>
        public virtual void ClearColors()
        {
            Popup.MainControl.Items.Clear();
        }

        /// <summary>
        /// Adds color to the list of colors.
        /// </summary>
        /// <param name="color">Color to add.</param>
        /// <param name="title">Optional title for the color.</param>
        /// <returns>The index of the added color in the list.</returns>
        public virtual int AddColor(Color color, string? title = null)
        {
            Popup.MainControl.AddColor(color, title);
            return Popup.MainControl.Items.Count - 1;
        }

        /// <summary>
        /// Adds default colors from the specified color categories.
        /// </summary>
        /// <param name="cats">Color categories.</param>
        public virtual void AddDefaultColors(KnownColorCategory[]? cats = null)
        {
            cats ??= [KnownColorCategory.Standard, KnownColorCategory.Web];

            var knownColors = Color.GetKnownColors(cats);

            foreach (var item in knownColors)
            {
                AddColor(item);
            }
        }

        /// <inheritdoc/>
        public virtual void RaiseSystemColorsChanged()
        {
            UpdateColorImage();
        }

        /// <summary>
        /// Creates the popup color list box.
        /// </summary>
        /// <returns>The created popup color list box.</returns>
        protected virtual Alternet.UI.PopupColorListBox CreatePopup()
        {
            var popup = new Alternet.UI.PopupColorListBox();
            popup.AfterHide += OnPopupAfterHide;
            return popup;
        }

        /// <summary>
        /// Handles the AfterHide event of the popup color list box.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected virtual void OnPopupAfterHide(object? sender, EventArgs e)
        {
            if (popup?.PopupResult != UI.ModalResult.Accepted)
                return;
            SelectedColor = popup.MainControl.Value;
        }

        /// <summary>
        /// Handles the Clicked event of the control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected virtual void OnClicked(object? sender, EventArgs e)
        {
            Popup.MainControl.Value = SelectedColor;

            Popup.ShowPopup(null, UI.HVDropDownAlignment.Center);

            Dispatcher.Dispatch(() =>
            {
                var ctrl = Popup.MainControl;

                if (ctrl.SelectedIndex.HasValue)
                    ctrl.EnsureVisible(ctrl.SelectedIndex.Value + 2);
                else
                    ctrl.EnsureVisible(0);

                if (ctrl.Items.Count - 1 == ctrl.SelectedIndex)
                {
                    ctrl.ScrollAfterLastRow();
                }
            });
        }

        /// <summary>
        /// Updates the color image displayed on the control based on the selected color and system colors.
        /// </summary>
        protected virtual void UpdateColorImage()
        {
            int size = SimpleToolBarView.GetDefaultImageSize();

            var color = selectedColor ?? Alternet.Drawing.Color.Transparent;

            var borderColor = Alternet.UI.App.IsDark
                ? Alternet.Drawing.Color.FromArgb(0xFF, 0x33, 0x33, 0x33)
                : Alternet.Drawing.Color.FromArgb(0xFF, 0xDD, 0xDD, 0xDD);

            var scaleFactor = Alternet.UI.Display.MaxScaleFactor;

            var image = color.AsImageWithBorder(size, scaleFactor, borderColor, DrawingShapeType.Circle);

            var imageSource = Alternet.UI.MauiUtils.ImageSourceFromImage(image);

            this.Source = imageSource;
        }
    }
}