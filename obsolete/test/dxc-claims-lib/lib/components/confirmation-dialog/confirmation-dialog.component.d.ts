import { MatDialogRef } from "@angular/material";
export interface DialogData {
    cancelText: string;
    confirmText: string;
    message: string;
    title: string;
}
export declare class ConfirmationDialogComponent {
    data: DialogData;
    private mdDialogRef;
    constructor(data: DialogData, mdDialogRef: MatDialogRef<ConfirmationDialogComponent>);
    cancel(): void;
    close(value: any): void;
    confirm(): void;
    onEsc(): void;
}
