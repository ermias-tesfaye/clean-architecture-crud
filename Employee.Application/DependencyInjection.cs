using System;
using System.Runtime.CompilerServices;
using System.Security;
using Microsoft.Extensions.DependencyInjection;

namespace Employee.Application;

public static class DependencyInjection
{
 public static IServiceCollection AddApplicationDI(this IServiceCollection services)
    {
        return services;
    }
}
