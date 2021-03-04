/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/dialog/dialog.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, Output, EventEmitter, ViewChild, ElementRef } from '@angular/core';
export class DialogComponent {
    constructor() {
        this.overlay = true;
        this.closeTitle = 'Close';
        this.onCloseClick = new EventEmitter();
        this.onBackgroundClick = new EventEmitter();
    }
    /**
     * @return {?}
     */
    ngOnInit() {
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    startKeyPress($event) {
        if ($event.shiftKey && $event.keyCode == 9 && $event.srcElement == this.dialogstart.nativeElement) {
            if (this.returntoend.nativeElement.focus) {
                this.returntoend.nativeElement.tabindex = "0";
                this.returntoend.nativeElement.focus();
            }
        }
        else if ($event.keyCode == 27) {
            this.onCloseClick.emit($event);
        }
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    endFocus($event) {
        if (this.dialogstart.nativeElement.focus)
            this.dialogstart.nativeElement.focus();
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    returnFocusOut($event) {
        this.returntoend.nativeElement.tabindex = "-1";
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onCloseHandler($event) {
        this.onCloseClick.emit($event);
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onBackgroundClickHandler($event) {
        this.onBackgroundClick.emit($event);
    }
}
DialogComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-dialog',
                template: "<dxc-dialog mat-dialog-title cdkDrag cdkDragRootElement=\".cdk-overlay-pane\" cdkDragHandle [overlay]=\"overlay\" [padding]=\"padding\" [isCloseVisible]=\"false\" (onCloseClick)=\"onCloseHandler($event)\"\r\n  (onBackgroundClick)=\"onBackgroundClickHandler($event)\">\r\n  <div #dialogstart (keydown)=\"startKeyPress($event)\" tabindex=\"0\" role=\"dialog\"\r\n    attr.aria-labelledby=\"{{arialabelledby}}\" attr.aria-describedby=\"{{ariadescribedby}}\" attr.aria-modal='true'\r\n    autofocus=\"true\">\r\n    <dxc-claims-button id=\"close\" *ngIf=\"isCloseVisible\" iconname=\"close\" role=\"link\" [border]=\"false\" [title]=\"closeTitle\" (onclick)=\"onCloseHandler($event)\" class=\"closeIcon closeStyle\">\r\n    </dxc-claims-button>\r\n    <ng-content></ng-content>\r\n    <span #returntoend tabindex=\"-1\" (onblur)=\"returnFocusOut($event)\"></span>\r\n    <span #dialogend tabindex=\"0\" (focus)=\"endFocus($event)\"></span>\r\n  </div>\r\n</dxc-dialog>\r\n",
                styles: ["::ng-deep .dialog .backOverlay{top:0;left:0;right:0;bottom:0;position:fixed;opacity:1;background-color:rgba(0,0,0,.37)!important;-webkit-transition:opacity 225ms cubic-bezier(.4,0,.2,1);transition:opacity 225ms cubic-bezier(.4,0,.2,1)}.closeStyle{z-index:999;top:9px!important;right:5px!important}::ng-deep .dialogContainer{max-height:calc(100% - 32px)!important}"]
            }] }
];
/** @nocollapse */
DialogComponent.ctorParameters = () => [];
DialogComponent.propDecorators = {
    overlay: [{ type: Input }],
    isCloseVisible: [{ type: Input }],
    padding: [{ type: Input }],
    arialabelledby: [{ type: Input }],
    ariadescribedby: [{ type: Input }],
    closeTitle: [{ type: Input }],
    onCloseClick: [{ type: Output }],
    onBackgroundClick: [{ type: Output }],
    dialogstart: [{ type: ViewChild, args: ['dialogstart', { read: ElementRef, static: false },] }],
    returntoend: [{ type: ViewChild, args: ['returntoend', { read: ElementRef, static: false },] }],
    dialogend: [{ type: ViewChild, args: ['dialogend', { read: ElementRef, static: false },] }]
};
if (false) {
    /** @type {?} */
    DialogComponent.prototype.overlay;
    /** @type {?} */
    DialogComponent.prototype.isCloseVisible;
    /** @type {?} */
    DialogComponent.prototype.padding;
    /** @type {?} */
    DialogComponent.prototype.arialabelledby;
    /** @type {?} */
    DialogComponent.prototype.ariadescribedby;
    /** @type {?} */
    DialogComponent.prototype.closeTitle;
    /** @type {?} */
    DialogComponent.prototype.onCloseClick;
    /** @type {?} */
    DialogComponent.prototype.onBackgroundClick;
    /** @type {?} */
    DialogComponent.prototype.dialogstart;
    /** @type {?} */
    DialogComponent.prototype.returntoend;
    /** @type {?} */
    DialogComponent.prototype.dialogend;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZGlhbG9nLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvZGlhbG9nL2RpYWxvZy5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBRSxNQUFNLEVBQUUsWUFBWSxFQUFFLFNBQVMsRUFBRSxVQUFVLEVBQVksTUFBTSxlQUFlLENBQUM7QUFPaEgsTUFBTSxPQUFPLGVBQWU7SUFhMUI7UUFaUyxZQUFPLEdBQVksSUFBSSxDQUFDO1FBS3hCLGVBQVUsR0FBRyxPQUFPLENBQUM7UUFDcEIsaUJBQVksR0FBRyxJQUFJLFlBQVksRUFBTyxDQUFDO1FBQ3ZDLHNCQUFpQixHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7SUFLdEMsQ0FBQzs7OztJQUVqQixRQUFRO0lBQ1IsQ0FBQzs7Ozs7SUFFRCxhQUFhLENBQUMsTUFBVztRQUN2QixJQUFJLE1BQU0sQ0FBQyxRQUFRLElBQUksTUFBTSxDQUFDLE9BQU8sSUFBSSxDQUFDLElBQUksTUFBTSxDQUFDLFVBQVUsSUFBSSxJQUFJLENBQUMsV0FBVyxDQUFDLGFBQWEsRUFBRTtZQUNqRyxJQUFJLElBQUksQ0FBQyxXQUFXLENBQUMsYUFBYSxDQUFDLEtBQUssRUFBRTtnQkFDeEMsSUFBSSxDQUFDLFdBQVcsQ0FBQyxhQUFhLENBQUMsUUFBUSxHQUFHLEdBQUcsQ0FBQztnQkFDOUMsSUFBSSxDQUFDLFdBQVcsQ0FBQyxhQUFhLENBQUMsS0FBSyxFQUFFLENBQUM7YUFDeEM7U0FDRjthQUNJLElBQUksTUFBTSxDQUFDLE9BQU8sSUFBSSxFQUFFLEVBQUU7WUFDN0IsSUFBSSxDQUFDLFlBQVksQ0FBQyxJQUFJLENBQUMsTUFBTSxDQUFDLENBQUM7U0FDaEM7SUFDSCxDQUFDOzs7OztJQUVELFFBQVEsQ0FBQyxNQUFXO1FBQ2xCLElBQUksSUFBSSxDQUFDLFdBQVcsQ0FBQyxhQUFhLENBQUMsS0FBSztZQUN0QyxJQUFJLENBQUMsV0FBVyxDQUFDLGFBQWEsQ0FBQyxLQUFLLEVBQUUsQ0FBQztJQUMzQyxDQUFDOzs7OztJQUVELGNBQWMsQ0FBQyxNQUFXO1FBQ3hCLElBQUksQ0FBQyxXQUFXLENBQUMsYUFBYSxDQUFDLFFBQVEsR0FBRyxJQUFJLENBQUM7SUFDakQsQ0FBQzs7Ozs7SUFFTSxjQUFjLENBQUMsTUFBVztRQUMvQixJQUFJLENBQUMsWUFBWSxDQUFDLElBQUksQ0FBQyxNQUFNLENBQUMsQ0FBQztJQUNqQyxDQUFDOzs7OztJQUVNLHdCQUF3QixDQUFDLE1BQVc7UUFDekMsSUFBSSxDQUFDLGlCQUFpQixDQUFDLElBQUksQ0FBQyxNQUFNLENBQUMsQ0FBQztJQUN0QyxDQUFDOzs7WUFsREYsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxtQkFBbUI7Z0JBQzdCLG85QkFBc0M7O2FBRXZDOzs7OztzQkFFRSxLQUFLOzZCQUNMLEtBQUs7c0JBQ0wsS0FBSzs2QkFDTCxLQUFLOzhCQUNMLEtBQUs7eUJBQ0wsS0FBSzsyQkFDTCxNQUFNO2dDQUNOLE1BQU07MEJBQ04sU0FBUyxTQUFDLGFBQWEsRUFBRSxFQUFFLElBQUksRUFBRSxVQUFVLEVBQUUsTUFBTSxFQUFFLEtBQUssRUFBRTswQkFDNUQsU0FBUyxTQUFDLGFBQWEsRUFBRSxFQUFFLElBQUksRUFBRSxVQUFVLEVBQUUsTUFBTSxFQUFFLEtBQUssRUFBRTt3QkFDNUQsU0FBUyxTQUFDLFdBQVcsRUFBRSxFQUFFLElBQUksRUFBRSxVQUFVLEVBQUUsTUFBTSxFQUFFLEtBQUssRUFBRTs7OztJQVYzRCxrQ0FBaUM7O0lBQ2pDLHlDQUFpQzs7SUFDakMsa0NBQXNCOztJQUN0Qix5Q0FBZ0M7O0lBQ2hDLDBDQUFpQzs7SUFDakMscUNBQThCOztJQUM5Qix1Q0FBaUQ7O0lBQ2pELDRDQUFzRDs7SUFDdEQsc0NBQXVGOztJQUN2RixzQ0FBdUY7O0lBQ3ZGLG9DQUFtRiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgT3V0cHV0LCBFdmVudEVtaXR0ZXIsIFZpZXdDaGlsZCwgRWxlbWVudFJlZiwgUHJvdmlkZXIgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLWNsYWltcy1kaWFsb2cnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9kaWFsb2cuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2RpYWxvZy5jb21wb25lbnQuc2NzcyddXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEaWFsb2dDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQge1xyXG4gIEBJbnB1dCgpIG92ZXJsYXk6IGJvb2xlYW4gPSB0cnVlO1xyXG4gIEBJbnB1dCgpIGlzQ2xvc2VWaXNpYmxlOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIHBhZGRpbmc6IGFueTtcclxuICBASW5wdXQoKSBhcmlhbGFiZWxsZWRieTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGFyaWFkZXNjcmliZWRieTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGNsb3NlVGl0bGUgPSAnQ2xvc2UnO1xyXG4gIEBPdXRwdXQoKSBvbkNsb3NlQ2xpY2sgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgb25CYWNrZ3JvdW5kQ2xpY2sgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAVmlld0NoaWxkKCdkaWFsb2dzdGFydCcsIHsgcmVhZDogRWxlbWVudFJlZiwgc3RhdGljOiBmYWxzZSB9KSBkaWFsb2dzdGFydDogRWxlbWVudFJlZjtcclxuICBAVmlld0NoaWxkKCdyZXR1cm50b2VuZCcsIHsgcmVhZDogRWxlbWVudFJlZiwgc3RhdGljOiBmYWxzZSB9KSByZXR1cm50b2VuZDogRWxlbWVudFJlZjtcclxuICBAVmlld0NoaWxkKCdkaWFsb2dlbmQnLCB7IHJlYWQ6IEVsZW1lbnRSZWYsIHN0YXRpYzogZmFsc2UgfSkgZGlhbG9nZW5kOiBFbGVtZW50UmVmO1xyXG5cclxuICBjb25zdHJ1Y3RvcigpIHsgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICB9XHJcblxyXG4gIHN0YXJ0S2V5UHJlc3MoJGV2ZW50OiBhbnkpIHtcclxuICAgIGlmICgkZXZlbnQuc2hpZnRLZXkgJiYgJGV2ZW50LmtleUNvZGUgPT0gOSAmJiAkZXZlbnQuc3JjRWxlbWVudCA9PSB0aGlzLmRpYWxvZ3N0YXJ0Lm5hdGl2ZUVsZW1lbnQpIHtcclxuICAgICAgaWYgKHRoaXMucmV0dXJudG9lbmQubmF0aXZlRWxlbWVudC5mb2N1cykge1xyXG4gICAgICAgIHRoaXMucmV0dXJudG9lbmQubmF0aXZlRWxlbWVudC50YWJpbmRleCA9IFwiMFwiO1xyXG4gICAgICAgIHRoaXMucmV0dXJudG9lbmQubmF0aXZlRWxlbWVudC5mb2N1cygpO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgICBlbHNlIGlmICgkZXZlbnQua2V5Q29kZSA9PSAyNykge1xyXG4gICAgICB0aGlzLm9uQ2xvc2VDbGljay5lbWl0KCRldmVudCk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBlbmRGb2N1cygkZXZlbnQ6IGFueSkge1xyXG4gICAgaWYgKHRoaXMuZGlhbG9nc3RhcnQubmF0aXZlRWxlbWVudC5mb2N1cylcclxuICAgICAgdGhpcy5kaWFsb2dzdGFydC5uYXRpdmVFbGVtZW50LmZvY3VzKCk7XHJcbiAgfVxyXG5cclxuICByZXR1cm5Gb2N1c091dCgkZXZlbnQ6IGFueSkge1xyXG4gICAgdGhpcy5yZXR1cm50b2VuZC5uYXRpdmVFbGVtZW50LnRhYmluZGV4ID0gXCItMVwiO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uQ2xvc2VIYW5kbGVyKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2xvc2VDbGljay5lbWl0KCRldmVudCk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25CYWNrZ3JvdW5kQ2xpY2tIYW5kbGVyKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQmFja2dyb3VuZENsaWNrLmVtaXQoJGV2ZW50KTtcclxuICB9XHJcbn1cclxuIl19