using System;

using UninstallTools;
using UninstallTools.Factory.InfoAdders;

namespace VR.MassPackagePurger.Integration.Tests.Core
{
    /// <summary>
    /// The quiet (and generated) uninstall commands BCU builds per installer type: the golden "this exact command would
    /// run" checks. Nothing runs here.
    /// </summary>
    [NonParallelizable]
    public class QuietUninstallStringTests
    {
        private static readonly Guid ProductCode = new("A5DFFAED-47E1-4864-9165-E3DC908646FA");

        private bool quietAutomatization;

        [SetUp]
        public void RememberGlobalConfig()
        {
            this.quietAutomatization = UninstallToolsGlobalConfig.QuietAutomatization;
        }

        [TearDown]
        public void RestoreGlobalConfig()
        {
            UninstallToolsGlobalConfig.QuietAutomatization = this.quietAutomatization;
        }

        [Test]
        public void InnoSetupGetsVerySilentWithoutRestart()
        {
            UninstallToolsGlobalConfig.QuietAutomatization = true;
            var entry = new ApplicationUninstallerEntry
            {
                UninstallerKind = UninstallerType.InnoSetup,
                UninstallString = @"""C:\Program Files\App\unins000.exe"" /LOG",
            };

            new InnoSetupQuietUninstallStringGenerator().AddMissingInformation(entry);

            Assert.That(entry.QuietUninstallString,
                Is.EqualTo(@"""C:\Program Files\App\unins000.exe"" /VERYSILENT /SUPPRESSMSGBOXES /NORESTART"));
        }

        [Test]
        public void InnoSetupStaysLoudWhenQuietAutomationIsOff()
        {
            UninstallToolsGlobalConfig.QuietAutomatization = false;
            var entry = new ApplicationUninstallerEntry
            {
                UninstallerKind = UninstallerType.InnoSetup,
                UninstallString = @"""C:\Program Files\App\unins000.exe""",
            };

            new InnoSetupQuietUninstallStringGenerator().AddMissingInformation(entry);

            Assert.That(entry.QuietUninstallString, Is.Null.Or.Empty);
        }

        [Test]
        public void MsiGetsBothCommandsFromTheProductCode()
        {
            var entry = new ApplicationUninstallerEntry
            {
                UninstallerKind = UninstallerType.Msiexec,
                BundleProviderKey = ProductCode,
            };

            new MsiUninstallStringGenerator().AddMissingInformation(entry);

            Assert.Multiple(() =>
            {
                Assert.That(entry.UninstallString, Is.EqualTo("MsiExec.exe /X{a5dffaed-47e1-4864-9165-e3dc908646fa}"));
                Assert.That(entry.QuietUninstallString,
                    Is.EqualTo("MsiExec.exe /qb /X{a5dffaed-47e1-4864-9165-e3dc908646fa} REBOOT=ReallySuppress /norestart"));
            });
        }

        [Test]
        public void MsiKeepsTheCommandsTheRegistryGave()
        {
            var entry = new ApplicationUninstallerEntry
            {
                UninstallerKind = UninstallerType.Msiexec,
                BundleProviderKey = ProductCode,
                UninstallString = "MsiExec.exe /I{A5DFFAED-47E1-4864-9165-E3DC908646FA}",
                QuietUninstallString = "custom quiet",
            };

            new MsiUninstallStringGenerator().AddMissingInformation(entry);

            Assert.Multiple(() =>
            {
                Assert.That(entry.UninstallString, Is.EqualTo("MsiExec.exe /I{A5DFFAED-47E1-4864-9165-E3DC908646FA}"));
                Assert.That(entry.QuietUninstallString, Is.EqualTo("custom quiet"));
            });
        }

        [Test]
        public void EdgeDeveloperBuildsGetForceUninstall()
        {
            var entry = new ApplicationUninstallerEntry
            {
                UninstallString = @"""C:\Program Files (x86)\Microsoft\Edge Beta\Application\setup.exe"" --uninstall --msedge-beta --system-level",
            };

            new PredefinedAppQuietUninstallStringGenerator().AddMissingInformation(entry);

            Assert.That(entry.QuietUninstallString,
                Is.EqualTo(@"""C:\Program Files (x86)\Microsoft\Edge Beta\Application\setup.exe"" --force-uninstall --msedge-beta --system-level"));
        }

        [Test]
        public void QuietOnlyEntriesGetItAsTheUninstallString()
        {
            var entry = new ApplicationUninstallerEntry { QuietUninstallString = @"""C:\App\uninstall.exe"" /S" };

            new QuietUninstallStringCopier().AddMissingInformation(entry);

            Assert.That(entry.UninstallString, Is.EqualTo(@"""C:\App\uninstall.exe"" /S"));
        }
    }
}
