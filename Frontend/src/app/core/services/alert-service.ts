// core/services/alert.service.ts
import { Injectable, signal } from '@angular/core';
import { Alert } from '../models/_common/alert';


@Injectable({ providedIn: 'root' })
export class AlertService {
  alert = signal<Alert | null>(null);

  showError(message: string) {
    this.alert.set({ message, type: 'error' });
  }

  showSuccess(message: string) {
    this.alert.set({ message, type: 'success' });
  }

  clear() {
    this.alert.set(null);
  }
}