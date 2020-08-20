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
                    selector: 'assureclaims-common-confirmation-dialog',
                    template: "<div class=\"header\">\r\n  <h1 mat-dialog-title>{{ data.title }}</h1>\r\n</div>\r\n<hr/>\r\n<div mat-dialog-content>\r\n  <p class=\"dialog-message\">{{ data.message }}</p>\r\n</div>\r\n<div mat-dialog-actions>\r\n  <button class=\"btn btn-cancel\" matTooltip=\"Cancel\" (click)=\"cancel()\">{{ data.cancelText }}</button>\r\n  <button class=\"btn btn-confirm\" matTooltip=\"Confirm\" (click)=\"confirm()\">{{ data.confirmText }}</button>\r\n</div>\r\n",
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY29uZmlybWF0aW9uLWRpYWxvZy5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvY29uZmlybWF0aW9uLWRpYWxvZy9jb25maXJtYXRpb24tZGlhbG9nLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBMkIsU0FBUyxFQUFFLFlBQVksRUFBRSxNQUFNLEVBQVUsTUFBTSxlQUFlLENBQUM7QUFDakcsT0FBTyxFQUFFLGVBQWUsRUFBRSxZQUFZLEVBQUUsTUFBTSxtQkFBbUIsQ0FBQzs7OztBQUNsRSxnQ0FLQzs7O0lBSkMsZ0NBQW1COztJQUNuQixpQ0FBb0I7O0lBQ3BCLDZCQUFnQjs7SUFDaEIsMkJBQWE7O0FBR2Y7SUFPRSxxQ0FBNEMsSUFBZ0IsRUFBVSxXQUFzRDtRQUFoRixTQUFJLEdBQUosSUFBSSxDQUFZO1FBQVUsZ0JBQVcsR0FBWCxXQUFXLENBQTJDO0lBRTNILENBQUM7Ozs7SUFDSyw0Q0FBTTs7O0lBQWI7UUFDRSxJQUFJLENBQUMsS0FBSyxDQUFDLEtBQUssQ0FBQyxDQUFDO0lBQ3BCLENBQUM7Ozs7O0lBQ00sMkNBQUs7Ozs7SUFBWixVQUFhLEtBQUs7UUFDaEIsSUFBSSxDQUFDLFdBQVcsQ0FBQyxLQUFLLENBQUMsS0FBSyxDQUFDLENBQUM7SUFDaEMsQ0FBQzs7OztJQUNNLDZDQUFPOzs7SUFBZDtRQUNFLElBQUksQ0FBQyxLQUFLLENBQUMsSUFBSSxDQUFDLENBQUM7SUFDbkIsQ0FBQzs7OztJQUVNLDJDQUFLOzs7SUFEWjtRQUVFLElBQUksQ0FBQyxLQUFLLENBQUMsS0FBSyxDQUFDLENBQUM7SUFDcEIsQ0FBQzs7Z0JBdEJGLFNBQVMsU0FBQztvQkFDVCxRQUFRLEVBQUUseUNBQXlDO29CQUNuRCxpZEFBbUQ7O2lCQUVwRDs7OztnREFHYyxNQUFNLFNBQUMsZUFBZTtnQkFmWCxZQUFZOzs7d0JBMkJuQyxZQUFZLFNBQUMsYUFBYTs7SUFJN0Isa0NBQUM7Q0FBQSxBQXZCRCxJQXVCQztTQWxCWSwyQkFBMkI7OztJQUUxQiwyQ0FBZ0Q7Ozs7O0lBQUUsa0RBQThEIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ2hhbmdlRGV0ZWN0aW9uU3RyYXRlZ3ksIENvbXBvbmVudCwgSG9zdExpc3RlbmVyLCBJbmplY3QsIE91dHB1dCB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBNQVRfRElBTE9HX0RBVEEsIE1hdERpYWxvZ1JlZiB9IGZyb20gXCJAYW5ndWxhci9tYXRlcmlhbFwiO1xyXG5leHBvcnQgaW50ZXJmYWNlIERpYWxvZ0RhdGEge1xyXG4gIGNhbmNlbFRleHQ6IHN0cmluZyxcclxuICBjb25maXJtVGV4dDogc3RyaW5nLFxyXG4gIG1lc3NhZ2U6IHN0cmluZyxcclxuICB0aXRsZTogc3RyaW5nXHJcbn1cclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnYXNzdXJlY2xhaW1zLWNvbW1vbi1jb25maXJtYXRpb24tZGlhbG9nJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vY29uZmlybWF0aW9uLWRpYWxvZy5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vY29uZmlybWF0aW9uLWRpYWxvZy5jb21wb25lbnQuc2NzcyddXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBDb25maXJtYXRpb25EaWFsb2dDb21wb25lbnQge1xyXG5cclxuICBjb25zdHJ1Y3RvcihASW5qZWN0KE1BVF9ESUFMT0dfREFUQSkgcHVibGljIGRhdGE6IERpYWxvZ0RhdGEsIHByaXZhdGUgbWREaWFsb2dSZWY6IE1hdERpYWxvZ1JlZjxDb25maXJtYXRpb25EaWFsb2dDb21wb25lbnQ+KSB7XHJcblxyXG4gICB9XHJcbiAgcHVibGljIGNhbmNlbCgpIHtcclxuICAgIHRoaXMuY2xvc2UoZmFsc2UpO1xyXG4gIH1cclxuICBwdWJsaWMgY2xvc2UodmFsdWUpIHtcclxuICAgIHRoaXMubWREaWFsb2dSZWYuY2xvc2UodmFsdWUpO1xyXG4gIH1cclxuICBwdWJsaWMgY29uZmlybSgpIHtcclxuICAgIHRoaXMuY2xvc2UodHJ1ZSk7XHJcbiAgfVxyXG4gIEBIb3N0TGlzdGVuZXIoXCJrZXlkb3duLmVzY1wiKVxyXG4gIHB1YmxpYyBvbkVzYygpIHtcclxuICAgIHRoaXMuY2xvc2UoZmFsc2UpO1xyXG4gIH1cclxufVxyXG4iXX0=