import { Component, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { PetApi, PetDto } from '../pet-api';
import { PetSprite, STATE_LABELS } from '../pet-sprite/pet-sprite';
import { LOW, STATS, petState } from './pet-stats';

@Component({
  selector: 'app-game',
  imports: [PetSprite],
  templateUrl: './game.html',
  styleUrl: './game.scss',
})
export class Game {
  private readonly api = inject(PetApi);
  private readonly router = inject(Router);

  protected readonly saved = this.api.saved()!; // the route guard guarantees it
  protected readonly pet = signal<PetDto | null>(null);
  protected readonly failed = signal(false);
  protected readonly stats = STATS;
  protected readonly low = LOW;
  protected readonly state = petState;
  protected readonly labels = STATE_LABELS;

  constructor() {
    this.api.get(this.saved.id).subscribe({
      next: (pet) => this.pet.set(pet),
      error: (e) => {
        if (e.status !== 404) {
          this.failed.set(true);
          return;
        }
        this.api.forget(); // the server no longer knows this pet: start over
        this.router.navigate(['/']);
      },
    });
  }
}
