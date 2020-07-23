/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-upload/dxc-files-to-upload/dxc-files-preview/dxc-files-preview.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Output, EventEmitter, Input } from "@angular/core";
var DxcFilesPreviewComponent = /** @class */ (function () {
    function DxcFilesPreviewComponent() {
        this.showOverlay = new EventEmitter();
    }
    /**
     * @return {?}
     */
    DxcFilesPreviewComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () { };
    /**
     * @param {?} event
     * @return {?}
     */
    DxcFilesPreviewComponent.prototype.dragEnter = /**
     * @param {?} event
     * @return {?}
     */
    function (event) {
        event.preventDefault();
        event.stopPropagation();
        this.showOverlay.emit(true);
    };
    DxcFilesPreviewComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-files-preview",
                    template: "<div class=\"previewContainer\" (dragenter)=\"dragEnter($event)\">\r\n  <div *ngFor=\"let file of filesList\">\r\n    <dxc-file-preview\r\n      [file]=\"file\"\r\n    ></dxc-file-preview>\r\n  </div>\r\n</div>\r\n",
                    styles: [":host{display:block;width:inherit;height:calc(400px - 73px)}:host ::-webkit-scrollbar{width:3px}:host ::-webkit-scrollbar-track{background-color:var(--lightGrey,#d9d9d9);border-radius:3px}:host ::-webkit-scrollbar-thumb{background-color:var(--darkGrey,#666);border-radius:3px}:host .previewContainer{overflow-y:auto;display:block;padding:20px;height:287px}"]
                }] }
    ];
    DxcFilesPreviewComponent.propDecorators = {
        showOverlay: [{ type: Output }],
        filesList: [{ type: Input }]
    };
    return DxcFilesPreviewComponent;
}());
export { DxcFilesPreviewComponent };
if (false) {
    /** @type {?} */
    DxcFilesPreviewComponent.prototype.showOverlay;
    /** @type {?} */
    DxcFilesPreviewComponent.prototype.filesList;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWZpbGVzLXByZXZpZXcuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vQGRpYWFzL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy11cGxvYWQvZHhjLWZpbGVzLXRvLXVwbG9hZC9keGMtZmlsZXMtcHJldmlldy9keGMtZmlsZXMtcHJldmlldy5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUNULE1BQU0sRUFFTixZQUFZLEVBQ1osS0FBSyxFQUNOLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCO0lBQUE7UUFNWSxnQkFBVyxHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7SUFXbEQsQ0FBQzs7OztJQVJRLDJDQUFROzs7SUFBZixjQUFtQixDQUFDOzs7OztJQUVwQiw0Q0FBUzs7OztJQUFULFVBQVUsS0FBSztRQUNiLEtBQUssQ0FBQyxjQUFjLEVBQUUsQ0FBQztRQUN2QixLQUFLLENBQUMsZUFBZSxFQUFFLENBQUM7UUFDeEIsSUFBSSxDQUFDLFdBQVcsQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLENBQUM7SUFDOUIsQ0FBQzs7Z0JBZkYsU0FBUyxTQUFDO29CQUNULFFBQVEsRUFBRSxtQkFBbUI7b0JBQzdCLGtPQUFpRDs7aUJBRWxEOzs7OEJBRUUsTUFBTTs0QkFDTixLQUFLOztJQVVSLCtCQUFDO0NBQUEsQUFqQkQsSUFpQkM7U0FaWSx3QkFBd0I7OztJQUNuQywrQ0FBZ0Q7O0lBQ2hELDZDQUFtQiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIE91dHB1dCxcclxuICBPbkNoYW5nZXMsXHJcbiAgRXZlbnRFbWl0dGVyLFxyXG4gIElucHV0XHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLWZpbGVzLXByZXZpZXdcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy1maWxlcy1wcmV2aWV3LmNvbXBvbmVudC5odG1sXCIsXHJcbiAgc3R5bGVVcmxzOiBbXCIuL2R4Yy1maWxlcy1wcmV2aWV3LmNvbXBvbmVudC5zY3NzXCJdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNGaWxlc1ByZXZpZXdDb21wb25lbnQge1xyXG4gIEBPdXRwdXQoKSBzaG93T3ZlcmxheSA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBJbnB1dCgpIGZpbGVzTGlzdDtcclxuXHJcbiAgcHVibGljIG5nT25Jbml0KCkge31cclxuXHJcbiAgZHJhZ0VudGVyKGV2ZW50KSB7XHJcbiAgICBldmVudC5wcmV2ZW50RGVmYXVsdCgpO1xyXG4gICAgZXZlbnQuc3RvcFByb3BhZ2F0aW9uKCk7XHJcbiAgICB0aGlzLnNob3dPdmVybGF5LmVtaXQodHJ1ZSk7XHJcbiAgfVxyXG4gIFxyXG59XHJcbiJdfQ==