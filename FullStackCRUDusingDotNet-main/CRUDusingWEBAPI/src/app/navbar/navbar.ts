import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
// 1. Ensure RouterLinkActive is imported here
import { RouterLink, RouterLinkActive } from '@angular/router'; 
import { Auth } from '../auth/auth';

@Component({
  selector: 'app-navbar',
  standalone: true,
  // 2. Add RouterLinkActive to this array
  imports: [CommonModule, RouterLink, RouterLinkActive], 
  templateUrl: './navbar.html',
  styleUrl: './navbar.css'
})
export class Navbar {
  constructor(private authService: Auth) {}

  isLoggedIn(): boolean {
    return this.authService.isLoggedIn();
  }

  logout(): void {
    this.authService.logout();
  }
}
