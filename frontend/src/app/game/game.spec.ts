import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { HubConnectionState } from '@microsoft/signalr';
import { Game } from './game';
import { PET_HUB } from './pet-hub';

describe('Game', () => {
  const pet = { id: '1', name: 'Burek', variant: 'a' as const, hunger: 62, energy: 41, mood: 75, hygiene: 28 };
  let push: (p: typeof pet) => void;
  let reconnecting: () => void;
  let reconnected: () => void;
  let hub: ReturnType<typeof fakeHub>;

  function fakeHub() {
    return {
      state: HubConnectionState.Disconnected,
      start: jasmine.createSpy('start').and.callFake(async () => {
        hub.state = HubConnectionState.Connected;
      }),
      stop: jasmine.createSpy('stop').and.resolveTo(),
      invoke: jasmine.createSpy('invoke').and.resolveTo(),
      on: (_: string, f: typeof push) => (push = f),
      onreconnecting: (f: () => void) => (reconnecting = f),
      onreconnected: (f: () => void) => (reconnected = f),
    };
  }

  beforeEach(() => {
    localStorage.setItem('pupilo.pet', JSON.stringify({ id: '1' }));
    hub = fakeHub();
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: PET_HUB, useValue: () => hub },
      ],
    });
  });

  const requests = () =>
    TestBed.inject(HttpTestingController).match((r) => r.url.endsWith('/api/pets/1'));

  async function open() {
    const fixture = TestBed.createComponent(Game);
    const first = requests();
    await fixture.whenStable(); // lets start + Subscribe finish
    [...first, ...requests()].forEach((r) => r.flush(pet));
    fixture.detectChanges();
    const el = fixture.nativeElement as HTMLElement;
    const bars = () => [...el.querySelectorAll('meter')].map((m) => m.value);
    return { fixture, el, bars };
  }

  function fail(status: number) {
    TestBed.createComponent(Game);
    requests()[0].flush(null, { status, statusText: 'error' });
  }

  it('forgets a pet the server does not know and goes back to creation', () => {
    const navigate = spyOn(TestBed.inject(Router), 'navigate');
    fail(404);
    expect(localStorage.getItem('pupilo.pet')).toBeNull();
    expect(navigate).toHaveBeenCalledWith(['/']);
  });

  it('keeps the pet when the server is only unavailable', () => {
    fail(500);
    expect(localStorage.getItem('pupilo.pet')).not.toBeNull();
  });

  it('shows four bars and marks the low one', async () => {
    const { el, bars } = await open();
    expect(bars()).toEqual([62, 41, 75, 28]);
    expect(el.querySelectorAll('strong').length).toBe(1);
  });

  it('subscribes to its pet and redraws on PetUpdated without asking the API', async () => {
    const { fixture, bars } = await open();
    expect(hub.invoke).toHaveBeenCalledWith('Subscribe', '1');
    push({ ...pet, hunger: 10 });
    fixture.detectChanges();
    expect(bars()[0]).toBe(10);
    expect(requests().length).toBe(0);
  });

  it('subscribes again and catches up after a reconnect', async () => {
    const { fixture, el } = await open();
    reconnecting();
    fixture.detectChanges();
    expect(el.textContent).toContain('łączę ponownie');
    reconnected();
    await fixture.whenStable();
    fixture.detectChanges();
    expect(hub.invoke).toHaveBeenCalledTimes(2);
    expect(requests().length).toBe(1);
    expect(el.textContent).not.toContain('łączę ponownie');
  });

  it('closes the connection when the view is left', async () => {
    const { fixture } = await open();
    fixture.destroy();
    expect(hub.stop).toHaveBeenCalled();
  });
});
