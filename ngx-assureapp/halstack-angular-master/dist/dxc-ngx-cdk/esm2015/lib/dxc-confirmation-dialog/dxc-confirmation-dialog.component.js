import { Component, HostListener, Inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef } from "@angular/material/dialog";
export class DxcConfirmationDialogComponent {
    constructor(data, mdDialogRef) {
        this.data = data;
        this.mdDialogRef = mdDialogRef;
    }
    cancel() {
        this.close(false);
    }
    close(value) {
        this.mdDialogRef.close(value);
    }
    confirm() {
        this.close(true);
    }
    onEsc() {
        this.close(false);
    }
}
DxcConfirmationDialogComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-confirmation-dialog',
                template: "<div class=\"header\">\r\n  <h1 id=\"confirm-dialog-header\" class=\"border-bottom\" mat-dialog-title>{{ data.title }}</h1>\r\n</div>\r\n<div mat-dialog-content>\r\n  <p id=\"confirm-dialog-desc\" class=\"dialog-message\">{{ data.message }}</p>\r\n</div>\r\n<div mat-dialog-actions>\r\n  <!-- <button class=\"btn btn-cancel\" matTooltip=\"{{data.cancelText}}\" (click)=\"cancel()\">{{data.cancelText}}</button>\r\n  <button class=\"btn btn-confirm\" matTooltip=\"{{data.confirmText}}\" (click)=\"confirm()\">{{data.confirmText}}</button> -->\r\n  <button class=\"btn btn-cancel\" (click)=\"cancel()\">{{data.cancelText}}</button>\r\n  <button class=\"btn btn-confirm\" (click)=\"confirm()\">{{data.confirmText}}</button>\r\n</div>\r\n",
                styles: [".btn-confirm{background-color:#145388;color:#fff}"]
            },] }
];
DxcConfirmationDialogComponent.ctorParameters = () => [
    { type: undefined, decorators: [{ type: Inject, args: [MAT_DIALOG_DATA,] }] },
    { type: MatDialogRef }
];
DxcConfirmationDialogComponent.propDecorators = {
    onEsc: [{ type: HostListener, args: ["keydown.esc",] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWNvbmZpcm1hdGlvbi1kaWFsb2cuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6IkM6L1Byb2plY3QvQXNzdXJlQ2xhaW1zRGV2L0Fzc3VyZUNsYWltc0Rldi9uZ3gtYXNzdXJlYXBwL2hhbHN0YWNrLWFuZ3VsYXItbWFzdGVyL3Byb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy8iLCJzb3VyY2VzIjpbImxpYi9keGMtY29uZmlybWF0aW9uLWRpYWxvZy9keGMtY29uZmlybWF0aW9uLWRpYWxvZy5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUFFLFNBQVMsRUFBRSxZQUFZLEVBQUUsTUFBTSxFQUFVLE1BQU0sZUFBZSxDQUFDO0FBQ3hFLE9BQU8sRUFBRSxlQUFlLEVBQUUsWUFBWSxFQUFFLE1BQU0sMEJBQTBCLENBQUM7QUFhekUsTUFBTSxPQUFPLDhCQUE4QjtJQUV6QyxZQUE0QyxJQUFnQixFQUFVLFdBQXlEO1FBQW5GLFNBQUksR0FBSixJQUFJLENBQVk7UUFBVSxnQkFBVyxHQUFYLFdBQVcsQ0FBOEM7SUFFOUgsQ0FBQztJQUNLLE1BQU07UUFDWCxJQUFJLENBQUMsS0FBSyxDQUFDLEtBQUssQ0FBQyxDQUFDO0lBQ3BCLENBQUM7SUFDTSxLQUFLLENBQUMsS0FBSztRQUNoQixJQUFJLENBQUMsV0FBVyxDQUFDLEtBQUssQ0FBQyxLQUFLLENBQUMsQ0FBQztJQUNoQyxDQUFDO0lBQ00sT0FBTztRQUNaLElBQUksQ0FBQyxLQUFLLENBQUMsSUFBSSxDQUFDLENBQUM7SUFDbkIsQ0FBQztJQUVNLEtBQUs7UUFDVixJQUFJLENBQUMsS0FBSyxDQUFDLEtBQUssQ0FBQyxDQUFDO0lBQ3BCLENBQUM7OztZQXRCRixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLHlCQUF5QjtnQkFDbkMsMHVCQUF1RDs7YUFFeEQ7Ozs0Q0FHYyxNQUFNLFNBQUMsZUFBZTtZQWZYLFlBQVk7OztvQkEyQm5DLFlBQVksU0FBQyxhQUFhIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29tcG9uZW50LCBIb3N0TGlzdGVuZXIsIEluamVjdCwgT3V0cHV0IH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IE1BVF9ESUFMT0dfREFUQSwgTWF0RGlhbG9nUmVmIH0gZnJvbSBcIkBhbmd1bGFyL21hdGVyaWFsL2RpYWxvZ1wiO1xyXG5leHBvcnQgaW50ZXJmYWNlIERpYWxvZ0RhdGEge1xyXG4gIGNhbmNlbFRleHQ6IHN0cmluZyxcclxuICBjb25maXJtVGV4dDogc3RyaW5nLFxyXG4gIG1lc3NhZ2U6IHN0cmluZyxcclxuICB0aXRsZTogc3RyaW5nXHJcbn1cclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLWNvbmZpcm1hdGlvbi1kaWFsb2cnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9keGMtY29uZmlybWF0aW9uLWRpYWxvZy5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vZHhjLWNvbmZpcm1hdGlvbi1kaWFsb2cuY29tcG9uZW50LnNjc3MnXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjQ29uZmlybWF0aW9uRGlhbG9nQ29tcG9uZW50IHtcclxuXHJcbiAgY29uc3RydWN0b3IoQEluamVjdChNQVRfRElBTE9HX0RBVEEpIHB1YmxpYyBkYXRhOiBEaWFsb2dEYXRhLCBwcml2YXRlIG1kRGlhbG9nUmVmOiBNYXREaWFsb2dSZWY8RHhjQ29uZmlybWF0aW9uRGlhbG9nQ29tcG9uZW50Pikge1xyXG5cclxuICAgfVxyXG4gIHB1YmxpYyBjYW5jZWwoKSB7XHJcbiAgICB0aGlzLmNsb3NlKGZhbHNlKTtcclxuICB9XHJcbiAgcHVibGljIGNsb3NlKHZhbHVlKSB7XHJcbiAgICB0aGlzLm1kRGlhbG9nUmVmLmNsb3NlKHZhbHVlKTtcclxuICB9XHJcbiAgcHVibGljIGNvbmZpcm0oKSB7XHJcbiAgICB0aGlzLmNsb3NlKHRydWUpO1xyXG4gIH1cclxuICBASG9zdExpc3RlbmVyKFwia2V5ZG93bi5lc2NcIilcclxuICBwdWJsaWMgb25Fc2MoKSB7XHJcbiAgICB0aGlzLmNsb3NlKGZhbHNlKTtcclxuICB9XHJcbn1cclxuIl19