using Microsoft.EntityFrameworkCore;
using PeopleManager.Repository;
using PeopleManager.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

//var connectionString = builder.Configuration.GetConnectionString(nameof(PeopleManagerDbContext));
builder.Services.AddDbContext<PeopleManagerDbContext>(options =>
{
    options.UseInMemoryDatabase(nameof(PeopleManagerDbContext));
    //options.UseSqlServer(connectionString);
});

//Add Swagger UI
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

//Add Services
builder.Services.AddScoped<FunctionService>();
builder.Services.AddScoped<PersonService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapSwagger();
    app.UseSwaggerUI();

    using var scope = app.Services.CreateScope();

    var database = scope.ServiceProvider.GetRequiredService<PeopleManagerDbContext>();
    if (database.Database.IsInMemory())
    {
        database.AddDemoData();
    }
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
