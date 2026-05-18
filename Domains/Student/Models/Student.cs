namespace StudentApi.Domains.Student.Models;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public double Grade { get; set; }
    public DateTime createdAt { get; set;} = DateTime.UtcNow;
}

public record CreateStudentDto(string Name, int Age, double Grade);
public record UpdateStudentDto(string Name, int Age, double Grade);
