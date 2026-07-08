using StudentManagementSystem.Shared.DTO.Student;

namespace StudentManagementSystem.Services.Interfaces
{
    public interface IStudentService
    {
        Task<List<StudentDto>> GetAllAsync();

        Task<StudentDto?> GetByIdAsync(int id);

        Task<StudentDto> AddAsync(CreateStudentDto dto);

        Task<StudentDto?> UpdateAsync(int id, UpdateStudentDto dto);

        Task<bool> DeleteAsync(int id);
    }
}