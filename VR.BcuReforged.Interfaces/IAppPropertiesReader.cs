using VR.BcuReforged.Models;
using VR.BcuReforged.Models.Enums;

namespace VR.BcuReforged.Interfaces
{
    /// <summary>
    /// Reads a Properties tab fresh each time (registry and files may have changed; nothing is cached).
    /// </summary>
    public interface IAppPropertiesReader
    {
        PropertyPageResult Read(InstalledApp app, PropertyPage page);
    }
}
