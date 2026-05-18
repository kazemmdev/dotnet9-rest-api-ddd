namespace StudentApi.Domains.Student.Services;

using StudentApi.Domains.Student.Models;

public interface IStudentService
{
    Task<List<Student>> GetAll();
    Task<Student?> GetById(int id);
    Task<Student> Create(CreateStudentDto dto);
    Task<bool> Update(int id, UpdateStudentDto dto);
    Task<bool> Delete(int id);
    Task<Student?> GetTopStudent();
    Task<double> GetAverageGrade();
}