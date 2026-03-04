using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace BloxX
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class LeaderboardPage : ContentPage
    {
        public LeaderboardPage()
        {
            InitializeComponent();
            LoadData();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            StartBackgroundAnimations();
        }

        private void StartBackgroundAnimations()
        {
           
            if (PulseCircle1 != null)
            {
                Device.StartTimer(TimeSpan.FromMilliseconds(2000), () =>
                {
                    PulseCircle1.ScaleTo(1.3, 1000, Easing.SinInOut);
                    PulseCircle1.ScaleTo(1.0, 1000, Easing.SinInOut);
                    return true;
                });
            }

            if (PulseCircle2 != null)
            {
                Device.StartTimer(TimeSpan.FromMilliseconds(1500), () =>
                {
                    PulseCircle2.FadeTo(0.3, 800, Easing.SinInOut);
                    PulseCircle2.FadeTo(0.15, 800, Easing.SinInOut);
                    return true;
                });
            }
        }

        private void LoadData()
        {
            var leaderboardData = LeaderboardService.GetAll().ToList();
            LeaderboardList.ItemsSource = leaderboardData;

           
            UpdateStats(leaderboardData);
        }

        private void UpdateStats(List<PlayerRow> data)
        {
           
            if (TotalPlayersLabel != null)
                TotalPlayersLabel.Text = data.Count.ToString();

            if (BestTimeLabel != null && data.Count > 0)
            {
                var bestTime = data.Min(x => x.BestTime);
                BestTimeLabel.Text = $"{bestTime}s";
            }
            else if (BestTimeLabel != null)
            {
                BestTimeLabel.Text = "N/A";
            }
        }

        private async void OnRefreshClicked(object sender, EventArgs e)
        {
            var button = (Button)sender;
            await AnimateButtonPress(button);
            LoadData();

           
            await DisplayAlert("🌟 Refreshed", "Cosmic leaderboard updated!", "OK");
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            var button = (Button)sender;
            await AnimateButtonPress(button);
            await Navigation.PopAsync();
        }

        private async Task AnimateButtonPress(Button button)
        {
            await button.ScaleTo(0.95, 80, Easing.SinOut);
            await button.ScaleTo(1.0, 80, Easing.SinIn);
        }
    }
}