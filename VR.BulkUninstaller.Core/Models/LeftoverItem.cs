using UninstallTools.Junk.Containers;

using VR.BulkUninstaller.Core.Models.Enums;

namespace VR.BulkUninstaller.Core.Models
{
    /// <summary>
    /// One leftover found after an uninstall. <see cref="Junk"/> is the BCU result that knows how to back up and delete it.
    /// </summary>
    public class LeftoverItem
    {
        public LeftoverItem(IJunkResult junk)
        {
            this.Junk = junk;
        }

        public IJunkResult Junk { get; }

        public required string AppName { get; init; }

        /// <summary>
        /// Path of the folder, file or registry key (or a description for startup entries and commands).
        /// </summary>
        public required string Location { get; init; }

        public required string Category { get; init; }

        public LeftoverKind Kind { get; init; }

        public LeftoverConfidence Confidence { get; init; }

        public int Score { get; init; }

        /// <summary>
        /// Why the search thinks this belongs to the app (one reason per line, with its score).
        /// </summary>
        public required string Reasons { get; init; }

        /// <summary>
        /// BCU's full text of the item (path, confidence, reasons), for copying and the export.
        /// </summary>
        public string ToLongText()
        {
            return this.Junk.ToLongString();
        }

        /// <summary>
        /// Shows the item in Explorer or Registry Editor.
        /// </summary>
        /// <returns>False when it is already gone or can't be opened.</returns>
        public bool TryOpen()
        {
            try
            {
                this.Junk.Open();

                return true;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException or System.ComponentModel.Win32Exception)
            {
                return false;
            }
        }
    }
}
