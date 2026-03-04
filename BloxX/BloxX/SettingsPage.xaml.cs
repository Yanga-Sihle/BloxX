using System;
using System.Reflection;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace BloxX
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class SettingsPage : ContentPage
    {
        public static string SelectedDifficulty = "🟢 Easy (30s) - Relaxed";

        public SettingsPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await AnimateTitle();
            LoadCurrentSettings();
            SoundToggle.IsToggled = SoundService.SoundEnabled;
        }

        private async Task AnimateTitle()
        {
            if (TitleLabel != null)
            {
                await TitleLabel.ScaleTo(1.1, 500, Easing.SpringOut);
                await TitleLabel.ScaleTo(1.0, 500, Easing.SpringIn);
            }
        }

        private void LoadCurrentSettings()
        {
            if (SelectedDifficulty.Contains("Easy"))
            {
                DifficultyPicker.SelectedIndex = 0;
            }
            else if (SelectedDifficulty.Contains("Intermediate"))
            {
                DifficultyPicker.SelectedIndex = 1;
            }
            else if (SelectedDifficulty.Contains("Difficult"))
            {
                DifficultyPicker.SelectedIndex = 2;
            }
            else
            {
                DifficultyPicker.SelectedIndex = 0;
            }

            UpdateCurrentSelectionDisplay();
        }

        private void UpdateCurrentSelectionDisplay()
        {
            CurrentSelectionLabel.Text = $"Current: {SelectedDifficulty}";
        }

        private async void OnDifficultyPickerChanged(object sender, EventArgs e)
        {
            await SoundService.PlayClickAsync();

            if (DifficultyPicker.SelectedItem != null)
            {
                SelectedDifficulty = DifficultyPicker.SelectedItem.ToString();
                UpdateCurrentSelectionDisplay();

            
                MessagingCenter.Send(this, "DifficultyChanged", SelectedDifficulty);
            }
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            await AnimateButton(button);
            await SoundService.PlayClickAsync();

            if (DifficultyPicker.SelectedItem != null)
            {
                SelectedDifficulty = DifficultyPicker.SelectedItem.ToString();
                UpdateCurrentSelectionDisplay();

                MessagingCenter.Send(this, "DifficultyChanged", SelectedDifficulty);

                await SoundService.PlaySuccessAsync();
                await DisplayAlert("✅", $"Settings saved!\nDifficulty: {SelectedDifficulty}", "Awesome!");
            }
            else
            {
                await SoundService.PlayErrorAsync();
                await DisplayAlert("⚠️", "Please select a difficulty level!", "OK");
                return;
            }

            await Navigation.PopAsync();
        }

        private async void OnResetClicked(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            await AnimateButton(button);
            await SoundService.PlayClickAsync();

            bool confirm = await DisplayAlert("🔄 Reset Settings",
                "Reset all settings to default values?",
                "Yes, Reset", "Cancel");

            if (confirm)
            {
                SelectedDifficulty = "🟢 Easy (30s) - Relaxed";
                DifficultyPicker.SelectedIndex = 0;
                UpdateCurrentSelectionDisplay();

               
                MessagingCenter.Send(this, "DifficultyChanged", SelectedDifficulty);

                await SoundService.PlaySuccessAsync();
                await DisplayAlert("✅", "Settings reset to default!", "OK");
            }
            else
            {
                await SoundService.PlayClickAsync();
            }
        }

        private async void OnTestClickClicked(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            await AnimateButton(button);

            await DisplayAlert("Sound Test", "Testing click sound...", "OK");
            await SoundService.TestAllSounds();
            await DisplayAlert("Sound Test", "Sound test complete!", "OK");
        }

        public static void DebugSoundFiles()
        {
            try
            {
                var assembly = typeof(SoundService).GetTypeInfo().Assembly;
                var resources = assembly.GetManifestResourceNames();

                System.Diagnostics.Debug.WriteLine("🔍 LOOKING FOR SOUND FILES...");

                foreach (var resource in resources)
                {
                    System.Diagnostics.Debug.WriteLine($"Found: {resource}");

                    if (resource.Contains("Sounds") || resource.Contains(".mp3") || resource.Contains(".wav"))
                    {
                        System.Diagnostics.Debug.WriteLine($"🎵 SOUND FILE: {resource}");
                    }
                }

                if (resources.Length == 0)
                {
                    System.Diagnostics.Debug.WriteLine("❌ No embedded resources found!");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Debug failed: {ex.Message}");
            }
        }

        private async void OnSoundToggled(object sender, ToggledEventArgs e)
        {
            SoundService.SoundEnabled = e.Value;

            if (SoundService.SoundEnabled)
            {
                await SoundService.PlayToggleAsync();
            }
        }

        private async Task AnimateButton(Button button)
        {
            await button.ScaleTo(0.95, 100, Easing.SinOut);
            await button.ScaleTo(1.0, 100, Easing.SinIn);
        }
    }
}
