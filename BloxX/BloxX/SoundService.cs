using Plugin.SimpleAudioPlayer;
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace BloxX
{
    public static class SoundService
    {
        private static bool _soundEnabled = true;

       
        private static ISimpleAudioPlayer _clickPlayer;
        private static ISimpleAudioPlayer _blockPlayer;
        private static ISimpleAudioPlayer _winPlayer;
        private static ISimpleAudioPlayer _losePlayer;

       
        private static MemoryStream _clickBuffer;
        private static MemoryStream _blockBuffer;
        private static MemoryStream _winBuffer;
        private static MemoryStream _loseBuffer;

        public static bool SoundEnabled
        {
            get => _soundEnabled;
            set
            {
                _soundEnabled = value;
                Application.Current.Properties["SoundEnabled"] = value;
                Application.Current.SavePropertiesAsync();
            }
        }

        static SoundService()
        {
            if (Application.Current.Properties.ContainsKey("SoundEnabled"))
                _soundEnabled = (bool)Application.Current.Properties["SoundEnabled"];

            InitializeAllSounds();
        }

        public static void InitializeAllSounds()

        {
            try
            {
                _clickPlayer = LoadEmbeddedSound("Sounds.click.mp3", out _clickBuffer);
                _blockPlayer = LoadEmbeddedSound("Sounds.Block.wav", out _blockBuffer);
                _winPlayer = LoadEmbeddedSound("Sounds.Win.mp3", out _winBuffer);
                _losePlayer = LoadEmbeddedSound("Sounds.Lose.wav", out _loseBuffer);

                LogLoad("click", _clickPlayer);
                LogLoad("block", _blockPlayer);
                LogLoad("win", _winPlayer);
                LogLoad("lose", _losePlayer);

                if (_clickPlayer == null || _blockPlayer == null || _winPlayer == null || _losePlayer == null)
                {
                    var asm = typeof(SoundService).GetTypeInfo().Assembly;
                    System.Diagnostics.Debug.WriteLine("🔎 Embedded resources present:");
                    foreach (var r in asm.GetManifestResourceNames())
                        System.Diagnostics.Debug.WriteLine("• " + r);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ InitializeAllSounds failed: {ex.Message}");
            }
        }

        private static ISimpleAudioPlayer LoadEmbeddedSound(string resourceSuffix, out MemoryStream buffer)
        {
            buffer = null;

            try
            {
                var asm = typeof(SoundService).GetTypeInfo().Assembly;

               
                var fullName = asm.GetManifestResourceNames()
                                  .FirstOrDefault(n => n.EndsWith(resourceSuffix, StringComparison.OrdinalIgnoreCase));

                if (fullName == null)
                {
                    System.Diagnostics.Debug.WriteLine($"⚠️ Resource not found: *{resourceSuffix}");
                    return null;
                }

                using (var s = asm.GetManifestResourceStream(fullName))
                {
                    if (s == null)
                    {
                        System.Diagnostics.Debug.WriteLine($"⚠️ GetManifestResourceStream null for: {fullName}");
                        return null;
                    }

                    buffer = new MemoryStream();
                    s.CopyTo(buffer);
                    buffer.Position = 0;

                    var player = CrossSimpleAudioPlayer.CreateSimpleAudioPlayer();
                    if (!player.Load(buffer))
                    {
                        System.Diagnostics.Debug.WriteLine($"⚠️ SimpleAudioPlayer failed to load: {fullName}");
                        buffer.Dispose();
                        buffer = null;
                        return null;
                    }

                    player.Volume = 1.0;
                    player.Loop = false;
                    return player;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ LoadEmbeddedSound({resourceSuffix}) failed: {ex.Message}");
                return null;
            }
        }

        private static void LogLoad(string tag, ISimpleAudioPlayer player)
        {
            System.Diagnostics.Debug.WriteLine(player != null
                ? $"✅ {tag} sound loaded"
                : $"❌ {tag} sound NOT loaded");
        }

       

        public static async Task PlayClickAsync()
        {
            if (!_soundEnabled) return;
            TryPlay(_clickPlayer, "click");
            await TryVibrate(30);
        }

        public static async Task PlayBlockSelectAsync()
        {
            if (!_soundEnabled) return;
            TryPlay(_blockPlayer, "block");
            await TryVibrate(50);
        }

        public static async Task PlayBlockRemoveAsync()
        {
            if (!_soundEnabled) return;
            TryPlay(_blockPlayer, "block");
            await TryVibrate(80);
        }

        public static async Task PlayWinAsync()
        {
            if (!_soundEnabled) return;
            TryPlay(_winPlayer, "win");
            await TryVibrate(100);
            await Task.Delay(120);
            await TryVibrate(100);
        }

        public static async Task PlayLoseAsync()
        {
            if (!_soundEnabled) return;
            TryPlay(_losePlayer, "lose");
            await TryVibrate(200);
        }

        public static async Task PlayErrorAsync()
        {
            if (!_soundEnabled) return;
            await TryVibrate(150);
        }

        public static async Task PlaySuccessAsync()
        {
            if (!_soundEnabled) return;
            await TryVibrate(60);
            await Task.Delay(100);
            await TryVibrate(60);
        }

        public static async Task PlayToggleAsync()
        {
            if (!_soundEnabled) return;
            await PlayClickAsync();
        }

        public static async Task PlayAppMoveAsync()
        {
            if (!_soundEnabled) return;
            await PlayBlockRemoveAsync();
        }

        private static void TryPlay(ISimpleAudioPlayer player, string tag)
        {
            try
            {
                if (player == null)
                {
                    System.Diagnostics.Debug.WriteLine($"⚠️ Player '{tag}' is null — resource not loaded");
                    return;
                }

                if (player.IsPlaying)
                    player.Stop();         

                player.Play();             
                System.Diagnostics.Debug.WriteLine($"🔊 {tag.ToUpper()} PLAY");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ {tag} play failed: {ex.Message}");
            }
        }

        private static async Task TryVibrate(double milliseconds)
        {
            if (!_soundEnabled) return;

            try
            {
                var duration = TimeSpan.FromMilliseconds(milliseconds);
                Vibration.Vibrate(duration);           
                await Task.Delay((int)milliseconds);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Vibration failed: {ex.Message}");
            }
        }

        public static async Task TestAllSounds()
        {
            System.Diagnostics.Debug.WriteLine("🎵 TESTING ALL SOUNDS...");
            await PlayClickAsync();
            await Task.Delay(250);
            await PlayBlockSelectAsync();
            await Task.Delay(250);
            await PlayBlockRemoveAsync();
            await Task.Delay(250);
            await PlayWinAsync();
            await Task.Delay(250);
            await PlayLoseAsync();
            System.Diagnostics.Debug.WriteLine("🎵 SOUND TEST COMPLETE!");
        }
    }
}
