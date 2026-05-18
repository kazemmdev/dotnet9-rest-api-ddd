namespace StudentApi.Domains.Student.Controllers;

using Microsoft.AspNetCore.Mvc;
using StudentApi.Domains.Student.Models;
using StudentApi.Domains.Student.Services;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _service;

    public StudentsController(IStudentService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<Student>>> GetAll()
    {
        return Ok(await _service.GetAll());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Student>> GetById(int id)
    {
        var student = await _service.GetById(id);
        return student is null ? NotFound() : Ok(student);
    }

    [HttpPost]
    public async Task<ActionResult<Student>> Create(CreateStudentDto dto)
    {
        var student = await _service.Create(dto);
        return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateStudentDto dto)
    {
        return await _service.Update(id, dto) ? NoContent() : NotFound();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        return await _service.Delete(id) ?  NoContent() :  NotFound();
    }

    [HttpGet("top")]
    public async Task<ActionResult<Student>> GetTopStudent()
    {
        var student = await _service.GetTopStudent();
        return student is null ? NotFound() : Ok(student);
    }
}