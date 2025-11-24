using System;
using System.Collections.Generic;
using System.Linq;
using MathQuiz.Storage;
using Rocket.Core.Logging;

namespace MathQuiz.Logic
{
    public class StatsManager
    {
        private readonly IStorage _storage;

        public Dictionary<string, PlayerStats> Stats { get; private set; }

        public StatsManager(IStorage storage)
        {
            _storage = storage;
            Stats = new Dictionary<string, PlayerStats>();
        }

        public void Load()
        {
            try
            {
                Stats = _storage.LoadStats() ?? new Dictionary<string, PlayerStats>();
            }
            catch (Exception ex)
            {
                Logger.LogError("[MathQuiz][StatsManager] Load error: " + ex.Message);
                Stats = new Dictionary<string, PlayerStats>();
            }
        }

        public void Save()
        {
            try
            {
                _storage.SaveStats(Stats);
            }
            catch (Exception ex)
            {
                Logger.LogError("[MathQuiz][StatsManager] Save error: " + ex.Message);
            }
        }

        public PlayerStats GetOrCreate(string steamId)
        {
            if (string.IsNullOrEmpty(steamId))
                return new PlayerStats();

            PlayerStats ps;
            if (!Stats.TryGetValue(steamId, out ps))
            {
                ps = new PlayerStats();
                Stats[steamId] = ps;
            }

            return ps;
        }

        public List<KeyValuePair<string, PlayerStats>> GetTop(int topCount)
        {
            if (topCount <= 0)
                topCount = 10;

            return Stats
                .OrderByDescending(x => x.Value.TotalWins)
                .ThenByDescending(x => x.Value.TotalMoneyEarned)
                .ThenByDescending(x => x.Value.TotalItemsEarned)
                .Take(topCount)
                .ToList();
        }
    }
}
