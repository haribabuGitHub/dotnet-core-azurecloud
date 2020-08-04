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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWZpbGVzLXByZXZpZXcuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXVwbG9hZC9keGMtZmlsZXMtdG8tdXBsb2FkL2R4Yy1maWxlcy1wcmV2aWV3L2R4Yy1maWxlcy1wcmV2aWV3LmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBQ1QsTUFBTSxFQUVOLFlBQVksRUFDWixLQUFLLEVBQ04sTUFBTSxlQUFlLENBQUM7QUFDdkI7SUFBQTtRQU1ZLGdCQUFXLEdBQUcsSUFBSSxZQUFZLEVBQU8sQ0FBQztJQVdsRCxDQUFDOzs7O0lBUlEsMkNBQVE7OztJQUFmLGNBQW1CLENBQUM7Ozs7O0lBRXBCLDRDQUFTOzs7O0lBQVQsVUFBVSxLQUFLO1FBQ2IsS0FBSyxDQUFDLGNBQWMsRUFBRSxDQUFDO1FBQ3ZCLEtBQUssQ0FBQyxlQUFlLEVBQUUsQ0FBQztRQUN4QixJQUFJLENBQUMsV0FBVyxDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsQ0FBQztJQUM5QixDQUFDOztnQkFmRixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLG1CQUFtQjtvQkFDN0Isa09BQWlEOztpQkFFbEQ7Ozs4QkFFRSxNQUFNOzRCQUNOLEtBQUs7O0lBVVIsK0JBQUM7Q0FBQSxBQWpCRCxJQWlCQztTQVpZLHdCQUF3Qjs7O0lBQ25DLCtDQUFnRDs7SUFDaEQsNkNBQW1CIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgT3V0cHV0LFxyXG4gIE9uQ2hhbmdlcyxcclxuICBFdmVudEVtaXR0ZXIsXHJcbiAgSW5wdXRcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtZmlsZXMtcHJldmlld1wiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLWZpbGVzLXByZXZpZXcuY29tcG9uZW50Lmh0bWxcIixcclxuICBzdHlsZVVybHM6IFtcIi4vZHhjLWZpbGVzLXByZXZpZXcuY29tcG9uZW50LnNjc3NcIl1cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y0ZpbGVzUHJldmlld0NvbXBvbmVudCB7XHJcbiAgQE91dHB1dCgpIHNob3dPdmVybGF5ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQElucHV0KCkgZmlsZXNMaXN0O1xyXG5cclxuICBwdWJsaWMgbmdPbkluaXQoKSB7fVxyXG5cclxuICBkcmFnRW50ZXIoZXZlbnQpIHtcclxuICAgIGV2ZW50LnByZXZlbnREZWZhdWx0KCk7XHJcbiAgICBldmVudC5zdG9wUHJvcGFnYXRpb24oKTtcclxuICAgIHRoaXMuc2hvd092ZXJsYXkuZW1pdCh0cnVlKTtcclxuICB9XHJcbiAgXHJcbn1cclxuIl19