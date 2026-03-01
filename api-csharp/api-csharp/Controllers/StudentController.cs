using api_csharp.Models;
using Microsoft.AspNetCore.Mvc;

namespace api_csharp.controllers;

[ApiController]
[Route("/api/students")]
public class StudentController : ControllerBase
{
    
    private static readonly List<Student> Students = new List<Student>();
    
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(Students);
    }

    [HttpPost]
    public IActionResult Save([FromBody] Student student)
    {
        Students.Add(student);
        return Ok(student);
    }

    [HttpDelete]
    [Route("{id}")]
    public IActionResult Delete([FromRoute] long id)
    {
        Student student = Students.Find(student => student.Id == id);
        if (student is null)
        {   
            return NotFound();
        }
        Students?.Remove(student);
        return Ok(student);
    }

    [HttpPut]
    public IActionResult Update([FromBody] Student studentUpdate)
    {
        Student student = Students.Find(s => s.Id == studentUpdate.Id);
        if (student is null)
        {   
            return NotFound();
        }
        Students?.Remove(student);
        Students?.Add(studentUpdate);
        return Ok();
    }
}