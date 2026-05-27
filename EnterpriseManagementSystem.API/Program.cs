using AutoMapper;
using EnterpriseManagementSystem.API.CustomMiddleware;
using EnterpriseManagementSystem.Application.Commands;
using EnterpriseManagementSystem.Application.Commands;
using EnterpriseManagementSystem.Application.Interfaces;
using EnterpriseManagementSystem.Application.Mappings;
using EnterpriseManagementSystem.Application.Interfaces;
using EnterpriseManagementSystem.Infrastructure.Repository;
using EnterpriseManagementSystem.Infrastructure.Data;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//AddAuthentication : JWT token
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])
        ),
        RoleClaimType = ClaimTypes.Role
    };
});

//Add CORS Service
builder.Services.AddCors(options =>
{
    options.AddPolicy("MyCorsPolicy", policy =>
    {
        policy.WithOrigins(
            "http://localhost:3000",
            "http://localhost:8080",
            "https://localhost:7297"
            )
        .AllowAnyHeader()
        .AllowAnyMethod();
    });
});

//Serilog Configuration
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo.Console()
    .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddAuthorization();

builder.Services.AddScoped<IStudentRepository, StudentRepository>();

//builder.Services.AddMediatR(typeof(Program)); //CQRS-Mediator Pattern //scan only API projects
builder.Services.AddMediatR(typeof(CreateStudentHandler).Assembly);


builder.Services.AddAutoMapper(typeof(ProductMapping)); //AutoMapper
//builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());//AutoMapper for multiple mapping classes

builder.Services.AddDbContext<MyDbContext>(e =>
    e.UseSqlServer(builder.Configuration.GetConnectionString("DBCS")));

var app = builder.Build();

app.UseSerilogRequestLogging(); //Serilog Request Logging

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<ExceptionMiddleware>();

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseCors("MyCorsPolicy");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
