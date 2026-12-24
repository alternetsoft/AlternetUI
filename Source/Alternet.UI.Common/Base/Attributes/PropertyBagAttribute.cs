using System;
using System.Collections.Generic;
using System.Text;

namespace Alternet.UI
{
    /// <summary>
    /// Indicates that a property is part of a property bag.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public partial class PropertyBagAttribute : BaseBoolAttribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PropertyBagAttribute"/> class.
        /// </summary>
        public PropertyBagAttribute() : base(true)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PropertyBagAttribute"/> class
        /// with the specified value.
        /// </summary>
        /// <param name="value">The value to set for the property bag attribute.</param>
        public PropertyBagAttribute(bool value) : base(value)
        {
        }
    }
}
