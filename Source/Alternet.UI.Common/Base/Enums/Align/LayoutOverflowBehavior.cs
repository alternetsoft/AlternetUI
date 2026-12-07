using System;
using System.Collections.Generic;
using System.Text;

namespace Alternet.UI
{
    /// <summary>
    /// Specifies the behavior of child item when it overflows the bounds of its parent.
    /// </summary>
    public enum LayoutOverflowBehavior
    {
        /// <summary>
        /// Specifies that child item should never be hidden,
        /// regardless of the available space in the parent.
        /// </summary>
        NeverHide,

        /// <summary>
        /// Specifies that child item belongs to the group of items that should be hidden
        /// last when the parent has not enough space to display all its child items.
        /// </summary>
        HideLast,

        /// <summary>
        /// Specifies that child item belongs to the default group of items that may be hidden
        /// when the parent has not enough space to display all its child items.
        /// Items in this group are hidden after items with <see cref="HideFirst"/> behavior
        /// and before items with <see cref="HideLast"/> behavior.
        /// </summary>
        Hide,

        /// <summary>
        /// Specifies that child item belongs to the group of items that should be hidden
        /// first when the parent has not enough space to display all its child items.
        /// </summary>
        HideFirst,
    }
}
