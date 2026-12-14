using LinkLens.Api.Ml;
using LinkLens.Features;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddScoped<FeatureExtractor>();
builder.Services.AddScoped<RiskScorer>();

// Singleton: load the model once and share it with every request.
string modelPath = Path.Combine(AppContext.BaseDirectory, "models", "linklens.zip");
builder.Services.AddSingleton(new PhishingModel(modelPath));

var app = builder.Build();

app.MapControllers();

app.Run();
