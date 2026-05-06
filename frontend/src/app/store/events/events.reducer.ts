import { createAction, createReducer, createSelector, on, props } from '@ngrx/store';
import { Injectable } from '@angular/core';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { HttpClient, HttpParams } from '@angular/common/http';
import { catchError, map, of, switchMap } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface EventItem {
  id: string; title: string; description: string; category: string;
  venue: string; city: string; startsAtUtc: string;
  basePrice: number; currency: string; availableSeats: number;
}

export interface EventsState {
  items: EventItem[]; selected: EventItem | null;
  loading: boolean; error: string | null;
}

export const EventActions = {
  search: createAction('[Events] Search', props<{ city?: string; category?: string; from?: string }>()),
  searchSuccess: createAction('[Events] Search Success', props<{ events: EventItem[] }>()),
  searchFailure: createAction('[Events] Search Failure', props<{ error: string }>()),
  selectEvent: createAction('[Events] Select', props<{ id: string }>()),
  selectEventSuccess: createAction('[Events] Select Success', props<{ event: EventItem }>()),
};

const initialState: EventsState = { items: [], selected: null, loading: false, error: null };

export const eventsReducer = createReducer(initialState,
  on(EventActions.search, s => ({ ...s, loading: true })),
  on(EventActions.searchSuccess, (s, { events }) => ({ ...s, items: events, loading: false })),
  on(EventActions.searchFailure, (s, { error }) => ({ ...s, error, loading: false })),
  on(EventActions.selectEventSuccess, (s, { event }) => ({ ...s, selected: event })),
);

const selectEventsState = (state: any) => state.events as EventsState;
export const selectAllEvents = createSelector(selectEventsState, s => s.items);
export const selectSelectedEvent = createSelector(selectEventsState, s => s.selected);
export const selectEventsLoading = createSelector(selectEventsState, s => s.loading);

@Injectable()
export class EventsEffects {
  search$ = createEffect(() => this.actions$.pipe(
    ofType(EventActions.search),
    switchMap(({ city, category, from }) => {
      let params = new HttpParams();
      if (city) params = params.set('city', city);
      if (category) params = params.set('category', category);
      if (from) params = params.set('from', from);
      return this.http.get<EventItem[]>(`${environment.apiUrl}/api/events`, { params }).pipe(
        map(events => EventActions.searchSuccess({ events })),
        catchError(err => of(EventActions.searchFailure({ error: err.message })))
      );
    })
  ));

  constructor(private actions$: Actions, private http: HttpClient) {}
}
