import { Component, Output, EventEmitter, Input } from "@angular/core";
import { coerceNumberProperty } from '@angular/cdk/coercion';
export class DxcFilesPreviewComponent {
    constructor() {
        this.showOverlay = new EventEmitter();
    }
    get tabIndexValue() {
        return this._tabIndexValue;
    }
    set tabIndexValue(value) {
        this._tabIndexValue = coerceNumberProperty(value);
    }
    ngOnInit() { }
    dragEnter(event) {
        event.preventDefault();
        event.stopPropagation();
        this.showOverlay.emit(true);
    }
}
DxcFilesPreviewComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-files-preview",
                template: "<div class=\"previewContainer\" (dragenter)=\"dragEnter($event)\">\r\n  <div *ngFor=\"let file of filesList\">\r\n    <dxc-file-preview [file]=\"file\" [tabIndexValue]=\"tabIndexValue\"></dxc-file-preview>\r\n  </div>\r\n</div>\r\n",
                styles: [":host{display:block;height:327px;width:inherit}:host ::-webkit-scrollbar{width:3px}:host ::-webkit-scrollbar-track{background-color:var(--upload-scrollBarTrackColor);border-radius:3px}:host ::-webkit-scrollbar-thumb{background-color:var(--upload-scrollBarThumbColor);border-radius:3px}:host .previewContainer{display:block;height:287px;overflow-y:auto;padding:20px}"]
            },] }
];
DxcFilesPreviewComponent.propDecorators = {
    showOverlay: [{ type: Output }],
    filesList: [{ type: Input }],
    tabIndexValue: [{ type: Input }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWZpbGVzLXByZXZpZXcuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6IkM6L1Byb2plY3QvQXNzdXJlQ2xhaW1zRGV2L0Fzc3VyZUNsYWltc0Rldi9uZ3gtYXNzdXJlYXBwL2hhbHN0YWNrLWFuZ3VsYXItbWFzdGVyL3Byb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy8iLCJzb3VyY2VzIjpbImxpYi9keGMtdXBsb2FkL2R4Yy1maWxlcy10by11cGxvYWQvZHhjLWZpbGVzLXByZXZpZXcvZHhjLWZpbGVzLXByZXZpZXcuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxLQUFLLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDdkUsT0FBTyxFQUFFLG9CQUFvQixFQUFFLE1BQU0sdUJBQXVCLENBQUM7QUFNN0QsTUFBTSxPQUFPLHdCQUF3QjtJQUxyQztRQU1ZLGdCQUFXLEdBQUcsSUFBSSxZQUFZLEVBQU8sQ0FBQztJQWtCbEQsQ0FBQztJQWhCQyxJQUNJLGFBQWE7UUFDZixPQUFPLElBQUksQ0FBQyxjQUFjLENBQUM7SUFDN0IsQ0FBQztJQUNELElBQUksYUFBYSxDQUFDLEtBQWE7UUFDN0IsSUFBSSxDQUFDLGNBQWMsR0FBRyxvQkFBb0IsQ0FBQyxLQUFLLENBQUMsQ0FBQztJQUNwRCxDQUFDO0lBR00sUUFBUSxLQUFJLENBQUM7SUFFcEIsU0FBUyxDQUFDLEtBQUs7UUFDYixLQUFLLENBQUMsY0FBYyxFQUFFLENBQUM7UUFDdkIsS0FBSyxDQUFDLGVBQWUsRUFBRSxDQUFDO1FBQ3hCLElBQUksQ0FBQyxXQUFXLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBQyxDQUFDO0lBQzlCLENBQUM7OztZQXZCRixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLG1CQUFtQjtnQkFDN0IsbVBBQWlEOzthQUVsRDs7OzBCQUVFLE1BQU07d0JBQ04sS0FBSzs0QkFDTCxLQUFLIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29tcG9uZW50LCBPdXRwdXQsIEV2ZW50RW1pdHRlciwgSW5wdXQgfSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBjb2VyY2VOdW1iZXJQcm9wZXJ0eSB9IGZyb20gJ0Bhbmd1bGFyL2Nkay9jb2VyY2lvbic7XHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1maWxlcy1wcmV2aWV3XCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtZmlsZXMtcHJldmlldy5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW1wiLi9keGMtZmlsZXMtcHJldmlldy5jb21wb25lbnQuc2Nzc1wiXSxcclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y0ZpbGVzUHJldmlld0NvbXBvbmVudCB7XHJcbiAgQE91dHB1dCgpIHNob3dPdmVybGF5ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQElucHV0KCkgZmlsZXNMaXN0O1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHRhYkluZGV4VmFsdWUoKTogbnVtYmVyIHtcclxuICAgIHJldHVybiB0aGlzLl90YWJJbmRleFZhbHVlO1xyXG4gIH1cclxuICBzZXQgdGFiSW5kZXhWYWx1ZSh2YWx1ZTogbnVtYmVyKSB7XHJcbiAgICB0aGlzLl90YWJJbmRleFZhbHVlID0gY29lcmNlTnVtYmVyUHJvcGVydHkodmFsdWUpO1xyXG4gIH1cclxuICBwcml2YXRlIF90YWJJbmRleFZhbHVlO1xyXG5cclxuICBwdWJsaWMgbmdPbkluaXQoKSB7fVxyXG5cclxuICBkcmFnRW50ZXIoZXZlbnQpIHtcclxuICAgIGV2ZW50LnByZXZlbnREZWZhdWx0KCk7XHJcbiAgICBldmVudC5zdG9wUHJvcGFnYXRpb24oKTtcclxuICAgIHRoaXMuc2hvd092ZXJsYXkuZW1pdCh0cnVlKTtcclxuICB9XHJcbn1cclxuIl19