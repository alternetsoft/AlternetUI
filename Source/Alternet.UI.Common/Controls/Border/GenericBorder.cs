using System;
using System.ComponentModel;
using System.Diagnostics;

using Alternet.Drawing;

namespace Alternet.UI
{
    /// <summary>
    /// Represents a graphical control with customizable borders, supporting individual border widths, colors, and
    /// corner radii for each side.
    /// </summary>
    /// <remarks>Use this control to display content with visually distinct borders. Border properties such as
    /// width, color, and margin can be set individually or uniformly for all sides. The control provides methods to
    /// configure which borders are visible and to reset border settings
    /// to their defaults. Padding can be automatically
    /// adjusted to accommodate border changes. Inherits from <see cref="GenericControl"/>
    /// and extends its appearance customization
    /// capabilities.</remarks>
    public partial class GenericBorder : GenericControl
    {
        /// <summary>
        /// Specifies the default corner radius in device-independent units,
        /// used for rendering the corners of panel borders. This is used only when
        /// round corners are enabled in the control and no specific corner radius is provided.
        /// </summary>
        public static float DefaultCornerRadius = 10;

        /// <summary>
        /// Gets or sets whether to show debug corners when control is painted.
        /// </summary>
        public static bool ShowDebugCorners = false;

        private Thickness borderMargin;

