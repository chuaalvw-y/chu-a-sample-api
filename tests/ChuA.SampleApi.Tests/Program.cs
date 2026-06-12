// Copyright (c) 2026 Alvin Wilsen Chan Chua
// GitHub: chuaalvw-y
// Licensed under the Alvin Wilsen Chan Chua Proprietary Use-Only License.
// See LICENSE.txt in the project root for full license information.

using ChuA.SampleApi.Application.Common;
using ChuA.SampleApi.Application.WorkItems;
using ChuA.SampleApi.Infrastructure.WorkItems;

var tests = new TestRunner();

await tests.RunAsync("Create work item validates title", async () =>
{
    var service = CreateService();

    var result = await service.CreateAsync(new CreateWorkItemRequest(" ", null), CancellationToken.None);

    Assert.False(result.Succeeded, "Blank title should fail.");
    Assert.Equal("Title is required.", result.Error, "Validation message should match.");
});

await tests.RunAsync("Create and get work item", async () =>
{
    var service = CreateService();

    var result = await service.CreateAsync(new CreateWorkItemRequest("Review sample API", "Check public-safe structure."), CancellationToken.None);
    var loaded = await service.GetAsync(result.Value!.Id, CancellationToken.None);

    Assert.True(result.Succeeded, "Create should succeed.");
    Assert.NotNull(loaded, "Created item should be loadable.");
    Assert.Equal("Review sample API", loaded!.Title, "Title should match.");
    Assert.Equal("Open", loaded.Status, "New item should be open.");
});

await tests.RunAsync("Complete work item changes status", async () =>
{
    var service = CreateService();

    var created = await service.CreateAsync(new CreateWorkItemRequest("Finish docs", null), CancellationToken.None);
    var completed = await service.CompleteAsync(created.Value!.Id, CancellationToken.None);

    Assert.True(completed.Succeeded, "Complete should succeed.");
    Assert.Equal("Completed", completed.Value!.Status, "Status should be completed.");
    Assert.NotNull(completed.Value.CompletedAtUtc, "Completed timestamp should be set.");
});

await tests.RunAsync("Complete missing work item fails clearly", async () =>
{
    var service = CreateService();

    var result = await service.CompleteAsync(Guid.NewGuid(), CancellationToken.None);

    Assert.False(result.Succeeded, "Completing a missing item should fail.");
    Assert.Equal("Work item was not found.", result.Error, "Missing item message should match.");
});

tests.Complete();

static WorkItemService CreateService()
{
    return new WorkItemService(new InMemoryWorkItemRepository(), new FixedClock());
}

internal sealed class FixedClock : IClock
{
    public DateTimeOffset UtcNow => new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
}

internal sealed class TestRunner
{
    private int _count;

    public async Task RunAsync(string name, Func<Task> test)
    {
        await test();
        _count++;
        Console.WriteLine($"PASS: {name}");
    }

    public void Complete()
    {
        Console.WriteLine($"{_count} tests passed.");
    }
}

internal static class Assert
{
    public static void True(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }

    public static void False(bool condition, string message)
    {
        True(!condition, message);
    }

    public static void NotNull(object? value, string message)
    {
        True(value is not null, message);
    }

    public static void Equal<T>(T expected, T actual, string message)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
        {
            throw new InvalidOperationException($"{message} Expected '{expected}', got '{actual}'.");
        }
    }
}
