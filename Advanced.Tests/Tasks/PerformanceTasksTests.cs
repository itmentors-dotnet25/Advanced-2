using Advanced.Tasks;

namespace Advanced.Tests.Tasks;

using Xunit;

public class PerformanceTasksTests
{
    private readonly PerformanceTasks _tasks = new();

    [Fact]
    public void ReverseArray_ShouldReverseArrayInPlace()
    {
        var array = new[] { 1, 2, 3, 4, 5 };

        _tasks.ReverseArray(array);

        Assert.Equal(new[] { 5, 4, 3, 2, 1 }, array);
    }

    [Fact]
    public void SumArray_ShouldCalculateSum()
    {
        var span = new Span<int>(new[] { 1, 2, 3, 4, 5 });

        var result = _tasks.SumArray(span);

        Assert.Equal(15, result);
    }

    [Fact]
    public void BoxUnbox_ShouldWorkCorrectly()
    {
        var boxed = _tasks.BoxValue(42);
        var unboxed = _tasks.UnboxValue(boxed);

        Assert.Equal(42, unboxed);
    }
}