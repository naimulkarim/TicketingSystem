import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { Store } from '@ngrx/store';
import { AuthActions, selectIsLoggedIn, selectUserName } from './store/auth/auth.reducer';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <header class="app-header">
      <div class="header-inner">
        <a routerLink="/events" class="brand">🎟️ TicketingSystem</a>
        <nav class="nav-links">
          <a routerLink="/events" routerLinkActive="active">Events</a>
          <a routerLink="/account/bookings" routerLinkActive="active"
            *ngIf="isLoggedIn$ | async">My Tickets</a>
          <a routerLink="/admin/events" routerLinkActive="active"
            *ngIf="isLoggedIn$ | async">Admin</a>
        </nav>
        <div class="auth-section">
          <ng-container *ngIf="isLoggedIn$ | async; else loginTpl">
            <span class="username">{{ userName$ | async }}</span>
            <button (click)="logout()" class="btn-ghost">Sign out</button>
          </ng-container>
          <ng-template #loginTpl>
            <button (click)="login()" class="btn-primary">Sign in</button>
          </ng-template>
        </div>
      </div>
    </header>

    <main class="app-main">
      <router-outlet />
    </main>

    <footer class="app-footer">
      <p>© 2024 TicketingSystem · Built with Angular + .NET</p>
    </footer>
  `,
  styles: [`
    .app-header { background: #1e293b; color: white; padding: 0 2rem; position: sticky; top: 0; z-index: 100; }
    .header-inner { max-width: 1200px; margin: 0 auto; height: 60px; display: flex; align-items: center; gap: 2rem; }
    .brand { color: white; text-decoration: none; font-size: 1.25rem; font-weight: 700; }
    .nav-links { display: flex; gap: 1.5rem; flex: 1; }
    .nav-links a { color: #94a3b8; text-decoration: none; font-size: 0.9rem; transition: color 0.2s; }
    .nav-links a:hover, .nav-links a.active { color: white; }
    .auth-section { display: flex; align-items: center; gap: 1rem; }
    .username { color: #94a3b8; font-size: 0.9rem; }
    .btn-primary { background: #2563eb; color: white; border: none; padding: 0.4rem 1rem; border-radius: 6px; cursor: pointer; }
    .btn-ghost { background: transparent; color: #94a3b8; border: 1px solid #334155; padding: 0.4rem 1rem; border-radius: 6px; cursor: pointer; }
    .app-main { min-height: calc(100vh - 120px); background: #f8fafc; }
    .app-footer { background: #1e293b; color: #64748b; text-align: center; padding: 1rem; font-size: 0.8rem; }
  `]
})
export class AppComponent {
  isLoggedIn$ = this.store.select(selectIsLoggedIn);
  userName$ = this.store.select(selectUserName);

  constructor(private store: Store) {}

  login() { this.store.dispatch(AuthActions.login()); }
  logout() { this.store.dispatch(AuthActions.logout()); }
}
