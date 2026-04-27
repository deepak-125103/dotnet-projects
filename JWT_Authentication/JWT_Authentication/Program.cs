using System.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Authentication.JwtBearer; // JWT Authentication enabled
using Microsoft.IdentityModel.Tokens; // Token validation parameters
using System.Security.Claims;// Claims for user identity
using System.Text;//secret key convert in byte array

var builder = WebApplication.CreateBuilder(args);

// JWT CONFIGURATION
var jwtconfig = builder.Configuration.GetSection("jwt");

//CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy.AllowAnyOrigin() //any origin can access API
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(static options =>)

namespace JWT_Authentication
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            // Add services to the container.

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
      }
   }
}
