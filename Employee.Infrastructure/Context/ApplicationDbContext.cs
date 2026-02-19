using System;
using Microsoft.EntityFrameworkCore;

namespace Employee.Domain.Entities;

public class ApplicationDbContext : DbContext //inheriting
{
    public ApplicationDbContext(DbContextOptions options) : base(options)
    {
    }
        public DbSet<EmployeeEntity> Employees {get; set;}

}
