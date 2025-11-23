using System;
using System.IO;
using System.Timers;
using fr34kyn01535.Uconomy;
using MathQuiz.Logic;
using MathQuiz.Storage;
using Newtonsoft.Json;
using System.Reflection;
using Rocket.API;
using Rocket.API.Collections;
using Rocket.Core.Plugins;
using Rocket.Core.Utils;
using Rocket.Unturned.Chat;
using Rocket.Unturned.Events;
using Rocket.Unturned.Player;
using SDG.Unturned;
using UnityEngine;
using Logger = Rocket.Core.Logging.Logger;

namespace MathQuiz
{
    public class MathQuizPlugin : RocketPlugin<Config>
    {
        public static MathQuizPlugin Instance { get; private set; }

        private readonly System.Random random = new System.Random();

        private Timer questionTimer;
        private Timer timeoutTimer;

        private bool questionActive;
        private string currentExpression;
        private int currentAnswer;
        private DateTime questionStartTime;

        private readonly System.Collections.Generic.Dictionary<ulong, int> attemptsCurrentQuestion =
            new System.Collections.Generic.Dictionary<ulong, int>();

        private StatsManager statsManager;
        private IStorage storage;

        private Color tagColor;
        private Color winnerColor;

        private string StatsFilePath
        {
            get
            {
                string root = AppDomain.CurrentDomain.BaseDirectory;
                return Path.Combine(root, "Rocket", "Plugins", "MathQuiz", "MathQuizStats.json");
            }
        }

        protected override void Load()
        {
            Instance = this;

            PrintStartupBanner();

            InitColors();

            InitStorageAndStats();

            UnturnedPlayerEvents.OnPlayerChatted += OnPlayerChatted;

            SetupQuestionTimer();

            Logger.Log($"[MathQuiz] Loaded. Storage mode: {Configuration.Instance.StatsStorageMode}");
        }

        protected override void Unload()
        {
            UnturnedPlayerEvents.OnPlayerChatted -= OnPlayerChatted;

            if (questionTimer != null)
            {
                questionTimer.Stop();
                questionTimer.Dispose();
                questionTimer = null;
            }

            if (timeoutTimer != null)
            {
                timeoutTimer.Stop();
                timeoutTimer.Dispose();
                timeoutTimer = null;
            }

            if (statsManager != null)
            {
                statsManager.Save();
            }

            Instance = null;

            Logger.Log("[MathQuiz] Unloaded.");
        }

        private void PrintStartupBanner()
        {
            Logger.Log("███╗   ███╗ █████╗ ████████╗██╗  ██╗");
            Logger.Log("████╗ ████║██╔══██╗╚══██╔══╝██║  ██║");
            Logger.Log("██╔████╔██║███████║   ██║   ███████║");
            Logger.Log("██║╚██╔╝██║██╔══██║   ██║   ██╔══██║");
            Logger.Log("██║ ╚═╝ ██║██║  ██║   ██║   ██║  ██║");
            Logger.Log("╚═╝     ╚═╝╚═╝  ╚═╝   ╚═╝   ╚═╝  ╚═╝");
            Logger.Log("Math Plugin - Made by XINPARI <3");
        }

        private void InitColors()
        {
            tagColor = HexToColorOrDefault(Configuration.Instance.TagColorHex, Color.cyan);
            winnerColor = HexToColorOrDefault(Configuration.Instance.WinnerMessageColorHex, Color.green);
        }

        private void InitStorageAndStats()
        {
            string mode = Configuration.Instance.StatsStorageMode;
            if (string.IsNullOrEmpty(mode))
            {
                mode = "json";
            }

            mode = mode.ToLowerInvariant();

            if (mode == "mysql")
            {
                storage = new MySQLStorage(Configuration.Instance);
                Logger.Log("[MathQuiz] Using MySQL storage.");
            }
            else
            {
                storage = new JSONStorage(StatsFilePath);
                Logger.Log("[MathQuiz] Using JSON storage.");
            }

            statsManager = new StatsManager(storage);
            statsManager.Load();
        }

