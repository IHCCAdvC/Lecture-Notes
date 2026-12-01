using Microsoft.EntityFrameworkCore;
using VinylShelf.Core.Data;
using VinylShelf.Core.Interfaces;
using VinylShelf.Core.Repositories;
using VinylShelf.Core.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                       ?? "Data Source=vinylshelf.db";

builder.Services.AddDbContext<VinylDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddScoped<IRecordRepository, RecordRepository>();
builder.Services.AddScoped<RecordService>();

builder.Services.AddControllers();

builder.Services.AddOpenApi();

var app = builder.Build();

// Database Initialization (Auto-creates the .db file on startup)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<VinylDbContext>();
    db.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();


app.UseCors(policy => policy
    .AllowAnyOrigin()
    .AllowAnyMethod()
    .AllowAnyHeader());

app.Run();