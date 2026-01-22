namespace Advanced.Tasks;

public class AsyncTasks
{
    /// <summary>
    /// Задание 2.1: Напишите асинхронный метод, который имитирует загрузку данных.
    /// Используйте Task.Delay для имитации задержки.
    /// </summary>
    /// <param name="cancellationToken"></param>
    public async Task<string> LoadDataAsync(CancellationToken cancellationToken = default)
    {
        await Task.Delay(5000, cancellationToken);

        cancellationToken.ThrowIfCancellationRequested();

        return "Data is loaded";
    }

    /// <summary>
    /// Задание 2.2: Напишите асинхронный метод, который загружает данные с тайм-аутом.
    /// Если операция превышает timeout, бросает TimeoutException.
    /// </summary>
    public async Task<string> LoadDataWithTimeoutAsync(TimeSpan timeout)
    {
        using var cts = new CancellationTokenSource(timeout);

        try
        {
            return await LoadDataAsync(cts.Token);
        }
        catch (OperationCanceledException) when (cts.Token.IsCancellationRequested)
        {
            throw new TimeoutException($"Timeout of {timeout} seconds exceeded");
        }
    }

    /// <summary>
    /// Задание 2.3: Напишите метод, который выполняет несколько асинхронных операций параллельно
    /// и возвращает результат, когда все завершатся.
    /// </summary>
    public async Task<string[]> ExecuteParallelAsync(IEnumerable<Task<string>> tasks)
    {
        ArgumentNullException.ThrowIfNull(tasks);

        return await Task.WhenAll(tasks);
    }

    /// <summary>
    /// Задание 2.4: Напишите метод, который поддерживает отмену операции через CancellationToken.
    /// </summary>
    public async Task<string> LoadDataWithCancellationAsync(CancellationToken cancellationToken = default)
    {
        await Task.Delay(5000, cancellationToken);

        cancellationToken.ThrowIfCancellationRequested();

        return "Success";
    }

    /// <summary>
    /// Задание 2.5: Напишите метод, который использует ConfigureAwait(false) для избежания deadlock.
    /// </summary>
    public async Task<string> LoadDataConfigureAwaitAsync()
    {
        await Task.Delay(5000).ConfigureAwait(false);
    
        return "Success";
    }
}