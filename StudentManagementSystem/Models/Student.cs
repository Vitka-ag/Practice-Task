namespace StudentManagementSystem.Models;

public class Student
{
    public int Id { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string MiddleName { get; set; } = string.Empty;

    public DateTime BirthDate { get; set; }

    public string Phone { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    // Зовнішній ключ
    public int GroupId { get; set; }

    // Навігаційна властивість
    public Group? Group { get; set; }
}
