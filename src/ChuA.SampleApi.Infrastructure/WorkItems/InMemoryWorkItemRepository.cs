// Copyright (c) 2026 Alvin Wilsen Chan Chua
// GitHub: chuaalvw-y
// Licensed under the Alvin Wilsen Chan Chua Proprietary Use-Only License.
// See LICENSE.txt in the project root for full license information.

using System.Collections.Concurrent;
using ChuA.SampleApi.Application.WorkItems;
using ChuA.SampleApi.Domain.WorkItems;

namespace ChuA.SampleApi.Infrastructure.WorkItems;

public sealed class InMemoryWorkItemRepository : IWorkItemRepository
{
    private readonly ConcurrentDictionary<Guid, WorkItem> _items = new();

    public Task<IReadOnlyCollection<WorkItem>> ListAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return Task.FromResult<IReadOnlyCollection<WorkItem>>(_items.Values.ToArray());
    }

    public Task<WorkItem?> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _items.TryGetValue(id, out var item);

        return Task.FromResult(item);
    }

    public Task SaveAsync(WorkItem workItem, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _items.AddOrUpdate(workItem.Id, workItem, (_, _) => workItem);

        return Task.CompletedTask;
    }
}
