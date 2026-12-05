using Microsoft.EntityFrameworkCore;
using ShoppingList.Contexts;
using ShoppingList.UseCases;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi().AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("AppDbContext"))
);

builder.Services.AddScoped<ICreateUserUseCase, CreateUserUseCase>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

using var scope = app.Services.CreateScope();
using var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
await context.Database.MigrateAsync();

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
