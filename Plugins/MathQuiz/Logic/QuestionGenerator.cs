using System;

namespace MathQuiz.Logic
{
    public static class QuestionGenerator
    {
        private static readonly Random Random = new Random();

        public static bool Generate(Config config, out string expression, out int answer)
        {
            expression = string.Empty;
            answer = 0;

            int min = config.MinNumber;
            int max = config.MaxNumber;

            if (min <= 0)
            {
                min = 1;
            }

            if (max <= min)
            {
                max = min + 1;
            }

            var ops = new System.Collections.Generic.List<char>();

            if (config.UseAddition) ops.Add('+');
            if (config.UseSubtraction) ops.Add('-');
            if (config.UseMultiplication) ops.Add('*');
            if (config.UseDivision) ops.Add('/');

            if (ops.Count == 0)
            {
                ops.Add('+');
            }

            char op = ops[Random.Next(ops.Count)];

            int a;
            int b;

            if (op == '+')
            {
                a = Random.Next(min, max + 1);
                b = Random.Next(min, max + 1);
                answer = a + b;
                expression = a + " + " + b;
                return true;
            }

            if (op == '-')
            {
                a = Random.Next(min, max + 1);
                b = Random.Next(min, max + 1);
                if (b > a)
                {
                    int t = a;
                    a = b;
                    b = t;
                }

                answer = a - b;
                expression = a + " - " + b;
                return true;
            }

            if (op == '*')
            {
                a = Random.Next(min, max + 1);
                b = Random.Next(min, max + 1);
                answer = a * b;
                expression = a + " x " + b;
                return true;
            }

            int divisor = Random.Next(min, max + 1);
            if (divisor == 0)
                divisor = 1;

            int quotient = Random.Next(min, max + 1);
            int dividend = divisor * quotient;

            answer = quotient;
            expression = dividend + " / " + divisor;
            return true;
        }
    }
}
