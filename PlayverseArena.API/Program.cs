using Microsoft.EntityFrameworkCore;
using PlayverseArena.API.Core_DI;
using PlayverseArena.Core.Utilities;
using PlayverseArena.Infrastructure.Context;

var builder = WebApplication.CreateBuilder(args);

// Bind AppSettings with appsettings.json
builder.Services.Configure<AppSettings>(builder.Configuration);
builder.Services.AddSingleton(
    builder.Configuration.Get<AppSettings>()!
);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<PlayverseArenaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Dbcs")));
builder.Services.AddBALDependencies();
builder.Services.AddDALDependencies();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
