using VR.DLUninstaller.Interfaces;
using VR.DLUninstaller.ViewModels.Helpers;

namespace VR.DLUninstaller.UI.Services
{
    public class LocTextProvider : ITextProvider
    {
        public string Get(string key)
        {
            return Loc.Get(key);
        }
    }
}