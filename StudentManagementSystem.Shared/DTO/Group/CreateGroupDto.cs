namespace StudentManagementSystem.Shared.DTO.Group
{
    public class CreateGroupDto
    {
        public string Name { get; set; } = string.Empty;

        public string Speciality { get; set; } = string.Empty;

        public int Course { get; set; }
    }
}