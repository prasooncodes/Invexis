import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { environment } from '../environment/environment';

@Injectable({
  providedIn: 'root',
})
export class Auth {
  private authApiUrl = environment.authApiUrl;

  constructor(private http:HttpClient,
    private router:Router) {}

  login(credentials: {username: string; password: string}):
  Observable<{token: string}> {
    return this.http.post<{token: string}>
    (`${this.authApiUrl}/Login`, credentials).pipe(
      tap(response => {
        localStorage.setItem('currentUserToken', response.token);
      })
    );
  }

  logout(): void {
    localStorage.removeItem('currentUserToken');
    alert('Logged out successfully!');
    this.router.navigateByUrl('/login');
  }

  isLoggedIn(): boolean {
    return localStorage.getItem('currentUserToken') !== null;
  }
}
