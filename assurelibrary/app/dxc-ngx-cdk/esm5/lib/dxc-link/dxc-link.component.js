/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-link/dxc-link.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { BehaviorSubject } from "rxjs";
import { css } from "emotion";
import { CssUtils } from "../utils";
import { Component, Input, HostBinding, } from "@angular/core";
var DxcLinkComponent = /** @class */ (function () {
    function DxcLinkComponent(utils) {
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
    DxcLinkComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        if (this.theme === "dark") {
            this.isLight = false;
            this.isDark = true;
        }
        else {
            this.isLight = true;
            this.isDark = false;
        }
    };
    /**
     * @param {?} changes
     * @return {?}
     */
    DxcLinkComponent.prototype.ngOnChanges = /**
     * @param {?} changes
     * @return {?}
     */
    function (changes) {
        if (this.theme === "dark") {
            this.isLight = false;
            this.isDark = true;
        }
        else {
            this.isLight = true;
            this.isDark = false;
        }
        /** @type {?} */
        var inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        function (result, item) {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(tslib_1.__assign({}, this.defaultInputs.getValue(), inputs));
        this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
    };
    /**
     * @param {?} inputs
     * @return {?}
     */
    DxcLinkComponent.prototype.getDynamicStyle = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        return css(templateObject_1 || (templateObject_1 = tslib_1.__makeTemplateObject(["\n      a {\n        ", "\n\n        display: inline-flex;\n        align-items: center;\n        max-width: 100%;\n        font-size: 16px;\n        padding-bottom: 2px;\n        text-decoration: none;\n\n        ", "\n\n        ", "\n\n        color: ", " !important;\n\n        ", "\n\n        img {\n          width: 16px;\n          height: 16px;\n        }\n        .icon-before {\n          margin-right: 6px;\n        }\n        .icon-after {\n          margin-left: 6px;\n        }\n      }\n    "], ["\n      a {\n        ", "\n\n        display: inline-flex;\n        align-items: center;\n        max-width: 100%;\n        font-size: 16px;\n        padding-bottom: 2px;\n        text-decoration: none;\n\n        ",
            "\n\n        ", "\n\n        color: ",
            " !important;\n\n        ", "\n\n        img {\n          width: 16px;\n          height: 16px;\n        }\n        .icon-before {\n          margin-right: 6px;\n        }\n        .icon-after {\n          margin-left: 6px;\n        }\n      }\n    "])), this.utils.getMargins(inputs.margin), inputs.underlined
            ? "padding-bottom: 1px !important;\n        border-bottom: 1px solid;"
            : "", inputs.disabled ? "pointer-events: none;" : "", inputs.disabled
            ? inputs.theme === "light"
                ? "var(--disabledLightTheme, #525252)"
                : "var(--disabledDarkTheme, #959595)"
            : !inputs.inheritColor
                ? inputs.theme === "light"
                    ? "var(--lightThemeLink, #006BF6)"
                    : "var(--darkThemeLink, #4797FF)"
                : inputs.theme === "dark"
                    ? "var(--white, #FFFFFF)"
                    : "inherit", this.getStateStyles(inputs));
    };
    /**
     * @private
     * @param {?} inputs
     * @return {?}
     */
    DxcLinkComponent.prototype.getStateStyles = /**
     * @private
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        return css(templateObject_2 || (templateObject_2 = tslib_1.__makeTemplateObject(["\n      &:hover {\n        color: ", " !important;\n        text-decoration: none;\n        padding-bottom: 1px !important;\n        border-bottom: 1px solid;\n        cursor: pointer;\n      }\n\n      &:visited {\n        ", "\n      }\n    "], ["\n      &:hover {\n        color: ",
            " !important;\n        text-decoration: none;\n        padding-bottom: 1px !important;\n        border-bottom: 1px solid;\n        cursor: pointer;\n      }\n\n      &:visited {\n        ",
            "\n      }\n    "])), inputs.theme === "light"
            ? "var(--lightThemeLink, #006BF6)"
            : "var(--darkThemeLink, #4797FF)", !inputs.disabled
            ? "color: " + (inputs.theme === "light"
                ? "var(--lightVisitedLink, #8800F6)"
                : "var(--darkVisitedLink, #C175FF)") + " !important;"
            : "");
    };
    DxcLinkComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-link",
                    template: "<a\r\n  [href]=\"href\"\r\n  [target]=\"newWindow? '_blank' : '_self'\"\r\n>\r\n  <img \r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition === 'before'\"\r\n    class=\"icon-before\"\r\n  />\r\n  {{text}}\r\n  <img \r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition === 'after'\"\r\n    class=\"icon-after\"\r\n  />\r\n</a>",
                    providers: [CssUtils]
                }] }
    ];
    /** @nocollapse */
    DxcLinkComponent.ctorParameters = function () { return [
        { type: CssUtils }
    ]; };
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
    return DxcLinkComponent;
}());
export { DxcLinkComponent };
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
var templateObject_1, templateObject_2;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWxpbmsuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLWxpbmsvZHhjLWxpbmsuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUFBLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sVUFBVSxDQUFDO0FBQ3BDLE9BQU8sRUFDTCxTQUFTLEVBRVQsS0FBSyxFQUVMLFdBQVcsR0FFWixNQUFNLGVBQWUsQ0FBQztBQUV2QjtJQWtDRSwwQkFBb0IsS0FBZTtRQUFmLFVBQUssR0FBTCxLQUFLLENBQVU7UUFoQlAsWUFBTyxHQUFZLElBQUksQ0FBQztRQUN6QixXQUFNLEdBQVksS0FBSyxDQUFDO1FBRW5ELGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsS0FBSyxFQUFFLE9BQU87WUFDZCxVQUFVLEVBQUUsSUFBSTtZQUNoQixZQUFZLEVBQUUsS0FBSztZQUNuQixRQUFRLEVBQUUsS0FBSztZQUNmLElBQUksRUFBRSxJQUFJO1lBQ1YsT0FBTyxFQUFFLElBQUk7WUFDYixZQUFZLEVBQUUsUUFBUTtZQUN0QixJQUFJLEVBQUUsSUFBSTtZQUNWLFNBQVMsRUFBRSxLQUFLO1lBQ2hCLE1BQU0sRUFBRSxJQUFJO1NBQ2IsQ0FBQyxDQUFDO0lBRW1DLENBQUM7Ozs7SUFFdkMsbUNBQVE7OztJQUFSO1FBQ0UsSUFBSSxDQUFDLFNBQVMsR0FBRyxLQUFHLElBQUksQ0FBQyxlQUFlLENBQUMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxRQUFRLEVBQUUsQ0FBRyxDQUFDO1FBQzFFLElBQUksSUFBSSxDQUFDLEtBQUssS0FBSyxNQUFNLEVBQUU7WUFDekIsSUFBSSxDQUFDLE9BQU8sR0FBRyxLQUFLLENBQUM7WUFDckIsSUFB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QixrWEFBd0M7b0JBQ3hDLFNBQVMsRUFBRSxDQUFDLFFBQVEsQ0FBQztpQkFDdEI7Ozs7Z0JBZFEsUUFBUTs7O3dCQWdCZCxLQUFLOzZCQUNMLEtBQUs7K0JBQ0wsS0FBSzsyQkFDTCxLQUFLO3VCQUNMLEtBQUs7MEJBQ0wsS0FBSzsrQkFDTCxLQUFLO3VCQUNMLEtBQUs7NEJBQ0wsS0FBSzt5QkFDTCxLQUFLOzRCQUVMLFdBQVcsU0FBQyxPQUFPOzBCQUNuQixXQUFXLFNBQUMsYUFBYTt5QkFDekIsV0FBVyxTQUFDLFlBQVk7O0lBdUgzQix1QkFBQztDQUFBLEFBMUlELElBMElDO1NBcklZLGdCQUFnQjs7O0lBQzNCLGlDQUF1Qjs7SUFDdkIsc0NBQTZCOztJQUM3Qix3Q0FBK0I7O0lBQy9CLG9DQUEyQjs7SUFDM0IsZ0NBQXNCOztJQUN0QixtQ0FBeUI7O0lBQ3pCLHdDQUE4Qjs7SUFDOUIsZ0NBQXNCOztJQUN0QixxQ0FBNEI7O0lBQzVCLGtDQUF3Qjs7SUFFeEIscUNBQWdDOztJQUNoQyxtQ0FBb0Q7O0lBQ3BELGtDQUFtRDs7SUFFbkQseUNBV0c7Ozs7O0lBRVMsaUNBQXVCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tIFwiLi4vdXRpbHNcIjtcclxuaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgT25Jbml0LFxyXG4gIElucHV0LFxyXG4gIE91dHB1dCxcclxuICBIb3N0QmluZGluZyxcclxuICBTaW1wbGVDaGFuZ2VzLFxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtbGlua1wiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLWxpbmsuY29tcG9uZW50Lmh0bWxcIixcclxuICBwcm92aWRlcnM6IFtDc3NVdGlsc10sXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNMaW5rQ29tcG9uZW50IHtcclxuICBASW5wdXQoKSB0aGVtZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHVuZGVybGluZWQ6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgaW5oZXJpdENvbG9yOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVkOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIHRleHQ6IHN0cmluZztcclxuICBASW5wdXQoKSBpY29uU3JjOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgaWNvblBvc2l0aW9uOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgaHJlZjogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIG5ld1dpbmRvdzogYm9vbGVhbjtcclxuICBASW5wdXQoKSBtYXJnaW46IHN0cmluZztcclxuXHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgY2xhc3NOYW1lO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmxpZ2h0XCIpIGlzTGlnaHQ6IGJvb2xlYW4gPSB0cnVlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmRhcmtcIikgaXNEYXJrOiBib29sZWFuID0gZmFsc2U7XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgdGhlbWU6IFwibGlnaHRcIixcclxuICAgIHVuZGVybGluZWQ6IHRydWUsXHJcbiAgICBpbmhlcml0Q29sb3I6IGZhbHNlLFxyXG4gICAgZGlzYWJsZWQ6IGZhbHNlLFxyXG4gICAgdGV4dDogbnVsbCxcclxuICAgIGljb25TcmM6IG51bGwsXHJcbiAgICBpY29uUG9zaXRpb246IFwiYmVmb3JlXCIsXHJcbiAgICBocmVmOiBudWxsLFxyXG4gICAgbmV3V2luZG93OiBmYWxzZSxcclxuICAgIG1hcmdpbjogbnVsbCxcclxuICB9KTtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSB1dGlsczogQ3NzVXRpbHMpIHt9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICAgIGlmICh0aGlzLnRoZW1lID09PSBcImRhcmtcIikge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSBmYWxzZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSBmYWxzZTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKTogdm9pZCB7XHJcbiAgICBpZiAodGhpcy50aGVtZSA9PT0gXCJkYXJrXCIpIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gZmFsc2U7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gdHJ1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IHRydWU7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgICBjb25zdCBpbnB1dHMgPSBPYmplY3Qua2V5cyhjaGFuZ2VzKS5yZWR1Y2UoKHJlc3VsdCwgaXRlbSkgPT4ge1xyXG4gICAgICByZXN1bHRbaXRlbV0gPSBjaGFuZ2VzW2l0ZW1dLmN1cnJlbnRWYWx1ZTtcclxuICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgIH0sIHt9KTtcclxuXHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gIH1cclxuXHJcbiAgZ2V0RHluYW1pY1N0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgYSB7XHJcbiAgICAgICAgJHt0aGlzLnV0aWxzLmdldE1hcmdpbnMoaW5wdXRzLm1hcmdpbil9XHJcblxyXG4gICAgICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG4gICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgICAgbWF4LXdpZHRoOiAxMDAlO1xyXG4gICAgICAgIGZvbnQtc2l6ZTogMTZweDtcclxuICAgICAgICBwYWRkaW5nLWJvdHRvbTogMnB4O1xyXG4gICAgICAgIHRleHQtZGVjb3JhdGlvbjogbm9uZTtcclxuXHJcbiAgICAgICAgJHtcclxuICAgICAgICAgIGlucHV0cy51bmRlcmxpbmVkXHJcbiAgICAgICAgICAgID8gYHBhZGRpbmctYm90dG9tOiAxcHggIWltcG9ydGFudDtcclxuICAgICAgICBib3JkZXItYm90dG9tOiAxcHggc29saWQ7YFxyXG4gICAgICAgICAgICA6IGBgXHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICAke2lucHV0cy5kaXNhYmxlZCA/IFwicG9pbnRlci1ldmVudHM6IG5vbmU7XCIgOiBcIlwifVxyXG5cclxuICAgICAgICBjb2xvcjogJHtcclxuICAgICAgICAgIGlucHV0cy5kaXNhYmxlZFxyXG4gICAgICAgICAgICA/IGlucHV0cy50aGVtZSA9PT0gXCJsaWdodFwiXHJcbiAgICAgICAgICAgICAgPyBcInZhcigtLWRpc2FibGVkTGlnaHRUaGVtZSwgIzUyNTI1MilcIlxyXG4gICAgICAgICAgICAgIDogXCJ2YXIoLS1kaXNhYmxlZERhcmtUaGVtZSwgIzk1OTU5NSlcIlxyXG4gICAgICAgICAgICA6ICFpbnB1dHMuaW5oZXJpdENvbG9yXHJcbiAgICAgICAgICAgID8gaW5wdXRzLnRoZW1lID09PSBcImxpZ2h0XCJcclxuICAgICAgICAgICAgICA/IFwidmFyKC0tbGlnaHRUaGVtZUxpbmssICMwMDZCRjYpXCJcclxuICAgICAgICAgICAgICA6IFwidmFyKC0tZGFya1RoZW1lTGluaywgIzQ3OTdGRilcIlxyXG4gICAgICAgICAgICA6IGlucHV0cy50aGVtZSA9PT0gXCJkYXJrXCJcclxuICAgICAgICAgICAgPyBcInZhcigtLXdoaXRlLCAjRkZGRkZGKVwiXHJcbiAgICAgICAgICAgIDogYGluaGVyaXRgXHJcbiAgICAgICAgfSAhaW1wb3J0YW50O1xyXG5cclxuICAgICAgICAke3RoaXMuZ2V0U3RhdGVTdHlsZXMoaW5wdXRzKX1cclxuXHJcbiAgICAgICAgaW1nIHtcclxuICAgICAgICAgIHdpZHRoOiAxNnB4O1xyXG4gICAgICAgICAgaGVpZ2h0OiAxNnB4O1xyXG4gICAgICAgIH1cclxuICAgICAgICAuaWNvbi1iZWZvcmUge1xyXG4gICAgICAgICAgbWFyZ2luLXJpZ2h0OiA2cHg7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIC5pY29uLWFmdGVyIHtcclxuICAgICAgICAgIG1hcmdpbi1sZWZ0OiA2cHg7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBnZXRTdGF0ZVN0eWxlcyhpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgICY6aG92ZXIge1xyXG4gICAgICAgIGNvbG9yOiAke2lucHV0cy50aGVtZSA9PT0gXCJsaWdodFwiXHJcbiAgICAgICAgICA/IGB2YXIoLS1saWdodFRoZW1lTGluaywgIzAwNkJGNilgXHJcbiAgICAgICAgICA6IGB2YXIoLS1kYXJrVGhlbWVMaW5rLCAjNDc5N0ZGKWB9ICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgdGV4dC1kZWNvcmF0aW9uOiBub25lO1xyXG4gICAgICAgIHBhZGRpbmctYm90dG9tOiAxcHggIWltcG9ydGFudDtcclxuICAgICAgICBib3JkZXItYm90dG9tOiAxcHggc29saWQ7XHJcbiAgICAgICAgY3Vyc29yOiBwb2ludGVyO1xyXG4gICAgICB9XHJcblxyXG4gICAgICAmOnZpc2l0ZWQge1xyXG4gICAgICAgICR7IWlucHV0cy5kaXNhYmxlZFxyXG4gICAgICAgICAgPyBgY29sb3I6ICR7XHJcbiAgICAgICAgICAgICAgaW5wdXRzLnRoZW1lID09PSBcImxpZ2h0XCJcclxuICAgICAgICAgICAgICAgID8gYHZhcigtLWxpZ2h0VmlzaXRlZExpbmssICM4ODAwRjYpYFxyXG4gICAgICAgICAgICAgICAgOiBgdmFyKC0tZGFya1Zpc2l0ZWRMaW5rLCAjQzE3NUZGKWBcclxuICAgICAgICAgICAgfSAhaW1wb3J0YW50O2BcclxuICAgICAgICAgIDogXCJcIn1cclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcbn1cclxuIl19