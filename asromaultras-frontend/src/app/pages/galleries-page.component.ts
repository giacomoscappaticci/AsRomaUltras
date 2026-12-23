import { AsyncPipe, NgFor } from '@angular/common';
import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { SiteApiService } from '../core/services/site-api.service';

@Component({
  selector: 'app-galleries-page',
  standalone: true,
  imports: [AsyncPipe, NgFor, RouterLink, MatCardModule],
  changeDetection: ChangeDetectionStrategy.Eager,
  template: `
    <section class="hero-card">
      <div class="eyebrow">Le fotografie</div>
      <h1>Gallerie fotografiche</h1>
      <p class="lead">
        Placeholder visivi locali e struttura pronta per sostituire ogni asset con immagini reali
        tue.
      </p>
    </section>

    <section class="card-grid">
      <a
        class="media-card-link"
        *ngFor="let gallery of galleries$ | async"
        [routerLink]="['/fotografie', gallery.slug]"
      >
        <mat-card class="feature-card">
          <img mat-card-image [src]="gallery.coverImageUrl" alt="Placeholder galleria" />
          <mat-card-header>
            <mat-card-title>{{ gallery.title }}</mat-card-title>
            <mat-card-subtitle>{{
              gallery.featured ? 'In evidenza' : 'Archivio'
            }}</mat-card-subtitle>
          </mat-card-header>
          <mat-card-content>
            <p>{{ gallery.summary }}</p>
          </mat-card-content>
        </mat-card>
      </a>
    </section>
  `,
})
export class GalleriesPageComponent {
  private readonly siteApi = inject(SiteApiService);
  protected readonly galleries$ = this.siteApi.getGalleries();
}
