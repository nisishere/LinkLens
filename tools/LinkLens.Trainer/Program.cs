using Microsoft.ML;
using Microsoft.ML.Data;

// Run from the LinkLens folder.
string dataPath = "data/features.csv";
string modelPath = "models/linklens.zip";

// The seed makes the results repeatable.
MLContext ml = new MLContext(seed: 1);

// 1. Load the table.
IDataView data = ml.Data.LoadFromTextFile<LinkRow>(dataPath, separatorChar: ',', hasHeader: true);

// 2. Keep 20% aside for testing. Links with the same host stay on the same side.
var split = ml.Data.TrainTestSplit(data, testFraction: 0.2,
    samplingKeyColumnName: nameof(LinkRow.Host), seed: 1);

// 3. Join the six inputs into one column, then choose the learning method.
var pipeline = ml.Transforms.Concatenate("Features",
        nameof(LinkRow.HostLength),
        nameof(LinkRow.SubdomainCount),
        nameof(LinkRow.HyphenCount),
        nameof(LinkRow.HostIsIpAddress),
        nameof(LinkRow.HasPunycode),
        nameof(LinkRow.HasSuspiciousWordInHost),
        nameof(LinkRow.HasBrandInWrongPlace))
    .Append(ml.BinaryClassification.Trainers.FastTree(
        labelColumnName: nameof(LinkRow.IsPhishing),
        featureColumnName: "Features"));

// 4. Train.
var model = pipeline.Fit(split.TrainSet);

// 5. Score it on both parts.
Report("Training set", split.TrainSet);
Report("Test set (never seen)", split.TestSet);

// 6. Save it for the API.
Directory.CreateDirectory("models");
ml.Model.Save(model, data.Schema, modelPath);
Console.WriteLine($"\nModel saved to {modelPath}");

void Report(string name, IDataView rows)
{
    var metrics = ml.BinaryClassification.Evaluate(model.Transform(rows),
        labelColumnName: nameof(LinkRow.IsPhishing));

    Console.WriteLine($"\n{name}");
    Console.WriteLine($"  Accuracy:  {metrics.Accuracy:P1}");
    Console.WriteLine($"  Precision: {metrics.PositivePrecision:P1}");
    Console.WriteLine($"  Recall:    {metrics.PositiveRecall:P1}");
}
