using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Alternet.Drawing;

using Microsoft.Maui.Devices;

namespace Alternet.UI
{
    /// <summary>
    /// Represents a factory for creating <see cref="IDisplayHandler"/> interface providers on the MAUI platform.
    /// </summary>
    public partial class MauiDisplayFactoryHandler : DisposableObject, IDisplayFactoryHandler
    {
        private IDisplayHandler? primaryDisplay;

        /// <inheritdoc/>
        public virtual IDisplayHandler CreateDisplay()
        {
            return primaryDisplay ??= new MauiDisplayHandler();
        }

        /// <inheritdoc/>
        public virtual IDisplayHandler CreateDisplay(int index)
        {
            return CreateDisplay();
        }

        /// <inheritdoc/>
        public virtual int GetCount()
        {
            return 1;
        }

        /// <inheritdoc/>
        public virtual SizeI GetDefaultDPI()
        {
            if (App.IsIOS || App.IsMacOS)
                return 72;
            return 96;
        }

        /// <inheritdoc/>
        public virtual int GetFromControl(AbstractControl control)
        {
            return 0;
        }

        /// <inheritdoc/>
        public virtual int GetFromPoint(PointI pt)
        {
            return 0;
        }
    }
}
