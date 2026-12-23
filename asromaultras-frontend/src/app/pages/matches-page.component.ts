import { AsyncPipe, DatePipe, NgFor } from '@angular/common';
import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { SiteApiService } from '../core/services/site-api.service';

@Component({
  selector: 'app-matches-page',
  standalone: true,
  imports: [AsyncPipe, DatePipe, NgFor, RouterLink, MatCardModule],
  changeDetection: ChangeDetectionStrategy.Eager,
  template: `
    <section class="hero-card">
      <div class="eyebrow">Le partite memorabili</div>
      <h1>Match da ricordare</h1>
      <p class="lead">
        Una sezione archivio che combina testo, scoreline, venue e blocchi descrittivi.
      </p>
    </section>

    <section class="card-grid">
      <a
        class="media-card-link"
        *ngFor="let match of matches$ | async"
        [routerLink]="['/partite-memorabili', match.slug]"
      >
        <mat-card class="feature-card">
          <img mat-card-image [src]="match.coverImageUrl" alt="Placeholder partita" />
          <mat-card-header>
            <mat-card-title>{{ match.title }}</mat-card-title>
            <mat-card-subtitle
              >{{ match.scoreline }} · {{ match.matchDate | date: 'longDate' }}</mat-card-subtitle
            >
          </mat-card-header>
          <mat-card-content>
            <p>{{ match.summary }}</p>
            <p class="meta-line">{{ match.venue }}</p>
          </mat-card-content>
        </mat-card>
      </a>
    </section>
  `,
})
export class MatchesPageComponent {
  private readonly siteApi = inject(SiteApiService);
  protected readonly matches$ = this.siteApi.getMatches();
}
