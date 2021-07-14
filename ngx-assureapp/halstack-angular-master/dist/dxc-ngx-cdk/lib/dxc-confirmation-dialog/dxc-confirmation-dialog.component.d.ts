import { MatDialogRef } from "@angular/material/dialog";
export interface DialogData {
    cancelText: string;
    confirmText: string;
    message: string;
    title: string;
}
export declare class DxcConfirmationDialogComponent {
    data: DialogData;
    private mdDialogRef;
    constructor(data: DialogData, mdDialogRef: MatDialogRef<DxcConfirmationDialogComponent>);
    cancel(): void;
    close(value: any): void;
    confirm(): void;
    onEsc(): void;
}
