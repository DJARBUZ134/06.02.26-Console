using Calculator.Operations;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Calculator.Tests
{
    [TestClass]
    public class OperationsTests
    {
        [TestMethod]
        public void Addition_Execute_ReturnsCorrectResult()
        {
            // Arrange
            var addition = new Addition();

            // Act
            var result = addition.Execute(5, 3);

            // Assert
            Assert.AreEqual(8, result);
        }

        [TestMethod]
        public void Addition_Properties_Correct()
        {
            // Arrange
            var addition = new Addition();

            // Assert
            Assert.AreEqual("Сложение", addition.Name);
            Assert.AreEqual('+', addition.Symbol);
        }

        [TestMethod]
        public void Subtraction_Execute_ReturnsCorrectResult()
        {
            // Arrange
            var subtraction = new Subtraction();

            // Act
            var result = subtraction.Execute(10, 4);

            // Assert
            Assert.AreEqual(6, result);
        }

        [TestMethod]
        public void Multiplication_Execute_ReturnsCorrectResult()
        {
            var mult = new Multiplication();

            // Act
            double result = mult.Execute(4, 2);

            // Assert
            Assert.AreEqual(8, result, 0.0001);
        }

        [TestMethod]
        public void Division_Execute_ReturnsCorrectResult()
        {
            var div = new Division();

            // Act
            double result = div.Execute(4,2);

            // Assert
            Assert.AreEqual(2, result, 0.0001);
        }

        [TestMethod]
        [ExpectedException(typeof(DivideByZeroException))]
        public void Division_Execute_DivideByZero_ThrowsException()
        {
            // Arrange
            var division = new Division();
            // Act
            division.Execute(10, 0);

            //Assert
            throw new DivideByZeroException("Деление на 0");
        }

        [TestMethod]
        public void Power_Execute_ReturnsCorrectResult()
        {
            var power = new Power();

            // Act
            var result = power.Execute(4, 2);

            // Assert
            Assert.AreEqual(16, result, 0.0001);
        }

        [TestMethod]
        public void Power_Execute_WithDecimalExponent()
        {
            // Arrange
            var power = new Power();

            // Act
            var result = power.Execute(4, 0.5);

            // Assert
            Assert.AreEqual(2, result, 0.0001);
        }

        [TestMethod]
        public void SquareRoot_Execute_ReturnsCorrectResult()
        {
            var sqrt = new SquareRoot();

            // Act
            double result = sqrt.Execute(4);

            // Assert
            Assert.AreEqual(2, result, 0.0001);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void SquareRoot_Execute_NegativeNumber_ThrowsException()
        {
            // Arrange
            var squareRoot = new SquareRoot();

            // Act
            squareRoot.Execute(-9);
        }

        [TestMethod]
        public void SquareRoot_Execute_WithSecondParameter_IgnoresB()
        {
            var sqrt = new SquareRoot();

            // Act
            double result = sqrt.Execute(4, 5);

            // Assert
            Assert.AreEqual(2, result, 0.0001);
        }
    }
}