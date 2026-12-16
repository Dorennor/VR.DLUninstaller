using System.Globalization;

using VR.BulkUninstaller.Core.Models.Enums;

namespace VR.BulkUninstaller.Helpers
{
    public static class AppLanguages
    {
        /// <summary>
        /// Switches the UI culture; windows created afterwards use the new language.
        /// </summary>
        public static void Apply(AppLanguage language)
        {
            var culture = CultureInfo.GetCultureInfo("en");

            if (language == AppLanguage.Ukrainian)
                culture = CultureInfo.GetCultureInfo("uk");

            CultureInfo.DefaultThreadCurrentUICulture = culture;
            CultureInfo.CurrentUICulture = culture;
        }
    }
}
