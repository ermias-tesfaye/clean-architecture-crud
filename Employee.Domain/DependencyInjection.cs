using System;
using Microsoft.Extensions.DependencyInjection;

namespace Employee.Domain;

public static class DependencyInjection
{
 public static IServiceCollection AddDomainDI(this IServiceCollection services)
    {
        return services;
    }
}
