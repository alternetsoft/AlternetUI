using System;
using System.ComponentModel;

using Alternet.Drawing;

namespace Alternet.UI
{
    /// <summary>
    /// Represents a generic button control. This control is implemented
    /// inside the library and can be used in the
    /// same way as a regular native button control. <see cref="XButton"/> is used when you need
    /// to have the same code for all platforms. <see cref="XButton"/>
    /// provides many additional features,
    /// which are not available in the native button control.
    /// </summary>
    [ControlCategory(KnownControlCategory.Common)]
    public partial class XButton : GenericItemControl, INotifyPropertyChanged, IDialogButtonRoles
    {
        /// <summary>
        /// Gets or sets default value of the <see cref="IsBoldWhenDefault"/> property.
        /// It indicates whether the text is displayed in bold when <see cref="IsDefault"/> 
        /// property of the control is set to true.
        /// </summary>
        public static bool DefaultValueIsBoldWhenDefault = false;

        /// <summary>
        /// Represents the default padding value which is applied to <see cref="XButton"/>
        /// controls in the constructor.
        /// </summary>
        /// <remarks>This static field provides a standard padding size that is applied
        /// to <see cref="XButton"/> controls
        /// to ensure consistent spacing across components.</remarks>
        public static Thickness DefaultPadding = (5, 1, 5, 1);

        /// <summary>
        /// Represents the default minimum size for the component, expressed as a SizeD structure.
        /// </summary>
        public static SizeD DefaultMinSize = (64, 32);

        /// <summary>
        /// Specifies the default corner radius,
        /// in device-independent pixels or in percentage, used for rendering the corners of button elements.
        /// Use of percentage is determined by the value of <see cref="DefaultCornerRadiusIsPercent"/> field.
        /// If percentage is used, the actual corner radius
        /// will be calculated as a percentage of the control's size.
        /// </summary>
        public static new float DefaultCornerRadius = 10;

        /// <summary>
        /// Indicates whether the default corner radius is specified as a percentage of the element's dimensions.
        /// </summary>
        public static bool DefaultCornerRadiusIsPercent = false;

        private bool isDefault;
        private bool isCancel;
        private bool exactFit = false;
        private bool useVisualStyleBackColor = true;

        static XButton()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="XButton"/> class
        /// with the specified parent control.
        /// </summary>
        /// <param name="parent">Parent of the control.</param>
        public XButton(AbstractControl parent)
            : this()
        {
            Parent = parent;
        }

        /// <summary>
        /// Initializes a new <see cref="XButton"/> instance.
        /// </summary>
        public XButton()
        {
            WantTab = true;
            IsGraphicControl = false;
            IsTransparent = false;
            ParentBackColor = false;
            ParentForeColor = false;

            UniformBorderCornerRadius = DefaultCornerRadius;
            UniformBorderRadiusIsPercent = DefaultCornerRadiusIsPercent;

            Borders?.SetAllExceptNormal(
                (state) => Borders.Normal?.Clone(),
                VisualControlStates.Hovered | VisualControlStates.Pressed
                | VisualControlStates.Disabled | VisualControlStates.Focused);

            MinimumSize = DefaultMinSize;
            Padding = DefaultPadding;
            Item.HorizontalAlignment = HorizontalAlignment.Center;

            HorizontalAlignment = HorizontalAlignment.Stretch;
            VerticalAlignment = VerticalAlignment.Stretch;

            SetColorTheme();
        }

