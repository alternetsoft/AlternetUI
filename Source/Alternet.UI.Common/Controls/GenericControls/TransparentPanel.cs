using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

using Alternet.Drawing;

namespace Alternet.UI
{
    /// <summary>
    /// Implements transparent panel which is handled inside the library.
    /// This control doesn't have native handle, border, or background.
    /// It can be used to layout other generic controls.
    /// Do not add <see cref="Control"/> descendants to this panel, only generic control are allowed.
    /// </summary>
    public partial class TransparentPanel : HiddenGenericBorder
    {
        private bool forceBorder;
        private bool forceBackground;

        /// <summary>
        /// Initializes a new instance of the <see cref="TransparentPanel"/> class.
        /// </summary>
        public TransparentPanel()
        {
            UserPaint = true;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the control should ignore
        /// border transparency and paint its border.
        /// </summary>
        public virtual bool ForceBorder
        {
            get
            {
                return forceBorder;
            }
            set
            {
                if (forceBorder == value)
                    return;
                forceBorder = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the control should ignore
        /// background transparency and paint its background.
        /// </summary>
        public virtual bool ForceBackground
        {
            get
            {
                return forceBackground;
            }
            set
            {
                if (forceBackground == value)
                    return;
                forceBackground = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the control should
        /// ignore transparency and paint its background.
        /// Default is false, which means the control will be transparent and not paint its background.
        /// </summary>
        [Browsable(false)]
        public virtual bool IgnoreTransparency
        {
            get
            {
                return forceBackground && forceBorder;
            }

            set
            {
                if(IgnoreTransparency == value)
                    return;
                forceBackground = value;
                forceBorder = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Sets the <see cref="IgnoreTransparency"/> property and returns
        /// the current instance of <see cref="TransparentPanel"/>.
        /// </summary>
        /// <param name="value">The value to set for the <see cref="IgnoreTransparency"/> property.</param>
        /// <returns>The current instance of <see cref="TransparentPanel"/>.</returns>
        public TransparentPanel SetIgnoreTransparency(bool value = true)
        {
            IgnoreTransparency = value;
            return this;
        }

        /// <summary>
        /// Sets the <see cref="ForceBorder"/> property and returns
        /// the current instance of <see cref="TransparentPanel"/>.
        /// </summary>
        /// <param name="value">The value to set for the <see cref="ForceBorder"/> property.</param>
        /// <returns>The current instance of <see cref="TransparentPanel"/>.</returns>
        public TransparentPanel SetForceBorder(bool value = true)
        {
            ForceBorder = value;
            return this;
        }
        
        /// <summary>
        /// Sets the <see cref="ForceBackground"/> property and returns
        /// the current instance of <see cref="TransparentPanel"/>.
        /// </summary>
        /// <param name="value">The value to set for the <see cref="ForceBackground"/> property.</param>
        /// <returns>The current instance of <see cref="TransparentPanel"/>.</returns>
        public TransparentPanel SetForceBackground(bool value = true)
        {
            ForceBackground = value;
            return this;
        }

        /// <summary>
        /// Adds the specified child controls to the container.
        /// </summary>
        /// <param name="children">The child controls to add.</param>
        /// <returns>The current instance of <see cref="TransparentPanel"/>.</returns>
        public virtual TransparentPanel WithChildren(params GenericControl[] children)
        {
            DoInsideLayout(() =>
            {
                Children.AddRange(children);
            });

            return this;
        }

        /// <inheritdoc/>
        public override void DrawBorderAndBackground(
            PaintEventArgs e,
            DrawDefaultBackgroundFlags flags = DrawDefaultBackgroundFlags.DrawBorderAndBackground)
        {
            if (IgnoreTransparency)
            {
                base.DrawBorderAndBackground(e, flags);
                return;
            }

            if (ForceBackground)
            {
                var withoutBorder = flags & ~DrawDefaultBackgroundFlags.DrawBorder;
                base.DrawBorderAndBackground(e, withoutBorder);
            }

            if (ForceBorder)
            {
                var withoutBackground = flags & ~DrawDefaultBackgroundFlags.DrawBackground;
                base.DrawBorderAndBackground(e, withoutBackground);
            }
        }

        /// <inheritdoc/>
        public override void DefaultPaint(PaintEventArgs e)
        {
            if (ForceBorder || ForceBackground)
                base.DefaultPaint(e);
        }

        /// <inheritdoc/>
        protected override void OnPaint(PaintEventArgs e)
        {
            if (ForceBorder || ForceBackground)
                base.OnPaint(e);
        }

        /// <inheritdoc/>
        protected sealed override void OnPaintBackground(PaintEventArgs e)
        {
            if (ForceBackground)
                base.OnPaintBackground(e);
        }
    }

    /// <summary>
    /// Implements a generic panel with rounded corners and a border.
    /// </summary>
    public partial class GenericRoundBorder : TransparentPanel
    {
        /// <summary>
        /// Gets or sets the default margin between child controls in the <see cref="GenericRoundBorder"/> control.
        /// </summary>
        public static Thickness DefaultMinChildMargin = 5;

        /// <summary>
        /// Initializes a new instance of the <see cref="GenericRoundBorder"/> class.
        /// </summary>
        public GenericRoundBorder()
        {
            SetForceBorder().RoundCorners().SetHasBorder(true)
            .SetLayout(LayoutStyle.Vertical).SetMinChildMargin(DefaultMinChildMargin);
        }
    }

    /// <summary>
    /// Implements a generic panel with rounded corners, a border, and a title.
    /// </summary>
    public partial class GenericSectionPanel : GenericRoundBorder
    {
        /// <summary>
        /// Gets or sets the default title color for the <see cref="GenericSectionPanel"/> control.
        /// </summary>
        public static ThemedColor DefaultTitleColor = 
            new(Color.FromArgb(0xFF, 0x75, 0x75, 0x75), Color.FromArgb(0xFF, 0xB0, 0xB0, 0xB0));

        private readonly SectionHeaderToolBar toolBar;

        /// <summary>
        /// Initializes a new instance of the <see cref="GenericSectionPanel"/> class.
        /// </summary>
        public GenericSectionPanel()
        {
            toolBar = new ();
            toolBar.Label.ParentForeColor = false;
            var color = DefaultTitleColor;
            toolBar.Label.ForegroundColor = color;
            toolBar.CollapseButton.SvgColor = color;
            toolBar.Parent = this;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GenericSectionPanel"/>
        /// class with the specified title.
        /// </summary>
        /// <param name="labelTitle">The title of the label.</param>
        public GenericSectionPanel(string labelTitle)
            : this()
        {
            Title = labelTitle;
        }

        /// <summary>
        /// Gets the header toolbar of the <see cref="GenericSectionPanel"/> control.
        /// </summary>
        [Browsable(false)]
        public SectionHeaderToolBar HeaderToolBar => toolBar;

        /// <summary>
        /// Occurs when the collapse button is clicked.
        /// </summary>
        public event EventHandler? CollapseButtonClick
        {
            add => toolBar.CollapseButtonClick += value;
            remove => toolBar.CollapseButtonClick -= value;
        }

        /// <summary>
        /// Occurs when the collapse button is about to be clicked.
        /// </summary>  
        public event CancelEventHandler? CollapseButtonClicking
        {
            add => toolBar.CollapseButtonClicking += value;
            remove => toolBar.CollapseButtonClicking -= value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the <see cref="GenericSectionPanel"/> control can be collapsed.
        /// </summary>
        public bool CanCollapse
        {
            get => toolBar.CanCollapse;
            set => toolBar.CanCollapse = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the <see cref="GenericSectionPanel"/> control can be expanded.
        /// </summary>
        public bool CanExpand
        {
            get => toolBar.CanExpand;
            set => toolBar.CanExpand = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the <see cref="GenericSectionPanel"/> control is collapsed.
        /// </summary>
        public bool IsCollapsed
        {
            get => toolBar.IsCollapsed;
            set => toolBar.IsCollapsed = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the title of the
        /// <see cref="GenericSectionPanel"/> control is visible.
        /// </summary>
        public virtual bool IsTitleVisible
        {
            get => toolBar.Visible;
            set => toolBar.Visible = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the collapse button of the
        /// <see cref="GenericSectionPanel"/> control is visible.
        /// </summary>
        public virtual bool IsCollapseButtonVisible
        {
            get => toolBar.CollapseButton.Visible;
            set => toolBar.CollapseButton.Visible = value;
        }

        /// <summary>
        /// Gets or sets the title format of the <see cref="GenericSectionPanel"/> control.
        /// This format is used to construct the title in the header toolbar.
        /// Title format is specified in the same way as in <see cref="string.Format(string, object[])"/>.
        /// </summary>
        [Browsable(false)]
        public virtual string? TitleFormat
        {
            get;

            set
            {
                if (field == value)
                    return;
                field = value;
                UpdateToolBarTitle();
            }
        }

        /// <summary>
        /// Gets or sets the format arguments for the title of the <see cref="GenericSectionPanel"/> control.
        /// These arguments are used in conjunction with
        /// the <see cref="TitleFormat"/> property to construct the title.
        /// </summary>
        [Browsable(false)]
        public virtual object[]? TitleFormatArgs
        {
            get;
            set
            {
                if (field == value)
                    return;
                field = value;
                UpdateToolBarTitle();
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
        protected override void OnTitleChanged(EventArgs e)
        {
            base.OnTitleChanged(e);
            UpdateToolBarTitle();
        }

        /// <summary>
        /// Updates the title of the <see cref="GenericSectionPanel"/>
        /// control based on the current title and format arguments.
        /// By default, <see cref="TitleFormat"/> and <see cref="TitleFormatArgs"/>
        /// are used to construct the title
        /// using the same formatting rules as in <see cref="string.Format(string, object[])"/>.
        /// Override this method to customize the title update behavior.
        /// </summary>
        protected virtual void UpdateToolBarTitle()
        {
            if(string.IsNullOrEmpty(TitleFormat) || TitleFormatArgs is null)
                toolBar.Label.Text = Title;
            else
                toolBar.Label.Text = string.Format(TitleFormat, TitleFormatArgs);
        }
    }

    /// <summary>
    /// Implements a generic panel with a transparent background and a vertical layout.
    /// </summary>
    public partial class VerticalTransparentPanel : TransparentPanel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="VerticalTransparentPanel"/> class.
        /// </summary>
        public VerticalTransparentPanel()
        {
            Layout = LayoutStyle.Vertical;
        }
    }

    /// <summary>
    /// Implements a generic panel with a transparent background and a horizontal layout.
    /// </summary>
    public partial class HorizontalTransparentPanel : TransparentPanel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="HorizontalTransparentPanel"/> class.
        /// </summary>
        public HorizontalTransparentPanel()
        {
            Layout = LayoutStyle.Horizontal;
        }
    }

    /// <summary>
    /// Represents a <see cref="ScrollViewer{T}"/> descendant that
    /// contains a <see cref="TransparentPanel"/> instance.
    /// <see cref="TransparentPanel"/> is added as a child and can be accessed using
    /// <see cref="ScrollViewer{TransparentPanel}.ScrolledControl"/> property.
    /// Do not add any child controls to this class, use
    /// <see cref="ScrollViewer{TransparentPanel}.ScrolledControl"/> instead.
    /// </summary>
    public partial class ScrollableTransparentPanel : ScrollViewer<TransparentPanel>
    {
    }

    /// <summary>
    /// Implements a generic panel with square corners, a border, and a title.
    /// </summary>
    public partial class GenericSquareBorderWithTitle : GenericSectionPanel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GenericSquareBorderWithTitle"/> class.
        /// </summary>
        public GenericSquareBorderWithTitle()
        {
            SquareCorners();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GenericSquareBorderWithTitle"/>
        /// class with the specified title.
        /// </summary>
        /// <param name="labelTitle">The title of the label.</param>
        public GenericSquareBorderWithTitle(string labelTitle)
            : this()
        {
            HeaderToolBar.Label.Text = labelTitle;
        }
    }
}
