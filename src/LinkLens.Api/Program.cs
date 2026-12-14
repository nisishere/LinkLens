using LinkLens.Features;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddScoped<FeatureExtractor>();
builder.Services.AddScoped<RiskScorer>();

var app = builder.Build();

app.MapControllers();

app.Run();
