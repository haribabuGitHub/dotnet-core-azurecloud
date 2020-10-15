/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-link/dxc-link.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { BehaviorSubject } from "rxjs";
import { css } from "emotion";
import { CssUtils } from "../utils";
import { Component, Input, HostBinding, } from "@angular/core";
export class DxcLinkComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
        this.utils = utils;
        this.isLight = true;
        this.isDark = false;
        this.defaultInputs = new BehaviorSubject({
            theme: "light",
            underlined: true,
            inheritColor: false,
            disabled: false,
            text: null,
            iconSrc: null,
            iconPosition: "before",
            href: null,
            newWindow: false,
            margin: null,
        });
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        if (this.theme === "dark") {
            this.isLight = false;
            this.isDark = true;
        }
        else {
            this.isLight = true;
            this.isDark = false;
        }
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
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      a {
        ${this.utils.getMargins(inputs.margin)}

        display: inline-flex;
        align-items: center;
        max-width: 100%;
        font-size: 16px;
        padding-bottom: 2px;
        text-decoration: none;

        ${inputs.underlined
            ? `padding-bottom: 1px !important;
        border-bottom: 1px solid;`
            : ``}

        ${inputs.disabled ? "pointer-events: none;" : ""}

        color: ${inputs.disabled
            ? inputs.theme === "light"
                ? "var(--disabledLightTheme, #525252)"
                : "var(--disabledDarkTheme, #959595)"
            : !inputs.inheritColor
                ? inputs.theme === "light"
                    ? "var(--lightThemeLink, #006BF6)"
                    : "var(--darkThemeLink, #4797FF)"
                : inputs.theme === "dark"
                    ? "var(--white, #FFFFFF)"
                    : `inherit`} !important;

        ${this.getStateStyles(inputs)}

        img {
          width: 16px;
          height: 16px;
        }
        .icon-before {
          margin-right: 6px;
        }
        .icon-after {
          margin-left: 6px;
        }
      }
    `;
    }
    /**
     * @private
     * @param {?} inputs
     * @return {?}
     */
    getStateStyles(inputs) {
        return css `
      &:hover {
        color: ${inputs.theme === "light"
            ? `var(--lightThemeLink, #006BF6)`
            : `var(--darkThemeLink, #4797FF)`} !important;
        text-decoration: none;
        padding-bottom: 1px !important;
        border-bottom: 1px solid;
        cursor: pointer;
      }

      &:visited {
        ${!inputs.disabled
            ? `color: ${inputs.theme === "light"
                ? `var(--lightVisitedLink, #8800F6)`
                : `var(--darkVisitedLink, #C175FF)`} !important;`
            : ""}
      }
    `;
    }
}
DxcLinkComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-link",
                template: "<a\r\n  [href]=\"href\"\r\n  [target]=\"newWindow? '_blank' : '_self'\"\r\n>\r\n  <img \r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition === 'before'\"\r\n    class=\"icon-before\"\r\n  />\r\n  {{text}}\r\n  <img \r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition === 'after'\"\r\n    class=\"icon-after\"\r\n  />\r\n</a>",
                providers: [CssUtils]
            }] }
];
/** @nocollapse */
DxcLinkComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcLinkComponent.propDecorators = {
    theme: [{ type: Input }],
    underlined: [{ type: Input }],
    inheritColor: [{ type: Input }],
    disabled: [{ type: Input }],
    text: [{ type: Input }],
    iconSrc: [{ type: Input }],
    iconPosition: [{ type: Input }],
    href: [{ type: Input }],
    newWindow: [{ type: Input }],
    margin: [{ type: Input }],
    className: [{ type: HostBinding, args: ["class",] }],
    isLight: [{ type: HostBinding, args: ["class.light",] }],
    isDark: [{ type: HostBinding, args: ["class.dark",] }]
};
if (false) {
    /** @type {?} */
    DxcLinkComponent.prototype.theme;
    /** @type {?} */
    DxcLinkComponent.prototype.underlined;
    /** @type {?} */
    DxcLinkComponent.prototype.inheritColor;
    /** @type {?} */
    DxcLinkComponent.prototype.disabled;
    /** @type {?} */
    DxcLinkComponent.prototype.text;
    /** @type {?} */
    DxcLinkComponent.prototype.iconSrc;
    /** @type {?} */
    DxcLinkComponent.prototype.iconPosition;
    /** @type {?} */
    DxcLinkComponent.prototype.href;
    /** @type {?} */
    DxcLinkComponent.prototype.newWindow;
    /** @type {?} */
    DxcLinkComponent.prototype.margin;
    /** @type {?} */
    DxcLinkComponent.prototype.className;
    /** @type {?} */
    DxcLinkComponent.prototype.isLight;
    /** @type {?} */
    DxcLinkComponent.prototype.isDark;
    /** @type {?} */
    DxcLinkComponent.prototype.defaultInputs;
    /**
     * @type {?}
     * @private
     */
    DxcLinkComponent.prototype.utils;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWxpbmsuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLWxpbmsvZHhjLWxpbmsuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUN2QyxPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQzlCLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFDcEMsT0FBTyxFQUNMLFNBQVMsRUFFVCxLQUFLLEVBRUwsV0FBVyxHQUVaLE1BQU0sZUFBZSxDQUFDO0FBT3ZCLE1BQU0sT0FBTyxnQkFBZ0I7Ozs7SUE2QjNCLFlBQW9CLEtBQWU7UUFBZixVQUFLLEdBQUwsS0FBSyxDQUFVO1FBaEJQLFlBQU8sR0FBWSxJQUFJLENBQUM7UUFDekIsV0FBTSxHQUFZLEtBQUssQ0FBQztRQUVuRCxrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLEtBQUssRUFBRSxPQUFPO1lBQ2QsVUFBVSxFQUFFLElBQUk7WUFDaEIsWUFBWSxFQUFFLEtBQUs7WUFDbkIsUUFBUSxFQUFFLEtBQUs7WUFDZixJQUFJLEVBQUUsSUFBSTtZQUNWLE9BQU8sRUFBRSxJQUFJO1lBQ2IsWUFBWSxFQUFFLFFBQVE7WUFDdEIsSUFBSSxFQUFFLElBQUk7WUFDVixTQUFTLEVBQUUsS0FBSztZQUNoQixNQUFNLEVBQUUsSUFBSTtTQUNiLENBQUMsQ0FBQztJQUVtQyxDQUFDOzs7O0lBRXZDLFFBQVE7UUFDTixJQUFJLENBQUMsU0FBUyxHQUFHLEdBQUcsSUFBSSxDQUFDLGVBQWUsQ0FBQyxJQUFJLENBQUMsYUFBYSxDQUFDLFFBQVEsRUFBRSxDQUFDLEVBQUUsQ0FBQztRQUMxRSxJQUFJLElBQUksQ0FBQyxLQUFLLEtBQUssTUFBTSxFQUFFO1lBQ3pCLElBQUksQ0FBQyxPQUFPLEdBQUcsS0FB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O29CQWdCZCxLQUFLO3lCQUNMLEtBQUs7MkJBQ0wsS0FBSzt1QkFDTCxLQUFLO21CQUNMLEtBQUs7c0JBQ0wsS0FBSzsyQkFDTCxLQUFLO21CQUNMLEtBQUs7d0JBQ0wsS0FBSztxQkFDTCxLQUFLO3dCQUVMLFdBQVcsU0FBQyxPQUFPO3NCQUNuQixXQUFXLFNBQUMsYUFBYTtxQkFDekIsV0FBVyxTQUFDLFlBQVk7Ozs7SUFiekIsaUNBQXVCOztJQUN2QixzQ0FBNkI7O0lBQzdCLHdDQUErQjs7SUFDL0Isb0NBQTJCOztJQUMzQixnQ0FBc0I7O0lBQ3RCLG1DQUF5Qjs7SUFDekIsd0NBQThCOztJQUM5QixnQ0FBc0I7O0lBQ3RCLHFDQUE0Qjs7SUFDNUIsa0NBQXdCOztJQUV4QixxQ0FBZ0M7O0lBQ2hDLG1DQUFvRDs7SUFDcEQsa0NBQW1EOztJQUVuRCx5Q0FXRzs7Ozs7SUFFUyxpQ0FBdUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tIFwicnhqc1wiO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gXCIuLi91dGlsc1wiO1xyXG5pbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBPbkluaXQsXHJcbiAgSW5wdXQsXHJcbiAgT3V0cHV0LFxyXG4gIEhvc3RCaW5kaW5nLFxyXG4gIFNpbXBsZUNoYW5nZXMsXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1saW5rXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtbGluay5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHByb3ZpZGVyczogW0Nzc1V0aWxzXSxcclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y0xpbmtDb21wb25lbnQge1xyXG4gIEBJbnB1dCgpIHRoZW1lOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgdW5kZXJsaW5lZDogYm9vbGVhbjtcclxuICBASW5wdXQoKSBpbmhlcml0Q29sb3I6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgZGlzYWJsZWQ6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgdGV4dDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGljb25TcmM6IHN0cmluZztcclxuICBASW5wdXQoKSBpY29uUG9zaXRpb246IHN0cmluZztcclxuICBASW5wdXQoKSBocmVmOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgbmV3V2luZG93OiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIG1hcmdpbjogc3RyaW5nO1xyXG5cclxuICBASG9zdEJpbmRpbmcoXCJjbGFzc1wiKSBjbGFzc05hbWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MubGlnaHRcIikgaXNMaWdodDogYm9vbGVhbiA9IHRydWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuZGFya1wiKSBpc0Rhcms6IGJvb2xlYW4gPSBmYWxzZTtcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICB0aGVtZTogXCJsaWdodFwiLFxyXG4gICAgdW5kZXJsaW5lZDogdHJ1ZSxcclxuICAgIGluaGVyaXRDb2xvcjogZmFsc2UsXHJcbiAgICBkaXNhYmxlZDogZmFsc2UsXHJcbiAgICB0ZXh0OiBudWxsLFxyXG4gICAgaWNvblNyYzogbnVsbCxcclxuICAgIGljb25Qb3NpdGlvbjogXCJiZWZvcmVcIixcclxuICAgIGhyZWY6IG51bGwsXHJcbiAgICBuZXdXaW5kb3c6IGZhbHNlLFxyXG4gICAgbWFyZ2luOiBudWxsLFxyXG4gIH0pO1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIHV0aWxzOiBDc3NVdGlscykge31cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gICAgaWYgKHRoaXMudGhlbWUgPT09IFwiZGFya1wiKSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IGZhbHNlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IHRydWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSB0cnVlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IGZhbHNlO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGlmICh0aGlzLnRoZW1lID09PSBcImRhcmtcIikge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSBmYWxzZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSBmYWxzZTtcclxuICAgIH1cclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG5cclxuICAgIHRoaXMuZGVmYXVsdElucHV0cy5uZXh0KHsgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIC4uLmlucHV0cyB9KTtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBhIHtcclxuICAgICAgICAke3RoaXMudXRpbHMuZ2V0TWFyZ2lucyhpbnB1dHMubWFyZ2luKX1cclxuXHJcbiAgICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgICBtYXgtd2lkdGg6IDEwMCU7XHJcbiAgICAgICAgZm9udC1zaXplOiAxNnB4O1xyXG4gICAgICAgIHBhZGRpbmctYm90dG9tOiAycHg7XHJcbiAgICAgICAgdGV4dC1kZWNvcmF0aW9uOiBub25lO1xyXG5cclxuICAgICAgICAke1xyXG4gICAgICAgICAgaW5wdXRzLnVuZGVybGluZWRcclxuICAgICAgICAgICAgPyBgcGFkZGluZy1ib3R0b206IDFweCAhaW1wb3J0YW50O1xyXG4gICAgICAgIGJvcmRlci1ib3R0b206IDFweCBzb2xpZDtgXHJcbiAgICAgICAgICAgIDogYGBcclxuICAgICAgICB9XHJcblxyXG4gICAgICAgICR7aW5wdXRzLmRpc2FibGVkID8gXCJwb2ludGVyLWV2ZW50czogbm9uZTtcIiA6IFwiXCJ9XHJcblxyXG4gICAgICAgIGNvbG9yOiAke1xyXG4gICAgICAgICAgaW5wdXRzLmRpc2FibGVkXHJcbiAgICAgICAgICAgID8gaW5wdXRzLnRoZW1lID09PSBcImxpZ2h0XCJcclxuICAgICAgICAgICAgICA/IFwidmFyKC0tZGlzYWJsZWRMaWdodFRoZW1lLCAjNTI1MjUyKVwiXHJcbiAgICAgICAgICAgICAgOiBcInZhcigtLWRpc2FibGVkRGFya1RoZW1lLCAjOTU5NTk1KVwiXHJcbiAgICAgICAgICAgIDogIWlucHV0cy5pbmhlcml0Q29sb3JcclxuICAgICAgICAgICAgPyBpbnB1dHMudGhlbWUgPT09IFwibGlnaHRcIlxyXG4gICAgICAgICAgICAgID8gXCJ2YXIoLS1saWdodFRoZW1lTGluaywgIzAwNkJGNilcIlxyXG4gICAgICAgICAgICAgIDogXCJ2YXIoLS1kYXJrVGhlbWVMaW5rLCAjNDc5N0ZGKVwiXHJcbiAgICAgICAgICAgIDogaW5wdXRzLnRoZW1lID09PSBcImRhcmtcIlxyXG4gICAgICAgICAgICA/IFwidmFyKC0td2hpdGUsICNGRkZGRkYpXCJcclxuICAgICAgICAgICAgOiBgaW5oZXJpdGBcclxuICAgICAgICB9ICFpbXBvcnRhbnQ7XHJcblxyXG4gICAgICAgICR7dGhpcy5nZXRTdGF0ZVN0eWxlcyhpbnB1dHMpfVxyXG5cclxuICAgICAgICBpbWcge1xyXG4gICAgICAgICAgd2lkdGg6IDE2cHg7XHJcbiAgICAgICAgICBoZWlnaHQ6IDE2cHg7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIC5pY29uLWJlZm9yZSB7XHJcbiAgICAgICAgICBtYXJnaW4tcmlnaHQ6IDZweDtcclxuICAgICAgICB9XHJcbiAgICAgICAgLmljb24tYWZ0ZXIge1xyXG4gICAgICAgICAgbWFyZ2luLWxlZnQ6IDZweDtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGdldFN0YXRlU3R5bGVzKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgJjpob3ZlciB7XHJcbiAgICAgICAgY29sb3I6ICR7aW5wdXRzLnRoZW1lID09PSBcImxpZ2h0XCJcclxuICAgICAgICAgID8gYHZhcigtLWxpZ2h0VGhlbWVMaW5rLCAjMDA2QkY2KWBcclxuICAgICAgICAgIDogYHZhcigtLWRhcmtUaGVtZUxpbmssICM0Nzk3RkYpYH0gIWltcG9ydGFudDtcclxuICAgICAgICB0ZXh0LWRlY29yYXRpb246IG5vbmU7XHJcbiAgICAgICAgcGFkZGluZy1ib3R0b206IDFweCAhaW1wb3J0YW50O1xyXG4gICAgICAgIGJvcmRlci1ib3R0b206IDFweCBzb2xpZDtcclxuICAgICAgICBjdXJzb3I6IHBvaW50ZXI7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgICY6dmlzaXRlZCB7XHJcbiAgICAgICAgJHshaW5wdXRzLmRpc2FibGVkXHJcbiAgICAgICAgICA/IGBjb2xvcjogJHtcclxuICAgICAgICAgICAgICBpbnB1dHMudGhlbWUgPT09IFwibGlnaHRcIlxyXG4gICAgICAgICAgICAgICAgPyBgdmFyKC0tbGlnaHRWaXNpdGVkTGluaywgIzg4MDBGNilgXHJcbiAgICAgICAgICAgICAgICA6IGB2YXIoLS1kYXJrVmlzaXRlZExpbmssICNDMTc1RkYpYFxyXG4gICAgICAgICAgICB9ICFpbXBvcnRhbnQ7YFxyXG4gICAgICAgICAgOiBcIlwifVxyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxufVxyXG4iXX0=