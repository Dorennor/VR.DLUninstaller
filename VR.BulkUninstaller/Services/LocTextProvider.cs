using VR.BulkUninstaller.Core.Interfaces;
using VR.BulkUninstaller.Helpers;

namespace VR.BulkUninstaller.Services
{
    public class LocTextProvider : ITextProvider
    {
        public string Get(string key)
        {
            return Loc.Get(key);
        }
    }
}
