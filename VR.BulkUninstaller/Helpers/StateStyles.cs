using System.Windows.Media;

using VR.BulkUninstaller.Core.Models.Enums;

namespace VR.BulkUninstaller.Helpers
{
    /// <summary>
    /// Text and color for uninstall states and leftover confidence badges.
    /// </summary>
    public static class StateStyles
    {
        private static readonly SolidColorBrush Green = Freeze(0x3B, 0xB2, 0x73);
        private static readonly SolidColorBrush Blue = Freeze(0x4F, 0x8E, 0xF7);
        private static readonly SolidColorBrush Red = Freeze(0xF2, 0x5F, 0x5C);
        private static readonly SolidColorBrush Amber = Freeze(0xE0, 0xA1, 0x2E);
        private static readonly SolidColorBrush Gray = Freeze(0x8E, 0x8E, 0x93);

        public static string GetText(UninstallState state)
        {
            switch (state)
            {
                case UninstallState.Uninstalling:
                    return "Uninstalling...";

                case UninstallState.Completed:
                    return "Done";

                case UninstallState.Failed:
                    return "Failed";

                case UninstallState.Skipped:
                    return "Skipped";

                case UninstallState.Protected:
                    return "Protected, skipped";

                case UninstallState.Invalid:
                    return "Already gone";

                case UninstallState.Paused:
                    return "Paused";

                default:
                    return "Waiting";
            }
        }

        public static Brush GetBrush(UninstallState state)
        {
            switch (state)
            {
                case UninstallState.Uninstalling:
                    return Blue;

                case UninstallState.Completed:
                case UninstallState.Invalid:
                    return Green;

                case UninstallState.Failed:
                    return Red;

                case UninstallState.Skipped:
                case UninstallState.Protected:
                case UninstallState.Paused:
                    return Amber;

                default:
                    return Gray;
            }
        }

        public static string GetText(LeftoverConfidence confidence)
        {
            switch (confidence)
            {
                case LeftoverConfidence.VeryGood:
                    return "Very sure";

                case LeftoverConfidence.Good:
                    return "Sure";

                case LeftoverConfidence.Questionable:
                    return "Unsure";

                default:
                    return "Unlikely";
            }
        }

        public static Brush GetBrush(LeftoverConfidence confidence)
        {
            switch (confidence)
            {
                case LeftoverConfidence.VeryGood:
                case LeftoverConfidence.Good:
                    return Green;

                case LeftoverConfidence.Questionable:
                    return Amber;

                default:
                    return Red;
            }
        }

        private static SolidColorBrush Freeze(byte r, byte g, byte b)
        {
            var brush = new SolidColorBrush(Color.FromRgb(r, g, b));
            brush.Freeze();

            return brush;
        }
    }
}