        /// <summary>
        /// Initializes a new instance of the <see cref="GenericBorder"/> class.
        /// </summary>
        /// <param name="parent">Parent of the control.</param>
        public GenericBorder(AbstractControl parent)
            : this()
        {
            Parent = parent;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GenericBorder"/> class.
        /// </summary>
        public GenericBorder()
        {
            TabStop = false;
            CanSelect = false;
            ParentBackColor = GetDefaultParentBackColor();
            ParentForeColor = GetDefaultParentForeColor();
            ResetBorders(invalidate: false);
        }

        /// <summary>
        /// Gets or sets the default border width for
        /// the <see cref="GenericBorder"/> control.
        /// </summary>
        /// <remarks>
        /// You can specify different widths for the left, top, bottom and right
        /// edges of the border.
        /// </remarks>
        public static Thickness DefaultBorderWidth
        {
            get => BorderSettings.Default.Width;
            set => BorderSettings.Default.Width = value;
        }

        /// <summary>
        /// Gets or sets the margin around the border.
        /// </summary>
        public virtual Thickness BorderMargin
        {
            get
            {
                return borderMargin;
            }

            set
            {
                if (borderMargin == value)
                    return;
                borderMargin = value;
                UpdatePadding();
                PerformLayout();
                Refresh();
            }
        }

        /// <inheritdoc/>
        public override ControlColorMode? ColorMode
        {
            get => base.ColorMode;
            set
            {
                base.ColorMode = value;
            }
        }

        /// <summary>
        /// Gets or sets the border width for the <see cref="GenericBorder"/> control.
        /// </summary>
        /// <remarks>
        /// You can specify different widths for the left, top, bottom and right
        /// edges of the border.
        /// </remarks>
        public virtual Thickness BorderWidth
        {
            get => NormalBorder.Width;
            set
            {
                value.ApplyMin(0);
                if (NormalBorder.Width == value)
                    return;
                NormalBorder.SetWidth(value);
                UpdatePadding();
                PerformLayout();
                Refresh();
            }
        }

        /// <inheritdoc/>
        [Browsable(true)]
        public override bool HasBorder
        {
            get => base.HasBorder;
            set
            {
                if (HasBorder == value)
                    return;
                base.HasBorder = value;
                DoInsideLayout(UpdatePadding);
            }
        }

        /// <inheritdoc cref="BorderSettings.UniformCornerRadius"/>
        [Browsable(false)]
        public virtual Coord? UniformBorderCornerRadius
        {
            get
            {
                return NormalBorder.UniformCornerRadius;
            }

            set
            {
                if (NormalBorder.UniformCornerRadius == value)
                    return;
                NormalBorder.UniformCornerRadius = value;
                Refresh();
            }
        }

        /// <inheritdoc cref="BorderSettings.UniformRadiusIsPercent"/>
        [Browsable(false)]
        public virtual bool? UniformBorderRadiusIsPercent
        {
            get
            {
                return NormalBorder.UniformRadiusIsPercent;
            }

            set
            {
                if (NormalBorder.UniformRadiusIsPercent == value)
                    return;
                NormalBorder.UniformRadiusIsPercent = value;
                Refresh();
            }
        }

        /// <summary>
        /// Gets or sets the uniform border width for the <see cref="GenericBorder"/> control.
        /// </summary>
        /// <remarks>
        /// This value is applied to all the sides. If returned value is not null,
        /// all border sides
        /// have the same settings.
        /// </remarks>
        [Browsable(true)]
        public virtual Coord? UniformBorderWidth
        {
            get
            {
                if (NormalBorder.Width.IsUniform)
                    return NormalBorder.Width.Left;
                else
                    return null;
            }

            set
            {
                value ??= 0;
                var w = new Thickness(value.Value);
                BorderWidth = w;
            }
        }

        /// <summary>
        /// Gets or sets whether <see cref="AbstractControl.Padding"/> is updated
        /// when border width or visibility is changed. Default value is True.
        /// </summary>
        [Browsable(false)]
        public virtual bool AutoPadding { get; set; } = true;

        /// <inheritdoc/>
        public override ThemedColor? BackgroundColor
        {

            get => base.BackgroundColor;

            set
            {
                base.BackgroundColor = value;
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
        /// Gets whether bottom border is visible.
        /// </summary>
        [Browsable(false)]
        public virtual bool HasVisibleBorderBottom
        {
            get
            {
                return NormalBorder.Width.Bottom > 0 && HasBorder;
            }
        }

        /// <summary>
        /// Gets whether top border is visible.
        /// </summary>
        [Browsable(false)]
        public virtual bool HasVisibleBorderTop
        {
            get
            {
                return NormalBorder.Width.Top > 0 && HasBorder;
            }
        }

        /// <summary>
        /// Gets or sets the border color for the <see cref="GenericBorder"/> control.
        /// </summary>
        /// <remarks>
        /// If this property is null, <see cref="ColorUtils.GetDefaultBorderColor(bool)"/> is used
        /// for the border color.
        /// </remarks>
        public virtual ThemedColor? BorderColor
        {
            get
            {
                return NormalBorder.Color ?? DefaultColors.BorderColor;
            }

            set
            {
                if (value == null)
                {
                    NormalBorder.Color = DefaultColors.BorderColor;
                }
                else
                    NormalBorder.Color = value;
                Refresh();
            }
        }

        /// <summary>
        /// Gets or sets individual border side settings in the normal visual state.
        /// </summary>
        [Browsable(false)]
        public virtual BorderSettings NormalBorder
        {
            get
            {
                Borders ??= new();
                return Borders.Normal ??= new(BorderSettings.Default);
            }

            set
            {
                Borders ??= new();
                if (value == null)
                    Borders.Normal?.Assign(BorderSettings.Default);
                else
                    Borders.Normal?.Assign(value);
            }
        }

        /// <summary>
        /// Gets <see cref="Thickness"/> that represents border widths for the specified control.
        /// </summary>
        /// <param name="control">Control to get border widths for.</param>
        /// <returns></returns>
        public static Thickness SafeBorderWidth(AbstractControl? control)
        {
            if (control is not null && control.HasBorder)
            {
                return control.Borders?.Normal?.Width ?? Thickness.Empty;
            }
            else
                return Thickness.Empty;
        }

        /// <summary>
        /// Creates border filled with default settings.
        /// </summary>
        /// <returns></returns>
        public static BorderSettings CreateDefaultBorder(ThemedColor? color = null)
        {
            BorderSettings result = new(BorderSettings.Default);
            if (color is not null)
                result.Color = color;
            return result;
        }

        /// <inheritdoc cref="BorderSettings.SetColors"/>
        public virtual GenericBorder SetBorderColors(
            ThemedColor? left,
            ThemedColor? top,
            ThemedColor? right,
            ThemedColor? bottom)
        {
            if (NormalBorder.SetColors(left, top, right, bottom))
                Refresh();
            return this;
        }

        /// <summary>
        /// Initializes round corner settings for the border.
        /// Uses <see cref="DefaultCornerRadius"/> if no specific corner radius is provided.
        /// </summary>
        public virtual GenericBorder RoundCorners(BorderCornerRadius? corners = null)
        {
            corners ??= new BorderCornerRadius(DefaultCornerRadius);
            this.NormalBorder.SetCornerRadius(corners);
            return this;
        }

        /// <summary>
        /// Configures the border to have square corners by setting the corner radius to zero.
        /// </summary>
        /// <returns>The current instance of <see cref="GenericBorder"/>.</returns>
        public virtual GenericBorder SquareCorners()
        {
            this.NormalBorder.SetCornerRadius(new BorderCornerRadius(0));
            return this;
        }

        /// <summary>
        /// Sets the color for all four borders (left, right, top, bottom) simultaneously.
        /// </summary>
        /// <param name="value">
        /// A <see cref="Color"/> to apply to all border sides.
        /// </param>
        public virtual GenericBorder SetBorderColors(ThemedColor? value)
        {
            SetBorderColors(value, value, value, value);
            return this;
        }

        /// <summary>
        /// Sets the color of the left border.
        /// </summary>
        /// <param name="value">
        /// A <see cref="Color"/> to apply to the left border.
        /// </param>
        /// <remarks>
        /// Triggers a visual update if the color is changed.
        /// </remarks>
        public virtual GenericBorder SetLeftBorderColor(ThemedColor? value)
        {
            if (NormalBorder.Left.Color == value)
                return this;
            NormalBorder.Left.Color = value;
            Refresh();
            return this;
        }

        /// <summary>
        /// Sets the color of the right border.
        /// </summary>
        /// <param name="value">
        /// A <see cref="Color"/> to apply to the right border.
        /// </param>
        /// <remarks>
        /// Triggers a visual update if the color is changed.
        /// </remarks>
        public virtual GenericBorder SetRightBorderColor(ThemedColor? value)
        {
            if (NormalBorder.Right.Color == value)
                return this;
            NormalBorder.Right.Color = value;
            Refresh();
            return this;
        }

        /// <summary>
        /// Sets the color of the top border.
        /// </summary>
        /// <param name="value">
        /// A <see cref="Color"/> to apply to the top border.
        /// </param>
        /// <remarks>
        /// Triggers a visual update if the color is changed.
        /// </remarks>
        public virtual GenericBorder SetTopBorderColor(ThemedColor? value)
        {
            if (NormalBorder.Top.Color == value)
                return this;
            NormalBorder.Top.Color = value;
            Refresh();
            return this;
        }

        /// <summary>
        /// Sets the color of the bottom border.
        /// </summary>
        /// <param name="value">
        /// A <see cref="Color"/> to apply to the bottom border.
        /// </param>
        /// <remarks>
        /// Triggers a visual update if the color is changed.
        /// </remarks>
        public virtual GenericBorder SetBottomBorderColor(ThemedColor? value)
        {
            if (NormalBorder.Bottom.Color == value)
                return this;
            NormalBorder.Bottom.Color = value;
            Refresh();
            return this;
        }

        /// <inheritdoc/>
        protected override SizeD GetPreferredSizeInternal(PreferredSizeContext context)
        {
            if (HasBorder)
            {
                var width = NormalBorder.Width;
                return base.GetPreferredSizeInternal(context) + width.Size;
            }
            else
            {
                return base.GetPreferredSizeInternal(context);
            }
        }

        /// <summary>
        /// Draws the border and background for the control using the specified paint event arguments.
        /// </summary>
        /// <remarks>If the border margin is positive, the method draws the background and border
        /// separately, adjusting the client rectangle as needed.
        /// Otherwise, it draws only the background. This method
        /// is typically called during the control's paint cycle and can be overridden to customize border and
        /// background rendering.</remarks>
        /// <param name="flags">Flags that specify what to draw. Optional. If not specified,
        /// both border and background are painted.</param>
        /// <param name="e">The paint event arguments containing the graphics context
        /// and client rectangle information used for drawing.</param>
        public virtual void DrawBorderAndBackground(
            PaintEventArgs e,
            DrawDefaultBackgroundFlags flags = DrawDefaultBackgroundFlags.DrawBorderAndBackground)
        {
            if (BorderMargin.IsAnyPositive)
            {
                if (flags.HasFlag(DrawDefaultBackgroundFlags.DrawBackground))
                    DrawDefaultBackground(e, DrawDefaultBackgroundFlags.DrawBackground);
                
                var saved = e.ClientRectangle;
                e.ClientRectangle = saved.DeflatedWithPadding(BorderMargin);

                if (flags.HasFlag(DrawDefaultBackgroundFlags.DrawBorder))
                    DrawDefaultBackground(e, DrawDefaultBackgroundFlags.DrawBorder);

                e.ClientRectangle = saved;
            }
            else
            {
                DrawDefaultBackground(e, flags);
            }
        }

        /// <inheritdoc/>
        public override void DefaultPaint(PaintEventArgs e)
        {
            DrawBorderAndBackground(e);
            DefaultPaintDebug(e);
        }

        /// <summary>
        /// Configures border so only top border is visible and other borders are hidden.
        /// </summary>
        /// <param name="width">The width assigned to the border side.
        /// If Null, value from <see cref="DefaultBorderWidth"/> is used.</param>
        public virtual GenericBorder OnlyTopBorder(Coord? width = null)
        {
            SetVisibleBorders(false, true, false, false, width);
            return this;
        }

        /// <summary>
        /// Configures border so only bottom border is visible and other borders are hidden.
        /// </summary>
        /// <param name="width">The width assigned to the border side.
        /// If Null, value from <see cref="DefaultBorderWidth"/> is used.</param>
        public virtual GenericBorder OnlyBottomBorder(Coord? width = null)
        {
            SetVisibleBorders(false, false, false, true, width);
            return this;
        }

        /// <summary>
        /// Sets visible borders. Changes border side widths depending on the parameter values.
        /// </summary>
        /// <param name="left">Whether left border side is visible.</param>
        /// <param name="top">Whether top border side is visible.</param>
        /// <param name="right">Whether right border side is visible.</param>
        /// <param name="bottom">Whether bottom border side is visible.</param>
        /// <param name="width">The width assigned to the border side
        /// when side is visible. If Null, value from
        /// <see cref="DefaultBorderWidth"/> is used.</param>
        public virtual GenericBorder SetVisibleBorders(
            bool left,
            bool top = false,
            bool right = false,
            bool bottom = false,
            Coord? width = null)
        {
            PerformLayoutAndInvalidate(() =>
            {
                Thickness borderWidth;

                if (width is null)
                    borderWidth = DefaultBorderWidth;
                else
                    borderWidth = width.Value;

                NormalBorder.Width = (
                    GetWidth(left, borderWidth.Left),
                    GetWidth(top, borderWidth.Top),
                    GetWidth(right, borderWidth.Right),
                    GetWidth(bottom, borderWidth.Bottom));

                HasBorder = left || top || right || bottom;

                Coord GetWidth(bool visible, Coord width)
                {
                    return visible ? width : 0;
                }
            });

            return this;
        }

        /// <summary>
        /// Resets border so it is returned to the initial state as it was specified
        /// in the constructor.
        /// </summary>
        public virtual GenericBorder ResetBorders(bool invalidate = true)
        {
            Borders ??= new();
            var settings = CreateBorderSettings(BorderSettings.Default);

            var newBorderWidth = GetDefaultBorderWidth();

            if (newBorderWidth != null)
            {
                settings.Width = newBorderWidth.Value;
            }

            Borders.SetAll(settings);
            UpdatePadding();

            var cornerRadius = GetDefaultCornerRadius();

            if (cornerRadius != null)
            {
                settings.SetCornerRadius(cornerRadius);
            }

            Borders.Normal!.PropertyChangedAction = OnBorderPropertyChanged;

            if (invalidate)
                Invalidate();

            return this;
        }

        /// <summary>
        /// Default method for calculating preferred size.
        /// </summary>
        public virtual SizeD GetDefaultPreferredSize(
            SizeD availableSize,
            bool withPadding,
            Func<SizeD, SizeD> func)
        {
            if (HasBorder)
            {
                var width = NormalBorder.Width;
                return InternalGetPreferredSize() + width.Size;
            }
            else
            {
                return InternalGetPreferredSize();
            }

            SizeD InternalGetPreferredSize()
            {
                var suggested = SuggestedSize;

                var isNanSuggestedWidth = suggested.IsNanWidth;
                var isNanSuggestedHeight = suggested.IsNanHeight;

                var containerSize = suggested;

                if (!isNanSuggestedWidth && !isNanSuggestedHeight)
                {
                    return containerSize;
                }

                if (isNanSuggestedWidth)
                    containerSize.Width = availableSize.Width;

                if (isNanSuggestedHeight)
                    containerSize.Height = availableSize.Height;

                var paddingSize = Padding.Size;

                containerSize -= paddingSize;

                var measured = func(containerSize);

                if (!isNanSuggestedWidth)
                    measured.Width = suggested.Width;
                else
                    measured.Width += paddingSize.Width;

                if (!isNanSuggestedHeight)
                    measured.Height = suggested.Height;
                else
                    measured.Height += paddingSize.Height;

                return measured;
            }
        }

        /// <summary>
        /// Creates used <see cref="BorderSettings"/> instance. Override to have border
        /// painting or non-default behavior.
        /// </summary>
        protected virtual BorderSettings CreateBorderSettings(BorderSettings defaultSettings)
        {
            return new(defaultSettings);
        }

        /// <summary>
        /// Updates <see cref="AbstractControl.Padding"/> with border size.
        /// </summary>
        protected virtual void UpdatePadding()
        {
            if (!AutoPadding)
                return;

            if (HasBorder)
            {
                Thickness borderPadding = NormalBorder.Width + BorderMargin;
                var padding = Padding;
                padding.ApplyMin(borderPadding);
                Padding = padding;
            }
            else
            {
                if (Padding == NormalBorder.Width)
                    Padding = 0;
            }
        }

        /// <summary>
        /// Gets default value for <see cref="AbstractControl.ParentBackColor"/> property.
        /// </summary>
        /// <returns>True if the parent background color is used by default;
        /// otherwise, false.</returns>
        protected virtual bool GetDefaultParentBackColor()
        {
            return true;
        }

        /// <summary>
        /// Gets default border corner radius for the control. This method
        /// is called in the constructor to initialize corner radius.
        /// If this method returns null, no round corners are initialized.
        /// </summary>
        /// <returns></returns>
        protected virtual BorderCornerRadius? GetDefaultCornerRadius()
        {
            return null;
        }

        /// <summary>
        /// Gets default border width for the control. This method is called in
        /// the constructor to initialize border width.
        /// If this method returns null, border width is initialized with default global settings.
        /// </summary>
        protected virtual Thickness? GetDefaultBorderWidth()
        {
            return null;
        }

        /// <inheritdoc/>
        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            Invalidate();
        }

        /// <summary>
        /// Called when border property is changed. By default, calls <see cref="AbstractControl.Refresh"/> method.
        /// </summary>
        /// <param name="propName">The name of the property that changed.</param>
        protected virtual void OnBorderPropertyChanged(string? propName)
        {
            Refresh();
        }

        /// <summary>
        /// Gets default value for <see cref="AbstractControl.ParentForeColor"/> property.
        /// </summary>
        /// <returns>True if the parent foreground color is used by default; otherwise, false.</returns>
        protected virtual bool GetDefaultParentForeColor()
        {
            return true;
        }

        /// <inheritdoc/>
        protected virtual void DefaultPaintDebug(PaintEventArgs e)
        {
            if (ShowDebugCorners)
                BorderSettings.DrawDesignCorners(e.Graphics, e.ClientRectangle, IsDarkBackground);
        }
    }
}