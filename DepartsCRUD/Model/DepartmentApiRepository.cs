using System;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Http;

namespace DepartsCRUD.Model;

public class DepartmentApiRepository : IDepartmentApiRepository
{
    private readonly IHttpClientFactory httpClientFactory;
    
    public DepartmentApiRepository(IHttpClientFactory httpClientFactory)
    {
        this.httpClientFactory = httpClientFactory;
    }

    public async Task<Department?> GetDepartmentByIdAsync(int id)
    {
        var client = httpClientFactory.CreateClient("ApiEndpoint");
        var response = await client.GetAsync($"departments/{id}");
        response.EnsureSuccessStatusCode();

        var responseString = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<Department>(responseString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }

}
