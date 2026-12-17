using VR.MassPackagePurger.Models;
using VR.MassPackagePurger.Models.Enums;

namespace VR.MassPackagePurger.Interfaces
{
    /// <summary>
    /// Reads a Properties tab fresh each time (registry and files may have changed; nothing is cached).
    /// </summary>
    public interface IAppPropertiesReader
    {
        PropertyPageResult Read(InstalledApp app, PropertyPage page);
    }
}