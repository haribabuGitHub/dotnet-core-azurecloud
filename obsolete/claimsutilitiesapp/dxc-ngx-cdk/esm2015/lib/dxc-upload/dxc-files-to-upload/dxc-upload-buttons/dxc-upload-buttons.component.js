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
                styles: [":host{display:block}:host .dragAndDropLabel{display:flex;align-items:center;margin-right:50px}:host .dragAndDropLabel .dragAreaLabel{margin-left:5px;font-size:12px;font-style:italic;color:var(--darkGrey,#666)}:host .uploadButtons{display:flex;align-items:center;justify-content:flex-end}"]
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXVwbG9hZC1idXR0b25zLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy11cGxvYWQvZHhjLWZpbGVzLXRvLXVwbG9hZC9keGMtdXBsb2FkLWJ1dHRvbnMvZHhjLXVwbG9hZC1idXR0b25zLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQUUsTUFBTSxFQUFhLFlBQVksRUFBRSxNQUFNLGVBQWUsQ0FBQztBQU8zRSxNQUFNLE9BQU8seUJBQXlCO0lBTHRDO1FBTVksY0FBUyxHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUFDcEMsV0FBTSxHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUFDakMsZ0JBQVcsR0FBRyxJQUFJLFlBQVksRUFBTyxDQUFDO1FBTWhELFlBQU8sR0FBRyxFQUFDLEtBQUssRUFBRSxRQUFRLEVBQUMsQ0FBQTtJQWU3QixDQUFDOzs7O0lBbkJRLFFBQVEsS0FBSSxDQUFDOzs7O0lBRWIsV0FBVyxLQUFVLENBQUM7Ozs7O0lBSTdCLFdBQVcsQ0FBQyxLQUFLO1FBQ2YsSUFBSSxDQUFDLFNBQVMsQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLE1BQU0sQ0FBQyxLQUFLLENBQUMsQ0FBQztJQUMxQyxDQUFDOzs7O0lBRUQsZUFBZTtRQUNiLElBQUksQ0FBQyxNQUFNLENBQUMsSUFBSSxDQUFDLFFBQVEsQ0FBQyxDQUFDO0lBQzdCLENBQUM7Ozs7O0lBRUQsU0FBUyxDQUFDLEtBQUs7UUFDYixLQUFLLENBQUMsY0FBYyxFQUFFLENBQUM7UUFDdkIsS0FBSyxDQUFDLGVBQWUsRUFBRSxDQUFDO1FBQ3hCLElBQUksQ0FBQyxXQUFXLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBQyxDQUFDO0lBQzlCLENBQUM7OztZQTVCRixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLG9CQUFvQjtnQkFDOUIscXBDQUFrRDs7YUFFbkQ7Ozt3QkFFRSxNQUFNO3FCQUNOLE1BQU07MEJBQ04sTUFBTTs7OztJQUZQLDhDQUE4Qzs7SUFDOUMsMkNBQTJDOztJQUMzQyxnREFBZ0Q7O0lBTWhELDRDQUEyQiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbXBvbmVudCwgT3V0cHV0LCBPbkNoYW5nZXMsIEV2ZW50RW1pdHRlciB9IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtdXBsb2FkLWJ1dHRvbnNcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy11cGxvYWQtYnV0dG9ucy5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW1wiLi9keGMtdXBsb2FkLWJ1dHRvbnMuY29tcG9uZW50LnNjc3NcIl1cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y1VwbG9hZEJ1dHRvbnNDb21wb25lbnQgaW1wbGVtZW50cyBPbkNoYW5nZXMge1xyXG4gIEBPdXRwdXQoKSBvbkFkZEZpbGUgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgdXBsb2FkID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIHNob3dPdmVybGF5ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcblxyXG4gIHB1YmxpYyBuZ09uSW5pdCgpIHt9XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcygpOiB2b2lkIHt9XHJcblxyXG4gIG1hcmdpbnMgPSB7cmlnaHQ6IFwibWVkaXVtXCJ9XHJcblxyXG4gIG9uRmlsZUlucHV0KGV2ZW50KSB7XHJcbiAgICB0aGlzLm9uQWRkRmlsZS5lbWl0KGV2ZW50LnRhcmdldC5maWxlcyk7XHJcbiAgfVxyXG5cclxuICBvblVwbG9hZEhhbmRsZXIoKSB7XHJcbiAgICB0aGlzLnVwbG9hZC5lbWl0KFwidXBsb2FkXCIpO1xyXG4gIH1cclxuXHJcbiAgZHJhZ0VudGVyKGV2ZW50KSB7XHJcbiAgICBldmVudC5wcmV2ZW50RGVmYXVsdCgpO1xyXG4gICAgZXZlbnQuc3RvcFByb3BhZ2F0aW9uKCk7XHJcbiAgICB0aGlzLnNob3dPdmVybGF5LmVtaXQodHJ1ZSk7XHJcbiAgfVxyXG59XHJcbiJdfQ==