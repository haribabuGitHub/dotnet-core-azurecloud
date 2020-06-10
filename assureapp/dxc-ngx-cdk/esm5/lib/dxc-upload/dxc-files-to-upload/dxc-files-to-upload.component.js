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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWZpbGVzLXRvLXVwbG9hZC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXVwbG9hZC9keGMtZmlsZXMtdG8tdXBsb2FkL2R4Yy1maWxlcy10by11cGxvYWQuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLFNBQVMsRUFBRSxLQUFLLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxXQUFXLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDcEY7SUFBQTtRQU9ZLGNBQVMsR0FBRyxJQUFJLFlBQVksRUFBTyxDQUFDO1FBQ3BDLFdBQU0sR0FBRyxJQUFJLFlBQVksRUFBTyxDQUFDO1FBQ2xDLG1CQUFjLEdBQUcsS0FBSyxDQUFDO1FBQ0YsWUFBTyxHQUFZLEtBQUssQ0FBQztRQUV2RCxZQUFPLEdBQUcsS0FBSyxDQUFDO0lBa0NsQixDQUFDOzs7O0lBaENRLCtDQUFXOzs7SUFBbEI7UUFDRSxJQUFJLENBQUMsT0FBTyxHQUFHLElBQUksQ0FBQyxjQUFjLENBQUM7SUFDckMsQ0FBQzs7Ozs7SUFFRCw0Q0FBUTs7OztJQUFSLFVBQVMsS0FBSztRQUNaLEtBQUssQ0FBQyxjQUFjLEVBQUUsQ0FBQztRQUN2QixLQUFLLENBQUMsZUFBZSxFQUFFLENBQUM7SUFDMUIsQ0FBQzs7Ozs7SUFFRCw2Q0FBUzs7OztJQUFULFVBQVUsS0FBSztRQUNiLEtBQUssQ0FBQyxjQUFjLEVBQUUsQ0FBQztRQUN2QixLQUFLLENBQUMsZUFBZSxFQUFFLENBQUM7UUFDeEIsSUFBSSxDQUFDLE9BQU8sR0FBRyxLQUFLLENBQUM7SUFDdkIsQ0FBQzs7Ozs7SUFFRCw0Q0FBUTs7OztJQUFSLFVBQVMsS0FBSztRQUNaLElBQUksQ0FBQyxTQUFTLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxDQUFDO0lBQzdCLENBQUM7Ozs7O0lBRUQsd0NBQUk7Ozs7SUFBSixVQUFLLEtBQUs7UUFDUixJQUFJLENBQUMsU0FBUyxDQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsWUFBWSxDQUFDLEtBQUssQ0FBQyxDQUFDO1FBQzlDLEtBQUssQ0FBQyxjQUFjLEVBQUUsQ0FBQztRQUN2QixJQUFJLENBQUMsT0FBTyxHQUFHLEtBQUssQ0FBQztJQUN2QixDQUFDOzs7O0lBRUQsK0NBQVc7OztJQUFYO1FBQ0UsSUFBSSxDQUFDLE9BQU8sR0FBRyxJQUFJLENBQUM7SUFDdEIsQ0FBQzs7OztJQUVELHFEQUFpQjs7O0lBQWpCO1FBQ0UsSUFBSSxDQUFDLE1BQU0sQ0FBQyxJQUFJLENBQUMsUUFBUSxDQUFDLENBQUM7SUFDN0IsQ0FBQzs7Z0JBN0NGLFNBQVMsU0FBQztvQkFDVCxRQUFRLEVBQUUscUJBQXFCO29CQUMvQixpaUJBQW1EOztpQkFFcEQ7OztnQ0FFRSxLQUFLOzRCQUNMLE1BQU07eUJBQ04sTUFBTTtpQ0FDTixLQUFLOzBCQUNMLFdBQVcsU0FBQyxlQUFlOztJQW9DOUIsZ0NBQUM7Q0FBQSxBQTlDRCxJQThDQztTQXpDWSx5QkFBeUI7OztJQUNwQyxrREFBdUI7O0lBQ3ZCLDhDQUE4Qzs7SUFDOUMsMkNBQTJDOztJQUMzQyxtREFBZ0M7O0lBQ2hDLDRDQUF1RDs7SUFFdkQsNENBQWdCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29tcG9uZW50LCBJbnB1dCwgT3V0cHV0LCBFdmVudEVtaXR0ZXIsIEhvc3RCaW5kaW5nIH0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLWZpbGVzLXRvLXVwbG9hZFwiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLWZpbGVzLXRvLXVwbG9hZC5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW1wiLi9keGMtZmlsZXMtdG8tdXBsb2FkLmNvbXBvbmVudC5zY3NzXCJdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNGaWxlc1RvVXBsb2FkQ29tcG9uZW50IHtcclxuICBASW5wdXQoKSBmaWxlc1RvVXBsb2FkO1xyXG4gIEBPdXRwdXQoKSBvbkFkZEZpbGUgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgdXBsb2FkID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQElucHV0KCkgc3VtbWFyeVZpc2libGUgPSBmYWxzZTtcclxuICBASG9zdEJpbmRpbmcoJ2NsYXNzLnJlZHVjZWQnKSByZWR1Y2VkOiBib29sZWFuID0gZmFsc2U7XHJcblxyXG4gIG92ZXJsYXkgPSBmYWxzZTtcclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKCkgOnZvaWQgeyBcclxuICAgIHRoaXMucmVkdWNlZCA9IHRoaXMuc3VtbWFyeVZpc2libGU7XHJcbiAgfVxyXG5cclxuICBkcmFnT3ZlcihldmVudCkge1xyXG4gICAgZXZlbnQucHJldmVudERlZmF1bHQoKTtcclxuICAgIGV2ZW50LnN0b3BQcm9wYWdhdGlvbigpO1xyXG4gIH1cclxuXHJcbiAgZHJhZ0xlYXZlKGV2ZW50KSB7XHJcbiAgICBldmVudC5wcmV2ZW50RGVmYXVsdCgpO1xyXG4gICAgZXZlbnQuc3RvcFByb3BhZ2F0aW9uKCk7XHJcbiAgICB0aGlzLm92ZXJsYXkgPSBmYWxzZTtcclxuICB9XHJcblxyXG4gIGFkZEZpbGVzKGV2ZW50KSB7XHJcbiAgICB0aGlzLm9uQWRkRmlsZS5lbWl0KGV2ZW50KTtcclxuICB9XHJcblxyXG4gIGRyb3AoZXZlbnQpIHtcclxuICAgIHRoaXMub25BZGRGaWxlLmVtaXQoZXZlbnQuZGF0YVRyYW5zZmVyLmZpbGVzKTtcclxuICAgIGV2ZW50LnByZXZlbnREZWZhdWx0KCk7XHJcbiAgICB0aGlzLm92ZXJsYXkgPSBmYWxzZTtcclxuICB9XHJcblxyXG4gIHNob3dPdmVybGF5KCkge1xyXG4gICAgdGhpcy5vdmVybGF5ID0gdHJ1ZTtcclxuICB9XHJcblxyXG4gIGhhbmRsZVVwbG9hZEV2ZW50KCkge1xyXG4gICAgdGhpcy51cGxvYWQuZW1pdChcInVwbG9hZFwiKTtcclxuICB9XHJcbn1cclxuIl19