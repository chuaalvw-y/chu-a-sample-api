// Copyright (c) 2026 Alvin Wilsen Chan Chua
// GitHub: chuaalvw-y
// Licensed under the Alvin Wilsen Chan Chua Proprietary Use-Only License.
// See LICENSE.txt in the project root for full license information.

namespace ChuA.SampleApi.Domain.WorkItems;

public sealed class WorkItem
{
    public WorkItem(Guid id, string title, string? description, DateTimeOffset createdAtUtc)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Work item id is required.", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Work item title is required.", nameof(title));
        }

        Id = id;
        Title = title.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        CreatedAtUtc = createdAtUtc;
        Status = WorkItemStatus.Open;
    }

    public Guid Id { get; }

    public string Title { get; }

    public string? Description { get; }

    public WorkItemStatus Status { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; }

    public DateTimeOffset? CompletedAtUtc { get; private set; }

    public void Complete(DateTimeOffset completedAtUtc)
    {
        if (Status == WorkItemStatus.Completed)
        {
            return;
        }

        Status = WorkItemStatus.Completed;
        CompletedAtUtc = completedAtUtc;
    }
}
