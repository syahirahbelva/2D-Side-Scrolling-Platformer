using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml;

namespace Side_Scrolling_Platformer.Services
{
    public class ScoreEntry
    {
        public string PlayerName { get; set; }
        public int Score { get; set; }
        public string Date { get; set; }
    }

    public static class ScoreManager
    {
        private static string filePath = Path.Combine(Application.StartupPath, "highscores.json");
        private const int MaxEntries = 5;

        public static List<ScoreEntry> LoadScores()
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    return GetDefaultScores();
                }

                string json = File.ReadAllText(filePath);
                var scores = JsonConvert.DeserializeObject<List<ScoreEntry>>(json);
                return scores != null ? scores.OrderByDescending(s => s.Score).Take(MaxEntries).ToList() : GetDefaultScores();
            }
            catch
            {
                return GetDefaultScores();
            }
        }

        public static void SaveScore(string playerName, int score)
        {
            var scores = LoadScores();
            scores.Add(new ScoreEntry
            {
                PlayerName = string.IsNullOrWhiteSpace(playerName) ? "PLAYER" : playerName.ToUpper(),
                Score = score,
                Date = DateTime.Now.ToString("dd/MM/yyyy")
            });

            scores = scores.OrderByDescending(s => s.Score).Take(MaxEntries).ToList();

            try
            {
                string json = JsonConvert.SerializeObject(scores, Newtonsoft.Json.Formatting.Indented);
                File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal menyimpan rekor: {ex.Message}", "Error Save", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static List<ScoreEntry> GetDefaultScores()
        {
            return new List<ScoreEntry>
            {
                new ScoreEntry { PlayerName = "HERO", Score = 5000, Date = "01/01/2026" },
                new ScoreEntry { PlayerName = "RUNNER", Score = 3500, Date = "01/01/2026" },
                new ScoreEntry { PlayerName = "JUMPER", Score = 2000, Date = "01/01/2026" },
                new ScoreEntry { PlayerName = "ROOKIE", Score = 1000, Date = "01/01/2026" },
                new ScoreEntry { PlayerName = "NEWBIE", Score = 500, Date = "01/01/2026" }
            };
        }
    }
}