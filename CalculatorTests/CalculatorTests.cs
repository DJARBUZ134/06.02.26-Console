using Calculator.Operations;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace CalculatorTests
{
    [TestClass]
    public class CalculatorTests
    {
        private Calculator.Calculator _calculator;

        [TestInitialize]
        public void Setup()
        {
            _calculator = new Calculator.Calculator();
        }

        [TestMethod]
        public void Calculator_Constructor_AddsDefaultOperations()
        {
            // Act
            var operations = _calculator.GetAvailableOperations();

            // Assert
            Assert.IsTrue(operations.Contains("Сложение"));
            ///
        }

        [TestMethod]
        public void AddOperation_ValidOperation_AddsSuccessfully()
        {
            // Arrange
            var customOperation = new TestOperation();

            // Act
            _calculator.AddOperation(customOperation);
            var operations = _calculator.GetAvailableOperations();

            // Assert
            Assert.IsTrue(operations.Contains("Тестовая операция"));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void AddOperation_NullOperation_ThrowsException()
        {
            // Act
            _calculator.AddOperation(null);
        }

        [TestMethod]
        public void RemoveOperation_ExistingOperation_ReturnsTrue()
        {
            // Act
            var result = _calculator.RemoveOperation("Сложение");

            // Assert
            Assert.IsTrue(result);
            Assert.IsFalse(_calculator.GetAvailableOperations().Contains("Сложение"));
        }

        [TestMethod]
        public void RemoveOperation_NonExistingOperation_ReturnsFalse()
        {
            // Act
            var result = _calculator.RemoveOperation("Несуществующая операция");


            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Calculate_Addition_ReturnsCorrectResult()
        {
            // Act
            var result = _calculator.Calculate("Сложение", 5, 3);

            // Assert
            Assert.AreEqual(8, result);
        }

        [TestMethod]
        public void Calculate_BySymbol_Addition_ReturnsCorrectResult()
        {
            // Act
            var result = _calculator.Calculate('+', 5, 3);

            // Assert
            Assert.AreEqual(8, result);
        }

        [TestMethod]
        [ExpectedException(typeof(KeyNotFoundException))]
        public void Calculate_NonExistingOperation_ThrowsException()
        {
            // Act
            _calculator.Calculate("Несуществующая операция", 5, 3);
        }

        [TestMethod]
        [ExpectedException(typeof(KeyNotFoundException))]
        public void Calculate_BySymbol_NonExistingSymbol_ThrowsException()
        {
            // Act
            _calculator.Calculate('$', 5, 3);
        }

        [TestMethod]
        public void GetOperation_ExistingOperation_ReturnsOperation()
        {
            // Act
            var operation = _calculator.GetOperation("Сложение");

            // Assert
            Assert.IsNotNull(operation);
            Assert.AreEqual("Сложение", operation.Name);
            Assert.AreEqual('+', operation.Symbol);
        }

        [TestMethod]
        [ExpectedException(typeof(KeyNotFoundException))]
        public void GetOperation_NonExistingOperation_ThrowsException()
        {
            // Act
            _calculator.GetOperation("Несуществующая операция");
        }

        // Вспомогательный класс для тестирования
        private class TestOperation : Operation
        {

            public override string Name => "Тестовая операция";
            public override char Symbol => '?';

            public override double Execute(double a, double b = 0)
            {
                return a + b + 1;
            }
        }
    }
}
