import { AsyncPipe, DatePipe, NgFor, NgIf } from '@angular/common';
import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { SiteApiService } from '../core/services/site-api.service';

@Component({
  selector: 'app-home-page',
  standalone: true,
  imports: [
    AsyncPipe,
    DatePipe,
    NgFor,
    NgIf,
    RouterLink,
    MatButtonModule,
    MatCardModule,
    MatChipsModule,
  ],
  changeDetection: ChangeDetectionStrategy.Eager,
  template: `
    <ng-container *ngIf="page$ | async as page">
      <section class="hero-card hero-grid">
        <div>
          <div class="eyebrow">Pagina iniziale</div>
          <h1>{{ page.heroTitle }}</h1>
          <p class="lead">{{ page.heroText }}</p>
          <div class="chip-row">
            <mat-chip-set>
              <mat-chip>Angular Material</mat-chip>
              <mat-chip>SQLite dev</mat-chip>
              <mat-chip>Mock persistiti</mat-chip>
            </mat-chip-set>
          </div>
        </div>

        <div class="placeholder-frame">
          <img src="/assets/placeholders/hero-stadium.svg" alt="Placeholder stadio" />
        </div>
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
            <p class="accent-copy">{{ block.accentText }}</p>
          </mat-card-content>
        </mat-card>
      </section>
    </ng-container>

    <section class="page-section">
      <div class="section-heading">
        <div class="eyebrow">In evidenza</div>
        <h2>Aggiornamenti recenti</h2>
      </div>

      <div class="card-grid">
        <mat-card class="content-card" *ngFor="let update of (updates$ | async)?.slice(0, 3)">
          <mat-card-header>
            <mat-card-title>{{ update.title }}</mat-card-title>
            <mat-card-subtitle>{{ update.publishedOn | date: 'longDate' }}</mat-card-subtitle>
          </mat-card-header>
          <mat-card-content>
            <p>{{ update.summary }}</p>
          </mat-card-content>
          <mat-card-actions>
            <a mat-button [routerLink]="['/aggiornamenti', update.slug]">Apri</a>
          </mat-card-actions>
        </mat-card>
      </div>
    </section>

    <section class="page-section split-grid">
      <div>
        <div class="section-heading">
          <div class="eyebrow">Archivio</div>
          <h2>Fotografie</h2>
        </div>

        <div class="stack-list">
          <a
            class="list-link-card"
            *ngFor="let gallery of (galleries$ | async)?.slice(0, 3)"
            [routerLink]="['/fotografie', gallery.slug]"
          >
            <img [src]="gallery.coverImageUrl" alt="Placeholder galleria" />
            <div>
              <h3>{{ gallery.title }}</h3>
              <p>{{ gallery.summary }}</p>
            </div>
          </a>
        </div>
      </div>

      <div>
        <div class="section-heading">
          <div class="eyebrow">Partite</div>
          <h2>Match memorabili</h2>
        </div>

        <div class="stack-list">
          <a
            class="list-link-card"
            *ngFor="let match of (matches$ | async)?.slice(0, 3)"
            [routerLink]="['/partite-memorabili', match.slug]"
          >
            <img [src]="match.coverImageUrl" alt="Placeholder partita" />
            <div>
              <h3>{{ match.title }}</h3>
              <p>{{ match.summary }}</p>
              <span class="meta-line"
                >{{ match.scoreline }} · {{ match.matchDate | date: 'longDate' }}</span
              >
            </div>
          </a>
        </div>
      </div>
    </section>
  `,
})
export class HomePageComponent {
  private readonly siteApi = inject(SiteApiService);

  protected readonly page$ = this.siteApi.getPage('home');
  protected readonly updates$ = this.siteApi.getUpdates();
  protected readonly galleries$ = this.siteApi.getGalleries();
  protected readonly matches$ = this.siteApi.getMatches();
}
