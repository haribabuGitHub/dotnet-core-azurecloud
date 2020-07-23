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
                    selector: 'assureclaims-common-dialog',
                    template: "<dxc-dialog [overlay]=\"overlay\" [padding]=\"padding\" [isCloseVisible]=\"isCloseVisible\"\n  (onCloseClick)=\"onCloseHandler($event)\" (onBackgroundClick)=\"onBackgroundClickHandler($event)\">\n  <ng-content></ng-content>\n</dxc-dialog>\n",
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZGlhbG9nLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9kaWFsb2cvZGlhbG9nLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFFL0U7SUFZRTtRQUhVLGlCQUFZLEdBQUcsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUN2QyxzQkFBaUIsR0FBRyxJQUFJLFlBQVksRUFBTyxDQUFDO0lBRXRDLENBQUM7Ozs7SUFFakIsa0NBQVE7OztJQUFSO0lBQ0EsQ0FBQzs7Ozs7SUFFTSx3Q0FBYzs7OztJQUFyQixVQUFzQixNQUFXO1FBQy9CLElBQUksQ0FBQyxZQUFZLENBQUMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxDQUFDO0lBQ2pDLENBQUM7Ozs7O0lBRU0sa0RBQXdCOzs7O0lBQS9CLFVBQWdDLE1BQVc7UUFDekMsSUFBSSxDQUFDLGlCQUFpQixDQUFDLElBQUksQ0FBQyxNQUFNLENBQUMsQ0FBQztJQUN0QyxDQUFDOztnQkF2QkYsU0FBUyxTQUFDO29CQUNULFFBQVEsRUFBRSw0QkFBNEI7b0JBQ3RDLDRQQUFzQzs7aUJBRXZDOzs7OzswQkFFRSxLQUFLO2lDQUNMLEtBQUs7MEJBQ0wsS0FBSzsrQkFDTCxNQUFNO29DQUNOLE1BQU07O0lBY1Qsc0JBQUM7Q0FBQSxBQXhCRCxJQXdCQztTQW5CWSxlQUFlOzs7SUFDMUIsa0NBQTBCOztJQUMxQix5Q0FBaUM7O0lBQ2pDLGtDQUFzQjs7SUFDdEIsdUNBQWlEOztJQUNqRCw0Q0FBc0QiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XG5cbkBDb21wb25lbnQoe1xuICBzZWxlY3RvcjogJ2Fzc3VyZWNsYWltcy1jb21tb24tZGlhbG9nJyxcbiAgdGVtcGxhdGVVcmw6ICcuL2RpYWxvZy5jb21wb25lbnQuaHRtbCcsXG4gIHN0eWxlVXJsczogWycuL2RpYWxvZy5jb21wb25lbnQuc2NzcyddXG59KVxuZXhwb3J0IGNsYXNzIERpYWxvZ0NvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCB7XG4gIEBJbnB1dCgpIG92ZXJsYXk6IGJvb2xlYW47XG4gIEBJbnB1dCgpIGlzQ2xvc2VWaXNpYmxlOiBib29sZWFuO1xuICBASW5wdXQoKSBwYWRkaW5nOiBhbnk7XG4gIEBPdXRwdXQoKSBvbkNsb3NlQ2xpY2sgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcbiAgQE91dHB1dCgpIG9uQmFja2dyb3VuZENsaWNrID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XG5cbiAgY29uc3RydWN0b3IoKSB7IH1cblxuICBuZ09uSW5pdCgpIHtcbiAgfVxuXG4gIHB1YmxpYyBvbkNsb3NlSGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xuICAgIHRoaXMub25DbG9zZUNsaWNrLmVtaXQoJGV2ZW50KTtcbiAgfVxuXG4gIHB1YmxpYyBvbkJhY2tncm91bmRDbGlja0hhbmRsZXIoJGV2ZW50OiBhbnkpOiB2b2lkIHtcbiAgICB0aGlzLm9uQmFja2dyb3VuZENsaWNrLmVtaXQoJGV2ZW50KTtcbiAgfVxufVxuIl19