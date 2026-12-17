using VR.MassPackagePurger.Interfaces;
using VR.MassPackagePurger.ViewModels.Helpers;

namespace VR.MassPackagePurger.UI.Services
{
    public class LocTextProvider : ITextProvider
    {
        public string Get(string key)
        {
            return Loc.Get(key);
        }
    }
}