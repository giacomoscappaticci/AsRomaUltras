import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { GuestbookPageComponent } from './guestbook-page.component';

describe('Guestbook after the Angular upgrade', () => {
  let fixture: ComponentFixture<GuestbookPageComponent>;
  let http: HttpTestingController;
  let element: HTMLElement;

  beforeEach(async () => {
    TestBed.configureTestingModule({
      imports: [GuestbookPageComponent],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(GuestbookPageComponent);
    element = fixture.nativeElement;
    fixture.autoDetectChanges();
    http.expectOne('/api/guestbook').flush([]);
    await fixture.whenStable();
  });

  afterEach(() => http.verify());

  it('refreshes the entries and resets the form after an asynchronous submission', async () => {
    const payload = { displayName: 'Tifoso di prova', message: 'Sempre forza Roma!' };
    for (const [name, value] of Object.entries(payload)) {
      const field = element.querySelector<HTMLInputElement | HTMLTextAreaElement>(
        `[formControlName="${name}"]`,
      )!;
      field.value = value;
      field.dispatchEvent(new Event('input', { bubbles: true }));
    }
    await fixture.whenStable();

    const button = element.querySelector<HTMLButtonElement>('button[type="submit"]')!;
    expect(button.disabled).toBe(false);
    button.click();
    const request = http.expectOne({ method: 'POST', url: '/api/guestbook' });
    expect(request.request.body).toEqual(payload);

    await new Promise<void>((resolve) => setTimeout(resolve, 0));
    const entry = { ...payload, id: 1, createdAtUtc: '2026-12-23T12:00:00Z' };
    request.flush(entry);
    http.expectOne({ method: 'GET', url: '/api/guestbook' }).flush([entry]);
    await fixture.whenStable();

    expect(element.textContent).toContain(payload.displayName);
    expect(element.textContent).toContain(payload.message);
    expect(element.querySelector<HTMLInputElement>('[formControlName="displayName"]')!.value).toBe('');
    expect(button.disabled).toBe(true);
  });
});
