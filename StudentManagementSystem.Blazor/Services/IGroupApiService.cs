using StudentManagementSystem.Shared.DTO.Group;

namespace StudentManagementSystem.Blazor.Services;

public interface IGroupApiService
{
    Task<List<GroupDto>> GetAllAsync();

    Task<GroupDto?> GetByIdAsync(int id);

    Task<GroupDto> CreateAsync(CreateGroupDto dto);

    Task<GroupDto?> UpdateAsync(int id, UpdateGroupDto dto);

    Task DeleteAsync(int id);
}