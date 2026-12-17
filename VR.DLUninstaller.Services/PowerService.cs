using Klocman.Tools;

using VR.DLUninstaller.Interfaces;

namespace VR.DLUninstaller.Services
{
    public class PowerService : IPowerService
    {
        public bool Sleep()
        {
            return SleepControls.PutToSleep();
        }
    }
}