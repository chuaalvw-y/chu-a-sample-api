// Copyright (c) 2026 Alvin Wilsen Chan Chua
// GitHub: chuaalvw-y
// Licensed under the Alvin Wilsen Chan Chua Proprietary Use-Only License.
// See LICENSE.txt in the project root for full license information.

using ChuA.SampleApi.Domain.WorkItems;

namespace ChuA.SampleApi.Application.WorkItems;

public interface IWorkItemRepository
{
    Task<IReadOnlyCollection<WorkItem>> ListAsync(CancellationToken cancellationToken);

    Task<WorkItem?> GetAsync(Guid id, CancellationToken cancellationToken);

    Task SaveAsync(WorkItem workItem, CancellationToken cancellationToken);
}
