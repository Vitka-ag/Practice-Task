using System.Net.Http.Json;
using StudentManagementSystem.Shared.DTO.Subject;

namespace StudentManagementSystem.Blazor.Services;

public class SubjectApiService : ISubjectApiService
{
    private readonly IHttpClientFactory _factory;

    public SubjectApiService(IHttpClientFactory factory)
    {
        _factory = factory;
    }

    public async Task<List<SubjectDto>> GetAllAsync()
    {
        var client = _factory.CreateClient("Api");

        var result = await client.GetFromJsonAsync<List<SubjectDto>>("api/Subjects");

        return result ?? new();
    }

    public async Task<SubjectDto?> GetByIdAsync(int id)
    {
        var client = _factory.CreateClient("Api");

        return await client.GetFromJsonAsync<SubjectDto>($"api/Subjects/{id}");
    }

    public async Task<SubjectDto> CreateAsync(CreateSubjectDto dto)
    {
        var client = _factory.CreateClient("Api");

        var response = await client.PostAsJsonAsync("api/Subjects", dto);

        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<SubjectDto>())!;
    }

    public async Task<SubjectDto?> UpdateAsync(int id, UpdateSubjectDto dto)
    {
        var client = _factory.CreateClient("Api");

        var response = await client.PutAsJsonAsync($"api/Subjects/{id}", dto);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<SubjectDto>();
    }

    public async Task DeleteAsync(int id)
    {
        var client = _factory.CreateClient("Api");

        var response = await client.DeleteAsync($"api/Subjects/{id}");

        response.EnsureSuccessStatusCode();
    }
}