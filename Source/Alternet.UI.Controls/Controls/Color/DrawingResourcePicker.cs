using System;
using System.ComponentModel;

using Alternet.Drawing;
using Alternet.UI.Extensions;
using Alternet.UI.Localization;

namespace Alternet.UI
{
    /// <summary>
    /// Implements <see cref="SpeedButton"/> for editing of the <see cref="ThemedDrawingResource"/> values.
    /// In the editor, the <see cref="ThemedDrawingResource"/>
    /// value can be changed by selecting an item from the list box.
    /// Item image is painted using the <see cref="ThemedDrawingResource"/> value.
    /// <see cref="ThemedDrawingResource"/> can be defined by a brush, pen, or color.
    /// </summary>
    [ControlCategory(KnownControlCategory.Editors)]
    public partial class DrawingResourcePicker : SpeedButton
    {
        /// <summary>
        /// Gets or sets the default value indicating whether to show the drop-down image.
        /// </summary>
        public static bool DefaultShowDropDownImage = true;

        /// <summary>
        /// Gets or sets the default left padding for the text displayed in the control.
        /// </summary>
        public static float DefaultTextLeftPadding = 7;

        /// <summary>
        /// Gets or sets the default right padding for the text displayed in the control.
        /// </summary>
        public static float DefaultTextRightPadding = 7;

        /// <summary>
        /// Gets or sets default shape of the item image.
        /// </summary>
        public static DrawingShapeType? DefaultValueImageShape = DrawingShapeType.Circle;

        /// <summary>
        /// Gets or sets whether to assign default control colors
        /// in the constructor. Default is <c>true</c>.
        /// </summary>
        public static bool DefaultUseControlColors = true;

        private IThemedDrawingResource? data;
        private SizeD valueImageSize = SpeedColorButton.DefaultColorImageSizeDips;
        private PopupColorListBox? popupWindow;
        private ClickActionKind actionKind = ClickActionKind.ShowPopup;
        private ClickActionKind longTapAction = ClickActionKind.None;
        private DrawingShapeType? valueImageShape = DefaultValueImageShape;
        private ThemedColor? valueImageBorder;
        private bool useFontSizeAsValueImageSize = true;

        private SpeedButton? gearButton;
        private SpeedButton? clearButton;
        private string popupWindowTitle;

