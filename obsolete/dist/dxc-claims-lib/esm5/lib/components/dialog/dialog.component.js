/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/dialog/dialog.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, Output, EventEmitter, ViewChild, ElementRef } from '@angular/core';
var DialogComponent = /** @class */ (function () {
    function DialogComponent() {
        this.overlay = true;
        this.closeTitle = 'Close';
        this.onCloseClick = new EventEmitter();
        this.onBackgroundClick = new EventEmitter();
    }
    /**
     * @return {?}
     */
    DialogComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    DialogComponent.prototype.startKeyPress = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        if ($event.shiftKey && $event.keyCode == 9 && $event.srcElement == this.dialogstart.nativeElement) {
            if (this.returntoend.nativeElement.focus) {
                this.returntoend.nativeElement.tabindex = "0";
                this.returntoend.nativeElement.focus();
            }
        }
        else if ($event.keyCode == 27) {
            this.onCloseClick.emit($event);
        }
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    DialogComponent.prototype.endFocus = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        if (this.dialogstart.nativeElement.focus)
            this.dialogstart.nativeElement.focus();
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    DialogComponent.prototype.returnFocusOut = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.returntoend.nativeElement.tabindex = "-1";
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    DialogComponent.prototype.onCloseHandler = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.onCloseClick.emit($event);
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    DialogComponent.prototype.onBackgroundClickHandler = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.onBackgroundClick.emit($event);
    };
    DialogComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-claims-dialog',
                    template: "<dxc-dialog mat-dialog-title cdkDrag cdkDragRootElement=\".cdk-overlay-pane\" cdkDragHandle [overlay]=\"overlay\" [padding]=\"padding\" [isCloseVisible]=\"false\" (onCloseClick)=\"onCloseHandler($event)\"\r\n  (onBackgroundClick)=\"onBackgroundClickHandler($event)\">\r\n  <div #dialogstart (keydown)=\"startKeyPress($event)\" tabindex=\"0\" role=\"dialog\"\r\n    attr.aria-labelledby=\"{{arialabelledby}}\" attr.aria-describedby=\"{{ariadescribedby}}\" attr.aria-modal='true'\r\n    autofocus=\"true\">\r\n    <dxc-claims-button id=\"close\" *ngIf=\"isCloseVisible\" iconname=\"close\" role=\"link\" [border]=\"false\" [title]=\"closeTitle\" (onclick)=\"onCloseHandler($event)\" class=\"closeIcon closeStyle\">\r\n    </dxc-claims-button>\r\n    <ng-content></ng-content>\r\n    <span #returntoend tabindex=\"-1\" (onblur)=\"returnFocusOut($event)\"></span>\r\n    <span #dialogend tabindex=\"0\" (focus)=\"endFocus($event)\"></span>\r\n  </div>\r\n</dxc-dialog>\r\n",
                    styles: ["::ng-deep .dialog .backOverlay{top:0;left:0;right:0;bottom:0;position:fixed;opacity:1;background-color:rgba(0,0,0,.37)!important;-webkit-transition:opacity 225ms cubic-bezier(.4,0,.2,1);transition:opacity 225ms cubic-bezier(.4,0,.2,1)}.closeStyle{z-index:999;top:9px!important;right:5px!important}::ng-deep .dialogContainer{max-height:calc(100% - 32px)!important}"]
                }] }
    ];
    /** @nocollapse */
    DialogComponent.ctorParameters = function () { return []; };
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
    return DialogComponent;
}());
export { DialogComponent };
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZGlhbG9nLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvZGlhbG9nL2RpYWxvZy5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBRSxNQUFNLEVBQUUsWUFBWSxFQUFFLFNBQVMsRUFBRSxVQUFVLEVBQVksTUFBTSxlQUFlLENBQUM7QUFFaEg7SUFrQkU7UUFaUyxZQUFPLEdBQVksSUFBSSxDQUFDO1FBS3hCLGVBQVUsR0FBRyxPQUFPLENBQUM7UUFDcEIsaUJBQVksR0FBRyxJQUFJLFlBQVksRUFBTyxDQUFDO1FBQ3ZDLHNCQUFpQixHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7SUFLdEMsQ0FBQzs7OztJQUVqQixrQ0FBUTs7O0lBQVI7SUFDQSxDQUFDOzs7OztJQUVELHVDQUFhOzs7O0lBQWIsVUFBYyxNQUFXO1FBQ3ZCLElBQUksTUFBTSxDQUFDLFFBQVEsSUFBSSxNQUFNLENBQUMsT0FBTyxJQUFJLENBQUMsSUFBSSxNQUFNLENBQUMsVUFBVSxJQUFJLElBQUksQ0FBQyxXQUFXLENBQUMsYUFBYSxFQUFFO1lBQ2pHLElBQUksSUFBSSxDQUFDLFdBQVcsQ0FBQyxhQUFhLENBQUMsS0FBSyxFQUFFO2dCQUN4QyxJQUFJLENBQUMsV0FBVyxDQUFDLGFBQWEsQ0FBQyxRQUFRLEdBQUcsR0FBRyxDQUFDO2dCQUM5QyxJQUFJLENBQUMsV0FBVyxDQUFDLGFBQWEsQ0FBQyxLQUFLLEVBQUUsQ0FBQzthQUN4QztTQUNGO2FBQ0ksSUFBSSxNQUFNLENBQUMsT0FBTyxJQUFJLEVBQUUsRUFBRTtZQUM3QixJQUFJLENBQUMsWUFBWSxDQUFDLElBQUksQ0FBQyxNQUFNLENBQUMsQ0FBQztTQUNoQztJQUNILENBQUM7Ozs7O0lBRUQsa0NBQVE7Ozs7SUFBUixVQUFTLE1BQVc7UUFDbEIsSUFBSSxJQUFJLENBQUMsV0FBVyxDQUFDLGFBQWEsQ0FBQyxLQUFLO1lBQ3RDLElBQUksQ0FBQyxXQUFXLENBQUMsYUFBYSxDQUFDLEtBQUssRUFBRSxDQUFDO0lBQzNDLENBQUM7Ozs7O0lBRUQsd0NBQWM7Ozs7SUFBZCxVQUFlLE1BQVc7UUFDeEIsSUFBSSxDQUFDLFdBQVcsQ0FBQyxhQUFhLENBQUMsUUFBUSxHQUFHLElBQUksQ0FBQztJQUNqRCxDQUFDOzs7OztJQUVNLHdDQUFjOzs7O0lBQXJCLFVBQXNCLE1BQVc7UUFDL0IsSUFBSSxDQUFDLFlBQVksQ0FBQyxJQUFJLENBQUMsTUFBTSxDQUFDLENBQUM7SUFDakMsQ0FBQzs7Ozs7SUFFTSxrREFBd0I7Ozs7SUFBL0IsVUFBZ0MsTUFBVztRQUN6QyxJQUFJLENBQUMsaUJBQWlCLENBQUMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxDQUFDO0lBQ3RDLENBQUM7O2dCQWxERixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLG1CQUFtQjtvQkFDN0IsbzlCQUFzQzs7aUJBRXZDOzs7OzswQkFFRSxLQUFLO2lDQUNMLEtBQUs7MEJBQ0wsS0FBSztpQ0FDTCxLQUFLO2tDQUNMLEtBQUs7NkJBQ0wsS0FBSzsrQkFDTCxNQUFNO29DQUNOLE1BQU07OEJBQ04sU0FBUyxTQUFDLGFBQWEsRUFBRSxFQUFFLElBQUksRUFBRSxVQUFVLEVBQUUsTUFBTSxFQUFFLEtBQUssRUFBRTs4QkFDNUQsU0FBUyxTQUFDLGFBQWEsRUFBRSxFQUFFLElBQUksRUFBRSxVQUFVLEVBQUUsTUFBTSxFQUFFLEtBQUssRUFBRTs0QkFDNUQsU0FBUyxTQUFDLFdBQVcsRUFBRSxFQUFFLElBQUksRUFBRSxVQUFVLEVBQUUsTUFBTSxFQUFFLEtBQUssRUFBRTs7SUFtQzdELHNCQUFDO0NBQUEsQUFuREQsSUFtREM7U0E5Q1ksZUFBZTs7O0lBQzFCLGtDQUFpQzs7SUFDakMseUNBQWlDOztJQUNqQyxrQ0FBc0I7O0lBQ3RCLHlDQUFnQzs7SUFDaEMsMENBQWlDOztJQUNqQyxxQ0FBOEI7O0lBQzlCLHVDQUFpRDs7SUFDakQsNENBQXNEOztJQUN0RCxzQ0FBdUY7O0lBQ3ZGLHNDQUF1Rjs7SUFDdkYsb0NBQW1GIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29tcG9uZW50LCBPbkluaXQsIElucHV0LCBPdXRwdXQsIEV2ZW50RW1pdHRlciwgVmlld0NoaWxkLCBFbGVtZW50UmVmLCBQcm92aWRlciB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtY2xhaW1zLWRpYWxvZycsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL2RpYWxvZy5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vZGlhbG9nLmNvbXBvbmVudC5zY3NzJ11cclxufSlcclxuZXhwb3J0IGNsYXNzIERpYWxvZ0NvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCB7XHJcbiAgQElucHV0KCkgb3ZlcmxheTogYm9vbGVhbiA9IHRydWU7XHJcbiAgQElucHV0KCkgaXNDbG9zZVZpc2libGU6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgcGFkZGluZzogYW55O1xyXG4gIEBJbnB1dCgpIGFyaWFsYWJlbGxlZGJ5OiBzdHJpbmc7XHJcbiAgQElucHV0KCkgYXJpYWRlc2NyaWJlZGJ5OiBzdHJpbmc7XHJcbiAgQElucHV0KCkgY2xvc2VUaXRsZSA9ICdDbG9zZSc7XHJcbiAgQE91dHB1dCgpIG9uQ2xvc2VDbGljayA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBvbkJhY2tncm91bmRDbGljayA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBWaWV3Q2hpbGQoJ2RpYWxvZ3N0YXJ0JywgeyByZWFkOiBFbGVtZW50UmVmLCBzdGF0aWM6IGZhbHNlIH0pIGRpYWxvZ3N0YXJ0OiBFbGVtZW50UmVmO1xyXG4gIEBWaWV3Q2hpbGQoJ3JldHVybnRvZW5kJywgeyByZWFkOiBFbGVtZW50UmVmLCBzdGF0aWM6IGZhbHNlIH0pIHJldHVybnRvZW5kOiBFbGVtZW50UmVmO1xyXG4gIEBWaWV3Q2hpbGQoJ2RpYWxvZ2VuZCcsIHsgcmVhZDogRWxlbWVudFJlZiwgc3RhdGljOiBmYWxzZSB9KSBkaWFsb2dlbmQ6IEVsZW1lbnRSZWY7XHJcblxyXG4gIGNvbnN0cnVjdG9yKCkgeyB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gIH1cclxuXHJcbiAgc3RhcnRLZXlQcmVzcygkZXZlbnQ6IGFueSkge1xyXG4gICAgaWYgKCRldmVudC5zaGlmdEtleSAmJiAkZXZlbnQua2V5Q29kZSA9PSA5ICYmICRldmVudC5zcmNFbGVtZW50ID09IHRoaXMuZGlhbG9nc3RhcnQubmF0aXZlRWxlbWVudCkge1xyXG4gICAgICBpZiAodGhpcy5yZXR1cm50b2VuZC5uYXRpdmVFbGVtZW50LmZvY3VzKSB7XHJcbiAgICAgICAgdGhpcy5yZXR1cm50b2VuZC5uYXRpdmVFbGVtZW50LnRhYmluZGV4ID0gXCIwXCI7XHJcbiAgICAgICAgdGhpcy5yZXR1cm50b2VuZC5uYXRpdmVFbGVtZW50LmZvY3VzKCk7XHJcbiAgICAgIH1cclxuICAgIH1cclxuICAgIGVsc2UgaWYgKCRldmVudC5rZXlDb2RlID09IDI3KSB7XHJcbiAgICAgIHRoaXMub25DbG9zZUNsaWNrLmVtaXQoJGV2ZW50KTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGVuZEZvY3VzKCRldmVudDogYW55KSB7XHJcbiAgICBpZiAodGhpcy5kaWFsb2dzdGFydC5uYXRpdmVFbGVtZW50LmZvY3VzKVxyXG4gICAgICB0aGlzLmRpYWxvZ3N0YXJ0Lm5hdGl2ZUVsZW1lbnQuZm9jdXMoKTtcclxuICB9XHJcblxyXG4gIHJldHVybkZvY3VzT3V0KCRldmVudDogYW55KSB7XHJcbiAgICB0aGlzLnJldHVybnRvZW5kLm5hdGl2ZUVsZW1lbnQudGFiaW5kZXggPSBcIi0xXCI7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25DbG9zZUhhbmRsZXIoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25DbG9zZUNsaWNrLmVtaXQoJGV2ZW50KTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkJhY2tncm91bmRDbGlja0hhbmRsZXIoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25CYWNrZ3JvdW5kQ2xpY2suZW1pdCgkZXZlbnQpO1xyXG4gIH1cclxufVxyXG4iXX0=