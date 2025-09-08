import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, FormsModule, RouterModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss'
})
export class LoginComponent {
  loginForm: FormGroup;
  submitted = false;
  errorMessage = '';

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router
  ) {
    this.loginForm = this.fb.group({
      username: ['', [Validators.required, Validators.minLength(3)]],
      password: ['', [Validators.required, Validators.minLength(6)]]
    });
  }

  get f() {
    return this.loginForm.controls;
  }

  login() {
    this.submitted = true;

    if (this.loginForm.invalid) return;

    const data = {
      username: this.loginForm.value.username,
      password: this.loginForm.value.password
    };

    this.authService.login(data).subscribe({
      next: (res: any) => {
        if (res && res.token) {
          this.authService.saveToken(res.token);

          const userObj = {
            username: res.username,
            role: res.role,
            userId: res.userId,
            profileImagePath: res.profileImagePath // may be null
          };

          // ✅ save user through AuthService (notify HeaderComponent also)
          this.authService.saveUser(userObj);

          // Role-based redirect
          if (res.role === 'User') {
            this.router.navigate(['appointments']);
          } else if (res.role === 'Admin') {
            this.router.navigate(['admin/appointments']);
          } else {
            this.router.navigate(['/']);
          }
        } else {
          this.errorMessage = 'Invalid username or password';
        }
      },
      error: (err) => {
        console.error("Login error:", err);
        if (err.status === 401) {
          this.errorMessage = 'Invalid username or password';
        } else {
          this.errorMessage = 'Login failed. Please try again.';
        }
      }
    });
  }
}
