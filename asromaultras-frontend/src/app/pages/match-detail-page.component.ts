import { AsyncPipe, DatePipe, NgFor, NgIf } from '@angular/common';
import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { switchMap } from 'rxjs';
import { SiteApiService } from '../core/services/site-api.service';

@Component({
  selector: 'app-match-detail-page',
  standalone: true,
  imports: [AsyncPipe, DatePipe, NgFor, NgIf, MatCardModule],
  changeDetection: ChangeDetectionStrategy.Eager,
  template: `
    <ng-container *ngIf="match$ | async as match">
      <section class="hero-card hero-grid">
        <div>
          <div class="eyebrow">Partita memorabile</div>
          <h1>{{ match.title }}</h1>
          <p class="lead">{{ match.summary }}</p>
          <div class="meta-line">
            {{ match.scoreline }} · {{ match.matchDate | date: 'longDate' }} · {{ match.venue }}
          </div>
        </div>
        <div class="placeholder-frame">
          <img [src]="match.coverImageUrl" alt="Placeholder match" />
        </div>
      </section>

      <section class="stack-grid">
        <mat-card class="content-card" *ngFor="let section of match.sections">
          <mat-card-header>
            <mat-card-title>{{ section.title }}</mat-card-title>
            <mat-card-subtitle>{{ section.sectionType }}</mat-card-subtitle>
          </mat-card-header>
          <mat-card-content>
            <p>{{ section.body }}</p>
          </mat-card-content>
        </mat-card>
      </section>
    </ng-container>
  `,
})
export class MatchDetailPageComponent {
  private readonly route = inject(ActivatedRoute);
  private readonly siteApi = inject(SiteApiService);

  protected readonly match$ = this.route.paramMap.pipe(
    switchMap((params) => this.siteApi.getMatch(params.get('slug') ?? '')),
  );
}
