namespace VR.BulkUninstaller.Interfaces
{
    /// <summary>
    /// Themed message, question and input dialogs over the main window.
    /// </summary>
    public interface IDialogService
    {
        /// <summary>
        /// Yes/cancel question; <paramref name="details"/> is shown in a scrollable list (e.g. the affected apps).
        /// </summary>
        bool Confirm(string title, string message, string okText, string details = "", bool dangerous = false);

        void ShowInfo(string title, string message, string details = "");

        void ShowError(string title, string message);

        /// <summary>
        /// Asks for a line (or several) of text; null when cancelled.
        /// </summary>
        string? AskText(string title, string message, string initial, bool multiline = false);

        /// <summary>
        /// Save-file dialog; null when cancelled.
        /// </summary>
        string? PickSaveFile(string title, string fileName, string filter);
    }
}
