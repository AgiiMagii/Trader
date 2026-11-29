using Newtonsoft.Json;
using System;
using System.IO;

namespace Trader.Business.Statistics
{
    public class BestScoreService
    {
        private static string SaveDirectory => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "GameData");
        private static string BestScoreFilePath => Path.Combine(SaveDirectory, "best_scores.json");

        public BestScoreInfo GetBestScore()
        {
            if (!File.Exists(BestScoreFilePath))
                return null;

            return JsonConvert.DeserializeObject<BestScoreInfo>(File.ReadAllText(BestScoreFilePath));
        }

        public bool IsNewBestScore(double score, double currentBest)
        {
            return score > currentBest;
        }

        public void UpdateBestScore(string gameName, double newScore)
        {
            Directory.CreateDirectory(SaveDirectory);

            BestScoreInfo bestScores = GetBestScore() ?? new BestScoreInfo
            {
                GameName = gameName,
                BestScore = 0
            };

            if (newScore > bestScores.BestScore)
            {
                bestScores.BestScore = newScore;
                bestScores.GameName = gameName;
                File.WriteAllText(BestScoreFilePath, JsonConvert.SerializeObject(bestScores, Formatting.Indented));
            }
        }
    }
}
