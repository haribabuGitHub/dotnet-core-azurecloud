import { Injectable } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { DxcConfirmationDialogComponent } from './dxc-confirmation-dialog.component';
import { map, take } from 'rxjs/operators';
import * as i0 from "@angular/core";
import * as i1 from "@angular/material/dialog";
export class DxcConfirmationDialogService {
    constructor(dialog) {
        this.dialog = dialog;
    }
    confirm(options) {
        const dialogwidth = '40vw';
        this.dialogRef = this.dialog.open(DxcConfirmationDialogComponent, {
            data: {
                title: options.title,
                message: options.message,
                cancelText: options.cancelText,
                confirmText: options.confirmText
            },
            ariaLabel: options.title + ' ' + options.message,
            autoFocus: false,
            width: options.dialogwidth ? options.dialogwidth : dialogwidth
        });
    }
    confirmed() {
        return this.dialogRef.afterClosed().pipe(take(1), map(res => {
            return res;
        }));
    }
}
DxcConfirmationDialogService.ɵprov = i0.ɵɵdefineInjectable({ factory: function DxcConfirmationDialogService_Factory() { return new DxcConfirmationDialogService(i0.ɵɵinject(i1.MatDialog)); }, token: DxcConfirmationDialogService, providedIn: "root" });
DxcConfirmationDialogService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
DxcConfirmationDialogService.ctorParameters = () => [
    { type: MatDialog }
];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWNvbmZpcm1hdGlvbi1kaWFsb2cuc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiJDOi9Qcm9qZWN0L0Fzc3VyZUNsYWltc0Rldi9Bc3N1cmVDbGFpbXNEZXYvbmd4LWFzc3VyZWFwcC9oYWxzdGFjay1hbmd1bGFyLW1hc3Rlci9wcm9qZWN0cy9keGMtbmd4LWNkay9zcmMvIiwic291cmNlcyI6WyJsaWIvZHhjLWNvbmZpcm1hdGlvbi1kaWFsb2cvZHhjLWNvbmZpcm1hdGlvbi1kaWFsb2cuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiQUFBQSxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQzNDLE9BQU8sRUFBRSxTQUFTLEVBQWdCLE1BQU0sMEJBQTBCLENBQUM7QUFDbkUsT0FBTyxFQUFFLDhCQUE4QixFQUFFLE1BQU0scUNBQXFDLENBQUM7QUFHckYsT0FBTyxFQUFFLEdBQUcsRUFBRSxJQUFJLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQzs7O0FBSzNDLE1BQU0sT0FBTyw0QkFBNEI7SUFFdkMsWUFBb0IsTUFBaUI7UUFBakIsV0FBTSxHQUFOLE1BQU0sQ0FBVztJQUFJLENBQUM7SUFHbkMsT0FBTyxDQUFDLE9BQU87UUFDcEIsTUFBTSxXQUFXLEdBQUcsTUFBTSxDQUFDO1FBQzNCLElBQUksQ0FBQyxTQUFTLEdBQUcsSUFBSSxDQUFDLE1BQU0sQ0FBQyxJQUFJLENBQUMsOEJBQThCLEVBQUU7WUFDaEUsSUFBSSxFQUFFO2dCQUNKLEtBQUssRUFBRSxPQUFPLENBQUMsS0FBSztnQkFDcEIsT0FBTyxFQUFFLE9BQU8sQ0FBQyxPQUFPO2dCQUN4QixVQUFVLEVBQUUsT0FBTyxDQUFDLFVBQVU7Z0JBQzlCLFdBQVcsRUFBRSxPQUFPLENBQUMsV0FBVzthQUNqQztZQUNELFNBQVMsRUFBRSxPQUFPLENBQUMsS0FBSyxHQUFHLEdBQUcsR0FBRyxPQUFPLENBQUMsT0FBTztZQUNoRCxTQUFTLEVBQUUsS0FBSztZQUNoQixLQUFLLEVBQUUsT0FBTyxDQUFDLFdBQVcsQ0FBQyxDQUFDLENBQUMsT0FBTyxDQUFDLFdBQVcsQ0FBQyxDQUFDLENBQUMsV0FBVztTQUMvRCxDQUFDLENBQUM7SUFDTCxDQUFDO0lBRU0sU0FBUztRQUNkLE9BQU8sSUFBSSxDQUFDLFNBQVMsQ0FBQyxXQUFXLEVBQUUsQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLENBQUMsQ0FBQyxFQUFFLEdBQUcsQ0FBQyxHQUFHLENBQUMsRUFBRTtZQUMxRCxPQUFPLEdBQUcsQ0FBQztRQUNiLENBQUMsQ0FDQSxDQUFDLENBQUM7SUFDTCxDQUFDOzs7O1lBNUJGLFVBQVUsU0FBQztnQkFDVixVQUFVLEVBQUUsTUFBTTthQUNuQjs7O1lBUlEsU0FBUyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgTWF0RGlhbG9nLCBNYXREaWFsb2dSZWYgfSBmcm9tICdAYW5ndWxhci9tYXRlcmlhbC9kaWFsb2cnO1xyXG5pbXBvcnQgeyBEeGNDb25maXJtYXRpb25EaWFsb2dDb21wb25lbnQgfSBmcm9tICcuL2R4Yy1jb25maXJtYXRpb24tZGlhbG9nLmNvbXBvbmVudCc7XHJcblxyXG5pbXBvcnQgeyBPYnNlcnZhYmxlIH0gZnJvbSAncnhqcyc7XHJcbmltcG9ydCB7IG1hcCwgdGFrZSB9IGZyb20gJ3J4anMvb3BlcmF0b3JzJztcclxuXHJcbkBJbmplY3RhYmxlKHtcclxuICBwcm92aWRlZEluOiAncm9vdCdcclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y0NvbmZpcm1hdGlvbkRpYWxvZ1NlcnZpY2Uge1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGRpYWxvZzogTWF0RGlhbG9nKSB7IH1cclxuICBkaWFsb2dSZWY6IE1hdERpYWxvZ1JlZjxEeGNDb25maXJtYXRpb25EaWFsb2dDb21wb25lbnQ+O1xyXG5cclxuICBwdWJsaWMgY29uZmlybShvcHRpb25zKSB7XHJcbiAgICBjb25zdCBkaWFsb2d3aWR0aCA9ICc0MHZ3JztcclxuICAgIHRoaXMuZGlhbG9nUmVmID0gdGhpcy5kaWFsb2cub3BlbihEeGNDb25maXJtYXRpb25EaWFsb2dDb21wb25lbnQsIHtcclxuICAgICAgZGF0YToge1xyXG4gICAgICAgIHRpdGxlOiBvcHRpb25zLnRpdGxlLFxyXG4gICAgICAgIG1lc3NhZ2U6IG9wdGlvbnMubWVzc2FnZSxcclxuICAgICAgICBjYW5jZWxUZXh0OiBvcHRpb25zLmNhbmNlbFRleHQsXHJcbiAgICAgICAgY29uZmlybVRleHQ6IG9wdGlvbnMuY29uZmlybVRleHRcclxuICAgICAgfSxcclxuICAgICAgYXJpYUxhYmVsOiBvcHRpb25zLnRpdGxlICsgJyAnICsgb3B0aW9ucy5tZXNzYWdlLFxyXG4gICAgICBhdXRvRm9jdXM6IGZhbHNlLFxyXG4gICAgICB3aWR0aDogb3B0aW9ucy5kaWFsb2d3aWR0aCA/IG9wdGlvbnMuZGlhbG9nd2lkdGggOiBkaWFsb2d3aWR0aFxyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgY29uZmlybWVkKCk6IE9ic2VydmFibGU8YW55PiB7XHJcbiAgICByZXR1cm4gdGhpcy5kaWFsb2dSZWYuYWZ0ZXJDbG9zZWQoKS5waXBlKHRha2UoMSksIG1hcChyZXMgPT4ge1xyXG4gICAgICByZXR1cm4gcmVzO1xyXG4gICAgfVxyXG4gICAgKSk7XHJcbiAgfVxyXG5cclxuXHJcbn1cclxuIl19