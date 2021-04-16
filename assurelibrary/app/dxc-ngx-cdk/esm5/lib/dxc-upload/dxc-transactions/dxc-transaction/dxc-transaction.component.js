/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-upload/dxc-transactions/dxc-transaction/dxc-transaction.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input } from "@angular/core";
var DxcTransactionComponent = /** @class */ (function () {
    function DxcTransactionComponent() {
        this.fileFormat = "default";
    }
    /**
     * @return {?}
     */
    DxcTransactionComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        if (this.file.format.includes("image")) {
            this.fileFormat = "image";
        }
        else if (this.file.format.includes("video")) {
            this.fileFormat = "video";
        }
        else if (this.file.format.includes("audio")) {
            this.fileFormat = "audio";
        }
    };
    /**
     * @return {?}
     */
    DxcTransactionComponent.prototype.ngOnChanges = /**
     * @return {?}
     */
    function () { };
    DxcTransactionComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-transaction",
                    template: "<div class=\"previewIcon\" [ngClass]=\"{ errorIcon: file.status == 'error' }\">\r\n  <svg\r\n    xmlns=\"http://www.w3.org/2000/svg\"\r\n    width=\"24\"\r\n    height=\"24\"\r\n    viewBox=\"0 0 24 24\"\r\n    *ngIf=\"fileFormat == 'default'\"\r\n  >\r\n    <path\r\n      d=\"M6 2c-1.1 0-1.99.9-1.99 2L4 20c0 1.1.89 2 1.99 2H18c1.1 0 2-.9 2-2V8l-6-6H6zm7 7V3.5L18.5 9H13z\"\r\n    />\r\n    <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n  </svg>\r\n  <svg\r\n    xmlns=\"http://www.w3.org/2000/svg\"\r\n    width=\"24\"\r\n    height=\"24\"\r\n    viewBox=\"0 0 24 24\"\r\n    *ngIf=\"fileFormat == 'image'\"\r\n  >\r\n    <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n    <path\r\n      d=\"M21 19V5c0-1.1-.9-2-2-2H5c-1.1 0-2 .9-2 2v14c0 1.1.9 2 2 2h14c1.1 0 2-.9 2-2zM8.5 13.5l2.5 3.01L14.5 12l4.5 6H5l3.5-4.5z\"\r\n    />\r\n  </svg>\r\n  <svg\r\n    xmlns=\"http://www.w3.org/2000/svg\"\r\n    width=\"24\"\r\n    height=\"24\"\r\n    viewBox=\"0 0 24 24\"\r\n    *ngIf=\"fileFormat == 'video'\"\r\n  >\r\n    <path\r\n      d=\"M18 4l2 4h-3l-2-4h-2l2 4h-3l-2-4H8l2 4H7L5 4H4c-1.1 0-1.99.9-1.99 2L2 18c0 1.1.9 2 2 2h16c1.1 0 2-.9 2-2V4h-4z\"\r\n    />\r\n    <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n  </svg>\r\n  <svg\r\n    xmlns=\"http://www.w3.org/2000/svg\"\r\n    width=\"24\"\r\n    height=\"24\"\r\n    viewBox=\"0 0 24 24\"\r\n    *ngIf=\"fileFormat == 'audio'\"\r\n  >\r\n    <path fill=\"none\" d=\"M0 0h24v24H0V0z\" />\r\n    <path\r\n      d=\"M21 3H3c-1.1 0-2 .9-2 2v14c0 1.1.9 2 2 2h18c1.1 0 2-.9 2-2V5c0-1.1-.9-2-2-2zm0 16H3V5h18v14zM8 15c0-1.66 1.34-3 3-3 .35 0 .69.07 1 .18V6h5v2h-3v7.03c-.02 1.64-1.35 2.97-3 2.97-1.66 0-3-1.34-3-3z\"\r\n    />\r\n  </svg>\r\n</div>\r\n<span [ngClass]=\"{ errorLabel: file.status == 'error' }\" class=\"fileName\">{{\r\n  file.name\r\n}}</span>\r\n<dxc-spinner\r\n  class=\"fileStatus\"\r\n  *ngIf=\"file.status == 'processing'\"\r\n  [mode]=\"'small'\"\r\n></dxc-spinner>\r\n\r\n<div class=\"fileStatus\" *ngIf=\"file.status == 'error'\">\r\n  <svg\r\n    xmlns=\"http://www.w3.org/2000/svg\"\r\n    width=\"24\"\r\n    height=\"24\"\r\n    viewBox=\"0 0 24 24\"\r\n    fill=\"#D0011B\"\r\n  >\r\n    <path\r\n      d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\"\r\n    />\r\n    <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n  </svg>\r\n</div>\r\n\r\n<div class=\"fileStatus\" *ngIf=\"file.status == 'success'\">\r\n  <svg\r\n    xmlns=\"http://www.w3.org/2000/svg\"\r\n    width=\"24\"\r\n    height=\"24\"\r\n    viewBox=\"0 0 24 24\"\r\n    fill=\"#50B50F\"\r\n  >\r\n    <path fill=\"none\" d=\"M0 0h24v24H0z\" />\r\n    <path d=\"M9 16.2L4.8 12l-1.4 1.4L9 19 21 7l-1.4-1.4L9 16.2z\" />\r\n  </svg>\r\n</div>\r\n",
                    styles: [":host{display:flex;align-items:center;margin-bottom:16px;height:30px;max-width:95%}:host label{font-family:\"Open Sans\",sans-serif;letter-spacing:.49px;font-size:16px}:host .fileStatus{margin-left:16px;display:flex;align-items:center}:host .previewIcon{margin-right:16px;fill:#c9c9c9}:host .errorIcon svg{fill:var(--darkRed,#d0011b)}:host .fileName{text-overflow:ellipsis;max-width:75%;overflow:hidden;white-space:nowrap}:host .fileName:hover{cursor:pointer}:host .fileName.errorLabel{color:var(--darkRed,#d0011b)}"]
                }] }
    ];
    DxcTransactionComponent.propDecorators = {
        file: [{ type: Input }]
    };
    return DxcTransactionComponent;
}());
export { DxcTransactionComponent };
if (false) {
    /** @type {?} */
    DxcTransactionComponent.prototype.file;
    /** @type {?} */
    DxcTransactionComponent.prototype.fileFormat;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRyYW5zYWN0aW9uLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy11cGxvYWQvZHhjLXRyYW5zYWN0aW9ucy9keGMtdHJhbnNhY3Rpb24vZHhjLXRyYW5zYWN0aW9uLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQW1DLEtBQUssRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUNsRjtJQUFBO1FBUUUsZUFBVSxHQUFHLFNBQVMsQ0FBQztJQWN6QixDQUFDOzs7O0lBWlEsMENBQVE7OztJQUFmO1FBQ0UsSUFBSSxJQUFJLENBQUMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxRQUFRLENBQUMsT0FBTyxDQUFDLEVBQUU7WUFDdEMsSUFBSSxDQUFDLFVBQVUsR0FBRSxPQUFPLENBQUM7U0FDMUI7YUFBTSxJQUFJLElBQUksQ0FBQyxJQUFJLENBQUMsTUFBTSxDQUFDLFFBQVEsQ0FBQyxPQUFPLENBQUMsRUFBRTtZQUM3QyxJQUFJLENBQUMsVUFBVSxHQUFHLE9BQU8sQ0FBQztTQUMzQjthQUFNLElBQUksSUFBSSxDQUFDLElBQUksQ0FBQyxNQUFNLENBQUMsUUFBUSxDQUFDLE9BQU8sQ0FBQyxFQUFFO1lBQzdDLElBQUksQ0FBQyxVQUFVLEdBQUcsT0FBTyxDQUFDO1NBQzNCO0lBQ0gsQ0FBQzs7OztJQUVNLDZDQUFXOzs7SUFBbEIsY0FBNEIsQ0FBQzs7Z0JBcEI5QixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLGlCQUFpQjtvQkFDM0IsbXNGQUErQzs7aUJBRWhEOzs7dUJBR0UsS0FBSzs7SUFlUiw4QkFBQztDQUFBLEFBdEJELElBc0JDO1NBakJZLHVCQUF1Qjs7O0lBRWxDLHVDQUFjOztJQUNkLDZDQUF1QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbXBvbmVudCwgT3V0cHV0LCBPbkNoYW5nZXMsIEV2ZW50RW1pdHRlciwgSW5wdXQgfSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtdHJhbnNhY3Rpb25cIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy10cmFuc2FjdGlvbi5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW1wiLi9keGMtdHJhbnNhY3Rpb24uY29tcG9uZW50LnNjc3NcIl1cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y1RyYW5zYWN0aW9uQ29tcG9uZW50IGltcGxlbWVudHMgT25DaGFuZ2VzIHtcclxuXHJcbiAgQElucHV0KCkgZmlsZTtcclxuICBmaWxlRm9ybWF0ID0gXCJkZWZhdWx0XCI7XHJcbiAgXHJcbiAgcHVibGljIG5nT25Jbml0KCkge1xyXG4gICAgaWYgKHRoaXMuZmlsZS5mb3JtYXQuaW5jbHVkZXMoXCJpbWFnZVwiKSkge1xyXG4gICAgICB0aGlzLmZpbGVGb3JtYXQgPVwiaW1hZ2VcIjtcclxuICAgIH0gZWxzZSBpZiAodGhpcy5maWxlLmZvcm1hdC5pbmNsdWRlcyhcInZpZGVvXCIpKSB7XHJcbiAgICAgIHRoaXMuZmlsZUZvcm1hdCA9IFwidmlkZW9cIjtcclxuICAgIH0gZWxzZSBpZiAodGhpcy5maWxlLmZvcm1hdC5pbmNsdWRlcyhcImF1ZGlvXCIpKSB7XHJcbiAgICAgIHRoaXMuZmlsZUZvcm1hdCA9IFwiYXVkaW9cIjtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcygpOiB2b2lkIHt9XHJcblxyXG59XHJcbiJdfQ==