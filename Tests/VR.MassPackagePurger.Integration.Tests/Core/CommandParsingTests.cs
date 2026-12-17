using System;

using Klocman.Tools;

namespace VR.MassPackagePurger.Integration.Tests.Core
{
    /// <summary>
    /// Characterization tests of BCU's command splitting (ProcessTools.SeparateArgsFromCommand): every uninstall,
    /// modify and helper command goes through it before it runs, so its behaviour is pinned before the code moves.
    /// </summary>
    public class CommandParsingTests
    {
        [TestCase(@"""C:\Program Files\App\unins000.exe""", @"C:\Program Files\App\unins000.exe", "")]
        [TestCase(@"""C:\Program Files\App\unins000.exe"" /SILENT", @"C:\Program Files\App\unins000.exe", "/SILENT")]
        [TestCase(@"C:\Program Files\App\uninstall.exe", @"C:\Program Files\App\uninstall.exe", "")]
        [TestCase(@"C:\Program Files\App\uninstall.exe /S", @"C:\Program Files\App\uninstall.exe", "/S")]
        [TestCase(@"MsiExec.exe /X{A5DFFAED-47E1-4864-9165-E3DC908646FA}", "MsiExec.exe", "/X{A5DFFAED-47E1-4864-9165-E3DC908646FA}")]
        [TestCase(@"rundll32.exe C:\Windows\x.dll,Run", "rundll32.exe", @"C:\Windows\x.dll,Run")]
        [TestCase(@"""C:\App Dir\setup.exe"" --uninstall --msedge-beta", @"C:\App Dir\setup.exe", "--uninstall --msedge-beta")]
        public void SplitsFileNameAndArguments(string command, string fileName, string arguments)
        {
            var result = ProcessTools.SeparateArgsFromCommand(command);

            Assert.Multiple(() =>
            {
                Assert.That(result.FileName, Is.EqualTo(fileName));
                Assert.That((result.Arguments ?? string.Empty).Trim(), Is.EqualTo(arguments));
            });
        }

        [Test]
        public void EmptyCommandIsRejected()
        {
            Assert.Throws<ArgumentException>(() => ProcessTools.SeparateArgsFromCommand("   "));
        }

        [Test]
        public void MissingClosingQuoteIsRejected()
        {
            Assert.Throws<FormatException>(() => ProcessTools.SeparateArgsFromCommand(@"""C:\App\unins000.exe /S"));
        }

        [Test]
        public void TryParseReportsFailureInsteadOfThrowing()
        {
            var parsed = ProcessStartCommand.TryParse(@"""C:\App\unins000.exe /S", out var result);

            Assert.Multiple(() =>
            {
                Assert.That(parsed, Is.False);
                Assert.That(result, Is.Null);
            });
        }

        [Test]
        public void CommandLineQuotesTheFileName()
        {
            var command = new ProcessStartCommand(@"C:\App Dir\uninstall.exe", "/S");

            Assert.That(command.ToCommandLine(), Is.EqualTo(@"""C:\App Dir\uninstall.exe"" /S"));
        }
    }
}
