using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Alternet.Drawing;
using Alternet.UI.Extensions;

namespace Alternet.UI
{
    /// <summary>
    /// Represents a popup control that contains a <see cref="ToolBar"/> as its content.
    /// This control is used to display a toolbar in a popup manner, typically for context menus or tool palettes.
    /// This control is supposed to be shown inside the client area of another control.
    /// </summary>
    public class InnerPopupToolBar : ResizablePopupControl<ToolBar>, IContextMenuHost
    {
        /// <summary>
        /// Gets or sets whether to show debug corners when control is painted.
        /// </summary>
        public static new bool ShowDebugCorners = false;

        /// <summary>
        /// Gets or sets default minimal popup toolbar width.
        /// </summary>
        public static float DefaultMinPopupWidth = 200;

        private readonly ControlSubscriber notification = new();

        private WeakReferenceValue<AbstractControl> relatedControl = new();

        /// <summary>
        /// Initializes a new instance of the <see cref="InnerPopupToolBar"/> class.
        /// </summary>
        public InnerPopupToolBar(CreateFlags flags = CreateFlags.Resizable)
            : base(flags)
        {
            BorderControl.ToolBar.Visible = false;
            BorderControl.ToolBar.ParentForeColor = true;
            BorderControl.ToolBar.ParentBackColor = true;

            Content.HorizontalAlignment = HorizontalAlignment.Left;
            Content.VerticalAlignment = VerticalAlignment.Top;
            Content.Margin = PopupToolBar.DefaultContentMargin;
            Content.ParentForeColor = true;
            Content.ParentBackColor = true;

            if (ScrollViewer is not null)
            {
                ScrollViewer.Content.SizeChanged += (s, e) =>
                {
                    Content.MinWidth = ScrollViewer.Content.ClientSize.Width;
                };
            }

            SuppressParentMouse = true;
            SuppressParentKeyDown = true;
            SuppressParentKeyPress = true;
            SuppressKeyPress = true;
            SuppressKeyDown = true;
            HasBorder = true;
            HideOnSiblingHide = true;
            HideOnSiblingShow = true;
            HideOnEscape = true;
            FocusContainerOnClose = true;
            HideOnEnter = true;
            HideOnClickParent = true;
            HideOnClickOutside = true;
            CloseOnSiblingClose = true;

            Content.ToolClick += OnToolClick;

            BorderControl.CloseButton.ClickAction = () => Hide();

            bool InsidePopup(object? c)
            {
                return (c as AbstractControl)?.HasIndirectParent<InnerPopupToolBar>() ?? false;
            }

            notification.BeforeControlKeyDown += (s, e) =>
            {
                if (!Visible)
                    return;
                var insidePopup = InsidePopup(s);

                if (insidePopup || !SuppressKeyDown)
                    return;
                e.Suppressed();
            };

            bool CloseIfSibling(AbstractControl? source)
            {
                if (!Visible)
                    return false;

                if (source is InnerPopupToolBar)
                    return false;

                if (RelatedControl?.IsSibling(source) ?? false)
                {
                    CloseWhenIdle(ModalResult.Canceled);
                    return true;
                }

                return false;
            }

            notification.AfterControlMouseMove += (s, e) =>
            {
                CloseIfSibling(e.Source as AbstractControl);
            };

            notification.BeforeControlMouseDown += (s, e) =>
            {
                if (!Visible)
                    return;

                var closed = CloseIfSibling(e.Source as AbstractControl);

                var insidePopup = InsidePopup(e.Source);

                if (SuppressParentMouseDown)
                {
                    e.Handled = !insidePopup;
                }

                if (!insidePopup && HideOnClickOutside && !closed)
                {
                    CloseWhenIdle(ModalResult.Canceled);
                }
            };

            notification.BeforeControlMouseUp += (s, e) =>
            {
                if (!Visible)
                    return;

                CloseIfSibling(e.Source as AbstractControl);

                if (SuppressParentMouseUp)
                {
                    var insidePopup = InsidePopup(e.Source);
                    e.Handled = !insidePopup;
                }
            };

            AssignDefaultColors();

            if (ScrollViewer is not null)
            {
                ScrollViewer.Content.SizeChanged += (s, e) =>
                {
                    Content.Width = ScrollViewer.Content.ClientSize.Width;
                };
            }
        }

        /// <inheritdoc/>
        public override bool ParentBackColor
        {
            get => false;

            set
            {
            }
        }

        /// <inheritdoc/>
        public override bool ParentForeColor
        {
            get => false;

            set
            {
            }
        }

