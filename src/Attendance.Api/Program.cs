using Attendance.Application;
using Attendance.Infrastructure;
using Mapster;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();

// Adding the application services in ASP.NET Core DI.
builder.Services
    .AddApplicationServices()
    .AddInfrastructureServices()
    .AddMapster();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapScalarApiReference(scalarOptions =>
{
    scalarOptions.DarkMode = true;
    scalarOptions.HideModels = true;
    scalarOptions.DotNetFlag = false;
    scalarOptions.DocumentDownloadType = DocumentDownloadType.None;
    scalarOptions.Title = "Event Attendance API";
});

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
