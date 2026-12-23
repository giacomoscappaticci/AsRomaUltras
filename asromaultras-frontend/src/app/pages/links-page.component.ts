import { AsyncPipe, NgFor } from '@angular/common';
import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { MatDividerModule } from '@angular/material/divider';
import { SiteApiService } from '../core/services/site-api.service';

@Component({
  selector: 'app-links-page',
  standalone: true,
  imports: [AsyncPipe, NgFor, MatCardModule, MatDividerModule],
  changeDetection: ChangeDetectionStrategy.Eager,
  template: `
    <section class="hero-card">
      <div class="eyebrow">Collegamenti utili</div>
      <h1>Directory di link</h1>
      <p class="lead">
        Struttura a gruppi alimentata dal backend, pronta per categorie e collegamenti veri.
      </p>
    </section>

    <section class="stack-grid">
      <mat-card class="content-card" *ngFor="let group of linkGroups$ | async">
        <mat-card-header>
          <mat-card-title>{{ group.title }}</mat-card-title>
          <mat-card-subtitle>{{ group.summary }}</mat-card-subtitle>
        </mat-card-header>
        <mat-card-content>
          <div *ngFor="let link of group.links" class="link-row">
            <a [href]="link.url" target="_blank" rel="noreferrer">{{ link.label }}</a>
            <p>{{ link.description }}</p>
            <mat-divider></mat-divider>
          </div>
        </mat-card-content>
      </mat-card>
    </section>
  `,
})
export class LinksPageComponent {
  private readonly siteApi = inject(SiteApiService);
  protected readonly linkGroups$ = this.siteApi.getLinkGroups();
}
