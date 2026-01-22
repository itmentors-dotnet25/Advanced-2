namespace Advanced.Tasks.LanguagePatterns;

/// <summary>
/// Создавайте классы и рекорды в отдельном файле в папке LanguagePatterns
/// </summary>
public class LanguagePatternsTasks
{
    /// <summary>
    /// Задание 4.1: Создайте record Person с свойствами Name и Age.
    /// </summary>
    

    /// <summary>
    /// Задание 4.2: Создайте класс Product с init-only свойствами.
    /// </summary>
    

    /// <summary>
    /// Задание 4.3: Используйте pattern matching для определения типа объекта.
    /// </summary>
    public string GetObjectType(object obj)
    {
        return obj switch
        {
            null => "null",
            bool => "bool",
            int => "int",
            float => "float",
            double => "double",
            string => "string",
            DateTime => "DateTime",
            _ => "unknown"
        };
    }

    /// <summary>
    /// Задание 4.4: Используйте switch expression для вычисления стоимости доставки.
    /// </summary>
    public decimal CalculateShippingCost(string shippingType, decimal weight)
    {
        return shippingType?.ToLowerInvariant() switch
        {
            "standard" => Math.Max(5m, weight * 1.5m),
            "express" => Math.Max(10m, weight * 2.5m),
            _ => throw new ArgumentException($"Unknown shipping type: {shippingType}", nameof(shippingType))
        };
    }

    /// <summary>
    /// Задание 4.5: Создайте record и напишите код (в отдельном классе DemonstrateDeconstruction) использования деконструкции.
    /// </summary>
    

    /// <summary>
    /// Задание 4.6: Используйте property patterns класса Product для проверки условий.
    /// </summary>
    public string GetProductStatus(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);
        
        return product switch
        {
            { Price: <= 0 } => "Negative price",
            { Price: > 100000 } => "Expensive price",
            _ when product.Name.Contains("milk", StringComparison.OrdinalIgnoreCase)
                => "It's milk",
            _ => "Unknown"
        };
    }
}