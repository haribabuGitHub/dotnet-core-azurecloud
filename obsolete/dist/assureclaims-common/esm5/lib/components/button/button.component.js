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
        this.disabled = false;
        this.border = true;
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
                    template: "<button type=\"button\" id=\"name\" [class.disabled]=\"disabled\" mat-mini-fab class=\"icon-dxc icon-dxc-border icon-primary\"\r\n  [ngStyle]=\"{'border': !border? 'none': ''}\" [matTooltip]=\"title\" [matTooltipPosition]=\"position\" (click)=\"onClick()\">\r\n  <span class=\"icon-dxc-wrapper\">\r\n    <mat-icon class=\"mat-icon material-icons\">{{iconname}}</mat-icon>\r\n  </span>\r\n</button>\r\n",
                    styles: [".btnIcon{background-color:rgba(0,0,0,.18)!important}.icon-dxc{box-sizing:flex;position:relative;-webkit-user-select:none;-moz-user-select:none;-ms-user-select:none;user-select:none;cursor:pointer;outline:0;border:none;-webkit-tap-highlight-color:transparent;display:inline-block;white-space:nowrap;text-decoration:none;vertical-align:baseline;text-align:center;margin:0;min-width:64px;line-height:36px;padding:0;box-shadow:0 1px 2px 0 rgba(34,36,38,.15);min-height:2.85714286em;background:#fff;font-weight:400;overflow:visible;-webkit-transform:translate3d(0,0,0);transform:translate3d(0,0,0);-webkit-transition:background .4s cubic-bezier(.25,.8,.25,1),box-shadow 280ms cubic-bezier(.4,0,.2,1);transition:background .4s cubic-bezier(.25,.8,.25,1),box-shadow 280ms cubic-bezier(.4,0,.2,1);min-width:0;width:37px;height:37px;flex-shrink:0}.icon-dxc-border{border:1px solid rgba(34,36,38,.15);border-radius:.4rem}.icon-dxc .icon-dxc-wrapper{padding:unset;display:inline-block}.mat-icon{background-repeat:no-repeat;display:inline-block;fill:currentColor;color:#776d6d!important;height:22px;width:24px;text-align:center;vertical-align:middle}.mat-button-wrapper{padding:unset!important;display:inline-block!important;line-height:0!important}.disabled{cursor:not-allowed;pointer-events:none;opacity:.3;color:rgba(0,0,0,.26)}"]
                }] }
    ];
    /** @nocollapse */
    ButtonComponent.ctorParameters = function () { return []; };
    ButtonComponent.propDecorators = {
        iconname: [{ type: Input }],
        name: [{ type: Input }],
        title: [{ type: Input }],
        position: [{ type: Input }],
        disabled: [{ type: Input }],
        border: [{ type: Input }],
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
    ButtonComponent.prototype.disabled;
    /** @type {?} */
    ButtonComponent.prototype.border;
    /** @type {?} */
    ButtonComponent.prototype.onclick;
    /** @type {?} */
    ButtonComponent.prototype.onClick;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiYnV0dG9uLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9idXR0b24vYnV0dG9uLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFFL0U7SUFhRTtRQUFBLGlCQUFpQjtRQVBSLGFBQVEsR0FBRyxFQUFFLENBQUM7UUFDZCxTQUFJLEdBQUcsRUFBRSxDQUFDO1FBQ1YsVUFBSyxHQUFHLEVBQUUsQ0FBQztRQUNYLGFBQVEsR0FBRyxPQUFPLENBQUM7UUFDbkIsYUFBUSxHQUFHLEtBQUssQ0FBQztRQUNqQixXQUFNLEdBQUcsSUFBSSxDQUFDO1FBQ2IsWUFBTyxHQUFHLElBQUksWUFBWSxFQUFFLENBQUM7UUFNdkMsWUFBTzs7O1FBQUc7WUFDUixLQUFJLENBQUMsT0FBTyxDQUFDLElBQUksRUFBRSxDQUFDO1FBQ3RCLENBQUMsRUFBQTtJQVBlLENBQUM7Ozs7SUFFakIsa0NBQVE7OztJQUFSO0lBQ0EsQ0FBQzs7Z0JBaEJGLFNBQVMsU0FBQztvQkFDVCxRQUFRLEVBQUUsNEJBQTRCO29CQUN0Qyw2WkFBc0M7O2lCQUV2Qzs7Ozs7MkJBRUUsS0FBSzt1QkFDTCxLQUFLO3dCQUNMLEtBQUs7MkJBQ0wsS0FBSzsyQkFDTCxLQUFLO3lCQUNMLEtBQUs7MEJBQ0wsTUFBTTs7SUFVVCxzQkFBQztDQUFBLEFBdEJELElBc0JDO1NBakJZLGVBQWU7OztJQUMxQixtQ0FBdUI7O0lBQ3ZCLCtCQUFtQjs7SUFDbkIsZ0NBQW9COztJQUNwQixtQ0FBNEI7O0lBQzVCLG1DQUEwQjs7SUFDMUIsaUNBQXVCOztJQUN2QixrQ0FBdUM7O0lBTXZDLGtDQUVDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29tcG9uZW50LCBPbkluaXQsIElucHV0LCBPdXRwdXQsIEV2ZW50RW1pdHRlciB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdhc3N1cmVjbGFpbXMtY29tbW9uLWJ1dHRvbicsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL2J1dHRvbi5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vYnV0dG9uLmNvbXBvbmVudC5zY3NzJ11cclxufSlcclxuZXhwb3J0IGNsYXNzIEJ1dHRvbkNvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCB7XHJcbiAgQElucHV0KCkgaWNvbm5hbWUgPSAnJztcclxuICBASW5wdXQoKSBuYW1lID0gJyc7XHJcbiAgQElucHV0KCkgdGl0bGUgPSAnJztcclxuICBASW5wdXQoKSBwb3NpdGlvbiA9ICdiZWxvdyc7XHJcbiAgQElucHV0KCkgZGlzYWJsZWQgPSBmYWxzZTtcclxuICBASW5wdXQoKSBib3JkZXIgPSB0cnVlO1xyXG4gIEBPdXRwdXQoKSBvbmNsaWNrID0gbmV3IEV2ZW50RW1pdHRlcigpO1xyXG4gIGNvbnN0cnVjdG9yKCkgeyB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gIH1cclxuXHJcbiAgb25DbGljayA9ICgpID0+IHtcclxuICAgIHRoaXMub25jbGljay5lbWl0KCk7XHJcbiAgfVxyXG5cclxufVxyXG4iXX0=