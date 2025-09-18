using TruIDApiPOC.Middleware;
using TruIDApiPOC.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddSingleton<PartnerRepository>();
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.

// Use TruID Auth Middleware before controllers
app.UseTruIDAuth();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
