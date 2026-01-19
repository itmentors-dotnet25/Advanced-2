using Advanced.Tasks;

namespace Advanced.Tests.Tasks;

using Xunit;

public class GenericsTasksTests
{
    private readonly GenericsTasks _tasks = new();

    [Fact]
    public void GetFirstElement_ShouldReturnFirstElement()
    {
        var numbers = new List<int> { 1, 2, 3 };

        var result = _tasks.GetFirstElement(numbers);

        Assert.Equal(1, result);
    }

    [Fact]
    public void GetFirstElement_ShouldReturnDefaultForEmptyCollection()
    {
        var empty = new List<int>();

        var result = _tasks.GetFirstElement(empty);

        Assert.Equal(0, result);
    }

    [Fact]
    public void Filter_ShouldFilterCollectionByPredicate()
    {
        var numbers = new List<int> { 1, 2, 3, 4, 5 };

        var result = _tasks.Filter(numbers, x => x % 2 == 0);

        Assert.Equal(new[] { 2, 4 }, result);
    }

    [Fact]
    public void Swap_ShouldSwapValues()
    {
        int a = 5, b = 10;

        _tasks.Swap(ref a, ref b);

        Assert.Equal(10, a);
        Assert.Equal(5, b);
    }
}