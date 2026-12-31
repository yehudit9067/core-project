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
builder.Services.AddOpenApi();
builder.Services.AddSingleton<ITripService, TripService>();
builder.Services.AddSingleton<IUserService, UserService>();

var app = builder.Build();
app.UseErrorHandling();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
        options.SwaggerEndpoint("/openapi/v1.json", "TravelApi v1"));
}

// Maintenance middleware goes right after Swagger, so the Swagger UI stays reachable.
app.UseMaintenance();

app.UseHttpsRedirection();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

app.Run();
