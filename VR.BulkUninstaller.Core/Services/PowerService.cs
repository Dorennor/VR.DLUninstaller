using Klocman.Tools;

using VR.BulkUninstaller.Core.Interfaces;

namespace VR.BulkUninstaller.Core.Services
{
    public class PowerService : IPowerService
    {
        public bool Sleep()
        {
            return SleepControls.PutToSleep();
        }
    }
}
