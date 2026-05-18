namespace StudentApi.Domains.Student.Services;

using Microsoft.EntityFrameworkCore;
using StudentApi.Domains.Student.Models;
using StudentApi.Exceptions;

public class StudentService: IStudentService
{
    private readonly AppDbContext _db;

    public StudentService(AppDbContext appDb)
    {
        _db = appDb;
    }

    public async Task<List<Student>> GetAll() => await _db.Students.ToListAsync();

    public async Task<Student?> GetById(int id)
    {
        var student = await _db.Students.FindAsync(id);
        if (student is null) throw new NotFoundException($"Student with ID {id} not found.");
        return student;
    }

    public async Task<Student> Create(CreateStudentDto dto)
    {
        var student = new Student
        {
            Name = dto.Name,
            Age = dto.Age,
            Grade = dto.Grade
        };
        _db.Students.Add(student);
        await _db.SaveChangesAsync();

        return student;
    }

    public async Task<bool> Update(int id, UpdateStudentDto dto)
    {
        var student = await _db.Students.FindAsync(id);
        if (student is null) throw new NotFoundException($"Student with ID {id} not found.");

        student.Name = dto.Name;
        student.Age = dto.Age;
        student.Grade = dto.Grade;

        await _db.SaveChangesAsync();

        return true;
    }

    public async Task<bool> Delete(int id)
    {
        var student = await _db.Students.FindAsync(id);
        if (student is null) throw new NotFoundException($"Student with ID {id} not found.");

        _db.Students.Remove(student);
        await _db.SaveChangesAsync();

        return true;
    }

    public async Task<Student?> GetTopStudent()
    {
        return await _db.Students.OrderByDescending(s => s.Grade).FirstOrDefaultAsync();
    }

    public async Task<double> GetAverageGrade()
    {
        return await _db.Students.AnyAsync() ? await _db.Students.AverageAsync(s=>s.Grade) : 0;
    }
}