        /// <summary>
        /// Initializes a new instance of the <see cref="DrawingResourcePicker"/> class.
        /// </summary>
        /// <param name="parent">Parent of the control.</param>
        public DrawingResourcePicker(AbstractControl parent)
            : this()
        {
            Parent = parent;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DrawingResourcePicker"/> class.
        /// </summary>
        public DrawingResourcePicker()
        {
            popupWindowTitle = CommonStrings.Default.WindowTitleSelectValue;
            TextVisible = true;
            ShowComboBoxImageAtRight(DefaultShowDropDownImage);
            ClickTrigger = ClickTriggerKind.MouseDown;
            UseTheme = DefaultThemes.Picker;
            UseControlColors(DefaultUseControlColors);
            Label.Padding = Label.Padding.WithLeftRight(DefaultTextLeftPadding, DefaultTextRightPadding);
            OnValueImageChanged(false);
            base.Text = StringUtils.OneSpace;
        }

        /// <summary>
        /// Occurs when <see cref="Value"/> property is changed.
        /// </summary>
        public event EventHandler? ValueChanged;

        /// <summary>
        /// Occurs when the gear button of the picker is clicked.
        /// </summary>
        public event EventHandler<HandledEventArgs>? GearButtonClick;

        /// <summary>
        /// Occurs when the clear button of the picker is clicked.
        /// </summary>
        public event EventHandler<HandledEventArgs>? ClearButtonClick;

        /// <summary>
        /// Gets or sets the title of the popup window.
        /// </summary>
        public virtual string PopupWindowTitle
        {
            get
            {
                return popupWindowTitle;
            }

            set
            {
                if (popupWindowTitle == value)
                    return;
                popupWindowTitle = value;
                if (IsPopupWindowCreated)
                    PopupWindow.Title = popupWindowTitle;
            }
        }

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
        /// Gets a value indicating whether the popup window is created.
        /// </summary>
        [Browsable(false)]
        public bool IsPopupWindowCreated => popupWindow is not null;

        /// <summary>
        /// Gets or sets a value indicating whether to close the popup window when the gear button is clicked.
        /// </summary>
        [Browsable(false)]
        public virtual bool ClosePopupOnGearButton { get; set; } = true;

        /// <summary>
        /// Gets or sets a value indicating whether to close the popup window when the clear button is clicked.
        /// </summary>
        [Browsable(false)]
        public virtual bool ClosePopupOnClearButton { get; set; } = true;

        /// <summary>
        /// Gets the gear button of the picker.
        /// Use <see cref="RequireGearButton"/> method to create and add the gear button
        /// to the toolbar of the popup window.
        /// </summary>
        [Browsable(false)]
        public SpeedButton? GearButton => gearButton;

        /// <summary>
        /// Gets the clear button of the picker.
        /// Use <see cref="RequireClearButton"/> method to create and add the clear button
        /// to the toolbar of the popup window.
        /// </summary>
        [Browsable(false)]
        public SpeedButton? ClearButton => clearButton;

        /// <summary>
        /// Enumerates possible actions when the user clicks on the button.
        /// </summary>
        public enum ClickActionKind
        {
            /// <summary>
            /// Popup with <see cref="ColorListBox"/> is shown when button is clicked.
            /// </summary>
            ShowPopup,

            /// <summary>
            /// No action is performed when button is clicked.
            /// </summary>
            None,
        }

        /// <summary>
        /// Gets or sets the border color of the value image.
        /// </summary>
        [Browsable(false)]
        public virtual ThemedColor? ValueImageBorder
        {
            get => valueImageBorder;
            set
            {
                if (value == valueImageBorder)
                    return;
                valueImageBorder = value;
                OnValueImageChanged(refresh: true);
            }
        }

        /// <summary>
        /// Gets or sets the shape of the value image.
        /// </summary>
        public virtual DrawingShapeType? ValueImageShape
        {
            get => valueImageShape;
            set
            {
                if (value == valueImageShape)
                    return;
                valueImageShape = value;
                OnValueImageChanged(refresh: true);
            }
        }

        /// <summary>
        /// Gets the underlying <see cref="ColorListBox"/> control used within the popup window.
        /// </summary>
        [Browsable(false)]
        public ColorListBox ListBox
        {
            get
            {
                return PopupWindow.MainControl;
            }
        }

        /// <summary>
        /// Gets attached popup window with <see cref="ColorListBox"/>.
        /// </summary>
        [Browsable(false)]
        public virtual PopupColorListBox PopupWindow
        {
            get
            {
                if (popupWindow is null)
                {
                    popupWindow = new(defaultColors: false);
                    InitPopup(popupWindow);
                }

                return popupWindow;
            }
        }

        /// <summary>
        /// Gets or sets what happens when the user clicks this control.
        /// </summary>
        public virtual ClickActionKind ActionKind
        {
            get
            {
                return actionKind;
            }

            set
            {
                if (actionKind == value)
                    return;
                actionKind = value;
            }
        }

        /// <summary>
        /// Gets or sets whether to show popup window with <see cref="ColorListBox"/> when
        /// control is clicked.
        /// </summary>
        [Browsable(false)]
        public virtual bool ShowPopupWindow
        {
            get => actionKind == ClickActionKind.ShowPopup;

            set
            {
                if (ShowPopupWindow == value)
                    return;
                if (value)
                    actionKind = ClickActionKind.ShowPopup;
                else
                    actionKind = ClickActionKind.None;
            }
        }

        /// <summary>
        /// Gets or sets size of the value image in device-independent units.
        /// </summary>
        public virtual SizeD ValueImageSizeDips
        {
            get => valueImageSize;

            set
            {
                if (valueImageSize == value)
                    return;
                valueImageSize = value;
                OnValueImageChanged();
            }
        }

        /// <inheritdoc/>
        protected override string CoerceLabelText(string text)
        {
            var result = base.CoerceLabelText(text);
            return result;
        }

        /// <summary>
        /// Gets or sets selected value.
        /// </summary>
        public virtual IThemedDrawingResource? Value
        {
            get
            {
                return data;
            }

            set
            {
                if (data == value)
                    return;
                data = value;
                var s = data?.GetValue(this).Title ?? StringUtils.OneSpace;

                if (s.Length == 0)
                    s = StringUtils.OneSpace;

                base.Text = s;

                OnValueChanged(EventArgs.Empty);
                OnValueImageChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether to use the font size as the value image size.
        /// </summary>
        [Browsable(true)]
        public virtual bool UseFontSizeAsValueImageSize
        {
            get => useFontSizeAsValueImageSize;
            set
            {
                if (useFontSizeAsValueImageSize == value)
                    return;
                useFontSizeAsValueImageSize = value;
                OnValueImageChanged(refresh: true);
            }
        }

        /// <summary>
        /// Gets or sets <see cref="Value"/> as <see cref="string"/>.
        /// </summary>
        [Browsable(false)]
        public override string Text
        {
            get
            {
                return base.Text;
            }

            set
            {
            }
        }

        /// <summary>
        /// Gets or sets action to call on long tap event.
        /// </summary>
        internal virtual ClickActionKind LongTapAction
        {
            get
            {
                return longTapAction;
            }

            set
            {
                if (longTapAction == value)
                    return;
                longTapAction = value;
                CanLongTap = longTapAction != ClickActionKind.None;
            }
        }

        internal new Image? Image
        {
            get => base.Image;
            set => base.Image = value;
        }

        internal new Image? DisabledImage
        {
            get => base.DisabledImage;
            set => base.DisabledImage = value;
        }

        /// <summary>
        /// Requires the gear button to be created and added to the toolbar of the popup window.
        /// </summary>
        public virtual void RequireGearButton()
        {
            if (gearButton != null)
                return;

            gearButton = this.PopupWindow.LeftBottomToolBar.AddSpeedBtnCore(
                text: null,
                KnownSvgImages.ImgGear,
                toolTip: null,
                OnGearButtonClick);
            gearButton.UseTheme = this.PopupWindow.ButtonOk.UseTheme;
        }

        /// <summary>
        /// Requires the clear button to be created and added to the toolbar of the popup window.
        /// </summary>
        public virtual void RequireClearButton()
        {
            if (clearButton != null)
                return;

            clearButton = this.PopupWindow.LeftBottomToolBar.AddSpeedBtnCore(
                text: null,
                KnownSvgImages.ImgEraser,
                toolTip: null,
                OnClearButtonClick);
            clearButton.UseTheme = this.PopupWindow.ButtonOk.UseTheme;
        }

        /// <summary>
        /// Shows popup or does other action depending on the value of <see cref="ActionKind"/> property.
        /// Called when control is clicked.
        /// </summary>
        public virtual void ShowPopup(ClickActionKind? kind = null)
        {
            switch (kind ?? ActionKind)
            {
                case ClickActionKind.ShowPopup:
                    ShowPopup();
                    break;
            }
        }

        /// <summary>
        /// Adds drawng resource item to the list of items.
        /// </summary>
        /// <param name="value">Drawing resource value.</param>
        public virtual ListControlItem Add(IThemedDrawingResource value)
        {
            var item = ListBox.CreateItem(value, () => IsDarkBackground);
            ListBox.Add(item);
            return item;
        }

        /// <summary>
        /// Selects specified <see cref="IThemedDrawingResource"/> in the list box.
        /// </summary>
        /// <param name="newValue">The new value to select.</param>
        public virtual void Select(IThemedDrawingResource? newValue)
        {
            if (newValue is null)
            {
                PopupWindow.MainControl.SelectedIndex = null;
                return;
            }

            for (int i = 0; i < PopupWindow.MainControl.Count; i++)
            {
                var item = PopupWindow.MainControl[i];

                if (item is null)
                    continue;

                if (item.Value is IThemedDrawingResource itemResource)
                {
                    if (itemResource == newValue)
                    {
                        PopupWindow.MainControl.SelectedIndex = i;
                        return;
                    }
                }
            }

            PopupWindow.MainControl.SelectedIndex = null;
        }

        /// <summary>
        /// Shows popup.
        /// </summary>
        public virtual void ShowPopup()
        {
            if (!Enabled)
                return;

            Select(Value);
            PopupWindow.ShowPopup(this);
        }

        /// <inheritdoc/>
        protected override void OnLongTap(LongTapEventArgs e)
        {
            if (!Enabled)
                return;
            App.AddIdleTask(() =>
            {
                if (!IsDisposed)
                    ShowPopup(LongTapAction);
            });
        }

        /// <inheritdoc/>
        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);

            ShowPopup();
        }

        /// <inheritdoc/>
        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            OnValueImageChanged();
        }

