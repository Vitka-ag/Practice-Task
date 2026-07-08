using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using StudentManagementSystem.Repositories.Interfaces;

namespace StudentManagementSystem.Repositories.Implementations
{
    public class GroupRepository : IGroupRepository
    {
        private readonly ApplicationDbContext _context;

        public GroupRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Group>> GetAllAsync()
        {
            return await _context.Groups.ToListAsync();
        }

        public async Task<Group?> GetByIdAsync(int id)
        {
            return await _context.Groups.FindAsync(id);
        }

        public async Task<Group> AddAsync(Group group)
        {
            _context.Groups.Add(group);
            await _context.SaveChangesAsync();

            return group;
        }

        public async Task<Group?> UpdateAsync(Group group)
        {
            var existingGroup = await _context.Groups.FindAsync(group.Id);

            if (existingGroup == null)
            {
                return null;
            }

            existingGroup.Name = group.Name;
            existingGroup.Speciality = group.Speciality;
            existingGroup.Course = group.Course;

            await _context.SaveChangesAsync();

            return existingGroup;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var group = await _context.Groups.FindAsync(id);

            if (group == null)
            {
                return false;
            }

            _context.Groups.Remove(group);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}