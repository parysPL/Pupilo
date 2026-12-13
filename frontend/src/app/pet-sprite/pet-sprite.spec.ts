import { TestBed } from '@angular/core/testing';
import { PetSprite } from './pet-sprite';

describe('PetSprite', () => {
  it('reflects variant and state, with a readable label', () => {
    const fixture = TestBed.createComponent(PetSprite);
    fixture.componentRef.setInput('variant', 'b');
    fixture.componentRef.setInput('state', 'hungry');
    fixture.detectChanges();
    const svg = (fixture.nativeElement as HTMLElement).querySelector('svg')!;
    expect(svg.getAttribute('aria-label')).toBe('Pupil: głodny');
    expect(svg.classList).toContain('variant-b');
    expect(svg.classList).toContain('hungry');
  });
});
