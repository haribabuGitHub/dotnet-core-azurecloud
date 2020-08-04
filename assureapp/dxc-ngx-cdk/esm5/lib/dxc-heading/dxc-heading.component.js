/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-heading/dxc-heading.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { css } from "emotion";
import { CssUtils } from "../utils";
import { BehaviorSubject } from "rxjs";
import { Component, Input, HostBinding, } from "@angular/core";
var DxcHeadingComponent = /** @class */ (function () {
    function DxcHeadingComponent(utils) {
        this.utils = utils;
        this.isLight = true;
        this.isDark = false;
        this.defaultInputs = new BehaviorSubject({
            theme: "light",
            level: 1,
            text: null,
            weight: null,
            margin: null,
        });
    }
    /**
     * @return {?}
     */
    DxcHeadingComponent.prototype.ngOnInit = /**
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
        if (this.level == null) {
            this.level = 1;
        }
    };
    /**
     * @param {?} changes
     * @return {?}
     */
    DxcHeadingComponent.prototype.ngOnChanges = /**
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
        if (this.level == null) {
            this.level = 1;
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
    DxcHeadingComponent.prototype.getDynamicStyle = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        return css(templateObject_1 || (templateObject_1 = tslib_1.__makeTemplateObject(["\n      .container {\n        ", "\n      }\n\n      font-family: \"Open Sans\", sans-serif;\n      color: ", ";\n\n      h1 {\n        font-size: 60px;\n        line-height: 82px;\n        font-weight: ", ";\n        letter-spacing: -0.53px;\n      }\n\n      h2,\n      h3,\n      h4,\n      h5 {\n        font-weight: ", ";\n      }\n\n      h2 {\n        font-size: 48px;\n        line-height: 65px;\n        letter-spacing: 0px;\n      }\n\n      h3 {\n        font-size: 34px;\n        line-height: 46px;\n        letter-spacing: 0.24px;\n      }\n\n      h4 {\n        font-size: 24px;\n        line-height: 33px;\n        letter-spacing: 0px;\n      }\n\n      h5 {\n        font-size: 20px;\n        line-height: 27px;\n        letter-spacing: 0.26px;\n      }\n    "], ["\n      .container {\n        ", "\n      }\n\n      font-family: \"Open Sans\", sans-serif;\n      color: ",
            ";\n\n      h1 {\n        font-size: 60px;\n        line-height: 82px;\n        font-weight: ",
            ";\n        letter-spacing: -0.53px;\n      }\n\n      h2,\n      h3,\n      h4,\n      h5 {\n        font-weight: ",
            ";\n      }\n\n      h2 {\n        font-size: 48px;\n        line-height: 65px;\n        letter-spacing: 0px;\n      }\n\n      h3 {\n        font-size: 34px;\n        line-height: 46px;\n        letter-spacing: 0.24px;\n      }\n\n      h4 {\n        font-size: 24px;\n        line-height: 33px;\n        letter-spacing: 0px;\n      }\n\n      h5 {\n        font-size: 20px;\n        line-height: 27px;\n        letter-spacing: 0.26px;\n      }\n    "])), this.utils.getMargins(inputs.margin), inputs.theme === "light"
            ? "var(--lightThemeHeading, #000000DE)"
            : "var(--darkThemeHeading, #FFFFFF)", inputs.weight === "light" || inputs.weight == null
            ? 200
            : inputs.weight === "normal"
                ? 400
                : 600, inputs.weight === "normal" || inputs.weight == null
            ? 400
            : inputs.weight === "light"
                ? 200
                : 600);
    };
    DxcHeadingComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-heading",
                    template: "<div class=\"container\">\r\n  <h1 *ngIf=\"level === 1\">{{ text }}</h1>\r\n  <h2 *ngIf=\"level === 2\">{{ text }}</h2>\r\n  <h3 *ngIf=\"level === 3\">{{ text }}</h3>\r\n  <h4 *ngIf=\"level === 4\">{{ text }}</h4>\r\n  <h5 *ngIf=\"level === 5\">{{ text }}</h5>\r\n</div>\r\n",
                    providers: [CssUtils]
                }] }
    ];
    /** @nocollapse */
    DxcHeadingComponent.ctorParameters = function () { return [
        { type: CssUtils }
    ]; };
    DxcHeadingComponent.propDecorators = {
        theme: [{ type: Input }],
        level: [{ type: Input }],
        text: [{ type: Input }],
        weight: [{ type: Input }],
        margin: [{ type: Input }],
        className: [{ type: HostBinding, args: ["class",] }],
        isLight: [{ type: HostBinding, args: ["class.light",] }],
        isDark: [{ type: HostBinding, args: ["class.dark",] }]
    };
    return DxcHeadingComponent;
}());
export { DxcHeadingComponent };
if (false) {
    /** @type {?} */
    DxcHeadingComponent.prototype.theme;
    /** @type {?} */
    DxcHeadingComponent.prototype.level;
    /** @type {?} */
    DxcHeadingComponent.prototype.text;
    /** @type {?} */
    DxcHeadingComponent.prototype.weight;
    /** @type {?} */
    DxcHeadingComponent.prototype.margin;
    /** @type {?} */
    DxcHeadingComponent.prototype.className;
    /** @type {?} */
    DxcHeadingComponent.prototype.isLight;
    /** @type {?} */
    DxcHeadingComponent.prototype.isDark;
    /** @type {?} */
    DxcHeadingComponent.prototype.defaultInputs;
    /**
     * @type {?}
     * @private
     */
    DxcHeadingComponent.prototype.utils;
}
var templateObject_1;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWhlYWRpbmcuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLWhlYWRpbmcvZHhjLWhlYWRpbmcuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUFBLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUNwQyxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFDTCxTQUFTLEVBRVQsS0FBSyxFQUVMLFdBQVcsR0FFWixNQUFNLGVBQWUsQ0FBQztBQUV2QjtJQXdCRSw2QkFBb0IsS0FBZTtRQUFmLFVBQUssR0FBTCxLQUFLLENBQVU7UUFYUCxZQUFPLEdBQVksSUFBSSxDQUFDO1FBQ3pCLFdBQU0sR0FBWSxLQUFLLENBQUM7UUFFbkQsa0JBQWEsR0FBRyxJQUFJLGVBQWUsQ0FBTTtZQUN2QyxLQUFLLEVBQUUsT0FBTztZQUNkLEtBQUssRUFBRSxDQUFDO1lBQ1IsSUFBSSxFQUFFLElBQUk7WUFDVixNQUFNLEVBQUUsSUFBSTtZQUNaLE1BQU0sRUFBRSxJQUFJO1NBQ2IsQ0FBQyxDQUFDO0lBRW1DLENBQUM7Ozs7SUFFdkMsc0NBQVE7OztJQUFSO1FBQ0UsSUFBSSxDQUFDLFNBQVMsR0FBRyxLQUFHLElBQUksQ0FBQyxlQUFlLENBQUMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxRQUFRLEVBQUUsQ0FBRyxDQUFDO1FBQzFFLElBQUksSUFBSSxDQUFDLEtBQUssS0FBSyxNQUFNLEVBQUU7WUFDekIsSUFBSSxDQUFDLE9BQU8sR0FBRyxLQUFLLENBQUM7WUFDckIsSUFBSSxDQUFDLE1BQU0sR0FBRyxJQUFJLENBQUM7U0FDcEI7YUFBTTtZQUNMLElBQUksQ0FBQyxPQUFPLEdBQUcsSUFBSSxDQUFDO1lBQ3BCLElBQUksQ0FBQyxNQUFNLEdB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Q0FNRzs7Ozs7SUFFUyxvQ0FBdUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gXCIuLi91dGlsc1wiO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tIFwicnhqc1wiO1xyXG5pbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBPbkluaXQsXHJcbiAgSW5wdXQsXHJcbiAgT3V0cHV0LFxyXG4gIEhvc3RCaW5kaW5nLFxyXG4gIFNpbXBsZUNoYW5nZXMsXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1oZWFkaW5nXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtaGVhZGluZy5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHByb3ZpZGVyczogW0Nzc1V0aWxzXSxcclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y0hlYWRpbmdDb21wb25lbnQge1xyXG4gIEBJbnB1dCgpIHRoZW1lOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgbGV2ZWw6IG51bWJlcjtcclxuICBASW5wdXQoKSB0ZXh0OiBzdHJpbmc7XHJcbiAgQElucHV0KCkgd2VpZ2h0OiBzdHJpbmc7XHJcbiAgQElucHV0KCkgbWFyZ2luOiBzdHJpbmc7XHJcblxyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5saWdodFwiKSBpc0xpZ2h0OiBib29sZWFuID0gdHJ1ZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5kYXJrXCIpIGlzRGFyazogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIHRoZW1lOiBcImxpZ2h0XCIsXHJcbiAgICBsZXZlbDogMSxcclxuICAgIHRleHQ6IG51bGwsXHJcbiAgICB3ZWlnaHQ6IG51bGwsXHJcbiAgICBtYXJnaW46IG51bGwsXHJcbiAgfSk7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzKSB7fVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgICBpZiAodGhpcy50aGVtZSA9PT0gXCJkYXJrXCIpIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gZmFsc2U7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gdHJ1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IHRydWU7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgICBpZiAodGhpcy5sZXZlbCA9PSBudWxsKSB7XHJcbiAgICAgIHRoaXMubGV2ZWwgPSAxO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGlmICh0aGlzLnRoZW1lID09PSBcImRhcmtcIikge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSBmYWxzZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSBmYWxzZTtcclxuICAgIH1cclxuICAgIGlmICh0aGlzLmxldmVsID09IG51bGwpIHtcclxuICAgICAgdGhpcy5sZXZlbCA9IDE7XHJcbiAgICB9XHJcbiAgICBjb25zdCBpbnB1dHMgPSBPYmplY3Qua2V5cyhjaGFuZ2VzKS5yZWR1Y2UoKHJlc3VsdCwgaXRlbSkgPT4ge1xyXG4gICAgICByZXN1bHRbaXRlbV0gPSBjaGFuZ2VzW2l0ZW1dLmN1cnJlbnRWYWx1ZTtcclxuICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgIH0sIHt9KTtcclxuXHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gIH1cclxuXHJcbiAgZ2V0RHluYW1pY1N0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgLmNvbnRhaW5lciB7XHJcbiAgICAgICAgJHt0aGlzLnV0aWxzLmdldE1hcmdpbnMoaW5wdXRzLm1hcmdpbil9XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIGZvbnQtZmFtaWx5OiBcIk9wZW4gU2Fuc1wiLCBzYW5zLXNlcmlmO1xyXG4gICAgICBjb2xvcjogJHtpbnB1dHMudGhlbWUgPT09IFwibGlnaHRcIlxyXG4gICAgICAgID8gXCJ2YXIoLS1saWdodFRoZW1lSGVhZGluZywgIzAwMDAwMERFKVwiXHJcbiAgICAgICAgOiBcInZhcigtLWRhcmtUaGVtZUhlYWRpbmcsICNGRkZGRkYpXCJ9O1xyXG5cclxuICAgICAgaDEge1xyXG4gICAgICAgIGZvbnQtc2l6ZTogNjBweDtcclxuICAgICAgICBsaW5lLWhlaWdodDogODJweDtcclxuICAgICAgICBmb250LXdlaWdodDogJHtpbnB1dHMud2VpZ2h0ID09PSBcImxpZ2h0XCIgfHwgaW5wdXRzLndlaWdodCA9PSBudWxsXHJcbiAgICAgICAgICA/IDIwMFxyXG4gICAgICAgICAgOiBpbnB1dHMud2VpZ2h0ID09PSBcIm5vcm1hbFwiXHJcbiAgICAgICAgICA/IDQwMFxyXG4gICAgICAgICAgOiA2MDB9O1xyXG4gICAgICAgIGxldHRlci1zcGFjaW5nOiAtMC41M3B4O1xyXG4gICAgICB9XHJcblxyXG4gICAgICBoMixcclxuICAgICAgaDMsXHJcbiAgICAgIGg0LFxyXG4gICAgICBoNSB7XHJcbiAgICAgICAgZm9udC13ZWlnaHQ6ICR7aW5wdXRzLndlaWdodCA9PT0gXCJub3JtYWxcIiB8fCBpbnB1dHMud2VpZ2h0ID09IG51bGxcclxuICAgICAgICAgID8gNDAwXHJcbiAgICAgICAgICA6IGlucHV0cy53ZWlnaHQgPT09IFwibGlnaHRcIlxyXG4gICAgICAgICAgPyAyMDBcclxuICAgICAgICAgIDogNjAwfTtcclxuICAgICAgfVxyXG5cclxuICAgICAgaDIge1xyXG4gICAgICAgIGZvbnQtc2l6ZTogNDhweDtcclxuICAgICAgICBsaW5lLWhlaWdodDogNjVweDtcclxuICAgICAgICBsZXR0ZXItc3BhY2luZzogMHB4O1xyXG4gICAgICB9XHJcblxyXG4gICAgICBoMyB7XHJcbiAgICAgICAgZm9udC1zaXplOiAzNHB4O1xyXG4gICAgICAgIGxpbmUtaGVpZ2h0OiA0NnB4O1xyXG4gICAgICAgIGxldHRlci1zcGFjaW5nOiAwLjI0cHg7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIGg0IHtcclxuICAgICAgICBmb250LXNpemU6IDI0cHg7XHJcbiAgICAgICAgbGluZS1oZWlnaHQ6IDMzcHg7XHJcbiAgICAgICAgbGV0dGVyLXNwYWNpbmc6IDBweDtcclxuICAgICAgfVxyXG5cclxuICAgICAgaDUge1xyXG4gICAgICAgIGZvbnQtc2l6ZTogMjBweDtcclxuICAgICAgICBsaW5lLWhlaWdodDogMjdweDtcclxuICAgICAgICBsZXR0ZXItc3BhY2luZzogMC4yNnB4O1xyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxufVxyXG4iXX0=