import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';

interface CheckResult {
  url: string;
  score: number;
  modelPercent: number;
  reasons: string[];
}

@Component({
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  private readonly http = inject(HttpClient);

  protected readonly result = signal<CheckResult | null>(null);
  protected readonly error = signal('');

  protected readonly examples = [
    'https://google.com',
    'http://192.168.1.1/login',
    'https://paypal.com@secure-login-verify.example.com',
  ];

  // 0 = no signs, 1 = low, 2 = medium, 3 = high.
  // The model can raise the level by one, but never lower it.
  protected riskLevel(result: CheckResult): number {
    let level = 0;
    if (result.score >= 60) level = 3;
    else if (result.score >= 30) level = 2;
    else if (result.score > 0) level = 1;

    if (result.modelPercent >= 80) level = Math.min(level + 1, 3);
    return level;
  }

  protected riskLabel(level: number): string {
    return ['No warning signs found', 'Low risk', 'Medium risk', 'High risk'][level];
  }

  // A model is never completely certain, so avoid showing 0% or 100%.
  protected modelText(percent: number): string {
    if (percent >= 100) return 'over 99%';
    if (percent <= 0) return 'under 1%';
    return `${percent}%`;
  }

  protected check(event: Event, url: string): void {
    event.preventDefault();
    this.result.set(null);
    this.error.set('');

    this.http.post<CheckResult>('/api/checks', { url }).subscribe({
      next: (result) => this.result.set(result),
      error: (e: HttpErrorResponse) =>
        this.error.set(e.error?.error ?? 'Could not reach the API. Is it running?'),
    });
  }
}
