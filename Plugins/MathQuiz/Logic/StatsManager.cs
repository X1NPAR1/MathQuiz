using System;
using System.Collections.Generic;
using System.Linq;
using MathQuiz.Storage;
using Rocket.Core.Logging;

namespace MathQuiz.Logic
{
    public class PlayerStats
    {
        public int TotalWins { get; set; }

        public decimal TotalMoneyEarned { get; set; }

        public int TotalItemsEarned { get; set; }
    }

    public class StatsManager
    {
        private readonly IStorage storage;

        public Dictionary<string, PlayerStats> Stats { get; }

        public StatsManager(IStorage storage)
        {
            this.storage = storage;
            Stats = new Dictionary<string, PlayerStats>();
        }

        public void Load()
        {
            try
            {
                storage.Load(Stats);
            }
            catch (Exception ex)
            {
                Logger.LogError("[MathQuiz] Error loading stats: " + ex.Message);
            }
        }

        public void Save()
        {
            try
            {
                storage.Save(Stats);
            }
            catch (Exception ex)
            {
                Logger.LogError("[MathQuiz] Error saving stats: " + ex.Message);
            }
        }

        public PlayerStats GetOrCreate(string key)
        {
            PlayerStats ps;
            if (!Stats.TryGetValue(key, out ps))
            {
                ps = new PlayerStats();
                Stats[key] = ps;
            }

            return ps;
        }

        public List<KeyValuePair<string, PlayerStats>> GetTop(int count)
        {
            return Stats
                .OrderByDescending(kv => kv.Value.TotalWins)
                .ThenByDescending(kv => kv.Value.TotalMoneyEarned)
                .ThenByDescending(kv => kv.Value.TotalItemsEarned)
                .Take(count)
                .ToList();
        }
    }
}
