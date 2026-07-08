using StudentManagementSystem.Shared.DTO.Student;

namespace StudentManagementSystem.Blazor.Services;

public interface IStudentApiService
{
    Task<List<StudentDto>> GetAllAsync();

    Task<StudentDto?> GetByIdAsync(int id);

    Task<StudentDto> CreateAsync(CreateStudentDto dto);

    Task<StudentDto?> UpdateAsync(int id, UpdateStudentDto dto);

    Task DeleteAsync(int id);
}