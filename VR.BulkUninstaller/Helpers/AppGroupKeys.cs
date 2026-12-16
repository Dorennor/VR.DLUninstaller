using System.Globalization;

using VR.BulkUninstaller.ViewModels;

namespace VR.BulkUninstaller.Helpers
{
    /// <summary>
    /// Group names for <see cref="AppGroupDescription"/>: the first character for names (like BCU), size ranges, install
    /// month, otherwise the column's own text.
    /// </summary>
    public static class AppGroupKeys
    {
        private const long MB = 1024L * 1024;
        private const long GB = 1024 * MB;

        public static string Get(AppItemViewModel app, string sortPath)
        {
            switch (sortPath)
            {
                case "Name":
                    return GetInitial(app.Name);

                case "SizeBytes":
                    return GetSizeRange(app.App.SizeBytes);

                case "InstallDate":
                    if (app.InstallDate is { } date)
                        return date.ToString("yyyy-MM", CultureInfo.InvariantCulture);

                    return Loc.Get("Group_NoDate");

                default:
                    return GetText(app, sortPath);
            }
        }

        private static string GetInitial(string name)
        {
            var text = name.TrimStart();

            if (text.Length == 0)
                return "#";

            return char.ToUpper(text[0], CultureInfo.CurrentCulture).ToString();
        }

        private static string GetSizeRange(long? size)
        {
            if (size is not { } bytes || bytes <= 0)
                return Loc.Get("Group_SizeUnknown");

            if (bytes >= 10 * GB)
                return Loc.Get("Group_SizeHuge");

            if (bytes >= GB)
                return Loc.Get("Group_SizeLarge");

            if (bytes >= 100 * MB)
                return Loc.Get("Group_SizeMedium");

            if (bytes >= 10 * MB)
                return Loc.Get("Group_SizeSmall");

            return Loc.Get("Group_SizeTiny");
        }

        /// <summary>
        /// The value of the sort property (a dotted path on the row), as text.
        /// </summary>
        private static string GetText(AppItemViewModel app, string path)
        {
            object? value = app;

            foreach (var part in path.Split('.'))
            {
                value = value?.GetType().GetProperty(part)?.GetValue(value);
            }

            var text = Convert.ToString(value, CultureInfo.CurrentCulture);

            if (string.IsNullOrWhiteSpace(text))
                return Loc.Get("Group_Empty");

            return text;
        }
    }
}