        /// <summary>
        /// Fired after popup window is closed. Applies color selected in the popup window
        /// to the control.
        /// </summary>
        /// <param name="sender">Event sender.</param>
        /// <param name="e">Event arguments</param>
        protected virtual void OnPopupWindowAfterHide(object? sender, EventArgs e)
        {
            if (PopupWindow.PopupResult == ModalResult.Accepted)
            {
                Value = PopupWindow.ResultAsThemedDrawingResource;
            }
        }

        /// <inheritdoc/>
        protected override void DisposeManaged()
        {
            SafeDispose(ref popupWindow);

            base.DisposeManaged();
        }

        /// <inheritdoc/>
        public override void DefaultPaint(PaintEventArgs e)
        {
            base.DefaultPaint(e);
        }

        /// <summary>
        /// Calculates effective size of the color image.
        /// </summary>
        /// <returns>The effective size of the color image.</returns>
        public virtual SizeD EffectiveValueImageSize()
        {
            if (UseFontSizeAsValueImageSize)
            {
                var height = MeasureCanvas.GetTextExtent("Wg", RealFont).Height - 2;
                height = Math.Max(height, valueImageSize.Height);

                var width = height;
                if (ValueImageShape != DrawingShapeType.Circle)
                    width = (height / 2) * 3;

                return new SizeD(width, height);
            }

            return valueImageSize;
        }

