using System;
using System.ComponentModel;

using Alternet.Drawing;
using Alternet.UI.Extensions;

using SkiaSharp;

namespace Alternet.UI
{
    /// <summary>
    /// Represents a picture box control for displaying an image.
    /// </summary>
    /// <remarks>
    /// Set the <see cref="Image"/> property to the Image you want to display.
    /// </remarks>
    [DefaultProperty("Image")]
    [DefaultBindingProperty("Image")]
    [ControlCategory(KnownControlCategory.Common)]
    public partial class PictureBox : HiddenGenericBorder, IValidatorReporter
    {
        /// <summary>
        /// Gets or sets default value of the <see cref="AbstractControl.ParentBackColor"/>
        /// for the <see cref="PictureBox"/> control.
        /// </summary>
        public static bool DefaultParentBackColor = true;

        /// <summary>
        /// Gets or sets default value of the <see cref="AbstractControl.ParentForeColor"/>
        /// for the <see cref="PictureBox"/> control.
        /// </summary>
        public static bool DefaultParentForeColor = true;

        private readonly ImageDrawable primitive = new();
        private bool textVisible = false;
        private bool isTransparent = true;
        private TemplateControls.RichToolTipTemplate? toolTipTemplate;
        private Action? clickAction;
        private ThemedColor? svgColor;

