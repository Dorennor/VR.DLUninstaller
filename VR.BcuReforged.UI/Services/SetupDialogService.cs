using System.Text.Json;
using System.Windows;

using VR.BcuReforged.Interfaces;
using VR.BcuReforged.Models.Settings;
using VR.BcuReforged.UI.Helpers;
using VR.BcuReforged.UI.Views;
using VR.BcuReforged.ViewModels;
using VR.BcuReforged.ViewModels.Helpers;
using VR.BcuReforged.ViewModels.Interfaces;
using VR.BcuReforged.ViewModels.Models;

namespace VR.BcuReforged.UI.Services
{
    public class SetupDialogService : ISetupDialogService
    {
        private readonly AppSettings settings;
        private readonly ISettingsStore settingsStore;
        private readonly IThemeService themeService;

        public SetupDialogService(AppSettings settings, ISettingsStore settingsStore, IThemeService themeService)
        {
            this.settings = settings;
            this.settingsStore = settingsStore;
            this.themeService = themeService;
        }

        public bool Show(bool isFirstRun)
        {
            var draft = JsonSerializer.Deserialize<AppSettings>(JsonSerializer.Serialize(this.settings))!;
            SetupViewModel viewModel;

            do
            {
                viewModel = new SetupViewModel(draft, this.themeService, isFirstRun);
                var window = new SetupWindow(viewModel);

                if (!isFirstRun)
                {
                    window.Owner = DialogOwner.Get();
                    window.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                }

                this.themeService.Preview(draft.Theme, draft.Accent);
                window.ShowDialog();

                if (viewModel.Result == SetupResult.LanguageChanged)
                    AppLanguages.Apply(draft.Language);
            }
            while (viewModel.Result == SetupResult.LanguageChanged);

            var finished = viewModel.Result == SetupResult.Finished;

            if (finished)
            {
                this.settings.Theme = draft.Theme;
                this.settings.Accent = draft.Accent;
                this.settings.Language = draft.Language;
                this.settings.Filters = draft.Filters;
                this.settings.Interface = draft.Interface;
                this.settings.Uninstall.IgnoreBcuProtection = draft.Uninstall.IgnoreBcuProtection;
            }
            else if (isFirstRun)
            {
                // Skipped: the language picked before skipping still counts, the rest stays default.
                this.settings.Language = draft.Language;
            }
            else
            {
                this.themeService.Preview(this.settings.Theme, this.settings.Accent);
            }

            if (finished || isFirstRun)
            {
                this.settings.SetupDone = true;
                this.settingsStore.Save(this.settings);
            }

            return finished;
        }
    }
}
