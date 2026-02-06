using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Calculator.Tests
{
    [TestClass]
    public class InputParserTests
    {
        [TestMethod]
        public void TryParseExpression_ValidAddition_ReturnsTrueAndCorrectValues()
        {
            // Arrange
            string input = "5 + 3";

            // Act
            bool result = InputParser.TryParseExpression(input, out double a, out char operation, out double b);

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(5, a);
            Assert.AreEqual('+', operation);
            Assert.AreEqual(3, b);
        }

        [TestMethod]
        public void TryParseExpression_ValidSubtraction_ReturnsTrue()
        {
            // Arrange
            string input = "10 - 4.5";

            // Act
            bool result = InputParser.TryParseExpression(input, out double a, out char operation, out double b);

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(10, a);
            Assert.AreEqual('-', operation);
            Assert.AreEqual(4.5, b);
        }

        [TestMethod]
        public void TryParseExpression_ValidMultiplication_ReturnsTrue()
        {
            // Arrange
            string input = "2.5 * 3";

            // Act
            bool result = InputParser.TryParseExpression(input, out double a, out char operation, out double b);

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(2.5, a);
            Assert.AreEqual('*', operation);
            Assert.AreEqual(3, b);
        }

        [TestMethod]
        public void TryParseExpression_ValidDivision_ReturnsTrue()

        {
            // Arrange
            string input = "15 / 3";

            // Act
            bool result = InputParser.TryParseExpression(input, out double a, out char operation, out double b);

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(15, a);
            Assert.AreEqual('/', operation);
            Assert.AreEqual(3, b);
        }

        [TestMethod]
        public void TryParseExpression_ValidPower_ReturnsTrue()
        {
            // Arrange
            string input = "2 ^ 3";

            // Act
            bool result = InputParser.TryParseExpression(input, out double a, out char operation, out double b);

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(2, a);
            Assert.AreEqual('^', operation);
            Assert.AreEqual(3, b);
        }

        [TestMethod]
        public void TryParseExpression_ValidSquareRoot_ReturnsTrue()
        {
            // Arrange
            string input = "sqrt 16";

            // Act
            bool result = InputParser.TryParseExpression(input, out double a, out char operation, out double b);

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(16, a);
            Assert.AreEqual('√', operation);
            Assert.AreEqual(0, b);
        }

        [TestMethod]
        public void TryParseExpression_SquareRootWithSpaces_ReturnsTrue()
        {
            // Arrange
            string input = " sqrt 25 ";

            // Act
            bool result = InputParser.TryParseExpression(input, out double a, out char operation, out double b);

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(25, a);
            Assert.AreEqual('√', operation);
            Assert.AreEqual(0, b);
        }

        [TestMethod]
        public void TryParseExpression_InvalidFormat_ReturnsFalse()
        {
            // Arrange
            string input = "5 + ";

            // Act
            bool result = InputParser.TryParseExpression(input, out double a, out char operation, out double b);

            // Assert
            Assert.IsFalse(result);
        }


        [TestMethod]
        public void TryParseExpression_EmptyString_ReturnsFalse()
        {
            // Arrange
            string input = "";

            // Act
            bool result = InputParser.TryParseExpression(input, out double a, out char operation, out double b);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void TryParseExpression_NoOperator_ReturnsFalse()
        {
            // Arrange
            string input = "5 3";

            // Act
            bool result = InputParser.TryParseExpression(input, out double a, out char operation, out double b);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void ValidateInput_ValidExpression_ReturnsTrue()
        {
            // Arrange
            string[] validInputs = {
             "5 + 3",
             "10.5 - 2.3",
             "2 * 3.14",
             "15 / 3",
             "2 ^ 3",
             "sqrt 16",
             " sqrt 25 ",
             "exit",
             "EXIT",
             "quit",
             "q"
             };

            foreach (var input in validInputs)
            {
                // Act
                bool result = InputParser.ValidateInput(input);

                // Assert
                Assert.IsTrue(result, $"Input '{input}' should be valid");
            }
        }

        [TestMethod]
        public void ValidateInput_InvalidExpression_ReturnsFalse()
        {
            // Arrange
            string[] invalidInputs = {
            "5 +",
            "+ 3",
            "5 + 3 + 2",
            "sqrt",
            "sqrt 16 25",
            "5 $ 3",
            "abc",
            ""
            };

            foreach (var input in invalidInputs)
            {
                // Act
                bool result = InputParser.ValidateInput(input);

                // Assert
                Assert.IsFalse(result, $"Input '{input}' should be invalid");
            }
        }

        [TestMethod]
        public void ValidateInput_ValidDecimalNumbers_ReturnsTrue()
        {
            // Arrange
            string input = "3.14 * 2.71";

            // Act
            bool result = InputParser.ValidateInput(input);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void ValidateInput_NegativeNumbers_ReturnsTrue()
        {
            // Arrange
            string input = "-5 + 3";

            // Act
            bool result = InputParser.ValidateInput(input);

            // Assert
            Assert.IsFalse(result);
        }
    }
}
