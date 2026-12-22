import { Component, inject, signal, WritableSignal } from '@angular/core';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { Router, RouterLink } from '@angular/router';
import { ButtonComponent } from '../../common/button/button.component';
import { AuthService } from '../../../services/auth.service';
import { MatSnackBar } from '@angular/material/snack-bar';
import { HttpErrorResponse } from '@angular/common/http';
import { IApiResponse } from '../../../interfaces/iapi-response.interface';
import { finalize, switchMap, throwError } from 'rxjs';

@Component({
  imports: [MatFormFieldModule, MatInputModule, FormsModule, MatIconModule, RouterLink, ButtonComponent, ReactiveFormsModule],
  selector: 'app-login',
  styles: ``,
  templateUrl: './login.component.html',
})
export class LoginComponent {
  formBuilder = inject(FormBuilder);
  
  loginForm : FormGroup = this.formBuilder.group({
    email : [null, [Validators.required, Validators.email]],
    password : [null,Validators.required ]
  });

  hide : WritableSignal<boolean> = signal(false);
  _authService = inject(AuthService);
  matSnackBar = inject(MatSnackBar);
  router = inject(Router);

  togglePassword(event : MouseEvent){
    this.hide.set(!this.hide());
  }
  
  login(){
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }
    this._authService.isLoading.set(true);
    const formData = new FormData();
    const v = this.loginForm.value;
    if (v.email) formData.append('Email', v.email);
    if (v.password) formData.append('Password', v.password);
    
    this._authService.login(formData).pipe(
      switchMap((loginResponse: IApiResponse<string>) => {
          if (!loginResponse._isSucceeded || !loginResponse._data) {
            return throwError(() => new Error(loginResponse._error || 'Login failed.'));
          }

          return this._authService.profile().pipe(
            switchMap((profileResponse) => {
                if (!profileResponse._isSucceeded){
                  this._authService.clearSession();
                  return throwError(() => new Error(profileResponse._error || 'Failed to load profile.'));
                }
                
                return [profileResponse];
            })
          );
      }),
      finalize(() => this._authService.isLoading.set(false))
    ).subscribe({
      next: () => {
        this.matSnackBar.open("Logged in successfully", "Close", {duration: 2000, panelClass: ['success-snackbar']});
        this.router.navigate(['/home/chat']);
      },
      error: (error : HttpErrorResponse | Error) => {
        this._authService.clearSession();
        const msg = error instanceof HttpErrorResponse ? error.error?._error ?? error.error?.title ?? error.error?.message ?? 'Login failed. Please try again.' : error.message;
        this.matSnackBar.open(msg, 'Close', { duration: 3000, panelClass: ['error-snackbar'] });
      }
    });
  }
}
