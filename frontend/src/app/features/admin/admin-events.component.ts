import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-admin-events',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  template: `
    <div class="admin-container">
      <h1>Manage Events</h1>

      <!-- Create event form -->
      <div class="card">
        <h2>Create New Event</h2>
        <form [formGroup]="createForm" (ngSubmit)="createEvent()">
          <div class="form-grid">
            <div class="form-group">
              <label>Title</label>
              <input formControlName="title" placeholder="Event title" />
            </div>
            <div class="form-group">
              <label>Category</label>
              <select formControlName="category">
                <option value="Concert">Concert</option>
                <option value="Sports">Sports</option>
                <option value="Theater">Theater</option>
              </select>
            </div>
            <div class="form-group">
              <label>Venue</label>
              <input formControlName="venue" placeholder="Venue name" />
            </div>
            <div class="form-group">
              <label>City</label>
              <input formControlName="city" placeholder="City" />
            </div>
            <div class="form-group">
              <label>Date & Time (UTC)</label>
              <input formControlName="startsAtUtc" type="datetime-local" />
            </div>
            <div class="form-group">
              <label>Base Price</label>
              <input formControlName="basePrice" type="number" min="0" step="0.01" />
            </div>
            <div class="form-group">
              <label>Currency</label>
              <input formControlName="currency" placeholder="USD" maxlength="3" />
            </div>
            <div class="form-group">
              <label>Total Seats</label>
              <input formControlName="totalSeats" type="number" min="1" />
            </div>
            <div class="form-group full-width">
              <label>Description</label>
              <textarea formControlName="description" rows="3"></textarea>
            </div>
          </div>
          <button type="submit" [disabled]="createForm.invalid || saving" class="btn-primary">
            {{ saving ? 'Creating...' : 'Create Event' }}
          </button>
          <div *ngIf="successMessage" class="success-msg">{{ successMessage }}</div>
          <div *ngIf="errorMessage" class="error-msg">{{ errorMessage }}</div>
        </form>
      </div>

      <!-- Events table -->
      <div class="card">
        <h2>All Events</h2>
        <table class="events-table">
          <thead>
            <tr>
              <th>Title</th><th>Category</th><th>City</th>
              <th>Date</th><th>Seats</th><th>Status</th><th>Actions</th>
            </tr>
          </thead>
          <tbody>
            <tr *ngFor="let ev of events">
              <td>{{ ev.title }}</td>
              <td>{{ ev.category }}</td>
              <td>{{ ev.city }}</td>
              <td>{{ ev.startsAtUtc | date:'shortDate' }}</td>
              <td>{{ ev.availableSeats }}/{{ ev.totalSeats }}</td>
              <td>
                <span class="badge" [class.published]="ev.isPublished">
                  {{ ev.isPublished ? 'Published' : 'Draft' }}
                </span>
              </td>
              <td>
                <button *ngIf="!ev.isPublished"
                  (click)="publishEvent(ev.id)" class="btn-sm">Publish</button>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>
  `,
  styles: [`
    .admin-container { max-width: 1200px; margin: 0 auto; padding: 2rem; }
    .card { background: white; border: 1px solid #e5e7eb; border-radius: 12px; padding: 1.5rem; margin-bottom: 2rem; }
    .form-grid { display: grid; grid-template-columns: 1fr 1fr; gap: 1rem; margin-bottom: 1rem; }
    .form-group { display: flex; flex-direction: column; gap: 0.25rem; }
    .form-group.full-width { grid-column: 1 / -1; }
    .form-group label { font-size: 0.85rem; font-weight: 500; color: #374151; }
    .form-group input, .form-group select, .form-group textarea {
      padding: 0.5rem; border: 1px solid #d1d5db; border-radius: 6px; font-size: 0.9rem; }
    .btn-primary { background: #2563eb; color: white; border: none; padding: 0.6rem 1.5rem;
      border-radius: 6px; cursor: pointer; font-size: 0.9rem; }
    .btn-primary:disabled { background: #93c5fd; cursor: not-allowed; }
    .btn-sm { background: #f3f4f6; border: 1px solid #d1d5db; padding: 0.25rem 0.75rem;
      border-radius: 4px; cursor: pointer; font-size: 0.8rem; }
    .events-table { width: 100%; border-collapse: collapse; font-size: 0.9rem; }
    .events-table th { text-align: left; padding: 0.75rem; border-bottom: 2px solid #e5e7eb; color: #6b7280; }
    .events-table td { padding: 0.75rem; border-bottom: 1px solid #f3f4f6; }
    .badge { padding: 0.2rem 0.6rem; border-radius: 99px; font-size: 0.75rem; background: #f3f4f6; color: #6b7280; }
    .badge.published { background: #d1fae5; color: #065f46; }
    .success-msg { margin-top: 0.75rem; color: #065f46; }
    .error-msg { margin-top: 0.75rem; color: #991b1b; }
  `]
})
export class AdminEventsComponent implements OnInit {
  events: any[] = [];
  saving = false;
  successMessage = '';
  errorMessage = '';

  createForm = this.fb.group({
    title: ['', [Validators.required, Validators.maxLength(200)]],
    description: ['', Validators.required],
    category: ['Concert', Validators.required],
    venue: ['', Validators.required],
    city: ['', Validators.required],
    startsAtUtc: ['', Validators.required],
    basePrice: [0, [Validators.required, Validators.min(0)]],
    currency: ['USD', [Validators.required, Validators.minLength(3), Validators.maxLength(3)]],
    totalSeats: [100, [Validators.required, Validators.min(1)]],
  });

  constructor(private fb: FormBuilder, private http: HttpClient) {}

  ngOnInit() { this.loadEvents(); }

  loadEvents() {
    this.http.get<any[]>(`${environment.apiUrl}/api/events`).subscribe({
      next: events => this.events = events,
      error: () => this.errorMessage = 'Failed to load events',
    });
  }

  createEvent() {
    if (this.createForm.invalid) return;
    this.saving = true;
    this.successMessage = '';
    this.errorMessage = '';
    this.http.post(`${environment.apiUrl}/api/events`, this.createForm.value).subscribe({
      next: () => {
        this.successMessage = 'Event created successfully!';
        this.createForm.reset({ category: 'Concert', currency: 'USD', totalSeats: 100, basePrice: 0 });
        this.saving = false;
        this.loadEvents();
      },
      error: err => {
        this.errorMessage = err.error?.message ?? 'Failed to create event';
        this.saving = false;
      },
    });
  }

  publishEvent(id: string) {
    this.http.post(`${environment.apiUrl}/api/events/${id}/publish`, {}).subscribe({
      next: () => this.loadEvents(),
      error: () => this.errorMessage = 'Failed to publish event',
    });
  }
}
