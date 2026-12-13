# Grafiki pupila

## Źródło i licencja
Wszystkie grafiki to SVG narysowane ręcznie w kodzie na potrzeby Pupilo (z pomocą Claude). Nie używamy zewnętrznych obrazów, ikon ani czcionek. Można je używać i modyfikować w ramach tego projektu.

Kod: [pet-sprite.html](../frontend/src/app/pet-sprite/pet-sprite.html), kolory i animacje: [pet-sprite.scss](../frontend/src/app/pet-sprite/pet-sprite.scss).

## Zestaw
- Wygląd: `a` (zielony z listkiem), `b` (pomarańczowy z uszami).
- Stany: `happy`, `hungry`, `tired`, `sad`, `dirty`.
- Animacje: oddech i mruganie; wyłączane przy `prefers-reduced-motion`.

## Użycie
```html
<app-pet-sprite variant="b" state="hungry" />
```
