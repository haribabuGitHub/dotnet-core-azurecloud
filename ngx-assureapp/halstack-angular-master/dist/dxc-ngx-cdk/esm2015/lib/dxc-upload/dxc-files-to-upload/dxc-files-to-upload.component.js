import { coerceNumberProperty } from '@angular/cdk/coercion';
import { Component, Input, Output, EventEmitter, HostBinding, } from "@angular/core";
export class DxcFilesToUploadComponent {
    constructor() {
        this.onAddFile = new EventEmitter();
        this.upload = new EventEmitter();
        this.summaryVisible = false;
        this.reduced = false;
        this.overlay = false;
    }
    get tabIndexValue() {
        return this._tabIndexValue;
    }
    set tabIndexValue(value) {
        this._tabIndexValue = coerceNumberProperty(value);
    }
    ngOnChanges() {
        this.reduced = this.summaryVisible;
    }
    dragOver(event) {
        event.preventDefault();
        event.stopPropagation();
    }
    dragLeave(event) {
        event.preventDefault();
        event.stopPropagation();
        this.overlay = false;
    }
    addFiles(event) {
        this.onAddFile.emit(event);
    }
    drop(event) {
        this.onAddFile.emit(event.dataTransfer.files);
        event.preventDefault();
        this.overlay = false;
    }
    showOverlay() {
        this.overlay = true;
    }
    handleUploadEvent() {
        this.upload.emit("upload");
    }
}
DxcFilesToUploadComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-files-to-upload",
                template: "<div\r\n  *ngIf=\"overlay\"\r\n  class=\"dropOverlay\"\r\n  (drop)=\"drop($event)\"\r\n  (dragleave)=\"dragLeave($event)\"\r\n  (dragover)=\"dragOver($event)\"\r\n></div>\r\n<dxc-files-preview\r\n  [ngClass]=\"[summaryVisible === true ? 'summaryVisible' : '']\"\r\n  *ngIf=\"filesToUpload\"\r\n  (showOverlay)=\"showOverlay()\"\r\n  [filesList]=\"filesToUpload\"\r\n  [tabIndexValue]=\"tabIndexValue\"\r\n></dxc-files-preview>\r\n<dxc-upload-buttons\r\n  *ngIf=\"filesToUpload\"\r\n  (showOverlay)=\"showOverlay()\"\r\n  (onAddFile)=\"addFiles($event)\"\r\n  (upload)=\"handleUploadEvent()\"\r\n  [tabIndexValue]=\"tabIndexValue\"\r\n></dxc-upload-buttons>\r\n",
                styles: [":host{display:block;height:400px;max-width:inherit;width:100%}:host.reduced{max-width:65%}:host .dropOverlay{background-color:transparent;height:400px;position:fixed;width:100%;z-index:100}"]
            },] }
];
DxcFilesToUploadComponent.propDecorators = {
    filesToUpload: [{ type: Input }],
    onAddFile: [{ type: Output }],
    upload: [{ type: Output }],
    summaryVisible: [{ type: Input }],
    tabIndexValue: [{ type: Input }],
    reduced: [{ type: HostBinding, args: ["class.reduced",] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWZpbGVzLXRvLXVwbG9hZC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290IjoiQzovUHJvamVjdC9Bc3N1cmVDbGFpbXNEZXYvQXNzdXJlQ2xhaW1zRGV2L25neC1hc3N1cmVhcHAvaGFsc3RhY2stYW5ndWxhci1tYXN0ZXIvcHJvamVjdHMvZHhjLW5neC1jZGsvc3JjLyIsInNvdXJjZXMiOlsibGliL2R4Yy11cGxvYWQvZHhjLWZpbGVzLXRvLXVwbG9hZC9keGMtZmlsZXMtdG8tdXBsb2FkLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiQUFBQSxPQUFPLEVBQUUsb0JBQW9CLEVBQUUsTUFBTSx1QkFBdUIsQ0FBQztBQUM3RCxPQUFPLEVBQ0wsU0FBUyxFQUNULEtBQUssRUFDTCxNQUFNLEVBQ04sWUFBWSxFQUNaLFdBQVcsR0FDWixNQUFNLGVBQWUsQ0FBQztBQU12QixNQUFNLE9BQU8seUJBQXlCO0lBTHRDO1FBT1ksY0FBUyxHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUFDcEMsV0FBTSxHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUFDbEMsbUJBQWMsR0FBRyxLQUFLLENBQUM7UUFTRixZQUFPLEdBQVksS0FBSyxDQUFDO1FBRXZELFlBQU8sR0FBRyxLQUFLLENBQUM7SUFrQ2xCLENBQUM7SUE1Q0MsSUFDSSxhQUFhO1FBQ2YsT0FBTyxJQUFJLENBQUMsY0FBYyxDQUFDO0lBQzdCLENBQUM7SUFDRCxJQUFJLGFBQWEsQ0FBQyxLQUFhO1FBQzdCLElBQUksQ0FBQyxjQUFjLEdBQUcsb0JBQW9CLENBQUMsS0FBSyxDQUFDLENBQUM7SUFDcEQsQ0FBQztJQU1NLFdBQVc7UUFDaEIsSUFBSSxDQUFDLE9BQU8sR0FBRyxJQUFJLENBQUMsY0FBYyxDQUFDO0lBQ3JDLENBQUM7SUFFRCxRQUFRLENBQUMsS0FBSztRQUNaLEtBQUssQ0FBQyxjQUFjLEVBQUUsQ0FBQztRQUN2QixLQUFLLENBQUMsZUFBZSxFQUFFLENBQUM7SUFDMUIsQ0FBQztJQUVELFNBQVMsQ0FBQyxLQUFLO1FBQ2IsS0FBSyxDQUFDLGNBQWMsRUFBRSxDQUFDO1FBQ3ZCLEtBQUssQ0FBQyxlQUFlLEVBQUUsQ0FBQztRQUN4QixJQUFJLENBQUMsT0FBTyxHQUFHLEtBQUssQ0FBQztJQUN2QixDQUFDO0lBRUQsUUFBUSxDQUFDLEtBQUs7UUFDWixJQUFJLENBQUMsU0FBUyxDQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsQ0FBQztJQUM3QixDQUFDO0lBRUQsSUFBSSxDQUFDLEtBQUs7UUFDUixJQUFJLENBQUMsU0FBUyxDQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsWUFBWSxDQUFDLEtBQUssQ0FBQyxDQUFDO1FBQzlDLEtBQUssQ0FBQyxjQUFjLEVBQUUsQ0FBQztRQUN2QixJQUFJLENBQUMsT0FBTyxHQUFHLEtBQUssQ0FBQztJQUN2QixDQUFDO0lBRUQsV0FBVztRQUNULElBQUksQ0FBQyxPQUFPLEdBQUcsSUFBSSxDQUFDO0lBQ3RCLENBQUM7SUFFRCxpQkFBaUI7UUFDZixJQUFJLENBQUMsTUFBTSxDQUFDLElBQUksQ0FBQyxRQUFRLENBQUMsQ0FBQztJQUM3QixDQUFDOzs7WUFyREYsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxxQkFBcUI7Z0JBQy9CLGdxQkFBbUQ7O2FBRXBEOzs7NEJBRUUsS0FBSzt3QkFDTCxNQUFNO3FCQUNOLE1BQU07NkJBQ04sS0FBSzs0QkFDTCxLQUFLO3NCQVFMLFdBQVcsU0FBQyxlQUFlIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgY29lcmNlTnVtYmVyUHJvcGVydHkgfSBmcm9tICdAYW5ndWxhci9jZGsvY29lcmNpb24nO1xyXG5pbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBJbnB1dCxcclxuICBPdXRwdXQsXHJcbiAgRXZlbnRFbWl0dGVyLFxyXG4gIEhvc3RCaW5kaW5nLFxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1maWxlcy10by11cGxvYWRcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy1maWxlcy10by11cGxvYWQuY29tcG9uZW50Lmh0bWxcIixcclxuICBzdHlsZVVybHM6IFtcIi4vZHhjLWZpbGVzLXRvLXVwbG9hZC5jb21wb25lbnQuc2Nzc1wiXSxcclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y0ZpbGVzVG9VcGxvYWRDb21wb25lbnQge1xyXG4gIEBJbnB1dCgpIGZpbGVzVG9VcGxvYWQ7XHJcbiAgQE91dHB1dCgpIG9uQWRkRmlsZSA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSB1cGxvYWQgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBASW5wdXQoKSBzdW1tYXJ5VmlzaWJsZSA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHRhYkluZGV4VmFsdWUoKTogbnVtYmVyIHtcclxuICAgIHJldHVybiB0aGlzLl90YWJJbmRleFZhbHVlO1xyXG4gIH1cclxuICBzZXQgdGFiSW5kZXhWYWx1ZSh2YWx1ZTogbnVtYmVyKSB7XHJcbiAgICB0aGlzLl90YWJJbmRleFZhbHVlID0gY29lcmNlTnVtYmVyUHJvcGVydHkodmFsdWUpO1xyXG4gIH1cclxuICBwcml2YXRlIF90YWJJbmRleFZhbHVlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLnJlZHVjZWRcIikgcmVkdWNlZDogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICBvdmVybGF5ID0gZmFsc2U7XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcygpOiB2b2lkIHtcclxuICAgIHRoaXMucmVkdWNlZCA9IHRoaXMuc3VtbWFyeVZpc2libGU7XHJcbiAgfVxyXG5cclxuICBkcmFnT3ZlcihldmVudCkge1xyXG4gICAgZXZlbnQucHJldmVudERlZmF1bHQoKTtcclxuICAgIGV2ZW50LnN0b3BQcm9wYWdhdGlvbigpO1xyXG4gIH1cclxuXHJcbiAgZHJhZ0xlYXZlKGV2ZW50KSB7XHJcbiAgICBldmVudC5wcmV2ZW50RGVmYXVsdCgpO1xyXG4gICAgZXZlbnQuc3RvcFByb3BhZ2F0aW9uKCk7XHJcbiAgICB0aGlzLm92ZXJsYXkgPSBmYWxzZTtcclxuICB9XHJcblxyXG4gIGFkZEZpbGVzKGV2ZW50KSB7XHJcbiAgICB0aGlzLm9uQWRkRmlsZS5lbWl0KGV2ZW50KTtcclxuICB9XHJcblxyXG4gIGRyb3AoZXZlbnQpIHtcclxuICAgIHRoaXMub25BZGRGaWxlLmVtaXQoZXZlbnQuZGF0YVRyYW5zZmVyLmZpbGVzKTtcclxuICAgIGV2ZW50LnByZXZlbnREZWZhdWx0KCk7XHJcbiAgICB0aGlzLm92ZXJsYXkgPSBmYWxzZTtcclxuICB9XHJcblxyXG4gIHNob3dPdmVybGF5KCkge1xyXG4gICAgdGhpcy5vdmVybGF5ID0gdHJ1ZTtcclxuICB9XHJcblxyXG4gIGhhbmRsZVVwbG9hZEV2ZW50KCkge1xyXG4gICAgdGhpcy51cGxvYWQuZW1pdChcInVwbG9hZFwiKTtcclxuICB9XHJcbn1cclxuIl19