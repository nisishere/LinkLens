import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { App } from './app';

describe('App', () => {
  it('renders the heading', async () => {
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [provideHttpClient()],
    }).compileComponents();
    const fixture = TestBed.createComponent(App);
    await fixture.whenStable();
    expect(fixture.nativeElement.querySelector('h1')?.textContent).toContain('LinkLens');
  });

  it('shows the risk label for an example link', async () => {
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();
    const fixture = TestBed.createComponent(App);
    await fixture.whenStable();

    const buttons = fixture.nativeElement.querySelectorAll('.examples button');
    buttons[1].click();
    TestBed.inject(HttpTestingController)
      .expectOne('/api/checks')
      .flush({ url: 'http://192.168.1.1/login', score: 55, modelPercent: 72, reasons: ['A reason'] });
    await fixture.whenStable();

    expect(fixture.nativeElement.querySelector('h2')?.textContent).toContain('Medium risk');
  });

  it('raises the level and hides 100% when the model is very confident', async () => {
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();
    const fixture = TestBed.createComponent(App);
    await fixture.whenStable();

    fixture.nativeElement.querySelectorAll('.examples button')[2].click();
    TestBed.inject(HttpTestingController)
      .expectOne('/api/checks')
      .flush({ url: 'x', score: 40, modelPercent: 100, reasons: ['A reason'] });
    await fixture.whenStable();

    const text = fixture.nativeElement.textContent;
    expect(text).toContain('High risk');
    expect(text).toContain('over 99% likely phishing');
  });
});
