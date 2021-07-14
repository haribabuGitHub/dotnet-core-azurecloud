import { Component, Input } from "@angular/core";
import { coerceNumberProperty } from '@angular/cdk/coercion';
export class DxcFilePreviewComponent {
    constructor() {
        this.fileFormat = "default";
    }
    get tabIndexValue() {
        return this._tabIndexValue;
    }
    set tabIndexValue(value) {
        this._tabIndexValue = coerceNumberProperty(value);
    }
    ngOnInit() {
        if (this.file.format.includes("image")) {
            this.fileFormat = "image";
        }
        else if (this.file.format.includes("video")) {
            this.fileFormat = "video";
        }
        else if (this.file.format.includes("audio")) {
            this.fileFormat = "audio";
        }
    }
    onCloseHandler() {
        this.file.removeFile();
    }
}
DxcFilePreviewComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-file-preview",
                template: "<div class=\"info\">\r\n  <div class=\"previewImage\" *ngIf=\"!file.image\">\r\n    <svg\r\n      xmlns=\"http://www.w3.org/2000/svg\"\r\n      width=\"52\"\r\n      height=\"52\"\r\n      viewBox=\"0 0 24 24\"\r\n      *ngIf=\"fileFormat == 'default'\"\r\n    >\r\n      <path fill=\"none\" d=\"M0 0h24v24H0V0z\" />\r\n      <path\r\n        d=\"M14 2H6c-1.1 0-1.99.9-1.99 2L4 20c0 1.1.89 2 1.99 2H18c1.1 0 2-.9 2-2V8l-6-6zM6 20V4h7v5h5v11H6z\"\r\n      />\r\n    </svg>\r\n    <svg\r\n      xmlns=\"http://www.w3.org/2000/svg\"\r\n      width=\"52\"\r\n      height=\"52\"\r\n      viewBox=\"0 0 24 24\"\r\n      *ngIf=\"fileFormat == 'image'\"\r\n    >\r\n      <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n      <path\r\n        d=\"M21 19V5c0-1.1-.9-2-2-2H5c-1.1 0-2 .9-2 2v14c0 1.1.9 2 2 2h14c1.1 0 2-.9 2-2zM8.5 13.5l2.5 3.01L14.5 12l4.5 6H5l3.5-4.5z\"\r\n      />\r\n    </svg>\r\n    <svg\r\n      xmlns=\"http://www.w3.org/2000/svg\"\r\n      width=\"52\"\r\n      height=\"52\"\r\n      viewBox=\"0 0 24 24\"\r\n      *ngIf=\"fileFormat == 'video'\"\r\n    >\r\n      <path\r\n        d=\"M18 4l2 4h-3l-2-4h-2l2 4h-3l-2-4H8l2 4H7L5 4H4c-1.1 0-1.99.9-1.99 2L2 18c0 1.1.9 2 2 2h16c1.1 0 2-.9 2-2V4h-4z\"\r\n      />\r\n      <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n    </svg>\r\n    <svg\r\n      xmlns=\"http://www.w3.org/2000/svg\"\r\n      width=\"52\"\r\n      height=\"52\"\r\n      viewBox=\"0 0 24 24\"\r\n      *ngIf=\"fileFormat == 'audio'\"\r\n    >\r\n      <path fill=\"none\" d=\"M0 0h24v24H0V0z\" />\r\n      <path\r\n        d=\"M21 3H3c-1.1 0-2 .9-2 2v14c0 1.1.9 2 2 2h18c1.1 0 2-.9 2-2V5c0-1.1-.9-2-2-2zm0 16H3V5h18v14zM8 15c0-1.66 1.34-3 3-3 .35 0 .69.07 1 .18V6h5v2h-3v7.03c-.02 1.64-1.35 2.97-3 2.97-1.66 0-3-1.34-3-3z\"\r\n      />\r\n    </svg>\r\n  </div>\r\n  <img class=\"previewImage\" *ngIf=\"file.image\" [src]=\"file.image\" />\r\n  <div class=\"labels\">\r\n    <label class=\"fileName\">{{ file.name }}</label>\r\n    <label class=\"fileFormat\">{{ file.format }}</label>\r\n  </div>\r\n</div>\r\n\r\n<div class=\"removeIcon\" (click)=\"onCloseHandler()\">\r\n  <svg\r\n    [tabIndex]=\"tabIndexValue\"\r\n    xmlns=\"http://www.w3.org/2000/svg\"\r\n    width=\"41\"\r\n    height=\"41\"\r\n    viewBox=\"0 0 24 24\"\r\n  >\r\n    <path\r\n      d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\"\r\n    />\r\n    <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n  </svg>\r\n</div>\r\n",
                styles: [":host{border-bottom:1px solid var(--upload-accentColor);display:flex;justify-content:space-between;padding:25px 60px 25px 40px}:host .removeIcon{align-items:center;cursor:pointer;display:flex}:host:hover{background-color:var(--upload-fileHoverColor)}:host .info{display:flex;width:90%}:host .info .previewImage{-o-object-fit:contain;display:flex;height:52px;justify-content:center;margin-right:30px;object-fit:contain;width:70px}:host .info .labels{display:flex;flex-direction:column;justify-content:space-between;width:85%}:host .info .labels label{overflow:hidden;text-overflow:ellipsis;white-space:nowrap}:host .info .fileFormat{color:var(--upload-fontColor);font-family:var(--fontFamily);font-size:12px;letter-spacing:1.88px}"]
            },] }
];
DxcFilePreviewComponent.propDecorators = {
    file: [{ type: Input }],
    tabIndexValue: [{ type: Input }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWZpbGUtcHJldmlldy5jb21wb25lbnQuanMiLCJzb3VyY2VSb290IjoiQzovUHJvamVjdC9Bc3N1cmVDbGFpbXNEZXYvQXNzdXJlQ2xhaW1zRGV2L25neC1hc3N1cmVhcHAvaGFsc3RhY2stYW5ndWxhci1tYXN0ZXIvcHJvamVjdHMvZHhjLW5neC1jZGsvc3JjLyIsInNvdXJjZXMiOlsibGliL2R4Yy11cGxvYWQvZHhjLWZpbGVzLXRvLXVwbG9hZC9keGMtZmlsZXMtcHJldmlldy9keGMtZmlsZS1wcmV2aWV3L2R4Yy1maWxlLXByZXZpZXcuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQUUsS0FBSyxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQ2pELE9BQU8sRUFBRSxvQkFBb0IsRUFBRSxNQUFNLHVCQUF1QixDQUFDO0FBTTdELE1BQU0sT0FBTyx1QkFBdUI7SUFMcEM7UUFlRSxlQUFVLEdBQUcsU0FBUyxDQUFDO0lBZXpCLENBQUM7SUF2QkMsSUFDSSxhQUFhO1FBQ2YsT0FBTyxJQUFJLENBQUMsY0FBYyxDQUFDO0lBQzdCLENBQUM7SUFDRCxJQUFJLGFBQWEsQ0FBQyxLQUFhO1FBQzdCLElBQUksQ0FBQyxjQUFjLEdBQUcsb0JBQW9CLENBQUMsS0FBSyxDQUFDLENBQUM7SUFDcEQsQ0FBQztJQUlNLFFBQVE7UUFDYixJQUFJLElBQUksQ0FBQyxJQUFJLENBQUMsTUFBTSxDQUFDLFFBQVEsQ0FBQyxPQUFPLENBQUMsRUFBRTtZQUN0QyxJQUFJLENBQUMsVUFBVSxHQUFHLE9BQU8sQ0FBQztTQUMzQjthQUFNLElBQUksSUFBSSxDQUFDLElBQUksQ0FBQyxNQUFNLENBQUMsUUFBUSxDQUFDLE9BQU8sQ0FBQyxFQUFFO1lBQzdDLElBQUksQ0FBQyxVQUFVLEdBQUcsT0FBTyxDQUFDO1NBQzNCO2FBQU0sSUFBSSxJQUFJLENBQUMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxRQUFRLENBQUMsT0FBTyxDQUFDLEVBQUU7WUFDN0MsSUFBSSxDQUFDLFVBQVUsR0FBRyxPQUFPLENBQUM7U0FDM0I7SUFDSCxDQUFDO0lBRU0sY0FBYztRQUNuQixJQUFJLENBQUMsSUFBSSxDQUFDLFVBQVUsRUFBRSxDQUFDO0lBQ3pCLENBQUM7OztZQTdCRixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLGtCQUFrQjtnQkFDNUIsazhFQUFnRDs7YUFFakQ7OzttQkFFRSxLQUFLOzRCQUNMLEtBQUsiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIElucHV0IH0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgY29lcmNlTnVtYmVyUHJvcGVydHkgfSBmcm9tICdAYW5ndWxhci9jZGsvY29lcmNpb24nO1xyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtZmlsZS1wcmV2aWV3XCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtZmlsZS1wcmV2aWV3LmNvbXBvbmVudC5odG1sXCIsXHJcbiAgc3R5bGVVcmxzOiBbXCIuL2R4Yy1maWxlLXByZXZpZXcuY29tcG9uZW50LnNjc3NcIl0sXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNGaWxlUHJldmlld0NvbXBvbmVudCB7XHJcbiAgQElucHV0KCkgZmlsZTtcclxuICBASW5wdXQoKVxyXG4gIGdldCB0YWJJbmRleFZhbHVlKCk6IG51bWJlciB7XHJcbiAgICByZXR1cm4gdGhpcy5fdGFiSW5kZXhWYWx1ZTtcclxuICB9XHJcbiAgc2V0IHRhYkluZGV4VmFsdWUodmFsdWU6IG51bWJlcikge1xyXG4gICAgdGhpcy5fdGFiSW5kZXhWYWx1ZSA9IGNvZXJjZU51bWJlclByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfdGFiSW5kZXhWYWx1ZTtcclxuICBmaWxlRm9ybWF0ID0gXCJkZWZhdWx0XCI7XHJcblxyXG4gIHB1YmxpYyBuZ09uSW5pdCgpIHtcclxuICAgIGlmICh0aGlzLmZpbGUuZm9ybWF0LmluY2x1ZGVzKFwiaW1hZ2VcIikpIHtcclxuICAgICAgdGhpcy5maWxlRm9ybWF0ID0gXCJpbWFnZVwiO1xyXG4gICAgfSBlbHNlIGlmICh0aGlzLmZpbGUuZm9ybWF0LmluY2x1ZGVzKFwidmlkZW9cIikpIHtcclxuICAgICAgdGhpcy5maWxlRm9ybWF0ID0gXCJ2aWRlb1wiO1xyXG4gICAgfSBlbHNlIGlmICh0aGlzLmZpbGUuZm9ybWF0LmluY2x1ZGVzKFwiYXVkaW9cIikpIHtcclxuICAgICAgdGhpcy5maWxlRm9ybWF0ID0gXCJhdWRpb1wiO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uQ2xvc2VIYW5kbGVyKCk6IHZvaWQge1xyXG4gICAgdGhpcy5maWxlLnJlbW92ZUZpbGUoKTtcclxuICB9XHJcbn1cclxuIl19