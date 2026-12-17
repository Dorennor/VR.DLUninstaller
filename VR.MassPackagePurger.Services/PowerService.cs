using Klocman.Tools;

using VR.MassPackagePurger.Interfaces;

namespace VR.MassPackagePurger.Services
{
    public class PowerService : IPowerService
    {
        public bool Sleep()
        {
            return SleepControls.PutToSleep();
        }
    }
}