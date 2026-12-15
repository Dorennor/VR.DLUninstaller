using VR.BulkUninstaller.Core.Models;

namespace VR.BulkUninstaller.Core.Interfaces
{
    /// <summary>
    /// Finds the installed apps (registry, Steam, Store, Chocolatey, Scoop, Windows features, orphaned folders...).
    /// </summary>
    public interface IAppCatalog
    {
        Task<IReadOnlyList<InstalledApp>> LoadAsync(IProgress<CatalogProgress>? progress, CancellationToken cancellationToken);
    }
}
