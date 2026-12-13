import { provideHttpClient } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { routes } from './app.routes';

describe('routes', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideRouter(routes), provideHttpClient()] });
  });

  it('sends a new player from /game to pet creation', async () => {
    localStorage.clear();
    const harness = await RouterTestingHarness.create('/game');
    expect(harness.routeNativeElement!.textContent).toContain('Imię pupila');
  });
});
