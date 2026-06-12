// Copyright (c) 2026 Alvin Wilsen Chan Chua
// GitHub: chuaalvw-y
// Licensed under the Alvin Wilsen Chan Chua Proprietary Use-Only License.
// See LICENSE.txt in the project root for full license information.

using ChuA.SampleApi.Application.Common;
using ChuA.SampleApi.Domain.WorkItems;

namespace ChuA.SampleApi.Application.WorkItems;

public sealed class WorkItemService : IWorkItemService
{
    private const int MaxTitleLength = 120;
    private readonly IClock _clock;
    private readonly IWorkItemRepository _repository;

    public WorkItemService(IWorkItemRepository repository, IClock clock)
    {
        _repository = repository;
        _clock = clock;
    }

    public async Task<IReadOnlyCollection<WorkItemResponse>> ListAsync(CancellationToken cancellationToken)
    {
        var items = await _repository.ListAsync(cancellationToken);

        return items
            .OrderByDescending(item => item.CreatedAtUtc)
            .Select(ToResponse)
            .ToArray();
    }

    public async Task<WorkItemResponse?> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var item = await _repository.GetAsync(id, cancellationToken);

        return item is null ? null : ToResponse(item);
    }

    public async Task<OperationResult<WorkItemResponse>> CreateAsync(CreateWorkItemRequest request, CancellationToken cancellationToken)
    {
        var validationError = Validate(request);
        if (validationError is not null)
        {
            return OperationResult<WorkItemResponse>.Failure(validationError);
        }

        var item = new WorkItem(Guid.NewGuid(), request.Title, request.Description, _clock.UtcNow);
        await _repository.SaveAsync(item, cancellationToken);

        return OperationResult<WorkItemResponse>.Success(ToResponse(item));
    }

    public async Task<OperationResult<WorkItemResponse>> CompleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var item = await _repository.GetAsync(id, cancellationToken);
        if (item is null)
        {
            return OperationResult<WorkItemResponse>.Failure("Work item was not found.");
        }

        item.Complete(_clock.UtcNow);
        await _repository.SaveAsync(item, cancellationToken);

        return OperationResult<WorkItemResponse>.Success(ToResponse(item));
    }

    private static string? Validate(CreateWorkItemRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return "Title is required.";
        }

        if (request.Title.Trim().Length > MaxTitleLength)
        {
            return $"Title must be {MaxTitleLength} characters or fewer.";
        }

        return null;
    }

    private static WorkItemResponse ToResponse(WorkItem item)
    {
        return new WorkItemResponse(
            item.Id,
            item.Title,
            item.Description,
            item.Status.ToString(),
            item.CreatedAtUtc,
            item.CompletedAtUtc);
    }
}
