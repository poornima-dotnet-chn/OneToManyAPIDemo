using Microsoft.EntityFrameworkCore;
using OneToManyAPIDemo.Data;
using OneToManyAPIDemo.Models;
using System.Text.Json.Serialization; // ✅ add this

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers()
    // ✅ This line breaks the cycle problem
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure EF Core with SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// ✅ Optional: seed sample data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();

    if (!context.Departments.Any())
    {
        var itDept = new Department { DepartmentName = "IT" };
        var hrDept = new Department { DepartmentName = "HR" };

        var emp1 = new Employee { EmployeeName = "Poornima", Department = itDept };
        var emp2 = new Employee { EmployeeName = "Mani", Department = itDept };
        var emp3 = new Employee { EmployeeName = "Devi", Department = hrDept };

        context.Departments.AddRange(itDept, hrDept);
        context.Employees.AddRange(emp1, emp2, emp3);
        context.SaveChanges();
    }
}

// Root message
app.MapGet("/", () => "✅ OneToManyAPIDemo is Running Successfully!");

app.Run();
