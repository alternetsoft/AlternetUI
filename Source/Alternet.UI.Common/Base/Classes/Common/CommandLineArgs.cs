using System;
using System.Collections.Generic;
using System.Text;

namespace Alternet.UI
{
    /// <summary>
    /// Allows to parse command line arguments and get argument values as different types.
    /// Example of the supported command line arguments:
    /// -r=download Url="http://localhost/wxWidgets.7z" Path="e:/file.7z"
    /// </summary>
    /// <remarks>
    /// Argument value can be omitted. Html double quote special code
    /// can be used in the command line.
    /// </remarks>
    public class CommandLineArgs
    {
        private static CommandLineArgs? defaultInstance;

        private readonly BaseDictionary<string, string> args = new();
        private readonly BaseDictionary<string, Action<CommandLineArgs>> commands = new();
        private readonly List<string> originalCommandNames = new();
        private string[]? originalCommandLine;

        /// <summary>
        /// Occurs when exception is raised.
        /// </summary>
        public event EventHandler<ThrowExceptionEventArgs>? Error;

        /// <summary>
        /// Gets or sets default <see cref="CommandLineArgs"/> instance.
        /// </summary>
        public static CommandLineArgs Default
        {
            get
            {
                return defaultInstance ??= new();
            }

            set
            {
                defaultInstance = value;
            }
        }

        /// <summary>
        /// Gets a value indicating whether the command line arguments contain two hyphens ("--").
        /// </summary>
        public virtual bool HasTwoHyphens
        {
            get
            {
                if (originalCommandLine is null)
                    return false;
                foreach (var arg in originalCommandLine)
                {
                    if (arg.Trim() == "--")
                        return true;
                }
                return false;
            }
        }

