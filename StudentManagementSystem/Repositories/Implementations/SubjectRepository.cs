using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using StudentManagementSystem.Repositories.Interfaces;

namespace StudentManagementSystem.Repositories.Implementations
{
    public class SubjectRepository : ISubjectRepository
    {
        private readonly ApplicationDbContext _context;

        public SubjectRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Subject>> GetAllAsync()
        {
            return await _context.Subjects.ToListAsync();
        }

        public async Task<Subject?> GetByIdAsync(int id)
        {
            return await _context.Subjects.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Subject> AddAsync(Subject subject)
        {
            _context.Subjects.Add(subject);
            await _context.SaveChangesAsync();

            return subject;
        }

        public async Task<Subject?> UpdateAsync(Subject subject)
        {
            var existingSubject = await _context.Subjects.FindAsync(subject.Id);

            if (existingSubject == null)
                return null;

            existingSubject.Name = subject.Name;
            existingSubject.Teacher = subject.Teacher;
            existingSubject.Credits = subject.Credits;

            await _context.SaveChangesAsync();

            return existingSubject;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var subject = await _context.Subjects.FindAsync(id);

            if (subject == null)
                return false;

            _context.Subjects.Remove(subject);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}