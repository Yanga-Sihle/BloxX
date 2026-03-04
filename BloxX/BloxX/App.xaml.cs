using BloxX.Services;
using BloxX.Views;
using System;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace BloxX
{
    public partial class App : Application
    {
        public static int UserScore { get; set; } = 0;
        public static int AppScore { get; set; } = 0;

        public App()
        {
            InitializeComponent();

            // Wrap MainPage in a NavigationPage if you plan to navigate
            MainPage = new NavigationPage(new MainPage());
        }

        protected override void OnStart()
        {
            // Restore scores when app starts
            if (Application.Current.Properties.ContainsKey("PlayerScore"))
                UserScore = (int)Application.Current.Properties["PlayerScore"];

            if (Application.Current.Properties.ContainsKey("AppScore"))
                AppScore = (int)Application.Current.Properties["AppScore"];
        }

        protected override void OnSleep()
        {
            // Save scores before app sleeps
            Application.Current.Properties["PlayerScore"] = UserScore;
            Application.Current.Properties["AppScore"] = AppScore;
        }

        protected override void OnResume()
        {
            // Restore scores after app resumes
            if (Application.Current.Properties.ContainsKey("PlayerScore"))
                UserScore = (int)Application.Current.Properties["PlayerScore"];

            if (Application.Current.Properties.ContainsKey("AppScore"))
                AppScore = (int)Application.Current.Properties["AppScore"];

            // Optionally, notify any open page to update its UI
            if (MainPage is NavigationPage nav && nav.CurrentPage is GamePage gamePage)
            {
                gamePage.UpdateScoreLabel();
            }
        }
    }
}
