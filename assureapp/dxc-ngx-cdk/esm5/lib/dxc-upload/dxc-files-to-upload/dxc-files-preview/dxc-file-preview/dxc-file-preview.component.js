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
                    styles: [":host{padding:25px 60px 25px 40px;display:flex;justify-content:space-between;border-bottom:1px solid var(--lightGrey,#d9d9d9)}:host .removeIcon{display:none}:host:hover{background-color:var(--darkWhite,#eee)}:host:hover .removeIcon{display:flex;align-items:center;cursor:pointer}:host .info{display:flex;width:90%}:host .info .previewImage{width:70px;height:52px;display:flex;justify-content:center;margin-right:30px;-o-object-fit:contain;object-fit:contain}:host .info .labels{width:85%;display:flex;flex-direction:column;justify-content:space-between}:host .info .labels label{text-overflow:ellipsis;overflow:hidden;white-space:nowrap}:host .info .fileFormat{font-size:12px;letter-spacing:1.88px;color:#00000099}"]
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWZpbGUtcHJldmlldy5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtdXBsb2FkL2R4Yy1maWxlcy10by11cGxvYWQvZHhjLWZpbGVzLXByZXZpZXcvZHhjLWZpbGUtcHJldmlldy9keGMtZmlsZS1wcmV2aWV3LmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUEyQixNQUFNLGVBQWUsQ0FBQztBQUNsRjtJQUFBO1FBUUUsZUFBVSxHQUFHLFNBQVMsQ0FBQztJQWV6QixDQUFDOzs7O0lBYlEsMENBQVE7OztJQUFmO1FBQ0UsSUFBSSxJQUFJLENBQUMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxRQUFRLENBQUMsT0FBTyxDQUFDLEVBQUU7WUFDdEMsSUFBSSxDQUFDLFVBQVUsR0FBRSxPQUFPLENBQUM7U0FDMUI7YUFBTSxJQUFJLElBQUksQ0FBQyxJQUFJLENBQUMsTUFBTSxDQUFDLFFBQVEsQ0FBQyxPQUFPLENBQUMsRUFBRTtZQUM3QyxJQUFJLENBQUMsVUFBVSxHQUFHLE9BQU8sQ0FBQztTQUMzQjthQUFNLElBQUksSUFBSSxDQUFDLElBQUksQ0FBQyxNQUFNLENBQUMsUUFBUSxDQUFDLE9BQU8sQ0FBQyxFQUFFO1lBQzdDLElBQUksQ0FBQyxVQUFVLEdBQUcsT0FBTyxDQUFDO1NBQzNCO0lBQ0gsQ0FBQzs7OztJQUVNLGdEQUFjOzs7SUFBckI7UUFDRSxJQUFJLENBQUMsSUFBSSxDQUFDLFVBQVUsRUFBRSxDQUFDO0lBQ3pCLENBQUM7O2dCQXRCRixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLGtCQUFrQjtvQkFDNUIsODVFQUFnRDs7aUJBRWpEOzs7dUJBR0UsS0FBSzs7SUFnQlIsOEJBQUM7Q0FBQSxBQXZCRCxJQXVCQztTQWxCWSx1QkFBdUI7OztJQUVsQyx1Q0FBYzs7SUFDZCw2Q0FBdUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIE91dHB1dCwgSW5wdXQsIE9uQ2hhbmdlcywgRXZlbnRFbWl0dGVyIH0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLWZpbGUtcHJldmlld1wiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLWZpbGUtcHJldmlldy5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW1wiLi9keGMtZmlsZS1wcmV2aWV3LmNvbXBvbmVudC5zY3NzXCJdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNGaWxlUHJldmlld0NvbXBvbmVudCB7XHJcblxyXG4gIEBJbnB1dCgpIGZpbGU7XHJcbiAgZmlsZUZvcm1hdCA9IFwiZGVmYXVsdFwiO1xyXG5cclxuICBwdWJsaWMgbmdPbkluaXQoKSB7XHJcbiAgICBpZiAodGhpcy5maWxlLmZvcm1hdC5pbmNsdWRlcyhcImltYWdlXCIpKSB7XHJcbiAgICAgIHRoaXMuZmlsZUZvcm1hdCA9XCJpbWFnZVwiO1xyXG4gICAgfSBlbHNlIGlmICh0aGlzLmZpbGUuZm9ybWF0LmluY2x1ZGVzKFwidmlkZW9cIikpIHtcclxuICAgICAgdGhpcy5maWxlRm9ybWF0ID0gXCJ2aWRlb1wiO1xyXG4gICAgfSBlbHNlIGlmICh0aGlzLmZpbGUuZm9ybWF0LmluY2x1ZGVzKFwiYXVkaW9cIikpIHtcclxuICAgICAgdGhpcy5maWxlRm9ybWF0ID0gXCJhdWRpb1wiO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uQ2xvc2VIYW5kbGVyKCk6IHZvaWQge1xyXG4gICAgdGhpcy5maWxlLnJlbW92ZUZpbGUoKTtcclxuICB9XHJcbn1cclxuIl19