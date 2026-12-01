using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

using Alternet.Drawing;

namespace Alternet.UI
{
    /// <summary>
    /// Implements generic control which is handled inside the library.
    /// Generic control doesn't have native handle.
    /// </summary>
    public partial class GenericControl : AbstractControl
    {
        /// <summary>
        /// Gets or sets default bottom border width to use with <see cref="UseSingleBottomBorder"/> method.
        /// </summary>
        public static float DefaultSingleBottomBorderWidth = 1;

        private static ControlStateBorders? singleBottomBorder;

        /// <summary>
        /// Gets a <see cref="ControlStateBorders"/> instance with a single bottom border.
        /// </summary>
        public static ControlStateBorders SingleBottomBorder
        {
            get
            {
                if (singleBottomBorder is null)
                {
                    singleBottomBorder = new ControlStateBorders();
                    var cc = singleBottomBorder.Normal = new();
                    cc.UniformCornerRadius = 0;
                    cc.Top.Width = 0;
                    cc.Left.Width = 0;
                    cc.Right.Width = 0;
                    cc.Bottom.Width = DefaultSingleBottomBorderWidth;
                    singleBottomBorder.Hovered = cc;
                    singleBottomBorder.Focused = cc;
                    singleBottomBorder.Disabled = cc;
                    singleBottomBorder.Pressed = cc;
                }

                return singleBottomBorder;
            }
        }

        private bool isClipped = false;
        private bool hasBorder;
        private bool ignorePaint;

        /// <summary>
        /// Initializes a new instance of the <see cref="GenericControl"/> class.
        /// </summary>
        public GenericControl()
        {
            hasBorder = GetDefaultHasBorder();
            UserPaint = true;
        }

        /// <inheritdoc/>
        public override bool IsHandleCreated => true;

        /// <inheritdoc/>
        public override bool IsGenericControl => true;

        /// <summary>
        /// Gets the first parent control in the parent chain which
        /// is not <see cref="GenericControl"/>.
        /// </summary>
        [Browsable(false)]
        public AbstractControl? NonGenericParent
        {
            get
            {
                var result = Parent;

                while (result is not null && result is GenericControl)
                {
                    result = result.Parent;
                }

                return result;
            }
        }

        /// <inheritdoc/>
        public override bool CanUserPaint => true;

        /// <inheritdoc/>
        public override Cursor? Cursor
        {
            get
            {
                return base.Cursor;
            }

            set
            {
                if (Cursor == value)
                    return;
                base.Cursor = value;
            }
        }

        /// <summary>
        /// Gets or sets whether control contents is clipped and is not painted outside it's bounds.
        /// </summary>
        [Browsable(true)]
        public virtual bool IsClipped
        {
            get
            {
                return isClipped;
            }

            set
            {
                if (isClipped == value)
                    return;
                isClipped = value;
                Refresh();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the control should ignore paint operations.
        /// </summary>
        [Browsable(false)]
        public virtual bool IgnorePaint
        {
            get => ignorePaint;
            set
            {
                if (ignorePaint == value)
                    return;
                ignorePaint = value;
                Parent?.Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the control has a border.
        /// </summary>
        [Browsable(true)]
        public override bool HasBorder
        {
            get
            {
                return hasBorder;
            }

            set
            {
                if (hasBorder == value)
                    return;
                hasBorder = value;
                Refresh();
            }
        }

        /// <summary>
        /// Invalidates the control and causes a paint message to be sent to
        /// the control.
        /// </summary>
        public override void Invalidate()
        {
            if (!VisibleOnScreen || IgnorePaint)
                return;

            var result = Parent;
            var bounds = Bounds;

            while (true)
            {
                if (result is null)
                    return;
                if (result is Control)
                    break;

                bounds.Location += result.Location;
                result = result.Parent;
            }

            result.Invalidate(bounds);
        }

        /// <inheritdoc/>
        public override int EndUpdate()
        {
            var result = base.EndUpdate();

            if (!DisposingOrDisposed)
            {
                if (result == 0)
                    Invalidate();
            }

            return result;
        }

        /// <summary>
        /// Causes the control to redraw the invalidated regions.
        /// </summary>
        public override void Update()
        {
            Invalidate();
        }

        /// <summary>
        /// Default painting method of the <see cref="GenericControl"/>
        /// and its descendants.
        /// </summary>
        /// <param name="e">Event arguments.</param>
        public virtual void DefaultPaint(PaintEventArgs e)
        {
        }

        /// <summary>
        /// Initializes borders of the control to have a single bottom border.
        /// </summary>
        public virtual void UseSingleBottomBorder()
        {
            Borders = SingleBottomBorder;
        }

        /// <inheritdoc/>
        public override BorderSettings? GetBorderSettings(VisualControlState state)
        {
            return UserControlHelper.GetBorderSettings(this, state);
        }

        /// <inheritdoc/>
        public override PaintEventHandler? GetBackgroundAction(VisualControlState state)
        {
            return UserControlHelper.GetBackgroundActions(this, state);
        }

        /// <inheritdoc/>
        public override Brush? GetBackground(VisualControlState state)
        {
            return UserControlHelper.GetBackground(this, state);
        }

        /// <summary>
        /// Shows attached drop down menu.
        /// </summary>
        protected virtual void ShowDropDownMenu()
        {
            DropDownMenu?.ShowAsDropDown(this);
        }

        /// <summary>
        /// Gets default value for <see cref="HasBorder"/>.
        /// </summary>
        /// <returns></returns>
        protected virtual bool GetDefaultHasBorder() => true;

        /// <inheritdoc/>
        protected override void OnMouseLeftButtonDown(MouseEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            if (!Enabled)
                return;
            HandleClickTrigger(ClickTriggerKind.MouseDown, e);
            Invalidate();
        }

        /// <inheritdoc/>
        protected override void OnAfterPaintChildren(PaintEventArgs e)
        {
            base.OnAfterPaintChildren(e);

            PaintOverlays(e);
        }

        /// <inheritdoc/>
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
        }

        /// <inheritdoc/>
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
        }

        /// <inheritdoc/>
        protected override void OnIsMouseOverChanged(EventArgs e)
        {
            base.OnIsMouseOverChanged(e);
        }

        /// <inheritdoc/>
        protected override void OnVisualStateChanged(EventArgs e)
        {
            base.OnVisualStateChanged(e);
        }

        /// <inheritdoc/>
        protected override void OnSystemColorsChanged(EventArgs e)
        {
            base.OnSystemColorsChanged(e);
            Invalidate();
        }

        /// <inheritdoc/>
        public override bool IsTransparentBackgroundSupported()
        {
            return true;
        }

        /// <inheritdoc/>
        protected override void OnPaint(PaintEventArgs e)
        {
            if (IgnorePaint)
                return;

            e.Graphics.DoInsideClipped(
                e.ClientRectangle,
                () =>
                {
                    DefaultPaint(e);
                },
                IsClipped);
        }

        /// <inheritdoc/>
        protected override void OnBoundsChanged(EventArgs e)
        {
            base.OnBoundsChanged(e);
            if(!VisibleOnScreen)
                return;
            Parent?.Invalidate();
        }

        /// <inheritdoc/>
        protected override void OnMouseLeftButtonUp(MouseEventArgs e)
        {
            base.OnMouseLeftButtonUp(e);
            HandleClickTrigger(ClickTriggerKind.MouseUp, e);
        }
    }
}
