using System;
using Employee.Application;
using Employee.Infrastructure;

namespace Employee.API;

public static class DependencyInjection
{
  public static IServiceCollection AddApiDI (this IServiceCollection services)
    {
        services.AddApplicationDI().AddInfrastructureDI();
        return services;
    }
}
