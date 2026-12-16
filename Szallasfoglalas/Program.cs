using Microsoft.EntityFrameworkCore;
using Szallasfoglalas.Middleware;
using Szallasfoglalas.Services;
using System.Text.Json.Serialization;
using Szallasfoglalas.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers().AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<PensionDbContext>(o => o.UseSqlite(builder.Configuration.GetConnectionString("SzallasfoglalasDbConnection")));
builder.Services.AddScoped<BookingService>();
builder.Services.AddScoped<StatisticsService>();

var app = builder.Build();
app.UseMiddleware<ExceptionHandlingMiddleware>();
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.MapControllers();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PensionDbContext>();
    await db.Database.MigrateAsync();
    await DbInitializer.SeedAsync(db);
}
app.Run();

public partial class Program { }