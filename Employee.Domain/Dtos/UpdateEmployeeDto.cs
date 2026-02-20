using System;

namespace Employee.Domain.Dtos;

public class UpdateEmployeeDto
{
    public Guid Id  { get; set; }
    public required string Name { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
}
