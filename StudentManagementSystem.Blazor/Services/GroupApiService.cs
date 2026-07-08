using System.Net.Http.Json;
using StudentManagementSystem.Shared.DTO.Group;

namespace StudentManagementSystem.Blazor.Services;

public class GroupApiService : IGroupApiService
{
    private readonly IHttpClientFactory _factory;

    public GroupApiService(IHttpClientFactory factory)
    {
        _factory = factory;
    }

    public async Task<List<GroupDto>> GetAllAsync()
    {
        var client = _factory.CreateClient("Api");

        var result = await client.GetFromJsonAsync<List<GroupDto>>("api/Groups");

        return result ?? new();
    }

    public async Task<GroupDto?> GetByIdAsync(int id)
    {
        var client = _factory.CreateClient("Api");

        return await client.GetFromJsonAsync<GroupDto>($"api/Groups/{id}");
    }

    public async Task<GroupDto> CreateAsync(CreateGroupDto dto)
    {
        var client = _factory.CreateClient("Api");

        var response = await client.PostAsJsonAsync("api/Groups", dto);

        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<GroupDto>())!;
    }

    public async Task<GroupDto?> UpdateAsync(int id, UpdateGroupDto dto)
    {
        var client = _factory.CreateClient("Api");

        var response = await client.PutAsJsonAsync($"api/Groups/{id}", dto);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<GroupDto>();
    }

    public async Task DeleteAsync(int id)
    {
        var client = _factory.CreateClient("Api");

        var response = await client.DeleteAsync($"api/Groups/{id}");

        response.EnsureSuccessStatusCode();
    }
}