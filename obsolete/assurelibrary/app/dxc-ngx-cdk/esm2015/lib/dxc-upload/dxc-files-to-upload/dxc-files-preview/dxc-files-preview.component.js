/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-upload/dxc-files-to-upload/dxc-files-preview/dxc-files-preview.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Output, EventEmitter, Input } from "@angular/core";
export class DxcFilesPreviewComponent {
    constructor() {
        this.showOverlay = new EventEmitter();
    }
    /**
     * @return {?}
     */
    ngOnInit() { }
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
if (false) {
    /** @type {?} */
    DxcFilesPreviewComponent.prototype.showOverlay;
    /** @type {?} */
    DxcFilesPreviewComponent.prototype.filesList;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWZpbGVzLXByZXZpZXcuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXVwbG9hZC9keGMtZmlsZXMtdG8tdXBsb2FkL2R4Yy1maWxlcy1wcmV2aWV3L2R4Yy1maWxlcy1wcmV2aWV3LmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBQ1QsTUFBTSxFQUVOLFlBQVksRUFDWixLQUFLLEVBQ04sTUFBTSxlQUFlLENBQUM7QUFNdkIsTUFBTSxPQUFPLHdCQUF3QjtJQUxyQztRQU1ZLGdCQUFXLEdBQUcsSUFBSSxZQUFZLEVBQU8sQ0FBQztJQVdsRCxDQUFDOzs7O0lBUlEsUUFBUSxLQUFJLENBQUM7Ozs7O0lBRXBCLFNBQVMsQ0FBQyxLQUFLO1FBQ2IsS0FBSyxDQUFDLGNBQWMsRUFBRSxDQUFDO1FBQ3ZCLEtBQUssQ0FBQyxlQUFlLEVBQUUsQ0FBQztRQUN4QixJQUFJLENBQUMsV0FBVyxDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsQ0FBQztJQUM5QixDQUFDOzs7WUFmRixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLG1CQUFtQjtnQkFDN0Isa09BQWlEOzthQUVsRDs7OzBCQUVFLE1BQU07d0JBQ04sS0FBSzs7OztJQUROLCtDQUFnRDs7SUFDaEQsNkNBQW1CIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgT3V0cHV0LFxyXG4gIE9uQ2hhbmdlcyxcclxuICBFdmVudEVtaXR0ZXIsXHJcbiAgSW5wdXRcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtZmlsZXMtcHJldmlld1wiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLWZpbGVzLXByZXZpZXcuY29tcG9uZW50Lmh0bWxcIixcclxuICBzdHlsZVVybHM6IFtcIi4vZHhjLWZpbGVzLXByZXZpZXcuY29tcG9uZW50LnNjc3NcIl1cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y0ZpbGVzUHJldmlld0NvbXBvbmVudCB7XHJcbiAgQE91dHB1dCgpIHNob3dPdmVybGF5ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQElucHV0KCkgZmlsZXNMaXN0O1xyXG5cclxuICBwdWJsaWMgbmdPbkluaXQoKSB7fVxyXG5cclxuICBkcmFnRW50ZXIoZXZlbnQpIHtcclxuICAgIGV2ZW50LnByZXZlbnREZWZhdWx0KCk7XHJcbiAgICBldmVudC5zdG9wUHJvcGFnYXRpb24oKTtcclxuICAgIHRoaXMuc2hvd092ZXJsYXkuZW1pdCh0cnVlKTtcclxuICB9XHJcbiAgXHJcbn1cclxuIl19