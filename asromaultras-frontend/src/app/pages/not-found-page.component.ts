import { Component, ChangeDetectionStrategy } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';

@Component({
  selector: 'app-not-found-page',
  standalone: true,
  imports: [RouterLink, MatButtonModule],
  changeDetection: ChangeDetectionStrategy.Eager,
  template: `
    <section class="hero-card center-copy">
      <div class="eyebrow">404</div>
      <h1>Pagina non trovata</h1>
      <p class="lead">
        La route esiste nella struttura generale del progetto ma al momento non ha un contenuto
        disponibile.
      </p>
      <a mat-flat-button routerLink="/">Torna alla homepage</a>
    </section>
  `,
})
export class NotFoundPageComponent {}
