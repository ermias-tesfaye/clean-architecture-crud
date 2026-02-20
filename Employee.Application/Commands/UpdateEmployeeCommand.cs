using System;
using System.IO.Pipelines;
using Employee.Domain.Entities;
using Employee.Domain.Interfaces;
using MediatR;

namespace Employee.Application.Commands;

public record UpdateEmployeeCommand(Guid id, EmployeeEntity Employee) : IRequest<EmployeeEntity>;
public class UpdateEmployeeCommandHandler(IEmployeeRepository employeeRepository) : IRequestHandler<UpdateEmployeeCommand, EmployeeEntity>
{
    public async Task<EmployeeEntity> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
    {
        return await employeeRepository.UpdateEmployee(request.id, request.Employee);
    }
}
