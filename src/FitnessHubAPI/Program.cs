using FitnessHubAPI.Data;
using FitnessHubAPI.Repositories;
using FitnessHubAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddRazorPages();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register JSON data service
builder.Services.AddSingleton<JsonDataService>();

// Register repositories
builder.Services.AddSingleton<IClientRepository, ClientRepository>();
builder.Services.AddSingleton<IInstructorRepository, InstructorRepository>();
builder.Services.AddSingleton<ISessionRepository, SessionRepository>();
builder.Services.AddSingleton<IGearRepository, GearRepository>();

// Register services
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IInstructorService, InstructorService>();
builder.Services.AddScoped<ISessionService, SessionService>();
builder.Services.AddScoped<IGearService, GearService>();

// HttpClient for Razor Pages
builder.Services.AddHttpClient();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Fitness Hub API v1");
    c.RoutePrefix = "swagger";
});

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseCors("AllowAll");
app.UseRouting();
app.UseAuthorization();

// Map Razor Pages (must be before API controllers)
app.MapRazorPages();

// Map API Controllers
app.MapControllers();

// API info endpoint
app.MapGet("/api/v1/info", () => new
{
    message = "Fitness Hub API",
    version = "1.0.0",
    endpoints = new
    {
        swagger = "/swagger",
        clients = "/api/v1/clients",
        instructors = "/api/v1/instructors",
        sessions = "/api/v1/sessions",
        gear = "/api/v1/gear"
    }
}).WithName("ApiInfo").WithTags("Info");

app.Run();