        /// <inheritdoc/>
        protected override void OnSystemColorsChanged(EventArgs e)
        {
            OnValueImageChanged(refresh: false);
            UseControlColors(DefaultUseControlColors);
            base.OnSystemColorsChanged(e);
        }

        /// <summary>
        /// Raised when item image is changed.
        /// </summary>
        protected virtual void OnValueImageChanged(bool refresh = true)
        {
            IThemedDrawingResource? imageResource = data;

            imageResource ??= new ThemedDrawingResource(new DrawingResource(Color.Empty), new DrawingResource(Color.Empty));

            Brush? brush;

            var val = imageResource.GetValue(this);

            if (val.HasBrush)
                brush = val.Brush;
            else
                if (val.HasColor && Color.IsVisible(val.Color))
                {
                    brush = val.Color?.AsBrush;
                }
                else
                {
                    brush = null;
                }

            SetLabelImage(brush);

            if (refresh)
                Refresh();
        }

        /// <summary>
        /// Raises the <see cref="GearButton"/> click event.
        /// </summary>
        /// <param name="sender"> The source of the event. </param>
        /// <param name="e"> The <see cref="EventArgs"/> instance containing the event data. </param>
        protected virtual void OnGearButtonClick(object? sender, EventArgs e)
        {
            var handledEventArgs = new HandledEventArgs();

            GearButtonClick?.Invoke(sender, handledEventArgs);

            if (ClosePopupOnGearButton)
                PopupWindow.HidePopup(ModalResult.Canceled);
        }

        /// <summary>
        /// Raises the <see cref="ClearButton"/> click event.
        /// </summary>
        /// <param name="sender"> The source of the event. </param>
        /// <param name="e"> The <see cref="EventArgs"/> instance containing the event data. </param>
        protected virtual void OnClearButtonClick(object? sender, EventArgs e)
        {
            var handledEventArgs = new HandledEventArgs();

            ClearButtonClick?.Invoke(sender, handledEventArgs);

            if (ClosePopupOnClearButton)
                PopupWindow.HidePopup(ModalResult.Canceled);
        }

        /// <inheritdoc/>
        protected virtual void OnValueChanged(EventArgs e)
        {
            ValueChanged?.Invoke(this, e);
        }

        /// <summary>
        /// Initializes the popup window with <see cref="ColorListBox"/>.
        /// Called when the popup window is created.
        /// </summary>
        /// <param name="popup">The popup window to initialize.</param>
        protected virtual void InitPopup(PopupColorListBox popup)
        {
            popup.Title = PopupWindowTitle;
            popup.AfterHide += OnPopupWindowAfterHide;
        }

        /// <summary>
        /// Sets the image of the label based on the provided brush.
        /// </summary>
        /// <param name="brush">The brush to use for the label image.</param>
        protected virtual void SetLabelImage(Brush? brush)
        {
            Color? borderColor;

            if (brush is null)
            {
                borderColor = Color.Empty;
                brush = Color.Empty.AsBrush;
            }
            else
            {
                borderColor = (ValueImageBorder ?? ListControlItem.DefaultImageBorderColor).GetColor(this);
            }

            var image = brush.AsImageWithBorder(
                EffectiveValueImageSize(),
                ScaleFactor,
                borderColor,
                ValueImageShape);

            if (IsEnabled)
                LabelImage = image;
            else
                LabelImage = image.ToGrayScaleCached();
        }
    }
}