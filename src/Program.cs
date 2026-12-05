using Microsoft.EntityFrameworkCore;
using ShoppingList.Contexts;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("AppDbContext"))
);

var app = builder.Build();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

using var scope = app.Services.CreateScope();
using var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
await context.Database.MigrateAsync();

app.UseHttpsRedirection();
app.Run();
