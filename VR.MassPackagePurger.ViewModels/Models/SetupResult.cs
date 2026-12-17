namespace VR.MassPackagePurger.ViewModels.Models
{
    public enum SetupResult
    {
        Cancelled,
        Finished,

        /// <summary>
        /// First run: the language was switched, the wizard reopens in it.
        /// </summary>
        LanguageChanged,
    }
}