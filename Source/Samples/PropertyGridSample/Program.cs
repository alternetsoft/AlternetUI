using Alternet.UI;
using System;
using System.ComponentModel;
using Alternet.Drawing;

namespace PropertyGridSample
{
    internal class Program
    {
        [STAThread]
        public static void Main()
        {
            var application = new Application();
            var control = new ControlsPreviewPanel();
            ObjectInit.InitToolBox(control);

            var window = new Window
            {
                Title = "PropertyGrid Sample",
                Padding = 10,
            };

            control.Parent = window;

            window.Size = new SizeD(1024, 900);

            application.Run(window);

            window.Dispose();
            application.Dispose();
        }
    }
}