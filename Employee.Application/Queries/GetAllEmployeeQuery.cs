using System;
using Employee.Domain.Entities;
using Employee.Domain.Interfaces;
using MediatR;

namespace Employee.Application.Queries;

public record GetAllEmployeeQuery() : IRequest<IEnumerable<EmployeeEntity>>;
public class GetAllEmployeeQueryHandler(IEmployeeRepository employeeRepository) : IRequestHandler<GetAllEmployeeQuery, IEnumerable<EmployeeEntity>>
{
    public async Task<IEnumerable<EmployeeEntity>> Handle(GetAllEmployeeQuery request, CancellationToken cancellationToken)
    {
        return await employeeRepository.GetEmployees();
    }
}

