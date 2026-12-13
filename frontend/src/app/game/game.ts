import { Component, DestroyRef, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { HubConnectionState } from '@microsoft/signalr';
import { PetApi, PetDto } from '../pet-api';
import { PetSprite, STATE_LABELS } from '../pet-sprite/pet-sprite';
import { PET_HUB } from './pet-hub';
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
  private readonly hub = inject(PET_HUB)();

  protected readonly saved = this.api.saved()!; // the route guard guarantees it
  protected readonly pet = signal<PetDto | null>(null);
  protected readonly failed = signal(false);
  protected readonly live = signal(true);
  protected readonly stats = STATS;
  protected readonly low = LOW;
  protected readonly state = petState;
  protected readonly labels = STATE_LABELS;

  private retry?: ReturnType<typeof setTimeout>;
  private closed = false;

  constructor() {
    this.load();
    this.hub.on('PetUpdated', (pet: PetDto) => this.pet.set(pet));
    this.hub.onreconnecting(() => this.live.set(false));
    // the server forgets group membership together with the old connection
    this.hub.onreconnected(() => this.subscribe());
    this.subscribe();
    inject(DestroyRef).onDestroy(() => {
      this.closed = true;
      clearTimeout(this.retry);
      this.hub.stop();
    });
  }

  /** Connects if needed and joins the pet's group. Automatic reconnect does not cover a failed first start. */
  private async subscribe() {
    clearTimeout(this.retry);
    try {
      if (this.hub.state === HubConnectionState.Disconnected) await this.hub.start();
      await this.hub.invoke('Subscribe', this.saved.id);
      this.live.set(true);
      this.load(); // catch up on what changed while we were not listening
    } catch {
      if (this.closed) return;
      this.live.set(false);
      this.retry = setTimeout(() => this.subscribe(), 5000);
    }
  }

  private load() {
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
