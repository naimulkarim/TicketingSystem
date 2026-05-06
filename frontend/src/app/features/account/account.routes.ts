import { Routes } from '@angular/router';
import { MyBookingsComponent } from './my-bookings.component';

export const ACCOUNT_ROUTES: Routes = [
  { path: '', redirectTo: 'bookings', pathMatch: 'full' },
  { path: 'bookings', component: MyBookingsComponent },
];
