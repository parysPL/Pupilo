import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { PetApi } from '../pet-api';
import { PetSprite, PetVariant } from '../pet-sprite/pet-sprite';

@Component({
  selector: 'app-create-pet',
  imports: [ReactiveFormsModule, PetSprite],
  templateUrl: './create-pet.html',
  styleUrl: './create-pet.scss',
})
export class CreatePet {
  private readonly api = inject(PetApi);
  private readonly router = inject(Router);

  protected readonly variants: { value: PetVariant; label: string }[] = [
    { value: 'a', label: 'Listek' },
    { value: 'b', label: 'Uszatek' },
  ];
  protected readonly form = inject(NonNullableFormBuilder).group({
    // \S: a name made of spaces only is rejected, as on the server.
    name: ['', [Validators.required, Validators.pattern(/\S/), Validators.maxLength(50)]],
    variant: ['a' as PetVariant],
  });
  protected readonly saving = signal(false);
  protected readonly failed = signal(false);

  protected submit() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const { name, variant } = this.form.getRawValue();
    this.saving.set(true);
    this.failed.set(false);
    this.api.create(name.trim()).subscribe({
      next: (pet) => {
        this.api.save({ id: pet.id, variant });
        this.router.navigate(['/game']);
      },
      error: () => {
        this.saving.set(false);
        this.failed.set(true);
      },
    });
  }
}
