namespace LinkLens.Api.Ml;

public class ModelOutput
{
    // Between 0 and 1. Higher means more likely phishing.
    public float Probability { get; set; }
}
