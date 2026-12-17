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
  selector: 'app-register',
  styles: ``,
  templateUrl: './register.component.html',
})
export class RegisterComponent {
  profilePicture : WritableSignal<string> = signal('https://randomuser.me/api/portraits/lego/5.jpg');

  authService = inject(AuthService);
  snackBar = inject(MatSnackBar);
  router = inject(Router);
  formBuilder = inject(FormBuilder)

  registerForm : FormGroup = this.formBuilder.group({
    email : [null, [Validators.required, Validators.email]],
    fullName : [null, Validators.required],
    userName : [null, Validators.required],
    password : [null, [Validators.required, Validators.minLength(8), Validators.pattern(/^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[#@$!%*?&])[A-Za-z\d#@$!%*?&]{8,}$/)]],
    profileImage : [null, Validators.required]
  });

  register(){
    this.authService.isLoading.set(true);
    const formData = new FormData();
    const v = this.registerForm.value;
    if (v.email) formData.append('Email', v.email);
    if (v.fullName) formData.append('FullName', v.fullName);
    if (v.userName) formData.append('UserName', v.userName);
    if (v.password) formData.append('Password', v.password);
    if (v.profileImage) formData.append('ProfileImage', v.profileImage);
    this.authService.register(formData).subscribe({
      next: () => {
        this.snackBar.open("User registered successfully!", "Close", {duration: 500})
        this.authService.isLoading.set(false);
      },
      error: (error: HttpErrorResponse) => {
        let err = error.error as IApiResponse<string>;
        this.snackBar.open(err._error, 'Close');
        this.authService.isLoading.set(false);
      },
      complete: () => {
        this.router.navigate(['/auth/login']);
        this.authService.isLoading.set(false);
      }
    });
  }

  hide = signal(false);
  togglePassword(event: MouseEvent){
    this.hide.set(!this.hide());
  }

  onFileSelected(event: any){
    const input = event.target as HTMLInputElement;
    const file: File | undefined = input.files?.[0];
    if (file) {
      this.registerForm.patchValue({ profileImage: file });
      const fileReader = new FileReader();
      fileReader.readAsDataURL(file);
      fileReader.onload = (e) => {
        this.profilePicture.set(e.target!.result as string);
      };
    }
  }
}
