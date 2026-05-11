import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { Router } from '@angular/router';
import { AuthService } from '../../features/auth/core/services/auth.service';
import { AlertService } from '../services/alert-service';
import { ErrorHandlerService } from '../services/error-handler';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const alertService = inject(AlertService);
  const errorHandler = inject(ErrorHandlerService);
  const router = inject(Router);

  const token = authService.getToken();
  const clonedReq = token
    ? req.clone({ setHeaders: { Authorization: `Bearer ${token}` } })
    : req;

  return next(clonedReq).pipe(
    catchError((error: HttpErrorResponse) => {

      if (error.status === 401) {
        authService.logout();
        return throwError(() => error);
      }

      if (error.status === 403) {
        const skip = req.headers.get('X-Skip-403');
        if (!skip) {
          router.navigate(['/forbidden']);
        }
        return throwError(() => error);
      }

      alertService.showError(errorHandler.getMessage(error));
      return throwError(() => error);
    })
  );
};