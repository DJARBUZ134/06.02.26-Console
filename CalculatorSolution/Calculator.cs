using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Calculator.Operations;

namespace Calculator
{
    public class Calculator
    {
        private readonly Dictionary<string, Operation> _operations = new Dictionary<string, Operation>();

        public Calculator()
        {
            // Добавляем стандартные операции
            AddOperation(new Addition());
            AddOperation(new Subtraction());
            AddOperation(new Multiplication());
            AddOperation(new Division());
            AddOperation(new Power());
            AddOperation(new SquareRoot());
        }
        public void AddOperation(Operation operation)
        {
            if (operation == null)
                throw new ArgumentNullException(nameof(operation));

            _operations[operation.Name] = operation;
        }

        public bool RemoveOperation(string operationName)
        {
            return _operations.Remove(operationName);
        }

        public List<string> GetAvailableOperations()
        {
            return _operations.Keys.ToList();
        }

        public Operation GetOperation(string operationName)
        {
            if (_operations.TryGetValue(operationName, out var operation))
                return operation;

            throw new KeyNotFoundException($"Операция '{operationName}' не найдена.");
        }

        public double Calculate(string operationName, double a, double b = 0)
        {
            var operation = GetOperation(operationName);
            return operation.Execute(a, b);
        }

        public double Calculate(char operationSymbol, double a, double b = 0)
        {
            var operation = _operations.Values.FirstOrDefault(op => op.Symbol == operationSymbol);

            if (operation == null)
                throw new KeyNotFoundException($"Операция с символом '{operationSymbol}' не найдена.");

            return operation.Execute(a, b);
        }
    }
}