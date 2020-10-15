/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-toggle/dxc-toggle.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, Output, EventEmitter, HostBinding } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
export class DxcToggleComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
        this.utils = utils;
        this.disabled = false;
        this.disableRipple = false;
        this.iconPosition = "before";
        this.isLight = true;
        this.isDark = false;
        this.onClick = new EventEmitter();
        this.defaultInputs = new BehaviorSubject({
            mode: "basic",
            theme: "light",
            disabled: false,
            disableRipple: false,
            label: "",
            iconSrc: "",
            iconPosition: "before",
            selected: false
        });
        this.sizes = {
            small: "42px",
            medium: "120px",
            large: "240px",
            fillParent: "100%",
            fitContent: "unset"
        };
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.renderedSelected = this.selected;
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
        if (this.theme === "dark") {
            this.isLight = false;
            this.isDark = true;
        }
        else {
            this.isLight = true;
            this.isDark = false;
        }
        this.iconPosition === "after" ? "after" : "before";
        this.renderedSelected = this.selected;
        /** @type {?} */
        const inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        (result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(Object.assign({}, this.defaultInputs.getValue(), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onClickHandler($event) {
        this.onClick.emit($event.source._checked);
        if (this.selected === undefined || this.selected === null) {
            this.renderedSelected = $event.source._checked;
        }
        else {
            $event.source._checked = this.renderedSelected;
        }
    }
    /**
     * @param {?} size
     * @return {?}
     */
    setPadding(size) {
        if (size === "small") {
            return css `
        padding: 11px;
      `;
        }
        return css `
      padding: 12px 30px;
    `;
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    calculateWidth(inputs) {
        if (inputs.size === "fillParent") {
            return this.utils.calculateWidth(this.sizes, inputs);
        }
        return css `
      width: ${this.sizes[inputs.size]};
    `;
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      mat-button-toggle {
        ${this.calculateWidth(inputs)}
        ${this.utils.getMargins(inputs.margin)}
        white-space: normal;
        .mat-button-toggle-button {
          display: flex;
          justify-content: center;
        }
        &.mat-button-toggle-disabled {
          opacity: 0.5;
          .mat-button-toggle-button {
            cursor: not-allowed;
          }
        }
        &.basic {
          border: none;
          height: 43px;
          .mat-button-toggle-button {
            ${this.setPadding(inputs.size)}
          }
        }
        &.outlined {
          border: 2px solid;
          height: 39px;
          .mat-button-toggle-button {
            ${this.setPadding(inputs.size)}
          }
        }

        .mat-button-toggle-label-content {
          line-height: 1;
          padding: 0px;
        }

        span.content {
          display: flex;
          align-items: center;
          font-size: 14px;
          font-family: "Open Sans", sans-serif;
          text-transform: uppercase;
          flex-direction: ${inputs.iconPosition === "after"
            ? "row-reverse"
            : "row"};
          &.icon-before {
            img.spaced {
              margin-right: 15px;
            }
          }
          &.icon-after {
            img.spaced {
              margin-left: 15px;
            }
          }
          img {
            width: 20px;
            height: 20px;
          }
        }
      }
    `;
    }
}
DxcToggleComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-toggle",
                template: "<mat-button-toggle\r\n  [ngClass]=\"[mode === 'outlined' ? 'outlined' : 'basic']\"\r\n  [checked]=\"renderedSelected\"\r\n  (change)=\"onClickHandler($event)\"\r\n  [disabled]=\"disabled\"\r\n  [disableRipple]=\"disableRipple\"\r\n>\r\n  <span\r\n    class=\"content\"\r\n    [ngClass]=\"[iconPosition === 'after' ? 'icon-after' : 'icon-before', label ? 'labelContainer' : 'iconContainer']\"\r\n  >\r\n    <img\r\n      [ngClass]=\"[label ? 'spaced' : '']\"\r\n      *ngIf=\"iconSrc\"\r\n      src=\"{{ iconSrc }}\"\r\n    />\r\n    <span *ngIf=\"label\" class=\"label\">{{ label }}</span>\r\n  </span>\r\n</mat-button-toggle>\r\n",
                providers: [CssUtils],
                styles: [":host.dxc-light mat-button-toggle ::ng-deep .mat-ripple-element{background-color:var(--white,#fff);opacity:.3}:host.dxc-light mat-button-toggle.basic:not(.mat-button-toggle-checked){background-color:var(--darkWhite,#eee)}:host.dxc-light mat-button-toggle.basic:not(.mat-button-toggle-checked) ::ng-deep .mat-ripple-element{background-color:var(--yellow,#ffed00);opacity:.3}:host.dxc-light mat-button-toggle.mat-button-toggle-checked.basic{background-color:var(--yellow,#ffed00)}:host.dxc-light mat-button-toggle.mat-button-toggle-checked.basic:hover:not(.mat-button-toggle-disabled){background-color:var(--black,#000);color:var(--yellow,#ffed00)}:host.dxc-light mat-button-toggle.outlined{background-color:transparent}:host.dxc-light mat-button-toggle.outlined:hover:not(.mat-button-toggle-disabled){background-color:var(--darkWhite,#eee)}:host.dxc-light mat-button-toggle.mat-button-toggle-checked.outlined{background-color:var(--darkWhite,#eee)}:host.dxc-light mat-button-toggle.mat-button-toggle-checked.outlined:hover:not(.mat-button-toggle-disabled){background-color:var(--lightGrey,#d9d9d9)}", ":host.dxc-dark mat-button-toggle ::ng-deep .mat-ripple-element{background-color:var(--white,#fff);opacity:.3}:host.dxc-dark mat-button-toggle.basic:not(.mat-button-toggle-checked){background-color:var(--darkWhite,#eee)}:host.dxc-dark mat-button-toggle.basic:not(.mat-button-toggle-checked) ::ng-deep .mat-ripple-element{background-color:var(--yellow,#ffed00);opacity:.3}:host.dxc-dark mat-button-toggle.mat-button-toggle-checked.basic{background-color:var(--yellow,#ffed00)}:host.dxc-dark mat-button-toggle.mat-button-toggle-checked.basic:hover:not(.mat-button-toggle-disabled){background-color:var(--lightBlack,lightBlack);color:var(--yellow,#ffed00)}:host.dxc-dark mat-button-toggle.outlined{background-color:transparent;color:var(--white,#fff);border-color:var(--white,#fff)}:host.dxc-dark mat-button-toggle.outlined:hover:not(.mat-button-toggle-disabled){background-color:var(--darkGrey,#666)}:host.dxc-dark mat-button-toggle.mat-button-toggle-checked.outlined{background-color:transparent;border-color:var(--yellow,#ffed00)}:host.dxc-dark mat-button-toggle.mat-button-toggle-checked.outlined:hover:not(.mat-button-toggle-disabled){background-color:var(--darkGrey,#666)}"]
            }] }
];
/** @nocollapse */
DxcToggleComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcToggleComponent.propDecorators = {
    mode: [{ type: Input }],
    theme: [{ type: Input }],
    disabled: [{ type: Input }],
    disableRipple: [{ type: Input }],
    label: [{ type: Input }],
    iconSrc: [{ type: Input }],
    iconPosition: [{ type: Input }],
    selected: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    className: [{ type: HostBinding, args: ["class",] }],
    isLight: [{ type: HostBinding, args: ["class.dxc-light",] }],
    isDark: [{ type: HostBinding, args: ["class.dxc-dark",] }],
    onClick: [{ type: Output }]
};
if (false) {
    /** @type {?} */
    DxcToggleComponent.prototype.mode;
    /** @type {?} */
    DxcToggleComponent.prototype.theme;
    /** @type {?} */
    DxcToggleComponent.prototype.disabled;
    /** @type {?} */
    DxcToggleComponent.prototype.disableRipple;
    /** @type {?} */
    DxcToggleComponent.prototype.label;
    /** @type {?} */
    DxcToggleComponent.prototype.iconSrc;
    /** @type {?} */
    DxcToggleComponent.prototype.iconPosition;
    /** @type {?} */
    DxcToggleComponent.prototype.selected;
    /** @type {?} */
    DxcToggleComponent.prototype.margin;
    /** @type {?} */
    DxcToggleComponent.prototype.size;
    /** @type {?} */
    DxcToggleComponent.prototype.className;
    /** @type {?} */
    DxcToggleComponent.prototype.isLight;
    /** @type {?} */
    DxcToggleComponent.prototype.isDark;
    /** @type {?} */
    DxcToggleComponent.prototype.onClick;
    /** @type {?} */
    DxcToggleComponent.prototype.renderedSelected;
    /** @type {?} */
    DxcToggleComponent.prototype.defaultInputs;
    /** @type {?} */
    DxcToggleComponent.prototype.sizes;
    /**
     * @type {?}
     * @private
     */
    DxcToggleComponent.prototype.utils;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRvZ2dsZS5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtdG9nZ2xlL2R4Yy10b2dnbGUuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUNMLFNBQVMsRUFDVCxLQUFLLEVBQ0wsTUFBTSxFQUNOLFlBQVksRUFDWixXQUFXLEVBR1osTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFXcEMsTUFBTSxPQUFPLGtCQUFrQjs7OztJQWdDN0IsWUFBb0IsS0FBZTtRQUFmLFVBQUssR0FBTCxLQUFLLENBQVU7UUE3QjFCLGFBQVEsR0FBWSxLQUFLLENBQUM7UUFDMUIsa0JBQWEsR0FBWSxLQUFLLENBQUM7UUFHL0IsaUJBQVksR0FBVyxRQUFRLENBQUM7UUFPVCxZQUFPLEdBQVksSUFBSSxDQUFDO1FBQ3pCLFdBQU0sR0FBWSxLQUFLLENBQUM7UUFFdEMsWUFBTyxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBSXRFLGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsSUFBSSxFQUFFLE9BQU87WUFDYixLQUFLLEVBQUUsT0FBTztZQUNkLFFBQVEsRUFBRSxLQUFLO1lBQ2YsYUFBYSxFQUFFLEtBQUs7WUFDcEIsS0FBSyxFQUFFLEVBQUU7WUFDVCxPQUFPLEVBQUUsRUFBRTtZQUNYLFlBQVksRUFBRSxRQUFRO1lBQ3RCLFFBQVEsRUFBRSxLQUFLO1NBQ2hCLENBQUMsQ0FBQztRQXNDSCxVQUFLLEdBQUc7WUFDTixLQUFLLEVBQUUsTUFBTTtZQUNiLE1BQU0sRUFBRSxPQUFPO1lBQ2YsS0FBSyxFQUFFLE9BQU87WUFDZCxVQUFVLEVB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aEMsSUFBSSxDQUFDLFVBQVUsQ0FBQyxNQUFNLENBQUMsSUFBSSxDQUFDOzs7Ozs7O2NBTzVCLElBQUksQ0FBQyxVQUFVLENBQUMsTUFBTSxDQUFDLElBQUksQ0FBQzs7Ozs7Ozs7Ozs7Ozs7OzRCQWVkLE1BQU0sQ0FBQyxZQUFZLEtBQUssT0FBTztZQUMvQyxDQUFDLENBQUMsYUFBYTtZQUNmLENBQUMsQ0FBQyxLQUFLOzs7Ozs7Ozs7Ozs7Ozs7OztLQWlCZCxDQUFDO0lBQ0osQ0FBQzs7O1lBdktGLFNBQVMsU0FBQztnQkFDVCxRQUFRLEVBQUUsWUFBWTtnQkFDdEIsa29CQUEwQztnQkFLMUMsU0FBUyxFQUFFLENBQUMsUUFBUSxDQUFDOzthQUN0Qjs7OztZQVZRLFFBQVE7OzttQkFZZCxLQUFLO29CQUNMLEtBQUs7dUJBQ0wsS0FBSzs0QkFDTCxLQUFLO29CQUNMLEtBQUs7c0JBQ0wsS0FBSzsyQkFDTCxLQUFLO3VCQUNMLEtBQUs7cUJBRUwsS0FBSzttQkFDTCxLQUFLO3dCQUVMLFdBQVcsU0FBQyxPQUFPO3NCQUNuQixXQUFXLFNBQUMsaUJBQWlCO3FCQUM3QixXQUFXLFNBQUMsZ0JBQWdCO3NCQUU1QixNQUFNOzs7O0lBaEJQLGtDQUFzQjs7SUFDdEIsbUNBQXVCOztJQUN2QixzQ0FBbUM7O0lBQ25DLDJDQUF3Qzs7SUFDeEMsbUNBQXVCOztJQUN2QixxQ0FBeUI7O0lBQ3pCLDBDQUF5Qzs7SUFDekMsc0NBQTJCOztJQUUzQixvQ0FBcUI7O0lBQ3JCLGtDQUFzQjs7SUFFdEIsdUNBQWdDOztJQUNoQyxxQ0FBd0Q7O0lBQ3hELG9DQUF1RDs7SUFFdkQscUNBQXNFOztJQUV0RSw4Q0FBMEI7O0lBRTFCLDJDQVNHOztJQXNDSCxtQ0FNRTs7Ozs7SUExQ1UsbUNBQXVCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgSW5wdXQsXHJcbiAgT3V0cHV0LFxyXG4gIEV2ZW50RW1pdHRlcixcclxuICBIb3N0QmluZGluZyxcclxuICBPbkNoYW5nZXMsXHJcbiAgU2ltcGxlQ2hhbmdlc1xyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gXCJyeGpzXCI7XHJcbmltcG9ydCB7IENzc1V0aWxzIH0gZnJvbSBcIi4uL3V0aWxzXCI7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtdG9nZ2xlXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtdG9nZ2xlLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgc3R5bGVVcmxzOiBbXHJcbiAgICBcIi4vZHhjLWxpZ2h0LXRvZ2dsZS5jb21wb25lbnQuc2Nzc1wiLFxyXG4gICAgXCIuL2R4Yy1kYXJrLXRvZ2dsZS5jb21wb25lbnQuc2Nzc1wiXHJcbiAgXSxcclxuICBwcm92aWRlcnM6IFtDc3NVdGlsc11cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y1RvZ2dsZUNvbXBvbmVudCBpbXBsZW1lbnRzIE9uQ2hhbmdlcyB7XHJcbiAgQElucHV0KCkgbW9kZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHRoZW1lOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgZGlzYWJsZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBASW5wdXQoKSBkaXNhYmxlUmlwcGxlOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQElucHV0KCkgbGFiZWw6IHN0cmluZztcclxuICBASW5wdXQoKSBpY29uU3JjOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgaWNvblBvc2l0aW9uOiBzdHJpbmcgPSBcImJlZm9yZVwiO1xyXG4gIEBJbnB1dCgpIHNlbGVjdGVkOiBib29sZWFuO1xyXG5cclxuICBASW5wdXQoKSBtYXJnaW46IGFueTtcclxuICBASW5wdXQoKSBzaXplOiBzdHJpbmc7XHJcblxyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5keGMtbGlnaHRcIikgaXNMaWdodDogYm9vbGVhbiA9IHRydWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuZHhjLWRhcmtcIikgaXNEYXJrOiBib29sZWFuID0gZmFsc2U7XHJcblxyXG4gIEBPdXRwdXQoKSBwdWJsaWMgb25DbGljazogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgcmVuZGVyZWRTZWxlY3RlZDogYm9vbGVhbjtcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICBtb2RlOiBcImJhc2ljXCIsXHJcbiAgICB0aGVtZTogXCJsaWdodFwiLFxyXG4gICAgZGlzYWJsZWQ6IGZhbHNlLFxyXG4gICAgZGlzYWJsZVJpcHBsZTogZmFsc2UsXHJcbiAgICBsYWJlbDogXCJcIixcclxuICAgIGljb25TcmM6IFwiXCIsXHJcbiAgICBpY29uUG9zaXRpb246IFwiYmVmb3JlXCIsXHJcbiAgICBzZWxlY3RlZDogZmFsc2VcclxuICB9KTtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSB1dGlsczogQ3NzVXRpbHMpIHt9XHJcblxyXG4gIHB1YmxpYyBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMucmVuZGVyZWRTZWxlY3RlZCA9IHRoaXMuc2VsZWN0ZWQ7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGlmICh0aGlzLnRoZW1lID09PSBcImRhcmtcIikge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSBmYWxzZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSBmYWxzZTtcclxuICAgIH1cclxuXHJcbiAgICB0aGlzLmljb25Qb3NpdGlvbiA9PT0gXCJhZnRlclwiID8gXCJhZnRlclwiIDogXCJiZWZvcmVcIjtcclxuICAgIHRoaXMucmVuZGVyZWRTZWxlY3RlZCA9IHRoaXMuc2VsZWN0ZWQ7XHJcblxyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uQ2xpY2tIYW5kbGVyKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2xpY2suZW1pdCgkZXZlbnQuc291cmNlLl9jaGVja2VkKTtcclxuICAgIGlmICh0aGlzLnNlbGVjdGVkID09PSB1bmRlZmluZWQgfHwgdGhpcy5zZWxlY3RlZCA9PT0gbnVsbCl7XHJcbiAgICAgIHRoaXMucmVuZGVyZWRTZWxlY3RlZCA9ICRldmVudC5zb3VyY2UuX2NoZWNrZWQ7XHJcbiAgICB9ZWxzZXtcclxuICAgICAgJGV2ZW50LnNvdXJjZS5fY2hlY2tlZCA9IHRoaXMucmVuZGVyZWRTZWxlY3RlZDtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHNpemVzID0ge1xyXG4gICAgc21hbGw6IFwiNDJweFwiLFxyXG4gICAgbWVkaXVtOiBcIjEyMHB4XCIsXHJcbiAgICBsYXJnZTogXCIyNDBweFwiLFxyXG4gICAgZmlsbFBhcmVudDogXCIxMDAlXCIsXHJcbiAgICBmaXRDb250ZW50OiBcInVuc2V0XCJcclxuICB9O1xyXG5cclxuICBzZXRQYWRkaW5nKHNpemUpIHtcclxuICAgIGlmIChzaXplID09PSBcInNtYWxsXCIpIHtcclxuICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICBwYWRkaW5nOiAxMXB4O1xyXG4gICAgICBgO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgcGFkZGluZzogMTJweCAzMHB4O1xyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIGNhbGN1bGF0ZVdpZHRoKGlucHV0cykge1xyXG4gICAgaWYgKGlucHV0cy5zaXplID09PSBcImZpbGxQYXJlbnRcIikge1xyXG4gICAgICByZXR1cm4gdGhpcy51dGlscy5jYWxjdWxhdGVXaWR0aCh0aGlzLnNpemVzLCBpbnB1dHMpO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgd2lkdGg6ICR7dGhpcy5zaXplc1tpbnB1dHMuc2l6ZV19O1xyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIGdldER5bmFtaWNTdHlsZShpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIG1hdC1idXR0b24tdG9nZ2xlIHtcclxuICAgICAgICAke3RoaXMuY2FsY3VsYXRlV2lkdGgoaW5wdXRzKX1cclxuICAgICAgICAke3RoaXMudXRpbHMuZ2V0TWFyZ2lucyhpbnB1dHMubWFyZ2luKX1cclxuICAgICAgICB3aGl0ZS1zcGFjZTogbm9ybWFsO1xyXG4gICAgICAgIC5tYXQtYnV0dG9uLXRvZ2dsZS1idXR0b24ge1xyXG4gICAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICAgIGp1c3RpZnktY29udGVudDogY2VudGVyO1xyXG4gICAgICAgIH1cclxuICAgICAgICAmLm1hdC1idXR0b24tdG9nZ2xlLWRpc2FibGVkIHtcclxuICAgICAgICAgIG9wYWNpdHk6IDAuNTtcclxuICAgICAgICAgIC5tYXQtYnV0dG9uLXRvZ2dsZS1idXR0b24ge1xyXG4gICAgICAgICAgICBjdXJzb3I6IG5vdC1hbGxvd2VkO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgICAmLmJhc2ljIHtcclxuICAgICAgICAgIGJvcmRlcjogbm9uZTtcclxuICAgICAgICAgIGhlaWdodDogNDNweDtcclxuICAgICAgICAgIC5tYXQtYnV0dG9uLXRvZ2dsZS1idXR0b24ge1xyXG4gICAgICAgICAgICAke3RoaXMuc2V0UGFkZGluZyhpbnB1dHMuc2l6ZSl9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICAgICYub3V0bGluZWQge1xyXG4gICAgICAgICAgYm9yZGVyOiAycHggc29saWQ7XHJcbiAgICAgICAgICBoZWlnaHQ6IDM5cHg7XHJcbiAgICAgICAgICAubWF0LWJ1dHRvbi10b2dnbGUtYnV0dG9uIHtcclxuICAgICAgICAgICAgJHt0aGlzLnNldFBhZGRpbmcoaW5wdXRzLnNpemUpfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgLm1hdC1idXR0b24tdG9nZ2xlLWxhYmVsLWNvbnRlbnQge1xyXG4gICAgICAgICAgbGluZS1oZWlnaHQ6IDE7XHJcbiAgICAgICAgICBwYWRkaW5nOiAwcHg7XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICBzcGFuLmNvbnRlbnQge1xyXG4gICAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgICAgICBmb250LXNpemU6IDE0cHg7XHJcbiAgICAgICAgICBmb250LWZhbWlseTogXCJPcGVuIFNhbnNcIiwgc2Fucy1zZXJpZjtcclxuICAgICAgICAgIHRleHQtdHJhbnNmb3JtOiB1cHBlcmNhc2U7XHJcbiAgICAgICAgICBmbGV4LWRpcmVjdGlvbjogJHtpbnB1dHMuaWNvblBvc2l0aW9uID09PSBcImFmdGVyXCJcclxuICAgICAgICAgICAgPyBcInJvdy1yZXZlcnNlXCJcclxuICAgICAgICAgICAgOiBcInJvd1wifTtcclxuICAgICAgICAgICYuaWNvbi1iZWZvcmUge1xyXG4gICAgICAgICAgICBpbWcuc3BhY2VkIHtcclxuICAgICAgICAgICAgICBtYXJnaW4tcmlnaHQ6IDE1cHg7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH1cclxuICAgICAgICAgICYuaWNvbi1hZnRlciB7XHJcbiAgICAgICAgICAgIGltZy5zcGFjZWQge1xyXG4gICAgICAgICAgICAgIG1hcmdpbi1sZWZ0OiAxNXB4O1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBpbWcge1xyXG4gICAgICAgICAgICB3aWR0aDogMjBweDtcclxuICAgICAgICAgICAgaGVpZ2h0OiAyMHB4O1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcbn1cclxuIl19