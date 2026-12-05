using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Alternet.Drawing;

namespace Alternet.UI
{
    /// <summary>
    /// Represents a method that updates the parameters used for drawing a label.
    /// </summary>
    /// <remarks>This delegate is typically used to modify or configure
    /// the drawing parameters for a label
    /// before rendering. The changes made to the <paramref name="prm"/> parameter will
    /// directly affect the label's appearance.</remarks>
    /// <param name="prm">A reference to a <see cref="Graphics.DrawLabelParams"/>
    /// structure containing the parameters to be updated.</param>
    public delegate void UpdateDrawLabelParamsDelegate(ref Graphics.DrawLabelParams prm);

    /// <summary>
    /// Represents a text label control.
    /// </summary>
    /// <remarks>
    /// <see cref="Label" /> controls are typically used to provide descriptive text
    /// for a control.
    /// For example, you can use a <see cref="Label" /> to add descriptive text for
    /// a <see cref="TextBox"/> control to inform the
    /// user about the type of data expected in the control.
    /// <see cref="Label" /> controls can also be used
    /// to add descriptive text to a <see cref="Window"/> to provide the user
    /// with helpful information.
    /// For example, you can add a <see cref="Label" /> to the top of a
    /// <see cref="Window"/> that provides instructions
    /// to the user on how to input data in the controls on the form.
    /// <see cref="Label" /> controls can be
    /// also used to display run time information on the status of an application.
    /// For example,
    /// you can add a <see cref="Label" /> control to a form to display the status
    /// of each file as a list of files is processed.
    /// </remarks>
    [DefaultProperty("Text")]
    [DefaultBindingProperty("Text")]
    [ControlCategory(KnownControlCategory.Common)]
    public partial class Label : HiddenGenericBorder, IControlAndLabel
    {
        /// <summary>
        /// Gets or sets whether to show debug corners when control is painted.
        /// </summary>
        public static new bool ShowDebugCorners = false;

        private string? textPrefix;
        private string? textSuffix;
        private string? textFormat;

        private Coord? maxTextWidth;
        private Coord? minTextWidth;

        private Graphics.DrawLabelParams prm;
        private DrawLabelFlags drawLabelFlags;

        private HVAlignment alignment;
        private VerticalAlignment? imageVerticalAlignment;
        private HorizontalAlignment? imageHorizontalAlignment;

        private bool isVerticalText;
        private bool wordWrap;
        private bool lineWrap;
        private bool imageVisible = true;
        private bool isTransparent = true;
        private string? emptyTextHint;
        private VerticalTextDirection? vertDirection;
        private bool isPassword;
        private bool textTransparent;
        private bool textVisible = true;
        private ThemedColor? svgColor;
        private int? svgSize;
        private HorizontalAlignment? textElementHorizontalAlignment;
        private VerticalAlignment? textElementVerticalAlignment;

