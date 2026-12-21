using Armory.Application.Resources;
using Armory.Application.Rarities;
using Armory.Application.Classes;
using Armory.Application.Weapons;
using Armory.Infrastructure.Weapons;
using Armory.Infrastructure.Classes;
using Armory.Infrastructure.Persistence;
using Armory.Infrastructure.Rarities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
{
    options.SuppressMapClientErrors = true;
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(entry => entry.Value?.Errors.Count > 0)
            .SelectMany(entry => entry.Value!.Errors.Select(_ => new
            {
                field = ModelStateField(entry.Key),
                message = ErrorMessages.InvalidValue
            }))
            .ToArray();
        return new UnprocessableEntityObjectResult(new { errors });
    };
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<ArmoryDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IRarityRepository, RarityRepository>();
builder.Services.AddScoped<IClassRepository, ClassRepository>();
builder.Services.AddScoped<ClassService>();
builder.Services.AddScoped<IWeaponRepository, WeaponRepository>();
builder.Services.AddScoped<WeaponService>();

var app = builder.Build();

app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
{
    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
    await context.Response.WriteAsJsonAsync(new
    {
        errors = new[] { new { field = (string?)null, message = ErrorMessages.InternalError } }
    });
}));

app.UseStatusCodePages(async statusContext =>
{
    var response = statusContext.HttpContext.Response;
    await response.WriteAsJsonAsync(new
    {
        errors = new[] { new { field = (string?)null, message = ErrorMessages.RequestFailed } }
    });
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();

static string? ModelStateField(string key)
{
    if (string.IsNullOrEmpty(key) || key == "$" || key.Equals("request", StringComparison.OrdinalIgnoreCase))
        return null;

    if (key.StartsWith("$.")) key = key[2..];
    return JsonNamingPolicy.CamelCase.ConvertName(key);
}

public partial class Program { }
