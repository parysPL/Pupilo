import { inject } from '@angular/core';
import { Router, Routes } from '@angular/router';
import { CreatePet } from './create-pet/create-pet';
import { Game } from './game/game';
import { PetApi } from './pet-api';

export const routes: Routes = [
  {
    path: '',
    component: CreatePet,
    canActivate: [() => !inject(PetApi).saved() || inject(Router).parseUrl('/game')],
  },
  {
    path: 'game',
    component: Game,
    canActivate: [() => !!inject(PetApi).saved() || inject(Router).parseUrl('/')],
  },
  { path: '**', redirectTo: '' },
];
