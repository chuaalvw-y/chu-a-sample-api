// Copyright (c) 2026 Alvin Wilsen Chan Chua
// GitHub: chuaalvw-y
// Licensed under the Alvin Wilsen Chan Chua Proprietary Use-Only License.
// See LICENSE.txt in the project root for full license information.

using ChuA.SampleApi.Application.Common;
using ChuA.SampleApi.Application.WorkItems;
using ChuA.SampleApi.Infrastructure.WorkItems;
using Microsoft.Extensions.DependencyInjection;

namespace ChuA.SampleApi.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddSampleApiInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<IWorkItemRepository, InMemoryWorkItemRepository>();
        services.AddScoped<IWorkItemService, WorkItemService>();

        return services;
    }
}
