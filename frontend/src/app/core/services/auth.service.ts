// ── Auth Service ──────────────────────────────────────────────────────────────
import { Injectable } from '@angular/core';
import { OAuthService, AuthConfig } from 'angular-oauth2-oidc';
import { environment } from '../../../environments/environment';

const authCodeFlowConfig: AuthConfig = {
  issuer: environment.identityUrl,
  redirectUri: window.location.origin + '/auth/callback',
  clientId: 'angular-spa',
  responseType: 'code',
  scope: 'openid profile email booking-api eventcatalog-api',
  useSilentRefresh: true,
  showDebugInformation: !environment.production,
};

@Injectable({ providedIn: 'root' })
export class AuthService {
  constructor(private oauthService: OAuthService) {
    this.oauthService.configure(authCodeFlowConfig);
    this.oauthService.loadDiscoveryDocumentAndTryLogin();
    this.oauthService.setupAutomaticSilentRefresh();
  }

  login() { this.oauthService.initCodeFlow(); }
  logout() { this.oauthService.logOut(); }
  get isLoggedIn() { return this.oauthService.hasValidAccessToken(); }
  get accessToken() { return this.oauthService.getAccessToken(); }
  get userName(): string { return (this.oauthService.getIdentityClaims() as any)?.['name'] ?? ''; }
}
