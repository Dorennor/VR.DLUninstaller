using VR.BulkUninstaller.Core.Interfaces;

namespace VR.BulkUninstaller.Tests.Services
{
    internal class FakeFileTimes : IFileTimes
    {
        public Dictionary<string, DateTime> Files { get; } = new(StringComparer.OrdinalIgnoreCase);

        public Dictionary<string, DateTime> Directories { get; } = new(StringComparer.OrdinalIgnoreCase);

        public DateTime? GetFileCreationTime(string? path)
        {
            if (path is not null && this.Files.TryGetValue(path, out var time))
                return time;

            return null;
        }

        public Dictionary<string, DateTime> LastWrites { get; } = new(StringComparer.OrdinalIgnoreCase);

        public DateTime? GetDirectoryLastWriteTime(string? path)
        {
            if (path is not null && this.LastWrites.TryGetValue(path, out var time))
                return time;

            return null;
        }

        public DateTime? GetDirectoryCreationTime(string? path)
        {
            if (path is not null && this.Directories.TryGetValue(path, out var time))
                return time;

            return null;
        }
    }
}
