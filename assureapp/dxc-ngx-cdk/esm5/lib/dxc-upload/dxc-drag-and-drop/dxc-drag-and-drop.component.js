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
                    template: "<div\r\n  id=\"dropZone\"\r\n  [ngClass]=\"[hoveringWithFile === true ? 'hovering' : 'notHovering', summaryVisible === true ? 'summaryVisible': '']\"\r\n  (drop)=\"drop($event)\"\r\n  (dragleave)=\"dragLeave($event)\"\r\n  (dragover)=\"dragOver($event)\"\r\n>\r\n  <div *ngIf=\"!hoveringWithFile\" class=\"dropZone\">\r\n    <svg\r\n      xmlns=\"http://www.w3.org/2000/svg\"\r\n      width=\"43.5px\"\r\n      height=\"43.5px\"\r\n      viewBox=\"0 0 24 24\"\r\n    >\r\n      <path\r\n        d=\"M6 2c-1.1 0-1.99.9-1.99 2L4 20c0 1.1.89 2 1.99 2H18c1.1 0 2-.9 2-2V8l-6-6H6zm7 7V3.5L18.5 9H13z\"\r\n      />\r\n      <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n    </svg>\r\n    <h6>There are no files to upload</h6>\r\n    <span class=\"dropLabel\">\r\n      Drag and drop your files here or choose one from your computer\r\n    </span>\r\n    <dxc-button\r\n      (onClick)=\"fileInput.click()\"\r\n      mode=\"raised\"\r\n      label=\"Choose File\"\r\n    ></dxc-button>\r\n    <input\r\n      #fileInput\r\n      type=\"file\"\r\n      multiple=\"true\"\r\n      (change)=\"onFileInput($event)\"\r\n      style=\"display:none;\"\r\n    />\r\n  </div>\r\n  <div *ngIf=\"hoveringWithFile\" class=\"droppingZone dropZone\">\r\n    <span class=\"dropLabel\">Drop your file here</span>\r\n    <svg\r\n      xmlns=\"http://www.w3.org/2000/svg\"\r\n      width=\"74.5px\"\r\n      height=\"74.5px\"\r\n      viewBox=\"0 0 24 24\"\r\n      fill=\"#666666\"\r\n    >\r\n      <path fill=\"none\" d=\"M0 0h24v24H0z\" />\r\n      <path\r\n        d=\"M11 5v5.59H7.5l4.5 4.5 4.5-4.5H13V5h-2zm-5 9c0 3.31 2.69 6 6 6s6-2.69 6-6h-2c0 2.21-1.79 4-4 4s-4-1.79-4-4H6z\"\r\n      />\r\n    </svg>\r\n  </div>\r\n</div>\r\n",
                    styles: [":host{width:100%}:host.reduced{max-width:65%}:host .dropZone{display:-webkit-box;display:flex;-webkit-box-orient:vertical;-webkit-box-direction:normal;flex-direction:column;-webkit-box-align:center;align-items:center;-webkit-box-pack:center;justify-content:center;min-height:400px;border-radius:4px}:host .summaryVisible{--border-color:var(--darkGrey);--border-weight:1px;--dash-size:8px;--gap-size:8px;background:-webkit-gradient(linear,left top,right top,color-stop(100%,var(--border-color)),to(transparent)) top left no-repeat,-webkit-gradient(linear,left top,right top,from(transparent),color-stop(var(--border-color)),color-stop(var(--border-color)),to(transparent)) top center repeat-x,-webkit-gradient(linear,left top,right top,color-stop(100%,var(--border-color)),to(transparent)) top right no-repeat,-webkit-gradient(linear,left bottom,left top,color-stop(100%,var(--border-color)),to(transparent)) top left no-repeat,-webkit-gradient(linear,left bottom,left top,from(transparent),color-stop(var(--border-color)),color-stop(var(--border-color)),to(transparent)) center left repeat-y,-webkit-gradient(linear,left bottom,left top,color-stop(100%,var(--border-color)),to(transparent)) bottom left no-repeat,-webkit-gradient(linear,left top,right top,color-stop(100%,var(--border-color)),to(transparent)) bottom left no-repeat,-webkit-gradient(linear,left top,right top,from(transparent),color-stop(var(--border-color)),color-stop(var(--border-color)),to(transparent)) bottom center repeat-x,-webkit-gradient(linear,left top,right top,color-stop(100%,var(--border-color)),to(transparent)) bottom right no-repeat,-webkit-gradient(linear,left bottom,left top,color-stop(100%,var(--border-color)),to(transparent)) top right no-repeat,-webkit-gradient(linear,left bottom,left top,from(transparent),color-stop(var(--border-color)),color-stop(var(--border-color)),to(transparent)) center right repeat-y,-webkit-gradient(linear,left bottom,left top,color-stop(100%,var(--border-color)),to(transparent)) bottom right no-repeat;background:linear-gradient(90deg,var(--border-color) 100%,transparent 100%) top left no-repeat,linear-gradient(90deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) top center repeat-x,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) top right no-repeat,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) top left no-repeat,linear-gradient(0deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) center left repeat-y,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) bottom left no-repeat,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) bottom left no-repeat,linear-gradient(90deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) bottom center repeat-x,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) bottom right no-repeat,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) top right no-repeat,linear-gradient(0deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) center right repeat-y,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) bottom right no-repeat;background-size:var(--dash-size) var(--border-weight),calc(var(--dash-size) + var(--gap-size)) var(--border-weight),var(--dash-size) var(--border-weight),var(--border-weight) var(--dash-size),var(--border-weight) calc(var(--dash-size) + var(--gap-size)),var(--border-weight) var(--dash-size);background-color:#0000000f}:host .droppingZone{--border-color:var(--darkGrey);--border-weight:1px;--dash-size:8px;--gap-size:8px;background:-webkit-gradient(linear,left top,right top,color-stop(100%,var(--border-color)),to(transparent)) top left no-repeat,-webkit-gradient(linear,left top,right top,from(transparent),color-stop(var(--border-color)),color-stop(var(--border-color)),to(transparent)) top center repeat-x,-webkit-gradient(linear,left top,right top,color-stop(100%,var(--border-color)),to(transparent)) top right no-repeat,-webkit-gradient(linear,left bottom,left top,color-stop(100%,var(--border-color)),to(transparent)) top left no-repeat,-webkit-gradient(linear,left bottom,left top,from(transparent),color-stop(var(--border-color)),color-stop(var(--border-color)),to(transparent)) center left repeat-y,-webkit-gradient(linear,left bottom,left top,color-stop(100%,var(--border-color)),to(transparent)) bottom left no-repeat,-webkit-gradient(linear,left top,right top,color-stop(100%,var(--border-color)),to(transparent)) bottom left no-repeat,-webkit-gradient(linear,left top,right top,from(transparent),color-stop(var(--border-color)),color-stop(var(--border-color)),to(transparent)) bottom center repeat-x,-webkit-gradient(linear,left top,right top,color-stop(100%,var(--border-color)),to(transparent)) bottom right no-repeat,-webkit-gradient(linear,left bottom,left top,color-stop(100%,var(--border-color)),to(transparent)) top right no-repeat,-webkit-gradient(linear,left bottom,left top,from(transparent),color-stop(var(--border-color)),color-stop(var(--border-color)),to(transparent)) center right repeat-y,-webkit-gradient(linear,left bottom,left top,color-stop(100%,var(--border-color)),to(transparent)) bottom right no-repeat;background:linear-gradient(90deg,var(--border-color) 100%,transparent 100%) top left no-repeat,linear-gradient(90deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) top center repeat-x,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) top right no-repeat,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) top left no-repeat,linear-gradient(0deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) center left repeat-y,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) bottom left no-repeat,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) bottom left no-repeat,linear-gradient(90deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) bottom center repeat-x,linear-gradient(90deg,var(--border-color) 100%,transparent 100%) bottom right no-repeat,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) top right no-repeat,linear-gradient(0deg,transparent calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2),var(--border-color) calc(var(--gap-size)/ 2 + var(--dash-size)),transparent calc(var(--gap-size)/ 2 + var(--dash-size))) center right repeat-y,linear-gradient(0deg,var(--border-color) 100%,transparent 100%) bottom right no-repeat;background-size:var(--dash-size) var(--border-weight),calc(var(--dash-size) + var(--gap-size)) var(--border-weight),var(--dash-size) var(--border-weight),var(--border-weight) var(--dash-size),var(--border-weight) calc(var(--dash-size) + var(--gap-size)),var(--border-weight) var(--dash-size);background-color:#0000000f}:host h6{margin:20px 0 10px;font-size:20px}:host .dropLabel{font-style:italic;color:var(--darkGrey);margin-bottom:20px}"]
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWRyYWctYW5kLWRyb3AuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vQGRpYWFzL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy11cGxvYWQvZHhjLWRyYWctYW5kLWRyb3AvZHhjLWRyYWctYW5kLWRyb3AuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLFNBQVMsRUFBRSxNQUFNLEVBQUUsV0FBVyxFQUFhLFlBQVksRUFBRSxLQUFLLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDL0Y7SUFBQTtRQU1FLHFCQUFnQixHQUFHLEtBQUssQ0FBQztRQUNmLGNBQVMsR0FBRyxJQUFJLFlBQVksRUFBTyxDQUFDO1FBQ3JDLG1CQUFjLEdBQUcsS0FBSyxDQUFDO1FBQ0YsWUFBTyxHQUFZLEtBQUssQ0FBQztJQTJCekQsQ0FBQzs7OztJQXpCUSwwQ0FBUTs7O0lBQWYsY0FBbUIsQ0FBQzs7OztJQUViLDZDQUFXOzs7SUFBbEI7UUFDRSxJQUFJLENBQUMsT0FBTyxHQUFHLElBQUksQ0FBQyxjQUFjLENBQUM7SUFDckMsQ0FBQzs7Ozs7SUFFRCwwQ0FBUTs7OztJQUFSLFVBQVMsS0FBSztRQUNaLElBQUksQ0FBQyxnQkFBZ0IsR0FBRyxJQUFJLENBQUM7UUFDN0IsS0FBSyxDQUFDLGNBQWMsRUFBRSxDQUFDO0lBQ3pCLENBQUM7Ozs7O0lBRUQsMkNBQVM7Ozs7SUFBVCxVQUFVLEtBQUs7UUFDYixJQUFJLENBQUMsZ0JBQWdCLEdBQUcsS0FBSyxDQUFDO1FBQzlCLEtBQUssQ0FBQyxjQUFjLEVBQUUsQ0FBQztJQUN6QixDQUFDOzs7OztJQUVELHNDQUFJOzs7O0lBQUosVUFBSyxLQUFLO1FBQ1IsSUFBSSxDQUFDLGdCQUFnQixHQUFHLEtBQUssQ0FBQztRQUM5QixJQUFJLENBQUMsU0FBUyxDQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsWUFBWSxDQUFDLEtBQUssQ0FBQyxDQUFDO1FBQzlDLEtBQUssQ0FBQyxjQUFjLEVBQUUsQ0FBQztJQUN6QixDQUFDOzs7OztJQUVELDZDQUFXOzs7O0lBQVgsVUFBWSxLQUFLO1FBQ2YsSUFBSSxDQUFDLFNBQVMsQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLE1BQU0sQ0FBQyxLQUFLLENBQUMsQ0FBQztJQUMxQyxDQUFDOztnQkFuQ0YsU0FBUyxTQUFDO29CQUNULFFBQVEsRUFBRSxtQkFBbUI7b0JBQzdCLDRyREFBaUQ7O2lCQUVsRDs7OzRCQUdFLE1BQU07aUNBQ04sS0FBSzswQkFDTCxXQUFXLFNBQUMsZUFBZTs7SUEyQjlCLDhCQUFDO0NBQUEsQUFwQ0QsSUFvQ0M7U0EvQlksdUJBQXVCOzs7SUFDbEMsbURBQXlCOztJQUN6Qiw0Q0FBOEM7O0lBQzlDLGlEQUFnQzs7SUFDaEMsMENBQXVEIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29tcG9uZW50LCBPdXRwdXQsIEhvc3RCaW5kaW5nLCBPbkNoYW5nZXMsIEV2ZW50RW1pdHRlciwgSW5wdXQgfSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtZHJhZy1hbmQtZHJvcFwiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLWRyYWctYW5kLWRyb3AuY29tcG9uZW50Lmh0bWxcIixcclxuICBzdHlsZVVybHM6IFtcIi4vZHhjLWRyYWctYW5kLWRyb3AuY29tcG9uZW50LnNjc3NcIl1cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y0RyYWdBbmREcm9wQ29tcG9uZW50IGltcGxlbWVudHMgT25DaGFuZ2VzIHtcclxuICBob3ZlcmluZ1dpdGhGaWxlID0gZmFsc2U7XHJcbiAgQE91dHB1dCgpIG9uQWRkRmlsZSA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBJbnB1dCgpIHN1bW1hcnlWaXNpYmxlID0gZmFsc2U7XHJcbiAgQEhvc3RCaW5kaW5nKCdjbGFzcy5yZWR1Y2VkJykgcmVkdWNlZDogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICBwdWJsaWMgbmdPbkluaXQoKSB7fVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoKTogdm9pZCB7XHJcbiAgICB0aGlzLnJlZHVjZWQgPSB0aGlzLnN1bW1hcnlWaXNpYmxlO1xyXG4gIH1cclxuXHJcbiAgZHJhZ092ZXIoZXZlbnQpIHtcclxuICAgIHRoaXMuaG92ZXJpbmdXaXRoRmlsZSA9IHRydWU7XHJcbiAgICBldmVudC5wcmV2ZW50RGVmYXVsdCgpO1xyXG4gIH1cclxuXHJcbiAgZHJhZ0xlYXZlKGV2ZW50KSB7XHJcbiAgICB0aGlzLmhvdmVyaW5nV2l0aEZpbGUgPSBmYWxzZTtcclxuICAgIGV2ZW50LnByZXZlbnREZWZhdWx0KCk7XHJcbiAgfVxyXG5cclxuICBkcm9wKGV2ZW50KSB7XHJcbiAgICB0aGlzLmhvdmVyaW5nV2l0aEZpbGUgPSBmYWxzZTtcclxuICAgIHRoaXMub25BZGRGaWxlLmVtaXQoZXZlbnQuZGF0YVRyYW5zZmVyLmZpbGVzKTtcclxuICAgIGV2ZW50LnByZXZlbnREZWZhdWx0KCk7XHJcbiAgfVxyXG5cclxuICBvbkZpbGVJbnB1dChldmVudCkge1xyXG4gICAgdGhpcy5vbkFkZEZpbGUuZW1pdChldmVudC50YXJnZXQuZmlsZXMpO1xyXG4gIH1cclxufVxyXG4iXX0=