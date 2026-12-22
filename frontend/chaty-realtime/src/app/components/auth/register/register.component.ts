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
import { finalize } from 'rxjs';

@Component({
  imports: [MatFormFieldModule, MatInputModule, FormsModule, MatIconModule, RouterLink, ButtonComponent, ReactiveFormsModule],
  selector: 'app-register',
  styles: ``,
  templateUrl: './register.component.html',
})
export class RegisterComponent {
  readonly profilePicture : WritableSignal<string> = signal('https://randomuser.me/api/portraits/lego/5.jpg');
  private hide: WritableSignal<boolean> = signal(false);

  private readonly authService = inject(AuthService);
  private readonly snackBar = inject(MatSnackBar);
  private readonly router = inject(Router);
  private readonly formBuilder = inject(FormBuilder)

  private readonly maxImageSize = 5 * 1024 * 1024;

  registerForm : FormGroup = this.formBuilder.group({
    email : [null, [Validators.required, Validators.email]],
    fullName : [null, [Validators.required, Validators.minLength(2), Validators.maxLength(100)]],
    userName : [null, Validators.required],
    password : [null, [Validators.required, Validators.minLength(8), Validators.pattern(/^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z0-9]).{8,}$/)]],
    profileImage : [null]
  });

  register(){
    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }
    this.authService.isLoading.set(true);
    const formData = new FormData();
    const v = this.registerForm.value;
    formData.append('Email', v.email);
    formData.append('FullName', v.fullName);
    formData.append('UserName', v.userName);
    formData.append('Password', v.password);
    if (v.profileImage) formData.append('ProfileImage', v.profileImage);
    this.authService.register(formData).pipe(
      finalize(() => this.authService.isLoading.set(false))
    ).subscribe({
      next: (response: IApiResponse<string>) => {
        if(!response._isSucceeded){
          this.snackBar.open(response._error || 'Registration failed.', 'Close', { duration: 3000, panelClass: ['error-snackbar'] });
          return;
        }
        this.snackBar.open("User registered successfully!", "Close", {duration: 2000, panelClass: ['success-snackbar']});
        this.router.navigate(['/auth/login']);
      },
      error: (error: HttpErrorResponse) => {
        const msg = error.error?._error ?? error.error?.title ?? error.error?.message ?? 'Registration failed. Please try again.';
        this.snackBar.open(msg, 'Close', {duration: 3000, panelClass: ['error-snackbar']});
      },
    });
  }

  togglePassword(){
    this.hide.set(!this.hide());
  }

  onFileSelected(event: any){
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if(!file) {
      return;
    }
    else if(file.size > this.maxImageSize){
      this.registerForm.patchValue({profileImage: null});
      input.value = '';
      this.snackBar.open('Image size must not exceed 5 MB.', 'Close', { duration: 3000, panelClass: ['error-snackbar'] });
      return;
    }
    else {
      this.registerForm.patchValue({ profileImage: file });
      const fileReader = new FileReader();
      fileReader.onload = (e) => {
        this.profilePicture.set(fileReader.result as string);
      };
      fileReader.readAsDataURL(file);
    }
  }
}
