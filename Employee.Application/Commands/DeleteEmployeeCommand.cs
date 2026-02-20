using System;
using Employee.Domain.Entities;
using Employee.Domain.Interfaces;
using MediatR;

namespace Employee.Application.Commands;

public record DeleteEmployeeCommand(Guid id):IRequest<bool>;

public class DeleteEmployeeCommandHandler(IEmployeeRepository employeeRepository) : IRequestHandler<DeleteEmployeeCommand, bool>
{
    public async Task<bool> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
    {
       return await employeeRepository.DeleteEmployee(request.id);
    }
}
 