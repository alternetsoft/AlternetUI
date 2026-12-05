using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alternet.UI
{
    /// <summary>
    /// Contains methods and properties which allow to create and manage tooltips.
    /// </summary>
    public interface IToolTipFactoryHandler : IDisposable
    {
        /// <inheritdoc cref="ToolTipFactory.SetReshow"/>
        bool SetReshow(long msecs);

        /// <inheritdoc cref="ToolTipFactory.SetEnabled"/>
        bool SetEnabled(bool flag);

        /// <inheritdoc cref="ToolTipFactory.SetAutoPop"/>
        bool SetAutoPop(long msecs);

        /// <inheritdoc cref="ToolTipFactory.SetDelay"/>
        bool SetDelay(long msecs);

        /// <inheritdoc cref="ToolTipFactory.SetMaxWidth"/>
        bool SetMaxWidth(int width);
    }

    internal class DummyToolTipFactoryHandler : DisposableObject, IToolTipFactoryHandler
    {
        public static long? Reshow;

        public static bool Enabled = true;

        public int? MaxWidth { get; private set; }
        public long? Delay { get; private set; }
        public long? AutoPop { get; private set; }

        public bool SetReshow(long msecs)
        {
            Reshow = msecs;
            return true;
        }

        public bool SetEnabled(bool flag)
        {
            Enabled = flag;
            return true;
        }

        public bool SetAutoPop(long msecs)
        {
            AutoPop = msecs;
            return true;
        }

        public bool SetDelay(long msecs)
        {
            Delay = msecs;
            return true;
        }

        public bool SetMaxWidth(int width)
        {
            MaxWidth = width;
            return true;
        }
    }
}
