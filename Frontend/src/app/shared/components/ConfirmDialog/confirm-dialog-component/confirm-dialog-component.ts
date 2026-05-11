import { Component, OnInit } from '@angular/core';
import { ConfirmDialogService } from '../../../../core/services/confirm-dialog-service';
import { ConfirmDialogData } from '../../../../core/models/_common/confirm-dialog-data';

@Component({
  selector: 'app-confirm-dialog-component',
  imports: [],
  templateUrl: './confirm-dialog-component.html',
  styleUrl: './confirm-dialog-component.scss',
})
export class ConfirmDialogComponent implements OnInit {
  isVisible = false;
  dialogData: ConfirmDialogData = { message: '' };

  constructor(private confirmDialogService: ConfirmDialogService) {}

  ngOnInit(): void {
    this.confirmDialogService.dialogState$.subscribe((data) => {
      this.dialogData = data;
      this.isVisible = true;
    });
  }

  onConfirm(): void {
    this.isVisible = false;
    this.confirmDialogService.respond(true);
  }

  onCancel(): void {
    this.isVisible = false;
    this.confirmDialogService.respond(false);
  }

}
