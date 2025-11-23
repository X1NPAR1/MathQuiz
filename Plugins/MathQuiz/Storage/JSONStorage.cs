using MathQuiz.Logic;
using Newtonsoft.Json;
using Rocket.Core.Logging;
using SDG.Unturned;
using System;
using System.Collections.Generic;
using System.IO;

namespace MathQuiz.Storage
{
    public class JSONStorage : IStorage
    {
        private readonly string filePath;

        public JSONStorage(string filePath)
        {
            this.filePath = filePath;
        }

        public void Load(Dictionary<string, PlayerStats> target)
        {
            target.Clear();

            try
            {
                if (!File.Exists(filePath))
                {
                    Logger.Log("[MathQuiz] JSON stats file not found, starting empty.");
                    return;
                }

                string json = File.ReadAllText(filePath);
                var loaded = JsonConvert.DeserializeObject<Dictionary<string, PlayerStats>>(json);

                if (loaded == null)
                {
                    return;
                }

                foreach (var kv in loaded)
                {
                    if (kv.Value != null)
                    {
                        target[kv.Key] = kv.Value;
                    }
                }

                Logger.Log("[MathQuiz] Loaded " + target.Count + " player stats from JSON.");
            }
            catch (Exception ex)
            {
                Logger.LogError("[MathQuiz] Error loading JSON stats: " + ex.Message);
            }
        }

        public void Save(Dictionary<string, PlayerStats> source)
        {
            try
            {
                string dir = Path.GetDirectoryName(filePath);
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                string json = JsonConvert.SerializeObject(source, Formatting.Indented);
                File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                Logger.LogError("[MathQuiz] Error saving JSON stats: " + ex.Message);
            }
        }
    }
}
