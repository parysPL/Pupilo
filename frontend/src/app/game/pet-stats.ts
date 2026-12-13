import { PetDto } from '../pet-api';
import { PetState } from '../pet-sprite/pet-sprite';

export const LOW = 30;

export const STATS = [
  { key: 'hunger', label: 'Głód', state: 'hungry' },
  { key: 'energy', label: 'Energia', state: 'tired' },
  { key: 'mood', label: 'Humor', state: 'sad' },
  { key: 'hygiene', label: 'Higiena', state: 'dirty' },
] as const;

/** The most neglected need below LOW decides how the pet looks. */
export function petState(pet: PetDto): PetState {
  const worst = STATS.reduce((a, b) => (pet[b.key] < pet[a.key] ? b : a));
  return pet[worst.key] < LOW ? worst.state : 'happy';
}
