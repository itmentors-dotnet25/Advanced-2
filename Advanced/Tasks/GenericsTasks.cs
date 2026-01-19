namespace Advanced.Tasks;

public class GenericsTasks
{
    /// <summary>
    /// Задание 1.1: Напишите generic метод, который возвращает первый элемент коллекции.
    /// Если коллекция пустая, возвращает default значение типа.
    /// В каждом задании используйте async/await.
    /// </summary>
    public T? GetFirstElement<T>(IEnumerable<T> collection)
    {
        if (collection.Any())
        {
            return collection.First();
        }
        else
        {
            return default;
        }
    }

    /// <summary>
    /// Задание 1.2: Напишите generic метод, который фильтрует коллекцию по предикату.
    /// </summary>
    public IEnumerable<T> Filter<T>(IEnumerable<T> collection, Func<T, bool> predicate)
    {
        foreach (var item in collection)
        {
            if (predicate(item))
                yield return item;
        }
    }

    /// <summary>
    /// Задание 1.3: Напишите generic метод для обмена значений двух переменных.
    /// </summary>
    public void Swap<T>(ref T a, ref T b)
    {
        T temp = a;

        a = b;

        b = temp;
    }

    /// <summary>
    /// Задание 1.4: Создайте generic интерфейс IComparable с методом CompareTo.
    /// </summary>
    public interface IComparable<T>
    {
        T CompareTo(T other);
    }
}