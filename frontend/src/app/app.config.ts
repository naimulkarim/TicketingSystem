import { ApplicationConfig, importProvidersFrom } from '@angular/core';
import { provideRouter } from '@angular/router';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { provideStore } from '@ngrx/store';
import { provideEffects } from '@ngrx/effects';
import { provideRouterStore } from '@ngrx/router-store';
import { provideStoreDevtools } from '@ngrx/store-devtools';
import { OAuthModule } from 'angular-oauth2-oidc';

import { routes } from './app.routes';
import { authInterceptor } from './core/interceptors/auth.interceptor';
import { errorInterceptor } from './core/interceptors/error.interceptor';
import { eventsReducer } from './store/events/events.reducer';
import { bookingReducer } from './store/booking/booking.reducer';
import { authReducer } from './store/auth/auth.reducer';
import { EventsEffects } from './store/events/events.effects';
import { BookingEffects } from './store/booking/booking.effects';
import { AuthEffects } from './store/auth/auth.effects';

export const appConfig: ApplicationConfig = {
  providers: [
    provideRouter(routes),
    provideHttpClient(withInterceptors([authInterceptor, errorInterceptor])),
    provideStore({ events: eventsReducer, booking: bookingReducer, auth: authReducer }),
    provideEffects([EventsEffects, BookingEffects, AuthEffects]),
    provideRouterStore(),
    provideStoreDevtools({ maxAge: 25 }),
    importProvidersFrom(OAuthModule.forRoot()),
  ]
};
