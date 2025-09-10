using StudentDatabase.DTOs;
using System.Net.Http.Json;

public class StudentService
{
    private readonly HttpClient _http;

    public StudentService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<StudentDto>?> GetStudentsAsync()
    {
        return await _http.GetFromJsonAsync<List<StudentDto>>("api/students");
    }

    public async Task<StudentDto?> GetStudentByIdAsync(int id)
    {
        return await _http.GetFromJsonAsync<StudentDto>($"api/students/{id}");
    }

    // Added method for searching by email
    public async Task<StudentDto?> GetStudentByEmailAsync(string email)
    {
        return await _http.GetFromJsonAsync<StudentDto>($"api/students/email/{Uri.EscapeDataString(email)}");
    }

    public async Task<HttpResponseMessage> CreateStudentAsync(StudentCreateDto dto)
    {
        return await _http.PostAsJsonAsync("api/students", dto);
    }

    public async Task<HttpResponseMessage> UpdateStudentAsync(int id, StudentUpdateDto dto)
    {
        return await _http.PutAsJsonAsync($"api/students/{id}", dto);
    }

    public async Task<HttpResponseMessage> DeleteStudentAsync(int id)
    {
        return await _http.DeleteAsync($"api/students/{id}");
    }
}