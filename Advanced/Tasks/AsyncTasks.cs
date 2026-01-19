namespace Advanced.Tasks;

public class AsyncTasks
{
    /// <summary>
    /// Задание 2.1: Напишите асинхронный метод, который имитирует загрузку данных.
    /// Используйте Task.Delay для имитации задержки.
    /// </summary>
    public async Task<string> LoadDataAsync()
    {
        await Task.Delay(2000); // Имитируем задержку в 2 секунды

        return "Данные успешно загружены!";
    }

    /// <summary>
    /// Задание 2.2: Напишите асинхронный метод, который загружает данные с тайм-аутом.
    /// Если операция превышает timeout, бросает TimeoutException.
    /// </summary>
    public async Task<string> LoadDataWithTimeoutAsync(TimeSpan timeout)
    {
        var loadTask = LoadDataAsync();
        var delayTask = Task.Delay(timeout);

        var completedTask = await Task.WhenAny(loadTask, delayTask);

        if (completedTask == loadTask)
        {
            return await loadTask.ConfigureAwait(false);
        }
        else
        {
            throw new TimeoutException("Загрузка данных превысила отведённое время.");
        }
    }

    /// <summary>
    /// Задание 2.3: Напишите метод, который выполняет несколько асинхронных операций параллельно
    /// и возвращает результат, когда все завершатся.
    /// </summary>
    public async Task<string[]> ExecuteParallelAsync(IEnumerable<Task<string>> tasks) // принимает список задач
    {
        return await Task.WhenAll(tasks);
    }

    /// <summary>
    /// Задание 2.4: Напишите метод, который поддерживает отмену операции через CancellationToken.
    /// </summary>
    public async Task<string> LoadDataWithCancellationAsync(CancellationToken cancellationToken)
    {
        try
        {
            cancellationToken.ThrowIfCancellationRequested();

            await Task.Delay(3000, cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            return "Данные успешно загружены";
        }
        catch (OperationCanceledException)
        {
            throw new OperationCanceledException("Операция загрузки данных была отменена");
        }
    }

    /// <summary>
    /// Задание 2.5: Напишите метод, который использует ConfigureAwait(false) для избежания deadlock.
    /// </summary>
    public async Task<string> LoadDataConfigureAwaitAsync()
    {
        await Task.Delay(2000).ConfigureAwait(false);

        return "Данные успешно загружены";
    }
}