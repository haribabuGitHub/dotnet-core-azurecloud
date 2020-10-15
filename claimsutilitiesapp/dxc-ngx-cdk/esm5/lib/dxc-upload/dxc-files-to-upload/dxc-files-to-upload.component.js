/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-upload/dxc-files-to-upload/dxc-files-to-upload.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, Output, EventEmitter, HostBinding } from "@angular/core";
var DxcFilesToUploadComponent = /** @class */ (function () {
    function DxcFilesToUploadComponent() {
        this.onAddFile = new EventEmitter();
        this.upload = new EventEmitter();
        this.summaryVisible = false;
        this.reduced = false;
        this.overlay = false;
    }
    /**
     * @return {?}
     */
    DxcFilesToUploadComponent.prototype.ngOnChanges = /**
     * @return {?}
     */
    function () {
        this.reduced = this.summaryVisible;
    };
    /**
     * @param {?} event
     * @return {?}
     */
    DxcFilesToUploadComponent.prototype.dragOver = /**
     * @param {?} event
     * @return {?}
     */
    function (event) {
        event.preventDefault();
        event.stopPropagation();
    };
    /**
     * @param {?} event
     * @return {?}
     */
    DxcFilesToUploadComponent.prototype.dragLeave = /**
     * @param {?} event
     * @return {?}
     */
    function (event) {
        event.preventDefault();
        event.stopPropagation();
        this.overlay = false;
    };
    /**
     * @param {?} event
     * @return {?}
     */
    DxcFilesToUploadComponent.prototype.addFiles = /**
     * @param {?} event
     * @return {?}
     */
    function (event) {
        this.onAddFile.emit(event);
    };
    /**
     * @param {?} event
     * @return {?}
     */
    DxcFilesToUploadComponent.prototype.drop = /**
     * @param {?} event
     * @return {?}
     */
    function (event) {
        this.onAddFile.emit(event.dataTransfer.files);
        event.preventDefault();
        this.overlay = false;
    };
    /**
     * @return {?}
     */
    DxcFilesToUploadComponent.prototype.showOverlay = /**
     * @return {?}
     */
    function () {
        this.overlay = true;
    };
    /**
     * @return {?}
     */
    DxcFilesToUploadComponent.prototype.handleUploadEvent = /**
     * @return {?}
     */
    function () {
        this.upload.emit("upload");
    };
    DxcFilesToUploadComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-files-to-upload",
                    template: "<div\r\n  *ngIf=\"overlay\"\r\n  class=\"dropOverlay\"\r\n  (drop)=\"drop($event)\"\r\n  (dragleave)=\"dragLeave($event)\"\r\n  (dragover)=\"dragOver($event)\"\r\n></div>\r\n<dxc-files-preview [ngClass]=\"[summaryVisible === true ? 'summaryVisible': '']\" *ngIf=\"filesToUpload\" (showOverlay)=\"showOverlay()\" [filesList]=\"filesToUpload\"></dxc-files-preview>\r\n<dxc-upload-buttons *ngIf=\"filesToUpload\" (showOverlay)=\"showOverlay()\" (onAddFile)=\"addFiles($event)\" (upload)=\"handleUploadEvent()\"></dxc-upload-buttons>\r\n",
                    styles: [":host{display:block;max-width:inherit;width:100%;height:400px}:host.reduced{max-width:65%}:host .dropOverlay{background-color:transparent;width:100%;height:400px;z-index:100;position:fixed}"]
                }] }
    ];
    DxcFilesToUploadComponent.propDecorators = {
        filesToUpload: [{ type: Input }],
        onAddFile: [{ type: Output }],
        upload: [{ type: Output }],
        summaryVisible: [{ type: Input }],
        reduced: [{ type: HostBinding, args: ['class.reduced',] }]
    };
    return DxcFilesToUploadComponent;
}());
export { DxcFilesToUploadComponent };
if (false) {
    /** @type {?} */
    DxcFilesToUploadComponent.prototype.filesToUpload;
    /** @type {?} */
    DxcFilesToUploadComponent.prototype.onAddFile;
    /** @type {?} */
    DxcFilesToUploadComponent.prototype.upload;
    /** @type {?} */
    DxcFilesToUploadComponent.prototype.summaryVisible;
    /** @type {?} */
    DxcFilesToUploadComponent.prototype.reduced;
    /** @type {?} */
    DxcFilesToUploadComponent.prototype.overlay;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWZpbGVzLXRvLXVwbG9hZC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtdXBsb2FkL2R4Yy1maWxlcy10by11cGxvYWQvZHhjLWZpbGVzLXRvLXVwbG9hZC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFFLEtBQUssRUFBRSxNQUFNLEVBQUUsWUFBWSxFQUFFLFdBQVcsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUNwRjtJQUFBO1FBT1ksY0FBUyxHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUFDcEMsV0FBTSxHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUFDbEMsbUJBQWMsR0FBRyxLQUFLLENBQUM7UUFDRixZQUFPLEdBQVksS0FBSyxDQUFDO1FBRXZELFlBQU8sR0FBRyxLQUFLLENBQUM7SUFrQ2xCLENBQUM7Ozs7SUFoQ1EsK0NBQVc7OztJQUFsQjtRQUNFLElBQUksQ0FBQyxPQUFPLEdBQUcsSUFBSSxDQUFDLGNBQWMsQ0FBQztJQUNyQyxDQUFDOzs7OztJQUVELDRDQUFROzs7O0lBQVIsVUFBUyxLQUFLO1FBQ1osS0FBSyxDQUFDLGNBQWMsRUFBRSxDQUFDO1FBQ3ZCLEtBQUssQ0FBQyxlQUFlLEVBQUUsQ0FBQztJQUMxQixDQUFDOzs7OztJQUVELDZDQUFTOzs7O0lBQVQsVUFBVSxLQUFLO1FBQ2IsS0FBSyxDQUFDLGNBQWMsRUFBRSxDQUFDO1FBQ3ZCLEtBQUssQ0FBQyxlQUFlLEVBQUUsQ0FBQztRQUN4QixJQUFJLENBQUMsT0FBTyxHQUFHLEtBQUssQ0FBQztJQUN2QixDQUFDOzs7OztJQUVELDRDQUFROzs7O0lBQVIsVUFBUyxLQUFLO1FBQ1osSUFBSSxDQUFDLFNBQVMsQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLENBQUM7SUFDN0IsQ0FBQzs7Ozs7SUFFRCx3Q0FBSTs7OztJQUFKLFVBQUssS0FBSztRQUNSLElBQUksQ0FBQyxTQUFTLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxZQUFZLENBQUMsS0FBSyxDQUFDLENBQUM7UUFDOUMsS0FBSyxDQUFDLGNBQWMsRUFBRSxDQUFDO1FBQ3ZCLElBQUksQ0FBQyxPQUFPLEdBQUcsS0FBSyxDQUFDO0lBQ3ZCLENBQUM7Ozs7SUFFRCwrQ0FBVzs7O0lBQVg7UUFDRSxJQUFJLENBQUMsT0FBTyxHQUFHLElBQUksQ0FBQztJQUN0QixDQUFDOzs7O0lBRUQscURBQWlCOzs7SUFBakI7UUFDRSxJQUFJLENBQUMsTUFBTSxDQUFDLElBQUksQ0FBQyxRQUFRLENBQUMsQ0FBQztJQUM3QixDQUFDOztnQkE3Q0YsU0FBUyxTQUFDO29CQUNULFFBQVEsRUFBRSxxQkFBcUI7b0JBQy9CLGlpQkFBbUQ7O2lCQUVwRDs7O2dDQUVFLEtBQUs7NEJBQ0wsTUFBTTt5QkFDTixNQUFNO2lDQUNOLEtBQUs7MEJBQ0wsV0FBVyxTQUFDLGVBQWU7O0lBb0M5QixnQ0FBQztDQUFBLEFBOUNELElBOENDO1NBekNZLHlCQUF5Qjs7O0lBQ3BDLGtEQUF1Qjs7SUFDdkIsOENBQThDOztJQUM5QywyQ0FBMkM7O0lBQzNDLG1EQUFnQzs7SUFDaEMsNENBQXVEOztJQUV2RCw0Q0FBZ0IiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIElucHV0LCBPdXRwdXQsIEV2ZW50RW1pdHRlciwgSG9zdEJpbmRpbmcgfSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtZmlsZXMtdG8tdXBsb2FkXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtZmlsZXMtdG8tdXBsb2FkLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgc3R5bGVVcmxzOiBbXCIuL2R4Yy1maWxlcy10by11cGxvYWQuY29tcG9uZW50LnNjc3NcIl1cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y0ZpbGVzVG9VcGxvYWRDb21wb25lbnQge1xyXG4gIEBJbnB1dCgpIGZpbGVzVG9VcGxvYWQ7XHJcbiAgQE91dHB1dCgpIG9uQWRkRmlsZSA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSB1cGxvYWQgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBASW5wdXQoKSBzdW1tYXJ5VmlzaWJsZSA9IGZhbHNlO1xyXG4gIEBIb3N0QmluZGluZygnY2xhc3MucmVkdWNlZCcpIHJlZHVjZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuXHJcbiAgb3ZlcmxheSA9IGZhbHNlO1xyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoKSA6dm9pZCB7IFxyXG4gICAgdGhpcy5yZWR1Y2VkID0gdGhpcy5zdW1tYXJ5VmlzaWJsZTtcclxuICB9XHJcblxyXG4gIGRyYWdPdmVyKGV2ZW50KSB7XHJcbiAgICBldmVudC5wcmV2ZW50RGVmYXVsdCgpO1xyXG4gICAgZXZlbnQuc3RvcFByb3BhZ2F0aW9uKCk7XHJcbiAgfVxyXG5cclxuICBkcmFnTGVhdmUoZXZlbnQpIHtcclxuICAgIGV2ZW50LnByZXZlbnREZWZhdWx0KCk7XHJcbiAgICBldmVudC5zdG9wUHJvcGFnYXRpb24oKTtcclxuICAgIHRoaXMub3ZlcmxheSA9IGZhbHNlO1xyXG4gIH1cclxuXHJcbiAgYWRkRmlsZXMoZXZlbnQpIHtcclxuICAgIHRoaXMub25BZGRGaWxlLmVtaXQoZXZlbnQpO1xyXG4gIH1cclxuXHJcbiAgZHJvcChldmVudCkge1xyXG4gICAgdGhpcy5vbkFkZEZpbGUuZW1pdChldmVudC5kYXRhVHJhbnNmZXIuZmlsZXMpO1xyXG4gICAgZXZlbnQucHJldmVudERlZmF1bHQoKTtcclxuICAgIHRoaXMub3ZlcmxheSA9IGZhbHNlO1xyXG4gIH1cclxuXHJcbiAgc2hvd092ZXJsYXkoKSB7XHJcbiAgICB0aGlzLm92ZXJsYXkgPSB0cnVlO1xyXG4gIH1cclxuXHJcbiAgaGFuZGxlVXBsb2FkRXZlbnQoKSB7XHJcbiAgICB0aGlzLnVwbG9hZC5lbWl0KFwidXBsb2FkXCIpO1xyXG4gIH1cclxufVxyXG4iXX0=