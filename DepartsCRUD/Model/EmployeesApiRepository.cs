using System;
using System.Text;
using System.Text.Json;
using static System.Net.Mime.MediaTypeNames;

namespace DepartsCRUD.Model;

public class EmployeesApiRepository : IEmployeeApiRepository
{
    private readonly IHttpClientFactory httpClientFactory;
    public EmployeesApiRepository(IHttpClientFactory httpClientFactory)
    {
        this.httpClientFactory = httpClientFactory;
    }
    public async Task AddEmployeeAsync(Employee? employee)
    {
        var client = httpClientFactory.CreateClient("ApiEndpoint");
        var employeeJson = new StringContent(
            JsonSerializer.Serialize(employee),
            Encoding.UTF8,
            Application.Json);

        var response = await client.PostAsync("/employees", employeeJson);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteEmployeeAsync(Employee? employee)
    {
        if (employee is null) return;
        var client = httpClientFactory.CreateClient("ApiEndpoint");
        var response = await client.DeleteAsync($"/employees/{employee.Id}");
        response.EnsureSuccessStatusCode();
    }

    public async Task<Employee?> GetEmployeeByIdAsync(int id)
    {
        var client = httpClientFactory.CreateClient("ApiEndpoint");
        var response = await client.GetAsync($"/employees/{id}");
        response.EnsureSuccessStatusCode();

        var responseString = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<Employee>(responseString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }

    public async Task<List<Employee>> GetEmployeesAsync(string? filter = null, int? departmentId = null)
    {
        var client = httpClientFactory.CreateClient("ApiEndpoint");
        var response = await client.GetAsync($"/employees/?filter={filter ?? string.Empty}&departmentId={departmentId ?? 0}");
        response.EnsureSuccessStatusCode();

        var responseString = await response.Content.ReadAsStringAsync();
        var employees = JsonSerializer.Deserialize<List<Employee>>(
                responseString,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

        if (employees is null) employees = new List<Employee>();

        return employees;
    }

    public async Task UpdateEmployeeAsync(Employee? employee)
    {
        if (employee is null) return;
        var client = httpClientFactory.CreateClient("ApiEndpoint");
        var employeeJson = new StringContent(
            JsonSerializer.Serialize(employee),
            Encoding.UTF8,
            Application.Json);
        var response = await client.PutAsync($"/employees/{employee.Id}", employeeJson);
        response.EnsureSuccessStatusCode();
    }
}
