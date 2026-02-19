using System;
using Employee.Domain.Entities;
 

namespace Employee.Domain.Interfaces;
    public interface IEmployeeRepository
    {
        Task<IEnumerable<EmployeeEntity>> GetEmployees();
        Task<EmployeeEntity> GetEmployeeByIdAsync(Guid id);
    }