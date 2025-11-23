using System.Collections.Generic;
using Rocket.API;

namespace MathQuiz.Commands
{
    public class CommandStats : IRocketCommand
    {
        public string Name => "mathstats";

        public string Help => "Kendi MathQuiz istatistiklerini gösterir.";

        public string Syntax => "/mathstats";

        public List<string> Aliases => new List<string>();

        public AllowedCaller AllowedCaller => AllowedCaller.Player;

        public List<string> Permissions => new List<string> { "mathquiz.stats" };

        public void Execute(IRocketPlayer caller, string[] command)
        {
            if (MathQuizPlugin.Instance == null)
                return;

            MathQuizPlugin.Instance.ShowStats(caller);
        }
    }
}
