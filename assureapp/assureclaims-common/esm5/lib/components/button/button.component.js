/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/button/button.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, Output, EventEmitter } from '@angular/core';
var ButtonComponent = /** @class */ (function () {
    function ButtonComponent() {
        var _this = this;
        this.iconname = '';
        this.name = '';
        this.title = '';
        this.position = 'below';
        this.onclick = new EventEmitter();
        this.onClick = (/**
         * @return {?}
         */
        function () {
            _this.onclick.emit();
        });
    }
    /**
     * @return {?}
     */
    ButtonComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
    };
    ButtonComponent.decorators = [
        { type: Component, args: [{
                    selector: 'assureclaims-common-button',
                    template: "<button type=\"button\" id=\"name\" mat-mini-fab class=\"icon-dxc icon-dxc-border icon-primary\" [matTooltip]=\"title\"\r\n  [matTooltipPosition]=\"position\" (click)=\"onClick()\">\r\n  <span class=\"icon-dxc-wrapper\">\r\n    <mat-icon class=\"mat-icon material-icons\">{{iconname}}</mat-icon>\r\n  </span>\r\n</button>\r\n",
                    styles: [".btnIcon{background-color:rgba(0,0,0,.18)!important}.icon-dxc{box-sizing:border-box;position:relative;-webkit-user-select:none;-moz-user-select:none;-ms-user-select:none;user-select:none;cursor:pointer;outline:0;border:none;-webkit-tap-highlight-color:transparent;display:inline-block;white-space:nowrap;text-decoration:none;vertical-align:baseline;text-align:center;margin:0;min-width:64px;line-height:36px;padding:0;border-radius:50%;overflow:visible;-webkit-transform:translate3d(0,0,0);transform:translate3d(0,0,0);-webkit-transition:background .4s cubic-bezier(.25,.8,.25,1),box-shadow 280ms cubic-bezier(.4,0,.2,1);transition:background .4s cubic-bezier(.25,.8,.25,1),box-shadow 280ms cubic-bezier(.4,0,.2,1);min-width:0;width:37px;height:37px;flex-shrink:0}.icon-dxc.icon-primary{outline:0;background-color:#dcdcdc;color:#fff;box-shadow:0 3px 5px -1px rgba(0,0,0,.2),0 6px 10px 0 rgba(0,0,0,.14),0 1px 18px 0 rgba(0,0,0,.12)}.icon-dxc .icon-dxc-wrapper{padding:unset;display:inline-block}.mat-icon{background-repeat:no-repeat;display:inline-block;fill:currentColor;color:#fff!important;height:22px;width:24px;text-align:center;vertical-align:middle}.mat-button-wrapper{padding:unset!important;display:inline-block!important;line-height:0!important}"]
                }] }
    ];
    /** @nocollapse */
    ButtonComponent.ctorParameters = function () { return []; };
    ButtonComponent.propDecorators = {
        iconname: [{ type: Input }],
        name: [{ type: Input }],
        title: [{ type: Input }],
        position: [{ type: Input }],
        onclick: [{ type: Output }]
    };
    return ButtonComponent;
}());
export { ButtonComponent };
if (false) {
    /** @type {?} */
    ButtonComponent.prototype.iconname;
    /** @type {?} */
    ButtonComponent.prototype.name;
    /** @type {?} */
    ButtonComponent.prototype.title;
    /** @type {?} */
    ButtonComponent.prototype.position;
    /** @type {?} */
    ButtonComponent.prototype.onclick;
    /** @type {?} */
    ButtonComponent.prototype.onClick;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiYnV0dG9uLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9idXR0b24vYnV0dG9uLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFFL0U7SUFXRTtRQUFBLGlCQUFpQjtRQUxSLGFBQVEsR0FBRyxFQUFFLENBQUM7UUFDZCxTQUFJLEdBQUcsRUFBRSxDQUFDO1FBQ1YsVUFBSyxHQUFHLEVBQUUsQ0FBQztRQUNYLGFBQVEsR0FBRyxPQUFPLENBQUM7UUFDbEIsWUFBTyxHQUFHLElBQUksWUFBWSxFQUFFLENBQUM7UUFNdkMsWUFBTzs7O1FBQUc7WUFDUixLQUFJLENBQUMsT0FBTyxDQUFDLElBQUksRUFBRSxDQUFDO1FBQ3RCLENBQUMsRUFBQTtJQVBlLENBQUM7Ozs7SUFFakIsa0NBQVE7OztJQUFSO0lBQ0EsQ0FBQzs7Z0JBZEYsU0FBUyxTQUFDO29CQUNULFFBQVEsRUFBRSw0QkFBNEI7b0JBQ3RDLGlWQUFzQzs7aUJBRXZDOzs7OzsyQkFFRSxLQUFLO3VCQUNMLEtBQUs7d0JBQ0wsS0FBSzsyQkFDTCxLQUFLOzBCQUNMLE1BQU07O0lBVVQsc0JBQUM7Q0FBQSxBQXBCRCxJQW9CQztTQWZZLGVBQWU7OztJQUMxQixtQ0FBdUI7O0lBQ3ZCLCtCQUFtQjs7SUFDbkIsZ0NBQW9COztJQUNwQixtQ0FBNEI7O0lBQzVCLGtDQUF1Qzs7SUFNdkMsa0NBRUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2Fzc3VyZWNsYWltcy1jb21tb24tYnV0dG9uJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vYnV0dG9uLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9idXR0b24uY29tcG9uZW50LnNjc3MnXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgQnV0dG9uQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0IHtcclxuICBASW5wdXQoKSBpY29ubmFtZSA9ICcnO1xyXG4gIEBJbnB1dCgpIG5hbWUgPSAnJztcclxuICBASW5wdXQoKSB0aXRsZSA9ICcnO1xyXG4gIEBJbnB1dCgpIHBvc2l0aW9uID0gJ2JlbG93JztcclxuICBAT3V0cHV0KCkgb25jbGljayA9IG5ldyBFdmVudEVtaXR0ZXIoKTtcclxuICBjb25zdHJ1Y3RvcigpIHsgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICB9XHJcblxyXG4gIG9uQ2xpY2sgPSAoKSA9PiB7XHJcbiAgICB0aGlzLm9uY2xpY2suZW1pdCgpO1xyXG4gIH1cclxuXHJcbn1cclxuIl19