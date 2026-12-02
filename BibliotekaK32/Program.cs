using BibliotekaK32.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();//szukanie w controllers
builder.Services.AddDbContext<LibraryContext>(options =>
options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection" ?? "Data Source = library.db"))
);

var app = builder.Build();

using var scope = app.Services.CreateScope();
var db =scope.ServiceProvider.GetRequiredService<LibraryContext>();
db.Database.Migrate();

app.UseAuthorization();

app.MapControllers();
app.UseDefaultFiles();
app.UseStaticFiles();

app.Run();
