using System;
using System.Collections.Generic;
using Rocket.API;

namespace MathQuiz
{
    public enum RewardType
    {
        Money,
        Item,
        Both
    }

    public class RewardEntry
    {
        public RewardType Type { get; set; }

        public decimal MoneyAmount { get; set; }

        public ushort ItemId { get; set; }

        public byte ItemAmount { get; set; }
    }

    public class MySqlConfig
    {
        public string Host { get; set; }

        public ushort Port { get; set; }

        public string Database { get; set; }

        public string Username { get; set; }

        public string Password { get; set; }

        public string TableName { get; set; }
    }

    public class Config : IRocketPluginConfiguration
    {
        public bool Enabled { get; set; }

        public string Language { get; set; }

        public string Tag { get; set; }

        public string TagColorHex { get; set; }

        public string WinnerMessageColorHex { get; set; }

        public int IntervalSeconds { get; set; }

        public int QuestionTimeoutSeconds { get; set; }

        public int MinNumber { get; set; }

        public int MaxNumber { get; set; }

        public bool UseAddition { get; set; }

        public bool UseSubtraction { get; set; }

        public bool UseMultiplication { get; set; }

        public bool UseDivision { get; set; }

        public int MaxAttemptsPerPlayerPerQuestion { get; set; }

        public string StatsStorageMode { get; set; }

        public MySqlConfig MySql { get; set; }

        public int TopCount { get; set; }

        public List<RewardEntry> Rewards { get; set; }

        public void LoadDefaults()
        {
            Enabled = true;
            Language = "tr";

            Tag = "{MathQuiz}";
            TagColorHex = "#00FFFF";
            WinnerMessageColorHex = "#00FF00";

            IntervalSeconds = 120;
            QuestionTimeoutSeconds = 45;

            MinNumber = 1;
            MaxNumber = 50;

            UseAddition = true;
            UseSubtraction = true;
            UseMultiplication = true;
            UseDivision = true;

            MaxAttemptsPerPlayerPerQuestion = 3;

            StatsStorageMode = "json";
            TopCount = 10;

            MySql = new MySqlConfig
            {
                Host = "localhost",
                Port = 3306,
                Database = "mathquiz",
                Username = "root",
                Password = "password",
                TableName = "mathquiz_stats"
            };

            Rewards = new List<RewardEntry>
            {
                new RewardEntry
                {
                    Type = RewardType.Money,
                    MoneyAmount = 5000m,
                    ItemId = 0,
                    ItemAmount = 0
                },
                new RewardEntry
                {
                    Type = RewardType.Item,
                    MoneyAmount = 0m,
                    ItemId = 15,
                    ItemAmount = 2
                },
                new RewardEntry
                {
                    Type = RewardType.Both,
                    MoneyAmount = 10000m,
                    ItemId = 41,
                    ItemAmount = 1
                }
            };
        }
    }
}
