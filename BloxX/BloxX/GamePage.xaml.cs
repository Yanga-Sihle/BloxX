using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace BloxX
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class GamePage : ContentPage
    {
        private readonly string _playerName;
        int[] rows = { 3, 4, 5 };
        bool playerTurn = true;
        int totalTime;
        int timeLeft;
        bool gameActive = true;
        int selectedRow = -1;
        List<Button> selectedBlocks = new List<Button>();

        public int PlayerScore { get; set; } = App.UserScore;
        public int AppScore { get; set; } = App.AppScore;

        private readonly Dictionary<string, Button> blockButtons = new Dictionary<string, Button>();

        public GamePage(string playerName)
        {
            _playerName = string.IsNullOrWhiteSpace(playerName) ? "Cosmic Warrior" : playerName;
            InitializeComponent();
            InitializeBlockReferences();
            SetupGame();
            StartBackgroundAnimations();
        }

        private void InitializeBlockReferences()
        {
            blockButtons["Row1Block1"] = Row1Block1;
            blockButtons["Row1Block2"] = Row1Block2;
            blockButtons["Row1Block3"] = Row1Block3;
            blockButtons["Row2Block1"] = Row2Block1;
            blockButtons["Row2Block2"] = Row2Block2;
            blockButtons["Row2Block3"] = Row2Block3;
            blockButtons["Row2Block4"] = Row2Block4;
            blockButtons["Row3Block1"] = Row3Block1;
            blockButtons["Row3Block2"] = Row3Block2;
            blockButtons["Row3Block3"] = Row3Block3;
            blockButtons["Row3Block4"] = Row3Block4;
            blockButtons["Row3Block5"] = Row3Block5;
        }

        private void SetupGame()
        {
            PlayerNameLabel.Text = $"👤 {_playerName}";

            var diff = SettingsPage.SelectedDifficulty ?? string.Empty;

            int seconds = diff.Contains("Difficult") ? 10
                        : diff.Contains("Intermediate") ? 20
                        : 30;

            string display = diff.Contains("Difficult") ? "Difficult (10s)"
                           : diff.Contains("Intermediate") ? "Intermediate (20s)"
                           : "Easy (30s)";

            DifficultyLabel.Text = $"{display} ⚡";

            totalTime = seconds;
            timeLeft = totalTime;
            TimerLabel.Text = $"⏱️ {timeLeft}s";
            RemoveButton.IsEnabled = false;

            StartTimer();
            UpdateBlockVisuals();
            UpdateTurnIndicator();
            UpdateScoreLabel();

            Device.BeginInvokeOnMainThread(async () => await AnimateEntrance());
        }

        private void StartBackgroundAnimations()
        {
            if (PulseCircle1 != null)
            {
                Device.StartTimer(TimeSpan.FromMilliseconds(2000), () =>
                {
                    _ = PulseCircle1?.ScaleTo(1.3, 1000, Easing.SinInOut);
                    _ = PulseCircle1?.ScaleTo(1.0, 1000, Easing.SinInOut);
                    return true;
                });
            }

            if (PulseCircle2 != null)
            {
                Device.StartTimer(TimeSpan.FromMilliseconds(1500), () =>
                {
                    _ = PulseCircle2?.FadeTo(0.3, 800, Easing.SinInOut);
                    _ = PulseCircle2?.FadeTo(0.15, 800, Easing.SinInOut);
                    return true;
                });
            }
        }

        private async Task AnimateEntrance()
        {
            var allBlocks = blockButtons.Values.ToList();
            for (int i = 0; i < allBlocks.Count; i++)
            {
                var block = allBlocks[i];
                block.Scale = 0;
                block.Rotation = 0;
                await block.ScaleTo(1.0, 300, Easing.SpringOut);
                await block.RotateTo(360, 400, Easing.CubicOut);
                await Task.Delay(50);
            }
        }

        private void StartTimer()
        {
            Device.StartTimer(TimeSpan.FromSeconds(1), () =>
            {
                if (!gameActive) return false;

                timeLeft--;
                TimerLabel.Text = $"⏱️ {timeLeft}s";

                if (timeLeft <= 0)
                {
                    gameActive = false;

                    var timePlayed = totalTime - Math.Max(timeLeft, 0);
                    _ = LeaderboardService.UpdateAsync(_playerName, timePlayed);

                    Device.BeginInvokeOnMainThread(async () =>
                    {
                        await SoundService.PlayErrorAsync();
                        await DisplayAlert("⏰ Time Up!", "No winner this round.", "OK");
                    });
                    UpdateTurnIndicator();
                    return false;
                }

                return true;
            });
        }

        private async void OnBlockClicked(object sender, EventArgs e)
        {
            if (!playerTurn || !gameActive) return;

            if (sender is Button block && block.IsVisible)
            {
                await AnimateBlockPress(block);
                await SoundService.PlayBlockSelectAsync();

                var rowLayout = block.Parent as StackLayout;
                int rowIndex = GetRowIndex(rowLayout);

                if (selectedRow == -1)
                {
                    selectedRow = rowIndex;
                    selectedBlocks.Clear();

                    selectedBlocks.Add(block);
                    await AnimateBlockSelect(block);

                    UpdateRemoveButtonState();
                    UpdateTurnIndicator();
                    return;
                }

                if (rowIndex != selectedRow)
                {
                    await SoundService.PlayErrorAsync();
                    await DisplayAlert("⚠️ Warning", "You can only select blocks from the same row during your turn!", "OK");
                    return;
                }

                if (selectedBlocks.Contains(block))
                {
                    selectedBlocks.Remove(block);
                    await AnimateBlockDeselect(block);
                    await SoundService.PlayClickAsync();
                }
                else
                {
                    selectedBlocks.Add(block);
                    await AnimateBlockSelect(block);
                    await SoundService.PlayBlockSelectAsync();
                }

                UpdateRemoveButtonState();
            }
        }

        private async Task AnimateBlockPress(Button block)
        {
            await block.ScaleTo(0.8, 50, Easing.SinOut);
            await block.ScaleTo(1.0, 50, Easing.SinIn);
        }

        private async Task AnimateBlockSelect(Button block)
        {
            block.BackgroundColor = Color.FromHex("#fbbf24");
            await block.ScaleTo(1.2, 200, Easing.SpringOut);
            await block.ScaleTo(1.0, 200, Easing.SpringIn);
        }

        private async Task AnimateBlockDeselect(Button block)
        {
            var rowIndex = GetRowIndex(block.Parent as StackLayout);
            block.BackgroundColor = GetRowColor(rowIndex);
            await block.ScaleTo(0.9, 100, Easing.SinOut);
            await block.ScaleTo(1.0, 100, Easing.SinIn);
        }

        private Color GetRowColor(int rowIndex)
        {
            switch (rowIndex)
            {
                case 0: return Color.FromHex("#38bdf8");
                case 1: return Color.FromHex("#00d4ff");
                case 2: return Color.FromHex("#c084fc");
                default: return Color.FromHex("#38bdf8");
            }
        }

        private async void OnRemoveClicked(object sender, EventArgs e)
        {
            if (!playerTurn || !gameActive || selectedBlocks.Count == 0) return;

            await AnimateButtonPress(RemoveButton);
            await SoundService.PlayClickAsync();

            foreach (var block in selectedBlocks.ToList())
            {
                await AnimateBlockRemoval(block);
                await SoundService.PlayBlockRemoveAsync();
                block.IsVisible = false;
                await Task.Delay(100);
            }

            rows[selectedRow] -= selectedBlocks.Count;

            if (IsGameOver())
            {
                PlayerScore++;
                App.UserScore = PlayerScore;
                SaveScores();
                UpdateScoreLabel();

                gameActive = false;
                UpdateTurnIndicator();

                var timePlayed = totalTime - Math.Max(timeLeft, 0);
                _ = LeaderboardService.UpdateAsync(_playerName, timePlayed);

                await SoundService.PlayWinAsync();
                await DisplayAlert("🎉 Cosmic Victory!", $"You win by removing the last block, {_playerName}! 🌟", "Play Again");
                return;
            }

            selectedRow = -1;
            selectedBlocks.Clear();
            RemoveButton.IsEnabled = false;

            playerTurn = false;
            UpdateBlockVisuals();
            UpdateTurnIndicator();

            Device.BeginInvokeOnMainThread(() => AppMove());
        }

        private async Task AnimateBlockRemoval(Button block)
        {
            await block.ScaleTo(1.3, 150, Easing.SinOut);
            await block.FadeTo(0, 200, Easing.CubicIn);
            await block.ScaleTo(0, 100, Easing.SinIn);
        }

        private void UpdateRemoveButtonState()
        {
            if (selectedRow == -1)
            {
                RemoveButton.IsEnabled = false;
                RemoveButton.Text = "🎯 SELECT A ROW FIRST";
                RemoveButton.BackgroundColor = Color.FromHex("#24243e");
                return;
            }

            bool canRemove = selectedBlocks.Count >= 1;

            RemoveButton.IsEnabled = canRemove;
            RemoveButton.Text = canRemove ? $"🚀 REMOVE ({selectedBlocks.Count} BLOCKS)" : "📊 SELECT AT LEAST 1 BLOCK";
            RemoveButton.BackgroundColor = canRemove ? Color.FromHex("#4ade80") : Color.FromHex("#24243e");
        }

        private void UpdateTurnIndicator()
        {
            if (!gameActive)
            {
                TurnIndicator.Text = "🏁 GAME OVER";
                TurnIndicatorFrame.BackgroundColor = Color.FromHex("#6b7280");
            }
            else if (playerTurn)
            {
                TurnIndicator.Text = "🚀 YOUR TURN - SELECT BLOCKS";
                TurnIndicatorFrame.BackgroundColor = Color.FromHex("#4ade80");
            }
            else
            {
                TurnIndicator.Text = "🤖 COMPUTER'S TURN";
                TurnIndicatorFrame.BackgroundColor = Color.FromHex("#c084fc");
            }
        }

        private int GetRowIndex(StackLayout rowLayout)
        {
            if (rowLayout == Row1) return 0;
            if (rowLayout == Row2) return 1;
            if (rowLayout == Row3) return 2;
            return -1;
        }

        private async void AppMove()
        {
            if (!gameActive) return;

            await Task.Delay(1500);
            Random rnd = new Random();
            int rowIndex;
            do { rowIndex = rnd.Next(0, 3); } while (rows[rowIndex] == 0);

            int remainingBlocks = rows[rowIndex];
            int toRemove = rnd.Next(1, remainingBlocks + 1);

            var rowLayout = (StackLayout)FindByName($"Row{rowIndex + 1}");
            int removed = 0;

            foreach (var child in rowLayout.Children)
            {
                if (child is Button btn && btn.IsVisible)
                {
                    await AnimateBlockRemoval(btn);
                    await SoundService.PlayAppMoveAsync();
                    btn.IsVisible = false;
                    removed++;
                    if (removed == toRemove) break;
                    await Task.Delay(200);
                }
            }

            rows[rowIndex] -= toRemove;

            if (IsGameOver())
            {
                AppScore++;
                SaveScores();
                UpdateScoreLabel();

                gameActive = false;
                UpdateTurnIndicator();

                var timePlayed = totalTime - Math.Max(timeLeft, 0);
                _ = LeaderboardService.UpdateAsync(_playerName, timePlayed);

                await SoundService.PlayLoseAsync();
                await DisplayAlert("🌌 Cosmic Defeat", "The computer wins by removing the last block! 💫", "Try Again");
                return;
            }

            playerTurn = true;
            UpdateBlockVisuals();
            UpdateTurnIndicator();
        }

        private void SaveScores()
        {
            Application.Current.Properties["UserScore"] = App.UserScore;
            Application.Current.Properties["AppScore"] = App.AppScore;
            Application.Current.SavePropertiesAsync();
        }

        private void UpdateBlockVisuals()
        {
            for (int i = 0; i < 3; i++)
            {
                var rowLayout = (StackLayout)FindByName($"Row{i + 1}");
                foreach (var child in rowLayout.Children)
                {
                    if (child is Button btn)
                    {
                        btn.IsEnabled = playerTurn && gameActive && btn.IsVisible;
                        if (btn.IsVisible && !selectedBlocks.Contains(btn))
                        {
                            btn.BackgroundColor = GetRowColor(i);
                        }
                        else if (!btn.IsVisible)
                        {
                            btn.BackgroundColor = Color.FromHex("#4b5563");
                        }
                    }
                }
            }

            foreach (var block in selectedBlocks)
            {
                if (block.IsVisible)
                    block.BackgroundColor = Color.FromHex("#fbbf24");
            }
        }

        private bool IsGameOver() => rows.All(r => r == 0);

        public void UpdateScoreLabel()
        {
            if (lblUserScore != null) lblUserScore.Text = PlayerScore.ToString();
            if (lblAppScore != null) lblAppScore.Text = AppScore.ToString();
        }

        private async void OnResetClicked(object sender, EventArgs e)
        {
            await AnimateButtonPress(ResetButton);
            await SoundService.PlayClickAsync();

            rows = new int[] { 3, 4, 5 };
            playerTurn = true;
            gameActive = true;
            selectedRow = -1;
            selectedBlocks.Clear();

            timeLeft = totalTime;
            TimerLabel.Text = $"⏱️ {timeLeft}s";
            StartTimer();

            foreach (var button in blockButtons.Values)
            {
                button.IsVisible = true;
                button.Opacity = 1;
                button.Scale = 1;
                button.BackgroundColor = GetRowColor(GetRowIndex(button.Parent as StackLayout));
                await button.ScaleTo(1.0, 300, Easing.SpringOut);
            }

            RemoveButton.IsEnabled = false;
            RemoveButton.Text = "🎯 SELECT A ROW FIRST";
            RemoveButton.BackgroundColor = Color.FromHex("#24243e");

            UpdateBlockVisuals();
            UpdateTurnIndicator();
            UpdateScoreLabel();
        }

        private async Task AnimateButtonPress(Button button)
        {
            await button.ScaleTo(0.95, 80, Easing.SinOut);
            await button.ScaleTo(1.0, 80, Easing.SinIn);
        }
    }
}
