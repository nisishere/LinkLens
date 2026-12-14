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

  protected riskLevel(score: number): string {
    if (score >= 60) return 'High risk';
    if (score >= 30) return 'Medium risk';
    if (score > 0) return 'Low risk';
    return 'No warning signs found';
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
