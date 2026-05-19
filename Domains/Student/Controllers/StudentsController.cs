namespace StudentApi.Domains.Student.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentApi.Domains.Student.Models;
using StudentApi.Domains.Student.Services;
[ApiController]
[Route("api/[controller]")]
public class StudentsController(IStudentService service) : ControllerBase
{
    private readonly IStudentService _service = service;

    [Authorize]
    [HttpGet]
    public async Task<ActionResult<List<Student>>> GetAll()
    {
        return Ok(await _service.GetAll());
    }

    [Authorize]
    [HttpGet("{id}")]
    public async Task<ActionResult<Student>> GetById(int id)
    {
        var student = await _service.GetById(id);
        return Ok(student);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<Student>> Create(CreateStudentDto dto)
    {
        var student = await _service.Create(dto);
        return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateStudentDto dto)
    {
        return await _service.Update(id, dto) ? NoContent() : NotFound();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.Delete(id);
        return NoContent() ;
    }

    [AllowAnonymous]
    [HttpGet("top")]
    public async Task<ActionResult<Student>> GetTopStudent()
    {
        var student = await _service.GetTopStudent();
        return Ok(student);
    }

    [AllowAnonymous]
    [HttpGet("average")]
    public async Task<ActionResult<double>> GetAverageGrade()
    {
        var average = await _service.GetAverageGrade();
        return Ok(average);
    }
}