        public override TranslationList DefaultTranslations
        {
            get
            {
                return new TranslationList
                {
                    { "question_format_tr", "{0} > Matematik sorusu: {1} = ? | Soruyu /cevap komutuyla cevaplayabilirsiniz." },
                    { "question_format_en", "{0} > Math question: {1} = ? | You can answer using /answer command." },

                    { "no_rewards_tr", "{0} > Ödül yapılandırılmadı. Lütfen config dosyasını kontrol edin." },
                    { "no_rewards_en", "{0} > No rewards configured. Please check the configuration file." },

                    { "winner_suffix_tr", "doğru cevabı verdi! Bir sonraki soru için bekleyin. Doğru cevap: {0}" },
                    { "winner_suffix_en", "answered correctly! Please wait for the next question. Right answer: {0}" },

                    { "winner_money_tr", "{0} > {1}, {2} para kazandı." },
                    { "winner_money_en", "{0} > {1} has received {2} money." },

                    { "winner_item_tr", "{0} > {1}, {3}x {2} ID'li item kazandı." },
                    { "winner_item_en", "{0} > {1} has received {3}x item ID {2}." },

                    { "timeout_tr", "{0} > Süre doldu, kimse doğru cevap veremedi. Doğru cevap: {1}" },
                    { "timeout_en", "{0} > Time is up, nobody answered correctly. Right answer was: {1}" },

                    { "already_active_tr", "{0} > Zaten aktif bir soru var." },
                    { "already_active_en", "{0} > There is already an active question." },

                    { "plugin_disabled_tr", "{0} > MathQuiz şu anda devre dışı." },
                    { "plugin_disabled_en", "{0} > MathQuiz is currently disabled." },

                    { "attempts_limit_tr", "{0} > Bu soru için maksimum deneme hakkını kullandın." },
                    { "attempts_limit_en", "{0} > You have reached the maximum attempts for this question." },

                    { "stats_self_tr", "{0} > İstatistiklerin: Doğru cevap: {1}, Kazandığın para: {2}, Aldığın item: {3}" },
                    { "stats_self_en", "{0} > Your stats: Correct answers: {1}, Money earned: {2}, Items received: {3}" },

                    { "top_empty_tr", "{0} > Henüz kimsenin istatistiği yok." },
                    { "top_empty_en", "{0} > There are no stats yet." },

                    { "top_header_tr", "{0} > En iyi matematik oyuncuları (ilk {1}):" },
                    { "top_header_en", "{0} > Top MathQuiz players (top {1}):" },

                    { "top_entry_tr", "#{0}: {1} | Doğru: {2}, Para: {3}, Item: {4}" },
                    { "top_entry_en", "#{0}: {1} | Correct: {2}, Money: {3}, Items: {4}" },

                    { "answer_usage_tr", "{0} > Kullanım: /cevap <sayı>" },
                    { "answer_usage_en", "{0} > Usage: /answer <number>" },

                    { "mathask_started_tr", "{0} > Yeni bir matematik sorusu başlatıldı." },
                    { "mathask_started_en", "{0} > A new math question has been started." }
                };
            }
        }

        private string LanguageSuffix
        {
            get
            {
                string lang = Configuration.Instance.Language;
                if (string.IsNullOrEmpty(lang))
                    return "en";

                lang = lang.ToLowerInvariant();
                if (lang == "tr")
                    return "tr";

                return "en";
            }
        }

        public string TL(string baseKey, params object[] args)
        {
            string key = baseKey + "_" + LanguageSuffix;
            return Translate(key, args);
        }

        private void SetupQuestionTimer()
        {
            if (!Configuration.Instance.Enabled)
            {
                Logger.Log("[MathQuiz] Plugin disabled in config.");
                return;
            }

            if (Configuration.Instance.IntervalSeconds <= 0)
            {
                Logger.Log("[MathQuiz] IntervalSeconds must be > 0.");
                return;
            }

            if (questionTimer != null)
            {
                questionTimer.Stop();
                questionTimer.Dispose();
                questionTimer = null;
            }

            questionTimer = new Timer(Configuration.Instance.IntervalSeconds * 1000);
            questionTimer.AutoReset = true;
            questionTimer.Elapsed += OnQuestionTimerElapsed;
            questionTimer.Start();
        }

        private void OnQuestionTimerElapsed(object sender, ElapsedEventArgs e)
        {
            TaskDispatcher.QueueOnMainThread(AskNewQuestionAuto);
        }

        private void AskNewQuestionAuto()
        {
            if (!Configuration.Instance.Enabled)
                return;

            if (questionActive)
                return;

            StartQuestionInternal();
        }

