using LinkLens.Api.Models;
using LinkLens.Features;
using Microsoft.AspNetCore.Mvc;

namespace LinkLens.Api.Controllers;

[ApiController]
[Route("api/checks")]
public class ChecksController : ControllerBase
{
    private readonly FeatureExtractor _extractor;

    public ChecksController(FeatureExtractor extractor)
    {
        _extractor = extractor;
    }

    [HttpPost]
    public ActionResult<CheckResult> Check(CheckRequest request)
    {
        UrlFeatures? features = _extractor.Extract(request.Url);
        if (features == null)
        {
            return BadRequest(new { error = "Enter a valid http or https link." });
        }

        // Step 1: hardcoded result. Step 3 replaces this with a rule-based score.
        CheckResult result = new CheckResult();
        result.Url = request.Url!;
        result.Score = 42;
        result.Reasons.Add("Placeholder score. No checks are applied yet.");

        return Ok(result);
    }
}
