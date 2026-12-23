import { AsyncPipe, NgFor, NgIf } from '@angular/common';
import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { map, switchMap } from 'rxjs';
import { RouterLink } from '@angular/router';
import { SiteApiService } from '../core/services/site-api.service';

@Component({
  selector: 'app-content-page',
  standalone: true,
  imports: [AsyncPipe, NgFor, NgIf, RouterLink, MatCardModule],
  changeDetection: ChangeDetectionStrategy.Eager,
  template: `
    <ng-container *ngIf="page$ | async as page">
      <section class="hero-card">
        <div class="eyebrow">{{ page.title }}</div>
        <h1>{{ page.heroTitle }}</h1>
        <p class="lead">{{ page.heroText }}</p>
      </section>

      <section class="card-grid">
        <mat-card class="feature-card" *ngFor="let block of page.blocks">
          <img mat-card-image [src]="block.imageUrl" alt="Placeholder contenuto" />
          <mat-card-header>
            <mat-card-title>{{ block.heading }}</mat-card-title>
            <mat-card-subtitle>{{ block.subheading }}</mat-card-subtitle>
          </mat-card-header>
          <mat-card-content>
            <p>{{ block.body }}</p>
            <p class="accent-copy" *ngIf="block.accentText">{{ block.accentText }}</p>
          </mat-card-content>
        </mat-card>
      </section>

      <section class="page-section" *ngIf="page.childPages.length > 0">
        <div class="section-heading">
          <div class="eyebrow">Sottosezioni</div>
          <h2>Approfondimenti collegati</h2>
        </div>

        <div class="card-grid">
          <a
            class="media-card-link"
            *ngFor="let childPage of page.childPages"
            [routerLink]="childPage.route"
          >
            <mat-card class="content-card">
              <mat-card-header>
                <mat-card-title>{{ childPage.title }}</mat-card-title>
              </mat-card-header>
              <mat-card-content>
                <p>{{ childPage.summary }}</p>
              </mat-card-content>
            </mat-card>
          </a>
        </div>
      </section>
    </ng-container>
  `,
})
export class ContentPageComponent {
  private readonly route = inject(ActivatedRoute);
  private readonly siteApi = inject(SiteApiService);

  protected readonly page$ = this.route.data.pipe(
    map((data) => data['slug'] as string),
    switchMap((fallbackSlug) =>
      this.route.paramMap.pipe(map((params) => params.get('slug') ?? fallbackSlug)),
    ),
    switchMap((slug) => this.siteApi.getPage(slug)),
  );
}
