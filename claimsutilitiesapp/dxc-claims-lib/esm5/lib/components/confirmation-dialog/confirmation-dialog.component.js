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
var ConfirmationDialogComponent = /** @class */ (function () {
    function ConfirmationDialogComponent(data, mdDialogRef) {
        this.data = data;
        this.mdDialogRef = mdDialogRef;
    }
    /**
     * @return {?}
     */
    ConfirmationDialogComponent.prototype.cancel = /**
     * @return {?}
     */
    function () {
        this.close(false);
    };
    /**
     * @param {?} value
     * @return {?}
     */
    ConfirmationDialogComponent.prototype.close = /**
     * @param {?} value
     * @return {?}
     */
    function (value) {
        this.mdDialogRef.close(value);
    };
    /**
     * @return {?}
     */
    ConfirmationDialogComponent.prototype.confirm = /**
     * @return {?}
     */
    function () {
        this.close(true);
    };
    /**
     * @return {?}
     */
    ConfirmationDialogComponent.prototype.onEsc = /**
     * @return {?}
     */
    function () {
        this.close(false);
    };
    ConfirmationDialogComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-claims-confirmation-dialog',
                    template: "<div class=\"header\">\r\n  <h1 id=\"confirm-dialog-header\" class=\"border-bottom\" mat-dialog-title>{{ data.title }}</h1>\r\n</div>\r\n<div mat-dialog-content>\r\n  <p id=\"confirm-dialog-desc\" class=\"dialog-message\">{{ data.message }}</p>\r\n</div>\r\n<div mat-dialog-actions>\r\n  <button class=\"btn btn-cancel\" matTooltip=\"{{data.cancelText}}\" (click)=\"cancel()\">{{data.cancelText}}</button>\r\n  <button class=\"btn btn-confirm\" matTooltip=\"{{data.confirmText}}\" (click)=\"confirm()\">{{data.confirmText}}</button>\r\n</div>\r\n",
                    styles: [".btn-confirm{background-color:#145388;color:#fff}"]
                }] }
    ];
    /** @nocollapse */
    ConfirmationDialogComponent.ctorParameters = function () { return [
        { type: undefined, decorators: [{ type: Inject, args: [MAT_DIALOG_DATA,] }] },
        { type: MatDialogRef }
    ]; };
    ConfirmationDialogComponent.propDecorators = {
        onEsc: [{ type: HostListener, args: ["keydown.esc",] }]
    };
    return ConfirmationDialogComponent;
}());
export { ConfirmationDialogComponent };
if (false) {
    /** @type {?} */
    ConfirmationDialogComponent.prototype.data;
    /**
     * @type {?}
     * @private
     */
    ConfirmationDialogComponent.prototype.mdDialogRef;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY29uZmlybWF0aW9uLWRpYWxvZy5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2NvbmZpcm1hdGlvbi1kaWFsb2cvY29uZmlybWF0aW9uLWRpYWxvZy5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQTJCLFNBQVMsRUFBRSxZQUFZLEVBQUUsTUFBTSxFQUFVLE1BQU0sZUFBZSxDQUFDO0FBQ2pHLE9BQU8sRUFBRSxlQUFlLEVBQUUsWUFBWSxFQUFFLE1BQU0sbUJBQW1CLENBQUM7Ozs7QUFDbEUsZ0NBS0M7OztJQUpDLGdDQUFtQjs7SUFDbkIsaUNBQW9COztJQUNwQiw2QkFBZ0I7O0lBQ2hCLDJCQUFhOztBQUdmO0lBT0UscUNBQTRDLElBQWdCLEVBQVUsV0FBc0Q7UUFBaEYsU0FBSSxHQUFKLElBQUksQ0FBWTtRQUFVLGdCQUFXLEdBQVgsV0FBVyxDQUEyQztJQUUzSCxDQUFDOzs7O0lBQ0ssNENBQU07OztJQUFiO1FBQ0UsSUFBSSxDQUFDLEtBQUssQ0FBQyxLQUFLLENBQUMsQ0FBQztJQUNwQixDQUFDOzs7OztJQUNNLDJDQUFLOzs7O0lBQVosVUFBYSxLQUFLO1FBQ2hCLElBQUksQ0FBQyxXQUFXLENBQUMsS0FBSyxDQUFDLEtBQUssQ0FBQyxDQUFDO0lBQ2hDLENBQUM7Ozs7SUFDTSw2Q0FBTzs7O0lBQWQ7UUFDRSxJQUFJLENBQUMsS0FBSyxDQUFDLElBQUksQ0FBQyxDQUFDO0lBQ25CLENBQUM7Ozs7SUFFTSwyQ0FBSzs7O0lBRFo7UUFFRSxJQUFJLENBQUMsS0FBSyxDQUFDLEtBQUssQ0FBQyxDQUFDO0lBQ3BCLENBQUM7O2dCQXRCRixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLGdDQUFnQztvQkFDMUMsOGlCQUFtRDs7aUJBRXBEOzs7O2dEQUdjLE1BQU0sU0FBQyxlQUFlO2dCQWZYLFlBQVk7Ozt3QkEyQm5DLFlBQVksU0FBQyxhQUFhOztJQUk3QixrQ0FBQztDQUFBLEFBdkJELElBdUJDO1NBbEJZLDJCQUEyQjs7O0lBRTFCLDJDQUFnRDs7Ozs7SUFBRSxrREFBOEQiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDaGFuZ2VEZXRlY3Rpb25TdHJhdGVneSwgQ29tcG9uZW50LCBIb3N0TGlzdGVuZXIsIEluamVjdCwgT3V0cHV0IH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IE1BVF9ESUFMT0dfREFUQSwgTWF0RGlhbG9nUmVmIH0gZnJvbSBcIkBhbmd1bGFyL21hdGVyaWFsXCI7XHJcbmV4cG9ydCBpbnRlcmZhY2UgRGlhbG9nRGF0YSB7XHJcbiAgY2FuY2VsVGV4dDogc3RyaW5nLFxyXG4gIGNvbmZpcm1UZXh0OiBzdHJpbmcsXHJcbiAgbWVzc2FnZTogc3RyaW5nLFxyXG4gIHRpdGxlOiBzdHJpbmdcclxufVxyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtY2xhaW1zLWNvbmZpcm1hdGlvbi1kaWFsb2cnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9jb25maXJtYXRpb24tZGlhbG9nLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9jb25maXJtYXRpb24tZGlhbG9nLmNvbXBvbmVudC5zY3NzJ11cclxufSlcclxuZXhwb3J0IGNsYXNzIENvbmZpcm1hdGlvbkRpYWxvZ0NvbXBvbmVudCB7XHJcblxyXG4gIGNvbnN0cnVjdG9yKEBJbmplY3QoTUFUX0RJQUxPR19EQVRBKSBwdWJsaWMgZGF0YTogRGlhbG9nRGF0YSwgcHJpdmF0ZSBtZERpYWxvZ1JlZjogTWF0RGlhbG9nUmVmPENvbmZpcm1hdGlvbkRpYWxvZ0NvbXBvbmVudD4pIHtcclxuXHJcbiAgIH1cclxuICBwdWJsaWMgY2FuY2VsKCkge1xyXG4gICAgdGhpcy5jbG9zZShmYWxzZSk7XHJcbiAgfVxyXG4gIHB1YmxpYyBjbG9zZSh2YWx1ZSkge1xyXG4gICAgdGhpcy5tZERpYWxvZ1JlZi5jbG9zZSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHB1YmxpYyBjb25maXJtKCkge1xyXG4gICAgdGhpcy5jbG9zZSh0cnVlKTtcclxuICB9XHJcbiAgQEhvc3RMaXN0ZW5lcihcImtleWRvd24uZXNjXCIpXHJcbiAgcHVibGljIG9uRXNjKCkge1xyXG4gICAgdGhpcy5jbG9zZShmYWxzZSk7XHJcbiAgfVxyXG59XHJcbiJdfQ==