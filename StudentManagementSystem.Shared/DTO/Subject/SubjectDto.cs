namespace StudentManagementSystem.Shared.DTO.Subject;

public class SubjectDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Teacher { get; set; } = string.Empty;

    public int Credits { get; set; }
}