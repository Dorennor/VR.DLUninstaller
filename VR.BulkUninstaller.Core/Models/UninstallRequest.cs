namespace VR.BulkUninstaller.Core.Models
{
    /// <summary>
    /// One app to uninstall and whether to run its quiet uninstaller (only honoured when it has one).
    /// </summary>
    public sealed record UninstallRequest(InstalledApp App, bool Quiet);
}
