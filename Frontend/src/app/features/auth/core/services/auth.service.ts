import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { BehaviorSubject, tap } from 'rxjs';
import { LoginRequest } from '../models/login-request.model';
import { LoginResponse } from '../models/login-response.model';
import { AuthHttpService } from './auth-http-service';
import { LocalStorageService } from '../../../../core/services/local-storage-service';


const USER_KEY = 'user';

@Injectable({ providedIn: 'root' })
export class AuthService {

  private currentUserSubject = new BehaviorSubject<LoginResponse | null>(null);
  currentUser$ = this.currentUserSubject.asObservable();

  constructor(
    private router: Router,
    private authHttpService: AuthHttpService,
    private localStorageService: LocalStorageService
  ) {
    this.restoreUser();
  }

  login(request: LoginRequest) {
    return this.authHttpService.login(request).pipe(
      tap(user => this.saveUser(user))
    );
  }

  logout() {
    this.localStorageService.remove(USER_KEY);
    this.currentUserSubject.next(null);
    this.router.navigate(['/login']);
  }

  isLoggedIn(): boolean {
    return !!this.getToken();
  }

  getToken(): string | null {
    return this.localStorageService.get<LoginResponse>(USER_KEY)?.token ?? null;
  }

  getCurrentUser() {
    return this.currentUser$;
  }

  hasClaim(claim: string): boolean {
    const user = this.localStorageService.get<LoginResponse>(USER_KEY);
    return user?.claims?.includes(claim) ?? false;
  }

  private saveUser(user: LoginResponse) {
    this.localStorageService.set<LoginResponse>(USER_KEY, user);
    this.currentUserSubject.next(user);
  }

  private restoreUser() {
    const user = this.localStorageService.get<LoginResponse>(USER_KEY);
    if (user) {
      this.currentUserSubject.next(user);
    }
  }
}