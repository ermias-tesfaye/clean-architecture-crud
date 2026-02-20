using System;
using Employee.Domain.Entities;
using Employee.Domain.Interfaces;
using MediatR;

namespace Employee.Application.Queries;

public record GetEmployeeByIdQuery(Guid id):IRequest<EmployeeEntity>;
public class GetEmployeeByIdQueryHandler(IEmployeeRepository employeeRepository) : IRequestHandler<GetEmployeeByIdQuery, EmployeeEntity>
{
    public async Task<EmployeeEntity> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
    {
        return await employeeRepository.GetEmployeeById(request.id);
    }
}
 
