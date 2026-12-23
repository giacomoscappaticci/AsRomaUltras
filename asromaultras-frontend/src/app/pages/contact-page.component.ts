import { AsyncPipe, NgIf } from '@angular/common';
import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { tap } from 'rxjs';
import { SiteApiService } from '../core/services/site-api.service';

@Component({
  selector: 'app-contact-page',
  standalone: true,
  imports: [
    AsyncPipe,
    NgIf,
    ReactiveFormsModule,
    MatButtonModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
  ],
  changeDetection: ChangeDetectionStrategy.Eager,
  template: `
    <section class="hero-card">
      <div class="eyebrow">Scrivetiemi</div>
      <h1>Contatti</h1>
      <p class="lead">
        Il form salva dati mock nel database di sviluppo e mostra il punto esatto in cui innestare
        API reali.
      </p>
    </section>

    <section class="split-grid">
      <mat-card class="content-card" *ngIf="contactInfo$ | async as contactInfo">
        <mat-card-header>
          <mat-card-title>{{ contactInfo.title }}</mat-card-title>
        </mat-card-header>
        <mat-card-content>
          <p>{{ contactInfo.introText }}</p>
          <p><strong>Email:</strong> {{ contactInfo.email }}</p>
          <p><strong>Secondaria:</strong> {{ contactInfo.secondaryEmail }}</p>
          <p><strong>Chat:</strong> {{ contactInfo.chatInfo }}</p>
        </mat-card-content>
      </mat-card>

      <mat-card class="content-card">
        <mat-card-header>
          <mat-card-title>Invia un messaggio</mat-card-title>
        </mat-card-header>
        <mat-card-content>
          <form class="form-grid" [formGroup]="form" (ngSubmit)="submit()">
            <mat-form-field appearance="outline">
              <mat-label>Nome</mat-label>
              <input matInput formControlName="name" />
            </mat-form-field>

            <mat-form-field appearance="outline">
              <mat-label>Email</mat-label>
              <input matInput formControlName="email" />
            </mat-form-field>

            <mat-form-field appearance="outline">
              <mat-label>Oggetto</mat-label>
              <input matInput formControlName="subject" />
            </mat-form-field>

            <mat-form-field appearance="outline" class="full-span">
              <mat-label>Messaggio</mat-label>
              <textarea matInput rows="6" formControlName="message"></textarea>
            </mat-form-field>

            <button mat-flat-button type="submit" [disabled]="form.invalid">
              Invia messaggio mock
            </button>
            <p class="success-copy" *ngIf="submissionMessage">{{ submissionMessage }}</p>
          </form>
        </mat-card-content>
      </mat-card>
    </section>
  `,
})
export class ContactPageComponent {
  private readonly formBuilder = inject(FormBuilder);
  private readonly siteApi = inject(SiteApiService);

  protected readonly contactInfo$ = this.siteApi.getContactInfo();
  protected readonly form = this.formBuilder.nonNullable.group({
    name: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    subject: ['', Validators.required],
    message: ['', Validators.required],
  });
  protected submissionMessage = '';

  protected submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.siteApi
      .addContactMessage(this.form.getRawValue())
      .pipe(
        tap((result) => {
          this.submissionMessage = `${result.message} (${new Date(result.createdAtUtc).toLocaleString('it-IT')})`;
          this.form.reset();
        }),
      )
      .subscribe();
  }
}
