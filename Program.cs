using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.EntityFrameworkCore;
using WebApiDocker.Data;
using WebApiDocker.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<DataContext>(opt =>
	opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

builder.Services.AddCors();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.MapOpenApi();
}
app.UseCors(opt => opt.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin());


app.UseHttpsRedirection();

app.UseAuthorization();

using (var scope = app.Services.CreateAsyncScope())
{
	var context = scope.ServiceProvider.GetRequiredService<DataContext>();
	context.Database.Migrate();
	Console.WriteLine($"context.JunkFoods.Any() {context.JunkFoods.Any()}");

	if (!context.JunkFoods.Any())
	{
		context.JunkFoods.AddRange(
			new JunkFood { Name = "Pioner", Price = 1800, Quantity = 5 },
			new JunkFood { Name = "Sony", Price = 2100, Quantity = 8 },
			new JunkFood { Name = "JVC", Price = 5300, Quantity = 3 },
			new JunkFood { Name = "Sansung", Price = 4400, Quantity = 6 }
		);
		context.SaveChanges();
	}
}

app.MapGet("/products", async (DataContext db) => await db.JunkFoods.ToListAsync());

app.MapGet("/products/{id}", async (int id, DataContext db) => await db.JunkFoods.FirstOrDefaultAsync(j => j.Id == id));

app.MapPost("/products", async (JunkFood junkfood, DataContext db) =>
{
	db.JunkFoods.Add(junkfood);
	await db.SaveChangesAsync();
	return Results.Ok();
});

app.MapDelete("/products/{id}", async (int id, DataContext db) =>
{
	var junkFood = await db.JunkFoods.FindAsync(id);
	if (junkFood is null) return Results.NotFound();
	db.JunkFoods.Remove(junkFood);
	await db.SaveChangesAsync();
	return Results.NoContent();
});

app.MapControllers();

app.Run();