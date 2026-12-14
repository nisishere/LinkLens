using LinkLens.Features;
using Microsoft.ML;

namespace LinkLens.Api.Ml;

public class PhishingModel
{
    private readonly PredictionEngine<ModelInput, ModelOutput> _engine;
    private readonly object _lock = new();

    // Runs once, when the API starts.
    public PhishingModel(string modelPath)
    {
        MLContext ml = new MLContext();
        ITransformer model = ml.Model.Load(modelPath, out _);
        _engine = ml.Model.CreatePredictionEngine<ModelInput, ModelOutput>(model);
    }

    public float Predict(UrlFeatures features)
    {
        ModelInput input = new ModelInput();
        input.HostLength = features.HostLength;
        input.SubdomainCount = features.SubdomainCount;
        input.HyphenCount = features.HyphenCount;
        input.HostIsIpAddress = features.HostIsIpAddress ? 1 : 0;
        input.HasPunycode = features.HasPunycode ? 1 : 0;
        input.HasSuspiciousWordInHost = features.HasSuspiciousWordInHost ? 1 : 0;
        input.HasBrandInWrongPlace = features.HasBrandInWrongPlace ? 1 : 0;

        // A PredictionEngine can handle only one request at a time.
        lock (_lock)
        {
            return _engine.Predict(input).Probability;
        }
    }
}
