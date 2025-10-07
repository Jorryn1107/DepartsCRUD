using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WebApi.Data;
using WebApi.Endpoints;
using WebApi.Models;
using WebApi.Results;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<CompanyDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("CompanyManagement"));
});

builder.Services.AddProblemDetails();

builder.Services.AddTransient<IEmployeesRepository, EmployeesEFRepository>();
builder.Services.AddTransient<IDepartmentsRepository, DepartmentsEFRepository>();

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
