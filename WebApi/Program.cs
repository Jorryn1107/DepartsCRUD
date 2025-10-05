using System.Text.Json;
using Microsoft.Extensions.Options;
using WebApi.Endpoints;
using WebApi.Models;
using WebApi.Results;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();

builder.Services.AddSingleton<IEmployeesRepository, EmployeesRepository>();
builder.Services.AddSingleton<IDepartmentsRepository, DepartmentsRepository>();

builder.Services.AddOpenApi();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler();
}
else
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Department Management API");
    });
}

app.UseStatusCodePages();

app.MapEmployeeEndpoints();
app.MapDepartmentEndpoints();

app.Run();
