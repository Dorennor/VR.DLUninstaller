using VR.Dlu.Models;
using VR.Dlu.Models.Enums;

namespace VR.Dlu.Interfaces
{
    /// <summary>
    /// Reads a Properties tab fresh each time (registry and files may have changed; nothing is cached).
    /// </summary>
    public interface IAppPropertiesReader
    {
        PropertyPageResult Read(InstalledApp app, PropertyPage page);
    }
}
