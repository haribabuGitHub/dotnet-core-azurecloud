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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWxpbmsuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vQGRpYWFzL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy1saW5rL2R4Yy1saW5rLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sVUFBVSxDQUFDO0FBQ3BDLE9BQU8sRUFDTCxTQUFTLEVBRVQsS0FBSyxFQUVMLFdBQVcsR0FFWixNQUFNLGVBQWUsQ0FBQztBQU92QixNQUFNLE9BQU8sZ0JBQWdCOzs7O0lBNkIzQixZQUFvQixLQUFlO1FBQWYsVUFBSyxHQUFMLEtBQUssQ0FBVTtRQWhCUCxZQUFPLEdBQVksSUFBSSxDQUFDO1FBQ3pCLFdBQU0sR0FBWSxLQUFLLENBQUM7UUFFbkQsa0JBQWEsR0FBRyxJQUFJLGVBQWUsQ0FBTTtZQUN2QyxLQUFLLEVBQUUsT0FBTztZQUNkLFVBQVUsRUFBRSxJQUFJO1lBQ2hCLFlBQVksRUFBRSxLQUFLO1lBQ25CLFFBQVEsRUFBRSxLQUFLO1lBQ2YsSUFBSSxFQUFFLElBQUk7WUFDVixPQUFPLEVBQUUsSUFBSTtZQUNiLFlBQVksRUFBRSxRQUFRO1lBQ3RCLElBQUksRUFBRSxJQUFJO1lBQ1YsU0FBUyxFQUFFLEtBQUs7WUFDaEIsTUFBTSxFQUFFLElBQUk7U0FDYixDQUFDLENBQUM7SUFFbUMsQ0FBQzs7OztJQUV2QyxRQUFRO1FBQ04sSUFBSSxDQUFDLFNBQVMsR0FBRyxHQUFHLElBQUksQ0FBQyxlQUFlLENBQUMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxRQUFRLEVBQUUsQ0FBQyxFQUFFLENBQUM7UUFDMUUsSUFBSSxJQUFJLENBQUMsS0FBSyxLQUFLLE1BQU0sRUFBRTtZQUN6QixJQUFJLENBQUMsT0FBTyxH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LFFBQVE7OztvQkFnQmQsS0FBSzt5QkFDTCxLQUFLOzJCQUNMLEtBQUs7dUJBQ0wsS0FBSzttQkFDTCxLQUFLO3NCQUNMLEtBQUs7MkJBQ0wsS0FBSzttQkFDTCxLQUFLO3dCQUNMLEtBQUs7cUJBQ0wsS0FBSzt3QkFFTCxXQUFXLFNBQUMsT0FBTztzQkFDbkIsV0FBVyxTQUFDLGFBQWE7cUJBQ3pCLFdBQVcsU0FBQyxZQUFZOzs7O0lBYnpCLGlDQUF1Qjs7SUFDdkIsc0NBQTZCOztJQUM3Qix3Q0FBK0I7O0lBQy9CLG9DQUEyQjs7SUFDM0IsZ0NBQXNCOztJQUN0QixtQ0FBeUI7O0lBQ3pCLHdDQUE4Qjs7SUFDOUIsZ0NBQXNCOztJQUN0QixxQ0FBNEI7O0lBQzVCLGtDQUF3Qjs7SUFFeEIscUNBQWdDOztJQUNoQyxtQ0FBb0Q7O0lBQ3BELGtDQUFtRDs7SUFFbkQseUNBV0c7Ozs7O0lBRVMsaUNBQXVCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tIFwiLi4vdXRpbHNcIjtcclxuaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgT25Jbml0LFxyXG4gIElucHV0LFxyXG4gIE91dHB1dCxcclxuICBIb3N0QmluZGluZyxcclxuICBTaW1wbGVDaGFuZ2VzLFxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtbGlua1wiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLWxpbmsuY29tcG9uZW50Lmh0bWxcIixcclxuICBwcm92aWRlcnM6IFtDc3NVdGlsc10sXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNMaW5rQ29tcG9uZW50IHtcclxuICBASW5wdXQoKSB0aGVtZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHVuZGVybGluZWQ6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgaW5oZXJpdENvbG9yOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVkOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIHRleHQ6IHN0cmluZztcclxuICBASW5wdXQoKSBpY29uU3JjOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgaWNvblBvc2l0aW9uOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgaHJlZjogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIG5ld1dpbmRvdzogYm9vbGVhbjtcclxuICBASW5wdXQoKSBtYXJnaW46IHN0cmluZztcclxuXHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgY2xhc3NOYW1lO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmxpZ2h0XCIpIGlzTGlnaHQ6IGJvb2xlYW4gPSB0cnVlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmRhcmtcIikgaXNEYXJrOiBib29sZWFuID0gZmFsc2U7XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgdGhlbWU6IFwibGlnaHRcIixcclxuICAgIHVuZGVybGluZWQ6IHRydWUsXHJcbiAgICBpbmhlcml0Q29sb3I6IGZhbHNlLFxyXG4gICAgZGlzYWJsZWQ6IGZhbHNlLFxyXG4gICAgdGV4dDogbnVsbCxcclxuICAgIGljb25TcmM6IG51bGwsXHJcbiAgICBpY29uUG9zaXRpb246IFwiYmVmb3JlXCIsXHJcbiAgICBocmVmOiBudWxsLFxyXG4gICAgbmV3V2luZG93OiBmYWxzZSxcclxuICAgIG1hcmdpbjogbnVsbCxcclxuICB9KTtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSB1dGlsczogQ3NzVXRpbHMpIHt9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICAgIGlmICh0aGlzLnRoZW1lID09PSBcImRhcmtcIikge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSBmYWxzZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSBmYWxzZTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKTogdm9pZCB7XHJcbiAgICBpZiAodGhpcy50aGVtZSA9PT0gXCJkYXJrXCIpIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gZmFsc2U7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gdHJ1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IHRydWU7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgICBjb25zdCBpbnB1dHMgPSBPYmplY3Qua2V5cyhjaGFuZ2VzKS5yZWR1Y2UoKHJlc3VsdCwgaXRlbSkgPT4ge1xyXG4gICAgICByZXN1bHRbaXRlbV0gPSBjaGFuZ2VzW2l0ZW1dLmN1cnJlbnRWYWx1ZTtcclxuICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgIH0sIHt9KTtcclxuXHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gIH1cclxuXHJcbiAgZ2V0RHluYW1pY1N0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgYSB7XHJcbiAgICAgICAgJHt0aGlzLnV0aWxzLmdldE1hcmdpbnMoaW5wdXRzLm1hcmdpbil9XHJcblxyXG4gICAgICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG4gICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgICAgbWF4LXdpZHRoOiAxMDAlO1xyXG4gICAgICAgIGZvbnQtc2l6ZTogMTZweDtcclxuICAgICAgICBwYWRkaW5nLWJvdHRvbTogMnB4O1xyXG4gICAgICAgIHRleHQtZGVjb3JhdGlvbjogbm9uZTtcclxuXHJcbiAgICAgICAgJHtcclxuICAgICAgICAgIGlucHV0cy51bmRlcmxpbmVkXHJcbiAgICAgICAgICAgID8gYHBhZGRpbmctYm90dG9tOiAxcHggIWltcG9ydGFudDtcclxuICAgICAgICBib3JkZXItYm90dG9tOiAxcHggc29saWQ7YFxyXG4gICAgICAgICAgICA6IGBgXHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICAke2lucHV0cy5kaXNhYmxlZCA/IFwicG9pbnRlci1ldmVudHM6IG5vbmU7XCIgOiBcIlwifVxyXG5cclxuICAgICAgICBjb2xvcjogJHtcclxuICAgICAgICAgIGlucHV0cy5kaXNhYmxlZFxyXG4gICAgICAgICAgICA/IGlucHV0cy50aGVtZSA9PT0gXCJsaWdodFwiXHJcbiAgICAgICAgICAgICAgPyBcInZhcigtLWRpc2FibGVkTGlnaHRUaGVtZSwgIzUyNTI1MilcIlxyXG4gICAgICAgICAgICAgIDogXCJ2YXIoLS1kaXNhYmxlZERhcmtUaGVtZSwgIzk1OTU5NSlcIlxyXG4gICAgICAgICAgICA6ICFpbnB1dHMuaW5oZXJpdENvbG9yXHJcbiAgICAgICAgICAgID8gaW5wdXRzLnRoZW1lID09PSBcImxpZ2h0XCJcclxuICAgICAgICAgICAgICA/IFwidmFyKC0tbGlnaHRUaGVtZUxpbmssICMwMDZCRjYpXCJcclxuICAgICAgICAgICAgICA6IFwidmFyKC0tZGFya1RoZW1lTGluaywgIzQ3OTdGRilcIlxyXG4gICAgICAgICAgICA6IGlucHV0cy50aGVtZSA9PT0gXCJkYXJrXCJcclxuICAgICAgICAgICAgPyBcInZhcigtLXdoaXRlLCAjRkZGRkZGKVwiXHJcbiAgICAgICAgICAgIDogYGluaGVyaXRgXHJcbiAgICAgICAgfSAhaW1wb3J0YW50O1xyXG5cclxuICAgICAgICAke3RoaXMuZ2V0U3RhdGVTdHlsZXMoaW5wdXRzKX1cclxuXHJcbiAgICAgICAgaW1nIHtcclxuICAgICAgICAgIHdpZHRoOiAxNnB4O1xyXG4gICAgICAgICAgaGVpZ2h0OiAxNnB4O1xyXG4gICAgICAgIH1cclxuICAgICAgICAuaWNvbi1iZWZvcmUge1xyXG4gICAgICAgICAgbWFyZ2luLXJpZ2h0OiA2cHg7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIC5pY29uLWFmdGVyIHtcclxuICAgICAgICAgIG1hcmdpbi1sZWZ0OiA2cHg7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBnZXRTdGF0ZVN0eWxlcyhpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgICY6aG92ZXIge1xyXG4gICAgICAgIGNvbG9yOiAke2lucHV0cy50aGVtZSA9PT0gXCJsaWdodFwiXHJcbiAgICAgICAgICA/IGB2YXIoLS1saWdodFRoZW1lTGluaywgIzAwNkJGNilgXHJcbiAgICAgICAgICA6IGB2YXIoLS1kYXJrVGhlbWVMaW5rLCAjNDc5N0ZGKWB9ICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgdGV4dC1kZWNvcmF0aW9uOiBub25lO1xyXG4gICAgICAgIHBhZGRpbmctYm90dG9tOiAxcHggIWltcG9ydGFudDtcclxuICAgICAgICBib3JkZXItYm90dG9tOiAxcHggc29saWQ7XHJcbiAgICAgICAgY3Vyc29yOiBwb2ludGVyO1xyXG4gICAgICB9XHJcblxyXG4gICAgICAmOnZpc2l0ZWQge1xyXG4gICAgICAgICR7IWlucHV0cy5kaXNhYmxlZFxyXG4gICAgICAgICAgPyBgY29sb3I6ICR7XHJcbiAgICAgICAgICAgICAgaW5wdXRzLnRoZW1lID09PSBcImxpZ2h0XCJcclxuICAgICAgICAgICAgICAgID8gYHZhcigtLWxpZ2h0VmlzaXRlZExpbmssICM4ODAwRjYpYFxyXG4gICAgICAgICAgICAgICAgOiBgdmFyKC0tZGFya1Zpc2l0ZWRMaW5rLCAjQzE3NUZGKWBcclxuICAgICAgICAgICAgfSAhaW1wb3J0YW50O2BcclxuICAgICAgICAgIDogXCJcIn1cclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcbn1cclxuIl19