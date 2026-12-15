namespace VR.BulkUninstaller.Core.Models.Enums
{
    /// <summary>
    /// How sure the search is that an item belongs to the removed app (BCU's confidence levels).
    /// </summary>
    public enum LeftoverConfidence
    {
        Bad,
        Questionable,
        Good,
        VeryGood,
    }
}
