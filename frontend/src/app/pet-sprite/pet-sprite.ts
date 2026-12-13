import { Component, input } from '@angular/core';

export type PetVariant = 'a' | 'b';
export type PetState = 'happy' | 'hungry' | 'tired' | 'sad' | 'dirty';

export const STATE_LABELS: Record<PetState, string> = {
  happy: 'zadowolony',
  hungry: 'głodny',
  tired: 'śpiący',
  sad: 'smutny',
  dirty: 'brudny',
};

@Component({
  selector: 'app-pet-sprite',
  templateUrl: './pet-sprite.html',
  styleUrl: './pet-sprite.scss',
})
export class PetSprite {
  readonly variant = input<PetVariant>('a');
  readonly state = input<PetState>('happy');
  protected readonly labels = STATE_LABELS;
}
