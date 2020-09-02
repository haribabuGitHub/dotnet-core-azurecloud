/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/dialog/dialog.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, Output, EventEmitter } from '@angular/core';
var DialogComponent = /** @class */ (function () {
    function DialogComponent() {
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
                    template: "<dxc-dialog [overlay]=\"overlay\" [padding]=\"padding\" [isCloseVisible]=\"isCloseVisible\"\r\n  (onCloseClick)=\"onCloseHandler($event)\" (onBackgroundClick)=\"onBackgroundClickHandler($event)\">\r\n  <ng-content></ng-content>\r\n</dxc-dialog>\r\n",
                    styles: [""]
                }] }
    ];
    /** @nocollapse */
    DialogComponent.ctorParameters = function () { return []; };
    DialogComponent.propDecorators = {
        overlay: [{ type: Input }],
        isCloseVisible: [{ type: Input }],
        padding: [{ type: Input }],
        onCloseClick: [{ type: Output }],
        onBackgroundClick: [{ type: Output }]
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
    DialogComponent.prototype.onCloseClick;
    /** @type {?} */
    DialogComponent.prototype.onBackgroundClick;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZGlhbG9nLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvZGlhbG9nL2RpYWxvZy5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBRSxNQUFNLEVBQUUsWUFBWSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBRS9FO0lBWUU7UUFIVSxpQkFBWSxHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUFDdkMsc0JBQWlCLEdBQUcsSUFBSSxZQUFZLEVBQU8sQ0FBQztJQUV0QyxDQUFDOzs7O0lBRWpCLGtDQUFROzs7SUFBUjtJQUNBLENBQUM7Ozs7O0lBRU0sd0NBQWM7Ozs7SUFBckIsVUFBc0IsTUFBVztRQUMvQixJQUFJLENBQUMsWUFBWSxDQUFDLElBQUksQ0FBQyxNQUFNLENBQUMsQ0FBQztJQUNqQyxDQUFDOzs7OztJQUVNLGtEQUF3Qjs7OztJQUEvQixVQUFnQyxNQUFXO1FBQ3pDLElBQUksQ0FBQyxpQkFBaUIsQ0FBQyxJQUFJLENBQUMsTUFBTSxDQUFDLENBQUM7SUFDdEMsQ0FBQzs7Z0JBdkJGLFNBQVMsU0FBQztvQkFDVCxRQUFRLEVBQUUsbUJBQW1CO29CQUM3QixvUUFBc0M7O2lCQUV2Qzs7Ozs7MEJBRUUsS0FBSztpQ0FDTCxLQUFLOzBCQUNMLEtBQUs7K0JBQ0wsTUFBTTtvQ0FDTixNQUFNOztJQWNULHNCQUFDO0NBQUEsQUF4QkQsSUF3QkM7U0FuQlksZUFBZTs7O0lBQzFCLGtDQUEwQjs7SUFDMUIseUNBQWlDOztJQUNqQyxrQ0FBc0I7O0lBQ3RCLHVDQUFpRDs7SUFDakQsNENBQXNEIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29tcG9uZW50LCBPbkluaXQsIElucHV0LCBPdXRwdXQsIEV2ZW50RW1pdHRlciB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtY2xhaW1zLWRpYWxvZycsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL2RpYWxvZy5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vZGlhbG9nLmNvbXBvbmVudC5zY3NzJ11cclxufSlcclxuZXhwb3J0IGNsYXNzIERpYWxvZ0NvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCB7XHJcbiAgQElucHV0KCkgb3ZlcmxheTogYm9vbGVhbjtcclxuICBASW5wdXQoKSBpc0Nsb3NlVmlzaWJsZTogYm9vbGVhbjtcclxuICBASW5wdXQoKSBwYWRkaW5nOiBhbnk7XHJcbiAgQE91dHB1dCgpIG9uQ2xvc2VDbGljayA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBvbkJhY2tncm91bmRDbGljayA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICBjb25zdHJ1Y3RvcigpIHsgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkNsb3NlSGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNsb3NlQ2xpY2suZW1pdCgkZXZlbnQpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uQmFja2dyb3VuZENsaWNrSGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkJhY2tncm91bmRDbGljay5lbWl0KCRldmVudCk7XHJcbiAgfVxyXG59XHJcbiJdfQ==