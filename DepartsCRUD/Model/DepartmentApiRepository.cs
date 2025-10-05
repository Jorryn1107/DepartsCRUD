using System;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Http;
using static System.Net.Mime.MediaTypeNames;

namespace DepartsCRUD.Model;

public class DepartmentApiRepository : IDepartmentApiRepository
{
    private readonly IHttpClientFactory httpClientFactory;
    
    public DepartmentApiRepository(IHttpClientFactory httpClientFactory)
    {
        this.httpClientFactory = httpClientFactory;
    }

    public async Task AddDepartmentAsync(Department? department)
    {
        var client = httpClientFactory.CreateClient("ApiEndpoint");
        var departmentJson = new StringContent(
           JsonSerializer.Serialize(department),
           Encoding.UTF8,
           Application.Json);

        var response = await client.PostAsync("/departments", departmentJson);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteDepartmentAsync(Department? department)
    {
        if (department is null) return;
        var client = httpClientFactory.CreateClient("ApiEndpoint");
        var response = await client.DeleteAsync($"/departments/{department.Id}");
        response.EnsureSuccessStatusCode();

    }

    public async Task<Department?> GetDepartmentByIdAsync(int id)
    {
        var client = httpClientFactory.CreateClient("ApiEndpoint");
        var response = await client.GetAsync($"/departments/{id}");
        response.EnsureSuccessStatusCode();

        var responseString = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<Department>(responseString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }

    public async Task<List<Department>> GetDepartmentsAsync(string? filter = null)
    {
        var client = httpClientFactory.CreateClient("ApiEndpoint");
        var response = await client.GetAsync($"/departments/{filter}");
        response.EnsureSuccessStatusCode();

        var responseString = await response.Content.ReadAsStringAsync();
        var departments = JsonSerializer.Deserialize<List<Department>>(responseString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        return departments?? new List<Department>();
    }

    public async Task UpdateDepartmentAsync(Department? department)
    {
        if (department is null) return;
        var client = httpClientFactory.CreateClient("ApiEndpoint");
        var departmentJson = new StringContent(
           JsonSerializer.Serialize(department),
           Encoding.UTF8,
           Application.Json);

        var response = await client.PutAsync($"/departments/{department.Id}", departmentJson);
        response.EnsureSuccessStatusCode();
    }
}
