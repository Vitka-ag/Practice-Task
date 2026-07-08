using StudentManagementSystem.Shared.DTO.Group;


namespace StudentManagementSystem.Services.Interfaces
{
    public interface IGroupService
    {
        Task<List<GroupDto>> GetAllAsync();

        Task<GroupDto?> GetByIdAsync(int id);

        Task<GroupDto> AddAsync(CreateGroupDto dto);

        Task<GroupDto?> UpdateAsync(int id, UpdateGroupDto dto);

        Task<bool> DeleteAsync(int id);
    }
}