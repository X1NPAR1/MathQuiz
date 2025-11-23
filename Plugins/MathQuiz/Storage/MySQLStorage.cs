using MathQuiz.Logic;
using MySql.Data.MySqlClient;
using Rocket.Core.Logging;
using SDG.Unturned;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace MathQuiz.Storage
{
    public class MySQLStorage : IStorage
    {
        private readonly Config config;

        public MySQLStorage(Config config)
        {
            this.config = config;
        }

        private string GetConnectionString()
        {
            return
                "Server=" + config.MySql.Host + ";" +
                "Port=" + config.MySql.Port + ";" +
                "Database=" + config.MySql.Database + ";" +
                "Uid=" + config.MySql.Username + ";" +
                "Pwd=" + config.MySql.Password + ";";
        }

        private void EnsureTable()
        {
            using (var conn = new MySqlConnection(GetConnectionString()))
            {
                conn.Open();

                string sql =
                    "CREATE TABLE IF NOT EXISTS `" + config.MySql.TableName + @"` (" +
                    "  `steamId` VARCHAR(32) NOT NULL," +
                    "  `totalWins` INT NOT NULL," +
                    "  `totalMoneyEarned` DECIMAL(18,2) NOT NULL," +
                    "  `totalItemsEarned` INT NOT NULL," +
                    "  PRIMARY KEY (`steamId`)" +
                    ") ENGINE=InnoDB DEFAULT CHARSET=utf8;";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Load(Dictionary<string, PlayerStats> target)
        {
            target.Clear();

            try
            {
                EnsureTable();

                using (var conn = new MySqlConnection(GetConnectionString()))
                {
                    conn.Open();

                    string sql = "SELECT steamId, totalWins, totalMoneyEarned, totalItemsEarned FROM `" +
                                 config.MySql.TableName + "`;";

                    using (var cmd = new MySqlCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string steamId = reader.GetString("steamId");
                            int wins = reader.GetInt32("totalWins");
                            decimal money = reader.GetDecimal("totalMoneyEarned");
                            int items = reader.GetInt32("totalItemsEarned");

                            target[steamId] = new PlayerStats
                            {
                                TotalWins = wins,
                                TotalMoneyEarned = money,
                                TotalItemsEarned = items
                            };
                        }
                    }
                }

                Logger.Log("[MathQuiz] Loaded " + target.Count + " player stats from MySQL.");
            }
            catch (Exception ex)
            {
                Logger.LogError("[MathQuiz] Error loading MySQL stats: " + ex.Message);
            }
        }

        public void Save(Dictionary<string, PlayerStats> source)
        {
            try
            {
                EnsureTable();

                using (var conn = new MySqlConnection(GetConnectionString()))
                {
                    conn.Open();

                    using (var tx = conn.BeginTransaction())
                    {
                        string deleteSql = "DELETE FROM `" + config.MySql.TableName + "`;";
                        using (var deleteCmd = new MySqlCommand(deleteSql, conn, tx))
                        {
                            deleteCmd.ExecuteNonQuery();
                        }

                        string insertSql =
                            "INSERT INTO `" + config.MySql.TableName +
                            "` (steamId, totalWins, totalMoneyEarned, totalItemsEarned) " +
                            "VALUES (@steamId, @wins, @money, @items);";

                        using (var insertCmd = new MySqlCommand(insertSql, conn, tx))
                        {
                            insertCmd.Parameters.Add("@steamId", MySqlDbType.VarChar);
                            insertCmd.Parameters.Add("@wins", MySqlDbType.Int32);
                            insertCmd.Parameters.Add("@money", MySqlDbType.Decimal);
                            insertCmd.Parameters.Add("@items", MySqlDbType.Int32);

                            foreach (var kv in source)
                            {
                                insertCmd.Parameters["@steamId"].Value = kv.Key;
                                insertCmd.Parameters["@wins"].Value = kv.Value.TotalWins;
                                insertCmd.Parameters["@money"].Value = kv.Value.TotalMoneyEarned;
                                insertCmd.Parameters["@items"].Value = kv.Value.TotalItemsEarned;
                                insertCmd.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("[MathQuiz] Error saving MySQL stats: " + ex.Message);
            }
        }
    }
}
