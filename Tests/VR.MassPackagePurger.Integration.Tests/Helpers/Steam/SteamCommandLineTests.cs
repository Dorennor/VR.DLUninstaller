using VR.MassPackagePurger.Helpers.Steam;

namespace VR.MassPackagePurger.Integration.Tests.Helpers.Steam
{
    /// <summary>
    /// SteamHelper.exe's command line, as the core calls it ("steam", "l /i", "uninstall [/silent] id").
    /// </summary>
    public class SteamCommandLineTests
    {
        [Test]
        public void SteamFolder()
        {
            Assert.That(SteamCommandLine.Parse(["steam"]), Is.EqualTo(new SteamCommand(SteamCommandKind.SteamDir, 0, false, false)));
        }

        [Test]
        public void ListWithInfo()
        {
            Assert.That(SteamCommandLine.Parse(["l", "/i"]), Is.EqualTo(new SteamCommand(SteamCommandKind.List, 0, false, true)));
        }

        [Test]
        public void LongNamesAndAnyCase()
        {
            Assert.That(SteamCommandLine.Parse(["LIST", "/Info"]), Is.EqualTo(new SteamCommand(SteamCommandKind.List, 0, false, true)));
        }

        [Test]
        public void LoudUninstall()
        {
            Assert.That(SteamCommandLine.Parse(["uninstall", "440"]), Is.EqualTo(new SteamCommand(SteamCommandKind.Uninstall, 440, false, false)));
        }

        [Test]
        public void QuietUninstall()
        {
            Assert.That(SteamCommandLine.Parse(["uninstall", "/silent", "440"]), Is.EqualTo(new SteamCommand(SteamCommandKind.Uninstall, 440, true, false)));
        }

        [Test]
        public void Info()
        {
            Assert.That(SteamCommandLine.Parse(["i", "570"]), Is.EqualTo(new SteamCommand(SteamCommandKind.GetInfo, 570, false, false)));
        }

        [TestCase(new string[0], "No commands specified")]
        [TestCase(new[] { "uninstall" }, "No AppID specified")]
        [TestCase(new[] { "list", "steam" }, "Multiple commands specified")]
        [TestCase(new[] { "uninstall", "1", "2" }, "Multiple AppIDs specified")]
        [TestCase(new[] { "uninstall", "abc" }, "Unknown argument: abc")]
        [TestCase(new[] { "/silent", "uninstall", "1" }, "/silent must follow the uninstall command")]
        [TestCase(new[] { "uninstall", "/info", "1" }, "/info must follow the list command")]
        public void MistakesAreFormatErrors(string[] args, string message)
        {
            var error = Assert.Throws<FormatException>(() => SteamCommandLine.Parse(args));

            Assert.That(error?.Message, Is.EqualTo(message));
        }
    }
}
