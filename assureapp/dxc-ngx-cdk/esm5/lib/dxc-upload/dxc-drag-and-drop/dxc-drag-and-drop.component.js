/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-upload/dxc-drag-and-drop/dxc-drag-and-drop.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Output, HostBinding, EventEmitter, Input } from "@angular/core";
var DxcDragAndDropComponent = /** @class */ (function () {
    function DxcDragAndDropComponent() {
        this.hoveringWithFile = false;
        this.onAddFile = new EventEmitter();
        this.summaryVisible = false;
        this.reduced = false;
    }
    /**
     * @return {?}
     */
    DxcDragAndDropComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () { };
    /**
     * @return {?}
     */
    DxcDragAndDropComponent.prototype.ngOnChanges = /**
     * @return {?}
     */
    function () {
        this.reduced = this.summaryVisible;
    };
    /**
     * @param {?} event
     * @return {?}
     */
    DxcDragAndDropComponent.prototype.dragOver = /**
     * @param {?} event
     * @return {?}
     */
    function (event) {
        this.hoveringWithFile = true;
        event.preventDefault();
    };
    /**
     * @param {?} event
     * @return {?}
     */
    DxcDragAndDropComponent.prototype.dragLeave = /**
     * @param {?} event
     * @return {?}
     */
    function (event) {
        this.hoveringWithFile = false;
        event.preventDefault();
    };
    /**
     * @param {?} event
     * @return {?}
     */
    DxcDragAndDropComponent.prototype.drop = /**
     * @param {?} event
     * @return {?}
     */
    function (event) {
        this.hoveringWithFile = false;
        this.onAddFile.emit(event.dataTransfer.files);
        event.preventDefault();
    };
    /**
     * @param {?} event
     * @return {?}
     */
    DxcDragAndDropComponent.prototype.onFileInput = /**
     * @param {?} event
     * @return {?}
     */
    function (event) {
        this.onAddFile.emit(event.target.files);
    };
    DxcDragAndDropComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-drag-and-drop",
                    template: "<div\r\n  id=\"dropZone\"\r\n  [ngClass]=\"[hoveringWithFile === true ? 'hovering' : 'notHovering', summaryVisible === true ? 'summaryVisible': '']\"\r\n  (drop)=\"drop($event)\"\r\n  (dragleave)=\"dragLeave($event)\"\r\n  (dragover)=\"dragOver($event)\"\r\n>\r\n  <div *ngIf=\"!hoveringWithFile\" class=\"dropZone\">\r\n    <svg\r\n      xmlns=\"http://www.w3.org/2000/svg\"\r\n      width=\"43.5px\"\r\n      height=\"43.5px\"\r\n      viewBox=\"0 0 24 24\"\r\n    >\r\n      <path\r\n        d=\"M6 2c-1.1 0-1.99.9-1.99 2L4 20c0 1.1.89 2 1.99 2H18c1.1 0 2-.9 2-2V8l-6-6H6zm7 7V3.5L18.5 9H13z\"\r\n      />\r\n      <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n    </svg>\r\n    <h6>There are no files to upload</h6>\r\n    <span class=\"dropLabel\">\r\n      Drag and drop your files here or choose one from your computer\r\n    </span>\r\n    <dxc-button\r\n      (onClick)=\"fileInput.click()\"\r\n      mode=\"raised\"\r\n      label=\"Choose File\"\r\n    ></dxc-button>\r\n    <input\r\n      #fileInput\r\n      data-testid=\"fileInput\"\r\n      type=\"file\"\r\n      multiple=\"true\"\r\n      (change)=\"onFileInput($event)\"\r\n      style=\"display:none;\"\r\n    />\r\n  </div>\r\n  <div *ngIf=\"hoveringWithFile\" class=\"droppingZone dropZone\">\r\n    <span class=\"dropLabel\">Drop your file here</span>\r\n    <svg\r\n      xmlns=\"http://www.w3.org/2000/svg\"\r\n      width=\"74.5px\"\r\n      height=\"74.5px\"\r\n      viewBox=\"0 0 24 24\"\r\n      fill=\"#666666\"\r\n    >\r\n      <path fill=\"none\" d=\"M0 0h24v24H0z\" />\r\n      <path\r\n        d=\"M11 5v5.59H7.5l4.5 4.5 4.5-4.5H13V5h-2zm-5 9c0 3.31 2.69 6 6 6s6-2.69 6-6h-2c0 2.21-1.79 4-4 4s-4-1.79-4-4H6z\"\r\n      />\r\n    </svg>\r\n  </div>\r\n</div>\r\n",
                    styles: [":host{width:100%}:host.reduced{max-width:65%}:host .dropZone{display:flex;flex-direction:column;align-items:center;justify-content:center;min-height:400px;border-radius:4px}:host .summaryVisible{--border-color:var(--darkGrey, #666666);--border-weight:1px;--dash-size:8px;--gap-size:8px;background:linear-gradient(90deg,var(--border-color) 100%,transparent 100%) top left no-repeat,linear-gradient(90deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) top center repeat-x,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) top right no-repeat,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) top left no-repeat,linear-gradient(0deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) center left repeat-y,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) bottom left no-repeat,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) bottom left no-repeat,linear-gradient(90deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) bottom center repeat-x,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) bottom right no-repeat,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) top right no-repeat,linear-gradient(0deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) center right repeat-y,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) bottom right no-repeat;background-size:var(--dash-size) var(--border-weight),calc(var(--dash-size) + var(--gap-size)) var(--border-weight),var(--dash-size) var(--border-weight),var(--border-weight) var(--dash-size),var(--border-weight) calc(var(--dash-size) + var(--gap-size)),var(--border-weight) var(--dash-size);background-color:#0000000f}:host .droppingZone{--border-color:var(--darkGrey, #666666);--border-weight:1px;--dash-size:8px;--gap-size:8px;background:linear-gradient(90deg,var(--border-color) 100%,transparent 100%) top left no-repeat,linear-gradient(90deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) top center repeat-x,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) top right no-repeat,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) top left no-repeat,linear-gradient(0deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) center left repeat-y,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) bottom left no-repeat,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) bottom left no-repeat,linear-gradient(90deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) bottom center repeat-x,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) bottom right no-repeat,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) top right no-repeat,linear-gradient(0deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) center right repeat-y,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) bottom right no-repeat;background-size:var(--dash-size) var(--border-weight),calc(var(--dash-size) + var(--gap-size)) var(--border-weight),var(--dash-size) var(--border-weight),var(--border-weight) var(--dash-size),var(--border-weight) calc(var(--dash-size) + var(--gap-size)),var(--border-weight) var(--dash-size);background-color:#0000000f}:host h6{margin:20px 0 10px;font-size:20px}:host .dropLabel{font-style:italic;color:var(--darkGrey,#666);margin-bottom:20px}"]
                }] }
    ];
    DxcDragAndDropComponent.propDecorators = {
        onAddFile: [{ type: Output }],
        summaryVisible: [{ type: Input }],
        reduced: [{ type: HostBinding, args: ['class.reduced',] }]
    };
    return DxcDragAndDropComponent;
}());
export { DxcDragAndDropComponent };
if (false) {
    /** @type {?} */
    DxcDragAndDropComponent.prototype.hoveringWithFile;
    /** @type {?} */
    DxcDragAndDropComponent.prototype.onAddFile;
    /** @type {?} */
    DxcDragAndDropComponent.prototype.summaryVisible;
    /** @type {?} */
    DxcDragAndDropComponent.prototype.reduced;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWRyYWctYW5kLWRyb3AuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXVwbG9hZC9keGMtZHJhZy1hbmQtZHJvcC9keGMtZHJhZy1hbmQtZHJvcC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFFLE1BQU0sRUFBRSxXQUFXLEVBQWEsWUFBWSxFQUFFLEtBQUssRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUMvRjtJQUFBO1FBTUUscUJBQWdCLEdBQUcsS0FBSyxDQUFDO1FBQ2YsY0FBUyxHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUFDckMsbUJBQWMsR0FBRyxLQUFLLENBQUM7UUFDRixZQUFPLEdBQVksS0FBSyxDQUFDO0lBMkJ6RCxDQUFDOzs7O0lBekJRLDBDQUFROzs7SUFBZixjQUFtQixDQUFDOzs7O0lBRWIsNkNBQVc7OztJQUFsQjtRQUNFLElBQUksQ0FBQyxPQUFPLEdBQUcsSUFBSSxDQUFDLGNBQWMsQ0FBQztJQUNyQyxDQUFDOzs7OztJQUVELDBDQUFROzs7O0lBQVIsVUFBUyxLQUFLO1FBQ1osSUFBSSxDQUFDLGdCQUFnQixHQUFHLElBQUksQ0FBQztRQUM3QixLQUFLLENBQUMsY0FBYyxFQUFFLENBQUM7SUFDekIsQ0FBQzs7Ozs7SUFFRCwyQ0FBUzs7OztJQUFULFVBQVUsS0FBSztRQUNiLElBQUksQ0FBQyxnQkFBZ0IsR0FBRyxLQUFLLENBQUM7UUFDOUIsS0FBSyxDQUFDLGNBQWMsRUFBRSxDQUFDO0lBQ3pCLENBQUM7Ozs7O0lBRUQsc0NBQUk7Ozs7SUFBSixVQUFLLEtBQUs7UUFDUixJQUFJLENBQUMsZ0JBQWdCLEdBQUcsS0FBSyxDQUFDO1FBQzlCLElBQUksQ0FBQyxTQUFTLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxZQUFZLENBQUMsS0FBSyxDQUFDLENBQUM7UUFDOUMsS0FBSyxDQUFDLGNBQWMsRUFBRSxDQUFDO0lBQ3pCLENBQUM7Ozs7O0lBRUQsNkNBQVc7Ozs7SUFBWCxVQUFZLEtBQUs7UUFDZixJQUFJLENBQUMsU0FBUyxDQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsTUFBTSxDQUFDLEtBQUssQ0FBQyxDQUFDO0lBQzFDLENBQUM7O2dCQW5DRixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLG1CQUFtQjtvQkFDN0IsK3REQUFpRDs7aUJBRWxEOzs7NEJBR0UsTUFBTTtpQ0FDTixLQUFLOzBCQUNMLFdBQVcsU0FBQyxlQUFlOztJQTJCOUIsOEJBQUM7Q0FBQSxBQXBDRCxJQW9DQztTQS9CWSx1QkFBdUI7OztJQUNsQyxtREFBeUI7O0lBQ3pCLDRDQUE4Qzs7SUFDOUMsaURBQWdDOztJQUNoQywwQ0FBdUQiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIE91dHB1dCwgSG9zdEJpbmRpbmcsIE9uQ2hhbmdlcywgRXZlbnRFbWl0dGVyLCBJbnB1dCB9IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1kcmFnLWFuZC1kcm9wXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtZHJhZy1hbmQtZHJvcC5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW1wiLi9keGMtZHJhZy1hbmQtZHJvcC5jb21wb25lbnQuc2Nzc1wiXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjRHJhZ0FuZERyb3BDb21wb25lbnQgaW1wbGVtZW50cyBPbkNoYW5nZXMge1xyXG4gIGhvdmVyaW5nV2l0aEZpbGUgPSBmYWxzZTtcclxuICBAT3V0cHV0KCkgb25BZGRGaWxlID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQElucHV0KCkgc3VtbWFyeVZpc2libGUgPSBmYWxzZTtcclxuICBASG9zdEJpbmRpbmcoJ2NsYXNzLnJlZHVjZWQnKSByZWR1Y2VkOiBib29sZWFuID0gZmFsc2U7XHJcblxyXG4gIHB1YmxpYyBuZ09uSW5pdCgpIHt9XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcygpOiB2b2lkIHtcclxuICAgIHRoaXMucmVkdWNlZCA9IHRoaXMuc3VtbWFyeVZpc2libGU7XHJcbiAgfVxyXG5cclxuICBkcmFnT3ZlcihldmVudCkge1xyXG4gICAgdGhpcy5ob3ZlcmluZ1dpdGhGaWxlID0gdHJ1ZTtcclxuICAgIGV2ZW50LnByZXZlbnREZWZhdWx0KCk7XHJcbiAgfVxyXG5cclxuICBkcmFnTGVhdmUoZXZlbnQpIHtcclxuICAgIHRoaXMuaG92ZXJpbmdXaXRoRmlsZSA9IGZhbHNlO1xyXG4gICAgZXZlbnQucHJldmVudERlZmF1bHQoKTtcclxuICB9XHJcblxyXG4gIGRyb3AoZXZlbnQpIHtcclxuICAgIHRoaXMuaG92ZXJpbmdXaXRoRmlsZSA9IGZhbHNlO1xyXG4gICAgdGhpcy5vbkFkZEZpbGUuZW1pdChldmVudC5kYXRhVHJhbnNmZXIuZmlsZXMpO1xyXG4gICAgZXZlbnQucHJldmVudERlZmF1bHQoKTtcclxuICB9XHJcblxyXG4gIG9uRmlsZUlucHV0KGV2ZW50KSB7XHJcbiAgICB0aGlzLm9uQWRkRmlsZS5lbWl0KGV2ZW50LnRhcmdldC5maWxlcyk7XHJcbiAgfVxyXG59XHJcbiJdfQ==