        /// <inheritdoc/>
        public override ControlColorMode? ColorMode
        {
            get => base.ColorMode;
            set
            {
                base.ColorMode = value;
                AssignDefaultColors();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether to use default minimal popup toolbar width.
        /// </summary>
        public virtual bool UseDefaultMinPopupWidth { get; set; } = true;

        /// <summary>
        /// Gets or sets a value indicating whether key down event for the controls which
        /// are not children of the popup control should be suppressed.
        /// </summary>
        public virtual bool SuppressKeyDown { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether key press event for the controls which
        /// are not children of the popup control should be suppressed.
        /// </summary>
        public virtual bool SuppressKeyPress { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the popup should close
        /// when a tool button is clicked. Default is <c>true</c>.
        /// </summary>
        public virtual bool CloseOnToolClick { get; set; } = true;

        /// <summary>
        /// Gets or sets the source control that called the popup.
        /// </summary>
        public virtual AbstractControl? RelatedControl
        {
            get => relatedControl.Value;
            set => relatedControl.Value = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether this popup should close
        /// when a sibling popup is closed.
        /// </summary>
        public virtual bool CloseOnSiblingClose { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the popup
        /// should be hidden when a click occurs outside of it.
        /// </summary>
        public virtual bool HideOnClickOutside
        {
            get; set;
        }

        /// <inheritdoc/>
        public override object? TitleAsObject
        {
            get => BorderControl.TitleAsObject;
            set => BorderControl.TitleAsObject = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether mouse events
        /// should be suppressed for the parent control.
        /// </summary>
        public virtual bool SuppressParentMouse
        {
            get
            {
                return SuppressParentMouseUp && SuppressParentMouseDown;
            }

            set
            {
                SuppressParentMouseUp = value;
                SuppressParentMouseDown = value;
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the parent control's mouse up events
        /// should be suppressed when this control is visible.
        /// </summary>
        public virtual bool SuppressParentMouseUp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the parent control's mouse down events
        /// should be suppressed when this control is visible.
        /// </summary>
        public virtual bool SuppressParentMouseDown { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the remaining label images are required
        /// for the toolbar items.
        /// When set to <c>true</c>, the control will ensure that all label images
        /// are assigned. For items without a specific label image, a default transparent image
        /// will be used.
        /// </summary>
        public virtual bool NeedsRemainingLabelImages { get; set; } = true;

        /// <inheritdoc/>
        public override bool Visible
        {
            get => base.Visible;

            set
            {
                if (value == Visible)
                    return;

                if (value)
                {
                }
                else
                {
                }

                base.Visible = value;
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the remaining images are
        /// required for the toolbar items.
        /// When set to <c>true</c>, the control will ensure that all images
        /// are assigned. For items without a specific image, a default transparent image
        /// will be used.
        /// </summary>
        public virtual bool NeedsRemainingImages { get; set; } = true;

        /// <summary>
        /// Gets or sets a value indicating whether the minimum size of the control is updated
        /// before it is shown on the screen.
        /// </summary>
        public virtual bool AllowUpdateMinimumSize { get; set; } = true;

        /// <summary>
        /// Gets or sets a value indicating whether the popup's position should be updated
        /// when the container is resized.
        /// </summary>
        public virtual bool UpdatePositionOnContainerResize { get; set; } = true;

        AbstractControl IContextMenuHost.ContextMenuHost => Content;

        /// <inheritdoc/>
        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);

            if (!Visible)
                return;

            App.AddIdleTask(() =>
            {
                SetSizeAndLocationInContainer();
            });
        }

        /// <summary>
        /// Sets the location of the control within its current container,
        /// optionally using last used alignment.
        /// </summary>
        public virtual void SetLocationInContainer()
        {
            var c = GetContainer();

            if (c is null)
                return;
            SetLocationInContainer(c, Location, LastUsedAlignment);
        }

        /// <summary>
        /// Sets the size and location of the control within its current container,
        /// optionally using a given position and last used alignment.
        /// </summary>
        public virtual void SetSizeAndLocationInContainer()
        {
            var c = GetContainer();

            if (c is null)
                return;
            SetSizeAndLocationInContainer(c, Location, LastUsedAlignment);
        }

        /// <summary>
        /// Closes sibling toolbars that are configured to close when a sibling is closed.
        /// </summary>
        /// <remarks>This method iterates through the visible siblings of the current object
        /// and closes any sibling that is an <see cref="InnerPopupToolBar"/> with the
        /// <see cref="InnerPopupToolBar.CloseOnSiblingClose"/> property
        /// set to <see langword="true"/>. The siblings are
        /// closed with a modal result of  <see cref="ModalResult.Canceled"/>.</remarks>
        public virtual void CloseSiblings()
        {
            foreach (var sibling in VisibleSiblings)
            {
                if (sibling is InnerPopupToolBar siblingPopup && siblingPopup.CloseOnSiblingClose)
                {
                    siblingPopup.CloseWhenIdle(ModalResult.Canceled);
                }
            }
        }

        /// <inheritdoc/>
        public override void Close(PopupCloseReason? reason)
        {
            base.Close(reason);
        }

        /// <inheritdoc/>
        public override void UpdateMinimumSize()
        {
            if (!AllowUpdateMinimumSize)
                return;

            if (NeedsRemainingImages)
            {
                Content.AddRemainingImages();
            }

            if (NeedsRemainingLabelImages)
            {
                Content.AddRemainingLabelImages();
            }

            var preferredSize = Content.GetPreferredSize(PreferredSizeContext.MaxCoord);
            Content.Size = preferredSize;
            Content.PerformLayout(false);

            var lastChild = Content.GetVisibleChildWithMaxBottom();
            if (lastChild is not null)
            {
                preferredSize.Height = Math.Max(
                    preferredSize.Height,
                    lastChild.Bounds.Bottom + lastChild.Margin.Bottom);
            }

            preferredSize += Content.Padding.Size + Content.Margin.Size
                + Margin.Size + Padding.Size + 2 + BorderControl.InteriorBorderSize;

            if (UseDefaultMinPopupWidth)
                preferredSize.Width = Math.Max(preferredSize.Width, DefaultMinPopupWidth);

            Size = preferredSize;
            MinimumSize = MinimumSize.ClampTo(Size);
        }

        /// <inheritdoc/>
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
        }

        /// <inheritdoc/>
        protected override void OnSiblingVisibleChanged(AbstractControl sibling)
        {
            base.OnSiblingVisibleChanged(sibling);
        }

        /// <inheritdoc/>
        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);
            if (Parent is null)
            {
                RemoveGlobalNotification(notification);
            }
            else
            {
                AddGlobalNotification(notification);
            }
        }

        /// <inheritdoc/>
        protected override void DisposeManaged()
        {
            RemoveGlobalNotification(notification);
            base.DisposeManaged();
        }

        /// <inheritdoc/>
        protected override void OnBeforeParentKeyDown(object? sender, KeyEventArgs e)
        {
            base.OnBeforeParentKeyDown(sender, e);
        }

        /// <inheritdoc/>
        protected override void OnBeforeParentKeyPress(object? sender, KeyPressEventArgs e)
        {
            base.OnBeforeParentKeyPress(sender, e);
        }

        /// <inheritdoc/>
        protected override bool HideWhenSiblingHidden(AbstractControl sibling)
        {
            return sibling is not InnerPopupToolBar;
        }

        /// <inheritdoc/>
        protected override bool GetDefaultParentBackColor() => false;

        /// <inheritdoc/>
        protected override bool GetDefaultParentForeColor() => false;

        /// <summary>
        /// Assigns default colors to the control based on the active state and color theme.
        /// </summary>
        protected virtual void AssignDefaultColors()
        {
            if (!AutoUpdateColors)
                return;

            var isDark = ColorMode.AppearanceIsDark();

            Content.ParentBackColor = true;
            Content.ParentForeColor = true;
            BackColor = DefaultColors.GetWindowBackColor(isDark);
            ForeColor = DefaultColors.GetWindowForeColor(isDark);
        }

        /// <inheritdoc/>
        protected override void OnSystemColorsChanged(EventArgs e)
        {
            base.OnSystemColorsChanged(e);
            AssignDefaultColors();
        }

        /// <inheritdoc/>
        protected override bool HideWhenSiblingShown(AbstractControl sibling)
        {
            return sibling is not InnerPopupToolBar;
        }

        /// <inheritdoc/>
        protected override void DefaultPaintDebug(PaintEventArgs e)
        {
            if (ShowDebugCorners)
                BorderSettings.DrawDesignCorners(e.Graphics, e.ClientRectangle, IsDarkBackground);
        }

        /// <inheritdoc/>
        protected override void OnAfterParentSizeChanged(object? sender, HandledEventArgs e)
        {
            base.OnAfterParentSizeChanged(sender, e);

            if (UpdatePositionOnContainerResize)
                SetSizeAndLocationInContainer();
        }

        /// <inheritdoc/>
        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            SetLocationInContainer();
        }

        /// <summary>
        /// Handles the event when a tool is clicked.
        /// </summary>
        /// <remarks>This method is intended to be overridden in a derived class
        /// to provide custom handling for tool click events.
        /// The base implementation closes the popup if button is clicked.</remarks>
        /// <param name="sender">The source of the event, typically the tool that was clicked.</param>
        /// <param name="e">An <see cref="EventArgs"/> instance containing the event data.</param>
        protected virtual void OnToolClick(object? sender, EventArgs e)
        {
            if (!CloseOnToolClick)
                return;

            if (sender is not SpeedButton speedButton)
                return;
            if (speedButton.DropDownMenu is null)
            {
                CloseSiblings();
                Close(UI.PopupCloseReason.Other);
            }
        }
    }
}
