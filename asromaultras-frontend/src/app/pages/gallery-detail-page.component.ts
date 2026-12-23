import { AsyncPipe, NgFor, NgIf } from '@angular/common';
import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { switchMap } from 'rxjs';
import { SiteApiService } from '../core/services/site-api.service';

@Component({
  selector: 'app-gallery-detail-page',
  standalone: true,
  imports: [AsyncPipe, NgFor, NgIf, MatCardModule],
  changeDetection: ChangeDetectionStrategy.Eager,
  template: `
    <ng-container *ngIf="gallery$ | async as gallery">
      <section class="hero-card hero-grid">
        <div>
          <div class="eyebrow">Galleria</div>
          <h1>{{ gallery.title }}</h1>
          <p class="lead">{{ gallery.summary }}</p>
        </div>
        <div class="placeholder-frame">
          <img [src]="gallery.coverImageUrl" alt="Placeholder copertina galleria" />
        </div>
      </section>

      <section class="card-grid">
        <mat-card class="feature-card" *ngFor="let item of gallery.items">
          <img mat-card-image [src]="item.imageUrl" alt="Placeholder fotografia" />
          <mat-card-header>
            <mat-card-title>{{ item.title }}</mat-card-title>
          </mat-card-header>
          <mat-card-content>
            <p>{{ item.caption }}</p>
          </mat-card-content>
        </mat-card>
      </section>
    </ng-container>
  `,
})
export class GalleryDetailPageComponent {
  private readonly route = inject(ActivatedRoute);
  private readonly siteApi = inject(SiteApiService);

  protected readonly gallery$ = this.route.paramMap.pipe(
    switchMap((params) => this.siteApi.getGallery(params.get('slug') ?? '')),
  );
}
