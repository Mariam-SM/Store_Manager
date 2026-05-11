import { Injectable } from '@angular/core';
import { Observable, Subject } from 'rxjs';
import { ConfirmDialogData } from '../models/_common/confirm-dialog-data';

@Injectable({
  providedIn: 'root',
})
export class ConfirmDialogService {

  private dialogSubject = new Subject<ConfirmDialogData>();
  private responseSubject = new Subject<boolean>();

  dialogState$: Observable<ConfirmDialogData> = this.dialogSubject.asObservable();

  confirm(data: ConfirmDialogData): Observable<boolean> {
    this.dialogSubject.next(data);
    return this.responseSubject.asObservable();
  }

  respond(result: boolean): void {
    this.responseSubject.next(result);
  }
}
