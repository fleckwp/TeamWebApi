using Microsoft.EntityFrameworkCore;
using TeamWebApi.Data;
using NSwag.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Register the database context to use SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register NSwag services for API documentation
builder.Services.AddOpenApiDocument(config =>
{
    config.Title = "Team Web API";
    config.Version = "v1";
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // Use NSwag for API documentation in development
    app.UseOpenApi();
    app.UseSwaggerUi();  
}

//app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();