        public void AskNewQuestionFromCommand(IRocketPlayer caller)
        {
            if (!Configuration.Instance.Enabled)
            {
                UnturnedChat.Say(caller, TL("plugin_disabled", Configuration.Instance.Tag), Color.red);
                return;
            }

            if (questionActive)
            {
                UnturnedChat.Say(caller, TL("already_active", Configuration.Instance.Tag), Color.yellow);
                return;
            }

            StartQuestionInternal();

            UnturnedChat.Say(caller, TL("mathask_started", Configuration.Instance.Tag), tagColor);
        }

        private void StartQuestionInternal()
        {
            if (Configuration.Instance.Rewards == null || Configuration.Instance.Rewards.Count == 0)
            {
                UnturnedChat.Say(TL("no_rewards", Configuration.Instance.Tag), Color.red);
                return;
            }

            string expr;
            int ans;

            if (!QuestionGenerator.Generate(Configuration.Instance, out expr, out ans))
            {
                Logger.LogWarning("[MathQuiz] Could not generate question.");
                return;
            }

            currentExpression = expr;
            currentAnswer = ans;
            questionActive = true;
            questionStartTime = DateTime.UtcNow;

            attemptsCurrentQuestion.Clear();

            if (timeoutTimer != null)
            {
                timeoutTimer.Stop();
                timeoutTimer.Dispose();
                timeoutTimer = null;
            }

            if (Configuration.Instance.QuestionTimeoutSeconds > 0)
            {
                timeoutTimer = new Timer(Configuration.Instance.QuestionTimeoutSeconds * 1000);
                timeoutTimer.AutoReset = false;
                timeoutTimer.Elapsed += OnTimeoutElapsed;
                timeoutTimer.Start();
            }

            string msg = TL("question_format", Configuration.Instance.Tag, currentExpression);
            UnturnedChat.Say(msg, tagColor);
        }

        private void OnTimeoutElapsed(object sender, ElapsedEventArgs e)
        {
            TaskDispatcher.QueueOnMainThread(HandleTimeout);
        }

        private void HandleTimeout()
        {
            if (!questionActive)
                return;

            questionActive = false;
            attemptsCurrentQuestion.Clear();

            string msg = TL("timeout", Configuration.Instance.Tag, currentAnswer);
            UnturnedChat.Say(msg, Color.yellow);
        }

        private void OnPlayerChatted(UnturnedPlayer player, ref Color color, string message, EChatMode mode, ref bool cancel)
        {
        }

        public void TryAnswer(IRocketPlayer caller, string answerText)
        {
            if (!questionActive)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(answerText))
            {
                UnturnedChat.Say(caller, TL("answer_usage", Configuration.Instance.Tag), Color.yellow);
                return;
            }

            int value;
            if (!int.TryParse(answerText.Trim(), out value))
            {
                UnturnedChat.Say(caller, TL("answer_usage", Configuration.Instance.Tag), Color.yellow);
                return;
            }

            var uPlayer = caller as UnturnedPlayer;
            if (uPlayer == null)
                return;

            ulong steamId = uPlayer.CSteamID.m_SteamID;

            int attempts;
            attemptsCurrentQuestion.TryGetValue(steamId, out attempts);

            if (Configuration.Instance.MaxAttemptsPerPlayerPerQuestion > 0 &&
                attempts >= Configuration.Instance.MaxAttemptsPerPlayerPerQuestion)
            {
                UnturnedChat.Say(caller, TL("attempts_limit", Configuration.Instance.Tag), Color.yellow);
                return;
            }

            attempts++;
            attemptsCurrentQuestion[steamId] = attempts;

            if (value != currentAnswer)
            {
                return;
            }

            questionActive = false;
            attemptsCurrentQuestion.Clear();

            if (timeoutTimer != null)
            {
                timeoutTimer.Stop();
                timeoutTimer.Dispose();
                timeoutTimer = null;
            }

            HandleCorrectAnswer(uPlayer);
        }

