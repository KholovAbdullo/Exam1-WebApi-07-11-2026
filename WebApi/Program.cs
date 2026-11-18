
using Appilication.Interfaces;
using Appilication.Servise;
using Domain.Interfaces;
using Infrastructure.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using WebApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();


builder.Services.AddScoped<Database>();
builder.Services.AddScoped<IPatientsRepository,PatientsRepository>();
builder.Services.AddScoped<IPatientsService,PatientsService>();

builder.Services.AddScoped<IDoctorsRepository,DoctorsRepository>();
builder.Services.AddScoped<IDoctorsService,DoctorsService>();

builder.Services.AddScoped<IRoomsRepository,RoomsRepository>();
builder.Services.AddScoped<IRoomsService,RoomService>();

builder.Services.AddDbContext<Database>(options=>options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.UseMiddleware<RequestLoggingMiddleware>();
app.Run();