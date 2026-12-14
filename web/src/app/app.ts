import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';

interface CheckResult {
  url: string;
  score: number;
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
