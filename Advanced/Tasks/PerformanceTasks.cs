namespace Advanced.Tasks;

public class PerformanceTasks
{
    /// <summary>
    /// Задание 3.1: Напишите метод, который реверсирует массив using Span.
    /// </summary>
    public void ReverseArray<T>(T[] array)
    {
        if (array == null || array.Length <= 1) return;

        Span<T> span = array.AsSpan();
        span.Reverse();
    } 

    /// <summary>
    /// Задание 3.2: Напишите метод, который суммирует элементы массива using Span.
    /// </summary>
    public int SumArray(Span<int> span)
    {

        int sum = 0;
        for (int i = 0; i < span.Length; i++)
        {
            sum += span[i];
        }
        return sum;
    }

    /// <summary>
    /// Задание 3.3: Напишите метод, который демонстрирует boxing/unboxing.
    /// </summary>
    public object BoxValue(int value)
    {
        return value;
    }

    public int UnboxValue(object value)
    {
        return (int)value;
    }
}