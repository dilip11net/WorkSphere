import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { LucideEye, LucideEyeOff } from '@lucide/angular';
import { AuthService } from '../../../core/auth/auth.service';

@Component({
  imports: [ReactiveFormsModule, LucideEye, LucideEyeOff],
  selector: 'app-login',
  styleUrls: ['./login.scss'],
  templateUrl: './login.html',
})
export class Login {
  private authService = inject(AuthService);
  private fb = inject(FormBuilder);
  
loginForm = this.fb.group(
  {
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(8)]],
  },
  {
    updateOn: 'blur',
  },
);

  submitted = false;

  onSubmit(): void {
     this.submitted = true;
     if (this.loginForm.invalid) {
    this.loginForm.markAllAsTouched();
    return;
  }
  this.authService.login(
  this.loginForm.value.email!,
  this.loginForm.value.password!
  ).subscribe({
    next: (response) => {
      console.log('Login successful:', response);
    },
    error: (error) => {
      console.error('Login failed:', error);
    },
  });
  }

  showPassword = signal(false);
  togglePasswordVisibility(): void {
  this.showPassword.update(value => !value);
  }
  
  rememberMe = signal(false);

}
