using LinkLens.Features;
using Microsoft.VisualBasic.FileIO;

// Run from the LinkLens folder.
string inputPath = "data/PhiUSIIL_Phishing_URL_Dataset.csv";
string outputPath = "data/features.csv";

FeatureExtractor extractor = new FeatureExtractor();
int written = 0;
int skipped = 0;

// TextFieldParser reads CSV properly, including commas inside quotes.
using TextFieldParser reader = new TextFieldParser(inputPath);
reader.SetDelimiters(",");
reader.HasFieldsEnclosedInQuotes = true;

using StreamWriter writer = new StreamWriter(outputPath);
writer.WriteLine("HostLength,SubdomainCount,HyphenCount,HostIsIpAddress,HasPunycode,HasSuspiciousWordInHost,HasBrandInWrongPlace,IsPhishing,Host");

// The first line holds the column names. Find the two we need.
string[] header = reader.ReadFields()!;
int urlColumn = Array.IndexOf(header, "URL");
int labelColumn = Array.IndexOf(header, "label");

while (!reader.EndOfData)
{
    string[] row = reader.ReadFields()!;
    UrlFeatures? features = extractor.Extract(row[urlColumn]);

    // Skip anything the app itself would reject.
    if (features == null)
    {
        skipped++;
        continue;
    }

    writer.WriteLine(string.Join(',',
        features.HostLength,
        features.SubdomainCount,
        features.HyphenCount,
        ToNumber(features.HostIsIpAddress),
        ToNumber(features.HasPunycode),
        ToNumber(features.HasSuspiciousWordInHost),
        ToNumber(features.HasBrandInWrongPlace),
        // The dataset uses 0 for phishing, so flip it: 1 = phishing.
        ToNumber(row[labelColumn] == "0"),
        features.Host));
    written++;
}

Console.WriteLine($"Rows written: {written}");
Console.WriteLine($"Rows skipped: {skipped}");

static int ToNumber(bool value)
{
    return value ? 1 : 0;
}
