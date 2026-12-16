namespace VR.BulkUninstaller.Core.Models.Lists
{
    /// <summary>
    /// An uninstall list (BCU .bcul): an app is shown when an include filter matches and no exclude filter does.
    /// </summary>
    public class UninstallListDocument
    {
        public List<ListFilter> Filters { get; set; } = [];
    }
}
