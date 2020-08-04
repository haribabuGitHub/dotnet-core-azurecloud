/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-upload/dxc-files-to-upload/dxc-files-to-upload.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, Output, EventEmitter, HostBinding } from "@angular/core";
export class DxcFilesToUploadComponent {
    constructor() {
        this.onAddFile = new EventEmitter();
        this.upload = new EventEmitter();
        this.summaryVisible = false;
        this.reduced = false;
        this.overlay = false;
    }
    /**
     * @return {?}
     */
    ngOnChanges() {
        this.reduced = this.summaryVisible;
    }
    /**
     * @param {?} event
     * @return {?}
     */
    dragOver(event) {
        event.preventDefault();
        event.stopPropagation();
    }
    /**
     * @param {?} event
     * @return {?}
     */
    dragLeave(event) {
        event.preventDefault();
        event.stopPropagation();
        this.overlay = false;
    }
    /**
     * @param {?} event
     * @return {?}
     */
    addFiles(event) {
        this.onAddFile.emit(event);
    }
    /**
     * @param {?} event
     * @return {?}
     */
    drop(event) {
        this.onAddFile.emit(event.dataTransfer.files);
        event.preventDefault();
        this.overlay = false;
    }
    /**
     * @return {?}
     */
    showOverlay() {
        this.overlay = true;
    }
    /**
     * @return {?}
     */
    handleUploadEvent() {
        this.upload.emit("upload");
    }
}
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWZpbGVzLXRvLXVwbG9hZC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtdXBsb2FkL2R4Yy1maWxlcy10by11cGxvYWQvZHhjLWZpbGVzLXRvLXVwbG9hZC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFFLEtBQUssRUFBRSxNQUFNLEVBQUUsWUFBWSxFQUFFLFdBQVcsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQU1wRixNQUFNLE9BQU8seUJBQXlCO0lBTHRDO1FBT1ksY0FBUyxHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUFDcEMsV0FBTSxHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUFDbEMsbUJBQWMsR0FBRyxLQUFLLENBQUM7UUFDRixZQUFPLEdBQVksS0FBSyxDQUFDO1FBRXZELFlBQU8sR0FBRyxLQUFLLENBQUM7SUFrQ2xCLENBQUM7Ozs7SUFoQ1EsV0FBVztRQUNoQixJQUFJLENBQUMsT0FBTyxHQUFHLElBQUksQ0FBQyxjQUFjLENBQUM7SUFDckMsQ0FBQzs7Ozs7SUFFRCxRQUFRLENBQUMsS0FBSztRQUNaLEtBQUssQ0FBQyxjQUFjLEVBQUUsQ0FBQztRQUN2QixLQUFLLENBQUMsZUFBZSxFQUFFLENBQUM7SUFDMUIsQ0FBQzs7Ozs7SUFFRCxTQUFTLENBQUMsS0FBSztRQUNiLEtBQUssQ0FBQyxjQUFjLEVBQUUsQ0FBQztRQUN2QixLQUFLLENBQUMsZUFBZSxFQUFFLENBQUM7UUFDeEIsSUFBSSxDQUFDLE9BQU8sR0FBRyxLQUFLLENBQUM7SUFDdkIsQ0FBQzs7Ozs7SUFFRCxRQUFRLENBQUMsS0FBSztRQUNaLElBQUksQ0FBQyxTQUFTLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxDQUFDO0lBQzdCLENBQUM7Ozs7O0lBRUQsSUFBSSxDQUFDLEtBQUs7UUFDUixJQUFJLENBQUMsU0FBUyxDQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsWUFBWSxDQUFDLEtBQUssQ0FBQyxDQUFDO1FBQzlDLEtBQUssQ0FBQyxjQUFjLEVBQUUsQ0FBQztRQUN2QixJQUFJLENBQUMsT0FBTyxHQUFHLEtBQUssQ0FBQztJQUN2QixDQUFDOzs7O0lBRUQsV0FBVztRQUNULElBQUksQ0FBQyxPQUFPLEdBQUcsSUFBSSxDQUFDO0lBQ3RCLENBQUM7Ozs7SUFFRCxpQkFBaUI7UUFDZixJQUFJLENBQUMsTUFBTSxDQUFDLElBQUksQ0FBQyxRQUFRLENBQUMsQ0FBQztJQUM3QixDQUFDOzs7WUE3Q0YsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxxQkFBcUI7Z0JBQy9CLGlpQkFBbUQ7O2FBRXBEOzs7NEJBRUUsS0FBSzt3QkFDTCxNQUFNO3FCQUNOLE1BQU07NkJBQ04sS0FBSztzQkFDTCxXQUFXLFNBQUMsZUFBZTs7OztJQUo1QixrREFBdUI7O0lBQ3ZCLDhDQUE4Qzs7SUFDOUMsMkNBQTJDOztJQUMzQyxtREFBZ0M7O0lBQ2hDLDRDQUF1RDs7SUFFdkQsNENBQWdCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29tcG9uZW50LCBJbnB1dCwgT3V0cHV0LCBFdmVudEVtaXR0ZXIsIEhvc3RCaW5kaW5nIH0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLWZpbGVzLXRvLXVwbG9hZFwiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLWZpbGVzLXRvLXVwbG9hZC5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW1wiLi9keGMtZmlsZXMtdG8tdXBsb2FkLmNvbXBvbmVudC5zY3NzXCJdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNGaWxlc1RvVXBsb2FkQ29tcG9uZW50IHtcclxuICBASW5wdXQoKSBmaWxlc1RvVXBsb2FkO1xyXG4gIEBPdXRwdXQoKSBvbkFkZEZpbGUgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgdXBsb2FkID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQElucHV0KCkgc3VtbWFyeVZpc2libGUgPSBmYWxzZTtcclxuICBASG9zdEJpbmRpbmcoJ2NsYXNzLnJlZHVjZWQnKSByZWR1Y2VkOiBib29sZWFuID0gZmFsc2U7XHJcblxyXG4gIG92ZXJsYXkgPSBmYWxzZTtcclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKCkgOnZvaWQgeyBcclxuICAgIHRoaXMucmVkdWNlZCA9IHRoaXMuc3VtbWFyeVZpc2libGU7XHJcbiAgfVxyXG5cclxuICBkcmFnT3ZlcihldmVudCkge1xyXG4gICAgZXZlbnQucHJldmVudERlZmF1bHQoKTtcclxuICAgIGV2ZW50LnN0b3BQcm9wYWdhdGlvbigpO1xyXG4gIH1cclxuXHJcbiAgZHJhZ0xlYXZlKGV2ZW50KSB7XHJcbiAgICBldmVudC5wcmV2ZW50RGVmYXVsdCgpO1xyXG4gICAgZXZlbnQuc3RvcFByb3BhZ2F0aW9uKCk7XHJcbiAgICB0aGlzLm92ZXJsYXkgPSBmYWxzZTtcclxuICB9XHJcblxyXG4gIGFkZEZpbGVzKGV2ZW50KSB7XHJcbiAgICB0aGlzLm9uQWRkRmlsZS5lbWl0KGV2ZW50KTtcclxuICB9XHJcblxyXG4gIGRyb3AoZXZlbnQpIHtcclxuICAgIHRoaXMub25BZGRGaWxlLmVtaXQoZXZlbnQuZGF0YVRyYW5zZmVyLmZpbGVzKTtcclxuICAgIGV2ZW50LnByZXZlbnREZWZhdWx0KCk7XHJcbiAgICB0aGlzLm92ZXJsYXkgPSBmYWxzZTtcclxuICB9XHJcblxyXG4gIHNob3dPdmVybGF5KCkge1xyXG4gICAgdGhpcy5vdmVybGF5ID0gdHJ1ZTtcclxuICB9XHJcblxyXG4gIGhhbmRsZVVwbG9hZEV2ZW50KCkge1xyXG4gICAgdGhpcy51cGxvYWQuZW1pdChcInVwbG9hZFwiKTtcclxuICB9XHJcbn1cclxuIl19