using VR.Dlu.Interfaces;
using VR.Dlu.UI.Helpers;
using VR.Dlu.ViewModels.Helpers;

namespace VR.Dlu.UI.Services
{
    public class LocTextProvider : ITextProvider
    {
        public string Get(string key)
        {
            return Loc.Get(key);
        }
    }
}
