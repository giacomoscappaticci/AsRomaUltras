import { AsyncPipe, DatePipe, NgIf } from '@angular/common';
import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { switchMap } from 'rxjs';
import { SiteApiService } from '../core/services/site-api.service';

@Component({
  selector: 'app-update-detail-page',
  standalone: true,
  imports: [AsyncPipe, DatePipe, NgIf, MatCardModule],
  changeDetection: ChangeDetectionStrategy.Eager,
  template: `
    <ng-container *ngIf="update$ | async as update">
      <section class="hero-card">
        <div class="eyebrow">Aggiornamento</div>
        <h1>{{ update.title }}</h1>
        <p class="lead">{{ update.summary }}</p>
        <span class="meta-line">{{ update.publishedOn | date: 'longDate' }}</span>
      </section>

      <mat-card class="content-card article-card">
        <mat-card-content>
          <p class="article-text">{{ update.body }}</p>
        </mat-card-content>
      </mat-card>
    </ng-container>
  `,
})
export class UpdateDetailPageComponent {
  private readonly route = inject(ActivatedRoute);
  private readonly siteApi = inject(SiteApiService);

  protected readonly update$ = this.route.paramMap.pipe(
    switchMap((params) => this.siteApi.getUpdate(params.get('slug') ?? '')),
  );
}
