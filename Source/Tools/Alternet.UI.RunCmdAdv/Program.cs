using Alternet.UI;

using System.Diagnostics;
using System.IO;

var application = new Application();

Commands.RunAdvApplication(args);

application.Dispose();

if (DebugUtils.IsDebugDefinedAndAttached)
{
    Console.WriteLine();
    Commands.CmdWaitEnter(new CommandLineArgs());
}
