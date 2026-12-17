namespace VR.MassPackagePurger.Cli
{
    /// <summary>
    /// BCU-console output: with /F the serialized data owns standard output and every message goes to standard error.
    /// </summary>
    public sealed class CliOutput
    {
        private readonly TextWriter messages;

        public CliOutput(bool dataOnStandardOutput, bool verbose)
        {
            this.Verbose = verbose;
            this.messages = Console.Out;

            if (dataOnStandardOutput)
                this.messages = Console.Error;
        }

        public bool Verbose { get; }

        public void Line(string text)
        {
            this.messages.WriteLine(text);
        }

        public void Detail(string text)
        {
            if (this.Verbose)
                this.messages.WriteLine(text);
        }

        public static void Data(string text)
        {
            Console.Out.WriteLine(text);
        }

        /// <summary>
        /// [Y]es/[N]o; anything but Y is no. Without a console to read from, the answer is no.
        /// </summary>
        public bool Confirm(string question)
        {
            this.messages.WriteLine(question + " [Y]es/[N]o");

            if (Console.IsInputRedirected)
                return string.Equals(Console.ReadLine()?.Trim(), "y", StringComparison.OrdinalIgnoreCase);

            return Console.ReadKey(true).Key == ConsoleKey.Y;
        }
    }
}