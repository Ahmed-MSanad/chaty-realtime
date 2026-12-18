import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';
import { inject } from '@angular/core';

export const appGuard: CanActivateFn = (route, state) => {
  if(!inject(AuthService).isLoggedIn()){
    return inject(Router).createUrlTree(['/auth/login']);
  }
  return true;
};