        private void HandleCorrectAnswer(UnturnedPlayer player)
        {
            if (player == null)
                return;

            string suffix = TL("winner_suffix", currentAnswer);
            string text = Configuration.Instance.Tag + " > " + player.CharacterName + " " + suffix;

            UnturnedChat.Say(text, winnerColor);

            RewardEntry reward = PickRandomReward();
            if (reward == null)
            {
                UnturnedChat.Say(TL("no_rewards", Configuration.Instance.Tag), Color.red);
                return;
            }

            if (reward.Type == RewardType.Money || reward.Type == RewardType.Both)
            {
                GrantMoney(player, reward.MoneyAmount);
            }

            if (reward.Type == RewardType.Item || reward.Type == RewardType.Both)
            {
                GrantItem(player, reward.ItemId, reward.ItemAmount);
            }

            string key = player.CSteamID.ToString();
            PlayerStats ps = statsManager.GetOrCreate(key);
            ps.TotalWins++;

            if (reward.Type == RewardType.Money || reward.Type == RewardType.Both)
            {
                ps.TotalMoneyEarned += reward.MoneyAmount;
            }

            if (reward.Type == RewardType.Item || reward.Type == RewardType.Both)
            {
                ps.TotalItemsEarned += reward.ItemAmount;
            }

            statsManager.Save();
        }

        private RewardEntry PickRandomReward()
        {
            if (Configuration.Instance.Rewards == null || Configuration.Instance.Rewards.Count == 0)
                return null;

            int index = random.Next(Configuration.Instance.Rewards.Count);
            return Configuration.Instance.Rewards[index];
        }

        private void GrantMoney(UnturnedPlayer player, decimal amount)
        {
            try
            {
                if (amount <= 0m)
                    return;

                if (Uconomy.Instance == null || Uconomy.Instance.Database == null)
                {
                    Logger.LogWarning("[MathQuiz] Uconomy is not available, but money reward is configured.");
                    return;
                }

                string account = player.Id;
                Uconomy.Instance.Database.IncreaseBalance(account, amount);

                UnturnedChat.Say(
                    TL("winner_money", Configuration.Instance.Tag, player.CharacterName, amount),
                    winnerColor);
            }
            catch (Exception ex)
            {
                Logger.LogError("[MathQuiz] Error granting money: " + ex.Message);
            }
        }

        private void GrantItem(UnturnedPlayer player, ushort itemId, byte amount)
        {
            try
            {
                if (itemId == 0 || amount == 0)
                    return;

                for (int i = 0; i < amount; i++)
                {
                    player.GiveItem(itemId, 1);
                }

                UnturnedChat.Say(
                    TL("winner_item", Configuration.Instance.Tag, player.CharacterName, itemId, amount),
                    winnerColor);
            }
            catch (Exception ex)
            {
                Logger.LogError("[MathQuiz] Error granting item: " + ex.Message);
            }
        }

        public void ShowStats(IRocketPlayer caller)
        {
            var uPlayer = caller as UnturnedPlayer;
            if (uPlayer == null)
                return;

            string key = uPlayer.CSteamID.ToString();
            PlayerStats ps;
            if (!statsManager.Stats.TryGetValue(key, out ps))
            {
                ps = new PlayerStats();
            }

            string msg = TL("stats_self", Configuration.Instance.Tag,
                ps.TotalWins,
                ps.TotalMoneyEarned,
                ps.TotalItemsEarned);

            UnturnedChat.Say(caller, msg, tagColor);
        }

        public void ShowTop(IRocketPlayer caller)
        {
            var topList = statsManager.GetTop(Configuration.Instance.TopCount);

            if (topList.Count == 0)
            {
                UnturnedChat.Say(caller, TL("top_empty", Configuration.Instance.Tag), Color.yellow);
                return;
            }

            UnturnedChat.Say(caller,
                TL("top_header", Configuration.Instance.Tag, Configuration.Instance.TopCount),
                tagColor);

            int rank = 1;
            foreach (var kv in topList)
            {
                string steamId = kv.Key;
                PlayerStats ps = kv.Value;

                string name = steamId;
                SteamPlayer sp = PlayerTool.getSteamPlayer(new Steamworks.CSteamID(ulong.Parse(steamId)));
                if (sp != null)
                {
                    name = sp.playerID.characterName;
                }

                string line = TL("top_entry", rank, name, ps.TotalWins, ps.TotalMoneyEarned, ps.TotalItemsEarned);
                UnturnedChat.Say(caller, line, tagColor);

                rank++;
            }
        }

        private Color HexToColorOrDefault(string hex, Color defaultColor)
        {
            if (string.IsNullOrEmpty(hex))
                return defaultColor;

            try
            {
                Color c;
                if (ColorUtility.TryParseHtmlString(hex, out c))
                    return c;
            }
            catch
            {
            }

            return defaultColor;
        }
    }
}
