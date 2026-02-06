using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace Calculator
{
    public static class InputParser
    {
        public static bool TryParseExpression(string input, out double a, out char operation, out double b)
        {
            a = 0;
            b = 0;
            operation = '\0';

            if (string.IsNullOrWhiteSpace(input))
                return false;

            input = input.Trim();

            // Обработка унарных операций (например, sqrt 16)
            if (input.StartsWith("sqrt", StringComparison.OrdinalIgnoreCase))
            {
                operation = '√';
                var parts = input.Split(' ', (char)StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 2 || !double.TryParse(parts[1], NumberStyles.Any, CultureInfo.InvariantCulture,
               out a))
                    return false;

                b = 0;
                return true;
            }

            // Поиск оператора в строке
            int opIndex = -1;
            for (int i = 0; i < input.Length; i++)
            {
                if ("+-*/^".Contains(input[i]))
                {
                    opIndex = i;
                    break;
                }
            }

            if (opIndex == -1)
                return false;

            operation = input[opIndex];

            var leftPart = input.Substring(0, opIndex).Trim();
            var rightPart = input.Substring(opIndex + 1).Trim();

            if (!double.TryParse(leftPart, NumberStyles.Any, CultureInfo.InvariantCulture, out a) ||
            !double.TryParse(rightPart, NumberStyles.Any, CultureInfo.InvariantCulture, out b))
                return false;

            return true;
        }

        public static bool ValidateInput(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return false;

            // Проверка на команду выхода
            if (input.Equals("exit", StringComparison.OrdinalIgnoreCase) ||
            input.Equals("quit", StringComparison.OrdinalIgnoreCase) ||
            input.Equals("q", StringComparison.OrdinalIgnoreCase))
                return true;

            // Проверка на унарную операцию sqrt
            if (input.StartsWith("sqrt", StringComparison.OrdinalIgnoreCase))
            {
                var parts = input.Split(' ', (char)StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != 2)
                    return false;

                return double.TryParse(parts[1], NumberStyles.Any, CultureInfo.InvariantCulture, out _);
            }

            // Проверка бинарных операций
            int operatorCount = 0;
            foreach (char c in input)
            {
                if ("+-*/^".Contains(c))
                    operatorCount++;
            }

            if (operatorCount != 1)
                return false;

            // Разделение на части и проверка чисел
            foreach (char op in "+-*/^")
            {
                if (input.Contains(op))
                {
                    var parts = input.Split(op);
                    if (parts.Length != 2)
                        return false;

                    return double.TryParse(parts[0].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out _)
                   &&
                    double.TryParse(parts[1].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out _);
                }
            }

            return false;
        }
    }
}
