/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/dialog/dialog.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, Output, EventEmitter } from '@angular/core';
export class DialogComponent {
    constructor() {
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
                selector: 'assureclaims-common-dialog',
                template: "<dxc-dialog [overlay]=\"overlay\" [padding]=\"padding\" [isCloseVisible]=\"isCloseVisible\"\n  (onCloseClick)=\"onCloseHandler($event)\" (onBackgroundClick)=\"onBackgroundClickHandler($event)\">\n  <ng-content></ng-content>\n</dxc-dialog>\n",
                styles: [""]
            }] }
];
/** @nocollapse */
DialogComponent.ctorParameters = () => [];
DialogComponent.propDecorators = {
    overlay: [{ type: Input }],
    isCloseVisible: [{ type: Input }],
    padding: [{ type: Input }],
    onCloseClick: [{ type: Output }],
    onBackgroundClick: [{ type: Output }]
};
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZGlhbG9nLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9kaWFsb2cvZGlhbG9nLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFPL0UsTUFBTSxPQUFPLGVBQWU7SUFPMUI7UUFIVSxpQkFBWSxHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUFDdkMsc0JBQWlCLEdBQUcsSUFBSSxZQUFZLEVBQU8sQ0FBQztJQUV0QyxDQUFDOzs7O0lBRWpCLFFBQVE7SUFDUixDQUFDOzs7OztJQUVNLGNBQWMsQ0FBQyxNQUFXO1FBQy9CLElBQUksQ0FBQyxZQUFZLENBQUMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxDQUFDO0lBQ2pDLENBQUM7Ozs7O0lBRU0sd0JBQXdCLENBQUMsTUFBVztRQUN6QyxJQUFJLENBQUMsaUJBQWlCLENBQUMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxDQUFDO0lBQ3RDLENBQUM7OztZQXZCRixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLDRCQUE0QjtnQkFDdEMsNFBBQXNDOzthQUV2Qzs7Ozs7c0JBRUUsS0FBSzs2QkFDTCxLQUFLO3NCQUNMLEtBQUs7MkJBQ0wsTUFBTTtnQ0FDTixNQUFNOzs7O0lBSlAsa0NBQTBCOztJQUMxQix5Q0FBaUM7O0lBQ2pDLGtDQUFzQjs7SUFDdEIsdUNBQWlEOztJQUNqRCw0Q0FBc0QiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XG5cbkBDb21wb25lbnQoe1xuICBzZWxlY3RvcjogJ2Fzc3VyZWNsYWltcy1jb21tb24tZGlhbG9nJyxcbiAgdGVtcGxhdGVVcmw6ICcuL2RpYWxvZy5jb21wb25lbnQuaHRtbCcsXG4gIHN0eWxlVXJsczogWycuL2RpYWxvZy5jb21wb25lbnQuc2NzcyddXG59KVxuZXhwb3J0IGNsYXNzIERpYWxvZ0NvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCB7XG4gIEBJbnB1dCgpIG92ZXJsYXk6IGJvb2xlYW47XG4gIEBJbnB1dCgpIGlzQ2xvc2VWaXNpYmxlOiBib29sZWFuO1xuICBASW5wdXQoKSBwYWRkaW5nOiBhbnk7XG4gIEBPdXRwdXQoKSBvbkNsb3NlQ2xpY2sgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcbiAgQE91dHB1dCgpIG9uQmFja2dyb3VuZENsaWNrID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XG5cbiAgY29uc3RydWN0b3IoKSB7IH1cblxuICBuZ09uSW5pdCgpIHtcbiAgfVxuXG4gIHB1YmxpYyBvbkNsb3NlSGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xuICAgIHRoaXMub25DbG9zZUNsaWNrLmVtaXQoJGV2ZW50KTtcbiAgfVxuXG4gIHB1YmxpYyBvbkJhY2tncm91bmRDbGlja0hhbmRsZXIoJGV2ZW50OiBhbnkpOiB2b2lkIHtcbiAgICB0aGlzLm9uQmFja2dyb3VuZENsaWNrLmVtaXQoJGV2ZW50KTtcbiAgfVxufVxuIl19