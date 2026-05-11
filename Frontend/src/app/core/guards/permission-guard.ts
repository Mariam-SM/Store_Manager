import { inject } from '@angular/core';
import { ActivatedRouteSnapshot, CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../../features/auth/core/services/auth.service';


export const permissionGuard: CanActivateFn = (route: ActivatedRouteSnapshot) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  const requiredClaim: string = route.data['claim'];

  if (authService.hasClaim(requiredClaim)) return true;

  router.navigate(['/forbidden']);
  return false;
};