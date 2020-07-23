import { MatDialog, MatDialogRef } from '@angular/material';
import { ConfirmationDialogComponent } from './confirmation-dialog.component';
import { Observable } from 'rxjs';
export declare class ConfirmationDialogService {
    private dialog;
    constructor(dialog: MatDialog);
    dialogRef: MatDialogRef<ConfirmationDialogComponent>;
    confirm(options: any): void;
    confirmed(): Observable<any>;
}
