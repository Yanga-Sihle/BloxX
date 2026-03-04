using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace BloxX
{
    public class PlayerRow
    {
        public string Name { get; set; }
        public int BestTimeSec { get; set; } 
        public string BestTimeFormatted => TimeSpan.FromSeconds(BestTimeSec).ToString(@"mm\:ss");
        public string LastPlayedIso { get; set; }
        public string LastPlayedPretty
            => DateTime.TryParse(LastPlayedIso, out var dt)
                ? dt.ToString("yyyy-MM-dd HH:mm")
                : "-";

        public decimal BestTime { get; internal set; }
    }

    public static class LeaderboardService
    {
        private const string BEST_KEY = "Leaderboard_BestTime";
        private const string LAST_KEY = "Leaderboard_LastPlayed";

        private static Dictionary<string, int> LoadBest()
        {
            if (Application.Current.Properties.TryGetValue(BEST_KEY, out var obj) &&
                obj is Dictionary<string, object> boxed)
            {
                return boxed.ToDictionary(kv => kv.Key, kv => Convert.ToInt32(kv.Value));
            }
            if (Application.Current.Properties.TryGetValue(BEST_KEY, out var obj2) &&
                obj2 is Dictionary<string, int> typed)
            {
                return new Dictionary<string, int>(typed);
            }
            return new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        }

        private static Dictionary<string, string> LoadLast()
        {
            if (Application.Current.Properties.TryGetValue(LAST_KEY, out var obj) &&
                obj is Dictionary<string, object> boxed)
            {
                return boxed.ToDictionary(kv => kv.Key, kv => Convert.ToString(kv.Value));
            }
            if (Application.Current.Properties.TryGetValue(LAST_KEY, out var obj2) &&
                obj2 is Dictionary<string, string> typed)
            {
                return new Dictionary<string, string>(typed, StringComparer.OrdinalIgnoreCase);
            }
            return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        }

        public static async Task UpdateAsync(string playerName, int timePlayedSeconds)
        {
            if (string.IsNullOrWhiteSpace(playerName)) playerName = "Player";
            if (timePlayedSeconds < 0) timePlayedSeconds = 0;

            var best = LoadBest();
            var last = LoadLast();

            if (!best.ContainsKey(playerName) || timePlayedSeconds < best[playerName])
            {
                best[playerName] = timePlayedSeconds; 
            }

           
            last[playerName] = DateTime.Now.ToString("o");

     
            Application.Current.Properties[BEST_KEY] = best.ToDictionary(k => k.Key, v => (object)v.Value);
            Application.Current.Properties[LAST_KEY] = last.ToDictionary(k => k.Key, v => (object)v.Value);
            await Application.Current.SavePropertiesAsync();
        }

       
        public static List<PlayerRow> GetAll()
        {
            var best = LoadBest();
            var last = LoadLast();

           
            return best
                .Select(kv => new PlayerRow
                {
                    Name = kv.Key,
                    BestTimeSec = kv.Value,
                    LastPlayedIso = last.TryGetValue(kv.Key, out var l) ? l : null
                })
                .OrderBy(r => r.BestTimeSec)    
                .ThenBy(r => r.Name)
                .ToList();
        }
    }
}
