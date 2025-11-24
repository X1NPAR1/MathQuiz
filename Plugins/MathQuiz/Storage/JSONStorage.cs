using System;
using System.Collections.Generic;
using System.IO;
using MathQuiz.Logic;
using Newtonsoft.Json;
using Rocket.Core.Logging;

namespace MathQuiz.Storage
{
    public class JSONStorage : IStorage
    {
        private readonly string _filePath;
        private readonly object _fileLock = new object();

        public JSONStorage(string filePath)
        {
            _filePath = filePath;
        }

        public Dictionary<string, PlayerStats> LoadStats()
        {
            try
            {
                lock (_fileLock)
                {
                    if (!File.Exists(_filePath))
                    {
                        return new Dictionary<string, PlayerStats>();
                    }

                    string json = File.ReadAllText(_filePath);
                    if (string.IsNullOrEmpty(json))
                    {
                        return new Dictionary<string, PlayerStats>();
                    }

                    var result = JsonConvert.DeserializeObject<Dictionary<string, PlayerStats>>(json);
                    if (result == null)
                    {
                        return new Dictionary<string, PlayerStats>();
                    }

                    return result;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("[MathQuiz][JSONStorage] Error loading stats: " + ex.Message);
                return new Dictionary<string, PlayerStats>();
            }
        }

        public void SaveStats(Dictionary<string, PlayerStats> stats)
        {
            if (stats == null)
            {
                return;
            }

            try
            {
                lock (_fileLock)
                {
                    string directory = Path.GetDirectoryName(_filePath);
                    if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                    {
                        Directory.CreateDirectory(directory);
                    }

                    string json = JsonConvert.SerializeObject(stats, Formatting.Indented);
                    File.WriteAllText(_filePath, json);
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("[MathQuiz][JSONStorage] Error saving stats: " + ex.Message);
            }
        }
    }
}
