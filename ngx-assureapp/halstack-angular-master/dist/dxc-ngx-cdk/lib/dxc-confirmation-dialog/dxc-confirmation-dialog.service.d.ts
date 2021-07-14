import { MatDialog, MatDialogRef } from '@angular/material/dialog';
import { DxcConfirmationDialogComponent } from './dxc-confirmation-dialog.component';
import { Observable } from 'rxjs';
export declare class DxcConfirmationDialogService {
    private dialog;
    constructor(dialog: MatDialog);
    dialogRef: MatDialogRef<DxcConfirmationDialogComponent>;
    confirm(options: any): void;
    confirmed(): Observable<any>;
}
