using System;
using Employee.Domain.Entities;
using Employee.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Employee.Infrastructure;

public static class DependencyInjection
{
 public static IServiceCollection AddInfrastructureDI(this IServiceCollection services)
    {
        services.AddScoped<IEmployeeRepository,EmployeeRepository>();
        services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql("Host=localhost;Port=5432;Database=Employee;Username=postgres;Password=postgres"));
        return services;
    }
}
