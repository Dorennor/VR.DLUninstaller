using VR.BulkUninstaller.Core.Models;
using VR.BulkUninstaller.Core.Models.Enums;

namespace VR.BulkUninstaller.Core.Interfaces
{
    /// <summary>
    /// Reads a Properties tab fresh each time (registry and files may have changed; nothing is cached).
    /// </summary>
    public interface IAppPropertiesReader
    {
        PropertyPageResult Read(InstalledApp app, PropertyPage page);
    }
}
