using System;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace BloxX
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class BloxXPage : ContentPage
    {
        public BloxXPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await AnimateTitle();
        }

        private async Task AnimateTitle()
        {
           
            if (TitleLabel != null)
            {
                await TitleLabel.ScaleTo(1.1, 500, Easing.SpringOut);
                await TitleLabel.ScaleTo(1.0, 500, Easing.SpringIn);
            }
        }

        private async void OnPlayGameClicked(object sender, EventArgs e)
        {
           
            var button = (Button)sender;
            await AnimateButton(button);
            await SoundService.PlayClickAsync();

         
            var name = await DisplayPromptAsync(
                "🎮 Player Setup",
                "Enter your warrior name:",
                "Start Adventure 🚀",
                "Cancel",
                "Blox Warrior",
                15,
                Keyboard.Text,
                "Name must be 2-15 characters");

            if (string.IsNullOrWhiteSpace(name))
            {
                await SoundService.PlayErrorAsync();
                await DisplayAlert("⚠️", "Using default name: Blox Warrior", "OK");
                name = "Blox Warrior";
            }
            else if (name.Length < 2)
            {
                await SoundService.PlayErrorAsync();
                await DisplayAlert("⚠️", "Name too short! Using: Blox Warrior", "OK");
                name = "Blox Warrior";
            }
            else
            {
                await SoundService.PlaySuccessAsync();
            }

          
            await DisplayAlert("🎯", $"Welcome, {name}! Get ready to battle!", "Let's Go!");
            await Navigation.PushAsync(new GamePage(name));
        }

        private async void OnSettingsClicked(object sender, EventArgs e)
        {
           
            var button = (Button)sender;
            await AnimateButton(button);
            await SoundService.PlayClickAsync();

            await DisplayAlert("⚙️", "Opening game settings...", "OK");
            await Navigation.PushAsync(new SettingsPage());
        }

        private async void OnExitClicked(object sender, EventArgs e)
        {
           
            var button = (Button)sender;
            await AnimateButton(button);
            await SoundService.PlayClickAsync();

            var confirm = await DisplayAlert("🚪 Exit Game",
                "Are you sure you want to leave the battle?",
                "Yes, Exit", "No, Stay");

            if (confirm)
            {
                await SoundService.PlaySuccessAsync();
                await DisplayAlert("👋", "Thanks for playing Blox Battle!", "Bye!");

               
                if (Device.RuntimePlatform == Device.Android)
                {
                    System.Environment.Exit(0);
                }
                else
                {
                    System.Diagnostics.Process.GetCurrentProcess().CloseMainWindow();
                }
            }
            else
            {
                await SoundService.PlayClickAsync();
            }
        }

        private async Task AnimateButton(Button button)
        {
          
            await button.ScaleTo(0.95, 100, Easing.SinOut);
            await button.ScaleTo(1.0, 100, Easing.SinIn);
        }
    }
}