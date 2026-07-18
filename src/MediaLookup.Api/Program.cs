using MediaLookup.Domain.Serialization;
using MediaLookup.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Load provider credentials from environment variables too (e.g. Providers__Tmdb__ApiKey),
// so secrets never live in committed config (see §8).
builder.Configuration.AddEnvironmentVariables();

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        // Enums serialise as the lowercase tokens from the §7 contract.
        options.JsonSerializerOptions.Converters.Add(new CamelCaseEnumConverter());
        options.JsonSerializerOptions.DefaultIgnoreCondition =
            System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddMediaLookupInfrastructure(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();

/// <summary>Exposed so the integration test host can reference the entry point.</summary>
public partial class Program
{
}
