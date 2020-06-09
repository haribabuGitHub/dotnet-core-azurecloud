/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-upload/dxc-files-to-upload/dxc-files-preview/dxc-file-preview/dxc-file-preview.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input } from "@angular/core";
var DxcFilePreviewComponent = /** @class */ (function () {
    function DxcFilePreviewComponent() {
        this.fileFormat = "default";
    }
    /**
     * @return {?}
     */
    DxcFilePreviewComponent.prototype.ngOnInit = /**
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
    DxcFilePreviewComponent.prototype.onCloseHandler = /**
     * @return {?}
     */
    function () {
        this.file.removeFile();
    };
    DxcFilePreviewComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-file-preview",
                    template: "<div class=\"info\">\r\n  <div class=\"previewImage\" *ngIf=\"!file.image\">\r\n    <svg\r\n      xmlns=\"http://www.w3.org/2000/svg\"\r\n      width=\"52\"\r\n      height=\"52\"\r\n      viewBox=\"0 0 24 24\"\r\n      *ngIf=\"fileFormat == 'default'\"\r\n    >\r\n      <path fill=\"none\" d=\"M0 0h24v24H0V0z\" />\r\n      <path\r\n        d=\"M14 2H6c-1.1 0-1.99.9-1.99 2L4 20c0 1.1.89 2 1.99 2H18c1.1 0 2-.9 2-2V8l-6-6zM6 20V4h7v5h5v11H6z\"\r\n      />\r\n    </svg>\r\n    <svg\r\n      xmlns=\"http://www.w3.org/2000/svg\"\r\n      width=\"52\"\r\n      height=\"52\"\r\n      viewBox=\"0 0 24 24\"\r\n      *ngIf=\"fileFormat == 'image'\"\r\n    >\r\n      <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n      <path\r\n        d=\"M21 19V5c0-1.1-.9-2-2-2H5c-1.1 0-2 .9-2 2v14c0 1.1.9 2 2 2h14c1.1 0 2-.9 2-2zM8.5 13.5l2.5 3.01L14.5 12l4.5 6H5l3.5-4.5z\"\r\n      />\r\n    </svg>\r\n    <svg\r\n      xmlns=\"http://www.w3.org/2000/svg\"\r\n      width=\"52\"\r\n      height=\"52\"\r\n      viewBox=\"0 0 24 24\"\r\n      *ngIf=\"fileFormat == 'video'\"\r\n    >\r\n      <path\r\n        d=\"M18 4l2 4h-3l-2-4h-2l2 4h-3l-2-4H8l2 4H7L5 4H4c-1.1 0-1.99.9-1.99 2L2 18c0 1.1.9 2 2 2h16c1.1 0 2-.9 2-2V4h-4z\"\r\n      />\r\n      <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n    </svg>\r\n    <svg\r\n      xmlns=\"http://www.w3.org/2000/svg\"\r\n      width=\"52\"\r\n      height=\"52\"\r\n      viewBox=\"0 0 24 24\"\r\n      *ngIf=\"fileFormat == 'audio'\"\r\n    >\r\n      <path fill=\"none\" d=\"M0 0h24v24H0V0z\" />\r\n      <path\r\n        d=\"M21 3H3c-1.1 0-2 .9-2 2v14c0 1.1.9 2 2 2h18c1.1 0 2-.9 2-2V5c0-1.1-.9-2-2-2zm0 16H3V5h18v14zM8 15c0-1.66 1.34-3 3-3 .35 0 .69.07 1 .18V6h5v2h-3v7.03c-.02 1.64-1.35 2.97-3 2.97-1.66 0-3-1.34-3-3z\"\r\n      />\r\n    </svg>\r\n  </div>\r\n  <img class=\"previewImage\" *ngIf=\"file.image\" [src]=\"file.image\" />\r\n  <div class=\"labels\">\r\n    <label class=\"fileName\">{{ file.name }}</label>\r\n    <label class=\"fileFormat\">{{ file.format }}</label>\r\n  </div>\r\n</div>\r\n\r\n<div class=\"removeIcon\" (click)=\"onCloseHandler()\">\r\n  <svg\r\n    xmlns=\"http://www.w3.org/2000/svg\"\r\n    width=\"41\"\r\n    height=\"41\"\r\n    viewBox=\"0 0 24 24\"\r\n  >\r\n    <path\r\n      d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\"\r\n    />\r\n    <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n  </svg>\r\n</div>\r\n",
                    styles: [":host{padding:25px 60px 25px 40px;display:-webkit-box;display:flex;-webkit-box-pack:justify;justify-content:space-between;border-bottom:1px solid var(--lightGrey)}:host .removeIcon{display:none}:host:hover{background-color:var(--darkWhite)}:host:hover .removeIcon{display:-webkit-box;display:flex;-webkit-box-align:center;align-items:center;cursor:pointer}:host .info{display:-webkit-box;display:flex;width:90%}:host .info .previewImage{width:70px;height:52px;display:-webkit-box;display:flex;-webkit-box-pack:center;justify-content:center;margin-right:30px;-o-object-fit:contain;object-fit:contain}:host .info .labels{width:85%;display:-webkit-box;display:flex;-webkit-box-orient:vertical;-webkit-box-direction:normal;flex-direction:column;-webkit-box-pack:justify;justify-content:space-between}:host .info .labels label{text-overflow:ellipsis;overflow:hidden;white-space:nowrap}:host .info .fileFormat{font-size:12px;letter-spacing:1.88px;color:#00000099}"]
                }] }
    ];
    DxcFilePreviewComponent.propDecorators = {
        file: [{ type: Input }]
    };
    return DxcFilePreviewComponent;
}());
export { DxcFilePreviewComponent };
if (false) {
    /** @type {?} */
    DxcFilePreviewComponent.prototype.file;
    /** @type {?} */
    DxcFilePreviewComponent.prototype.fileFormat;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWZpbGUtcHJldmlldy5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXVwbG9hZC9keGMtZmlsZXMtdG8tdXBsb2FkL2R4Yy1maWxlcy1wcmV2aWV3L2R4Yy1maWxlLXByZXZpZXcvZHhjLWZpbGUtcHJldmlldy5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBMkIsTUFBTSxlQUFlLENBQUM7QUFDbEY7SUFBQTtRQVFFLGVBQVUsR0FBRyxTQUFTLENBQUM7SUFlekIsQ0FBQzs7OztJQWJRLDBDQUFROzs7SUFBZjtRQUNFLElBQUksSUFBSSxDQUFDLElBQUksQ0FBQyxNQUFNLENBQUMsUUFBUSxDQUFDLE9BQU8sQ0FBQyxFQUFFO1lBQ3RDLElBQUksQ0FBQyxVQUFVLEdBQUUsT0FBTyxDQUFDO1NBQzFCO2FBQU0sSUFBSSxJQUFJLENBQUMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxRQUFRLENBQUMsT0FBTyxDQUFDLEVBQUU7WUFDN0MsSUFBSSxDQUFDLFVBQVUsR0FBRyxPQUFPLENBQUM7U0FDM0I7YUFBTSxJQUFJLElBQUksQ0FBQyxJQUFJLENBQUMsTUFBTSxDQUFDLFFBQVEsQ0FBQyxPQUFPLENBQUMsRUFBRTtZQUM3QyxJQUFJLENBQUMsVUFBVSxHQUFHLE9BQU8sQ0FBQztTQUMzQjtJQUNILENBQUM7Ozs7SUFFTSxnREFBYzs7O0lBQXJCO1FBQ0UsSUFBSSxDQUFDLElBQUksQ0FBQyxVQUFVLEVBQUUsQ0FBQztJQUN6QixDQUFDOztnQkF0QkYsU0FBUyxTQUFDO29CQUNULFFBQVEsRUFBRSxrQkFBa0I7b0JBQzVCLDg1RUFBZ0Q7O2lCQUVqRDs7O3VCQUdFLEtBQUs7O0lBZ0JSLDhCQUFDO0NBQUEsQUF2QkQsSUF1QkM7U0FsQlksdUJBQXVCOzs7SUFFbEMsdUNBQWM7O0lBQ2QsNkNBQXVCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29tcG9uZW50LCBPdXRwdXQsIElucHV0LCBPbkNoYW5nZXMsIEV2ZW50RW1pdHRlciB9IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1maWxlLXByZXZpZXdcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy1maWxlLXByZXZpZXcuY29tcG9uZW50Lmh0bWxcIixcclxuICBzdHlsZVVybHM6IFtcIi4vZHhjLWZpbGUtcHJldmlldy5jb21wb25lbnQuc2Nzc1wiXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjRmlsZVByZXZpZXdDb21wb25lbnQge1xyXG5cclxuICBASW5wdXQoKSBmaWxlO1xyXG4gIGZpbGVGb3JtYXQgPSBcImRlZmF1bHRcIjtcclxuXHJcbiAgcHVibGljIG5nT25Jbml0KCkge1xyXG4gICAgaWYgKHRoaXMuZmlsZS5mb3JtYXQuaW5jbHVkZXMoXCJpbWFnZVwiKSkge1xyXG4gICAgICB0aGlzLmZpbGVGb3JtYXQgPVwiaW1hZ2VcIjtcclxuICAgIH0gZWxzZSBpZiAodGhpcy5maWxlLmZvcm1hdC5pbmNsdWRlcyhcInZpZGVvXCIpKSB7XHJcbiAgICAgIHRoaXMuZmlsZUZvcm1hdCA9IFwidmlkZW9cIjtcclxuICAgIH0gZWxzZSBpZiAodGhpcy5maWxlLmZvcm1hdC5pbmNsdWRlcyhcImF1ZGlvXCIpKSB7XHJcbiAgICAgIHRoaXMuZmlsZUZvcm1hdCA9IFwiYXVkaW9cIjtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkNsb3NlSGFuZGxlcigpOiB2b2lkIHtcclxuICAgIHRoaXMuZmlsZS5yZW1vdmVGaWxlKCk7XHJcbiAgfVxyXG59XHJcbiJdfQ==