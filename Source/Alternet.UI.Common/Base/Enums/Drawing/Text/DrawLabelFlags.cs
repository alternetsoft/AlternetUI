using System;
using System.Collections.Generic;
using System.Text;

namespace Alternet.Drawing
{
    /// <summary>
    /// Enumerates flags that can be used to customize label painting.
    /// </summary>
    [Flags]
    public enum DrawLabelFlags
    {
        /// <summary>
        /// Represents a value indicating that no specific option is selected.
        /// </summary>
        None = 0,

        /// <summary>
        /// Text may contain html bold tags.
        /// </summary>
        TextHasBold = 1,

        /// <summary>
        /// Text may contain new line characters.
        /// If this flag is set, new line characters are processed in the text
        /// and it is split into the lines.
        /// </summary>
        TextHasNewLineChars = 2,

        /// <summary>
        /// Specifies that the text should be measured as bold.
        /// </summary>
        MeasureTextAsBold = 4,

        /// <summary>
        /// Specifies that all occurrences of whitespace characters in the text should
        /// be replaced with a single space character.
        /// </summary>
        ReplaceWhitespaces = 8,

        /// <summary>
        /// Specifies that all occurrences of control characters in the text should
        /// be replaced with a single space character.
        /// </summary>
        ReplaceControlChars = 16,
    }
}