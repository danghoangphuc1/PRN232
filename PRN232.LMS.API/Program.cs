using System.Text.Json.Serialization;
using PRN232.LMS.Services;

var builder = WebApplication.CreateBuilder(args);

// configure connection string (docker-compose provides this env)
var connection = builder.Configuration.GetConnectionString("DefaultConnection")
                 ?? builder.Configuration["ConnectionStrings:DefaultConnection"]
                 ?? "Server=DESKTOP-AE16LJ7\\SQLEXPRESS;Database=LmsDb;User Id=sa;Password=12345;TrustServerCertificate=True;";

// register DbContext, repositories and services via Services extension
builder.Services.AddLmsServices(connection);

builder.Services.AddControllers().AddJsonOptions(opts =>
{
    opts.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// redirect root "/" to Swagger UI
app.MapGet("/", () => Results.Redirect("/swagger"));

// map API controllers
app.MapControllers();

app.Run();