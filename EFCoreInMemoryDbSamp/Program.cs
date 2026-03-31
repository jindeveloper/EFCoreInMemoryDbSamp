using EFCoreInMemoryDbSamp.Context;
using EFCoreInMemoryDbSamp.Model;
using EFCoreInMemoryDbSamp.Services;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers().AddJsonOptions(options =>
{

    options.JsonSerializerOptions.PropertyNamingPolicy = null;
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;

});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//we need to add authorrepository 
builder.Services.AddScoped<IAuthorRepository, AuthorRepository>();

//we need to set the EF to use In Memory Database
builder.Services.AddDbContextFactory<MyDbContext>(options =>
{
    options.UseInMemoryDatabase("MyInMemory");
});

//we need to add automapper profiles
builder.Services.AddAutoMapper(typeof(AuthorProfile), typeof(BookProfile));

var app = builder.Build();

//we need some data when the application has started.
app.StartSeed();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
