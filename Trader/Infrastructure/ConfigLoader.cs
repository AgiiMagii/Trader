using System;
using System.IO;
using Newtonsoft.Json;

namespace Trader.Infrastructure
{
    public class ConfigLoader
    {
        private const string ConfigFolder = "Config";

        public T Load<T>(string fileName) where T : class
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ConfigFolder, fileName);
            if (!File.Exists(path))
                throw new FileNotFoundException($"Config file '{fileName}' was not found.", path);

            return Parse<T>(File.ReadAllText(path), fileName);
        }

        public T Parse<T>(string json, string source) where T : class
        {
            T result;
            try
            {
                result = JsonConvert.DeserializeObject<T>(json);
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException($"Config '{source}' is not valid: {ex.Message}", ex);
            }

            if (result == null)
                throw new InvalidDataException($"Config '{source}' is empty.");

            return result;
        }
    }
}
