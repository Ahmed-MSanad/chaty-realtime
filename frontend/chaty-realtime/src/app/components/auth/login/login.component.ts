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
    this._authService.isLoading.set(true);
    const formData = new FormData();
    const v = this.loginForm.value;
    if (v.email) formData.append('Email', v.email);
    if (v.password) formData.append('Password', v.password);
    this._authService.login(formData).subscribe({
      next: () => {
        this.matSnackBar.open("Logged in successfully", "Close", {duration: 500});
        this._authService.isLoading.set(false);
        this._authService.profile().subscribe();
      },
      error: (err : HttpErrorResponse) => {
        console.log('Full error:', err.error);
        const apiErr = err.error as IApiResponse<string>;
        const msg = apiErr?._error ?? err.error?.title ?? 'Login failed';
        this.matSnackBar.open(msg, 'Close', { duration: 3000 });
        this._authService.isLoading.set(false);
      },
      complete: () => {
        this.router.navigate(['/home']);
        this._authService.isLoading.set(false);
      }
    });
  }
}
