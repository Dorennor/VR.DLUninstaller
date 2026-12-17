using VR.MassPackagePurger.Models.Enums;
using VR.MassPackagePurger.Models.Lists;
using VR.MassPackagePurger.ViewModels.Helpers;
using VR.MassPackagePurger.ViewModels.Models;

namespace VR.MassPackagePurger.ViewModels
{
    /// <summary>
    /// Choices shared by all conditions of the list editor: comparison methods and target properties.
    /// </summary>
    public class ListEditorOptions
    {
        private readonly Dictionary<string, IReadOnlyList<string>> choices;

        public ListEditorOptions(IReadOnlyList<ListTarget> targets)
        {
            this.Targets =
            [
                new(string.Empty, Loc.Get("SearchIn_Everything")),
                .. targets.Select(target => new ChoiceOption<string>(target.Id, target.Name)),
            ];

            this.choices = targets.ToDictionary(target => target.Id, target => target.Choices, StringComparer.OrdinalIgnoreCase);
        }

        public IReadOnlyList<ChoiceOption<SearchComparison>> Comparisons { get; } =
        [
            new(SearchComparison.Contains, Loc.Get("Search_Contains")),
            new(SearchComparison.AnyWord, Loc.Get("Search_AnyWord")),
            new(SearchComparison.Equals, Loc.Get("Search_Equals")),
            new(SearchComparison.StartsWith, Loc.Get("Search_StartsWith")),
            new(SearchComparison.EndsWith, Loc.Get("Search_EndsWith")),
            new(SearchComparison.Regex, Loc.Get("Search_Regex")),
        ];

        public IReadOnlyList<ChoiceOption<string>> Targets { get; }

        public ChoiceOption<string> FindTarget(string id)
        {
            return this.Targets.FirstOrDefault(target => string.Equals(target.Value, id, StringComparison.OrdinalIgnoreCase)) ?? this.Targets[0];
        }

        public IReadOnlyList<string> GetChoices(string id)
        {
            return this.choices.GetValueOrDefault(id) ?? [];
        }
    }
}