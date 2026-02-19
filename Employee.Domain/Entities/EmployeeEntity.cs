namespace Employee.Domain.Entities;

public class EmployeeEntity
{
    public Guid Id  { get; set; }
    public required string Name { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
}
