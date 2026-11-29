using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Trader.Infrastructure;

namespace Trader.Business.Game
{
    public class GameService
    {
        private static string SavesDirectory => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Saves");

        public GameState CreateNew()
        {
            return new GameState();
        }

        public string GenerateNewSaveFilePath(string gameName)
        {
            Directory.CreateDirectory(SavesDirectory);

            int counter = 1;
            string filePath = Path.Combine(SavesDirectory, $"{gameName}.json");

            while (File.Exists(filePath))
            {
                filePath = Path.Combine(SavesDirectory, $"Game {gameName} ({counter}).json");
                counter++;
            }

            return filePath;
        }

        public string GetSavePath(string saveName)
        {
            return Path.Combine(SavesDirectory, saveName + ".json");
        }

        public List<string> GetSavedGameNames()
        {
            return Directory.GetFiles(SavesDirectory, "*.json")
                            .Select(Path.GetFileNameWithoutExtension)
                            .ToList();
        }

        public GameState Load(string savePath)
        {
            return new Json().CreateObject<GameState>(savePath);
        }

        public void Save(GameState state, string savePath)
        {
            if (string.IsNullOrEmpty(savePath))
                throw new InvalidOperationException("Save file path is not set.");

            File.WriteAllText(savePath, JsonConvert.SerializeObject(state, Formatting.Indented));
        }

        public bool Delete(string savePath)
        {
            if (!File.Exists(savePath))
                return false;

            File.Delete(savePath);
            return true;
        }
    }
}
