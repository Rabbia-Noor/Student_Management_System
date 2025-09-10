using StudentDatabase.DTOs;
public class TeacherService
{
    private readonly HttpClient _http;

    public TeacherService(HttpClient http)
    {
        _http = http;
    }

    public async Task<HttpResponseMessage> RegisterTeacherAsync(TeacherRegisterDTO dto)
    {
        return await _http.PostAsJsonAsync("api/teachers/register", dto);
    }

    public async Task<HttpResponseMessage> LoginTeacherAsync(TeacherLoginDTO dto)
    {
        return await _http.PostAsJsonAsync("api/teachers/login", dto);
    }
}
