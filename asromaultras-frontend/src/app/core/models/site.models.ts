export interface SiteConfig {
  siteTitle: string;
  siteTagline: string;
  backgroundColor: string;
  surfaceColor: string;
  accentColor: string;
  headerImageUrl: string;
}

export interface Section {
  slug: string;
  name: string;
  description: string;
  sortOrder: number;
}

export interface NavigationMenu {
  key: string;
  name: string;
  items: NavigationItem[];
}

export interface NavigationItem {
  label: string;
  route: string;
  description: string;
  sortOrder: number;
  children: NavigationItem[];
}

export interface PageBlock {
  blockType: string;
  heading: string;
  subheading: string;
  body: string;
  accentText: string;
  imageUrl: string;
  sortOrder: number;
}

export interface PageContent {
  slug: string;
  route: string;
  title: string;
  summary: string;
  heroTitle: string;
  heroText: string;
  blocks: PageBlock[];
  childPages: ChildPage[];
}

export interface ChildPage {
  slug: string;
  route: string;
  title: string;
  summary: string;
  sortOrder: number;
}

export interface UpdateSummary {
  slug: string;
  title: string;
  summary: string;
  publishedOn: string;
  featured: boolean;
}

export interface UpdateDetail extends UpdateSummary {
  body: string;
}

export interface GallerySummary {
  slug: string;
  title: string;
  summary: string;
  coverImageUrl: string;
  featured: boolean;
}

export interface GalleryItem {
  title: string;
  caption: string;
  imageUrl: string;
  sortOrder: number;
}

export interface GalleryDetail {
  slug: string;
  title: string;
  summary: string;
  coverImageUrl: string;
  items: GalleryItem[];
}

export interface MatchSummary {
  slug: string;
  title: string;
  summary: string;
  opponent: string;
  venue: string;
  matchDate: string;
  scoreline: string;
  coverImageUrl: string;
}

export interface MatchSection {
  sectionType: string;
  title: string;
  body: string;
  sortOrder: number;
}

export interface MatchDetail extends MatchSummary {
  sections: MatchSection[];
}

export interface ExternalLink {
  label: string;
  url: string;
  description: string;
  sortOrder: number;
}

export interface LinkGroup {
  slug: string;
  title: string;
  summary: string;
  links: ExternalLink[];
}

export interface ContactInfo {
  title: string;
  introText: string;
  email: string;
  secondaryEmail: string;
  chatInfo: string;
}

export interface GuestbookEntry {
  id: number;
  displayName: string;
  message: string;
  createdAtUtc: string;
}

export interface CreateGuestbookEntryRequest {
  displayName: string;
  message: string;
}

export interface CreateContactMessageRequest {
  name: string;
  email: string;
  subject: string;
  message: string;
}

export interface SubmissionResult {
  message: string;
  createdAtUtc: string;
}
