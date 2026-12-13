import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { CreatePet } from './create-pet';

describe('CreatePet', () => {
  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    });
  });

  function render(name: string) {
    const fixture = TestBed.createComponent(CreatePet);
    fixture.detectChanges();
    const el = fixture.nativeElement as HTMLElement;
    const input = el.querySelector<HTMLInputElement>('#name')!;
    input.value = name;
    input.dispatchEvent(new Event('input'));
    el.querySelector('button')!.click();
    fixture.detectChanges();
    return el;
  }

  it('rejects a blank name without calling the API', () => {
    const el = render('   ');
    expect(el.textContent).toContain('Podaj imię');
    TestBed.inject(HttpTestingController).verify();
  });

  it('saves the pet with its look and opens the game', () => {
    const navigate = spyOn(TestBed.inject(Router), 'navigate');
    render('  Burek ');
    const req = TestBed.inject(HttpTestingController).expectOne((r) => r.url.endsWith('/api/pets'));
    expect(req.request.body).toEqual({ name: 'Burek' });
    req.flush({ id: '1', name: 'Burek' });
    expect(JSON.parse(localStorage.getItem('pupilo.pet')!)).toEqual({ id: '1', variant: 'a' });
    expect(navigate).toHaveBeenCalledWith(['/game']);
  });
});
