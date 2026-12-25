import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';
import { catchError, throwError } from 'rxjs';
import { IApiError } from '../interfaces/iapi-error.interface';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const snackBar = inject(MatSnackBar);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      const apiError = error.error as IApiError;
      
      let message = apiError?.errorMessage || 'Something went wrong. Please try again.';
      
      if (apiError?.errors) {
        const validationMessages = Object.values(apiError.errors).flat();
        message += '\n' + validationMessages.join('\n');
      }

      snackBar.open(message, 'Close', {duration: 4000,panelClass: ['error-snackbar']});

      return throwError(() => error);
    })
  );
};
