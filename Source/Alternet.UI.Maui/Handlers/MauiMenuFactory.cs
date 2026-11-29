using System;
using System.Collections.Generic;
using System.Text;

namespace Alternet.Maui
{
    /// <summary>
    /// Provides a menu factory implementation for use with .NET MAUI applications.
    /// </summary>
    /// <remarks>This class extends the base functionality of <see cref="Alternet.UI.InnerMenuFactory"/> to
    /// support menu creation and management within the .NET MAUI framework. Typically, developers do not need to
    /// instantiate this class directly; it is used internally by the UI framework to provide platform-specific menu
    /// behavior.</remarks>
    public partial class MauiMenuFactory : Alternet.UI.InnerMenuFactory
    {
        static MauiMenuFactory()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MauiMenuFactory"/> class.
        /// </summary>
        public MauiMenuFactory()
        {
        }

        /// <summary>
        /// Gets the minimum container size required for displaying a menu.
        /// This property returns a <see cref="Drawing.SizeD"/> object representing the width and height
        /// that a container must have to properly display a menu.
        /// If the container is smaller than this size, the menu is displayed in maui absolute layout overlay.
        /// </summary>
        public static Drawing.SizeD MinContainerSizeForMenu => new(300, 300);

        /// <inheritdoc/>
        public override void Show(
            UI.ContextMenu menu,
            UI.AbstractControl control,
            Drawing.PointD? position = null,
            Action? onClose = null)
        {
            if (menu is null)
                return;

            var pos = CoercePosition(position, ref control);
            if (pos is null)
                return;

            var view = UI.ControlView.GetContainer(control);

            var sizeOk = control.Size >= MinContainerSizeForMenu;

            if (view is null || sizeOk)
            {
                menu.ShowInsideControl(container: control, source: menu.RelatedControl, pos, onClose);
                view?.Invalidate();
            }
            else
            {
                UI.MauiUtils.ShowContextMenu(menu, view, new(pos.Value));
            }
        }
    }
}
