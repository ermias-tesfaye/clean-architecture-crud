using System;
using Employee.Domain.Dtos;
using Employee.Domain.Entities;
using Employee.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Employee.Domain.Entities;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly ApplicationDbContext _dbContext;
    public EmployeeRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IEnumerable<EmployeeEntity>> GetEmployees()
    {
        return await _dbContext.Employees.ToListAsync();
    }

    public async Task<EmployeeEntity> GetEmployeeByIdAsync(Guid id)
    {
        return await _dbContext.Employees.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<EmployeeEntity> CreateEmployee(AddEmployeeDto employeeDto)
    {
        var employee = new EmployeeEntity
        {
            Name = employeeDto.Name,
            Email = employeeDto.Email,
            Phone = employeeDto.Phone
        };
        await _dbContext.Employees.AddAsync(employee);
        await _dbContext.SaveChangesAsync();
        return employee;
    }

}
