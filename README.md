# LinkLens

Paste a link and get a phishing risk level, with the reasons behind it.

LinkLens combines two checks:
- **Rules** that look at the whole link and explain each warning.
- **A machine learning model** that looks at the host and estimates how likely it is to be phishing.

**Stack:** .NET 10, ASP.NET Core, ML.NET (FastTree), Angular 22

## How it works

1. `FeatureExtractor` measures the link.
2. `RiskScorer` adds points for each warning sign, up to 100.
3. The model returns a phishing probability.
4. The screen shows a risk level. A model estimate of 80% or more raises the level by one. The model can never lower it, because it misses many phishing links and cannot see the whole link.

### Rules

| Signal | Points |
|---|---|
| IP address instead of a domain name | 35 |
| Brand name on a site that is not the brand's | 35 |
| `@` before the host | 30 |
| Punycode (lookalike characters) | 25 |
| Three or more subdomains | 15 |
| Suspicious word, such as `login` or `verify` | 10 |
| Plain `http://` | 10 |
| Three or more hyphens in the host | 10 |
| Longer than 75 characters | 10 |

The weights are hand-picked starting values, not learned from data.

### Model features

All are measured on the host, with a leading `www.` removed:

host length, subdomain count, hyphen count, IP address, punycode, suspicious word, brand in the wrong place

## Data

[PhiUSIIL Phishing URL Dataset](https://archive.ics.uci.edu/dataset/967/phiusiil+phishing+url+dataset) from the UCI Machine Learning Repository: 235,795 links, of which 134,850 are genuine and 100,945 are phishing. Only the URL and label columns are used. All features are computed by the same code the API uses.

The data is split 80/20 into training and test sets. Links with the same host stay on the same side, so the model is tested on hosts it has not seen.

## Results

| Test set | First model | With brand feature |
|---|---|---|
| Accuracy | 76.8% | 76.9% |
| Precision | 81.1% | 81.2% |
| Recall | 58.0% | 58.1% |

- Training results (76.5% accuracy, 82.0% precision, 58.2% recall) are close to test results, so there is no sign of overfitting.
- Always answering "genuine" would be about 57% accurate and catch no phishing.
- Brand detection barely changed the overall scores, because it applies to 1,441 links (under 1%). About 94% of those are phishing. For `https://google.com.example.net`, the estimate rose from 64% to 98%.

## What I learned about bias in the data

Every genuine link in the dataset is an `https://www.` homepage. A model can learn that accident instead of real signs of phishing.

To reduce this, the model ignores the scheme, a leading `www.` and the path. The rules still check the whole link.

## Known limitations

- **It misses about 42% of phishing links** in the test set.
- **Genuine subdomains are overrated.** `https://mail.google.com` gets 59%. In the data, 71% of links with one subdomain are phishing, compared with 28% with none.
- **IP addresses always look like phishing.** No genuine link in the data uses one, so a home router such as `192.168.1.1` scores over 99%.
- **Brand matching is simple.** It covers seven brands and a few country domains. It also matches words inside other words, such as `apple` in `pineapple`.
- **Some invalid addresses are accepted**, such as a host ending in a number (`192.google.com.1.1`).
- **The path is invisible to the model**, and shared hosting sites look the same whatever they contain.
- **The scores are for this dataset.** Real-world results are likely to differ. A low result does not mean a link is safe.

## Run it

Requirements: .NET 10 SDK, and Node.js 22.22.3+ or 24.15+.

Terminal 1:

    dotnet run --project src/LinkLens.Api --launch-profile http

Terminal 2:

    cd web
    npm install
    npm start

Open http://localhost:4200.

## Retrain the model

Download the dataset and save it as `data/PhiUSIIL_Phishing_URL_Dataset.csv`, then run from the project folder:

    dotnet run --project tools/LinkLens.DataPrep
    dotnet run --project tools/LinkLens.Trainer

The model is saved to `models/linklens.zip`.

## Test

    dotnet test
    cd web && npm test

## Project layout

| Folder | Contents |
|---|---|
| `src/LinkLens.Api` | API and model loading |
| `src/LinkLens.Features` | feature extraction and rules |
| `tools/LinkLens.DataPrep` | builds the training table |
| `tools/LinkLens.Trainer` | trains and evaluates the model |
| `tests` | xUnit tests |
| `web` | Angular app |

## Next steps

- Add more varied genuine links, including subdomains and paths
- Try letting the model read the host text
- Reject invalid hosts and match brand names as whole words
- Follow redirects, with protection against server-side request forgery (SSRF)
- Save check history, private to each visitor
- Deploy a live demo
