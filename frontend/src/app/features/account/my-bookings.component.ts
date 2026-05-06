import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Store } from '@ngrx/store';
import { BookingActions, selectMyBookings } from '../../store/booking/booking.reducer';
import { selectUserId } from '../../store/auth/auth.reducer';
import { take } from 'rxjs';

@Component({
  selector: 'app-my-bookings',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="bookings-container">
      <h1>My Tickets</h1>
      <div *ngIf="(bookings$ | async)?.length === 0" class="empty-state">
        <p>No bookings yet. <a href="/events">Browse events</a></p>
      </div>
      <div class="booking-list">
        <div *ngFor="let b of bookings$ | async" class="booking-card" [class]="'status-' + b.status.toLowerCase()">
          <div class="booking-header">
            <span class="status-badge">{{ b.status }}</span>
            <span class="booking-date">{{ b.createdAtUtc | date:'shortDate' }}</span>
          </div>
          <div class="booking-body">
            <div class="detail-row"><span>Booking ID</span><span>{{ b.id | slice:0:8 }}...</span></div>
            <div class="detail-row"><span>Seat</span><span>{{ b.seatNumber }}</span></div>
            <div class="detail-row"><span>Amount</span><span>{{ b.totalAmount | currency:b.currency }}</span></div>
            <div class="detail-row" *ngIf="b.confirmedAtUtc">
              <span>Confirmed</span><span>{{ b.confirmedAtUtc | date:'medium' }}</span>
            </div>
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .bookings-container { max-width: 800px; margin: 0 auto; padding: 2rem; }
    .booking-list { display: flex; flex-direction: column; gap: 1rem; margin-top: 1.5rem; }
    .booking-card { border: 1px solid #e5e7eb; border-radius: 12px; padding: 1.5rem; }
    .booking-header { display: flex; justify-content: space-between; margin-bottom: 1rem; }
    .status-badge { padding: 0.25rem 0.75rem; border-radius: 99px; font-size: 0.8rem; font-weight: 500; }
    .status-confirmed .status-badge { background: #d1fae5; color: #065f46; }
    .status-pending .status-badge { background: #fef3c7; color: #92400e; }
    .status-cancelled .status-badge { background: #fee2e2; color: #991b1b; }
    .detail-row { display: flex; justify-content: space-between; padding: 0.4rem 0; border-bottom: 1px solid #f3f4f6; font-size: 0.9rem; }
    .empty-state { text-align: center; padding: 3rem; color: #6b7280; }
  `]
})
export class MyBookingsComponent implements OnInit {
  bookings$ = this.store.select(selectMyBookings);

  constructor(private store: Store) {}

  ngOnInit() {
    this.store.select(selectUserId).pipe(take(1)).subscribe(userId => {
      if (userId) this.store.dispatch(BookingActions.loadMyBookings({ userId }));
    });
  }
}
