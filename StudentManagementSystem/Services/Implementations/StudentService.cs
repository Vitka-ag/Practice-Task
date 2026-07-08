using StudentManagementSystem.Shared.DTO.Student;
using StudentManagementSystem.Models;
using StudentManagementSystem.Repositories.Interfaces;
using StudentManagementSystem.Services.Interfaces;

namespace StudentManagementSystem.Services.Implementations
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;

        public StudentService(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async Task<List<StudentDto>> GetAllAsync()
        {
            var students = await _studentRepository.GetAllAsync();

            return students.Select(student => new StudentDto
            {
                Id = student.Id,
                FirstName = student.FirstName,
                LastName = student.LastName,
                MiddleName = student.MiddleName,
                BirthDate = student.BirthDate,
                Phone = student.Phone,
                Email = student.Email,
                GroupId = student.GroupId
            }).ToList();
        }

        public async Task<StudentDto?> GetByIdAsync(int id)
        {
            var student = await _studentRepository.GetByIdAsync(id);

            if (student == null)
                return null;

            return new StudentDto
            {
                Id = student.Id,
                FirstName = student.FirstName,
                LastName = student.LastName,
                MiddleName = student.MiddleName,
                BirthDate = student.BirthDate,
                Phone = student.Phone,
                Email = student.Email,
                GroupId = student.GroupId
            };
        }

        public async Task<StudentDto> AddAsync(CreateStudentDto dto)
        {
            var student = new Student
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                MiddleName = dto.MiddleName,
                BirthDate = dto.BirthDate,
                Phone = dto.Phone,
                Email = dto.Email,
                GroupId = dto.GroupId
            };

            student = await _studentRepository.AddAsync(student);

            return new StudentDto
            {
                Id = student.Id,
                FirstName = student.FirstName,
                LastName = student.LastName,
                MiddleName = student.MiddleName,
                BirthDate = student.BirthDate,
                Phone = student.Phone,
                Email = student.Email,
                GroupId = student.GroupId
            };
        }

        public async Task<StudentDto?> UpdateAsync(int id, UpdateStudentDto dto)
        {
            var student = new Student
            {
                Id = id,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                MiddleName = dto.MiddleName,
                BirthDate = dto.BirthDate,
                Phone = dto.Phone,
                Email = dto.Email,
                GroupId = dto.GroupId
            };

            var updatedStudent = await _studentRepository.UpdateAsync(student);

            if (updatedStudent == null)
                return null;

            return new StudentDto
            {
                Id = updatedStudent.Id,
                FirstName = updatedStudent.FirstName,
                LastName = updatedStudent.LastName,
                MiddleName = updatedStudent.MiddleName,
                BirthDate = updatedStudent.BirthDate,
                Phone = updatedStudent.Phone,
                Email = updatedStudent.Email,
                GroupId = updatedStudent.GroupId
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _studentRepository.DeleteAsync(id);
        }
    }
}