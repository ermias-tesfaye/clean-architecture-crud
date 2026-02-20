using System;
using Employee.Domain.Dtos;
using Employee.Domain.Entities;
 

namespace Employee.Domain.Interfaces;
    public interface IEmployeeRepository
    {
        Task<IEnumerable<EmployeeEntity>> GetEmployees();
        Task<EmployeeEntity> GetEmployeeById(Guid id);
        Task<EmployeeEntity> CreateEmployee(EmployeeEntity crateEmployee);
        Task<EmployeeEntity> UpdateEmployee(Guid id, EmployeeEntity updateEmployee);
        Task<bool> DeleteEmployee(Guid id);
    }