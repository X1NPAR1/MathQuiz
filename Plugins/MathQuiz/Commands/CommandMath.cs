using System.Collections.Generic;
using Rocket.API;

namespace MathQuiz.Commands
{
    public class CommandMath : IRocketCommand
    {
        public string Name => "mathask";

        public string Help => "Manuel olarak yeni matematik sorusu başlatır.";

        public string Syntax => "/mathask";

        public List<string> Aliases => new List<string>();

        public AllowedCaller AllowedCaller => AllowedCaller.Both;

        public List<string> Permissions => new List<string> { "mathquiz.math" };

        public void Execute(IRocketPlayer caller, string[] command)
        {
            if (MathQuizPlugin.Instance == null)
                return;

            MathQuizPlugin.Instance.AskNewQuestionFromCommand(caller);
        }
    }
}
