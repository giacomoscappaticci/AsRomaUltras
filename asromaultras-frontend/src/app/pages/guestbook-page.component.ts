import { AsyncPipe, DatePipe, NgFor } from '@angular/common';
import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { BehaviorSubject, tap, switchMap } from 'rxjs';
import { SiteApiService } from '../core/services/site-api.service';

@Component({
  selector: 'app-guestbook-page',
  standalone: true,
  imports: [
    AsyncPipe,
    DatePipe,
    NgFor,
    ReactiveFormsModule,
    MatButtonModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
  ],
  changeDetection: ChangeDetectionStrategy.Eager,
  template: `
    <section class="hero-card">
      <div class="eyebrow">Libro degli ospiti</div>
      <h1>Guestbook</h1>
      <p class="lead">
        Sezione interattiva minima ma persistita: inserimento, refresh e lettura dal backend mock.
      </p>
    </section>

    <section class="split-grid">
      <mat-card class="content-card">
        <mat-card-header>
          <mat-card-title>Lascia un messaggio</mat-card-title>
        </mat-card-header>
        <mat-card-content>
          <form class="form-grid" [formGroup]="form" (ngSubmit)="submit()">
            <mat-form-field appearance="outline">
              <mat-label>Nome pubblico</mat-label>
              <input matInput formControlName="displayName" />
            </mat-form-field>

            <mat-form-field appearance="outline" class="full-span">
              <mat-label>Messaggio</mat-label>
              <textarea matInput rows="5" formControlName="message"></textarea>
            </mat-form-field>

            <button mat-flat-button type="submit" [disabled]="form.invalid">
              Pubblica messaggio mock
            </button>
          </form>
        </mat-card-content>
      </mat-card>

      <div class="stack-grid">
        <mat-card class="content-card" *ngFor="let entry of entries$ | async">
          <mat-card-header>
            <mat-card-title>{{ entry.displayName }}</mat-card-title>
            <mat-card-subtitle>{{ entry.createdAtUtc | date: 'medium' }}</mat-card-subtitle>
          </mat-card-header>
          <mat-card-content>
            <p>{{ entry.message }}</p>
          </mat-card-content>
        </mat-card>
      </div>
    </section>
  `,
})
export class GuestbookPageComponent {
  private readonly formBuilder = inject(FormBuilder);
  private readonly siteApi = inject(SiteApiService);
  private readonly refresh$ = new BehaviorSubject<void>(undefined);

  protected readonly form = this.formBuilder.nonNullable.group({
    displayName: ['', Validators.required],
    message: ['', Validators.required],
  });
  protected readonly entries$ = this.refresh$.pipe(
    switchMap(() => this.siteApi.getGuestbookEntries()),
  );

  protected submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.siteApi
      .addGuestbookEntry(this.form.getRawValue())
      .pipe(tap(() => this.form.reset()))
      .subscribe(() => this.refresh$.next());
  }
}
