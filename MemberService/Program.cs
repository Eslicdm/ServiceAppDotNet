using DotNetEnv;
using MemberService.Core.Config;
using MemberService.Core.Exception;
using MemberService.Member.Repository;
using Microsoft.EntityFrameworkCore;
using MemberServiceLogic = MemberService.Member.Service.MemberService;

Env.Load();

var builder = WebApplication.CreateBuilder(args);

// 1. Add Configuration and Services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 2. Database Configuration
var dbName = Environment.GetEnvironmentVariable("MEMBER_DB_NAME") ?? "member_db";
var dbUser = Environment.GetEnvironmentVariable("MEMBER_DB_USERNAME") ?? "postgres";
var dbPass = Environment.GetEnvironmentVariable("MEMBER_DB_PASSWORD") ?? "postgres";
var connectionString = 
    $"Host=localhost;Port=5435;Database={dbName};Username={dbUser};Password={dbPass}";

builder.Services.AddDbContext<MemberDbContext>(options =>
    options.UseNpgsql(connectionString));

// Register generic DbContext to resolve to MemberDbContext for the Repository
builder.Services.AddScoped<DbContext>(provider => provider.GetRequiredService<MemberDbContext>());

// 3. Register Application Services
builder.Services.AddScoped<MemberRepository>();
builder.Services.AddScoped<MemberServiceLogic>();

// 4. Security Configuration (Extension method from SecurityConfig.cs)
builder.Services.AddMemberServiceSecurity(builder.Configuration);

// 5. Exception Handling
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

// 6. Configure Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();