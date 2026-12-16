using UninstallTools.Startup.Service;

using VR.BulkUninstaller.Core.Models;
using VR.BulkUninstaller.Core.Models.Enums;

namespace VR.BulkUninstaller.Tests.Services
{
    public class StartupItemTests
    {
        [Test]
        public void MapsServiceEntry()
        {
            var item = new StartupItem(new ServiceEntry("VrTestMissingService", "Missing service", @"""C:\Missing\svc.exe"" -run"));

            Assert.Multiple(() =>
            {
                Assert.That(item.Kind, Is.EqualTo(StartupKind.Service));
                Assert.That(item.Name, Is.EqualTo("VrTestMissingService"));
                Assert.That(item.Command, Is.EqualTo(@"""C:\Missing\svc.exe"" -run"));
                Assert.That(item.CommandFilePath, Is.EqualTo(@"C:\Missing\svc.exe"));
                Assert.That(item.IsNormal, Is.False);
                Assert.That(item.IsLink, Is.False);
                Assert.That(item.AllUsers, Is.False);
                Assert.That(item.ToString(), Does.Contain("VrTestMissingService").And.Contain("-run"));
            });
        }
    }
}
