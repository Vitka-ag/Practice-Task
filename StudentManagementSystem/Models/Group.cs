namespace StudentManagementSystem.Models;

public class Group
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Speciality { get; set; } = string.Empty;

    public int Course { get; set; }

    // Навігаційна властивість
    public ICollection<Student> Students { get; set; } = new List<Student>();
}