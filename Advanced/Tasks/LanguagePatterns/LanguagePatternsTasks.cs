using System.Diagnostics;

namespace Advanced.Tasks.LanguagePatterns;

/// <summary>
/// Создавайте классы и рекорды в отдельном файле в папке LanguagePatterns
/// </summary>
public class LanguagePatternsTasks
{
    /// <summary>
    /// Задание 4.1: Создайте record Person с свойствами Name и Age.
    /// </summary>
    public record Person
    {
        public required string Name { get; set; }
        public int Age { get; set; }

        public void Deconstruct(out string name, out int age)
        {
            name = Name;
            age = Age;
        }
    }


    /// <summary>
    /// Задание 4.2: Создайте класс Product с init-only свойствами.
    /// </summary>
    public class Product
    {
        public int Id { get; init; }
        public decimal Price { get; init; }
        public bool IsAvailable { get; init; }
    }

    /// <summary>
    /// Задание 4.3: Используйте pattern matching для определения типа объекта.
    /// </summary>
    public string GetObjectType(object obj)
    {
        switch (obj)
        {
            case string s:
                return $"Объект является строкой '{s}'";
            case int n:
                return $"Объект является числом {n}";
            case bool b:
                return $"Объект является булевым значением {b}";
            default:
                return "Объект неизвестного типа";
        }
    }

    /// <summary>
    /// Задание 4.4: Используйте switch expression для вычисления стоимости доставки.
    /// </summary>
    public decimal CalculateShippingCost(string shippingType, decimal weight)
    {
        return shippingType switch
        {
            "Standard" => weight * 0.5m,
            "Express" => weight * 1.0m,
            "Priority" => weight * 1.5m,
            _ => throw new ArgumentOutOfRangeException(nameof(shippingType), "Неверный тип доставки")
        };
    }

    /// <summary>
    /// Задание 4.5: Создайте record и напишите код (в отдельном классе DemonstrateDeconstruction) использования деконструкции.
    /// </summary>
    public class DemonstrateDeconstruction
    {
        public void ShowDeconstruction()
        {
            var person = new Person
            {
                Name = "Иван",
                Age = 30
            };

            (string name, int age) = person;

            Console.WriteLine($"Имя: {name}, Возраст: {age}");
        }
    }

    /// <summary>
    /// Задание 4.6: Используйте property patterns класса Product для проверки условий.
    /// </summary>
    public string GetProductStatus(Product product)
    {
        return product switch
        {
            null => "Продукт отсутствует",
            { IsAvailable: true } when product.Price > 0 && product.Id != default => "Продукт доступен для покупки",
            { IsAvailable: false } => "Продукт временно недоступен",
            _ => "Ошибка статуса товара"
        };
    }
}