namespace VR.BulkUninstaller.Core.Models.Enums
{
    /// <summary>
    /// How the search text is compared (BCU search options).
    /// </summary>
    public enum SearchComparison
    {
        Contains,
        AnyWord,
        Equals,
        StartsWith,
        EndsWith,
        Regex,
    }
}
