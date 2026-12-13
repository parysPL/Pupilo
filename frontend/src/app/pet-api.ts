import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { environment } from '../environments/environment';
import { PetVariant } from './pet-sprite/pet-sprite';

export interface PetDto {
  id: string;
  name: string;
  hunger: number;
  energy: number;
  mood: number;
  hygiene: number;
}

export interface SavedPet {
  id: string;
  variant: PetVariant;
}

const KEY = 'pupilo.pet';

@Injectable({ providedIn: 'root' })
export class PetApi {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiUrl}/api/pets`;

  create(name: string) {
    return this.http.post<PetDto>(this.url, { name });
  }

  get(id: string) {
    return this.http.get<PetDto>(`${this.url}/${id}`);
  }

  // shortcut: the pet and its look are remembered per browser; the look moves to the API in #57, the owner with login.
  saved(): SavedPet | null {
    try {
      const pet = JSON.parse(localStorage.getItem(KEY) ?? 'null');
      return typeof pet?.id === 'string' ? pet : null;
    } catch {
      return null;
    }
  }

  save(pet: SavedPet) {
    localStorage.setItem(KEY, JSON.stringify(pet));
  }

  forget() {
    localStorage.removeItem(KEY);
  }
}
