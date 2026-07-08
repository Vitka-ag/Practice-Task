using StudentManagementSystem.Models;

namespace StudentManagementSystem.Repositories.Interfaces
{
    public interface IGroupRepository
    {
        Task<List<Group>> GetAllAsync();

        Task<Group?> GetByIdAsync(int id);

        Task<Group> AddAsync(Group group);

        Task<Group?> UpdateAsync(Group group);

        Task<bool> DeleteAsync(int id);
    }
}