        /// <summary>
        /// Initializes a new instance of the <see cref="Label"/> class
        /// with the specified parent control.
        /// </summary>
        /// <param name="parent">Parent of the control.</param>
        public Label(AbstractControl parent)
            : this()
        {
            Parent = parent;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Label"/> class
        /// with the specified text.
        /// </summary>
        /// <param name="text">Value of the text property.</param>
        public Label(string? text)
            : this()
        {
            Text = text ?? string.Empty;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Label"/> class
        /// with the specified text and parent control.
        /// </summary>
        /// <param name="text">Text displayed on this label.</param>
        /// <param name="parent">Parent of the control.</param>
        public Label(Control parent, string text)
            : this()
        {
            Text = text ?? string.Empty;
            Parent = parent;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Label"/> class with the specified text lines.
        /// This constructor allows you to create a label with multiple lines of text,
        /// which will be separated by new line characters. Also this constructor
        /// turns on word wrapping by default.
        /// </summary>
        /// <param name="text">A collection of strings representing the lines of text
        /// to be displayed in the label. Each element in the collection
        /// represents a separate line.</param>
        public Label(IEnumerable<string> text)
            : this()
        {
            WordWrap = true;
            Text = string.Join(Environment.NewLine, text);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Label"/> class with
        /// the specified parent control and text content.
        /// </summary>
        /// <param name="parent">The parent control that will contain this label.
        /// Cannot be <see langword="null"/>.</param>
        /// <param name="text">A collection of strings representing the text content of the label.
        /// Each string in the collection will be displayed as a separate line.</param>
        public Label(Control parent, IEnumerable<string> text)
            : this(text)
        {
            Parent = parent;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Label"/> class.
        /// </summary>
        public Label()
        {
            AutoPadding = false;
            HorizontalAlignment = HorizontalAlignment.Left;
            ParentBackColor = true;
            ParentForeColor = true;
            CanSelect = false;
            TabStop = false;
        }

        /// <summary>
        /// Occurs before the text is drawn.
        /// </summary>
        public event EventHandler? BeforeDrawText;

        /// <summary>
        /// Occurs after the text is drawn.
        /// </summary>
        public event EventHandler? AfterDrawText;

        /// <summary>
        /// Occurs when the <see cref="Image"/> property changes.
        /// </summary>
        public event EventHandler? ImageChanged;

        /// <summary>
        /// Gets or sets the delegate used to update drawing parameters for label rendering.
        /// </summary>
        /// <remarks>Assign this property to customize how label drawing parameters are updated before
        /// rendering. If not set, default behavior is used.</remarks>
        public virtual UpdateDrawLabelParamsDelegate? UpdateDrawParamsAction { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the text in the label is visible.
        /// </summary>
        public virtual bool TextVisible
        {
            get => textVisible;
            set
            {
                if (textVisible == value)
                    return;
                textVisible = value;
                PerformLayoutAndInvalidate();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the text in the label is visible.
        /// </summary>
        public virtual bool TextTransparent
        {
            get
            {
                return textTransparent;
            }

            set
            {
                if (textTransparent == value)
                    return;
                textTransparent = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets the flags that control label drawing behavior.
        /// </summary>
        /// <remarks>Changing this property updates the layout and redraws the control. Use these flags to
        /// customize how labels are rendered.</remarks>
        [Browsable(false)]
        public virtual DrawLabelFlags DrawLabelFlags
        {
            get
            {
                return drawLabelFlags;
            }

            set
            {
                if (drawLabelFlags == value)
                    return;
                drawLabelFlags = value;
                PerformLayoutAndInvalidate();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the text in the control is shown as a password.
        /// </summary>
        [Browsable(false)]
        public virtual bool IsPassword
        {
            get
            {
                return isPassword;
            }

            set
            {
                if (isPassword == value)
                    return;
                isPassword = value;
                PerformLayoutAndInvalidate();
            }
        }

        /// <summary>
        /// Implemented for the compatibility with the legacy code. Always returns true.
        /// </summary>
        [Browsable(false)]
        [DefaultValue(true)]
        public virtual bool AutoSize
        {
            get
            {
                return true;
            }

            set
            {
            }
        }

        /// <summary>
        /// Gets the parameters used to control label drawing behavior for the graphics context.
        /// This is a read-only property that provides access to the current
        /// label drawing parameters, which include
        /// information such as text alignment, word wrap settings, and other
        /// rendering options. Do not modify the returned
        /// object directly; instead, use the
        /// <see cref="UpdateDrawLabelParams(UpdateDrawLabelParamsDelegate)"/> method
        /// to update the drawing parameters safely.
        /// </summary>
        [Browsable(false)]
        public Graphics.DrawLabelParams DrawParameters
        {
            get => prm;
        }

        /// <summary>
        /// Gets or sets a value indicating whether text measurement operations use a bold font style.
        /// </summary>
        /// <remarks>When enabled, text measurements will reflect the dimensions of bold text, which may
        /// affect layout calculations. Changing this property triggers a layout update.</remarks>
        [Browsable(false)]
        public virtual bool MeasureTextAsBold
        {
            get => drawLabelFlags.HasFlag(DrawLabelFlags.MeasureTextAsBold);
            set
            {
                if (MeasureTextAsBold == value)
                    return;
                if (value)
                    drawLabelFlags |= DrawLabelFlags.MeasureTextAsBold;
                else
                    drawLabelFlags &= ~DrawLabelFlags.MeasureTextAsBold;
                PerformLayoutAndInvalidate();
            }
        }

        /// <summary>
        /// Gets or sets an empty text hint that is displayed when the label's text is empty.
        /// </summary>
        public virtual string? EmptyTextHint
        {
            get => emptyTextHint;

            set
            {
                if (emptyTextHint == value)
                    return;
                emptyTextHint = value;

                if (Text.Length == 0)
                    PerformLayoutAndInvalidate();
            }
        }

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

        /// <summary>
        /// Gets or sets whether text is word wrapped in order to fit label in the parent's
        /// client area. Default is False. This is different from <see cref="NewLineWrap"/> property,
        /// which breaks text at new line characters. <see cref="WordWrap"/> wraps text at word boundaries.
        /// </summary>
        public virtual bool WordWrap
        {
            get => wordWrap;
            set
            {
                if (wordWrap == value)
                    return;
                wordWrap = value;
                PerformLayoutAndInvalidate();
            }
        }

        /// <summary>
        /// Gets or sets whether text is line wrapped in order to fit label
        /// in the parent's client area. Default is False.
        /// This is different from <see cref="WordWrap"/> property, which wraps text at word boundaries.
        /// <see cref="NewLineWrap"/> breaks text at new line characters.
        /// </summary>
        public virtual bool NewLineWrap
        {
            get => lineWrap;
            set
            {
                if (lineWrap == value)
                    return;
                lineWrap = value;
                PerformLayoutAndInvalidate();
            }
        }

        AbstractControl IControlAndLabel.Label => this;

        AbstractControl IControlAndLabel.MainControl => this;

        /// <inheritdoc/>
        public override bool ParentBackColor
        {
            get => base.ParentBackColor;
            set
            {
                base.ParentBackColor = value;
            }
        }

        /// <inheritdoc/>
        public override ThemedColor? BackgroundColor
        {
            get => base.BackgroundColor;
            set
            {
                base.BackgroundColor = value;
            }
        }

        /// <summary>
        /// Gets or sets maximal width of text in the control.
        /// </summary>
        /// <remarks>
        /// Wraps <see cref="AbstractControl.Text"/> so that each of its lines becomes at most width
        /// dips wide if possible (the lines are broken at words boundaries so it
        /// might not be the case if words are too long).
        /// </remarks>
        /// <remarks>
        /// If width is negative or null, no wrapping is done. Note that this width is not
        /// necessarily the total width of the control, since a padding for the
        /// border (depending on the controls border style) may be added.
        /// </remarks>
        public virtual Coord? MaxTextWidth
        {
            get
            {
                return maxTextWidth;
            }

            set
            {
                if (value <= 0)
                    value = null;
                if (maxTextWidth == value)
                    return;
                maxTextWidth = value;
                PerformLayoutAndInvalidate();
            }
        }

        /// <summary>
        /// Gets or sets text prefix.
        /// </summary>
        /// <remarks>
        /// Value of this property is shown at the beginning of the text
        /// when control is painted.
        /// </remarks>
        public virtual string? TextPrefix
        {
            get
            {
                return textPrefix;
            }

            set
            {
                if (textPrefix == value)
                    return;
                textPrefix = value;
                PerformLayoutAndInvalidate();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the text should be rendered vertically.
        /// </summary>
        /// <remarks>
        /// When this property is set, the layout is refreshed to reflect the vertical text orientation.
        /// </remarks>
        public virtual bool IsVerticalText
        {
            get => isVerticalText;
            set
            {
                if (isVerticalText == value)
                    return;
                isVerticalText = value;
                PerformLayoutAndInvalidate();
            }
        }

        /// <summary>
        /// Gets or sets the direction in which vertical text should be drawn.
        /// If not specified, the default direction is used
        /// (specified in <see cref="Graphics.DefaultVertTextDirection"/>).
        /// This property is relevant only when <see cref="IsVerticalText"/> is set to <see langword="true"/>.
        /// </summary>
        public virtual VerticalTextDirection? VertDirection
        {
            get => vertDirection;

            set
            {
                if (vertDirection == value)
                    return;
                vertDirection = value;
                if (IsVerticalText)
                    PerformLayoutAndInvalidate();
            }
        }

        /// <summary>
        /// Gets or sets text format.
        /// </summary>
        /// <remarks>
        /// This property is used to format text with
        /// <see cref="string.Format(string, object)"/> before
        /// it is displayed. Sample of the format: Hello, {0}.
        /// </remarks>
        public virtual string? TextFormat
        {
            get
            {
                return textFormat;
            }

            set
            {
                if (textFormat == value)
                    return;
                textFormat = value;
                PerformLayoutAndInvalidate();
            }
        }

        /// <summary>
        /// Gets or sets text suffix.
        /// </summary>
        /// <remarks>
        /// Value of this property is shown at the end of the text
        /// when control is painted.
        /// </remarks>
        public virtual string? TextSuffix
        {
            get
            {
                return textSuffix;
            }

            set
            {
                if (textSuffix == value)
                    return;
                textSuffix = value;
                PerformLayoutAndInvalidate();
            }
        }

        /// <summary>
        /// Gets or sets alignment of the text.
        /// </summary>
        [Browsable(false)]
        public HVAlignment TextAlignment
        {
            get
            {
                return alignment;
            }

            set
            {
                if (alignment == value)
                    return;
                alignment = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets horizontal alignment of the text element within the elements block.
        /// </summary>
        [Browsable(false)]
        public virtual HorizontalAlignment? TextElementHorizontalAlignment
        {
            get => textElementHorizontalAlignment;
            set
            {
                if (textElementHorizontalAlignment == value)
                    return;
                textElementHorizontalAlignment = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets vertical alignment of the text element within the elements block.
        /// </summary>
        [Browsable(false)]
        public virtual VerticalAlignment? TextElementVerticalAlignment
        {
            get => textElementVerticalAlignment;
            set
            {
                if (textElementVerticalAlignment == value)
                    return;
                textElementVerticalAlignment = value;
                Invalidate();
            }
        }


        /// <summary>
        /// Gets or sets vertical alignment of the text.
        /// </summary>
        public VerticalAlignment TextAlignmentVertical
        {
            get
            {
                return alignment.Vertical;
            }

            set
            {
                if (alignment.Vertical == value)
                    return;
                alignment = new(alignment.Horizontal, value);
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets horizontal alignment of the text.
        /// </summary>
        public HorizontalAlignment TextAlignmentHorizontal
        {
            get
            {
                return alignment.Horizontal;
            }

            set
            {
                if (alignment.Horizontal == value)
                    return;
                alignment = new(value, alignment.Vertical);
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

        /// <summary>
        /// Gets or sets the minimum width of the text, in dips.
        /// </summary>
        /// <remarks>Setting this property triggers a layout update
        /// and invalidates the control.</remarks>
        public virtual Coord? MinTextWidth
        {
            get
            {
                return minTextWidth;
            }

            set
            {
                if (value <= 0)
                    value = null;
                if (minTextWidth == value)
                    return;
                minTextWidth = value;
                PerformLayoutAndInvalidate();
            }
        }

        /// <summary>
        /// Gets or sets the vertical alignment of the image.
        /// </summary>
        public virtual VerticalAlignment? ImageVerticalAlignment
        {
            get => imageVerticalAlignment;

            set
            {
                if (imageVerticalAlignment == value)
                    return;
                imageVerticalAlignment = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets the horizontal alignment of the image.
        /// </summary>
        public virtual HorizontalAlignment? ImageHorizontalAlignment
        {
            get => imageHorizontalAlignment;

            set
            {
                if (imageHorizontalAlignment == value)
                    return;
                imageHorizontalAlignment = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets the image that is displayed near the text.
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
                    return;
                StateObjects ??= new();
                StateObjects.Images ??= new();
                StateObjects.Images.Normal = value;
                RaiseImageChanged(EventArgs.Empty);
                PerformLayoutAndInvalidate();
            }
        }

        /// <summary>
        /// Gets or sets the SVG image that is displayed near the text.
        /// </summary>
        [DefaultValue(null)]
        public virtual SvgImage? SvgImage
        {
            get
            {
                return StateObjects?.SvgImages?.GetObjectOrNull(VisualControlState.Normal);
            }

            set
            {
                if (SvgImage == value)
                    return;
                StateObjects ??= new();
                StateObjects.SvgImages ??= new();
                StateObjects.SvgImages.Normal = value;
                RaiseImageChanged(EventArgs.Empty);
                PerformLayoutAndInvalidate();
            }
        }

        /// <summary>
        /// Gets or sets the SVG color.
        /// </summary>
        /// <remarks>Setting this property triggers an invalidation of the control
        /// if the image is visible.</remarks>
        [Browsable(false)]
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
        /// Gets or sets the size of the SVG image in pixels.
        /// </summary>
        /// <remarks>Changing this property triggers a layout update and redraw of the associated image if
        /// it is visible.</remarks>
        [Browsable(false)]
        public virtual int? SvgSize
        {
            get => svgSize;

            set
            {
                if (svgSize == value)
                    return;
                svgSize = value;
                RaiseImageChanged(EventArgs.Empty);
                if (ImageVisible)
                    PerformLayoutAndInvalidate();
            }
        }

        /// <summary>
        /// Gets or sets the disabled image that is displayed near the text.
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
                StateObjects.Images ??= new();
                StateObjects.Images.Disabled = value;
                RaiseImageChanged(EventArgs.Empty);
                PerformLayoutAndInvalidate();
            }
        }

        /// <summary>
        /// Gets a value indicating whether this control has an image that is visible.
        /// </summary>
        [Browsable(false)]
        public virtual bool HasVisibleImage
        {
            get
            {
                return ImageVisible && HasImage;
            }
        }

        /// <summary>
        /// Gets a value indicating whether an image is associated with the current instance.
        /// </summary>
        [Browsable(false)]
        public virtual bool HasImage
        {
            get
            {
                return Image is not null;
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether to draw image.
        /// </summary>
        public virtual bool ImageVisible
        {
            get
            {
                return imageVisible;
            }

            set
            {
                if (imageVisible == value)
                    return;
                imageVisible = value;
                PerformLayoutAndInvalidate();
            }
        }

        [Browsable(false)]
        internal new LayoutStyle? Layout
        {
            get => base.Layout;
        }

        /// <summary>
        /// Raises the <see cref="ImageChanged"/> event and calls
        /// <see cref="OnImageChanged(EventArgs)"/>.
        /// </summary>
        /// <param name="e">An <see cref="EventArgs"/> that contains the event
        /// data.</param>
        public void RaiseImageChanged(EventArgs e)
        {
            OnImageChanged(e);
            ImageChanged?.Invoke(this, e);
        }

        /// <summary>
        /// Changes visual style of the control to look like <see cref="LinkLabel"/>.
        /// </summary>
        public virtual void MakeAsLinkLabel()
        {
            IsUnderline = true;
            ParentForeColor = false;
            ForegroundColor = LinkLabel.DefaultNormalColor ?? ThemedColors.Blue;
            Cursor = Cursors.Hand;
        }

        /// <summary>
        /// Sets the images for the control.
        /// </summary>
        /// <param name="image">The normal image to display.</param>
        /// <param name="disabledImage">The image to display when disabled.</param>
        public virtual void SetImages(Image? image, Image? disabledImage)
        {
            PerformLayoutAndInvalidate(() =>
            {
                Image = image;
                DisabledImage = disabledImage;
            });
        }

        /// <summary>
        /// Draws text in the default style.
        /// </summary>
        /// <param name="dc">Drawing context.</param>
        /// <param name="foreColor">Foreground color of the text.</param>
        /// <param name="font">Text font.</param>
        /// <param name="backColor">Background color of the text.</param>
        /// <param name="rect">Rectangle to draw in.</param>
        public virtual RectD DrawDefaultText(
            Graphics dc,
            RectD rect,
            ThemedColor? foreColor = null,
            ThemedColor? backColor = null,
            Font? font = null)
        {
            var state = VisualState;
            RectD paddedRect = (
                rect.Location + Padding.LeftTop,
                rect.Size - Padding.Size);

            var labelImage = GetImage(state);
            var labelText = TextVisible ? GetFormattedText() : string.Empty;

            if (labelImage is null && labelText == string.Empty)
                return RectD.Empty;

            var labelFont = font ?? GetLabelFont(state);

            var labelForeColor = (foreColor ?? GetLabelForeColor(state));
            var labelBackColor = (backColor ?? GetLabelBackColor(state));

            labelText = GetWithoutMnemonicMarkers(labelText, out var mnemonicCharIndex);

            if (WordWrap)
            {
                labelText = DrawingUtils.GetWrappedText(
                    labelText, 
                    wordWrap: true,
                    paddedRect.Width,
                    minTextWidth,
                    maxTextWidth,
                    labelFont,
                    dc);
            }

            bool isDark = IsDarkBackground;

            var realForeColor = labelForeColor.GetColor(isDark);

            if (TextTransparent)
            {
                realForeColor = Color.Empty;
            }

            prm = new(
                labelText,
                labelFont,
                foreColor: realForeColor,
                backColor: labelBackColor.GetColor(isDark),
                labelImage,
                paddedRect,
                alignment,
                mnemonicCharIndex);

            prm.MinTextWidth = minTextWidth;
            prm.IsVerticalText = isVerticalText;
            prm.VertDirection = vertDirection;
            prm.Visible = realForeColor != Color.Empty;
            prm.Flags = drawLabelFlags;

            if (WordWrap || NewLineWrap)
                prm.Flags |= DrawLabelFlags.TextHasNewLineChars;

            prm.ImageVerticalAlignment = imageVerticalAlignment;
            prm.ImageHorizontalAlignment = imageHorizontalAlignment;
            prm.TextElementHorizontalAlignment = textElementHorizontalAlignment;
            prm.TextElementVerticalAlignment = textElementVerticalAlignment;
            prm.DrawDebugCorners = ShowDebugCorners;

            var result = DrawDefaultText(dc);
            return result;
        }

        /// <summary>
        /// Sets the default combo box image for the control.
        /// </summary>
        public virtual void SetDefaultComboBoxImage(CoordAndUnit? size = null)
        {
            SetSvgImage(
                ControlAndButton.DefaultBtnComboBoxSvg,
                KnownButton.TextBoxCombo,
                size);
        }

        /// <summary>
        /// Sets the SVG image for the control.
        /// </summary>
        /// <param name="svg">The SVG image to be set. If null, known button image will be used.</param>
        /// <param name="btn">The known button type. If null, svg image should be specified.</param>
        /// <param name="size">The optional size for the image.
        /// If not specified, the default size for the SVG image would be used.</param>
        public virtual void SetSvgImage(
            SvgImage? svg,
            KnownButton? btn,
            CoordAndUnit? size = null)
        {
            if (svg is null)
            {
                if (btn is null)
                {
                    SvgImage = null;
                }
                else
                {
                    var info = KnownButtons.GetInfo(btn.Value);
                    SvgImage = info?.SvgImage;
                }
            }
            else
            {
                SvgImage = svg;
            }            
        }

        /// <summary>
        /// Draws text in the default style using the specified parameters.
        /// </summary>
        /// <param name="dc">Drawing context.</param>
        /// <returns></returns>
        public virtual RectD DrawDefaultText(Graphics dc)
        {
            BeforeDrawText?.Invoke(this, EventArgs.Empty);
            UpdateDrawParamsAction?.Invoke(ref prm);

            if (TextTransparent)
            {
                prm.ForegroundColor = Color.Empty;
            }

            var result = dc.DrawLabel(ref prm);
            AfterDrawText?.Invoke(this, EventArgs.Empty);
            return result;
        }

        /// <summary>
        /// Gets image for the specified control state.
        /// </summary>
        /// <param name="state"></param>
        /// <returns></returns>
        public virtual Image? GetImage(VisualControlState state = VisualControlState.Normal)
        {
            if (!ImageVisible)
                return null;

            var isDark = IsDarkBackground;
            var sz = SvgSize ?? ToolBarUtils.GetDefaultImageSize(this).Width;

            Image? GetImageInternal(VisualControlState? state = null)
            {
                state ??= VisualState;

                Image? image = null;

                if (SvgImage is not null)
                {
                    if (SvgColor is null)
                        image = SvgImage.AsNormalImage(sz, isDark);
                    else
                        image = SvgImage.ImageWithColor(sz, SvgColor?.GetColor(this));
                }

                image ??= StateObjects?.Images?.GetObjectOrNull(state.Value) ?? Image;

                return image;
            }

            Image? GetDisabledImageInternal()
            {
                var image = SvgImage?.AsDisabledImage(sz, isDark);
                image ??= DisabledImage;
                image ??= GetImageInternal(VisualControlState.Normal)?.ToGrayScaleCached();
                return image;
            }

            if (Enabled)
            {
                return GetImageInternal();
            }
            else
            {
                return GetDisabledImageInternal();
            }
        }

        /// <inheritdoc/>
        public override void DefaultPaint(PaintEventArgs e)
        {
            e.ClientRectangle = ClientRectangle;

            var flags = IsTransparent ? DrawDefaultBackgroundFlags.DrawBorder
                : DrawDefaultBackgroundFlags.DrawBorderAndBackground;

            DrawBorderAndBackground(e, flags);

            var rect = e.ClientRectangle;
            var dc = e.Graphics;

            if (HasBorder)
            {
                var borderwidth = BorderWidth;
                rect = rect.DeflatedWithPadding(borderwidth);
            }

            DrawDefaultText(dc, rect);
            DefaultPaintDebug(e);
        }

        /// <summary>
        /// Updates the parameters used for drawing labels by invoking the specified delegate.
        /// </summary>
        /// <param name="updateParams">A delegate that modifies the label drawing parameters.
        /// If <see langword="null"/>, no update is performed.</param>
        /// <remarks>You can use it inside the <see cref="BeforeDrawText"/> event.</remarks>
        public virtual void UpdateDrawLabelParams(UpdateDrawLabelParamsDelegate? updateParams)
        {
            updateParams?.Invoke(ref prm);
        }

        /// <summary>
        /// Gets formatted text with <see cref="TextSuffix"/> and <see cref="TextPrefix"/>.
        /// This method returns the text to be displayed on the label.
        /// </summary>
        /// <returns></returns>
        public virtual string GetFormattedText()
        {
            var result = Internal(out var isEmptyTextHint);

            if (IsPassword && !isEmptyTextHint)
            {
                result = new string(CharUtils.DefaultPasswordChar, result.Length);
            }

            return result;

            string Internal(out bool isEmptyTextHint)
            {
#pragma warning disable
                var image = GetImage();
#pragma warning restore
                var labelText = Text;

                if (labelText.Length > 0)
                {
                    var prefix = TextPrefix;
                    var result = $"{prefix}{labelText}{TextSuffix}" ?? string.Empty;
                    if (textFormat is not null)
                        result = string.Format(textFormat, result);
                    isEmptyTextHint = false;
                    return result;
                }

                labelText = EmptyTextHint ?? string.Empty;
                isEmptyTextHint = true;

                if (labelText.Length == 0)
                    return StringUtils.OneSpace;
                return labelText;
            }
        }

        /// <summary>
        /// Calculates the size of the formatted text based on the specified font.
        /// </summary>
        /// <remarks>This method measures the size of the text after applying any formatting.
        /// If no font is provided, the default font for the normal visual state is used.</remarks>
        /// <param name="font">The font to use for measuring the text. If null,
        /// the default label font for the normal visual state is used.</param>
        /// <param name="availableSize">The available size for the formatted text. If null,
        /// a default size of half the maximum value is used.</param>
        /// <returns>A <see cref="SizeD"/> representing the width and height
        /// of the formatted text.</returns>
        public virtual SizeD GetFormattedTextSize(Font? font = null, SizeD? availableSize = null)
        {
            var size = availableSize ?? SizeD.HalfOfMaxValue;

            if (size.AnyIsEmptyOrNegative)
                return SizeD.Empty;

            var result = GetDefaultPreferredSize(
                        size,
                        withPadding: true,
                        (size) =>
                        {
                            var measured = DrawDefaultText(
                                MeasureCanvas,
                                rect: (PointD.Empty, size),
                                foreColor: ExactColors.Empty,
                                backColor: null,
                                font: font ?? GetLabelFont(VisualControlState.Normal));
                            return measured.Size;
                        });

            result = result.Ceiling();

            return result;
        }

        /// <inheritdoc/>
        protected override SizeD GetPreferredSizeInternal(PreferredSizeContext context)
        {
            return GetFormattedTextSize(null, context.AvailableSize);
        }

        /// <summary>
        /// Calculates the width of the right side of the label, including any suffix elements.
        /// </summary>
        /// <remarks>The width is determined by the greater of the last suffix element's measured width
        /// and its minimum width.
        /// If <paramref name="remeasure"/> is <see langword="true"/>, the label parameters will
        /// be remeasured before the calculation.</remarks>
        /// <param name="remeasure">A value indicating whether to remeasure the label parameters
        /// before calculating the width.</param>
        /// <returns>The width of the right side of the label, including the width
        /// of the last suffix element. Returns 0 if there are no suffix elements.</returns>
        public virtual Coord GetRightSideWidth(bool remeasure)
        {
            var prm = GetLastUsedDrawLabelParams(remeasure);
            if (prm.SuffixElements is null)
                return 0;
            var last = prm.SuffixElements[prm.SuffixElements.Length - 1];
            var lastWidth = last.GetSize(MeasureCanvas).Width;
            lastWidth = Math.Max(lastWidth, last.MinWidth);
            return lastWidth;
        }

        /// <summary>
        /// Retrieves the most recently used parameters for drawing and measuring a label.
        /// </summary>
        /// <returns>The last used <see cref="Graphics.DrawLabelParams"/> instance.
        /// This object contains the settings used for
        /// the most recent label drawing operation.</returns>
        public Graphics.DrawLabelParams GetLastUsedDrawLabelParams(bool remeasure)
        {
            if (remeasure)
            {
                GetPreferredSize(SizeD.MaxCoord);
            }

            return prm;
        }

        /// <summary>
        /// Sets the word wrap property of the label and returns the label instance.
        /// This method is a convenient alias for setting the <see cref="WordWrap"/> property.
        /// This method is useful for chaining calls when you want to set the word wrap property
        /// and perform other operations on the label in a fluent manner.
        /// </summary>
        /// <param name="value">A value indicating whether word wrap should be enabled.</param>
        /// <returns>The current label instance.</returns>
        public Label SetWordWrap(bool value)
        {
            WordWrap = value;
            return this;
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
        protected override void OnAfterParentSizeChanged(object? sender, HandledEventArgs e)
        {
            base.OnAfterParentSizeChanged(sender, e);
        }

        /// <inheritdoc/>
        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);
        }

        /// <inheritdoc/>
        protected override ThemedColor GetLabelForeColor(VisualControlState state)
        {
            if (Text.Length == 0)
                return IsEnabled ? DefaultColors.EmptyTextHintColor : ThemedColors.GrayText;
            return base.GetLabelForeColor(state);
        }

        /// <inheritdoc/>
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
        }

        /// <inheritdoc/>
        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            PerformLayoutAndInvalidate();
        }

        /// <inheritdoc/>
        protected override void OnSystemColorsChanged(EventArgs e)
        {
            base.OnSystemColorsChanged(e);
        }

        /// <inheritdoc/>
        protected override void OnVisualStateChanged(EventArgs e)
        {
            base.OnVisualStateChanged(e);
        }

        [Conditional("DEBUG")]
        private new void DefaultPaintDebug(PaintEventArgs e)
        {
            if (ShowDebugCorners)
                BorderSettings.DrawDesignCorners(e.Graphics, e.ClientRectangle, IsDarkBackground);
        }
    }
    
    /// <summary>
    /// Represents a label with bold text style.
    /// </summary>
    public partial class BoldLabel : Label
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BoldLabel"/> class with bold text style.
        /// </summary>
        public BoldLabel()
        {
            IsBold = true;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BoldLabel"/> class with the specified text.
        /// </summary>
        /// <param name="text">The text to display in the label.</param>
        public BoldLabel(string text)
            : base(text)
        {
            IsBold = true;
        }
    }
}
