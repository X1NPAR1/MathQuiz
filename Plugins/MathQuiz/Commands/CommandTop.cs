using System.Collections.Generic;
using Rocket.API;

namespace MathQuiz.Commands
{
    public class CommandTop : IRocketCommand
    {
        public string Name => "mathtop";

        public string Help => "En iyi MathQuiz oyuncularını listeler.";

        public string Syntax => "/mathtop";

        public List<string> Aliases => new List<string>();

        public AllowedCaller AllowedCaller => AllowedCaller.Both;

        public List<string> Permissions => new List<string> { "mathquiz.top" };

        public void Execute(IRocketPlayer caller, string[] command)
        {
            if (MathQuizPlugin.Instance == null)
                return;

            MathQuizPlugin.Instance.ShowTop(caller);
        }
    }
}
