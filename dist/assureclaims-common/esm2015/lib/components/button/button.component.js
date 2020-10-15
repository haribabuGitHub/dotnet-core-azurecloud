/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/button/button.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, Output, EventEmitter } from '@angular/core';
export class ButtonComponent {
    constructor() {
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
        () => {
            this.onclick.emit();
        });
    }
    /**
     * @return {?}
     */
    ngOnInit() {
    }
}
ButtonComponent.decorators = [
    { type: Component, args: [{
                selector: 'assureclaims-common-button',
                template: "<button type=\"button\" id=\"name\" [class.disabled]=\"disabled\" mat-mini-fab class=\"icon-dxc icon-dxc-border icon-primary\"\r\n  [ngStyle]=\"{'border': !border? 'none': ''}\" [matTooltip]=\"title\" [matTooltipPosition]=\"position\" (click)=\"onClick()\">\r\n  <span class=\"icon-dxc-wrapper\">\r\n    <mat-icon class=\"mat-icon material-icons\">{{iconname}}</mat-icon>\r\n  </span>\r\n</button>\r\n",
                styles: [".btnIcon{background-color:rgba(0,0,0,.18)!important}.icon-dxc{box-sizing:flex;position:relative;-webkit-user-select:none;-moz-user-select:none;-ms-user-select:none;user-select:none;cursor:pointer;outline:0;border:none;-webkit-tap-highlight-color:transparent;display:inline-block;white-space:nowrap;text-decoration:none;vertical-align:baseline;text-align:center;margin:0;min-width:64px;line-height:36px;padding:0;box-shadow:0 1px 2px 0 rgba(34,36,38,.15);min-height:2.85714286em;background:#fff;font-weight:400;overflow:visible;-webkit-transform:translate3d(0,0,0);transform:translate3d(0,0,0);-webkit-transition:background .4s cubic-bezier(.25,.8,.25,1),box-shadow 280ms cubic-bezier(.4,0,.2,1);transition:background .4s cubic-bezier(.25,.8,.25,1),box-shadow 280ms cubic-bezier(.4,0,.2,1);min-width:0;width:37px;height:37px;flex-shrink:0}.icon-dxc-border{border:1px solid rgba(34,36,38,.15);border-radius:.4rem}.icon-dxc .icon-dxc-wrapper{padding:unset;display:inline-block}.mat-icon{background-repeat:no-repeat;display:inline-block;fill:currentColor;color:#776d6d!important;height:22px;width:24px;text-align:center;vertical-align:middle}.mat-button-wrapper{padding:unset!important;display:inline-block!important;line-height:0!important}.disabled{cursor:not-allowed;pointer-events:none;opacity:.3;color:rgba(0,0,0,.26)}"]
            }] }
];
/** @nocollapse */
ButtonComponent.ctorParameters = () => [];
ButtonComponent.propDecorators = {
    iconname: [{ type: Input }],
    name: [{ type: Input }],
    title: [{ type: Input }],
    position: [{ type: Input }],
    disabled: [{ type: Input }],
    border: [{ type: Input }],
    onclick: [{ type: Output }]
};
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiYnV0dG9uLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9idXR0b24vYnV0dG9uLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFPL0UsTUFBTSxPQUFPLGVBQWU7SUFRMUI7UUFQUyxhQUFRLEdBQUcsRUFBRSxDQUFDO1FBQ2QsU0FBSSxHQUFHLEVBQUUsQ0FBQztRQUNWLFVBQUssR0FBRyxFQUFFLENBQUM7UUFDWCxhQUFRLEdBQUcsT0FBTyxDQUFDO1FBQ25CLGFBQVEsR0FBRyxLQUFLLENBQUM7UUFDakIsV0FBTSxHQUFHLElBQUksQ0FBQztRQUNiLFlBQU8sR0FBRyxJQUFJLFlBQVksRUFBRSxDQUFDO1FBTXZDLFlBQU87OztRQUFHLEdBQUcsRUFBRTtZQUNiLElBQUksQ0FBQyxPQUFPLENBQUMsSUFBSSxFQUFFLENBQUM7UUFDdEIsQ0FBQyxFQUFBO0lBUGUsQ0FBQzs7OztJQUVqQixRQUFRO0lBQ1IsQ0FBQzs7O1lBaEJGLFNBQVMsU0FBQztnQkFDVCxRQUFRLEVBQUUsNEJBQTRCO2dCQUN0Qyw2WkFBc0M7O2FBRXZDOzs7Ozt1QkFFRSxLQUFLO21CQUNMLEtBQUs7b0JBQ0wsS0FBSzt1QkFDTCxLQUFLO3VCQUNMLEtBQUs7cUJBQ0wsS0FBSztzQkFDTCxNQUFNOzs7O0lBTlAsbUNBQXVCOztJQUN2QiwrQkFBbUI7O0lBQ25CLGdDQUFvQjs7SUFDcEIsbUNBQTRCOztJQUM1QixtQ0FBMEI7O0lBQzFCLGlDQUF1Qjs7SUFDdkIsa0NBQXVDOztJQU12QyxrQ0FFQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgT3V0cHV0LCBFdmVudEVtaXR0ZXIgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnYXNzdXJlY2xhaW1zLWNvbW1vbi1idXR0b24nLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9idXR0b24uY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2J1dHRvbi5jb21wb25lbnQuc2NzcyddXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBCdXR0b25Db21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQge1xyXG4gIEBJbnB1dCgpIGljb25uYW1lID0gJyc7XHJcbiAgQElucHV0KCkgbmFtZSA9ICcnO1xyXG4gIEBJbnB1dCgpIHRpdGxlID0gJyc7XHJcbiAgQElucHV0KCkgcG9zaXRpb24gPSAnYmVsb3cnO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVkID0gZmFsc2U7XHJcbiAgQElucHV0KCkgYm9yZGVyID0gdHJ1ZTtcclxuICBAT3V0cHV0KCkgb25jbGljayA9IG5ldyBFdmVudEVtaXR0ZXIoKTtcclxuICBjb25zdHJ1Y3RvcigpIHsgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICB9XHJcblxyXG4gIG9uQ2xpY2sgPSAoKSA9PiB7XHJcbiAgICB0aGlzLm9uY2xpY2suZW1pdCgpO1xyXG4gIH1cclxuXHJcbn1cclxuIl19