using System;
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

    //GET all employees
    public async Task<IEnumerable<EmployeeEntity>> GetEmployees()
    {
        return await _dbContext.Employees.ToListAsync();
    }

    //GET single employee by ID
    public async Task<EmployeeEntity> GetEmployeeById(Guid id)
    {
        return await _dbContext.Employees.FirstOrDefaultAsync(x => x.Id == id);
    }

    // Create an employee
    public async Task<EmployeeEntity> CreateEmployee(EmployeeEntity crateEmployee)
    {
        var employee = new EmployeeEntity
        {
            Name = crateEmployee.Name,
            Email = crateEmployee.Email,
            Phone = crateEmployee.Phone
        };
        await _dbContext.Employees.AddAsync(employee);
        await _dbContext.SaveChangesAsync();
        return employee;
    }

    public async Task<EmployeeEntity> UpdateEmployee(Guid id, EmployeeEntity updateEmployee )
    {
        var employee = await _dbContext.Employees.FirstOrDefaultAsync(x => x.Id == id);
        if (employee == null)
            return null;

         employee?.Name = updateEmployee.Name;
        employee?.Email = updateEmployee.Email;
        employee?.Phone = updateEmployee.Phone;

        await _dbContext.SaveChangesAsync();
        return employee;

    }

    public async Task<bool> DeleteEmployee(Guid id)
    {
        var employee = await _dbContext.Employees.FirstOrDefaultAsync(x => x.Id == id);
        if (employee is null) return false;

        _dbContext.Employees.Remove(employee);

        await _dbContext.SaveChangesAsync();

        return true;
    }
}
