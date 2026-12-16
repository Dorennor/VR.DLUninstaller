
using VR.BulkUninstaller.Interfaces;

namespace VR.BulkUninstaller.Services
{
    /// <summary>
    /// BCU "Prevent system shutdown/restart": answers Windows' end-session query with "no" and registers a reason.
    /// </summary>
    public class ShutdownBlocker : IShutdownBlocker
    {
        public IDisposable Block(string reason)
        {
            return new ShutdownBlock(reason);
        }
    }
}
