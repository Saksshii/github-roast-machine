using MyApp.Services;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddHttpClient<IGitHubService, GitHubService>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Add Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "🏆 GitHub Roast Machine API",
        Version = "v1.0",
        Description = "A humorous REST API that fetches GitHub user repositories and generates funny roasts based on their coding habits.",
        Contact = new OpenApiContact
        {
            Name = "GitHub Roast Machine",
            Url = new Uri("https://github.com")
        }
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
app.UseHttpsRedirection();
app.UseCors("AllowAll");

// Enable Swagger middleware
if (app.Environment.IsDevelopment() || true)
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "GitHub Roast Machine API v1.0");
        c.RoutePrefix = string.Empty; // Swagger at root
        c.DocumentTitle = "🏆 GitHub Roast Machine";
    });
}

// Redirect root to Swagger
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

app.MapControllers();

app.Run();
