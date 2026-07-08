namespace StudentManagementSystem.Shared.DTO.Group
{
    public class UpdateGroupDto
    {
        public string Name { get; set; } = string.Empty;

        public string Speciality { get; set; } = string.Empty;

        public int Course { get; set; }
    }
}