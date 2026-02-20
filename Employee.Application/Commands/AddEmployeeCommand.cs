using System;
using Employee.Domain.Entities;
using Employee.Domain.Interfaces;
using MediatR;
 namespace Employee.Application.Commands;

public record AddEmployeeCommand(EmployeeEntity Employee):IRequest<EmployeeEntity>;
public class AddEmployeeCommandHandler(IEmployeeRepository employeeRepository) : IRequestHandler<AddEmployeeCommand, EmployeeEntity>
{
    public async Task<EmployeeEntity> Handle(AddEmployeeCommand request, CancellationToken cancellationToken)
    {
     return  await employeeRepository.CreateEmployee(request.Employee);
    }
}
