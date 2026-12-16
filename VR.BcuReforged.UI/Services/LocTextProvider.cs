using VR.BcuReforged.Interfaces;
using VR.BcuReforged.UI.Helpers;
using VR.BcuReforged.ViewModels.Helpers;

namespace VR.BcuReforged.UI.Services
{
    public class LocTextProvider : ITextProvider
    {
        public string Get(string key)
        {
            return Loc.Get(key);
        }
    }
}
