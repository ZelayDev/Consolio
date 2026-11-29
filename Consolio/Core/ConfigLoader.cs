using System.Text.Json;

namespace Consolio
{
    public static class ConfigLoader
    {
        public static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented               = true,
            ReadCommentHandling         = JsonCommentHandling.Skip,
            AllowTrailingCommas         = true,
            PropertyNameCaseInsensitive = true,
            
            Converters =
            {
                new Vector2Int.JsonConverter(),
                new RGBColor.JsonConverter()
            }
        };
        
        
        public static TConfig Load<TConfig>(string Name, TConfig Default) where TConfig : class
        {
            return Default;//TODO: Remove
            
            var FilePath = GetConfigFilePath(Name);
            
            if (!File.Exists(FilePath))
            {
                var Json = JsonSerializer.Serialize(Default, JsonOptions);
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
                File.WriteAllText(FilePath, Json);
                return Default;
            }
            
            try
            {
                var Json = File.ReadAllText(FilePath);
                return JsonSerializer.Deserialize<TConfig>(Json, JsonOptions) ?? Default;
            }
            catch
            {
                return Default;
            }
        }
        
        private static string GetConfigFilePath(string Name)
        {
            return Path.Combine
            (
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "consolio",
                Name,
                "config.json"
            );
        }
    }
}