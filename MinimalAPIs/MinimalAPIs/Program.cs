using MinimalAPIs;
using Microsoft.Data.SqlClient;
using System.Data;
using Dapper;
using MinimalAPIs.Repositories;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Builder;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Text;

var builder =  WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();

//Validate connection string EARLY
var connectionstring = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultSteing is not found' is not found");
var jwtconfig = builder.Configuration.GetSection("Jwt");//========


builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});



builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>(); //DI for repository


builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtconfig["Issuer"],
        ValidAudience = jwtconfig["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtconfig["Key"])),
    };
});
builder.Services.AddAuthorization();
var app = builder.Build();

app.UseCors("FrontendPolicy");

app.MapGet("/profile", (ClaimsPrincipal user) =>
{
    var userName = user.Identity?.Name;
    var userClaims = user.Claims.Select(c => new
    {
        c.Type, c.Value
    });
    return Results.Ok(new { UserName = userName, Claims = userClaims });
}).RequireAuthorization();

app.MapGet("/admin",()=>"WelCome Admin!").RequireAuthorization(policy => policy.RequireClaim("Admin"));


app.MapGet("/", () =>
{
    if (string.IsNullOrWhiteSpace(connectionstring))
    {
        return Results.Problem("Connection string is missing or empty");
    }
    using var conn = new SqlConnection(connectionstring);
    conn.Open();
    if (conn.State == ConnectionState.Open)
    {
        conn.Close();
        return Results.Ok("Database connection successful");
    }
    else
    {
        return Results.Problem("Database connection failed");
    }
});

app.MapGet("/departments", async (IDepartmentRepository repository) =>
{
    var departments = await repository.GetAllAsync();
    return Results.Ok(departments);
});

app.MapGet("/departments/{id}", async (int id, IDepartmentRepository repo) =>
{
    var department = await repo.GetByIdAsync(id);
    if (department is null)
    {
        return Results.NotFound();
    }
    else
    {
        return Results.Ok(department);
    }
});

app.MapPost("/departments", async (Department department, IDepartmentRepository repo) =>
{
    var insert_department = await repo.InsertAsync(department);
    department.Id = Convert.ToInt32(insert_department.Id);
    if (department.Id > 0)
    {
        return Results.Created($"/departmets/{department.Id}", department);
    }
    else
    {
        return Results.Problem("Failed to add departments to the database");
    }
});

app.MapPut("/departments/{id}", async (int id, Department updatedDepartment, IDepartmentRepository repo) =>
{
    var rowAffected = await repo.UpdateAsync(id, updatedDepartment);
    if (rowAffected)
    {
        return Results.NoContent();
    }
    else
    {
        return Results.NotFound();
    }
});

app.MapDelete("/departments/{id}", async (int id, IDepartmentRepository repo) =>
{
    var rowAffected = await repo.DeleteAsync(id);
    if (rowAffected)
    {
        return Results.NoContent();
    }
    else
    {
        return Results.NotFound();
    }
});


//app.MapGet("/studentsdb", () =>
//{
//    List<Student> students = new List<Student>();

//    SqlConnection conn = new SqlConnection(connectionstring);
//    SqlCommand comm = new SqlCommand();
//    comm.CommandText = "SELECT Id, Name, Age FROM tblStudent";
//    comm.CommandType = CommandType.Text;
//    comm.Connection = conn;
//    conn.Open();
//    SqlDataReader rdr = comm.ExecuteReader();
//    while (rdr.Read())
//    {
//        students.Add(new Student
//        {
//            Id = rdr.GetInt32(0),
//            Name = rdr.GetString(1),
//            Age = rdr.GetInt32(2),
//            Class= rdr.GetInt32(3)
//        });
//    }
//    conn.Close();
//    return Results.Ok(students);
//});

//List<Student> students = new List<Student>
//{
//    new Student { Id = 1, Name = "Deepak", Age = 26 },
//    new Student { Id = 2, Name = "Joshi", Age = 26 },
//    new Student { Id = 3, Name = "Bhavya", Age = 25},
//    new Student { Id = 4, Name = "Sharma", Age = 25}
//};

//app.MapGet("/", () => "Welcome to Minimal APIs");

//app.MapGet("/students", () => students);

//app.MapPost("/students", (Student student) =>
//{
//    students.Add(student);
//    return Results.Created($"/students/{student.Id}",student);
//});

//app.MapPut("/students/{id}", (int id, Student updatedStudent) =>
//{
//    var student = students.FirstOrDefault(s => s.Id == id);
//    if (student is null) 
//    return Results.NotFound();
//    student.Name = updatedStudent.Name;
//    student.Age = updatedStudent.Age;
//    return Results.NoContent();
//});

//app.MapDelete("/students/{id}", (int id) => 
//{
//    var student = students.FirstOrDefault(s => s.Id == id);
//    if (student is null) return Results.NotFound();
//    students.Remove(student);
//    return Results.NoContent();
//});

//app.MapGet("/students/{id}", (int id) =>
//{
//    var student = students.FirstOrDefault(s => s.Id == id);
//    return student is  null? Results.Ok(student) : Results.NotFound();
//});

app.Run();