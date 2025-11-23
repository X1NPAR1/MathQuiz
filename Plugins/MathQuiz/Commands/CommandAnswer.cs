using System.Collections.Generic;
using MathQuiz;
using Rocket.API;
using Rocket.Unturned.Chat;
using UnityEngine;

namespace MathQuiz.Commands
{
    public class CommandAnswer : IRocketCommand
    {
        public string Name => "cevap";

        public string Help => "Aktif matematik sorusuna cevap ver.";

        public string Syntax => "/cevap <sayı>";

        public List<string> Aliases => new List<string> { "answer" };

        public AllowedCaller AllowedCaller => AllowedCaller.Player;

        public List<string> Permissions => new List<string>(); // Herkes kullanabilsin

        public void Execute(IRocketPlayer caller, string[] command)
        {
            if (MathQuizPlugin.Instance == null)
            {
                UnturnedChat.Say(caller, "MathQuiz plugin is not loaded.", Color.red);
                return;
            }

            if (command.Length == 0)
            {
                UnturnedChat.Say(
                    caller,
                    MathQuizPlugin.Instance.TL("answer_usage", MathQuizPlugin.Instance.Configuration.Instance.Tag),
                    Color.yellow);
                return;
            }

            string answer = string.Join(" ", command);
            MathQuizPlugin.Instance.TryAnswer(caller, answer);
        }
    }
}
