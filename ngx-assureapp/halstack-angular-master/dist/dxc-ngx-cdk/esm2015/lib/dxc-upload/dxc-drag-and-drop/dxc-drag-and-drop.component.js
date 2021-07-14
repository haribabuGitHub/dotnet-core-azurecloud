import { coerceNumberProperty } from '@angular/cdk/coercion';
import { Component, Output, HostBinding, EventEmitter, Input, } from "@angular/core";
export class DxcDragAndDropComponent {
    constructor() {
        this.hoveringWithFile = false;
        this.onAddFile = new EventEmitter();
        this.summaryVisible = false;
        this.reduced = false;
    }
    get tabIndexValue() {
        return this._tabIndexValue;
    }
    set tabIndexValue(value) {
        this._tabIndexValue = coerceNumberProperty(value);
    }
    ngOnInit() { }
    ngOnChanges() {
        this.reduced = this.summaryVisible;
    }
    dragOver(event) {
        this.hoveringWithFile = true;
        event.preventDefault();
    }
    dragLeave(event) {
        this.hoveringWithFile = false;
        event.preventDefault();
    }
    drop(event) {
        this.hoveringWithFile = false;
        this.onAddFile.emit(event.dataTransfer.files);
        event.preventDefault();
    }
    onFileInput(event) {
        this.onAddFile.emit(event.target.files);
    }
}
DxcDragAndDropComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-drag-and-drop",
                template: "<div\r\n  id=\"dropZone\"\r\n  [ngClass]=\"[\r\n    hoveringWithFile === true ? 'hovering' : 'notHovering',\r\n    summaryVisible === true ? 'summaryVisible' : ''\r\n  ]\"\r\n  (drop)=\"drop($event)\"\r\n  (dragleave)=\"dragLeave($event)\"\r\n  (dragover)=\"dragOver($event)\"\r\n>\r\n  <div *ngIf=\"!hoveringWithFile\" class=\"dropZone\">\r\n    <svg\r\n      xmlns=\"http://www.w3.org/2000/svg\"\r\n      width=\"43.5px\"\r\n      height=\"43.5px\"\r\n      viewBox=\"0 0 24 24\"\r\n    >\r\n      <path\r\n        d=\"M6 2c-1.1 0-1.99.9-1.99 2L4 20c0 1.1.89 2 1.99 2H18c1.1 0 2-.9 2-2V8l-6-6H6zm7 7V3.5L18.5 9H13z\"\r\n      />\r\n      <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n    </svg>\r\n    <h6>There are no files to upload</h6>\r\n    <span class=\"dropLabel\">\r\n      Drag and drop your files here or choose one from your computer\r\n    </span>\r\n    <dxc-button\r\n      (onClick)=\"fileInput.click()\"\r\n      mode=\"primary\"\r\n      label=\"Choose File\"\r\n      [tabIndexValue]=\"tabIndexValue\"\r\n    ></dxc-button>\r\n    <input\r\n      #fileInput\r\n      data-testid=\"fileInput\"\r\n      type=\"file\"\r\n      multiple=\"true\"\r\n      (change)=\"onFileInput($event)\"\r\n      style=\"display: none\"\r\n    />\r\n  </div>\r\n  <div *ngIf=\"hoveringWithFile\" class=\"droppingZone dropZone\">\r\n    <span class=\"dropLabel\">Drop your file here</span>\r\n    <svg\r\n      xmlns=\"http://www.w3.org/2000/svg\"\r\n      width=\"74.5px\"\r\n      height=\"74.5px\"\r\n      viewBox=\"0 0 24 24\"\r\n      fill=\"#666666\"\r\n    >\r\n      <path fill=\"none\" d=\"M0 0h24v24H0z\" />\r\n      <path\r\n        d=\"M11 5v5.59H7.5l4.5 4.5 4.5-4.5H13V5h-2zm-5 9c0 3.31 2.69 6 6 6s6-2.69 6-6h-2c0 2.21-1.79 4-4 4s-4-1.79-4-4H6z\"\r\n      />\r\n    </svg>\r\n  </div>\r\n</div>\r\n",
                styles: [":host{width:100%}:host.reduced{max-width:65%}:host .dropZone{align-items:center;border-radius:4px;display:flex;flex-direction:column;justify-content:center;min-height:400px}:host .droppingZone,:host .summaryVisible{--border-color:#666;--border-weight:1px;--dash-size:8px;--gap-size:8px;background:linear-gradient(90deg,var(--border-color) 100%,transparent 0) 0 0 no-repeat,linear-gradient(90deg,transparent calc(var(--gap-size)/2),var(--border-color) calc(var(--gap-size)/2),var(--border-color) calc(var(--gap-size)/2 + var(--dash-size)),transparent calc(var(--gap-size)/2 + var(--dash-size))) top repeat-x,linear-gradient(90deg,var(--border-color) 100%,transparent 0) 100% 0 no-repeat,linear-gradient(0deg,var(--border-color) 100%,transparent 0) 0 0 no-repeat,linear-gradient(0deg,transparent calc(var(--gap-size)/2),var(--border-color) calc(var(--gap-size)/2),var(--border-color) calc(var(--gap-size)/2 + var(--dash-size)),transparent calc(var(--gap-size)/2 + var(--dash-size))) 0 repeat-y,linear-gradient(0deg,var(--border-color) 100%,transparent 0) 0 100% no-repeat,linear-gradient(90deg,var(--border-color) 100%,transparent 0) 0 100% no-repeat,linear-gradient(90deg,transparent calc(var(--gap-size)/2),var(--border-color) calc(var(--gap-size)/2),var(--border-color) calc(var(--gap-size)/2 + var(--dash-size)),transparent calc(var(--gap-size)/2 + var(--dash-size))) bottom repeat-x,linear-gradient(90deg,var(--border-color) 100%,transparent 0) 100% 100% no-repeat,linear-gradient(0deg,var(--border-color) 100%,transparent 0) 100% 0 no-repeat,linear-gradient(0deg,transparent calc(var(--gap-size)/2),var(--border-color) calc(var(--gap-size)/2),var(--border-color) calc(var(--gap-size)/2 + var(--dash-size)),transparent calc(var(--gap-size)/2 + var(--dash-size))) 100% repeat-y,linear-gradient(0deg,var(--border-color) 100%,transparent 0) 100% 100% no-repeat;background-color:var(--upload-backgroundDragColor);background-size:var(--dash-size) var(--border-weight),calc(var(--dash-size) + var(--gap-size)) var(--border-weight),var(--dash-size) var(--border-weight),var(--border-weight) var(--dash-size),var(--border-weight) calc(var(--dash-size) + var(--gap-size)),var(--border-weight) var(--dash-size)}:host h6{font-size:20px;margin:20px 0 10px}:host .dropLabel,:host h6{font-family:var(--fontFamily)}:host .dropLabel{color:var(--upload-fontColor)!important;font-style:italic;margin-bottom:20px}"]
            },] }
];
DxcDragAndDropComponent.propDecorators = {
    onAddFile: [{ type: Output }],
    summaryVisible: [{ type: Input }],
    tabIndexValue: [{ type: Input }],
    reduced: [{ type: HostBinding, args: ["class.reduced",] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWRyYWctYW5kLWRyb3AuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6IkM6L1Byb2plY3QvQXNzdXJlQ2xhaW1zRGV2L0Fzc3VyZUNsYWltc0Rldi9uZ3gtYXNzdXJlYXBwL2hhbHN0YWNrLWFuZ3VsYXItbWFzdGVyL3Byb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy8iLCJzb3VyY2VzIjpbImxpYi9keGMtdXBsb2FkL2R4Yy1kcmFnLWFuZC1kcm9wL2R4Yy1kcmFnLWFuZC1kcm9wLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiQUFBQSxPQUFPLEVBQUUsb0JBQW9CLEVBQUUsTUFBTSx1QkFBdUIsQ0FBQztBQUM3RCxPQUFPLEVBQ0wsU0FBUyxFQUNULE1BQU0sRUFDTixXQUFXLEVBRVgsWUFBWSxFQUNaLEtBQUssR0FDTixNQUFNLGVBQWUsQ0FBQztBQU12QixNQUFNLE9BQU8sdUJBQXVCO0lBTHBDO1FBTUUscUJBQWdCLEdBQUcsS0FBSyxDQUFDO1FBQ2YsY0FBUyxHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUFDckMsbUJBQWMsR0FBRyxLQUFLLENBQUM7UUFTRixZQUFPLEdBQVksS0FBSyxDQUFDO0lBMkJ6RCxDQUFDO0lBbkNDLElBQ0ksYUFBYTtRQUNmLE9BQU8sSUFBSSxDQUFDLGNBQWMsQ0FBQztJQUM3QixDQUFDO0lBQ0QsSUFBSSxhQUFhLENBQUMsS0FBYTtRQUM3QixJQUFJLENBQUMsY0FBYyxHQUFHLG9CQUFvQixDQUFDLEtBQUssQ0FBQyxDQUFDO0lBQ3BELENBQUM7SUFJTSxRQUFRLEtBQUksQ0FBQztJQUViLFdBQVc7UUFDaEIsSUFBSSxDQUFDLE9BQU8sR0FBRyxJQUFJLENBQUMsY0FBYyxDQUFDO0lBQ3JDLENBQUM7SUFFRCxRQUFRLENBQUMsS0FBSztRQUNaLElBQUksQ0FBQyxnQkFBZ0IsR0FBRyxJQUFJLENBQUM7UUFDN0IsS0FBSyxDQUFDLGNBQWMsRUFBRSxDQUFDO0lBQ3pCLENBQUM7SUFFRCxTQUFTLENBQUMsS0FBSztRQUNiLElBQUksQ0FBQyxnQkFBZ0IsR0FBRyxLQUFLLENBQUM7UUFDOUIsS0FBSyxDQUFDLGNBQWMsRUFBRSxDQUFDO0lBQ3pCLENBQUM7SUFFRCxJQUFJLENBQUMsS0FBSztRQUNSLElBQUksQ0FBQyxnQkFBZ0IsR0FBRyxLQUFLLENBQUM7UUFDOUIsSUFBSSxDQUFDLFNBQVMsQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLFlBQVksQ0FBQyxLQUFLLENBQUMsQ0FBQztRQUM5QyxLQUFLLENBQUMsY0FBYyxFQUFFLENBQUM7SUFDekIsQ0FBQztJQUVELFdBQVcsQ0FBQyxLQUFLO1FBQ2YsSUFBSSxDQUFDLFNBQVMsQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLE1BQU0sQ0FBQyxLQUFLLENBQUMsQ0FBQztJQUMxQyxDQUFDOzs7WUEzQ0YsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxtQkFBbUI7Z0JBQzdCLGl5REFBaUQ7O2FBRWxEOzs7d0JBR0UsTUFBTTs2QkFDTixLQUFLOzRCQUNMLEtBQUs7c0JBUUwsV0FBVyxTQUFDLGVBQWUiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBjb2VyY2VOdW1iZXJQcm9wZXJ0eSB9IGZyb20gJ0Bhbmd1bGFyL2Nkay9jb2VyY2lvbic7XHJcbmltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIE91dHB1dCxcclxuICBIb3N0QmluZGluZyxcclxuICBPbkNoYW5nZXMsXHJcbiAgRXZlbnRFbWl0dGVyLFxyXG4gIElucHV0LFxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1kcmFnLWFuZC1kcm9wXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtZHJhZy1hbmQtZHJvcC5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW1wiLi9keGMtZHJhZy1hbmQtZHJvcC5jb21wb25lbnQuc2Nzc1wiXSxcclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y0RyYWdBbmREcm9wQ29tcG9uZW50IGltcGxlbWVudHMgT25DaGFuZ2VzIHtcclxuICBob3ZlcmluZ1dpdGhGaWxlID0gZmFsc2U7XHJcbiAgQE91dHB1dCgpIG9uQWRkRmlsZSA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBJbnB1dCgpIHN1bW1hcnlWaXNpYmxlID0gZmFsc2U7XHJcbiAgQElucHV0KClcclxuICBnZXQgdGFiSW5kZXhWYWx1ZSgpOiBudW1iZXIge1xyXG4gICAgcmV0dXJuIHRoaXMuX3RhYkluZGV4VmFsdWU7XHJcbiAgfVxyXG4gIHNldCB0YWJJbmRleFZhbHVlKHZhbHVlOiBudW1iZXIpIHtcclxuICAgIHRoaXMuX3RhYkluZGV4VmFsdWUgPSBjb2VyY2VOdW1iZXJQcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX3RhYkluZGV4VmFsdWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MucmVkdWNlZFwiKSByZWR1Y2VkOiBib29sZWFuID0gZmFsc2U7XHJcblxyXG4gIHB1YmxpYyBuZ09uSW5pdCgpIHt9XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcygpOiB2b2lkIHtcclxuICAgIHRoaXMucmVkdWNlZCA9IHRoaXMuc3VtbWFyeVZpc2libGU7XHJcbiAgfVxyXG5cclxuICBkcmFnT3ZlcihldmVudCkge1xyXG4gICAgdGhpcy5ob3ZlcmluZ1dpdGhGaWxlID0gdHJ1ZTtcclxuICAgIGV2ZW50LnByZXZlbnREZWZhdWx0KCk7XHJcbiAgfVxyXG5cclxuICBkcmFnTGVhdmUoZXZlbnQpIHtcclxuICAgIHRoaXMuaG92ZXJpbmdXaXRoRmlsZSA9IGZhbHNlO1xyXG4gICAgZXZlbnQucHJldmVudERlZmF1bHQoKTtcclxuICB9XHJcblxyXG4gIGRyb3AoZXZlbnQpIHtcclxuICAgIHRoaXMuaG92ZXJpbmdXaXRoRmlsZSA9IGZhbHNlO1xyXG4gICAgdGhpcy5vbkFkZEZpbGUuZW1pdChldmVudC5kYXRhVHJhbnNmZXIuZmlsZXMpO1xyXG4gICAgZXZlbnQucHJldmVudERlZmF1bHQoKTtcclxuICB9XHJcblxyXG4gIG9uRmlsZUlucHV0KGV2ZW50KSB7XHJcbiAgICB0aGlzLm9uQWRkRmlsZS5lbWl0KGV2ZW50LnRhcmdldC5maWxlcyk7XHJcbiAgfVxyXG59XHJcbiJdfQ==