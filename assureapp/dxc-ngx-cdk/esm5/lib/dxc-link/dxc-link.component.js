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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWxpbmsuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vQGRpYWFzL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy1saW5rL2R4Yy1saW5rLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUNwQyxPQUFPLEVBQ0wsU0FBUyxFQUVULEtBQUssRUFFTCxXQUFXLEdBRVosTUFBTSxlQUFlLENBQUM7QUFFdkI7SUFrQ0UsMEJBQW9CLEtBQWU7UUFBZixVQUFLLEdBQUwsS0FBSyxDQUFVO1FBaEJQLFlBQU8sR0FBWSxJQUFJLENBQUM7UUFDekIsV0FBTSxHQUFZLEtBQUssQ0FBQztRQUVuRCxrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLEtBQUssRUFBRSxPQUFPO1lBQ2QsVUFBVSxFQUFFLElBQUk7WUFDaEIsWUFBWSxFQUFFLEtBQUs7WUFDbkIsUUFBUSxFQUFFLEtBQUs7WUFDZixJQUFJLEVBQUUsSUFBSTtZQUNWLE9BQU8sRUFBRSxJQUFJO1lBQ2IsWUFBWSxFQUFFLFFBQVE7WUFDdEIsSUFBSSxFQUFFLElBQUk7WUFDVixTQUFTLEVBQUUsS0FBSztZQUNoQixNQUFNLEVBQUUsSUFBSTtTQUNiLENBQUMsQ0FBQztJQUVtQyxDQUFDOzs7O0lBRXZDLG1DQUFROzs7SUFBUjtRQUNFLElBQUksQ0FBQyxTQUFTLEdBQUcsS0FBRyxJQUFJLENBQUMsZUFBZSxDQUFDLElBQUksQ0FBQyxhQUFhLENBQUMsUUFBUSxFQUFFLENBQUcsQ0FBQztRQUMxRSxJQUFJLElBQUksQ0FBQyxLQUFLLEtBQUssTUFBTSxFQUFFO1lBQ3pCLElBQUksQ0FBQyxPQUFPLEdBQUcsS0FBSyxDQUFDO1lBQ3JCLElBQUksQ0FBQyxNQUFNLEdBQUcsSUFBSSxDQUFDO1NBQ3BCO2FBQU07WUFDTCxJQUFJLENBQUMsT0FBTyxHQUFHLElBQUksQ0FBQztZQUNwQixJQUFJLENBQUMsTUFBTSxHQUFHLEtBQUssQ0FBQztTQUNyQjtJQUNILENBQUM7Ozs7O0lBRU0sc0NBQVc7Ozs7SUFBbEIsVUFBbUIsT0FBc0I7UUFDdkMsSUFBSSxJQUFJLENBQUMsS0FBSyxLQUFLLE1BQU0sRUFBRTtZQUN6QixJQUFJLENBQUMsT0FBTyxHQUFHLEtBQUssQ0FBQztZQUNyQixJQUFJLENBQUMsTUFBTSxHQUFHLElBQUksQ0FBQztTQUNwQjthQUFNO1lBQ0wsSUFBSSxDQUFDLE9BQU8sR0FBRyxJQUFJLENBQUM7WUFDcEIsSUFBSSxDQUFDLE1BQU0sR0FBRyxLQUFLLENBQUM7U0FDckI7O1lBQ0ssTUFBTSxHQUFHLE1BQU0sQ0FBQyxJQUFJLENBQUMsT0FBTyxDQUFDLENBQUMsTUFBTTs7Ozs7UUFBQyxVQUFDLE1BQU0sRUFBRSxJQUFJO1lBQ3RELE1BQU0sQ0FBQyxJQUFJLENBQUMsR0FBRyxPQUFPLENBQUMsSUFBSSxDQUFDLENBQUMsWUFBWSxDQUFDO1lBQzFDLE9BQU8sTUFBTSxDQUFDO1FBQ2hCLENBQUMsR0FBRSxFQUFFLENBQUM7UUFFTixJQUFJLENBQUMsYUFBYSxDQUFDLElBQUksc0JBQU0sSUFBSSxDQUFDLGFBQWEsQ0FBQyxRQUFRLEVBQUUsRUFBSyxNQUFNLEVBQUcsQ0FBQztRQUN6RSxJQUFJLENBQUMsU0FBUyxHQUFHLEtBQUcsSUFBSSxDQUFDLGVBQWUsQ0FBQyxJQUFJLENBQUMsYUFBYSxDQUFDLFFBQVEsRUFBRSxDQUFHLENBQUM7SUFDNUUsQ0FBQzs7Ozs7SUFFRCwwQ0FBZTs7OztJQUFmLFVBQWdCLE1BQU07UUFDcEIsT0FBTyxHQUFHLHNrQkFBQSx1QkFFSixFQUFvQywrTEFTcEM7WUFLRixjQUVFLEVBQThDLHFCQUV2QztZQVlULDBCQUVFLEVBQTJCLDhOQWFoQyxLQTdDSyxJQUFJLENBQUMsS0FBSyxDQUFDLFVBQVUsQ0FBQyxNQUFNLENBQUMsTUFBTSxDQUFDLEVBVXBDLE1BQU0sQ0FBQyxVQUFVO1lBQ2YsQ0FBQyxDQUFDLG9FQUNvQjtZQUN0QixDQUFDLENBQUMsRUFBRSxFQUdOLE1BQU0sQ0FBQyxRQUFRLENBQUMsQ0FBQyxDQUFDLHVCQUF1QixDQUFDLENBQUMsQ0FBQyxFQUFFLEVBRzlDLE1BQU0sQ0FBQyxRQUFRO1lBQ2IsQ0FBQyxDQUFDLE1BQU0sQ0FBQyxLQUFLLEtBQUssT0FBTztnQkFDeEIsQ0FBQyxDQUFDLG9DQUFvQztnQkFDdEMsQ0FBQyxDQUFDLG1DQUFtQztZQUN2QyxDQUFDLENBQUMsQ0FBQyxNQUFNLENBQUMsWUFBWTtnQkFDdEIsQ0FBQyxDQUFDLE1BQU0sQ0FBQyxLQUFLLEtBQUssT0FBTztvQkFDeEIsQ0FBQyxDQUFDLGdDQUFnQztvQkFDbEMsQ0FBQyxDQUFDLCtCQUErQjtnQkFDbkMsQ0FBQyxDQUFDLE1BQU0sQ0FBQyxLQUFLLEtBQUssTUFBTTtvQkFDekIsQ0FBQyxDQUFDLHVCQUF1QjtvQkFDekIsQ0FBQyxDQUFDLFNBQVMsRUFHYixJQUFJLENBQUMsY0FBYyxDQUFDLE1BQU0sQ0FBQyxFQWEvQjtJQUNKLENBQUM7Ozs7OztJQUVPLHlDQUFjOzs7OztJQUF0QixVQUF1QixNQUFNO1FBQzNCLE9BQU8sR0FBRyxnVUFBQSxvQ0FFRztZQUUwQiw0TEFRakM7WUFNSSxpQkFFVCxLQWxCWSxNQUFNLENBQUMsS0FBSyxLQUFLLE9BQU87WUFDL0IsQ0FBQyxDQUFDLGdDQUFnQztZQUNsQyxDQUFDLENBQUMsK0JBQStCLEVBUWpDLENBQUMsTUFBTSxDQUFDLFFBQVE7WUFDaEIsQ0FBQyxDQUFDLGFBQ0UsTUFBTSxDQUFDLEtBQUssS0FBSyxPQUFPO2dCQUN0QixDQUFDLENBQUMsa0NBQWtDO2dCQUNwQyxDQUFDLENBQUMsaUNBQWlDLGtCQUN6QjtZQUNoQixDQUFDLENBQUMsRUFBRSxFQUVSO0lBQ0osQ0FBQzs7Z0JBeklGLFNBQVMsU0FBQztvQkFDVCxRQUFRLEVBQUUsVUFBVTtvQkFDcEIsa1hBQXdDO29CQUN4QyxTQUFTLEVBQUUsQ0FBQyxRQUFRLENBQUM7aUJBQ3RCOzs7O2dCQWRRLFFBQVE7Ozt3QkFnQmQsS0FBSzs2QkFDTCxLQUFLOytCQUNMLEtBQUs7MkJBQ0wsS0FBSzt1QkFDTCxLQUFLOzBCQUNMLEtBQUs7K0JBQ0wsS0FBSzt1QkFDTCxLQUFLOzRCQUNMLEtBQUs7eUJBQ0wsS0FBSzs0QkFFTCxXQUFXLFNBQUMsT0FBTzswQkFDbkIsV0FBVyxTQUFDLGFBQWE7eUJBQ3pCLFdBQVcsU0FBQyxZQUFZOztJQXVIM0IsdUJBQUM7Q0FBQSxBQTFJRCxJQTBJQztTQXJJWSxnQkFBZ0I7OztJQUMzQixpQ0FBdUI7O0lBQ3ZCLHNDQUE2Qjs7SUFDN0Isd0NBQStCOztJQUMvQixvQ0FBMkI7O0lBQzNCLGdDQUFzQjs7SUFDdEIsbUNBQXlCOztJQUN6Qix3Q0FBOEI7O0lBQzlCLGdDQUFzQjs7SUFDdEIscUNBQTRCOztJQUM1QixrQ0FBd0I7O0lBRXhCLHFDQUFnQzs7SUFDaEMsbUNBQW9EOztJQUNwRCxrQ0FBbUQ7O0lBRW5ELHlDQVdHOzs7OztJQUVTLGlDQUF1QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gXCJyeGpzXCI7XHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IENzc1V0aWxzIH0gZnJvbSBcIi4uL3V0aWxzXCI7XHJcbmltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIE9uSW5pdCxcclxuICBJbnB1dCxcclxuICBPdXRwdXQsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgU2ltcGxlQ2hhbmdlcyxcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLWxpbmtcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy1saW5rLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHNdLFxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjTGlua0NvbXBvbmVudCB7XHJcbiAgQElucHV0KCkgdGhlbWU6IHN0cmluZztcclxuICBASW5wdXQoKSB1bmRlcmxpbmVkOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIGluaGVyaXRDb2xvcjogYm9vbGVhbjtcclxuICBASW5wdXQoKSBkaXNhYmxlZDogYm9vbGVhbjtcclxuICBASW5wdXQoKSB0ZXh0OiBzdHJpbmc7XHJcbiAgQElucHV0KCkgaWNvblNyYzogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGljb25Qb3NpdGlvbjogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGhyZWY6IHN0cmluZztcclxuICBASW5wdXQoKSBuZXdXaW5kb3c6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgbWFyZ2luOiBzdHJpbmc7XHJcblxyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5saWdodFwiKSBpc0xpZ2h0OiBib29sZWFuID0gdHJ1ZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5kYXJrXCIpIGlzRGFyazogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIHRoZW1lOiBcImxpZ2h0XCIsXHJcbiAgICB1bmRlcmxpbmVkOiB0cnVlLFxyXG4gICAgaW5oZXJpdENvbG9yOiBmYWxzZSxcclxuICAgIGRpc2FibGVkOiBmYWxzZSxcclxuICAgIHRleHQ6IG51bGwsXHJcbiAgICBpY29uU3JjOiBudWxsLFxyXG4gICAgaWNvblBvc2l0aW9uOiBcImJlZm9yZVwiLFxyXG4gICAgaHJlZjogbnVsbCxcclxuICAgIG5ld1dpbmRvdzogZmFsc2UsXHJcbiAgICBtYXJnaW46IG51bGwsXHJcbiAgfSk7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzKSB7fVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgICBpZiAodGhpcy50aGVtZSA9PT0gXCJkYXJrXCIpIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gZmFsc2U7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gdHJ1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IHRydWU7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgaWYgKHRoaXMudGhlbWUgPT09IFwiZGFya1wiKSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IGZhbHNlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IHRydWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSB0cnVlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IGZhbHNlO1xyXG4gICAgfVxyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcblxyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIGdldER5bmFtaWNTdHlsZShpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIGEge1xyXG4gICAgICAgICR7dGhpcy51dGlscy5nZXRNYXJnaW5zKGlucHV0cy5tYXJnaW4pfVxyXG5cclxuICAgICAgICBkaXNwbGF5OiBpbmxpbmUtZmxleDtcclxuICAgICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG4gICAgICAgIG1heC13aWR0aDogMTAwJTtcclxuICAgICAgICBmb250LXNpemU6IDE2cHg7XHJcbiAgICAgICAgcGFkZGluZy1ib3R0b206IDJweDtcclxuICAgICAgICB0ZXh0LWRlY29yYXRpb246IG5vbmU7XHJcblxyXG4gICAgICAgICR7XHJcbiAgICAgICAgICBpbnB1dHMudW5kZXJsaW5lZFxyXG4gICAgICAgICAgICA/IGBwYWRkaW5nLWJvdHRvbTogMXB4ICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgYm9yZGVyLWJvdHRvbTogMXB4IHNvbGlkO2BcclxuICAgICAgICAgICAgOiBgYFxyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgJHtpbnB1dHMuZGlzYWJsZWQgPyBcInBvaW50ZXItZXZlbnRzOiBub25lO1wiIDogXCJcIn1cclxuXHJcbiAgICAgICAgY29sb3I6ICR7XHJcbiAgICAgICAgICBpbnB1dHMuZGlzYWJsZWRcclxuICAgICAgICAgICAgPyBpbnB1dHMudGhlbWUgPT09IFwibGlnaHRcIlxyXG4gICAgICAgICAgICAgID8gXCJ2YXIoLS1kaXNhYmxlZExpZ2h0VGhlbWUsICM1MjUyNTIpXCJcclxuICAgICAgICAgICAgICA6IFwidmFyKC0tZGlzYWJsZWREYXJrVGhlbWUsICM5NTk1OTUpXCJcclxuICAgICAgICAgICAgOiAhaW5wdXRzLmluaGVyaXRDb2xvclxyXG4gICAgICAgICAgICA/IGlucHV0cy50aGVtZSA9PT0gXCJsaWdodFwiXHJcbiAgICAgICAgICAgICAgPyBcInZhcigtLWxpZ2h0VGhlbWVMaW5rLCAjMDA2QkY2KVwiXHJcbiAgICAgICAgICAgICAgOiBcInZhcigtLWRhcmtUaGVtZUxpbmssICM0Nzk3RkYpXCJcclxuICAgICAgICAgICAgOiBpbnB1dHMudGhlbWUgPT09IFwiZGFya1wiXHJcbiAgICAgICAgICAgID8gXCJ2YXIoLS13aGl0ZSwgI0ZGRkZGRilcIlxyXG4gICAgICAgICAgICA6IGBpbmhlcml0YFxyXG4gICAgICAgIH0gIWltcG9ydGFudDtcclxuXHJcbiAgICAgICAgJHt0aGlzLmdldFN0YXRlU3R5bGVzKGlucHV0cyl9XHJcblxyXG4gICAgICAgIGltZyB7XHJcbiAgICAgICAgICB3aWR0aDogMTZweDtcclxuICAgICAgICAgIGhlaWdodDogMTZweDtcclxuICAgICAgICB9XHJcbiAgICAgICAgLmljb24tYmVmb3JlIHtcclxuICAgICAgICAgIG1hcmdpbi1yaWdodDogNnB4O1xyXG4gICAgICAgIH1cclxuICAgICAgICAuaWNvbi1hZnRlciB7XHJcbiAgICAgICAgICBtYXJnaW4tbGVmdDogNnB4O1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgZ2V0U3RhdGVTdHlsZXMoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICAmOmhvdmVyIHtcclxuICAgICAgICBjb2xvcjogJHtpbnB1dHMudGhlbWUgPT09IFwibGlnaHRcIlxyXG4gICAgICAgICAgPyBgdmFyKC0tbGlnaHRUaGVtZUxpbmssICMwMDZCRjYpYFxyXG4gICAgICAgICAgOiBgdmFyKC0tZGFya1RoZW1lTGluaywgIzQ3OTdGRilgfSAhaW1wb3J0YW50O1xyXG4gICAgICAgIHRleHQtZGVjb3JhdGlvbjogbm9uZTtcclxuICAgICAgICBwYWRkaW5nLWJvdHRvbTogMXB4ICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgYm9yZGVyLWJvdHRvbTogMXB4IHNvbGlkO1xyXG4gICAgICAgIGN1cnNvcjogcG9pbnRlcjtcclxuICAgICAgfVxyXG5cclxuICAgICAgJjp2aXNpdGVkIHtcclxuICAgICAgICAkeyFpbnB1dHMuZGlzYWJsZWRcclxuICAgICAgICAgID8gYGNvbG9yOiAke1xyXG4gICAgICAgICAgICAgIGlucHV0cy50aGVtZSA9PT0gXCJsaWdodFwiXHJcbiAgICAgICAgICAgICAgICA/IGB2YXIoLS1saWdodFZpc2l0ZWRMaW5rLCAjODgwMEY2KWBcclxuICAgICAgICAgICAgICAgIDogYHZhcigtLWRhcmtWaXNpdGVkTGluaywgI0MxNzVGRilgXHJcbiAgICAgICAgICAgIH0gIWltcG9ydGFudDtgXHJcbiAgICAgICAgICA6IFwiXCJ9XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG59XHJcbiJdfQ==