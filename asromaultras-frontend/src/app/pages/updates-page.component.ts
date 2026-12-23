import { AsyncPipe, DatePipe, NgFor } from '@angular/common';
import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { SiteApiService } from '../core/services/site-api.service';

@Component({
  selector: 'app-updates-page',
  standalone: true,
  imports: [AsyncPipe, DatePipe, NgFor, RouterLink, MatCardModule],
  changeDetection: ChangeDetectionStrategy.Eager,
  template: `
    <section class="hero-card">
      <div class="eyebrow">Ultime novita del sito</div>
      <h1>Aggiornamenti</h1>
      <p class="lead">
        Feed cronologico mock persistito, utile per testare lista, dettaglio e navigazione
        editoriale.
      </p>
    </section>

    <section class="stack-grid">
      <mat-card class="content-card" *ngFor="let update of updates$ | async">
        <mat-card-header>
          <mat-card-title>{{ update.title }}</mat-card-title>
          <mat-card-subtitle>{{ update.publishedOn | date: 'longDate' }}</mat-card-subtitle>
        </mat-card-header>
        <mat-card-content>
          <p>{{ update.summary }}</p>
        </mat-card-content>
        <mat-card-actions>
          <a mat-button [routerLink]="['/aggiornamenti', update.slug]">Leggi</a>
        </mat-card-actions>
      </mat-card>
    </section>
  `,
})
export class UpdatesPageComponent {
  private readonly siteApi = inject(SiteApiService);
  protected readonly updates$ = this.siteApi.getUpdates();
}
