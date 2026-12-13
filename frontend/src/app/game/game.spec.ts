import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { Game } from './game';

describe('Game', () => {
  beforeEach(() => {
    localStorage.setItem('pupilo.pet', JSON.stringify({ id: '1' }));
    TestBed.configureTestingModule({
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    });
  });

  function open(status: number) {
    TestBed.createComponent(Game);
    TestBed.inject(HttpTestingController)
      .expectOne((r) => r.url.endsWith('/api/pets/1'))
      .flush(null, { status, statusText: 'error' });
  }

  it('forgets a pet the server does not know and goes back to creation', () => {
    const navigate = spyOn(TestBed.inject(Router), 'navigate');
    open(404);
    expect(localStorage.getItem('pupilo.pet')).toBeNull();
    expect(navigate).toHaveBeenCalledWith(['/']);
  });

  it('keeps the pet when the server is only unavailable', () => {
    open(500);
    expect(localStorage.getItem('pupilo.pet')).not.toBeNull();
  });

  it('shows four bars and marks the low one', () => {
    const fixture = TestBed.createComponent(Game);
    TestBed.inject(HttpTestingController)
      .expectOne((r) => r.url.endsWith('/api/pets/1'))
      .flush({ id: '1', name: 'Burek', variant: 'a' as const, hunger: 62, energy: 41, mood: 75, hygiene: 28 });
    fixture.detectChanges();
    const el = fixture.nativeElement as HTMLElement;
    expect([...el.querySelectorAll('meter')].map((m) => m.value)).toEqual([62, 41, 75, 28]);
    expect([...el.querySelectorAll('strong')].length).toBe(1);
  });
});
