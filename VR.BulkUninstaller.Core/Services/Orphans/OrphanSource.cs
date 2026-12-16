using UninstallTools;
using UninstallTools.Junk;
using UninstallTools.Junk.Containers;

namespace VR.BulkUninstaller.Core.Services.Orphans
{
    /// <summary>
    /// The "source" of orphan results: only its category name is used (it groups the review list).
    /// </summary>
    internal sealed class OrphanSource : IJunkCreator
    {
        public OrphanSource(string categoryName)
        {
            this.CategoryName = categoryName;
        }

        public string CategoryName { get; }

        public void Setup(ICollection<ApplicationUninstallerEntry> allUninstallers)
        {
        }

        public IEnumerable<IJunkResult> FindJunk(ApplicationUninstallerEntry target)
        {
            return [];
        }
    }
}
