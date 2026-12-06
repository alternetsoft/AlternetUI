using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Alternet.UI
{
    /// <summary>
    /// Contains known regexes used in the library.
    /// </summary>
    public static partial class KnownRegexes
    {
        /// <summary>
        /// Gets regex that matches multiple whitespace characters.
        /// </summary>
        /// <returns></returns>
        [GeneratedRegex(@"\s+")]
        public static partial Regex MultipleWhitespace();

        /// <summary>
        /// Gets regex that matches control characters.
        /// </summary>
        /// <returns></returns>
        [GeneratedRegex(@"[\x00-\x1F]+")]
        public static partial Regex ControlCharsRegex();
    }
}
