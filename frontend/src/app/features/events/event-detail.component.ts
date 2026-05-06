import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { HttpClient } from '@angular/common/http';
import { BookingActions, selectBookingLoading } from '../../store/booking/booking.reducer';
import { selectSelectedEvent } from '../../store/events/events.reducer';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-event-detail',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="detail-container" *ngIf="event$ | async as event">
      <div class="event-header">
        <span class="category-badge">{{ event.category }}</span>
        <h1>{{ event.title }}</h1>
        <p>{{ event.description }}</p>
        <div class="event-info">
          <span>📍 {{ event.venue }}, {{ event.city }}</span>
          <span>📅 {{ event.startsAtUtc | date:'fullDate' }}</span>
          <span>🎟️ {{ event.availableSeats }} seats available</span>
        </div>
      </div>

      <!-- Seat selection -->
      <div class="seat-section">
        <h2>Select Your Seat</h2>
        <div class="seat-grid">
          <button
            *ngFor="let seat of availableSeats"
            class="seat-btn"
            [class.selected]="selectedSeat === seat"
            (click)="selectSeat(seat)">
            {{ seat }}
          </button>
        </div>
      </div>

      <!-- Checkout summary -->
      <div class="checkout-panel" *ngIf="selectedSeat">
        <h3>Order Summary</h3>
        <div class="summary-row">
          <span>Seat {{ selectedSeat }}</span>
          <span>{{ event.basePrice | currency:event.currency }}</span>
        </div>
        <div class="summary-row summary-total">
          <span>Total</span>
          <span>{{ event.basePrice | currency:event.currency }}</span>
        </div>
        <button
          class="btn-checkout"
          [disabled]="loading$ | async"
          (click)="checkout(event)">
          {{ (loading$ | async) ? 'Processing...' : 'Proceed to Payment' }}
        </button>
      </div>
    </div>
  `,
  styles: [`
    .detail-container { max-width: 900px; margin: 0 auto; padding: 2rem; }
    .category-badge { background: #eff6ff; color: #2563eb; padding: 0.25rem 0.75rem; border-radius: 99px; font-size: 0.8rem; }
    .event-info { display: flex; gap: 2rem; margin-top: 1rem; color: #555; flex-wrap: wrap; }
    .seat-section { margin-top: 2rem; }
    .seat-grid { display: flex; flex-wrap: wrap; gap: 0.5rem; margin-top: 1rem; }
    .seat-btn { width: 52px; height: 36px; border: 1.5px solid #d1d5db; border-radius: 6px; cursor: pointer; font-size: 0.75rem; background: white; }
    .seat-btn.selected { background: #2563eb; color: white; border-color: #2563eb; }
    .checkout-panel { margin-top: 2rem; border: 1px solid #e5e7eb; border-radius: 12px; padding: 1.5rem; max-width: 400px; }
    .summary-row { display: flex; justify-content: space-between; padding: 0.5rem 0; }
    .summary-total { font-weight: 600; border-top: 1px solid #e5e7eb; margin-top: 0.5rem; }
    .btn-checkout { width: 100%; background: #2563eb; color: white; border: none; padding: 0.75rem; border-radius: 8px; margin-top: 1rem; cursor: pointer; font-size: 1rem; }
    .btn-checkout:disabled { background: #93c5fd; cursor: not-allowed; }
  `]
})
export class EventDetailComponent implements OnInit {
  event$ = this.store.select(selectSelectedEvent);
  loading$ = this.store.select(selectBookingLoading);

  selectedSeat: string | null = null;
  availableSeats: string[] = [];

  constructor(
    private store: Store,
    private route: ActivatedRoute,
    private router: Router,
    private http: HttpClient
  ) {}

  ngOnInit() {
    const id = this.route.snapshot.paramMap.get('id')!;
    this.http.get<any>(`${environment.apiUrl}/api/events/${id}`).subscribe(event => {
      // Generate seat list from event data
      this.availableSeats = Array.from({ length: Math.min(event.availableSeats, 30) },
        (_, i) => `A${i + 1}`);
    });
  }

  selectSeat(seat: string) { this.selectedSeat = seat; }

  checkout(event: any) {
    if (!this.selectedSeat) return;
    this.store.dispatch(BookingActions.createBooking({
      eventId: event.id,
      seatNumber: this.selectedSeat,
      totalAmount: event.basePrice
    }));
    this.router.navigate(['/account/bookings']);
  }
}
