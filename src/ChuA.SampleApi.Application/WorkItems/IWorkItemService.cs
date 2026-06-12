// Copyright (c) 2026 Alvin Wilsen Chan Chua
// GitHub: chuaalvw-y
// Licensed under the Alvin Wilsen Chan Chua Proprietary Use-Only License.
// See LICENSE.txt in the project root for full license information.

using ChuA.SampleApi.Application.Common;

namespace ChuA.SampleApi.Application.WorkItems;

public interface IWorkItemService
{
    Task<IReadOnlyCollection<WorkItemResponse>> ListAsync(CancellationToken cancellationToken);

    Task<WorkItemResponse?> GetAsync(Guid id, CancellationToken cancellationToken);

    Task<OperationResult<WorkItemResponse>> CreateAsync(CreateWorkItemRequest request, CancellationToken cancellationToken);

    Task<OperationResult<WorkItemResponse>> CompleteAsync(Guid id, CancellationToken cancellationToken);
}
