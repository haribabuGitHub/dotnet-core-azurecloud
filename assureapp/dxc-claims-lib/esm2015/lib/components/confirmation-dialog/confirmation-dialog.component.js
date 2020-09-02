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
                template: "<div class=\"header\">\r\n  <h1 mat-dialog-title>{{ data.title }}</h1>\r\n</div>\r\n<hr/>\r\n<div mat-dialog-content>\r\n  <p class=\"dialog-message\">{{ data.message }}</p>\r\n</div>\r\n<div mat-dialog-actions>\r\n  <button class=\"btn btn-cancel\" matTooltip=\"Cancel\" (click)=\"cancel()\">{{ data.cancelText }}</button>\r\n  <button class=\"btn btn-confirm\" matTooltip=\"Confirm\" (click)=\"confirm()\">{{ data.confirmText }}</button>\r\n</div>\r\n",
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY29uZmlybWF0aW9uLWRpYWxvZy5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2NvbmZpcm1hdGlvbi1kaWFsb2cvY29uZmlybWF0aW9uLWRpYWxvZy5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQTJCLFNBQVMsRUFBRSxZQUFZLEVBQUUsTUFBTSxFQUFVLE1BQU0sZUFBZSxDQUFDO0FBQ2pHLE9BQU8sRUFBRSxlQUFlLEVBQUUsWUFBWSxFQUFFLE1BQU0sbUJBQW1CLENBQUM7Ozs7QUFDbEUsZ0NBS0M7OztJQUpDLGdDQUFtQjs7SUFDbkIsaUNBQW9COztJQUNwQiw2QkFBZ0I7O0lBQ2hCLDJCQUFhOztBQVFmLE1BQU0sT0FBTywyQkFBMkI7Ozs7O0lBRXRDLFlBQTRDLElBQWdCLEVBQVUsV0FBc0Q7UUFBaEYsU0FBSSxHQUFKLElBQUksQ0FBWTtRQUFVLGdCQUFXLEdBQVgsV0FBVyxDQUEyQztJQUUzSCxDQUFDOzs7O0lBQ0ssTUFBTTtRQUNYLElBQUksQ0FBQyxLQUFLLENBQUMsS0FBSyxDQUFDLENBQUM7SUFDcEIsQ0FBQzs7Ozs7SUFDTSxLQUFLLENBQUMsS0FBSztRQUNoQixJQUFJLENBQUMsV0FBVyxDQUFDLEtBQUssQ0FBQyxLQUFLLENBQUMsQ0FBQztJQUNoQyxDQUFDOzs7O0lBQ00sT0FBTztRQUNaLElBQUksQ0FBQyxLQUFLLENBQUMsSUFBSSxDQUFDLENBQUM7SUFDbkIsQ0FBQzs7OztJQUVNLEtBQUs7UUFDVixJQUFJLENBQUMsS0FBSyxDQUFDLEtBQUssQ0FBQyxDQUFDO0lBQ3BCLENBQUM7OztZQXRCRixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLGdDQUFnQztnQkFDMUMsaWRBQW1EOzthQUVwRDs7Ozs0Q0FHYyxNQUFNLFNBQUMsZUFBZTtZQWZYLFlBQVk7OztvQkEyQm5DLFlBQVksU0FBQyxhQUFhOzs7O0lBWmYsMkNBQWdEOzs7OztJQUFFLGtEQUE4RCIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENoYW5nZURldGVjdGlvblN0cmF0ZWd5LCBDb21wb25lbnQsIEhvc3RMaXN0ZW5lciwgSW5qZWN0LCBPdXRwdXQgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgTUFUX0RJQUxPR19EQVRBLCBNYXREaWFsb2dSZWYgfSBmcm9tIFwiQGFuZ3VsYXIvbWF0ZXJpYWxcIjtcclxuZXhwb3J0IGludGVyZmFjZSBEaWFsb2dEYXRhIHtcclxuICBjYW5jZWxUZXh0OiBzdHJpbmcsXHJcbiAgY29uZmlybVRleHQ6IHN0cmluZyxcclxuICBtZXNzYWdlOiBzdHJpbmcsXHJcbiAgdGl0bGU6IHN0cmluZ1xyXG59XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1jbGFpbXMtY29uZmlybWF0aW9uLWRpYWxvZycsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL2NvbmZpcm1hdGlvbi1kaWFsb2cuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2NvbmZpcm1hdGlvbi1kaWFsb2cuY29tcG9uZW50LnNjc3MnXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgQ29uZmlybWF0aW9uRGlhbG9nQ29tcG9uZW50IHtcclxuXHJcbiAgY29uc3RydWN0b3IoQEluamVjdChNQVRfRElBTE9HX0RBVEEpIHB1YmxpYyBkYXRhOiBEaWFsb2dEYXRhLCBwcml2YXRlIG1kRGlhbG9nUmVmOiBNYXREaWFsb2dSZWY8Q29uZmlybWF0aW9uRGlhbG9nQ29tcG9uZW50Pikge1xyXG5cclxuICAgfVxyXG4gIHB1YmxpYyBjYW5jZWwoKSB7XHJcbiAgICB0aGlzLmNsb3NlKGZhbHNlKTtcclxuICB9XHJcbiAgcHVibGljIGNsb3NlKHZhbHVlKSB7XHJcbiAgICB0aGlzLm1kRGlhbG9nUmVmLmNsb3NlKHZhbHVlKTtcclxuICB9XHJcbiAgcHVibGljIGNvbmZpcm0oKSB7XHJcbiAgICB0aGlzLmNsb3NlKHRydWUpO1xyXG4gIH1cclxuICBASG9zdExpc3RlbmVyKFwia2V5ZG93bi5lc2NcIilcclxuICBwdWJsaWMgb25Fc2MoKSB7XHJcbiAgICB0aGlzLmNsb3NlKGZhbHNlKTtcclxuICB9XHJcbn1cclxuIl19