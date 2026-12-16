using Klocman.Tools;

using VR.BcuReforged.Interfaces;

namespace VR.BcuReforged.Services
{
    public class PowerService : IPowerService
    {
        public bool Sleep()
        {
            return SleepControls.PutToSleep();
        }
    }
}
