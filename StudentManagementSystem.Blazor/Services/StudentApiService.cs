using System.Net.Http.Json;
using StudentManagementSystem.Shared.DTO.Student;

namespace StudentManagementSystem.Blazor.Services;

public class StudentApiService : IStudentApiService
{
    private readonly IHttpClientFactory _factory;

    public StudentApiService(IHttpClientFactory factory)
    {
        _factory = factory;
    }

    public async Task<List<StudentDto>> GetAllAsync()
    {
        var client = _factory.CreateClient("Api");

        var result = await client.GetFromJsonAsync<List<StudentDto>>("api/Students");

        return result ?? new List<StudentDto>();
    }

    public async Task<StudentDto?> GetByIdAsync(int id)
    {
        var client = _factory.CreateClient("Api");

        return await client.GetFromJsonAsync<StudentDto>($"api/Students/{id}");
    }

    public async Task<StudentDto> CreateAsync(CreateStudentDto dto)
    {
        var client = _factory.CreateClient("Api");

        var response = await client.PostAsJsonAsync("api/Students", dto);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<StudentDto>()
               ?? throw new Exception("Не вдалося створити студента.");
    }

    public async Task<StudentDto?> UpdateAsync(int id, UpdateStudentDto dto)
    {
        var client = _factory.CreateClient("Api");

        var response = await client.PutAsJsonAsync($"api/Students/{id}", dto);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<StudentDto>();
    }

    public async Task DeleteAsync(int id)
    {
        var client = _factory.CreateClient("Api");

        var response = await client.DeleteAsync($"api/Students/{id}");

        response.EnsureSuccessStatusCode();
    }
}