namespace EmployeeManagementSystem.Application.DTOs;

public record EmployeeResponseDto(
    Guid Id,
    string Name,
    decimal Salary,
    string Department,
    string EmailId,
    DateTime JoiningDate,
    bool Status
);

