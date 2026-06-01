namespace EmployeeManagementSystem.Application.DTOs;


public record CreateEmployeeDto(
    string Name,
    decimal Salary,
    int DepartmentId,
    string EmailId
);
