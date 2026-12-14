using LinkLens.Features;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddScoped<FeatureExtractor>();

var app = builder.Build();

app.MapControllers();

app.Run();
