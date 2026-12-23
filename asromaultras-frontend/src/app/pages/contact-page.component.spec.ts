import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ContactPageComponent } from './contact-page.component';

describe('Contact page after the Angular upgrade', () => {
  let fixture: ComponentFixture<ContactPageComponent>;
  let http: HttpTestingController;
  let element: HTMLElement;

  beforeEach(async () => {
    TestBed.configureTestingModule({
      imports: [ContactPageComponent],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(ContactPageComponent);
    element = fixture.nativeElement;
    fixture.autoDetectChanges();
    http.expectOne('/api/contact-info').flush({
      title: 'Contatti redazione',
      introText: 'Scrivi alla redazione',
      email: 'redazione@example.com',
      secondaryEmail: '',
      chatInfo: '',
    });
    await fixture.whenStable();
  });

  afterEach(() => http.verify());

  function fillField(name: string, value: string): void {
    const field = element.querySelector<HTMLInputElement | HTMLTextAreaElement>(
      `[formControlName="${name}"]`,
    )!;
    field.value = value;
    field.dispatchEvent(new Event('input', { bubbles: true }));
  }

  it('keeps submission disabled until required fields and email are valid', async () => {
    const button = element.querySelector<HTMLButtonElement>('button[type="submit"]')!;
    expect(button.disabled).toBe(true);

    fillField('name', 'Tifoso');
    fillField('email', 'email-non-valida');
    fillField('subject', 'Archivio');
    fillField('message', 'Una domanda per la redazione.');
    await fixture.whenStable();
    expect(button.disabled).toBe(true);

    fillField('email', 'tifoso@example.com');
    await fixture.whenStable();
    expect(button.disabled).toBe(false);
    http.expectNone('/api/contact-messages');
  });

  it('renders the asynchronous confirmation and resets the submitted form', async () => {
    const payload = {
      name: 'Tifoso',
      email: 'tifoso@example.com',
      subject: 'Archivio',
      message: 'Una domanda per la redazione.',
    };
    for (const [name, value] of Object.entries(payload)) {
      fillField(name, value);
    }
    await fixture.whenStable();

    const button = element.querySelector<HTMLButtonElement>('button[type="submit"]')!;
    button.click();
    const request = http.expectOne({ method: 'POST', url: '/api/contact-messages' });
    expect(request.request.body).toEqual(payload);

    await new Promise<void>((resolve) => setTimeout(resolve, 0));
    request.flush({ message: 'Messaggio ricevuto', createdAtUtc: '2026-12-23T12:00:00Z' });
    await fixture.whenStable();

    expect(element.querySelector('.success-copy')?.textContent).toContain('Messaggio ricevuto');
    expect(element.querySelector<HTMLInputElement>('[formControlName="name"]')!.value).toBe('');
    expect(button.disabled).toBe(true);
  });
});
