import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  ContactInfo,
  CreateContactMessageRequest,
  CreateGuestbookEntryRequest,
  GalleryDetail,
  GallerySummary,
  GuestbookEntry,
  LinkGroup,
  MatchDetail,
  MatchSummary,
  NavigationMenu,
  PageContent,
  Section,
  SiteConfig,
  SubmissionResult,
  UpdateDetail,
  UpdateSummary
} from '../models/site.models';

@Injectable({ providedIn: 'root' })
export class SiteApiService {
  private readonly http = inject(HttpClient);
  private readonly apiBaseUrl = '/api';

  getSiteConfig(): Observable<SiteConfig> {
    return this.http.get<SiteConfig>(`${this.apiBaseUrl}/site-config`);
  }

  getSections(): Observable<Section[]> {
    return this.http.get<Section[]>(`${this.apiBaseUrl}/sections`);
  }

  getNavigationMenu(key: string): Observable<NavigationMenu> {
    return this.http.get<NavigationMenu>(`${this.apiBaseUrl}/navigation/${key}`);
  }

  getPage(slug: string): Observable<PageContent> {
    return this.http.get<PageContent>(`${this.apiBaseUrl}/pages/${slug}`);
  }

  getUpdates(): Observable<UpdateSummary[]> {
    return this.http.get<UpdateSummary[]>(`${this.apiBaseUrl}/updates`);
  }

  getUpdate(slug: string): Observable<UpdateDetail> {
    return this.http.get<UpdateDetail>(`${this.apiBaseUrl}/updates/${slug}`);
  }

  getGalleries(): Observable<GallerySummary[]> {
    return this.http.get<GallerySummary[]>(`${this.apiBaseUrl}/galleries`);
  }

  getGallery(slug: string): Observable<GalleryDetail> {
    return this.http.get<GalleryDetail>(`${this.apiBaseUrl}/galleries/${slug}`);
  }

  getMatches(): Observable<MatchSummary[]> {
    return this.http.get<MatchSummary[]>(`${this.apiBaseUrl}/matches`);
  }

  getMatch(slug: string): Observable<MatchDetail> {
    return this.http.get<MatchDetail>(`${this.apiBaseUrl}/matches/${slug}`);
  }

  getLinkGroups(): Observable<LinkGroup[]> {
    return this.http.get<LinkGroup[]>(`${this.apiBaseUrl}/links`);
  }

  getContactInfo(): Observable<ContactInfo> {
    return this.http.get<ContactInfo>(`${this.apiBaseUrl}/contact-info`);
  }

  getGuestbookEntries(): Observable<GuestbookEntry[]> {
    return this.http.get<GuestbookEntry[]>(`${this.apiBaseUrl}/guestbook`);
  }

  addGuestbookEntry(payload: CreateGuestbookEntryRequest): Observable<GuestbookEntry> {
    return this.http.post<GuestbookEntry>(`${this.apiBaseUrl}/guestbook`, payload);
  }

  addContactMessage(payload: CreateContactMessageRequest): Observable<SubmissionResult> {
    return this.http.post<SubmissionResult>(`${this.apiBaseUrl}/contact-messages`, payload);
  }
}
