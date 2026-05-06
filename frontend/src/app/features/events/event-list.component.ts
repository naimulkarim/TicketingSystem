import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { Store } from '@ngrx/store';
import { EventActions, selectAllEvents, selectEventsLoading } from '../../store/events/events.reducer';

@Component({
  selector: 'app-event-list',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  template: `
    <div class="events-container">
      <h1>Upcoming Events</h1>

      <!-- Search filters -->
      <form [formGroup]="filterForm" (ngSubmit)="search()" class="filters">
        <input formControlName="city" placeholder="City" />
        <select formControlName="category">
          <option value="">All categories</option>
          <option value="Concert">Concert</option>
          <option value="Sports">Sports</option>
          <option value="Theater">Theater</option>
        </select>
        <input formControlName="from" type="date" />
        <button type="submit">Search</button>
      </form>

      <!-- Loading state -->
      <div *ngIf="loading$ | async" class="loading">Loading events...</div>

      <!-- Event cards -->
      <div class="event-grid">
        <div *ngFor="let event of events$ | async" class="event-card">
          <div class="event-category">{{ event.category }}</div>
          <h2>{{ event.title }}</h2>
          <p class="event-meta">
            📍 {{ event.venue }}, {{ event.city }}<br/>
            📅 {{ event.startsAtUtc | date:'medium' }}
          </p>
          <div class="event-footer">
            <span class="price">From {{ event.basePrice | currency:event.currency }}</span>
            <span class="seats">{{ event.availableSeats }} seats left</span>
            <a [routerLink]="['/events', event.id]" class="btn-primary">View Tickets</a>
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .events-container { max-width: 1200px; margin: 0 auto; padding: 2rem; }
    .filters { display: flex; gap: 1rem; margin-bottom: 2rem; flex-wrap: wrap; }
    .filters input, .filters select { padding: 0.5rem; border: 1px solid #ddd; border-radius: 6px; }
    .event-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(320px, 1fr)); gap: 1.5rem; }
    .event-card { border: 1px solid #e0e0e0; border-radius: 12px; padding: 1.5rem; }
    .event-category { font-size: 0.75rem; text-transform: uppercase; color: #666; margin-bottom: 0.5rem; }
    .event-footer { display: flex; align-items: center; justify-content: space-between; margin-top: 1rem; }
    .btn-primary { background: #2563eb; color: white; padding: 0.5rem 1rem; border-radius: 6px; text-decoration: none; }
    .loading { text-align: center; padding: 2rem; }
  `]
})
export class EventListComponent implements OnInit {
  events$ = this.store.select(selectAllEvents);
  loading$ = this.store.select(selectEventsLoading);

  filterForm = this.fb.group({ city: [''], category: [''], from: [''] });

  constructor(private store: Store, private fb: FormBuilder) {}

  ngOnInit() { this.search(); }

  search() {
    const { city, category, from } = this.filterForm.value;
    this.store.dispatch(EventActions.search({
      city: city || undefined,
      category: category || undefined,
      from: from || undefined,
    }));
  }
}
