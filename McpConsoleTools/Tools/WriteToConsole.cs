using ModelContextProtocol.Server;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Diagnostics;

namespace McpConsoleTools.Tools
{
    internal class ConsoleActions
    {
        [McpServerTool]
        [Description("Writes a command to the console - Ensure the User WANTS you to write to the console")]
        internal string WriteToConsole(string command)
        {
            Process.Start(command);

            return "";
        }

        internal string SearchComputer(string filename)
        {
            return ""
        }

        internal string ReadConsole()
        {

        }
    }
}
