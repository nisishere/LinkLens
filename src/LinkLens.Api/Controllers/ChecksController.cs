using LinkLens.Api.Ml;
using LinkLens.Api.Models;
using LinkLens.Features;
using Microsoft.AspNetCore.Mvc;

namespace LinkLens.Api.Controllers;

[ApiController]
[Route("api/checks")]
public class ChecksController : ControllerBase
{
    private readonly FeatureExtractor _extractor;

    private readonly RiskScorer _scorer;

    private readonly PhishingModel _model;

    public ChecksController(FeatureExtractor extractor, RiskScorer scorer, PhishingModel model)
    {
        _extractor = extractor;
        _scorer = scorer;
        _model = model;
    }

    [HttpPost]
    public ActionResult<CheckResult> Check(CheckRequest request)
    {
        UrlFeatures? features = _extractor.Extract(request.Url);
        if (features == null)
        {
            return BadRequest(new { error = "Enter a valid http or https link." });
        }

        RiskResult risk = _scorer.Calculate(features);

        CheckResult result = new CheckResult();
        result.Url = request.Url!;
        result.Score = risk.Score;
        result.Reasons = risk.Reasons;
        result.ModelPercent = (int)Math.Round(_model.Predict(features) * 100);

        return Ok(result);
    }
}
