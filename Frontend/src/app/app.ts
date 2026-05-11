import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { ConfirmDialogComponent } from './shared/components/ConfirmDialog/confirm-dialog-component/confirm-dialog-component';
import { AlertComponent } from './shared/components/alert/alert-component';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, ConfirmDialogComponent, AlertComponent],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App {
  protected readonly title = signal('StoreManager');
}