        /// <summary>
        /// Gets the command line arguments that appear after two hyphens ("--"), if present.
        /// </summary>
        public virtual IEnumerable<string> ArgsAfterTwoHyphens
        {
            get
            {
                if (originalCommandLine is null)
                    yield break;
                var ignore = true;
                foreach (var arg in originalCommandLine)
                {
                    if (arg.Trim() == "--")
                    {
                        ignore = false;
                        continue;
                    }

                    if (!ignore)
                    {
                        yield return arg;
                    }
                }
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether to stop parsing arguments
        /// on encountering two hyphens ("--").
        /// </summary>
        public virtual bool StopOnTwoHyphens { get; set; } = false;

        /// <summary>
        /// Gets the command name specified in the command line arguments, or null if no command is specified.
        /// </summary>
        public virtual string? Command
        {
            get
            {
                return originalCommandLine?.Length > 0 ? Coerce(originalCommandLine[0]) : null;

                string Coerce(string arg)
                {
                    arg = arg.Trim();

                    if (arg.StartsWith("-r="))
                        arg = arg.Substring(3);

                    arg = arg.Trim();

                    return arg.Trim().Trim('"', '\'');
                }
            }
        }

        /// <summary>
        /// Gets a value indicating whether the first command line argument is a command.
        /// </summary>
        public virtual bool IsCommandSpecified
        {
            get
            {
                var s = Command;

                if (string.IsNullOrEmpty(s))
                    return false;

                return commands.TryGetValue(s, out _);
            }
        }

        /// <summary>
        /// Gets the original command line arguments as an array of strings,
        /// or null if no arguments have been parsed.
        /// </summary>
        public string[]? CommandLine => originalCommandLine;

        /// <summary>
        /// Gets the collection of command names associated with this instance.
        /// </summary>
        public List<string> CommandNames
        {
            get
            {
                return originalCommandNames;
            }
        }

        /// <summary>
        /// Represents options for running the application, including the application name
        /// to be displayed in the welcome message.
        /// </summary>
        public class RunOptions
        {
            /// <summary>
            /// Gets or sets a value indicating whether to show usage example in the welcome message.
            /// </summary>
            public bool ShowUsageExample { get; set; } = true;

            /// <summary>
            /// Gets or sets the name of the application to be displayed in the welcome message.
            /// </summary>
            public string AppName { get; set; } = "Alternet.UI.RunCmd";

            /// <summary>
            /// Gets or sets the log writer for outputting log messages.
            /// </summary>
            public IStructuredTextWriter? Output { get; set; }

            /// <summary>
            /// Gets the log writer for outputting log messages,
            /// returning a default console log writer if none is specified in <see cref="Output"/> property.
            /// </summary>
            public IStructuredTextWriter SafeOutput
            {
                get
                {
                    return Output ?? LogWriter.Console;
                }
            }
        }

        /// <summary>
        /// Parses the command line arguments, displays a welcome message,
        /// and executes the specified command if provided.
        /// </summary>
        /// <param name="args">The command line arguments.</param>
        /// <param name="options">The options for running the application.</param>
        public virtual void WriteWelcomeAndRunCommand(string[] args, RunOptions options)
        {
            var appName = options.AppName;
            var console = options.SafeOutput;

            console.WriteLine();

            Parse(args);

            var commandName = AsString("-r");

            if (commandName is null || commandName.Length == 0)
            {
                commandName = Command;
            }

            if (HasArgument("-hr"))
            {
                Console.WriteLine("==================================================");
            }

            console.WriteLine($"{appName} (c) 2023-{DateTime.Now.Year} AlterNET Software");

            console.WriteLine();

            if (string.IsNullOrWhiteSpace(commandName))
            {
                LogKnownCommands(options);
                return;
            }

            if (HasArgument("-details"))
            {
                LogCommandArguments(commandName, args, options);
            }

            RunCommand(commandName);
        }

        /// <summary>
        /// Parses command line args of the application and gets "-IsDark"
        /// argument value.
        /// </summary>
        /// <returns></returns>
        public static bool ParseAndGetIsDark()
        {
            return ParseAndGetBool("-IsDark");
        }

        /// <summary>
        /// Parses the command line arguments to determine the '-IsDark' option value.
        /// If the '-IsDark' argument is present and can be parsed as a boolean, its value is returned;
        /// otherwise, null is returned.
        /// </summary>
        /// <returns>The nullable boolean value of the '-IsDark' argument, or null
        /// if the argument is not present or cannot be parsed.</returns>
        public static bool? ParseAndGetIsDarkOrNull()
        {
            return ParseAndGetBoolOrNull("-IsDark");
        }

        /// <summary>
        /// Parses command line args of the application and checks if the specified argument exists.
        /// </summary>
        /// <param name="prmName">Command line argument name. Example: -IsDark.</param>
        /// <returns>True if the argument exists, otherwise false.</returns>
        public static bool ParseAndHasArgument(string prmName)
        {
            Default.Parse();
            var result = Default.HasArgument(prmName);
            return result;
        }

        /// <summary>
        /// Parses command line args of the application and gets
        /// value of the argument specified by the name.
        /// </summary>
        /// <returns>True if the argument exists and can be parsed as a boolean, otherwise false.</returns>
        /// <param name="prmName">Command line argument name. Example: -IsDark.</param>
        public static bool ParseAndGetBool(string prmName)
        {
            Default.Parse();
            var result = Default.AsBool(prmName);
            return result;
        }

        /// <summary>
        /// Parses the specified parameter name and returns its boolean value if available; otherwise, returns null.
        /// </summary>
        /// <remarks>This method relies on the Default class to perform the parsing operation. Ensure that
        /// the Default.Parse() method is called prior to invoking this method to initialize any necessary
        /// state.</remarks>
        /// <param name="prmName">The name of the parameter to parse and evaluate as a boolean value.</param>
        /// <returns>Returns a nullable boolean value: <see langword="true"/>
        /// if the parameter is set to <see langword="true"/>,
        /// <see langword="false"/> if set to <see langword="false"/>,
        /// or <see langword="null"/> if the parameter is not
        /// found or cannot be parsed.</returns>
        public static bool? ParseAndGetBoolOrNull(string prmName)
        {
            Default.Parse();
            var result = Default.AsBoolOrNull(prmName);
            return result;
        }

        /// <summary>
        /// Gets whether argument with the specified name exists in the command line.
        /// </summary>
        /// <param name="argName">Argument name.</param>
        /// <returns>True if the argument exists, otherwise false.</returns>
        public virtual bool HasArgument(string argName)
        {
            if (args.TryGetValue(argName, out _))
                return true;
            return false;
        }

        /// <summary>
        /// Gets command line argument as string and splits it to the array of strings.
        /// Semicolon is used as the separator of the items.
        /// </summary>
        /// <param name="argName">Argument name.</param>
        /// <returns></returns>
        public virtual string[] AsSemicolonArray(string argName)
        {
            var value = AsString(argName);
            var result = value.Split(';');
            return result;
        }

        /// <summary>
        /// Converts the value of the specified command-line argument to a nullable Boolean based on its string
        /// representation.
        /// </summary>
        /// <remarks>If the argument is not present or its value does not match a valid Boolean
        /// representation, the method returns <see langword="null"/>.
        /// Any exceptions encountered during conversion are
        /// handled by invoking the OnError method.</remarks>
        /// <param name="argName">The name of the command-line argument whose value is to be converted.
        /// The argument's value is expected to be
        /// 'true' or 'false', case-insensitive.</param>
        /// <returns>A nullable Boolean value: <see langword="true"/> if the argument value is 'true';
        /// <see langword="false"/> if the argument value is 'false';
        /// otherwise, <see langword="null"/> if the argument is not found or cannot be
        /// converted.</returns>
        public virtual bool? AsBoolOrNull(string argName)
        {
            try
            {
                if (args.TryGetValue(argName, out string? value))
                {
                    value = value.ToLower().Trim();
                    if (value == "true")
                        return true;
                    if (value == "false")
                        return false;
                }

                return null;
            }
            catch (Exception e)
            {
                OnError(e);
                return null;
            }
        }

        /// <summary>
        /// Attempts to execute a command by its name, returning a value
        /// that indicates whether the command was found
        /// and executed successfully.
        /// </summary>
        /// <remarks>If the specified command name does not match any registered command, or if an error
        /// occurs during execution, the method returns false.
        /// Command names are matched in a case-insensitive manner
        /// after trimming whitespace and surrounding quotes.</remarks>
        /// <param name="originalName">The name of the command to execute.
        /// Leading and trailing whitespace and quotes are ignored. The comparison
        /// is case-insensitive. Cannot be null or whitespace.</param>
        /// <returns>true if the command was found and executed without error; otherwise, false.</returns>
        public virtual bool RunCommand(string? originalName)
        {
            if (originalName is null || string.IsNullOrWhiteSpace(originalName))
                return false;

            var name = originalName.ToLower().Trim().Trim('"', '\'');

            if (commands.TryGetValue(name, out var action))
            {
                if (action is null)
                    return false;
                try
                {
                    action(this);
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Error running command: {originalName}");
                    LogUtils.LogException(e);
                    LogUtils.LogExceptionToConsole(e);
                    return false;
                }
                return true;
            }

            return false;
        }

        /// <summary>
        /// Registers a new command with the specified name and associated
        /// action to be executed when the command is
        /// invoked.
        /// </summary>
        /// <remarks>If a command with the same name (case-insensitive) is already registered, it will be
        /// overwritten. Use this method to extend the set of available commands at runtime.</remarks>
        /// <param name="name">The name of the command to register. Cannot be null or empty.
        /// Command names are case-insensitive.</param>
        /// <param name="action">The action to execute when the command is invoked.
        /// The action receives the parsed command-line arguments.</param>
        /// <param name="example">An optional example string demonstrating how to use the command.
        /// May be null if no example is provided.</param>
        public virtual void RegisterCommand(string name, Action<CommandLineArgs> action, string? example = null)
        {
            originalCommandNames.Add(name);
            commands.Add(name.ToLower(), action);
        }

        /// <summary>
        /// Gets command line argument as enum value.
        /// </summary>
        /// <typeparam name="TEnum"> The type of the enum.</typeparam>
        /// <param name="argName">The name of the argument.</param>
        /// <param name="defaultValue">The default value to return
        /// if the argument is not found or cannot be parsed.</param>
        /// <returns>The parsed enum value or the default value.</returns>
        public virtual TEnum AsEnum<TEnum>(string argName, TEnum defaultValue = default)
            where TEnum : struct
        {
            try
            {
                if (args.TryGetValue(argName, out string? value))
                {
                    if (Enum.TryParse<TEnum>(value, true, out var result))
                        return result;
                }

                return defaultValue;
            }
            catch (Exception e)
            {
                OnError(e);
                return defaultValue;
            }
        }

        /// <summary>
        /// Gets command line argument as boolean.
        /// </summary>
        /// <param name="argName">Argument name.</param>
        /// <param name="defaultValue">Default value.
        /// Used if argument is not specified in the command line.</param>
        /// <returns></returns>
        public virtual bool AsBool(string argName, bool defaultValue = false)
        {
            try
            {
                if (args.TryGetValue(argName, out string? value))
                    return value.ToLower().Trim() == "true";
                return defaultValue;
            }
            catch (Exception e)
            {
                OnError(e);
                return defaultValue;
            }
        }

        /// <summary>
        /// Gets command line argument as string.
        /// </summary>
        /// <param name="argName">Argument name.</param>
        /// <param name="defaultValue">Default value.
        /// Used if argument is not specified in the command line.</param>
        /// <returns></returns>
        public virtual string AsString(string argName, string? defaultValue = null)
        {
            defaultValue ??= string.Empty;

            try
            {
                if (args.TryGetValue(argName, out string? value))
                    return value;
                return defaultValue;
            }
            catch (Exception e)
            {
                OnError(e);
                return defaultValue;
            }
        }

        /// <summary>
        /// Gets command line argument as <see cref="long"/>.
        /// </summary>
        /// <param name="argName">Argument name.</param>
        /// <param name="defaultValue">Default value.
        /// Used if argument is not specified in the command line.</param>
        /// <returns></returns>
        public virtual long AsLong(string argName, long defaultValue = default)
        {
            try
            {
                if (args.TryGetValue(argName, out string? value))
                    return Convert.ToInt64(value);
                return defaultValue;
            }
            catch (Exception e)
            {
                OnError(e);
                return defaultValue;
            }
        }

        /// <summary>
        /// Retrieves the value associated with the specified argument name and converts it to an integer.
        /// </summary>
        /// <remarks>If the argument is not present or cannot be converted to an integer, the method
        /// returns the provided default value. Errors encountered during
        /// conversion are handled internally and do not
        /// propagate to the caller.</remarks>
        /// <param name="argName">The name of the argument to retrieve
        /// and convert to an integer. Cannot be null.</param>
        /// <param name="defaultValue">The value to return if the argument
        /// is not found or cannot be converted to an integer. The default is 0.</param>
        /// <returns>The integer value of the specified argument if found and convertible;
        /// otherwise, the specified default
        /// value.</returns>
        public virtual int AsInt(string argName, int defaultValue = default)
        {
            try
            {
                if (args.TryGetValue(argName, out string? value))
                    return Convert.ToInt32(value);
                return defaultValue;
            }
            catch (Exception e)
            {
                OnError(e);
                return defaultValue;
            }
        }

        /// <summary>
        /// Retrieves the value associated with the specified argument name
        /// as a byte, or returns the specified default
        /// value if the argument is not found or cannot be converted.
        /// </summary>
        /// <param name="argName">The name of the argument to retrieve from the argument collection.</param>
        /// <param name="defaultValue">The value to return if the argument
        /// is not found or cannot be converted to a byte. The default is 0.</param>
        /// <returns>The byte value of the specified argument if found and convertible;
        /// otherwise, the specified default value.</returns>
        public virtual byte AsByte(string argName, byte defaultValue = default)
        {
            try
            {
                if (args.TryGetValue(argName, out string? value))
                    return Convert.ToByte(value);
                return defaultValue;
            }
            catch (Exception e)
            {
                OnError(e);
                return defaultValue;
            }
        }

        /// <summary>
        /// Gets command line argument as <see cref="double"/>.
        /// </summary>
        /// <param name="argName">Argument name.</param>
        /// <param name="defaultValue">Default value.
        /// Used if argument is not specified in the command line.</param>
        /// <returns></returns>
        public virtual double AsDouble(string argName, double defaultValue = default)
        {
            try
            {
                if (args.TryGetValue(argName, out string? value))
                    return Convert.ToDouble(value);
                return defaultValue;
            }
            catch (Exception e)
            {
                OnError(e);
                return defaultValue;
            }
        }

        /// <summary>
        /// Retrieves the value associated with the specified argument
        /// name as a single-precision floating-point number.
        /// </summary>
        /// <remarks>If the argument is present but cannot be converted to a float, the method returns the
        /// specified default value and may trigger error handling logic.</remarks>
        /// <param name="argName">The name of the argument to retrieve. Cannot be null.</param>
        /// <param name="defaultValue">The value to return if the argument is not found
        /// or cannot be converted to a float. The default is 0.</param>
        /// <returns>The argument value converted to a float if found and convertible;
        /// otherwise, the specified default value.</returns>
        public virtual float AsFloat(string argName, float defaultValue = default)
        {
            try
            {
                if (args.TryGetValue(argName, out string? value))
                    return Convert.ToSingle(value);
                return defaultValue;
            }
            catch (Exception e)
            {
                OnError(e);
                return defaultValue;
            }
        }

        /// <summary>
        /// Returns a string that represents the current object.
        /// </summary>
        /// <returns>A string that represents the current object.</returns>
        public override string ToString()
        {
            string result = string.Empty;
            foreach (var s in args.Keys)
            {
                string v = args[s];
                result += "[" + s + "] = [" + v + "]; ";
            }

            return result;
        }

        /// <summary>
        /// Parses command line arguments from <see cref="Environment.GetCommandLineArgs"/>.
        /// </summary>
        public virtual void Parse(bool reset = true)
        {
            if (reset)
                Reset();
            var args = Environment.GetCommandLineArgs();
            Parse(args);
        }

        /// <summary>
        /// Resets parsed command line arguments as if no arguments were specified.
        /// </summary>
        public virtual void Reset()
        {
            originalCommandLine = null;
            args.Clear();
        }

        /// <summary>
        /// Parses command line arguments.
        /// </summary>
        /// <param name="args">Command line arguments.</param>
        public virtual void Parse(string[] args)
        {
            originalCommandLine = args;

            void ParseArg(string arg)
            {
                string[] words = arg.Trim().Split('=');
                words[0] = ReplaceHtmlChars(words[0]);
                if (words.Length > 1)
                {
                    words[1] = ReplaceHtmlChars(words[1]).Trim('"');
                    this.args![words[0]] = words[1];
                }
                else
                {
                    this.args![words[0]] = string.Empty;
                }
            }

            foreach (string arg in args)
            {
                try
                {
                    if (StopOnTwoHyphens && arg.Trim() == "--")
                        break;

                    ParseArg(arg);
                }
                catch (Exception e)
                {
                    OnError(e);
                }
            }
        }

        /// <summary>
        /// Parses command line defaults.
        /// </summary>
        /// <param name="defaultArgs">Command line default separated by semicolon.</param>
        public virtual void ParseDefaults(string defaultArgs)
        {
            try
            {
                if (string.IsNullOrEmpty(defaultArgs))
                    return;
                defaultArgs = ReplaceHtmlChars(defaultArgs);
                string[] args = defaultArgs.Split(';');
                Parse(args);
            }
            catch (Exception e)
            {
                OnError(e);
            }
        }

        /// <summary>
        /// Logs known commands and usage information to the console, including the application name,
        /// available commands, and an example of how to use the application with command-line arguments.
        /// </summary>
        /// <param name="options"></param>
        protected virtual void LogKnownCommands(RunOptions options)
        {
            var appName = options.AppName;
            var console = options.SafeOutput;

            console.WriteLine("No commands are specified.");
            console.WriteLine();
            console.WriteLine("Known commands:");
            console.WriteLine();

            var commands = CommandNames;

            foreach (var command in commands)
            {
                console.WriteLine(command);
            }

            string ext = App.IsWindowsOS ? ".exe" : string.Empty;

            console.WriteLine();
            console.WriteLine("Usage:");
            console.WriteLine($"{appName}{ext} -r=<CommandName> [Parameters]");

            if (options.ShowUsageExample)
            {
                console.WriteLine();
                console.WriteLine("Usage example:");
                console.WriteLine($"{appName}{ext} -r=zipFolder Folder=\"d:\\testFolder\" Result=\"d:\\result.zip\"");
            }
        }

        /// <summary>
        /// Logs the details of the specified command, including its name and the associated command-line arguments,
        /// </summary>
        /// <param name="commandName">The name of the command.</param>
        /// <param name="args">The command-line arguments.</param>
        /// <param name="options">The run options.</param>
        protected virtual void LogCommandArguments(string commandName, string[] args, RunOptions options)
        {
            var console = options.SafeOutput;

            console.WriteLine($"Commands: {commandName}");
            console.WriteLine();
            console.WriteLine("Arguments:");

            foreach (var a in args)
            {
                console.WriteLine($"[{a}]");
            }

            console.WriteLine();
        }

        /// <summary>
        /// Raised on error. Calls <see cref="Error"/> event.
        /// </summary>
        /// <param name="e">Exception.</param>
        protected virtual void OnError(Exception e)
        {
            if (Error is null)
                return;
            ThrowExceptionEventArgs args = new(e);
            Error(this, args);
            if (args.ThrowIt)
                throw e;
        }

        /// <summary>
        /// Replaces special html characters. By default only double quotes are replaced.
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        protected virtual string ReplaceHtmlChars(string s)
        {
            return s.Trim().Replace("&quot;", "\"");
        }
    }
}
