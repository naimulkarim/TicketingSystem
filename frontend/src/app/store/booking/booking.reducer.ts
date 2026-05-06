import { createAction, createReducer, createSelector, on, props } from '@ngrx/store';
import { Injectable } from '@angular/core';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { HttpClient } from '@angular/common/http';
import { catchError, map, of, switchMap } from 'rxjs';
import { environment } from '../../../environments/environment';

// ── Models ────────────────────────────────────────────────────────────────────
export interface Booking {
  id: string; eventId: string; userId: string;
  seatNumber: string; totalAmount: number; currency: string;
  status: string; createdAtUtc: string; confirmedAtUtc?: string;
}

export interface BookingState {
  currentBookingId: string | null;
  myBookings: Booking[];
  loading: boolean;
  error: string | null;
}

// ── Actions ───────────────────────────────────────────────────────────────────
export const BookingActions = {
  createBooking: createAction('[Booking] Create', props<{ eventId: string; seatNumber: string; totalAmount: number }>()),
  createBookingSuccess: createAction('[Booking] Create Success', props<{ bookingId: string }>()),
  createBookingFailure: createAction('[Booking] Create Failure', props<{ error: string }>()),
  loadMyBookings: createAction('[Booking] Load My Bookings', props<{ userId: string }>()),
  loadMyBookingsSuccess: createAction('[Booking] Load My Bookings Success', props<{ bookings: Booking[] }>()),
};

// ── Reducer ───────────────────────────────────────────────────────────────────
const initialState: BookingState = { currentBookingId: null, myBookings: [], loading: false, error: null };

export const bookingReducer = createReducer(initialState,
  on(BookingActions.createBooking, s => ({ ...s, loading: true, error: null })),
  on(BookingActions.createBookingSuccess, (s, { bookingId }) => ({ ...s, currentBookingId: bookingId, loading: false })),
  on(BookingActions.createBookingFailure, (s, { error }) => ({ ...s, loading: false, error })),
  on(BookingActions.loadMyBookingsSuccess, (s, { bookings }) => ({ ...s, myBookings: bookings })),
);

// ── Selectors ─────────────────────────────────────────────────────────────────
const selectBookingState = (state: any) => state.booking as BookingState;
export const selectCurrentBookingId = createSelector(selectBookingState, s => s.currentBookingId);
export const selectMyBookings = createSelector(selectBookingState, s => s.myBookings);
export const selectBookingLoading = createSelector(selectBookingState, s => s.loading);

// ── Effects ───────────────────────────────────────────────────────────────────
@Injectable()
export class BookingEffects {
  createBooking$ = createEffect(() => this.actions$.pipe(
    ofType(BookingActions.createBooking),
    switchMap(({ eventId, seatNumber, totalAmount }) =>
      this.http.post<{ id: string }>(`${environment.apiUrl}/api/bookings`,
        { eventId, seatNumber, totalAmount, currency: 'USD' }).pipe(
        map(res => BookingActions.createBookingSuccess({ bookingId: res.id })),
        catchError(err => of(BookingActions.createBookingFailure({ error: err.message })))
      )
    )
  ));

  loadMyBookings$ = createEffect(() => this.actions$.pipe(
    ofType(BookingActions.loadMyBookings),
    switchMap(({ userId }) =>
      this.http.get<Booking[]>(`${environment.apiUrl}/api/bookings/user/${userId}`).pipe(
        map(bookings => BookingActions.loadMyBookingsSuccess({ bookings })),
        catchError(() => of(BookingActions.loadMyBookingsSuccess({ bookings: [] })))
      )
    )
  ));

  constructor(private actions$: Actions, private http: HttpClient) {}
}
