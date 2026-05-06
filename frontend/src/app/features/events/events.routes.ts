import { Routes } from '@angular/router';
import { EventListComponent } from './event-list.component';
import { EventDetailComponent } from './event-detail.component';

export const EVENTS_ROUTES: Routes = [
  { path: '', component: EventListComponent },
  { path: ':id', component: EventDetailComponent },
];
