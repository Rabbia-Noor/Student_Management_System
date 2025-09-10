using APIPROJECT.Data;
using APIPROJECT.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using APIPROJECT.DTOs;
using System;

[Route("api/[controller]")]
[ApiController]
public class TeachersController : ControllerBase
{
    private readonly ApplicationDbcontext _context;

    public TeachersController(ApplicationDbcontext context)
    {
        _context = context;
    }

    // Register Teacher
    [HttpPost("register")]
    public async Task<IActionResult> Register(TeacherRegisterDTO dto)
    {
        var exists = await _context.Teachers.AnyAsync(t => t.Email == dto.Email);
        if (exists)
            return BadRequest("Email already registered");

        var teacher = new Teacher
        {
            Email = dto.Email,
            Password = dto.Password // In future, hash here
        };

        _context.Teachers.Add(teacher);
        await _context.SaveChangesAsync();
        return Ok();
    }

    // Login Teacher
    [HttpPost("login")]
    public async Task<IActionResult> Login(TeacherLoginDTO dto)
    {
        var teacher = await _context.Teachers
            .FirstOrDefaultAsync(t => t.Email == dto.Email && t.Password == dto.Password);

        if (teacher == null)
            return Unauthorized("Invalid credentials");

        return Ok(); // You can return a token or teacher info later
    }
}
