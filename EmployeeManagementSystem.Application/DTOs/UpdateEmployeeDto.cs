namespace EmployeeManagementSystem.Application.DTOs;

public record UpdateEmployeeDto(
    Guid Id,
    string Name,
    decimal Salary,
    int DepartmentId,
    string EmailId
);
