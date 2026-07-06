import { inject } from '@angular/core';
import { ActivatedRouteSnapshot, CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

export const roleGuard: CanActivateFn = (route: ActivatedRouteSnapshot) => {
  const authService = inject(AuthService);
  const router = inject(Router);
  const expectedRoles = (route.data['roles'] as string[] | undefined) ?? [];

  if (authService.isAuthenticated() && authService.hasAnyRole(expectedRoles)) {
    return true;
  }

  return router.createUrlTree(['/']);
};
