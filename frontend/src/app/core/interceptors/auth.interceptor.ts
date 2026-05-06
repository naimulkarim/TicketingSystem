// ── Auth Guard ────────────────────────────────────────────────────────────────
import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

export const authGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);
  if (auth.isLoggedIn) return true;
  auth.login();
  return false;
};

// ── Auth Interceptor ──────────────────────────────────────────────────────────
import { HttpInterceptorFn } from '@angular/common/http';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);
  if (auth.accessToken) {
    req = req.clone({ setHeaders: { Authorization: `Bearer ${auth.accessToken}` } });
  }
  return next(req);
};

// ── Error Interceptor ─────────────────────────────────────────────────────────
import { catchError, throwError } from 'rxjs';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  return next(req).pipe(
    catchError(err => {
      if (err.status === 401) inject(AuthService).login();
      return throwError(() => err);
    })
  );
};
