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
                    styles: [":host{display:block}:host .dragAndDropLabel{display:flex;align-items:center;margin-right:50px}:host .dragAndDropLabel .dragAreaLabel{margin-left:5px;font-size:12px;font-style:italic;color:var(--darkGrey,#666)}:host .uploadButtons{display:flex;align-items:center;justify-content:flex-end}"]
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXVwbG9hZC1idXR0b25zLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy11cGxvYWQvZHhjLWZpbGVzLXRvLXVwbG9hZC9keGMtdXBsb2FkLWJ1dHRvbnMvZHhjLXVwbG9hZC1idXR0b25zLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQUUsTUFBTSxFQUFhLFlBQVksRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUUzRTtJQUFBO1FBTVksY0FBUyxHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUFDcEMsV0FBTSxHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUFDakMsZ0JBQVcsR0FBRyxJQUFJLFlBQVksRUFBTyxDQUFDO1FBTWhELFlBQU8sR0FBRyxFQUFDLEtBQUssRUFBRSxRQUFRLEVBQUMsQ0FBQTtJQWU3QixDQUFDOzs7O0lBbkJRLDRDQUFROzs7SUFBZixjQUFtQixDQUFDOzs7O0lBRWIsK0NBQVc7OztJQUFsQixjQUE0QixDQUFDOzs7OztJQUk3QiwrQ0FBVzs7OztJQUFYLFVBQVksS0FBSztRQUNmLElBQUksQ0FBQyxTQUFTLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxNQUFNLENBQUMsS0FBSyxDQUFDLENBQUM7SUFDMUMsQ0FBQzs7OztJQUVELG1EQUFlOzs7SUFBZjtRQUNFLElBQUksQ0FBQyxNQUFNLENBQUMsSUFBSSxDQUFDLFFBQVEsQ0FBQyxDQUFDO0lBQzdCLENBQUM7Ozs7O0lBRUQsNkNBQVM7Ozs7SUFBVCxVQUFVLEtBQUs7UUFDYixLQUFLLENBQUMsY0FBYyxFQUFFLENBQUM7UUFDdkIsS0FBSyxDQUFDLGVBQWUsRUFBRSxDQUFDO1FBQ3hCLElBQUksQ0FBQyxXQUFXLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBQyxDQUFDO0lBQzlCLENBQUM7O2dCQTVCRixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLG9CQUFvQjtvQkFDOUIscXBDQUFrRDs7aUJBRW5EOzs7NEJBRUUsTUFBTTt5QkFDTixNQUFNOzhCQUNOLE1BQU07O0lBcUJULGdDQUFDO0NBQUEsQUE3QkQsSUE2QkM7U0F4QlkseUJBQXlCOzs7SUFDcEMsOENBQThDOztJQUM5QywyQ0FBMkM7O0lBQzNDLGdEQUFnRDs7SUFNaEQsNENBQTJCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29tcG9uZW50LCBPdXRwdXQsIE9uQ2hhbmdlcywgRXZlbnRFbWl0dGVyIH0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy11cGxvYWQtYnV0dG9uc1wiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLXVwbG9hZC1idXR0b25zLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgc3R5bGVVcmxzOiBbXCIuL2R4Yy11cGxvYWQtYnV0dG9ucy5jb21wb25lbnQuc2Nzc1wiXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjVXBsb2FkQnV0dG9uc0NvbXBvbmVudCBpbXBsZW1lbnRzIE9uQ2hhbmdlcyB7XHJcbiAgQE91dHB1dCgpIG9uQWRkRmlsZSA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSB1cGxvYWQgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgc2hvd092ZXJsYXkgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgcHVibGljIG5nT25Jbml0KCkge31cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKCk6IHZvaWQge31cclxuXHJcbiAgbWFyZ2lucyA9IHtyaWdodDogXCJtZWRpdW1cIn1cclxuXHJcbiAgb25GaWxlSW5wdXQoZXZlbnQpIHtcclxuICAgIHRoaXMub25BZGRGaWxlLmVtaXQoZXZlbnQudGFyZ2V0LmZpbGVzKTtcclxuICB9XHJcblxyXG4gIG9uVXBsb2FkSGFuZGxlcigpIHtcclxuICAgIHRoaXMudXBsb2FkLmVtaXQoXCJ1cGxvYWRcIik7XHJcbiAgfVxyXG5cclxuICBkcmFnRW50ZXIoZXZlbnQpIHtcclxuICAgIGV2ZW50LnByZXZlbnREZWZhdWx0KCk7XHJcbiAgICBldmVudC5zdG9wUHJvcGFnYXRpb24oKTtcclxuICAgIHRoaXMuc2hvd092ZXJsYXkuZW1pdCh0cnVlKTtcclxuICB9XHJcbn1cclxuIl19