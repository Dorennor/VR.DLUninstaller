using VR.MassPackagePurger.Helpers.Script;

namespace VR.MassPackagePurger.Integration.Tests.Helpers.Script
{
    /// <summary>
    /// ScriptHelper.exe's command line, BCU's rules and messages.
    /// </summary>
    public class ScriptCommandLineTests
    {
        [TestCase("list")]
        [TestCase("L")]
        public void List(string arg)
        {
            Assert.That(ScriptCommandLine.Parse([arg]), Is.EqualTo(new ScriptCommand(ScriptCommandKind.List, null)));
        }

        [TestCase("uninstall", "Tweak-MouseAcceleration")]
        [TestCase("U", "Tweak-MouseAcceleration")]
        public void UninstallKeepsTheIdsCase(string command, string id)
        {
            Assert.That(ScriptCommandLine.Parse([command, id]), Is.EqualTo(new ScriptCommand(ScriptCommandKind.Uninstall, id)));
        }

        [Test]
        public void IdMayComeFirst()
        {
            Assert.That(ScriptCommandLine.Parse(["Tweak-X", "u"]).TweakId, Is.EqualTo("Tweak-X"));
        }

        [TestCase(new string[0], "No commands specified")]
        [TestCase(new[] { "Tweak-X" }, "No commands specified")]
        [TestCase(new[] { "list", "u" }, "Multiple commands specified")]
        [TestCase(new[] { "u", "a", "b" }, "Too many parameters")]
        [TestCase(new[] { "uninstall" }, "Missing ID parameter for what to uninstall")]
        public void Errors(string[] args, string message)
        {
            var error = Assert.Throws<FormatException>(() => ScriptCommandLine.Parse(args));

            Assert.That(error?.Message, Is.EqualTo(message));
        }
    }
}
