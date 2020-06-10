/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-upload/dxc-files-to-upload/dxc-upload-buttons/dxc-upload-buttons.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Output, EventEmitter } from "@angular/core";
var DxcUploadButtonsComponent = /** @class */ (function () {
    function DxcUploadButtonsComponent() {
        this.onAddFile = new EventEmitter();
        this.upload = new EventEmitter();
        this.showOverlay = new EventEmitter();
        this.margins = { right: "medium" };
    }
    /**
     * @return {?}
     */
    DxcUploadButtonsComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () { };
    /**
     * @return {?}
     */
    DxcUploadButtonsComponent.prototype.ngOnChanges = /**
     * @return {?}
     */
    function () { };
    /**
     * @param {?} event
     * @return {?}
     */
    DxcUploadButtonsComponent.prototype.onFileInput = /**
     * @param {?} event
     * @return {?}
     */
    function (event) {
        this.onAddFile.emit(event.target.files);
    };
    /**
     * @return {?}
     */
    DxcUploadButtonsComponent.prototype.onUploadHandler = /**
     * @return {?}
     */
    function () {
        this.upload.emit("upload");
    };
    /**
     * @param {?} event
     * @return {?}
     */
    DxcUploadButtonsComponent.prototype.dragEnter = /**
     * @param {?} event
     * @return {?}
     */
    function (event) {
        event.preventDefault();
        event.stopPropagation();
        this.showOverlay.emit(true);
    };
    DxcUploadButtonsComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-upload-buttons",
                    template: "<div class=\"uploadButtons\" (dragenter)=\"dragEnter($event)\">\r\n  <div class=\"dragAndDropLabel\">\r\n      <svg\r\n      xmlns=\"http://www.w3.org/2000/svg\"\r\n      width=\"24\"\r\n      height=\"24\"\r\n      viewBox=\"0 0 24 24\"\r\n      fill=#666666\r\n    >\r\n      <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n      <path\r\n        d=\"M3 13h2v-2H3v2zm0 4h2v-2H3v2zm2 4v-2H3c0 1.1.89 2 2 2zM3 9h2V7H3v2zm12 12h2v-2h-2v2zm4-18H9c-1.11 0-2 .9-2 2v10c0 1.1.89 2 2 2h10c1.1 0 2-.9 2-2V5c0-1.1-.9-2-2-2zm0 12H9V5h10v10zm-8 6h2v-2h-2v2zm-4 0h2v-2H7v2z\"\r\n      />\r\n    </svg>\r\n    <label class=\"dragAreaLabel\">Drag and drop</label>\r\n  </div>\r\n  <dxc-button\r\n    (onClick)=\"fileInput.click()\"\r\n    mode=\"flat\"\r\n    label=\"Choose File\"\r\n  ></dxc-button>\r\n  <input\r\n    #fileInput\r\n    type=\"file\"\r\n    multiple=\"true\"\r\n    (change)=\"onFileInput($event)\"\r\n    style=\"display:none;\"\r\n  />\r\n  <dxc-button\r\n    (onClick)=\"onUploadHandler()\"\r\n    mode=\"rise\"\r\n    label=\"Upload\"\r\n    [margin]=\"margins\"\r\n    iconSrc=\"../../../assets/cloud_upload-24px.svg\"\r\n  ></dxc-button>\r\n</div>\r\n",
                    styles: [":host{display:block}:host .dragAndDropLabel{display:-webkit-box;display:flex;-webkit-box-align:center;align-items:center;margin-right:50px}:host .dragAndDropLabel .dragAreaLabel{margin-left:5px;font-size:12px;font-style:italic;color:var(--darkGrey)}:host .uploadButtons{display:-webkit-box;display:flex;-webkit-box-align:center;align-items:center;-webkit-box-pack:end;justify-content:flex-end}"]
                }] }
    ];
    DxcUploadButtonsComponent.propDecorators = {
        onAddFile: [{ type: Output }],
        upload: [{ type: Output }],
        showOverlay: [{ type: Output }]
    };
    return DxcUploadButtonsComponent;
}());
export { DxcUploadButtonsComponent };
if (false) {
    /** @type {?} */
    DxcUploadButtonsComponent.prototype.onAddFile;
    /** @type {?} */
    DxcUploadButtonsComponent.prototype.upload;
    /** @type {?} */
    DxcUploadButtonsComponent.prototype.showOverlay;
    /** @type {?} */
    DxcUploadButtonsComponent.prototype.margins;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXVwbG9hZC1idXR0b25zLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL0BkaWFhcy9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtdXBsb2FkL2R4Yy1maWxlcy10by11cGxvYWQvZHhjLXVwbG9hZC1idXR0b25zL2R4Yy11cGxvYWQtYnV0dG9ucy5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFFLE1BQU0sRUFBYSxZQUFZLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFFM0U7SUFBQTtRQU1ZLGNBQVMsR0FBRyxJQUFJLFlBQVksRUFBTyxDQUFDO1FBQ3BDLFdBQU0sR0FBRyxJQUFJLFlBQVksRUFBTyxDQUFDO1FBQ2pDLGdCQUFXLEdBQUcsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQU1oRCxZQUFPLEdBQUcsRUFBQyxLQUFLLEVBQUUsUUFBUSxFQUFDLENBQUE7SUFlN0IsQ0FBQzs7OztJQW5CUSw0Q0FBUTs7O0lBQWYsY0FBbUIsQ0FBQzs7OztJQUViLCtDQUFXOzs7SUFBbEIsY0FBNEIsQ0FBQzs7Ozs7SUFJN0IsK0NBQVc7Ozs7SUFBWCxVQUFZLEtBQUs7UUFDZixJQUFJLENBQUMsU0FBUyxDQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsTUFBTSxDQUFDLEtBQUssQ0FBQyxDQUFDO0lBQzFDLENBQUM7Ozs7SUFFRCxtREFBZTs7O0lBQWY7UUFDRSxJQUFJLENBQUMsTUFBTSxDQUFDLElBQUksQ0FBQyxRQUFRLENBQUMsQ0FBQztJQUM3QixDQUFDOzs7OztJQUVELDZDQUFTOzs7O0lBQVQsVUFBVSxLQUFLO1FBQ2IsS0FBSyxDQUFDLGNBQWMsRUFBRSxDQUFDO1FBQ3ZCLEtBQUssQ0FBQyxlQUFlLEVBQUUsQ0FBQztRQUN4QixJQUFJLENBQUMsV0FBVyxDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsQ0FBQztJQUM5QixDQUFDOztnQkE1QkYsU0FBUyxTQUFDO29CQUNULFFBQVEsRUFBRSxvQkFBb0I7b0JBQzlCLHFwQ0FBa0Q7O2lCQUVuRDs7OzRCQUVFLE1BQU07eUJBQ04sTUFBTTs4QkFDTixNQUFNOztJQXFCVCxnQ0FBQztDQUFBLEFBN0JELElBNkJDO1NBeEJZLHlCQUF5Qjs7O0lBQ3BDLDhDQUE4Qzs7SUFDOUMsMkNBQTJDOztJQUMzQyxnREFBZ0Q7O0lBTWhELDRDQUEyQiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbXBvbmVudCwgT3V0cHV0LCBPbkNoYW5nZXMsIEV2ZW50RW1pdHRlciB9IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtdXBsb2FkLWJ1dHRvbnNcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy11cGxvYWQtYnV0dG9ucy5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW1wiLi9keGMtdXBsb2FkLWJ1dHRvbnMuY29tcG9uZW50LnNjc3NcIl1cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y1VwbG9hZEJ1dHRvbnNDb21wb25lbnQgaW1wbGVtZW50cyBPbkNoYW5nZXMge1xyXG4gIEBPdXRwdXQoKSBvbkFkZEZpbGUgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgdXBsb2FkID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIHNob3dPdmVybGF5ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcblxyXG4gIHB1YmxpYyBuZ09uSW5pdCgpIHt9XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcygpOiB2b2lkIHt9XHJcblxyXG4gIG1hcmdpbnMgPSB7cmlnaHQ6IFwibWVkaXVtXCJ9XHJcblxyXG4gIG9uRmlsZUlucHV0KGV2ZW50KSB7XHJcbiAgICB0aGlzLm9uQWRkRmlsZS5lbWl0KGV2ZW50LnRhcmdldC5maWxlcyk7XHJcbiAgfVxyXG5cclxuICBvblVwbG9hZEhhbmRsZXIoKSB7XHJcbiAgICB0aGlzLnVwbG9hZC5lbWl0KFwidXBsb2FkXCIpO1xyXG4gIH1cclxuXHJcbiAgZHJhZ0VudGVyKGV2ZW50KSB7XHJcbiAgICBldmVudC5wcmV2ZW50RGVmYXVsdCgpO1xyXG4gICAgZXZlbnQuc3RvcFByb3BhZ2F0aW9uKCk7XHJcbiAgICB0aGlzLnNob3dPdmVybGF5LmVtaXQodHJ1ZSk7XHJcbiAgfVxyXG59XHJcbiJdfQ==