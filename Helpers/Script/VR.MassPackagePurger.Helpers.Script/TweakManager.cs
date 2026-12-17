/*
    Copyright (c) 2018 Marcin Szeniak (https://github.com/Klocman/)
    Apache License Version 2.0
    Modified in 2026 by Dorennor for Mass Package Purger (a fork): BCU's ScriptHelper Tweaks.GetConsoleOutput and the
    uninstall branch of its Program, over ITweakRegistry with output to a TextWriter.
*/

namespace VR.MassPackagePurger.Helpers.Script
{
    /// <summary>
    /// Lists the tweaks that are on and turns one off.
    /// </summary>
    public sealed class TweakManager
    {
        private readonly ITweakRegistry registry;

        private readonly TextWriter output;

        private readonly IReadOnlyList<Tweak> tweaks;

        /// <summary>
        /// A manager for <paramref name="tweaks"/> over <paramref name="registry"/>, reporting to <paramref name="output"/>.
        /// </summary>
        public TweakManager(ITweakRegistry registry, TextWriter output, IReadOnlyList<Tweak> tweaks)
        {
            ArgumentNullException.ThrowIfNull(registry);
            ArgumentNullException.ThrowIfNull(output);
            ArgumentNullException.ThrowIfNull(tweaks);

            this.registry = registry;
            this.output = output;
            this.tweaks = tweaks;
        }

        /// <summary>
        /// The fields ScriptHelper.exe prints for each tweak that is on, in order; the uninstall command runs
        /// <paramref name="helperPath"/>. A tweak whose check fails is left out and passed to <paramref name="onError"/>.
        /// </summary>
        public IReadOnlyList<IReadOnlyList<KeyValuePair<string, string>>> ListPresent(string helperPath, Action<Exception> onError)
        {
            ArgumentNullException.ThrowIfNull(helperPath);
            ArgumentNullException.ThrowIfNull(onError);

            var listed = new List<IReadOnlyList<KeyValuePair<string, string>>>();

            foreach (var tweak in this.tweaks)
            {
                try
                {
                    if (!tweak.IsPresent(this.registry))
                        continue;
                }
                catch (Exception exception)
                {
                    onError(exception);

                    continue;
                }

                var uninstallString = $"\"{helperPath}\" uninstall {tweak.Id}";

                listed.Add(
                [
                    new("DisplayName", tweak.DisplayName),
                    new("Publisher", tweak.Publisher),
                    new("RatingId", tweak.Id),
                    new("UninstallString", uninstallString),
                    new("QuietUninstallString", uninstallString),
                ]);
            }

            return listed;
        }

        /// <summary>
        /// Turns off the tweak with this id (case-sensitive, as in BCU).
        /// </summary>
        /// <exception cref="ArgumentException">No tweak has this id.</exception>
        public void Uninstall(string id)
        {
            ArgumentNullException.ThrowIfNull(id);

            this.output.WriteLine("Uninstalling " + id);

            var tweak = this.tweaks.FirstOrDefault(candidate => candidate.Id == id)
                ?? throw new ArgumentException("Could not find a tweak with this name to uninstall");

            tweak.Remove(this.registry, this.output);
        }
    }
}
