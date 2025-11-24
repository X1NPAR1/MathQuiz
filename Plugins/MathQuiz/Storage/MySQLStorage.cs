using System;
using System.Collections.Generic;
using MathQuiz.Logic;
using MySql.Data.MySqlClient;
using Rocket.Core.Logging;

namespace MathQuiz.Storage
{
    public class MySQLStorage : IStorage
    {
        private readonly Config _config;

        public MySQLStorage(Config config)
        {
            _config = config;
            EnsureTable();
        }

        private string BuildConnectionString()
        {
            var m = _config.MySql;
            return $"Server={m.Host};Port={m.Port};Database={m.Database};Uid={m.Username};Pwd={m.Password};SslMode=None;";
        }

        private void EnsureTable()
        {
            try
            {
                using (var connection = new MySqlConnection(BuildConnectionString()))
                {
                    connection.Open();

                    string sql =
                        $"CREATE TABLE IF NOT EXISTS `{_config.MySql.TableName}` (" +
                        " `SteamId` VARCHAR(32) NOT NULL," +
                        " `TotalWins` INT NOT NULL DEFAULT 0," +
                        " `TotalMoneyEarned` DECIMAL(18,2) NOT NULL DEFAULT 0," +
                        " `TotalItemsEarned` INT NOT NULL DEFAULT 0," +
                        " PRIMARY KEY (`SteamId`)" +
                        ") ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;";

                    using (var cmd = new MySqlCommand(sql, connection))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("[MathQuiz][MySQLStorage] EnsureTable error: " + ex.Message);
            }
        }

        public Dictionary<string, PlayerStats> LoadStats()
        {
            var result = new Dictionary<string, PlayerStats>();

            try
            {
                using (var connection = new MySqlConnection(BuildConnectionString()))
                {
                    connection.Open();

                    string sql = $"SELECT SteamId, TotalWins, TotalMoneyEarned, TotalItemsEarned FROM `{_config.MySql.TableName}`;";
                    using (var cmd = new MySqlCommand(sql, connection))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string steamId = reader.GetString("SteamId");
                            int wins = reader.GetInt32("TotalWins");
                            decimal money = reader.GetDecimal("TotalMoneyEarned");
                            int items = reader.GetInt32("TotalItemsEarned");

                            result[steamId] = new PlayerStats
                            {
                                TotalWins = wins,
                                TotalMoneyEarned = money,
                                TotalItemsEarned = items
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("[MathQuiz][MySQLStorage] LoadStats error: " + ex.Message);
            }

            return result;
        }

        public void SaveStats(Dictionary<string, PlayerStats> stats)
        {
            if (stats == null || stats.Count == 0)
            {
                return;
            }

            try
            {
                using (var connection = new MySqlConnection(BuildConnectionString()))
                {
                    connection.Open();

                    foreach (var kv in stats)
                    {
                        string steamId = kv.Key;
                        PlayerStats s = kv.Value;

                        string sql =
                            $"INSERT INTO `{_config.MySql.TableName}` " +
                            "(SteamId, TotalWins, TotalMoneyEarned, TotalItemsEarned) " +
                            "VALUES (@SteamId, @Wins, @Money, @Items) " +
                            "ON DUPLICATE KEY UPDATE " +
                            "TotalWins=@Wins, TotalMoneyEarned=@Money, TotalItemsEarned=@Items;";

                        using (var cmd = new MySqlCommand(sql, connection))
                        {
                            cmd.Parameters.Add("@SteamId", MySqlDbType.VarChar).Value = steamId;
                            cmd.Parameters.Add("@Wins", MySqlDbType.Int32).Value = s.TotalWins;
                            cmd.Parameters.Add("@Money", MySqlDbType.Decimal).Value = s.TotalMoneyEarned;
                            cmd.Parameters.Add("@Items", MySqlDbType.Int32).Value = s.TotalItemsEarned;

                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("[MathQuiz][MySQLStorage] SaveStats error: " + ex.Message);
            }
        }
    }
}
