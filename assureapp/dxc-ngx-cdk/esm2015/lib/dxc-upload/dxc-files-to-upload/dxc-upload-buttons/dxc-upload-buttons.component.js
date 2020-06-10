/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-upload/dxc-files-to-upload/dxc-upload-buttons/dxc-upload-buttons.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Output, EventEmitter } from "@angular/core";
export class DxcUploadButtonsComponent {
    constructor() {
        this.onAddFile = new EventEmitter();
        this.upload = new EventEmitter();
        this.showOverlay = new EventEmitter();
        this.margins = { right: "medium" };
    }
    /**
     * @return {?}
     */
    ngOnInit() { }
    /**
     * @return {?}
     */
    ngOnChanges() { }
    /**
     * @param {?} event
     * @return {?}
     */
    onFileInput(event) {
        this.onAddFile.emit(event.target.files);
    }
    /**
     * @return {?}
     */
    onUploadHandler() {
        this.upload.emit("upload");
    }
    /**
     * @param {?} event
     * @return {?}
     */
    dragEnter(event) {
        event.preventDefault();
        event.stopPropagation();
        this.showOverlay.emit(true);
    }
}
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXVwbG9hZC1idXR0b25zLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL0BkaWFhcy9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtdXBsb2FkL2R4Yy1maWxlcy10by11cGxvYWQvZHhjLXVwbG9hZC1idXR0b25zL2R4Yy11cGxvYWQtYnV0dG9ucy5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFFLE1BQU0sRUFBYSxZQUFZLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFPM0UsTUFBTSxPQUFPLHlCQUF5QjtJQUx0QztRQU1ZLGNBQVMsR0FBRyxJQUFJLFlBQVksRUFBTyxDQUFDO1FBQ3BDLFdBQU0sR0FBRyxJQUFJLFlBQVksRUFBTyxDQUFDO1FBQ2pDLGdCQUFXLEdBQUcsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQU1oRCxZQUFPLEdBQUcsRUFBQyxLQUFLLEVBQUUsUUFBUSxFQUFDLENBQUE7SUFlN0IsQ0FBQzs7OztJQW5CUSxRQUFRLEtBQUksQ0FBQzs7OztJQUViLFdBQVcsS0FBVSxDQUFDOzs7OztJQUk3QixXQUFXLENBQUMsS0FBSztRQUNmLElBQUksQ0FBQyxTQUFTLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxNQUFNLENBQUMsS0FBSyxDQUFDLENBQUM7SUFDMUMsQ0FBQzs7OztJQUVELGVBQWU7UUFDYixJQUFJLENBQUMsTUFBTSxDQUFDLElBQUksQ0FBQyxRQUFRLENBQUMsQ0FBQztJQUM3QixDQUFDOzs7OztJQUVELFNBQVMsQ0FBQyxLQUFLO1FBQ2IsS0FBSyxDQUFDLGNBQWMsRUFBRSxDQUFDO1FBQ3ZCLEtBQUssQ0FBQyxlQUFlLEVBQUUsQ0FBQztRQUN4QixJQUFJLENBQUMsV0FBVyxDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsQ0FBQztJQUM5QixDQUFDOzs7WUE1QkYsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxvQkFBb0I7Z0JBQzlCLHFwQ0FBa0Q7O2FBRW5EOzs7d0JBRUUsTUFBTTtxQkFDTixNQUFNOzBCQUNOLE1BQU07Ozs7SUFGUCw4Q0FBOEM7O0lBQzlDLDJDQUEyQzs7SUFDM0MsZ0RBQWdEOztJQU1oRCw0Q0FBMkIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIE91dHB1dCwgT25DaGFuZ2VzLCBFdmVudEVtaXR0ZXIgfSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLXVwbG9hZC1idXR0b25zXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtdXBsb2FkLWJ1dHRvbnMuY29tcG9uZW50Lmh0bWxcIixcclxuICBzdHlsZVVybHM6IFtcIi4vZHhjLXVwbG9hZC1idXR0b25zLmNvbXBvbmVudC5zY3NzXCJdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNVcGxvYWRCdXR0b25zQ29tcG9uZW50IGltcGxlbWVudHMgT25DaGFuZ2VzIHtcclxuICBAT3V0cHV0KCkgb25BZGRGaWxlID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIHVwbG9hZCA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBzaG93T3ZlcmxheSA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICBwdWJsaWMgbmdPbkluaXQoKSB7fVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoKTogdm9pZCB7fVxyXG5cclxuICBtYXJnaW5zID0ge3JpZ2h0OiBcIm1lZGl1bVwifVxyXG5cclxuICBvbkZpbGVJbnB1dChldmVudCkge1xyXG4gICAgdGhpcy5vbkFkZEZpbGUuZW1pdChldmVudC50YXJnZXQuZmlsZXMpO1xyXG4gIH1cclxuXHJcbiAgb25VcGxvYWRIYW5kbGVyKCkge1xyXG4gICAgdGhpcy51cGxvYWQuZW1pdChcInVwbG9hZFwiKTtcclxuICB9XHJcblxyXG4gIGRyYWdFbnRlcihldmVudCkge1xyXG4gICAgZXZlbnQucHJldmVudERlZmF1bHQoKTtcclxuICAgIGV2ZW50LnN0b3BQcm9wYWdhdGlvbigpO1xyXG4gICAgdGhpcy5zaG93T3ZlcmxheS5lbWl0KHRydWUpO1xyXG4gIH1cclxufVxyXG4iXX0=