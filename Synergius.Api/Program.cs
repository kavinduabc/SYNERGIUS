using Microsoft.EntityFrameworkCore;

using Synergius.Api.Model;
using Synergius.Api.Service;
using Synergius.Api.Service.ServiceImpl;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddScoped<ICompanyService, CompanyServiceI>();
builder.Services.AddScoped<IBranchService, BranchServiceI>();
builder.Services.AddScoped<IDepartmentService, DepartmentServiceI>();
builder.Services.AddScoped<IEmployeeService, EmployeeServiceI>();
builder.Services.AddScoped<ITeamService, TeamServiceI>();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySQL(connectionString));

builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
        .AllowAnyHeader()
        .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
// enables the cors
app.UseCors("ReactFrontend");
app.UseAuthorization();
app.MapControllers();

app.Run();