        /// <summary>
        /// Initializes a new instance of the <see cref="PictureBox"/> class.
        /// </summary>
        /// <param name="parent">Parent of the control.</param>
        public PictureBox(AbstractControl parent)
            : this()
        {
            Parent = parent;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PictureBox"/> class with the specified image.
        /// </summary>
        /// <param name="image">The image to display in the picture box.</param>
        public PictureBox(Image image)
            : this()
        {
            Image = image;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PictureBox"/> class.
        /// </summary>
        public PictureBox()
        {
            ParentBackColor = DefaultParentBackColor;
            ParentForeColor = DefaultParentForeColor;
        }

        /// <summary>
        /// Occurs when the <see cref="Image"/> property changes.
        /// </summary>
        public event EventHandler? ImageChanged;

        /// <summary>
        /// Gets or sets a value indicating whether the control is transparent. Default is true.
        /// When true, the control's background is not drawn, allowing the parent control's
        /// background to show through. When false, the control's background
        /// is drawn normally. In both states, the control's border is drawn if applicable.
        /// </summary>
        /// <remarks>Setting this property to a new value will trigger a redraw of the object.</remarks>
        public virtual bool IsTransparent
        {
            get
            {
                return isTransparent;
            }

            set
            {
                if (isTransparent == value)
                    return;
                isTransparent = value;
                Invalidate();
            }
        }

        /// <inheritdoc/>
        public override ControlColorMode? ColorMode
        {
            get => base.ColorMode;
            set
            {
                if (ColorMode == value) return;
                base.ColorMode = value;
                primitive.ResetCachedImages();
            }
        }

        /// <summary>
        /// Gets or sets the horizontal corner radius for rounded corners.
        /// </summary>
        public virtual float CornerRadiusX
        {
            get
            {
                return primitive.CornerRadiusX;
            }

            set
            {
                if (primitive.CornerRadiusX == value)
                    return;
                primitive.CornerRadiusX = value;
                if (UseCornerRadius)
                    Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets the vertical corner radius for rounded corners.
        /// </summary>
        public virtual float CornerRadiusY
        {
            get
            {
                return primitive.CornerRadiusY;
            }

            set
            {
                if (primitive.CornerRadiusY == value)
                    return;
                primitive.CornerRadiusY = value;
                if (UseCornerRadius)
                    Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the image should be painted with round corners.
        /// </summary>
        public virtual bool UseCornerRadius
        {
            get
            {
                return primitive.UseCornerRadius;
            }
            set
            {
                if (primitive.UseCornerRadius == value)
                    return;
                primitive.UseCornerRadius = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets <see cref="Action"/> which will be executed when
        /// this control is clicked by the user.
        /// </summary>
        [Browsable(false)]
        public virtual Action? ClickAction
        {
            get => clickAction;
            set
            {
                clickAction = value;
            }
        }

        /// <summary>
        /// Gets or sets whether to display text in the control.
        /// </summary>
        public virtual bool TextVisible
        {
            get
            {
                return textVisible;
            }

            set
            {
                if (textVisible == value)
                    return;
                textVisible = value;
                PerformLayoutAndInvalidate();
            }
        }

        /// <inheritdoc/>
        [DefaultValue("")]
        public override string Text
        {
            get
            {
                return base.Text;
            }

            set
            {
                if (base.Text == value)
                    return;
                base.Text = value;
                if (!ImageVisible)
                    PerformLayoutAndInvalidate();
            }
        }

        /// <summary>
        /// Gets or sets the image that is displayed by <see cref="PictureBox"/>.
        /// </summary>
        [DefaultValue(null)]
        public virtual Image? Image
        {
            get
            {
                return StateObjects?.Images?.GetObjectOrNull(VisualControlState.Normal);
            }

            set
            {
                if (Image == value)
                {
                    if (ImageVisible)
                        Invalidate();
                    return;
                }

                StateObjects ??= new();
                StateObjects.ImageSets = null;
                StateObjects.Images ??= new();
                StateObjects.Images.Normal = value;
                RaiseImageChanged(EventArgs.Empty);
                if (ImageVisible)
                    PerformLayoutAndInvalidate();
            }
        }

        /// <summary>
        /// Gets or sets the SVG image associated with this object.
        /// </summary>
        [DefaultValue(null)]
        public virtual SvgImage? SvgImage
        {
            get => primitive.SvgImage;

            set
            {
                if (primitive.SvgImage == value)
                    return;
                primitive.SvgImage = value;
                RaiseImageChanged(EventArgs.Empty);
                if (ImageVisible)
                    PerformLayoutAndInvalidate();
            }
        }

        /// <summary>
        /// Gets or sets the SVG image to draw when the mouse is hovered over the control.
        /// In order for the hovered SVG image to be displayed,
        /// the <see cref="AbstractControl.RefreshOnStateChanged"/> property must be set to true.
        /// </summary>
        [Browsable(false)]
        [DefaultValue(null)]
        public virtual SvgImage? HoveredSvgImage
        {
            get => primitive.HoveredSvgImage;

            set
            {
                if (primitive.HoveredSvgImage == value)
                    return;
                primitive.HoveredSvgImage = value;
                RaiseImageChanged(EventArgs.Empty);
                if (ImageVisible)
                    PerformLayoutAndInvalidate();
            }
        }

        /// <summary>
        /// Gets or sets the size of the SVG image in pixels.
        /// </summary>
        /// <remarks>Changing this property triggers a layout update and redraw of the associated image if
        /// it is visible.</remarks>
        public virtual int? SvgSize
        {
            get => primitive.SvgSize;

            set
            {
                if (primitive.SvgSize == value)
                    return;
                primitive.SvgSize = value;
                RaiseImageChanged(EventArgs.Empty);
                if (ImageVisible)
                    PerformLayoutAndInvalidate();
            }
        }

        /// <summary>
        /// Gets or sets the SVG color.
        /// </summary>
        /// <remarks>Setting this property triggers an invalidation of the control
        /// if the image is visible.</remarks>
        public virtual ThemedColor? SvgColor
        {
            get => svgColor;

            set
            {
                if (svgColor == value)
                    return;
                svgColor = value;
                RaiseImageChanged(EventArgs.Empty);
                if (ImageVisible)
                    Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets the disabled image that is displayed by <see cref="PictureBox"/>.
        /// </summary>
        public virtual Image? DisabledImage
        {
            get
            {
                return StateObjects?.Images?.GetObjectOrNull(VisualControlState.Disabled);
            }

            set
            {
                if (DisabledImage == value)
                    return;
                StateObjects ??= new();
                StateObjects.ImageSets = null;
                StateObjects.Images ??= new();
                StateObjects.Images.Disabled = value;
                RaiseImageChanged(EventArgs.Empty);
                if (ImageVisible && !Enabled)
                    PerformLayoutAndInvalidate();
            }
        }

        /// <summary>
        /// Gets or sets the rotation and flip transformation to apply to the image. This property allows for
        /// rotating and flipping the image in various ways, such as rotating
        /// 90 degrees clockwise or flipping horizontally.
        /// </summary>
        public virtual RotateFlipType? RotateFlip
        {
            get => primitive.RotateFlip;
            set
            {
                if (primitive.RotateFlip == value) return;
                primitive.RotateFlip = value;

                var image = primitive.GetImage(this, IsDarkBackground);

                if (image is not null && ImageVisible)
                {
                    if (!image.Size.IsSquare)
                        PerformLayoutAndInvalidate();
                    else
                        Invalidate();
                }
            }
        }

        /// <inheritdoc/>
        public override bool Visible
        {
            get => base.Visible;

            set
            {
                base.Visible = value;
            }
        }

        /// <inheritdoc cref="AbstractControl.Background"/>
        [Browsable(true)]
        public override Brush? Background
        {
            get => base.Background;
            set
            {
                base.Background = value;
            }
        }

        /// <summary>
        /// Gets <see cref="Graphics"/> for the <see cref="Image"/> on which
        /// you can paint. If <see cref="Image"/> is null returns dummy canvas.
        /// </summary>
        [Browsable(false)]
        public virtual Graphics Canvas
        {
            get
            {
                return Image?.GetDrawingContext() ?? MeasureCanvas;
            }
        }

        /// <summary>
        /// Gets or sets whether image is centered horizontally and vertically.
        /// </summary>
        [Browsable(false)]
        public virtual bool IsImageCentered
        {
            get
            {
                return CenterVert && CenterHorz;
            }

            set
            {
                if (IsImageCentered == value)
                    return;
                primitive.CenterHorz = value;
                primitive.CenterVert = value;
                if (ImageVisible)
                    Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets vertical alignment of the image in the control.
        /// This property is used when image is not stretched.
        /// Only top, center, bottom alignment is supported.
        /// </summary>
        public virtual VerticalAlignment ImageVertAlign
        {
            get
            {
                return primitive.VerticalAlignment;
            }

            set
            {
                if (primitive.VerticalAlignment == value)
                    return;
                primitive.VerticalAlignment = value;
                if (ImageVisible)
                    Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets horizontal alignment of the image in the control.
        /// This property is used when image is not stretched.
        /// Only left, center, right alignment is supported.
        /// </summary>
        public virtual HorizontalAlignment ImageHorzAlign
        {
            get
            {
                return primitive.HorizontalAlignment;
            }

            set
            {
                if (primitive.HorizontalAlignment == value)
                    return;
                primitive.HorizontalAlignment = value;
                if (ImageVisible)
                    Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets whether to center image vertically in the control rectangle.
        /// Default is <c>true</c>. This property is used when image is not stretched.
        /// </summary>
        [Browsable(false)]
        public virtual bool CenterVert
        {
            get
            {
                return primitive.CenterVert;
            }

            set
            {
                if (primitive.CenterVert == value)
                    return;
                primitive.CenterVert = value;
                if (ImageVisible)
                    Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets whether to center image horizontally in the control rectangle.
        /// Default is <c>true</c>. This property is used when image is not stretched.
        /// </summary>
        [Browsable(false)]
        public virtual bool CenterHorz
        {
            get
            {
                return primitive.CenterHorz;
            }

            set
            {
                if (primitive.CenterHorz == value)
                    return;
                primitive.CenterHorz = value;
                if (ImageVisible)
                    Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether to draw image stretched
        /// to the size of the control.
        /// </summary>
        public virtual bool ImageStretch
        {
            get
            {
                return primitive.Stretch;
            }

            set
            {
                if (primitive.Stretch == value)
                    return;
                primitive.Stretch = value;
                if (ImageVisible)
                    Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether to draw image.
        /// </summary>
        public virtual bool ImageVisible
        {
            get
            {
                return primitive.Visible;
            }

            set
            {
                if (primitive.Visible == value)
                    return;
                primitive.Visible = value;
                PerformLayoutAndInvalidate();
            }
        }

        /// <summary>
        /// Gets or sets the <see cref="ImageSet"/> that is displayed by <see cref="PictureBox"/>.
        /// </summary>
        [Browsable(false)]
        public virtual ImageSet? ImageSet
        {
            get
            {
                return StateObjects?.ImageSets?.GetObjectOrNull(VisualControlState.Normal);
            }

            set
            {
                if (ImageSet == value)
                    return;
                StateObjects ??= new();
                StateObjects.Images = null;
                StateObjects.ImageSets ??= new();
                StateObjects.ImageSets.Normal = value;
                RaiseImageChanged(EventArgs.Empty);
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets the <see cref="ImageSet"/> that is displayed by <see cref="PictureBox"/>.
        /// </summary>
        [Browsable(false)]
        public virtual ImageSet? DisabledImageSet
        {
            get
            {
                return StateObjects?.ImageSets?.GetObjectOrNull(VisualControlState.Disabled);
            }

            set
            {
                if (DisabledImageSet == value)
                    return;
                StateObjects ??= new();
                StateObjects.Images = null;
                StateObjects.ImageSets ??= new();
                StateObjects.ImageSets.Disabled = value;
                RaiseImageChanged(EventArgs.Empty);
                Invalidate();
            }
        }

        /// <inheritdoc/>
        public override Thickness Padding
        {
            get => base.Padding;
            set
            {
                if (Padding == value)
                    return;
                base.Padding = value;
                Invalidate();
            }
        }

        internal ImageDrawable Primitive => primitive;

        void IValidatorReporter.SetErrorStatus(object? sender, bool showError, string? errorText)
        {
            ToolTip = errorText ?? string.Empty;
            ImageVisible = showError;
        }

        /// <summary>
        /// Sets image from <see cref="MessageBoxSvg"/> using the specified
        /// <see cref="MessageBoxIcon"/>.
        /// </summary>
        /// <param name="icon">Icon index to set.</param>
        /// <param name="size">Svg image size.</param>
        public virtual bool SetIcon(MessageBoxIcon icon, int size)
        {
            bool hasImage = false;

            DoInsideLayout(() =>
            {
                ClearImage();
                var svg = MessageBoxSvg.GetImage(icon);
                var iconImage = svg?.AsNormal(size, IsDarkBackground);
                ImageSet = iconImage;
                hasImage = iconImage != null;
            });

            return hasImage;
        }

        /// <summary>
        /// Sets the image for the tooltip using the specified tooltip parameters.
        /// </summary>
        /// <param name="toolTip">The parameters that define the content and appearance of the tooltip image. Cannot be null.</param>
        public virtual PictureBox SetImageFrom(RichToolTipParams toolTip)
        {
            DoInsideLayout(() =>
            {
                ClearImage();

                if (toolTipTemplate == null)
                {
                    toolTipTemplate = new();
                    toolTipTemplate.Parent = this;
                }

                var asImage = RichToolTip.CreateToolTipImage(toolTipTemplate, toolTip, IsDarkBackground);
                Image = asImage;
            });

            return this;
        }

        /// <summary>
        /// Sets the image of the PictureBox from the specified template, optionally using a custom background color.
        /// </summary>
        /// <remarks>If a background color is provided, it overrides the template's default background
        /// color for both the image and the PictureBox background. This method clears any existing image before setting
        /// the new one.</remarks>
        /// <param name="template">The template control from which to generate the image. Cannot be null.</param>
        /// <param name="backColor">An optional background color to use when rendering the template.
        /// If null, the template's default background color is used.</param>
        /// <returns>The current PictureBox instance with the updated image.</returns>
        public virtual PictureBox SetImageFrom(TemplateControl template, ThemedColor? backColor = null)
        {
            template.Visible = false;
            template.Parent = this;

            try
            {
                DoInsideLayout(() =>
                {
                    ClearImage();

                    backColor ??= template.BackgroundColor;

                    var asImage = TemplateUtils.GetTemplateAsImage(template, backColor);

                    Image = asImage;

                    if (backColor is not null)
                    {
                        BackgroundColor = backColor;
                    }
                });
            }
            finally
            {
                template.Parent = null;
            }

            return this;
        }

        /// <summary>
        /// Clears the current image and image set from the control, resetting it to a state with no visual content.
        /// </summary>
        public virtual void ClearImage()
        {
            if (StateObjects != null)
            {
                StateObjects.Images = null;
                StateObjects.ImageSets = null;
                StateObjects.SvgImages = null;
            }

            primitive.SvgImage = null;
            primitive.Icon = null;
        }

        /// <summary>
        /// Raises the <see cref="ImageChanged"/> event and calls
        /// <see cref="OnImageChanged(EventArgs)"/>.
        /// </summary>
        /// <param name="e">An <see cref="EventArgs"/> that contains the event
        /// data.</param>
        public void RaiseImageChanged(EventArgs e)
        {
            if (DisposingOrDisposed)
                return;
            UpdatePrimitiveImage();
            OnImageChanged(e);
            ImageChanged?.Invoke(this, e);
        }

        /// <summary>
        /// Helper method which allows to draw on <see cref="SKCanvas"/>.
        /// </summary>
        /// <param name="action">Draw action with <see cref="SKCanvas"/> and size parameters.</param>
        /// <param name="backgroundColor">Color to fill background. Optional.</param>
        public virtual void Draw(Action<SKCanvas, int, int> action, Color? backgroundColor = null)
        {
            RectI rect = (0, 0, PixelFromDip(Width), PixelFromDip(Height));

            SKBitmap bitmap = new(rect.Width, rect.Height);

            SKCanvas canvas = new(bitmap);

            if (backgroundColor is not null)
                canvas.Clear(backgroundColor);

            action(canvas, rect.Width, rect.Height);

            var image = (Image)bitmap;
            Image = image;
        }

        /// <inheritdoc/>
        protected override SizeD GetPreferredSizeInternal(PreferredSizeContext context)
        {
            var suggestedSize = SuggestedSize;

            var widthSpecified = !Coord.IsNaN(suggestedSize.Width);
            var heightSpecified = !Coord.IsNaN(suggestedSize.Height);

            if (widthSpecified && heightSpecified)
                return suggestedSize;

            var result = GetImageAndTextSize();

            if (widthSpecified)
                result.Width = suggestedSize.Width;

            if (heightSpecified)
                result.Height = suggestedSize.Height;

            if (!result.AnyIsEmptyOrNegative)
                return result + Padding.Size;

            return base.GetPreferredSizeInternal(context);
        }

        /// <inheritdoc/>
        public override void DefaultPaint(PaintEventArgs e)
        {
            var flags = IsTransparent ? DrawDefaultBackgroundFlags.DrawBorder
                : DrawDefaultBackgroundFlags.DrawBorderAndBackground;

            DrawBorderAndBackground(e, flags);

            if (TextVisible)
            {
                var rect = e.ClientRectangle;
                var dc = e.Graphics;
                var state = VisualState;

                var color = StateObjects?.Colors?.GetObjectOrNull(state)?.ForegroundColor;
                var origin = rect.Location;

                if (CenterHorz || CenterVert)
                {
                    var textSize = GetTextPreferredSize();
                    var textRect = new RectD(rect.Location, textSize);
                    var alignedRect = textRect.CenterIn(rect, CenterHorz, CenterVert);
                    origin = alignedRect.Location;
                }

                color ??= RealForegroundColor;

                dc.DrawText(
                    Text ?? string.Empty,
                    origin,
                    Font ?? UI.AbstractControl.DefaultFont,
                    color.GetColor(this),
                    Color.Empty);
            }
            else
            {
                DrawDefaultImage(e);
            }
        }

        /// <summary>
        /// Sets the SVG image, along with optional size and color, for the associated primitive.
        /// </summary>
        /// <remarks>This method updates the SVG image and its associated properties for the primitive.
        /// If the image visibility is enabled, the layout is recalculated
        /// and the display is invalidated.</remarks>
        /// <param name="svg">The <see cref="SvgImage"/> to be applied.
        /// Can be <see langword="null"/> to clear the current SVG image.</param>
        /// <param name="size">The optional size of the SVG image.
        /// If <see langword="null"/>, the default size is used.</param>
        /// <param name="color">The optional color to apply to the SVG image.
        /// If <see langword="null"/>, the default color is used.</param>
        public virtual void SetSvgImage(SvgImage? svg, int? size = null, Color? color = null)
        {
            ClearImage();
            primitive.SvgImage = svg;
            primitive.SvgSize = size;
            primitive.SvgColor = color;
            RaiseImageChanged(EventArgs.Empty);
            if (ImageVisible)
                PerformLayoutAndInvalidate();
        }

        /// <summary>
        /// Sets the icon as the image for the control.
        /// </summary>
        /// <param name="icon">The icon to be set.</param>
        /// <param name="sizeFallbackOptions">The options to use when
        /// the specified icon size is not available.</param>
        public virtual void SetIconAsImage(IconSet? icon, ImageSizeFallbackOptions? sizeFallbackOptions = null)
        {
            PerformLayoutAndInvalidate(() =>
            {
                ClearImage();
                primitive.Icon = icon;
                primitive.SizeFallbackOptions = sizeFallbackOptions;
                RaiseImageChanged(EventArgs.Empty);
                if (ImageVisible)
                    PerformLayoutAndInvalidate();
            });
        }

        /// <summary>
        /// Paints image in the default style.
        /// </summary>
        /// <param name="e">Paint arguments.</param>
        public void DrawDefaultImage(PaintEventArgs e)
        {
            var rect = e.ClientRectangle;
            var dc = e.Graphics;
            DrawDefaultImage(dc, rect);
        }

        /// <summary>
        /// Gets size of the image.
        /// </summary>
        public SizeD GetImagePreferredSize()
        {
            return primitive.GetPreferredSize(this);
        }

        /// <summary>
        /// Paints image in the default style.
        /// </summary>
        public virtual void DrawDefaultImage(Graphics dc, RectD rect)
        {
            var primitive = Primitive;
            var state = VisualState;
            UpdatePrimitiveImage();
            primitive.VisualState = Enabled ? state : VisualControlState.Disabled;

            primitive.Bounds = (rect.Location + Padding.LeftTop, rect.Size - Padding.Size);
            primitive.SvgColor = SvgColor?.GetColor(this);
            primitive.Draw(this, dc);
        }

        /// <inheritdoc/>
        protected override void OnSystemColorsChanged(EventArgs e)
        {
            base.OnSystemColorsChanged(e);
            primitive.ResetCachedImages();
        }

        /// <summary>
        /// Called when the value of the <see cref="Image"/> property changes.
        /// </summary>
        /// <param name="e">An <see cref="EventArgs"/> that contains the event
        /// data.</param>
        protected virtual void OnImageChanged(EventArgs e)
        {
        }

        /// <inheritdoc/>
        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
        }

        /// <inheritdoc/>
        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
        }

        /// <summary>
        /// Gets size of the image and text.
        /// </summary>
        /// <returns></returns>
        protected virtual SizeD GetImageAndTextSize()
        {
            SizeD result;

            if (TextVisible)
            {
                result = GetTextPreferredSize();
            }
            else
            {
                result = GetImagePreferredSize();
            }

            return result;
        }

        /// <summary>
        /// Gets size of the text.
        /// </summary>
        /// <returns></returns>
        protected virtual SizeD GetTextPreferredSize()
        {
            var text = Text;
            if (text == null)
                return new SizeD();

            var result = MeasureCanvas.GetTextExtent(text, Font ?? UI.AbstractControl.DefaultFont);
            return result;
        }

        /// <inheritdoc/>
        protected override void OnMouseLeftButtonDown(MouseEventArgs e)
        {
            if (DisposingOrDisposed)
                return;
            base.OnMouseLeftButtonDown(e);

            if (Enabled)
            {
                clickAction?.Invoke();
            }
        }

        /// <summary>
        /// Updates the internal graphic primitive's image and image set
        /// based on the specified visual control state.
        /// </summary>
        /// <remarks>If the specified state does not have an associated
        /// image, the default image is used.
        /// The method also updates the image set for the primitive
        /// if one is available for the given state.</remarks>
        protected virtual void UpdatePrimitiveImage()
        {
            primitive.Images = StateObjects?.Images;
            primitive.Image = Image;
            primitive.ImageSets = StateObjects?.ImageSets;
        }
    }
}