import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../services/auth.service';
import { RouterModule, Router } from '@angular/router';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [ReactiveFormsModule, CommonModule, RouterModule],
  templateUrl: './register.component.html',
  styleUrl: './register.component.scss'
})
export class RegisterComponent {
  registerForm: FormGroup;
  submitted = false;
  serverError = '';
  selectedFile: File | null = null;

  constructor(private fb: FormBuilder, private authService: AuthService, private router: Router) {
    this.registerForm = this.fb.group({
      username: ['', [Validators.required, Validators.minLength(3)]],
      password: ['', [Validators.required, Validators.minLength(6)]],
      role: ['User', Validators.required]
    });
  }

  get f() {
    return this.registerForm.controls;
  }

  onFileSelected(event: any) {
    const file = event.target.files?.[0];
    if (file) {
      this.selectedFile = file;
    }
  }

  register() {
    this.submitted = true;
    this.serverError = '';

    if (this.registerForm.invalid) {
      return;
    }

    const formData = new FormData();
    formData.append('Username', this.registerForm.value.username);
    formData.append('Password', this.registerForm.value.password);
    formData.append('Role', this.registerForm.value.role);
    if (this.selectedFile) {
      formData.append('file', this.selectedFile);
    }

    this.authService.register(formData).subscribe({
      next: (res) => {
        // server returns token + profileImagePath; we redirect to login
        this.router.navigate(['/login']);
      },
      error: (err) => {
        this.serverError = err.error?.message || 'Registration failed. Username may already exist.';
      }
    });
  }
}

