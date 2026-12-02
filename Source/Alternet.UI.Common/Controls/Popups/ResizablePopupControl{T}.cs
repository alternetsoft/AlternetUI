using System;
using System.Collections.Generic;
using System.Text;

using Alternet.Drawing;

namespace Alternet.UI
{
    /// <summary>
    /// Represents a resizable popup control with a window like border and title bar.
    /// This popup control is supposed to be shown inside the client area of another control.
    /// It is a specialized version of <see cref="ResizablePopupControl"/> that provides additional
    /// functionality for hosting a specific type of content control.
    /// </summary>
    /// <remarks>The <see cref="ResizablePopupControl{T}"/> class provides a generic
    /// implementation for creating and
    /// managing a popup control that hosts a specific type of content control.
    /// The content control is automatically
    /// instantiated and configured to inherit font settings and
    /// parent relationships from the popup.</remarks>
    /// <typeparam name="T">The type of the content control hosted by the popup.
    /// The type must derive from <see cref="AbstractControl"/> and
    /// have a parameterless constructor.</typeparam>
    public class ResizablePopupControl<T> : ResizablePopupControl
        where T : AbstractControl, new()
    {
        private readonly AbstractControl content;

        /// <summary>
        /// Initializes a new instance of the <see cref="ResizablePopupControl{T}"/> class.
        /// </summary>
        public ResizablePopupControl(CreateFlags flags)
            : base(flags)
        {
            content = CreateContent();
            content.ParentFont = true;

            bool useScrollViewer = (flags & CreateFlags.Scrollable) != 0;
            bool canResize = (flags & CreateFlags.Resizable) != 0;

            if (useScrollViewer)
            {
                content.Parent = ScrollViewer.Content;
            }
            else
                if (canResize)
                {
                    content.VerticalAlignment = VerticalAlignment.Fill;
                    content.Parent = BorderControl.FillPanel;
                }
                else
                {
                    content.VerticalAlignment = VerticalAlignment.Fill;
                    content.Parent = this;
                }
        }

        /// <summary>
        /// Gets the content control of the popup, cast to the specified type.
        /// </summary>
        public T Content => (T)content;

        /// <summary>
        /// Gets or sets the last used alignment when showing the popup in a container.
        /// </summary>
        public virtual HVDropDownAlignment? LastUsedAlignment { get; set; }

        /// <summary>
        /// Displays the control as a popup within the specified
        /// container at the given position and alignment.
        /// </summary>
        /// <remarks>If the popup is already displayed in another container, it will be removed from that
        /// container before being shown in the new one.
        /// The popup's position and size are adjusted to ensure it remains
        /// within the bounds of the specified container.</remarks>
        /// <param name="container">The container control
        /// in which to display the popup. Cannot be null.</param>
        /// <param name="position">The position, in container coordinates, where the popup should appear.
        /// If null, the current mouse position is used.</param>
        /// <param name="align">The alignment of the popup relative to the container.
        /// If null, the default alignment is used.</param>
        /// <param name="showMethod">The method to use for showing the popup.</param>
        public virtual void ShowInContainer(
            AbstractControl container,
            PointD? position = null,
            HVDropDownAlignment? align = null,
            ShowMethod showMethod = ShowMethod.Default)
        {
            LastUsedAlignment = align;

            Parent = container;
            Container = container;

            container.DoInsideUpdateAndLayout(() =>
            {
                SetSizeAndLocationInContainer(container, position, align);

                ClosedAction = () =>
                {
                    Parent = null;
                    Container = null;
                };

                Content.UpdateCommandState();
                ControlUtils.ResetIsMouseLeftButtonDown(this);
                Show(showMethod);
            });
        }

        /// <summary>
        /// Creates and returns a new instance of the control represented
        /// by the generic type parameter <typeparamref name="T"/>.
        /// </summary>
        /// <returns>A new instance of <typeparamref name="T"/>.</returns>
        protected AbstractControl CreateContent() => new T();
    }
}
