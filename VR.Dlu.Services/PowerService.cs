using Klocman.Tools;

using VR.Dlu.Interfaces;

namespace VR.Dlu.Services
{
    public class PowerService : IPowerService
    {
        public bool Sleep()
        {
            return SleepControls.PutToSleep();
        }
    }
}
