using VR.MassPackagePurger.Helpers.WindowsUpdate;

namespace VR.MassPackagePurger.Integration.Tests.Helpers.WindowsUpdate
{
    /// <summary>
    /// WinUpdateHelper.exe's command line and error descriptions.
    /// </summary>
    public class WindowsUpdateCommandLineTests
    {
        [Test]
        public void List()
        {
            Assert.That(WindowsUpdateCommandLine.Parse(["l"]), Is.EqualTo(new WindowsUpdateCommand(WindowsUpdateCommandKind.List, null)));
        }

        [Test]
        public void Uninstall()
        {
            var command = WindowsUpdateCommandLine.Parse(["UNINSTALL", "c01629fc-64ea-45f3-b7cb-cabc7d566933"]);

            Assert.That(command, Is.EqualTo(new WindowsUpdateCommand(WindowsUpdateCommandKind.Uninstall, "c01629fc-64ea-45f3-b7cb-cabc7d566933")));
        }

        [TestCase(new string[0], "No commands specified")]
        [TestCase(new[] { "uninstall" }, "No UpdateID specified")]
        [TestCase(new[] { "list", "uninstall" }, "Multiple commands specified")]
        [TestCase(new[] { "list", "abc" }, "Unknown argument: abc")]
        [TestCase(new[] { "u", "a", "b" }, "Multiple UpdateIDs specified")]
        public void MistakesAreArgumentErrors(string[] args, string message)
        {
            var error = Assert.Throws<ArgumentException>(() => WindowsUpdateCommandLine.Parse(args));

            Assert.That(error?.Message, Is.EqualTo(message));
        }

        [Test]
        public void KnownErrorIsDescribed()
        {
            Assert.That(WindowsUpdateErrors.Describe(0x240005), Does.StartWith("WU_S_REBOOT_REQUIRED - "));
        }

        [Test]
        public void UnknownErrorIsDescribedInsteadOfThrowing()
        {
            Assert.That(WindowsUpdateErrors.Describe(0x12345678), Is.EqualTo("Unknown HRESULT code: 0x12345678."));
        }
    }
}
