import { Routes } from '@angular/router';
import { AdminEventsComponent } from './admin-events.component';

export const ADMIN_ROUTES: Routes = [
  { path: '', redirectTo: 'events', pathMatch: 'full' },
  { path: 'events', component: AdminEventsComponent },
];
