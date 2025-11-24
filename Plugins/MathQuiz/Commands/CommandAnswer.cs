using System.Collections.Generic;
using Rocket.API;

namespace MathQuiz.Commands
{
    public class CommandAnswer : IRocketCommand
    {
        public string Name => "answer";
        public string Help => "Answer current math question";
        public string Syntax => "/answer <number>";
        public List<string> Aliases => new List<string> { "cevap" };
        public AllowedCaller AllowedCaller => AllowedCaller.Player;
        public List<string> Permissions => new List<string>(); // herkes kullanabilir

        public void Execute(IRocketPlayer caller, string[] command)
        {
            if (MathQuizPlugin.Instance == null)
                return;

            if (command.Length == 0)
            {
                MathQuizPlugin.Instance.TryAnswer(caller, string.Empty);
                return;
            }

            string ans = string.Join(" ", command);
            MathQuizPlugin.Instance.TryAnswer(caller, ans);
        }
    }
}
