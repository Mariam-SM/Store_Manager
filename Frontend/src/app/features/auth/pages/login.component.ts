import { Component, inject } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';

import { LoginRequest } from '../core/models/login-request.model';
import { CommonModule } from '@angular/common';
import { AlertService } from '../../../core/services/alert-service';
import { AuthService } from '../core/services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [ReactiveFormsModule, CommonModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss'
})
export class LoginComponent {

  private authService = inject(AuthService);
  private router = inject(Router);
  private alertService = inject(AlertService);

  loginForm = new FormGroup({
    email: new FormControl('', [Validators.required, Validators.email]),
    password: new FormControl('', [Validators.required, Validators.minLength(8)])
  });

  isLoading = false;
  showPassword = false;

  get errorMessage(): string | null {
    const alert = this.alertService.alert();
    return alert?.type === 'error' ? alert.message : null;
  }

  constructor() {
    if (this.authService.isLoggedIn()) {
      this.router.navigate(['/products']);
    }
  }

  get email() { return this.loginForm.get('email')!; }
  get password() { return this.loginForm.get('password')!; }

  togglePassword() {
    this.showPassword = !this.showPassword;
  }

  onSubmit(): void {
    if (this.loginForm.invalid) return;

    this.isLoading = true;
    this.alertService.clear();

    const { email, password } = this.loginForm.value;

    this.authService.login({ email, password } as LoginRequest).subscribe({
      next: () => this.router.navigate(['/products']),
      error: () => this.isLoading = false
    });
  }
}