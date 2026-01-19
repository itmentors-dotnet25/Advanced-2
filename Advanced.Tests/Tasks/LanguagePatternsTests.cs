using Xunit;
using Advanced.Tasks.LanguagePatterns;

namespace Advanced.Tests.LanguagePatterns
{
    public class LanguagePatternsTests
    {
        private readonly LanguagePatternsTasks _tasks;

        public LanguagePatternsTests() =>
            _tasks = new LanguagePatternsTasks();

        [Fact]
        public void TestPersonRecord()
        {
            // Arrange
            var person = new LanguagePatternsTasks.Person
            {
                Name = "Алексей",
                Age = 28
            };

            // Act & Assert
            Assert.Equal("Алексей", person.Name);
            Assert.Equal(28, person.Age);
        }

        [Fact]
        public void TestPersonDeconstruction()
        {
            // Arrange
            var person = new LanguagePatternsTasks.Person
            {
                Name = "Анна",
                Age = 35
            };

            // Act
            (var name, var age) = person;

            // Assert
            Assert.Equal("Анна", name);
            Assert.Equal(35, age);
        }

        [Fact]
        public void TestProductInitOnlyProperties()
        {
            // Arrange
            var product = new LanguagePatternsTasks.Product
            {
                Id = 1,
                Price = 100.5m,
                IsAvailable = true
            };

            // Act & Assert
            Assert.Equal(1, product.Id);
            Assert.Equal(100.5m, product.Price);
            Assert.True(product.IsAvailable);
        }

        [Theory]
        [InlineData("TestString")]
        [InlineData(42)]
        [InlineData(true)]
        public void TestGetObjectType(object input)
        {
            // Act
            var result = _tasks.GetObjectType(input);

            // Assert
            if (input is string str)
                Assert.Contains(str, result);
            else if (input is int num)
                Assert.Contains(num.ToString(), result);
            else if (input is bool booleanValue)
                Assert.Contains(booleanValue.ToString().ToLower(), result.ToLower());
        }

        [Theory]
        [InlineData("Standard", 10, 5)]
        [InlineData("Express", 10, 10)]
        [InlineData("Priority", 10, 15)]
        public void TestCalculateShippingCost(string type, decimal weight, decimal expectedCost)
        {
            // Act
            var cost = _tasks.CalculateShippingCost(type, weight);

            // Assert
            Assert.Equal(expectedCost, cost);
        }

        [Fact]
        public void TestCalculateShippingCostWithInvalidType()
        {
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => _tasks.CalculateShippingCost("Unknown", 1));
        }

        [Theory]
        [InlineData("Продукт отсутствует")]
        [InlineData("Продукт доступен для покупки")]
        [InlineData("Продукт временно недоступен")]
        public void TestGetProductStatus(string expectedResult)
        {
            // Arranging
            LanguagePatternsTasks.Product product = null;
            if (expectedResult == "Продукт доступен для покупки")
            {
                product = new LanguagePatternsTasks.Product
                {
                    IsAvailable = true,
                    Price = 100,
                    Id = 1
                };
            }
            else if (expectedResult == "Продукт временно недоступен")
            {
                product = new LanguagePatternsTasks.Product
                {
                    IsAvailable = false
                };
            }

            var result = _tasks.GetProductStatus(product);

            Assert.Equal(expectedResult, result);
        }
    }
}