using StudentManagementSystem.Shared.DTO.Subject;

namespace StudentManagementSystem.Services.Interfaces
{
    public interface ISubjectService
    {
        Task<List<SubjectDto>> GetAllAsync();

        Task<SubjectDto?> GetByIdAsync(int id);

        Task<SubjectDto> AddAsync(CreateSubjectDto dto);

        Task<SubjectDto?> UpdateAsync(int id, UpdateSubjectDto dto);

        Task<bool> DeleteAsync(int id);
    }
}