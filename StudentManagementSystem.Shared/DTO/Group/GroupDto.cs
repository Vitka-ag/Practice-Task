namespace StudentManagementSystem.Shared.DTO.Group
{
    public class GroupDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Speciality { get; set; } = string.Empty;

        public int Course { get; set; }
    }
}