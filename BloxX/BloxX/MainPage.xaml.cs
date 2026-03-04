using System;
using System.Collections.Generic;
using System.Linq;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace BloxX
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class MainPage : ContentPage
    {
        private string currentDifficulty = "Easy (30s)";

        public MainPage()
        {
            InitializeComponent();

            // 🔊 Ensure audio players are loaded once at app start (no behavioral change elsewhere)
            SoundService.InitializeAllSounds(); // <-- added line

            // Listen for difficulty changes
            MessagingCenter.Subscribe<SettingsPage>(this, "DifficultyChanged", (sender) =>
            {
                currentDifficulty = SettingsPage.SelectedDifficulty;
                UpdateDifficultyLabel();
            });
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            currentDifficulty = SettingsPage.SelectedDifficulty;
            UpdateDifficultyLabel();
        }

        private void UpdateDifficultyLabel()
        {
            if (DifficultyLabel != null)
            {
                string displayText;

                if (currentDifficulty.Contains("Easy"))
                    displayText = "🟢 Easy (30s) ⚡";
                else if (currentDifficulty.Contains("Intermediate"))
                    displayText = "🟡 Intermediate (20s) ⚡";
                else if (currentDifficulty.Contains("Difficult"))
                    displayText = "🔴 Difficult (10s) ⚡";
                else
                    displayText = "🟢 Easy (30s) ⚡";

                DifficultyLabel.Text = displayText;
            }
        }

        private async void OnPlayGameClicked(object sender, EventArgs e)
        {
            string name = PlayerNameEntry?.Text?.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                name = "Player";
            }

            List<string> tutorialCompletedNames;
            if (Application.Current.Properties.ContainsKey("TutorialCompletedNames"))
            {
                tutorialCompletedNames = Application.Current.Properties["TutorialCompletedNames"] as List<string>;
            }
            else
            {
                tutorialCompletedNames = new List<string>();
            }

            bool hasWatchedTutorial = tutorialCompletedNames.Contains(name, StringComparer.OrdinalIgnoreCase);

            if (!hasWatchedTutorial)
            {
                await Navigation.PushAsync(new TutorialPage(name));
            }
            else
            {
                await Navigation.PushAsync(new GamePage(name));
            }
        }

        private async void OnLeaderboardClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new LeaderboardPage());
        }

        private async void OnSettingsClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new SettingsPage());
        }

        private void OnExitClicked(object sender, EventArgs e)
        {
            System.Diagnostics.Process.GetCurrentProcess().CloseMainWindow();
        }
    }
}
