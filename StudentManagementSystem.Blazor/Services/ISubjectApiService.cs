using StudentManagementSystem.Shared.DTO.Subject;

namespace StudentManagementSystem.Blazor.Services;

public interface ISubjectApiService
{
    Task<List<SubjectDto>> GetAllAsync();

    Task<SubjectDto?> GetByIdAsync(int id);

    Task<SubjectDto> CreateAsync(CreateSubjectDto dto);

    Task<SubjectDto?> UpdateAsync(int id, UpdateSubjectDto dto);

    Task DeleteAsync(int id);
}