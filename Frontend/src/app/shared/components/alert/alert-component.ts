// shared/components/alert/alert.component.ts
import { Component, effect, inject } from '@angular/core';
import { AlertService } from '../../../core/services/alert-service';
import { AlertType } from '../../../core/models/_common/alert';

@Component({
  selector: 'app-alert',
  standalone: true,
  template: `
    @if (alertService.alert(); as alert) {
      <div class="alert alert-{{ alert.type }}" (click)="alertService.clear()">
        <span>{{ getIcon(alert.type) }}</span>
        <span>{{ alert.message }}</span>
        <button class="alert-close" (click)="alertService.clear()">✕</button>
      </div>
    }
  `,
  styles: [`
    .alert {
      position: fixed;
      bottom: 1.5rem;
      right: 1.5rem;
      z-index: 9999;
      display: flex;
      align-items: center;
      gap: 0.75rem;
      padding: 0.75rem 1.25rem;
      border-radius: 8px;
      color: white;
      font-size: 0.9rem;
      min-width: 260px;
      box-shadow: 0 4px 12px rgba(0,0,0,0.15);
      cursor: pointer;
      animation: slideIn 0.3s ease;
    }
    .alert-success { background: #22c55e; }
    .alert-error   { background: #ef4444; }
    .alert-warning { background: #f59e0b; }

    .alert-close {
      margin-left: auto;
      background: none;
      border: none;
      color: white;
      font-size: 1rem;
      cursor: pointer;
    }

    @keyframes slideIn {
      from { transform: translateX(110%); opacity: 0; }
      to   { transform: translateX(0);    opacity: 1; }
    }
  `]
})
export class AlertComponent {
  alertService = inject(AlertService);
  private timer: ReturnType<typeof setTimeout> | null = null;

  constructor() {
    effect(() => {
      if (this.alertService.alert()) {
        if (this.timer) clearTimeout(this.timer);
        this.timer = setTimeout(() => this.alertService.clear(), 3000);
      }
    });
  }

  getIcon(type: AlertType): string {
    const icons: Record<AlertType, string> = {
      success: '✅',
      error: '❌',
      warning: '⚠️'
    };
    return icons[type];
  }
}