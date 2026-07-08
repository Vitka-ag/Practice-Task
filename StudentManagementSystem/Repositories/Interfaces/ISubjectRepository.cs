using StudentManagementSystem.Models;

namespace StudentManagementSystem.Repositories.Interfaces
{
    public interface ISubjectRepository
    {
        Task<List<Subject>> GetAllAsync();

        Task<Subject?> GetByIdAsync(int id);

        Task<Subject> AddAsync(Subject subject);

        Task<Subject?> UpdateAsync(Subject subject);

        Task<bool> DeleteAsync(int id);
    }
}