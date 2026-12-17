using VR.DLUninstaller.Models;
using VR.DLUninstaller.Models.Enums;

namespace VR.DLUninstaller.Interfaces
{
    /// <summary>
    /// Reads a Properties tab fresh each time (registry and files may have changed; nothing is cached).
    /// </summary>
    public interface IAppPropertiesReader
    {
        PropertyPageResult Read(InstalledApp app, PropertyPage page);
    }
}