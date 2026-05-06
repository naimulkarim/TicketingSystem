import { createAction, createReducer, createSelector, on, props } from '@ngrx/store';
import { Injectable } from '@angular/core';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { tap } from 'rxjs';
import { AuthService } from '../../core/services/auth.service';

export interface AuthState {
  isLoggedIn: boolean;
  userName: string | null;
  userId: string | null;
}

export const AuthActions = {
  login: createAction('[Auth] Login'),
  logout: createAction('[Auth] Logout'),
  setUser: createAction('[Auth] Set User', props<{ userName: string; userId: string }>()),
};

const initialState: AuthState = { isLoggedIn: false, userName: null, userId: null };

export const authReducer = createReducer(initialState,
  on(AuthActions.setUser, (s, { userName, userId }) => ({ ...s, isLoggedIn: true, userName, userId })),
  on(AuthActions.logout, () => initialState),
);

const selectAuthState = (state: any) => state.auth as AuthState;
export const selectIsLoggedIn = createSelector(selectAuthState, s => s.isLoggedIn);
export const selectUserName = createSelector(selectAuthState, s => s.userName);
export const selectUserId = createSelector(selectAuthState, s => s.userId);

@Injectable()
export class AuthEffects {
  login$ = createEffect(() => this.actions$.pipe(
    ofType(AuthActions.login),
    tap(() => this.authService.login())
  ), { dispatch: false });

  logout$ = createEffect(() => this.actions$.pipe(
    ofType(AuthActions.logout),
    tap(() => this.authService.logout())
  ), { dispatch: false });

  constructor(private actions$: Actions, private authService: AuthService) {}
}
