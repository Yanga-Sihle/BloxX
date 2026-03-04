using System;
using System.Collections.Generic;
using System.Linq;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace BloxX
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class TutorialPage : ContentPage
    {
        private readonly string _playerName;

        public TutorialPage(string playerName)
        {
            InitializeComponent();
            _playerName = string.IsNullOrWhiteSpace(playerName) ? "Cosmic Warrior" : playerName;
        }

        private async void OnStartGameClicked(object sender, EventArgs e)
        {
     
            await SoundService.PlayClickAsync();

            
            List<string> tutorialCompletedNames;
            if (Application.Current.Properties.ContainsKey("TutorialCompletedNames"))
            {
                tutorialCompletedNames = Application.Current.Properties["TutorialCompletedNames"] as List<string>;
            }
            else
            {
                tutorialCompletedNames = new List<string>();
            }

            if (!tutorialCompletedNames.Contains(_playerName, StringComparer.OrdinalIgnoreCase))
            {
                tutorialCompletedNames.Add(_playerName);
                Application.Current.Properties["TutorialCompletedNames"] = tutorialCompletedNames;
                await Application.Current.SavePropertiesAsync();
            }

           
            await Navigation.PushAsync(new GamePage(_playerName));

           
            Navigation.RemovePage(this);
        }
    }
}
