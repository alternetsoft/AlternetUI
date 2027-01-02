using System;
using System.Collections.Generic;
using System.Text;

namespace Alternet.UI
{
    /// <summary>
    /// Specifies the corners of a rectangle.
    /// </summary>
    [Flags]
    public enum RectangleCorners
    {
        /// <summary>
        /// Specifies no corners.
        /// </summary>
        None = 0,

        /// <summary>
        /// Specifies the top-left corner.
        /// </summary>
        TopLeft = 1,

        /// <summary>
        /// Specifies the top-right corner.
        /// </summary>
        TopRight = 2,

        /// <summary>
        /// Specifies the bottom-left corner.
        /// </summary>
        BottomLeft = 4,

        /// <summary>
        /// Specifies the bottom-right corner.
        /// </summary>
        BottomRight = 8,

        /// <summary>
        /// Specifies all four corners.
        /// </summary>
        All = TopLeft | TopRight | BottomLeft | BottomRight,
    }
}
