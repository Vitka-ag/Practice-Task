using StudentManagementSystem.Shared.DTO.Subject;
using StudentManagementSystem.Models;
using StudentManagementSystem.Repositories.Interfaces;
using StudentManagementSystem.Services.Interfaces;

namespace StudentManagementSystem.Services.Implementations
{
    public class SubjectService : ISubjectService
    {
        private readonly ISubjectRepository _subjectRepository;

        public SubjectService(ISubjectRepository subjectRepository)
        {
            _subjectRepository = subjectRepository;
        }

        public async Task<List<SubjectDto>> GetAllAsync()
        {
            var subjects = await _subjectRepository.GetAllAsync();

            return subjects.Select(subject => new SubjectDto
            {
                Id = subject.Id,
                Name = subject.Name,
                Teacher = subject.Teacher,
                Credits = subject.Credits
            }).ToList();
        }

        public async Task<SubjectDto?> GetByIdAsync(int id)
        {
            var subject = await _subjectRepository.GetByIdAsync(id);

            if (subject == null)
                return null;

            return new SubjectDto
            {
                Id = subject.Id,
                Name = subject.Name,
                Teacher = subject.Teacher,
                Credits = subject.Credits
            };
        }

        public async Task<SubjectDto> AddAsync(CreateSubjectDto dto)
        {
            var subject = new Subject
            {
                Name = dto.Name,
                Teacher = dto.Teacher,
                Credits = dto.Credits
            };

            subject = await _subjectRepository.AddAsync(subject);

            return new SubjectDto
            {
                Id = subject.Id,
                Name = subject.Name,
                Teacher = subject.Teacher,
                Credits = subject.Credits
            };
        }

        public async Task<SubjectDto?> UpdateAsync(int id, UpdateSubjectDto dto)
        {
            var subject = new Subject
            {
                Id = id,
                Name = dto.Name,
                Teacher = dto.Teacher,
                Credits = dto.Credits
            };

            var updatedSubject = await _subjectRepository.UpdateAsync(subject);

            if (updatedSubject == null)
                return null;

            return new SubjectDto
            {
                Id = updatedSubject.Id,
                Name = updatedSubject.Name,
                Teacher = updatedSubject.Teacher,
                Credits = updatedSubject.Credits
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _subjectRepository.DeleteAsync(id);
        }
    }
}