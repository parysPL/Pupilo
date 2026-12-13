import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { environment } from '../environments/environment';
import { PetVariant } from './pet-sprite/pet-sprite';

export interface PetDto {
  id: string;
  name: string;
  variant: PetVariant;
  hunger: number;
  energy: number;
  mood: number;
  hygiene: number;
}

export interface SavedPet {
  id: string;
}

const KEY = 'pupilo.pet';

@Injectable({ providedIn: 'root' })
export class PetApi {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiUrl}/api/pets`;

  create(name: string, variant: PetVariant) {
    return this.http.post<PetDto>(this.url, { name, variant });
  }

  get(id: string) {
    return this.http.get<PetDto>(`${this.url}/${id}`);
  }

  // shortcut: the pet id is remembered per browser; the owner comes with login.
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
