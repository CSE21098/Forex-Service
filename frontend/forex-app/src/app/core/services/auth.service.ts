import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { LoginDto, RegisterDto, TokenResponse } from '../models/user';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly base = `${environment.apiUrl}/auth`;
  readonly currentUser = signal<TokenResponse | null>(this.loadUser());

  constructor(private http: HttpClient, private router: Router) {}

  register(dto: RegisterDto) {
    return this.http.post<TokenResponse>(`${this.base}/register`, dto).pipe(
      tap(res => this.persist(res))
    );
  }

  login(dto: LoginDto) {
    return this.http.post<TokenResponse>(`${this.base}/login`, dto).pipe(
      tap(res => this.persist(res))
    );
  }

  logout() {
    localStorage.removeItem('forex_token');
    localStorage.removeItem('forex_user');
    this.currentUser.set(null);
    this.router.navigate(['/login']);
  }

  getToken(): string | null {
    return localStorage.getItem('forex_token');
  }

  isLoggedIn(): boolean {
    const token = this.getToken();
    if (!token) return false;
    try {
      const payload = JSON.parse(atob(token.split('.')[1]));
      if (payload.exp * 1000 < Date.now()) { this.logout(); return false; }
      return true;
    } catch { this.logout(); return false; }
  }

  isAdmin(): boolean {
    return this.currentUser()?.role === 'Admin';
  }

  private persist(res: TokenResponse) {
    localStorage.setItem('forex_token', res.token);
    localStorage.setItem('forex_user', JSON.stringify(res));
    this.currentUser.set(res);
  }

  private loadUser(): TokenResponse | null {
    const raw = localStorage.getItem('forex_user');
    return raw ? JSON.parse(raw) : null;
  }
}
