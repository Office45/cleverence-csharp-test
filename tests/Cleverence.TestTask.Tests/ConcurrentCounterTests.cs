using Cleverence.TestTask.Core;
using Xunit;

namespace Cleverence.TestTask.Tests;

[Collection(nameof(CounterTestCollection))]
public class ConcurrentCounterTests
{
    public ConcurrentCounterTests() => Counter.Reset();

    [Fact]
    public void AddToCount_AccumulatesValue()
    {
        Counter.AddToCount(5);
        Counter.AddToCount(7);
        Assert.Equal(12, Counter.GetCount());
    }

    [Fact]
    public async Task ConcurrentWriters_DoNotLoseUpdates()
    {
        const int writers = 50;
        const int incrementsPerWriter = 1_000;

        var tasks = Enumerable.Range(0, writers).Select(_ => Task.Run(() =>
        {
            for (var i = 0; i < incrementsPerWriter; i++)
            {
                Counter.AddToCount(1);
            }
        }));

        await Task.WhenAll(tasks);

        Assert.Equal(writers * incrementsPerWriter, Counter.GetCount());
    }

    [Fact]
    public async Task ConcurrentReadersAndWriters_ReadValuesStayWithinBounds()
    {
        const int writers = 20;
        const int incrementsPerWriter = 500;
        var expectedTotal = writers * incrementsPerWriter;

        using var done = new CancellationTokenSource();

        // Readers run in parallel with writers; every observed value must be a
        // consistent (non-torn) snapshot between 0 and the final total.
        var readers = Enumerable.Range(0, 8).Select(_ => Task.Run(() =>
        {
            while (!done.IsCancellationRequested)
            {
                var observed = Counter.GetCount();
                Assert.InRange(observed, 0, expectedTotal);
            }
        }));

        var writerTasks = Enumerable.Range(0, writers).Select(_ => Task.Run(() =>
        {
            for (var i = 0; i < incrementsPerWriter; i++)
            {
                Counter.AddToCount(1);
            }
        }));

        await Task.WhenAll(writerTasks);
        done.Cancel();
        await Task.WhenAll(readers);

        Assert.Equal(expectedTotal, Counter.GetCount());
    }
}

[CollectionDefinition(nameof(CounterTestCollection), DisableParallelization = true)]
public sealed class CounterTestCollection;
