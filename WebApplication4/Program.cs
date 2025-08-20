using Microsoft.EntityFrameworkCore;
using WebApplication4.Models;
using WebApplication4.Services.implementation;
using WebApplication4.Services;
using WebApplication4.Services.Contract;
using EmployeeManagement.Models;
using EmployeeManagement.Services.implementation; // Add this using directive for ContractCrudOperation

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<ContractCrudOperation<Employee>, EmpService>();
builder.Services.AddScoped<ContractCrudOperation<Department>, DeptService>();
builder.Services.AddDbContext<EmployeeContext>(
    options =>
    {
        options.UseSqlServer(builder.Configuration.GetConnectionString("CS"));
    }
    );

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
