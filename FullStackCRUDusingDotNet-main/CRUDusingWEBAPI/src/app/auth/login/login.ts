import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Auth } from '../auth';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-login',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {
  loginForm: FormGroup;

  constructor(
    private fb: FormBuilder,
    private authService: Auth,
    private router: Router
  )
  {
    this.loginForm = this.fb.group({
      username: ['', Validators.required],
      password: ['', Validators.required]
    })
  }

  onSubmit(): void {
    if(this.loginForm.valid) {
      const credentials = this.loginForm.value;
      this.authService.login(credentials).subscribe({
        next: (response) => {
          // Token is already stored by the auth service
          alert('Login successful!');
          this.router.navigate(['/productlist']);
        },
        error: (error) => {
          console.error('Error during login:', error);
          // Backend returns 401 with message "Invalid username" or "Invalid Password"
          const errorMessage = error.error || 'Invalid username or password. Please try again.';
          alert(errorMessage);
        }
      });
    }
  }
}
