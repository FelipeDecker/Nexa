using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Nexa.Catalog.Api.Data;
using Nexa.Catalog.Api.Repositories;
using Nexa.Catalog.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

const string FrontCorsPolicy = "NexaFront";

builder.Services.AddCors(options =>
{
    options.AddPolicy(FrontCorsPolicy, policy =>
    {
        policy.WithOrigins("http://localhost:5261", "https://localhost:7283")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddProblemDetails();

builder.Services.AddDbContext<CatalogDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("CatalogDb")));

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

builder.Services.AddScoped<IVenueService, VenueService>();
builder.Services.AddScoped<IShowService, ShowService>();
builder.Services.AddScoped<ITicketTypeService, TicketTypeService>();

builder.Services.AddOpenApiDocument(document =>
{
    document.Title = "Nexa";
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseExceptionHandler();
app.UseStatusCodePages();

app.UseHttpsRedirection();

app.UseCors(FrontCorsPolicy);

app.UseAuthorization();

app.MapControllers();

app.Run();
