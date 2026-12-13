import { Component, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { AsyncPipe } from '@angular/common';
import { environment } from '../environments/environment';
import { PetSprite } from './pet-sprite/pet-sprite';

@Component({
  selector: 'app-root',
  imports: [AsyncPipe, PetSprite],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App {
  protected readonly health$ = inject(HttpClient).get<{ status: string }>(`${environment.apiUrl}/api/health`);
}
