using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SmartHire.API.Middleware;
using SmartHire.Application.Interfaces;
using SmartHire.Application.Services;
using SmartHire.Infrastructure.Contracts;
using SmartHire.Infrastructure.DataContext;
using SmartHire.Infrastructure.Repositories;
using System.Text;
using Microsoft.Extensions.Azure;

var builder = WebApplication.CreateBuilder(args);

// Get connection string from appsettings.json
var connectionString = builder.Configuration.GetConnectionString("SmartConnection");

// Add services to the container
builder.Services.AddControllers(); // Registers controllers for API

// Configure Entity Framework with SQL Server
builder.Services.AddDbContext<SmartHireDbContext>(options =>
    options.UseSqlServer(connectionString));

// Configure JWT authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false; // For dev environments (disable HTTPS requirement)
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true, // Ensure the token was issued by a trusted issuer
        ValidateAudience = true, // Ensure the token is intended for the correct audience
        ValidateLifetime = true, // Ensure the token hasn't expired
        ValidateIssuerSigningKey = true, // Validate the security key used to sign the token
        ValidIssuer = builder.Configuration["Jwt:Issuer"], // Get issuer from config
        ValidAudience = builder.Configuration["Jwt:Audience"], // Get audience from config
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])) // Get signing key from config
    };
});

// Register application services for dependency injection
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IUserContract, UserRepository>();
builder.Services.AddScoped<IEmployerContract, EmployerRepository>();
builder.Services.AddScoped<IJobSeekerContract, JobSeekerRepository>();
builder.Services.AddScoped<IResumeContract, ResumeRepository>();
builder.Services.AddScoped<IApplicationContract, ApplicationRepository>();

builder.Services.AddScoped<IEmailService, EmailService>();


builder.Services.AddScoped<IAuthenticationService, AuthenticationServices>();
builder.Services.AddScoped<IRegistrationService, RegistrationServices>();
builder.Services.AddScoped<IProfileService, ProfileServices>();
builder.Services.AddScoped<IAdminService, AdminServices>();
builder.Services.AddScoped<IJobContract, JobRepository>();
builder.Services.AddScoped<IJobService, JobServices>();
builder.Services.AddScoped<IResumeService, ResumeService>();
builder.Services.AddScoped<IApplicationService, ApplicationServices>();


// Enable Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Swagger JWT Token Authorization Configuration
#region swagger token plug in generation code
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "JWTToken_Auth_API",
        Version = "v1"
    });

    // Add JWT Bearer Authorization to Swagger UI
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Authorization header using the Bearer scheme. \r\n\r\nEnter 'Bearer' [space] and then your token in the text input below.\r\n\r\nExample: \"Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...\"",
    });

    // Add global security requirement
    c.AddSecurityRequirement(new OpenApiSecurityRequirement {
        {
            new OpenApiSecurityScheme {
                Reference = new OpenApiReference {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {} // No scopes required
        }
    });
});
#endregion

// Configure CORS to allow requests from specific origins
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
builder.Services.AddAzureClients(clientBuilder =>
{
    clientBuilder.AddBlobServiceClient(builder.Configuration["AzureStorage:ConnectionString1:blobServiceUri"]!).WithName("AzureStorage:ConnectionString1");
    clientBuilder.AddQueueServiceClient(builder.Configuration["AzureStorage:ConnectionString1:queueServiceUri"]!).WithName("AzureStorage:ConnectionString1");
    clientBuilder.AddTableServiceClient(builder.Configuration["AzureStorage:ConnectionString1:tableServiceUri"]!).WithName("AzureStorage:ConnectionString1");
});

// Build the WebApplication object
var app = builder.Build();

// Use global exception handling middleware
app.UseGlobalExceptionHandler();


// Configure CORS to allow requests from specific origins
app.UseCors("AllowAngularApp");

// Configure middleware pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger(); // Enable Swagger UI in development
    app.UseSwaggerUI();
}

app.UseAuthentication(); // Enable JWT authentication
app.UseAuthorization();  // Enable authorization checks

app.UseHttpsRedirection(); // Force HTTPS

app.MapControllers(); // Map controller endpoints

app.Run(); // Run the application
