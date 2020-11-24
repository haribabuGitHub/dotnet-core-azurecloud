/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/confirmation-dialog/confirmation-dialog.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, HostListener, Inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef } from "@angular/material";
/**
 * @record
 */
export function DialogData() { }
if (false) {
    /** @type {?} */
    DialogData.prototype.cancelText;
    /** @type {?} */
    DialogData.prototype.confirmText;
    /** @type {?} */
    DialogData.prototype.message;
    /** @type {?} */
    DialogData.prototype.title;
}
export class ConfirmationDialogComponent {
    /**
     * @param {?} data
     * @param {?} mdDialogRef
     */
    constructor(data, mdDialogRef) {
        this.data = data;
        this.mdDialogRef = mdDialogRef;
    }
    /**
     * @return {?}
     */
    cancel() {
        this.close(false);
    }
    /**
     * @param {?} value
     * @return {?}
     */
    close(value) {
        this.mdDialogRef.close(value);
    }
    /**
     * @return {?}
     */
    confirm() {
        this.close(true);
    }
    /**
     * @return {?}
     */
    onEsc() {
        this.close(false);
    }
}
ConfirmationDialogComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-confirmation-dialog',
                template: "<div class=\"header\">\r\n  <h1 id=\"confirm-dialog-header\" class=\"border-bottom\" mat-dialog-title>{{ data.title }}</h1>\r\n</div>\r\n<div mat-dialog-content>\r\n  <p id=\"confirm-dialog-desc\" class=\"dialog-message\">{{ data.message }}</p>\r\n</div>\r\n<div mat-dialog-actions>\r\n  <button class=\"btn btn-cancel\" matTooltip=\"{{data.cancelText}}\" (click)=\"cancel()\">{{data.cancelText}}</button>\r\n  <button class=\"btn btn-confirm\" matTooltip=\"{{data.confirmText}}\" (click)=\"confirm()\">{{data.confirmText}}</button>\r\n</div>\r\n",
                styles: [".btn-confirm{background-color:#145388;color:#fff}"]
            }] }
];
/** @nocollapse */
ConfirmationDialogComponent.ctorParameters = () => [
    { type: undefined, decorators: [{ type: Inject, args: [MAT_DIALOG_DATA,] }] },
    { type: MatDialogRef }
];
ConfirmationDialogComponent.propDecorators = {
    onEsc: [{ type: HostListener, args: ["keydown.esc",] }]
};
if (false) {
    /** @type {?} */
    ConfirmationDialogComponent.prototype.data;
    /**
     * @type {?}
     * @private
     */
    ConfirmationDialogComponent.prototype.mdDialogRef;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY29uZmlybWF0aW9uLWRpYWxvZy5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2NvbmZpcm1hdGlvbi1kaWFsb2cvY29uZmlybWF0aW9uLWRpYWxvZy5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQTJCLFNBQVMsRUFBRSxZQUFZLEVBQUUsTUFBTSxFQUFVLE1BQU0sZUFBZSxDQUFDO0FBQ2pHLE9BQU8sRUFBRSxlQUFlLEVBQUUsWUFBWSxFQUFFLE1BQU0sbUJBQW1CLENBQUM7Ozs7QUFDbEUsZ0NBS0M7OztJQUpDLGdDQUFtQjs7SUFDbkIsaUNBQW9COztJQUNwQiw2QkFBZ0I7O0lBQ2hCLDJCQUFhOztBQVFmLE1BQU0sT0FBTywyQkFBMkI7Ozs7O0lBRXRDLFlBQTRDLElBQWdCLEVBQVUsV0FBc0Q7UUFBaEYsU0FBSSxHQUFKLElBQUksQ0FBWTtRQUFVLGdCQUFXLEdBQVgsV0FBVyxDQUEyQztJQUUzSCxDQUFDOzs7O0lBQ0ssTUFBTTtRQUNYLElBQUksQ0FBQyxLQUFLLENBQUMsS0FBSyxDQUFDLENBQUM7SUFDcEIsQ0FBQzs7Ozs7SUFDTSxLQUFLLENBQUMsS0FBSztRQUNoQixJQUFJLENBQUMsV0FBVyxDQUFDLEtBQUssQ0FBQyxLQUFLLENBQUMsQ0FBQztJQUNoQyxDQUFDOzs7O0lBQ00sT0FBTztRQUNaLElBQUksQ0FBQyxLQUFLLENBQUMsSUFBSSxDQUFDLENBQUM7SUFDbkIsQ0FBQzs7OztJQUVNLEtBQUs7UUFDVixJQUFJLENBQUMsS0FBSyxDQUFDLEtBQUssQ0FBQyxDQUFDO0lBQ3BCLENBQUM7OztZQXRCRixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLGdDQUFnQztnQkFDMUMsOGlCQUFtRDs7YUFFcEQ7Ozs7NENBR2MsTUFBTSxTQUFDLGVBQWU7WUFmWCxZQUFZOzs7b0JBMkJuQyxZQUFZLFNBQUMsYUFBYTs7OztJQVpmLDJDQUFnRDs7Ozs7SUFBRSxrREFBOEQiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDaGFuZ2VEZXRlY3Rpb25TdHJhdGVneSwgQ29tcG9uZW50LCBIb3N0TGlzdGVuZXIsIEluamVjdCwgT3V0cHV0IH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IE1BVF9ESUFMT0dfREFUQSwgTWF0RGlhbG9nUmVmIH0gZnJvbSBcIkBhbmd1bGFyL21hdGVyaWFsXCI7XHJcbmV4cG9ydCBpbnRlcmZhY2UgRGlhbG9nRGF0YSB7XHJcbiAgY2FuY2VsVGV4dDogc3RyaW5nLFxyXG4gIGNvbmZpcm1UZXh0OiBzdHJpbmcsXHJcbiAgbWVzc2FnZTogc3RyaW5nLFxyXG4gIHRpdGxlOiBzdHJpbmdcclxufVxyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtY2xhaW1zLWNvbmZpcm1hdGlvbi1kaWFsb2cnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9jb25maXJtYXRpb24tZGlhbG9nLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9jb25maXJtYXRpb24tZGlhbG9nLmNvbXBvbmVudC5zY3NzJ11cclxufSlcclxuZXhwb3J0IGNsYXNzIENvbmZpcm1hdGlvbkRpYWxvZ0NvbXBvbmVudCB7XHJcblxyXG4gIGNvbnN0cnVjdG9yKEBJbmplY3QoTUFUX0RJQUxPR19EQVRBKSBwdWJsaWMgZGF0YTogRGlhbG9nRGF0YSwgcHJpdmF0ZSBtZERpYWxvZ1JlZjogTWF0RGlhbG9nUmVmPENvbmZpcm1hdGlvbkRpYWxvZ0NvbXBvbmVudD4pIHtcclxuXHJcbiAgIH1cclxuICBwdWJsaWMgY2FuY2VsKCkge1xyXG4gICAgdGhpcy5jbG9zZShmYWxzZSk7XHJcbiAgfVxyXG4gIHB1YmxpYyBjbG9zZSh2YWx1ZSkge1xyXG4gICAgdGhpcy5tZERpYWxvZ1JlZi5jbG9zZSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHB1YmxpYyBjb25maXJtKCkge1xyXG4gICAgdGhpcy5jbG9zZSh0cnVlKTtcclxuICB9XHJcbiAgQEhvc3RMaXN0ZW5lcihcImtleWRvd24uZXNjXCIpXHJcbiAgcHVibGljIG9uRXNjKCkge1xyXG4gICAgdGhpcy5jbG9zZShmYWxzZSk7XHJcbiAgfVxyXG59XHJcbiJdfQ==