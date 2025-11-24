using System;
using Rocket.Core.Logging;

namespace MathQuiz.Logic
{
    public static class QuestionGenerator
    {
        private static readonly Random random = new Random();

        public static bool Generate(Config config, out string expression, out int answer)
        {
            expression = string.Empty;
            answer = 0;

            try
            {
                int a = random.Next(1, 50);
                int b = random.Next(1, 50);
                int op = random.Next(0, 4);

                switch (op)
                {
                    case 0:
                        expression = a + " + " + b;
                        answer = a + b;
                        return true;

                    case 1:
                        expression = a + " - " + b;
                        answer = a - b;
                        return true;

                    case 2:
                        expression = a + " x " + b;
                        answer = a * b;
                        return true;

                    case 3:
                        // divide
                        b = random.Next(1, 10);
                        int result = random.Next(1, 10);
                        a = result * b;
                        expression = a + " / " + b;
                        answer = result;
                        return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                Logger.LogError("[MathQuiz][QuestionGenerator] Error generating question: " + ex.Message);
                return false;
            }
        }
    }
}
