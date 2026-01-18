// src/app/core/guards/auth.guard.ts
import { inject } from '@angular/core';
import { CanActivateFn, ActivatedRouteSnapshot, Router } from '@angular/router';
import { CurrentUserService } from '../services/auth/current-user.service';

export const myAuthGuard: CanActivateFn = (route: ActivatedRouteSnapshot) => {
  const currentUser = inject(CurrentUserService);
  const router = inject(Router);

  const authData = route.data['auth'] as MyAuthRouteData | undefined;
  const requireAuth = (authData?.requireAuth ?? route.data['requireAuth']) === true;
  const requireAdmin = (authData?.requireAdmin ?? route.data['requireAdmin']) === true;
  const requireGuest = (authData?.requireGuest ?? route.data['requireGuest']) === true;


  const isAuth = currentUser.isAuthenticated();

  // 1) Guest only redirect (e.g. login page when already logged in)
  if (requireGuest && isAuth) {
    router.navigate([currentUser.getDefaultRoute()]);
    return false;
  }

  // 2) Auth required but not authenticated
  if (requireAuth && !isAuth) {
    router.navigate(['/auth/login']);
    return false;
  }

  // 3) Just non-auth route (e.g. public landing page if not requireGuest)
  if (!requireAuth && !requireGuest) {
    return true;
  }


  const user = currentUser.snapshot;
  if (requireAuth && !user) {
    router.navigate(['/auth/login']);
    return false;
  }

  if (requireAdmin && user && !user.isAdmin) {
    router.navigate([currentUser.getDefaultRoute()]);
    return false;
  }

  return true;
};

export interface MyAuthRouteData {
  requireAuth?: boolean;
  requireAdmin?: boolean;
  requireGuest?: boolean;
}

export function myAuthData(data: MyAuthRouteData): { auth: MyAuthRouteData } {
  return { auth: data };
}
