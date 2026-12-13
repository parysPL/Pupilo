import { petState } from './pet-stats';

describe('petState', () => {
  const pet = { id: '1', name: 'Burek', variant: 'a' as const, hunger: 80, energy: 80, mood: 80, hygiene: 80 };

  it('is happy until a need drops below 30', () => {
    expect(petState({ ...pet, hunger: 30 })).toBe('happy');
  });

  it('shows the most neglected need', () => {
    expect(petState({ ...pet, hunger: 20, hygiene: 10 })).toBe('dirty');
  });
});
