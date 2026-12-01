using TeamPulse.Models;
using TeamPulse.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.Configure<TeamPulseDataBaseSettings>(
    builder.Configuration.GetSection("TeamPulseDatabase"));

builder.Services.AddSingleton<TicketService>();

builder.Services.AddOpenApi();

// builder.Services.AddControllers()
//     .AddJsonOptions(options =>
//     {
//         //todo test if this is needed
//         options.JsonSerializerOptions.PropertyNamingPolicy = null;
//         options.JsonSerializerOptions.Converters.Add(new StatusConverter());
//     });


//TODO change this to base config
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapOpenApi();
app.MapScalarApiReference();
app.MapControllers();

app.UseCors(policy => policy
    .AllowAnyOrigin()
    .AllowAnyMethod()
    .AllowAnyHeader());

app.Run();
