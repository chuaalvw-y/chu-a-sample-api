// Copyright (c) 2026 Alvin Wilsen Chan Chua
// GitHub: chuaalvw-y
// Licensed under the Alvin Wilsen Chan Chua Proprietary Use-Only License.
// See LICENSE.txt in the project root for full license information.

using ChuA.SampleApi.Application.WorkItems;
using ChuA.SampleApi.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();
builder.Services.AddSampleApiInfrastructure();

var app = builder.Build();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await Results.Problem(
            title: "Unexpected error",
            detail: "The request could not be completed.",
            statusCode: StatusCodes.Status500InternalServerError)
            .ExecuteAsync(context);
    });
});

app.MapHealthChecks("/health");

var workItems = app.MapGroup("/api/work-items");

workItems.MapGet("/", async (IWorkItemService service, CancellationToken cancellationToken) =>
{
    var response = await service.ListAsync(cancellationToken);

    return Results.Ok(response);
});

workItems.MapGet("/{id:guid}", async (Guid id, IWorkItemService service, CancellationToken cancellationToken) =>
{
    var response = await service.GetAsync(id, cancellationToken);

    return response is null ? Results.NotFound() : Results.Ok(response);
});

workItems.MapPost("/", async (CreateWorkItemRequest request, IWorkItemService service, CancellationToken cancellationToken) =>
{
    var result = await service.CreateAsync(request, cancellationToken);
    if (!result.Succeeded || result.Value is null)
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["title"] = [result.Error ?? "Work item request is invalid."]
        });
    }

    return Results.Created($"/api/work-items/{result.Value.Id}", result.Value);
});

workItems.MapPost("/{id:guid}/complete", async (Guid id, IWorkItemService service, CancellationToken cancellationToken) =>
{
    var result = await service.CompleteAsync(id, cancellationToken);
    if (!result.Succeeded || result.Value is null)
    {
        return Results.NotFound(new { message = result.Error ?? "Work item was not found." });
    }

    return Results.Ok(result.Value);
});

app.Run();
