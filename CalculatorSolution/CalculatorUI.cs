using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using Calculator.Operations;
namespace Calculator
{
    public class CalculatorUI
    {
        private readonly Calculator _calculator;
        private readonly List<string> _history = new List<string>();

        public CalculatorUI(Calculator calculator)
        {
            _calculator = calculator ?? throw new ArgumentNullException(nameof(calculator));
        }

        public void DisplayMenu()
        {
            Console.WriteLine("=== КАЛЬКУЛЯТОР ===");
            Console.WriteLine("Доступные операции:");

            var operations = _calculator.GetAvailableOperations();
            foreach (var opName in operations)
            {
                var operation = _calculator.GetOperation(opName);
                Console.WriteLine($" {operation.Name} ({operation.Symbol})");
            }

            Console.WriteLine("\nПримеры ввода:");
            Console.WriteLine(" 5 + 3");
            Console.WriteLine(" 10.5 * 2");
            Console.WriteLine(" sqrt 16");
            Console.WriteLine(" 2 ^ 3");
            Console.WriteLine("\nВведите 'exit' для выхода");
            Console.WriteLine(new string('=', 40));
        }

        public void Run()
        {
            DisplayMenu();

            while (true)
            {
                Console.Write("\nВведите выражение: ");
                string input = Console.ReadLine().Trim();

                if (string.IsNullOrEmpty(input))
                    continue;

                // Проверка на выход
                if (input.Equals("exit", StringComparison.OrdinalIgnoreCase) ||
                input.Equals("quit", StringComparison.OrdinalIgnoreCase) ||
                input.Equals("q", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Выход из программы.");
                    break;
                }

                // Проверка на history
                if (input.Equals("history", StringComparison.OrdinalIgnoreCase) ||
                input.Equals("h", StringComparison.OrdinalIgnoreCase))
                {
                    DisplayHistory();
                    continue;
                }

                try
                {
                    if (!InputParser.ValidateInput(input))
                    {
                        Console.WriteLine("Ошибка: Некорректный ввод. Пожалуйста, проверьте формат.");
                        continue;
                    }

                    if (input.StartsWith("sqrt", StringComparison.OrdinalIgnoreCase))
                    {
                        HandleSquareRoot(input);
                    }
                    else
                    {
                        HandleBinaryOperation(input);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
        }

        private void HandleSquareRoot(string input)
        {
            var parts = input.Split(' ', (char)StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2)
                throw new ArgumentException("Некорректный формат для квадратного корня.");

            if (!double.TryParse(parts[1], NumberStyles.Any, CultureInfo.InvariantCulture, out double number))
                throw new ArgumentException("Некорректное число для квадратного корня.");

            double result = _calculator.Calculate("Квадратный корень", number);
            DisplayResult(result);

            _history.Add($"√{number} = {result}");
        }

        private void HandleBinaryOperation(string input)
        {
            if (!InputParser.TryParseExpression(input, out double a, out char operationSymbol, out double b))
                throw new ArgumentException("Невозможно разобрать выражение.");

            double result = _calculator.Calculate(operationSymbol, a, b);
            DisplayResult(result);

            _history.Add($"{a} {operationSymbol} {b} = {result}");
        }

        public void DisplayResult(double result)
        {
            Console.WriteLine($"Результат: {result}");
        }

        private void DisplayHistory()
        {
            if (_history.Count == 0)
            {
                Console.WriteLine("История пуста.");
                return;
            }

            Console.WriteLine("\n=== ИСТОРИЯ ВЫЧИСЛЕНИЙ ===");
            for (int i = 0; i < _history.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {_history[i]}");
            }
            Console.WriteLine(new string('=', 40));
        }
    }
}
