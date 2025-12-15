using Microsoft.EntityFrameworkCore;
using Storage;
using Storage.Interfaces;
using Storage.Repository;
using Storage.Services;




var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddDbContext<DataContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));



Console.WriteLine("ENV = " + builder.Environment.EnvironmentName);
Console.WriteLine("CS = " + builder.Configuration.GetConnectionString("Default"));




builder.Services.AddScoped<IBookRepository, EFBookRepository>();
builder.Services.AddScoped<IBookService, EFBookService>();
builder.Services.AddScoped<IDescriptionValidatorService, EFDescriptionValidatorService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();