using StudentManagementSystem.Shared.DTO.Group;
using StudentManagementSystem.Models;
using StudentManagementSystem.Repositories.Interfaces;
using StudentManagementSystem.Services.Interfaces;

namespace StudentManagementSystem.Services.Implementations
{
    public class GroupService : IGroupService
    {
        private readonly IGroupRepository _groupRepository;

        public GroupService(IGroupRepository groupRepository)
        {
            _groupRepository = groupRepository;
        }

        public async Task<List<GroupDto>> GetAllAsync()
        {
            var groups = await _groupRepository.GetAllAsync();

            return groups.Select(group => new GroupDto
            {
                Id = group.Id,
                Name = group.Name,
                Speciality = group.Speciality,
                Course = group.Course
            }).ToList();
        }

        public async Task<GroupDto?> GetByIdAsync(int id)
        {
            var group = await _groupRepository.GetByIdAsync(id);

            if (group == null)
                return null;

            return new GroupDto
            {
                Id = group.Id,
                Name = group.Name,
                Speciality = group.Speciality,
                Course = group.Course
            };
        }

        public async Task<GroupDto> AddAsync(CreateGroupDto dto)
        {
            var group = new Group
            {
                Name = dto.Name,
                Speciality = dto.Speciality,
                Course = dto.Course
            };

            group = await _groupRepository.AddAsync(group);

            return new GroupDto
            {
                Id = group.Id,
                Name = group.Name,
                Speciality = group.Speciality,
                Course = group.Course
            };
        }

        public async Task<GroupDto?> UpdateAsync(int id, UpdateGroupDto dto)
        {
            var group = new Group
            {
                Id = id,
                Name = dto.Name,
                Speciality = dto.Speciality,
                Course = dto.Course
            };

            var updatedGroup = await _groupRepository.UpdateAsync(group);

            if (updatedGroup == null)
                return null;

            return new GroupDto
            {
                Id = updatedGroup.Id,
                Name = updatedGroup.Name,
                Speciality = updatedGroup.Speciality,
                Course = updatedGroup.Course
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _groupRepository.DeleteAsync(id);
        }
    }
}