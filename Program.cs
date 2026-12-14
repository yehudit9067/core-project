using System.Text.Json.Serialization;
using TravelApi.Interfaces;
using TravelApi.Middleware;
using TravelApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<ITripService, TripService>();
builder.Services.AddSingleton<IUserService, UserService>();

var app = builder.Build();
app.UseErrorHandling();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Maintenance middleware goes right after Swagger, so the Swagger UI stays reachable.
app.UseMaintenance();

app.UseHttpsRedirection();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

app.Run();
