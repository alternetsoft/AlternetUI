using System;
using System.Collections.Generic;
using System.Text;

namespace Alternet.UI
{
    /// <summary>
    /// A structure that provides a mechanism to guard against re-entrant calls by maintaining a counter.
    /// </summary>
    public struct CounterGuard
    {
        private int counter;

        /// <summary>
        /// Indicates whether the counter is greater than zero,
        /// meaning that the code is currently inside a guarded section.
        /// </summary>
        public readonly bool IsInside => counter != 0;

        /// <summary>
        /// Executes the specified action only if the counter is zero, preventing re-entrant calls.
        /// </summary>
        /// <param name="action">The action to execute.</param>
        public void Execute(Action action)
        {
            if (counter != 0)
                return;

            counter++;

            try
            {
                action();
            }
            finally
            {
                counter--;
            }
        }
    }
}
