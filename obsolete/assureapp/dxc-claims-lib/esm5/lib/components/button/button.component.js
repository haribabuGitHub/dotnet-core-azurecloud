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
        this.isBtnText = false;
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
                    selector: 'dxc-claims-button',
                    template: "<button *ngIf=\"border\" type=\"button\" id=\"{{name}}\" [class.disabled]=\"disabled\" mat-mini-fab\r\n[class.icon-dxc]=\"!isBtnText\" [class.btn-dxc]=\"isBtnText\"\r\nclass=\"icon-dxc-border icon-primary mr-1 ml-1\"\r\n   attr.aria-label=\"{{title}}\" [matTooltip]=\"title\" [matTooltipPosition]=\"position\" (click)=\"onClick()\"\r\n  [disabled]=\"disabled\">\r\n  <span class=\"icon-dxc-wrapper\" *ngIf=\"iconname\">\r\n    <mat-icon class=\"mat-icon material-icons\">{{iconname}}</mat-icon>\r\n  </span>\r\n  <ng-container *ngIf=\"isBtnText\">\r\n    {{title}}\r\n  </ng-container>\r\n</button>\r\n<button *ngIf=\"!border\" type=\"button\" id=\"{{name}}\"\r\n[class.disabled]=\"disabled\" mat-mini-fab\r\nclass=\"icon-dxc icon-dxc-border icon-primary mr-1 ml-1\"\r\n   attr.aria-label=\"{{title}}\" [matTooltip]=\"title\" [matTooltipPosition]=\"position\" (click)=\"onClick()\"\r\n  [disabled]=\"disabled\" style=\"border: none !important;\">\r\n  <span class=\"icon-dxc-wrapper\">\r\n    <mat-icon class=\"mat-icon material-icons\">{{iconname}}</mat-icon>\r\n  </span>\r\n  <ng-container *ngIf=\"isBtnText\">\r\n    {{title}}\r\n  </ng-container>\r\n</button>\r\n",
                    styles: [".btnIcon{background-color:rgba(0,0,0,.18)!important}.icon-dxc{box-sizing:flex;position:relative;-webkit-user-select:none;-moz-user-select:none;-ms-user-select:none;user-select:none;cursor:pointer;outline:0;border:none;-webkit-tap-highlight-color:transparent;display:inline-block;white-space:nowrap;text-decoration:none;vertical-align:baseline;text-align:center;margin:0;min-width:64px;line-height:36px;padding:0;box-shadow:0 1px 2px 0 rgba(34,36,38,.15);min-height:2.85714286em;background:#fff;font-weight:400;overflow:visible;-webkit-transform:translate3d(0,0,0);transform:translate3d(0,0,0);-webkit-transition:background .4s cubic-bezier(.25,.8,.25,1),box-shadow 280ms cubic-bezier(.4,0,.2,1);transition:background .4s cubic-bezier(.25,.8,.25,1),box-shadow 280ms cubic-bezier(.4,0,.2,1);min-width:0;width:37px;height:37px;flex-shrink:0}.icon-dxc-border{border:1px solid rgba(34,36,38,.15);border-radius:.4rem}.btn-dxc{background-color:#6f2c91;border-color:#00558d!important;color:#fff!important;width:58px;height:37px;box-shadow:3px 3px 3px rgba(0,0,0,.5);display:inline-block;white-space:nowrap;text-decoration:none}.icon-dxc .icon-dxc-wrapper{padding:unset;display:inline-block}.mat-icon{background-repeat:no-repeat;display:inline-block;fill:currentColor;color:#776d6d!important;height:22px;width:24px;text-align:center;vertical-align:middle;font-weight:800}.mat-button-wrapper{padding:unset!important;display:inline-block!important;line-height:0!important}.disabled{cursor:not-allowed;pointer-events:none;opacity:.3;color:rgba(0,0,0,.26)}"]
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
        onclick: [{ type: Output }],
        isBtnText: [{ type: Input }]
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
    ButtonComponent.prototype.isBtnText;
    /** @type {?} */
    ButtonComponent.prototype.onClick;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiYnV0dG9uLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvYnV0dG9uL2J1dHRvbi5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBRSxNQUFNLEVBQUUsWUFBWSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBRS9FO0lBY0U7UUFBQSxpQkFBaUI7UUFSUixhQUFRLEdBQUcsRUFBRSxDQUFDO1FBQ2QsU0FBSSxHQUFHLEVBQUUsQ0FBQztRQUNWLFVBQUssR0FBRyxFQUFFLENBQUM7UUFDWCxhQUFRLEdBQUcsT0FBTyxDQUFDO1FBQ25CLGFBQVEsR0FBRyxLQUFLLENBQUM7UUFDakIsV0FBTSxHQUFHLElBQUksQ0FBQztRQUNiLFlBQU8sR0FBRyxJQUFJLFlBQVksRUFBRSxDQUFDO1FBQzlCLGNBQVMsR0FBRyxLQUFLLENBQUM7UUFNM0IsWUFBTzs7O1FBQUc7WUFDUixLQUFJLENBQUMsT0FBTyxDQUFDLElBQUksRUFBRSxDQUFDO1FBQ3RCLENBQUMsRUFBQTtJQVBlLENBQUM7Ozs7SUFFakIsa0NBQVE7OztJQUFSO0lBQ0EsQ0FBQzs7Z0JBakJGLFNBQVMsU0FBQztvQkFDVCxRQUFRLEVBQUUsbUJBQW1CO29CQUM3Qiw0cENBQXNDOztpQkFFdkM7Ozs7OzJCQUVFLEtBQUs7dUJBQ0wsS0FBSzt3QkFDTCxLQUFLOzJCQUNMLEtBQUs7MkJBQ0wsS0FBSzt5QkFDTCxLQUFLOzBCQUNMLE1BQU07NEJBQ04sS0FBSzs7SUFVUixzQkFBQztDQUFBLEFBdkJELElBdUJDO1NBbEJZLGVBQWU7OztJQUMxQixtQ0FBdUI7O0lBQ3ZCLCtCQUFtQjs7SUFDbkIsZ0NBQW9COztJQUNwQixtQ0FBNEI7O0lBQzVCLG1DQUEwQjs7SUFDMUIsaUNBQXVCOztJQUN2QixrQ0FBdUM7O0lBQ3ZDLG9DQUEyQjs7SUFNM0Isa0NBRUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1jbGFpbXMtYnV0dG9uJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vYnV0dG9uLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9idXR0b24uY29tcG9uZW50LnNjc3MnXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgQnV0dG9uQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0IHtcclxuICBASW5wdXQoKSBpY29ubmFtZSA9ICcnO1xyXG4gIEBJbnB1dCgpIG5hbWUgPSAnJztcclxuICBASW5wdXQoKSB0aXRsZSA9ICcnO1xyXG4gIEBJbnB1dCgpIHBvc2l0aW9uID0gJ2JlbG93JztcclxuICBASW5wdXQoKSBkaXNhYmxlZCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIGJvcmRlciA9IHRydWU7XHJcbiAgQE91dHB1dCgpIG9uY2xpY2sgPSBuZXcgRXZlbnRFbWl0dGVyKCk7XHJcbiAgQElucHV0KCkgaXNCdG5UZXh0ID0gZmFsc2U7XHJcbiAgY29uc3RydWN0b3IoKSB7IH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgfVxyXG5cclxuICBvbkNsaWNrID0gKCkgPT4ge1xyXG4gICAgdGhpcy5vbmNsaWNrLmVtaXQoKTtcclxuICB9XHJcblxyXG59XHJcbiJdfQ==