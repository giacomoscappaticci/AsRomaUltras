import { Routes } from '@angular/router';
import { ContactPageComponent } from './pages/contact-page.component';
import { ContentPageComponent } from './pages/content-page.component';
import { GalleriesPageComponent } from './pages/galleries-page.component';
import { GalleryDetailPageComponent } from './pages/gallery-detail-page.component';
import { GuestbookPageComponent } from './pages/guestbook-page.component';
import { HomePageComponent } from './pages/home-page.component';
import { LinksPageComponent } from './pages/links-page.component';
import { MatchDetailPageComponent } from './pages/match-detail-page.component';
import { MatchesPageComponent } from './pages/matches-page.component';
import { NotFoundPageComponent } from './pages/not-found-page.component';
import { UpdateDetailPageComponent } from './pages/update-detail-page.component';
import { UpdatesPageComponent } from './pages/updates-page.component';

export const routes: Routes = [
  { path: '', component: HomePageComponent, title: 'AS Roma Ultras Archive' },
  { path: 'premessa', component: ContentPageComponent, data: { slug: 'premessa' }, title: 'Premessa' },
  { path: 'storia-roma', component: ContentPageComponent, data: { slug: 'storia-roma' }, title: 'Storia della Roma' },
  { path: 'stagione-corrente', component: ContentPageComponent, data: { slug: 'stagione-corrente' }, title: 'Stagione corrente' },
  { path: 'gruppi-ultras', component: ContentPageComponent, data: { slug: 'gruppi-ultras' }, title: 'Gruppi ultras' },
  { path: 'gruppi-ultras/:slug', component: ContentPageComponent, data: { slug: 'gruppi-ultras' }, title: 'Dettaglio gruppo ultras' },
  { path: 'cronaca', component: ContentPageComponent, data: { slug: 'cronaca' }, title: 'Cronaca' },
  { path: 'amici-nemici', component: ContentPageComponent, data: { slug: 'amici-nemici' }, title: 'Amici e nemici' },
  { path: 'canti', component: ContentPageComponent, data: { slug: 'canti' }, title: 'Canti' },
  { path: 'racconti-interviste', component: ContentPageComponent, data: { slug: 'racconti-interviste' }, title: 'Racconti e interviste' },
  { path: 'storia-curva-sud', component: ContentPageComponent, data: { slug: 'storia-curva-sud' }, title: 'Storia Curva Sud' },
  { path: 'derby', component: ContentPageComponent, data: { slug: 'derby' }, title: 'Derby' },
  { path: 'scudetti', component: ContentPageComponent, data: { slug: 'scudetti' }, title: 'Scudetti' },
  { path: 'manifesto', component: ContentPageComponent, data: { slug: 'manifesto' }, title: 'Manifesto' },
  { path: 'bandiere', component: ContentPageComponent, data: { slug: 'bandiere' }, title: 'Bandiere' },
  { path: 'chat', component: ContentPageComponent, data: { slug: 'chat' }, title: 'Chat' },
  { path: 'fotografie', component: GalleriesPageComponent, title: 'Fotografie' },
  { path: 'fotografie/:slug', component: GalleryDetailPageComponent, title: 'Dettaglio galleria' },
  { path: 'partite-memorabili', component: MatchesPageComponent, title: 'Partite memorabili' },
  { path: 'partite-memorabili/:slug', component: MatchDetailPageComponent, title: 'Dettaglio partita' },
  { path: 'aggiornamenti', component: UpdatesPageComponent, title: 'Aggiornamenti' },
  { path: 'aggiornamenti/:slug', component: UpdateDetailPageComponent, title: 'Dettaglio aggiornamento' },
  { path: 'links', component: LinksPageComponent, title: 'Links' },
  { path: 'contatti', component: ContactPageComponent, title: 'Contatti' },
  { path: 'guestbook', component: GuestbookPageComponent, title: 'Guestbook' },
  { path: '**', component: NotFoundPageComponent, title: 'Pagina non trovata' }
];
