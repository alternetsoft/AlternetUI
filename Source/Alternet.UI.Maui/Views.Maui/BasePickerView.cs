using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Maui.Controls;

namespace Alternet.Maui
{
    /*
    Made internal as Picker doesn't work properly on iOS.
    */

    /// <summary>
    /// Represents a base class for a picker view in the library.
    /// </summary>
    public partial class BasePickerView : Picker
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BasePickerView"/> class.
        /// </summary>
        public BasePickerView()
        {
        }

        /// <summary>
        /// Marks object as required.
        /// </summary>
        public void Required()
        {
        }
    }
}
