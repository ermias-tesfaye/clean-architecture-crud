using System;
using System.Runtime.CompilerServices;
using System.Security;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Employee.Application;

public static class DependencyInjection
{
 public static IServiceCollection AddApplicationDI(this IServiceCollection services)
    {
         services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof (DependencyInjection).Assembly));
        return services;
    }
}