        /// <summary>
        /// Initializes a new <see cref="XButton"/> instance with the specified text.
        /// </summary>
        public XButton(string text)
            : this()
        {
            Text = text;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="XButton"/> class
        /// with the specified text, click action and parent control.
        /// </summary>
        public XButton(Control parent, string text, Action? clickAction = null)
            : this()
        {
            Text = text;
            ClickAction = clickAction;
            Parent = parent;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="XButton"/> class
        /// with the specified text and click action.
        /// </summary>
        public XButton(string text, Action clickAction)
            : this()
        {
            Text = text;
            ClickAction = clickAction;
        }

        /// <summary>
        /// Specifies options for applying a color theme, allowing
        /// control over which aspects of the theme are modified.
        /// </summary>
        /// <remarks>This enumeration supports a bitwise combination of its member values to enable
        /// multiple options when applying a color theme.
        /// The default value is Default, which applies no specific
        /// options.</remarks>
        [Flags]
        public enum ColorThemeApplyOptions
        {
            /// <summary>
            /// No specific options are applied when this option is used. This is the default value.
            /// </summary>
            None = 0,

            /// <summary>
            /// When this option is used, the background color of the control is updated
            /// to match the color theme being applied.
            /// </summary>
            BackColor = 1,

            /// <summary>
            /// When this option is used, the foreground color of the control is
            /// updated to match the color theme being applied.
            /// </summary>
            ForeColor = 2,

            /// <summary>
            /// When this option is used, the border color of the control is updated
            /// to match the color theme being applied.
            /// </summary>
            BorderColor = 4,

            /// <summary>
            /// All parts of the color theme are applied when this option is used.
            /// </summary>
            All = BackColor | ForeColor | BorderColor,
        }

        /// <summary>
        /// Gets or sets a value that determines if the background is drawn
        /// using visual styles, if supported.</summary>
        /// Default is True.
        /// <returns>
        /// <see langword="true" /> if the background is drawn using visual styles;
        /// otherwise, <see langword="false" />.</returns>
        [Category(KnownMemberCategory.Appearance)]
        public virtual bool UseVisualStyleBackColor
        {
            get => useVisualStyleBackColor;
            set
            {
                if (value == useVisualStyleBackColor)
                    return;
                useVisualStyleBackColor = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets a value that indicates whether a <see cref="XButton"/> is
        /// the default button. In a modal dialog,
        /// a user invokes the default button by pressing the ENTER key.
        /// </summary>
        /// <value>
        /// <see langword="true"/> if the <see cref="XButton"/> is the default
        /// button; otherwise, <see
        /// langword="false"/>. The default is <see langword="false"/>.
        /// </value>
        public virtual bool IsDefault
        {
            get
            {
                return isDefault;
            }

            set
            {
                if (DisposingOrDisposed)
                    return;
                if (isDefault == value)
                    return;
                isDefault = value;

                if (AutoUpdateColors)
                {
                    SetColorTheme();
                }

                if (value)
                {
                    Item.IsBold = RealFont.IsBold || (IsBoldWhenDefault ?? DefaultValueIsBoldWhenDefault);
                }
                else
                {
                    Item.IsBold = RealFont.IsBold;
                    Item.Border = null;
                }

                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets whether the text is displayed in bold when <see cref="IsDefault"/>
        /// property of the control is set to true.
        /// If not set, the value of <see cref="DefaultValueIsBoldWhenDefault"/> static field is used.
        /// This property allows you to specify
        /// whether the button's text should be rendered in bold font style when the button
        /// is marked as the default action in a dialog or form.
        /// </summary>
        [Browsable(false)]
        public virtual bool? IsBoldWhenDefault { get; set; }

        /// <inheritdoc/>
        public override ThemedColor? BackgroundColor
        {
            get => base.BackgroundColor;
            set
            {
                if (DisposingOrDisposed)
                    return;
                if (BackgroundColor == value)
                    return;
                value ??= GetEffectiveBackColor();
                base.BackgroundColor = value;
            }
        }

        /// <inheritdoc/>
        public override ThemedColor? ForegroundColor
        {
            get => base.ForegroundColor;
            set
            {
                if (DisposingOrDisposed)
                    return;
                if (ForegroundColor == value)
                    return;
                value ??= GetEffectiveForeColor();
                base.ForegroundColor = value;
            }
        }

        /// <summary>
        /// Gets or sets whether buttons are made of at least the standard button size, even
        /// if their contents is small enough to fit into a smaller size.
        /// Currently this property doesn't do anything and is added for compatibility.
        /// </summary>
        /// <remarks>
        /// Standard button size is used
        /// for consistency as most platforms use buttons of the same size in the native
        /// dialogs. If this flag is specified, the
        /// button will be made just big enough for its contents. Notice that under MSW
        /// the button will still have at least the standard height, even with this style,
        /// if it has a non-empty label.
        /// </remarks>
        [Browsable(false)]
        public virtual bool ExactFit
        {
            get
            {
                return exactFit;
            }

            set
            {
                if (DisposingOrDisposed)
                    return;
                if (exactFit == value)
                    return;
                exactFit = value;
                PerformLayoutAndInvalidate();
            }
        }

        /// <summary>
        /// Gets or sets a value that indicates whether a <see cref="XButton"/>
        /// is a 'Cancel' button. In a modal dialog, a
        /// user can activate the 'Cancel' button by pressing the ESC key.
        /// </summary>
        /// <value>
        /// <see langword="true"/> if the <see cref="XButton"/> is a 'Cancel'
        /// button; otherwise, <see langword="false"/>.
        /// The default is <see langword="false"/>.
        /// </value>
        public virtual bool IsCancel
        {
            get
            {
                return isCancel;
            }

            set
            {
                if (DisposingOrDisposed)
                    return;
                if (isCancel == value)
                    return;
                isCancel = value;
                Invalidate();
            }
        }

        /// <inheritdoc/>
        public override void DrawBorderAndBackground(
            PaintEventArgs e,
            DrawDefaultBackgroundFlags flags = DrawDefaultBackgroundFlags.DrawBorderAndBackground)
        {
            base.DrawBorderAndBackground(e, flags);
        }

        /// <inheritdoc/>
        public override void DefaultPaint(PaintEventArgs e)
        {
            base.DefaultPaint(e);
        }

        /// <inheritdoc/>
        public override BorderSettings? GetBorderSettings(VisualControlState state)
        {
            return Borders?.GetObjectOrNormal(state);
        }

        /// <inheritdoc/>
        protected override bool IsDarkSvgImageRequired(VisualControlState state)
        {
            if (IsDefault)
            {
                var result = GetBackgroundColor(state)?.GetColor(this)?.IsDark();
                result ??= IsDarkBackground;
                return result.Value;
            }

            return IsDarkBackground;
        }

        /// <inheritdoc/>
        protected override void UpdateItemImage()
        {
            base.UpdateItemImage();
        }

        /// <inheritdoc/>
        protected override void OnSystemColorsChanged(EventArgs e)
        {
            if (AutoUpdateColors)
            {
                SetColorTheme();
            }

            base.OnSystemColorsChanged(e);
        }

        /// <inheritdoc/>
        protected override bool GetDefaultHasBorder()
        {
            return true;
        }
    }


#pragma warning disable
    [Obsolete("StdButton is deprecated. Use XButton instead.")]
    public class StdButton : XButton
    {

    }
#pragma warning restore
}