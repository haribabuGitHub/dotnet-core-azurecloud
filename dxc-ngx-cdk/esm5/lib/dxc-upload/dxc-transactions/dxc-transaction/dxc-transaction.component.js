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
                    styles: [":host{display:-webkit-box;display:flex;-webkit-box-align:center;align-items:center;margin-bottom:16px;height:30px;max-width:95%}:host label{font-family:\"Open Sans\",sans-serif;letter-spacing:.49px;font-size:16px}:host .fileStatus{margin-left:16px;display:-webkit-box;display:flex;-webkit-box-align:center;align-items:center}:host .previewIcon{margin-right:16px;fill:#c9c9c9}:host .errorIcon svg{fill:var(--darkRed)}:host .fileName{text-overflow:ellipsis;max-width:75%;overflow:hidden;white-space:nowrap}:host .fileName:hover{cursor:pointer}:host .fileName.errorLabel{color:var(--darkRed)}"]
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRyYW5zYWN0aW9uLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL0BkaWFhcy9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtdXBsb2FkL2R4Yy10cmFuc2FjdGlvbnMvZHhjLXRyYW5zYWN0aW9uL2R4Yy10cmFuc2FjdGlvbi5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFtQyxLQUFLLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDbEY7SUFBQTtRQVFFLGVBQVUsR0FBRyxTQUFTLENBQUM7SUFjekIsQ0FBQzs7OztJQVpRLDBDQUFROzs7SUFBZjtRQUNFLElBQUksSUFBSSxDQUFDLElBQUksQ0FBQyxNQUFNLENBQUMsUUFBUSxDQUFDLE9BQU8sQ0FBQyxFQUFFO1lBQ3RDLElBQUksQ0FBQyxVQUFVLEdBQUUsT0FBTyxDQUFDO1NBQzFCO2FBQU0sSUFBSSxJQUFJLENBQUMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxRQUFRLENBQUMsT0FBTyxDQUFDLEVBQUU7WUFDN0MsSUFBSSxDQUFDLFVBQVUsR0FBRyxPQUFPLENBQUM7U0FDM0I7YUFBTSxJQUFJLElBQUksQ0FBQyxJQUFJLENBQUMsTUFBTSxDQUFDLFFBQVEsQ0FBQyxPQUFPLENBQUMsRUFBRTtZQUM3QyxJQUFJLENBQUMsVUFBVSxHQUFHLE9BQU8sQ0FBQztTQUMzQjtJQUNILENBQUM7Ozs7SUFFTSw2Q0FBVzs7O0lBQWxCLGNBQTRCLENBQUM7O2dCQXBCOUIsU0FBUyxTQUFDO29CQUNULFFBQVEsRUFBRSxpQkFBaUI7b0JBQzNCLG1zRkFBK0M7O2lCQUVoRDs7O3VCQUdFLEtBQUs7O0lBZVIsOEJBQUM7Q0FBQSxBQXRCRCxJQXNCQztTQWpCWSx1QkFBdUI7OztJQUVsQyx1Q0FBYzs7SUFDZCw2Q0FBdUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIE91dHB1dCwgT25DaGFuZ2VzLCBFdmVudEVtaXR0ZXIsIElucHV0IH0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLXRyYW5zYWN0aW9uXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtdHJhbnNhY3Rpb24uY29tcG9uZW50Lmh0bWxcIixcclxuICBzdHlsZVVybHM6IFtcIi4vZHhjLXRyYW5zYWN0aW9uLmNvbXBvbmVudC5zY3NzXCJdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNUcmFuc2FjdGlvbkNvbXBvbmVudCBpbXBsZW1lbnRzIE9uQ2hhbmdlcyB7XHJcblxyXG4gIEBJbnB1dCgpIGZpbGU7XHJcbiAgZmlsZUZvcm1hdCA9IFwiZGVmYXVsdFwiO1xyXG4gIFxyXG4gIHB1YmxpYyBuZ09uSW5pdCgpIHtcclxuICAgIGlmICh0aGlzLmZpbGUuZm9ybWF0LmluY2x1ZGVzKFwiaW1hZ2VcIikpIHtcclxuICAgICAgdGhpcy5maWxlRm9ybWF0ID1cImltYWdlXCI7XHJcbiAgICB9IGVsc2UgaWYgKHRoaXMuZmlsZS5mb3JtYXQuaW5jbHVkZXMoXCJ2aWRlb1wiKSkge1xyXG4gICAgICB0aGlzLmZpbGVGb3JtYXQgPSBcInZpZGVvXCI7XHJcbiAgICB9IGVsc2UgaWYgKHRoaXMuZmlsZS5mb3JtYXQuaW5jbHVkZXMoXCJhdWRpb1wiKSkge1xyXG4gICAgICB0aGlzLmZpbGVGb3JtYXQgPSBcImF1ZGlvXCI7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoKTogdm9pZCB7fVxyXG5cclxufVxyXG4iXX0=