import { AsyncPipe, NgFor, NgIf, SlicePipe } from '@angular/common';
import { BreakpointObserver } from '@angular/cdk/layout';
import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { map, shareReplay } from 'rxjs';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatDividerModule } from '@angular/material/divider';
import { MatIconModule } from '@angular/material/icon';
import { MatListModule } from '@angular/material/list';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatToolbarModule } from '@angular/material/toolbar';
import { SiteApiService } from './core/services/site-api.service';

@Component({
  selector: 'app-root',
  imports: [
    AsyncPipe,
    NgFor,
    NgIf,
    SlicePipe,
    RouterLink,
    RouterLinkActive,
    RouterOutlet,
    MatButtonModule,
    MatDividerModule,
    MatIconModule,
    MatListModule,
    MatSidenavModule,
    MatToolbarModule,
  ],
  templateUrl: './app.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './app.scss',
})
export class App {
  private readonly siteApi = inject(SiteApiService);
  private readonly breakpointObserver = inject(BreakpointObserver);

  protected readonly siteConfig$ = this.siteApi.getSiteConfig().pipe(shareReplay(1));
  protected readonly navigation$ = this.siteApi.getNavigationMenu('main').pipe(shareReplay(1));
  protected readonly isHandset = toSignal(
    this.breakpointObserver.observe('(max-width: 960px)').pipe(map((state) => state.matches)),
    { initialValue: false },
  );
  // protected readonly currentYear = new Date().getFullYear() - 2026;
  protected readonly currentYear = this.toRoman(Math.max(1, new Date().getFullYear() - 2026));

  private toRoman(n: number): string {
    const table: ReadonlyArray<readonly [number, string]> = [
      [1000, 'M'],
      [900, 'CM'],
      [500, 'D'],
      [400, 'CD'],
      [100, 'C'],
      [90, 'XC'],
      [50, 'L'],
      [40, 'XL'],
      [10, 'X'],
      [9, 'IX'],
      [5, 'V'],
      [4, 'IV'],
      [1, 'I'],
    ];

    let result = '';
    for (const [value, symbol] of table) {
      while (n >= value) {
        result += symbol;
        n -= value;
      }
    }
    return result;
  }
}
