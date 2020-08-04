/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-button/dxc-button.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Component, Input, HostBinding, Output, EventEmitter } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
var DxcButtonComponent = /** @class */ (function () {
    function DxcButtonComponent(utils) {
        this.utils = utils;
        this.onClick = new EventEmitter();
        this.isLight = true;
        this.isDark = false;
        this.defaultInputs = new BehaviorSubject({
            mode: "basic",
            theme: "light",
            disabled: false,
            disableRipple: false,
            label: null,
            iconSrc: null,
            iconPosition: "before",
            margin: null,
            size: "fitContent"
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
     * @param {?} changes
     * @return {?}
     */
    DxcButtonComponent.prototype.ngOnChanges = /**
     * @param {?} changes
     * @return {?}
     */
    function (changes) {
        if (this.iconPosition !== "after") {
            this.iconPosition = "before";
        }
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
     * @return {?}
     */
    DxcButtonComponent.prototype.ngOnInit = /**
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
     * @param {?} $event
     * @return {?}
     */
    DxcButtonComponent.prototype.onClickHandler = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.onClick.emit($event);
    };
    /**
     * @param {?} size
     * @return {?}
     */
    DxcButtonComponent.prototype.setPadding = /**
     * @param {?} size
     * @return {?}
     */
    function (size) {
        if (size === "small") {
            return css(templateObject_1 || (templateObject_1 = tslib_1.__makeTemplateObject(["\n        padding: 11px;\n        min-width: calc(100% - 22px);\n      "], ["\n        padding: 11px;\n        min-width: calc(100% - 22px);\n      "])));
        }
        return css(templateObject_2 || (templateObject_2 = tslib_1.__makeTemplateObject(["\n      padding: 12px 30px;\n      min-width: unset;\n    "], ["\n      padding: 12px 30px;\n      min-width: unset;\n    "])));
    };
    /**
     * @param {?} inputs
     * @return {?}
     */
    DxcButtonComponent.prototype.getDynamicStyle = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        return css(templateObject_3 || (templateObject_3 = tslib_1.__makeTemplateObject(["\n      ", "\n      display: inline-flex;\n      vertical-align: middle;\n      ", "\n      button.mat-raised-button,\n      button.mat-button,\n      button.mat-stroked-button,\n      button.mat-flat-button {\n        ", "\n        border-radius: 4px;\n        width: 100%;\n        min-height: 43px;\n        line-height: 19px;\n        font-size: 14px;\n        font-weight: 500;\n        white-space: normal;\n        letter-spacing: 1px;\n        img {\n          height: 15px;\n          width: 15px;\n          z-index: 20;\n        }\n        .mat-ripple-element {\n          transition-duration: 200ms !important;\n          transition: opacity, transform 200ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n        }\n        span.mat-button-wrapper {\n          text-transform: uppercase;\n          display: flex;\n          align-items: center;\n          justify-content: center;\n\n          & > span {\n            display: block;\n            width: 100%;\n            z-index: 20;\n            white-space: normal;\n            overflow: hidden;\n            text-overflow: ellipsis;\n            text-align: center;\n          }\n          .icon-before {\n            margin-right: 10px;\n          }\n          .icon-after {\n            margin-left: 10px;\n          }\n\n          mat-icon {\n            font-size: 20px;\n            width: auto;\n            height: auto;\n            margin-bottom: -2.5px;\n            margin-top: -2.5px;\n          }\n\n          i {\n            font-size: 18px;\n            margin-bottom: -2.5px;\n            margin-top: -2.5px;\n          }\n\n          mat-icon:first-child,\n          i:first-child {\n            margin-right: 6px;\n\n            &:last-child {\n              margin-right: 6px;\n              margin-left: 6px;\n            }\n          }\n\n          span + mat-icon,\n          span + i {\n            margin-left: 6px;\n          }\n        }\n\n        &:attr(disabled) {\n          cursor: not-allowed;\n        }\n\n        &:disabled {\n          cursor: not-allowed;\n          opacity: 0.5;\n        }\n      }\n\n      button.mat-stroked-button {\n        padding: 10px 28px;\n      }\n    "], ["\n      ", "\n      display: inline-flex;\n      vertical-align: middle;\n      ", "\n      button.mat-raised-button,\n      button.mat-button,\n      button.mat-stroked-button,\n      button.mat-flat-button {\n        ", "\n        border-radius: 4px;\n        width: 100%;\n        min-height: 43px;\n        line-height: 19px;\n        font-size: 14px;\n        font-weight: 500;\n        white-space: normal;\n        letter-spacing: 1px;\n        img {\n          height: 15px;\n          width: 15px;\n          z-index: 20;\n        }\n        .mat-ripple-element {\n          transition-duration: 200ms !important;\n          transition: opacity, transform 200ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n        }\n        span.mat-button-wrapper {\n          text-transform: uppercase;\n          display: flex;\n          align-items: center;\n          justify-content: center;\n\n          & > span {\n            display: block;\n            width: 100%;\n            z-index: 20;\n            white-space: normal;\n            overflow: hidden;\n            text-overflow: ellipsis;\n            text-align: center;\n          }\n          .icon-before {\n            margin-right: 10px;\n          }\n          .icon-after {\n            margin-left: 10px;\n          }\n\n          mat-icon {\n            font-size: 20px;\n            width: auto;\n            height: auto;\n            margin-bottom: -2.5px;\n            margin-top: -2.5px;\n          }\n\n          i {\n            font-size: 18px;\n            margin-bottom: -2.5px;\n            margin-top: -2.5px;\n          }\n\n          mat-icon:first-child,\n          i:first-child {\n            margin-right: 6px;\n\n            &:last-child {\n              margin-right: 6px;\n              margin-left: 6px;\n            }\n          }\n\n          span + mat-icon,\n          span + i {\n            margin-left: 6px;\n          }\n        }\n\n        &:attr(disabled) {\n          cursor: not-allowed;\n        }\n\n        &:disabled {\n          cursor: not-allowed;\n          opacity: 0.5;\n        }\n      }\n\n      button.mat-stroked-button {\n        padding: 10px 28px;\n      }\n    "])), this.utils.getMargins(inputs.margin), this.utils.calculateWidth(this.sizes, inputs), this.setPadding(inputs.size));
    };
    DxcButtonComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-button",
                    template: "<button type=\"button\"\r\n  *ngIf=\"mode !== 'raised' && mode !== 'outlined' && mode !== 'flat'\"\r\n  mat-button\r\n  [disabled]=\"disabled\"\r\n  (click)=\"onClickHandler($event)\"\r\n>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition === 'before'\"\r\n    class=\"icon-before \"\r\n  />\r\n  <span *ngIf=\"label\">{{ label }}</span>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition !== 'before'\"\r\n    class=\" icon-after\"\r\n  />\r\n</button>\r\n<button type=\"button\"\r\n  *ngIf=\"mode === 'raised'\"\r\n  mat-raised-button\r\n  [disabled]=\"disabled\"\r\n  (click)=\"onClickHandler($event)\"\r\n>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition === 'before'\"\r\n    class=\"icon-before\"\r\n  />\r\n  <span *ngIf=\"label\">{{ label }}</span>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition !== 'before'\"\r\n    class=\"icon-after\"\r\n  />\r\n</button>\r\n<button type=\"button\"\r\n  *ngIf=\"mode === 'outlined'\"\r\n  mat-stroked-button\r\n  [disabled]=\"disabled\"\r\n  (click)=\"onClickHandler($event)\"\r\n>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition === 'before'\"\r\n    class=\"icon-before\"\r\n  />\r\n  <span *ngIf=\"label\">{{ label }}</span>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition !== 'before'\"\r\n    class=\"icon-after\"\r\n  />\r\n</button>\r\n<button type=\"button\"\r\n  (click)=\"onClickHandler($event)\"\r\n  *ngIf=\"mode === 'flat'\"\r\n  mat-flat-button\r\n  [disabled]=\"disabled\"\r\n>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition === 'before'\"\r\n    class=\"icon-before \"\r\n  />\r\n  <span *ngIf=\"label\">{{ label }}</span>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition !== 'before'\"\r\n    class=\"icon-after\"\r\n  />\r\n</button>\r\n",
                    providers: [CssUtils],
                    styles: [":host.light button:disabled ::ng-deep span.mat-button-wrapper>span{color:var(--black,#000)}:host.light button.mat-flat-button:hover:not([disabled]){background-color:var(--lightGrey,#d9d9d9)}:host.light button.mat-button,:host.light button.mat-raised-button{background-color:var(--yellow,#ffed00);color:var(--black,#000)}:host.light button.mat-button:hover:not([disabled]),:host.light button.mat-raised-button:hover:not([disabled]){background-color:var(--black,#000);color:var(--yellow,#ffed00)}:host.light button.mat-button ::ng-deep .mat-ripple-element,:host.light button.mat-raised-button ::ng-deep .mat-ripple-element{background-color:var(--white,#fff);opacity:.3}:host.light button.mat-raised-button{box-shadow:0 1.5px 3px 0 rgba(0,0,0,.16)!important}:host.light button.mat-button{background-color:var(--yellow,#ffed00);color:var(--black,#000)}:host.light button.mat-button .mat-button-focus-overlay .mat-ripple-element,:host.light button.mat-button .mat-button-ripple.mat-ripple .mat-ripple-element{background-color:var(--darkGrey,#666);opacity:.75}:host.light button.mat-button:hover:not([disabled]){background-color:var(--black,#000);color:var(--yellow,#ffed00)}:host.light button.mat-button:hover:not([disabled]) span.mat-button-wrapper{z-index:5}:host.light button.mat-button:hover:not([disabled]) .mat-button-ripple.mat-ripple{background-color:var(--black,#000)}:host.light button.mat-button:hover:not([disabled]) .mat-button-focus-overlay,:host.light button.mat-button:hover:not([disabled]) .mat-button-ripple.mat-ripple{z-index:-5}:host.light button.mat-button:hover:not([disabled]) .mat-button-focus-overlay .mat-ripple-element,:host.light button.mat-button:hover:not([disabled]) .mat-button-ripple.mat-ripple .mat-ripple-element{background-color:var(--darkGrey,#666);opacity:.75}:host.light button.mat-stroked-button ::ng-deep .mat-ripple-element{background-color:var(--darkGrey,#666)}:host.light button.mat-stroked-button:not([disabled]){border:2px solid var(--black,#000)}:host.light button.mat-stroked-button:disabled{border-width:2px;border-color:var(--lightGrey,#d9d9d9)}:host.light button.mat-stroked-button:disabled ::ng-deep span.mat-button-wrapper>span{color:var(--lightGrey,#d9d9d9)}:host.light button.mat-stroked-button:hover:not([disabled]){background-color:transparent;border-color:var(--yellow,#ffed00)}:host.light button.mat-stroked-button:hover:not([disabled]) ::ng-deep .mat-button-focus-overlay{opacity:0}", ":host.dark button:disabled ::ng-deep span.mat-button-wrapper span{color:var(--black,#000);opacity:1}:host.dark button.mat-button,:host.dark button.mat-raised-button{background:var(--yellow,#ffed00)}:host.dark button.mat-button:disabled,:host.dark button.mat-raised-button:disabled{opacity:.5}:host.dark button.mat-button:hover:not([disabled]),:host.dark button.mat-raised-button:hover:not([disabled]){background:var(--lightBlack,#212121);color:var(--yellow,#ffed00)}:host.dark button.mat-button ::ng-deep .mat-ripple-element,:host.dark button.mat-raised-button ::ng-deep .mat-ripple-element{background-color:var(--white,#fff);opacity:.4}:host.dark button.mat-raised-button{box-shadow:0 2px 3px rgba(0,0,0,.16)!important}:host.dark button.mat-stroked-button{color:var(--white,#fff);background:0 0;border-color:var(--white,#fff);border-width:2px;border-radius:2px}:host.dark button.mat-stroked-button:hover:not([disabled]){border-color:var(--yellow,#ffed00)}:host.dark button.mat-stroked-button ::ng-deep span.mat-button-wrapper span{color:var(--white,#fff)}:host.dark button.mat-stroked-button ::ng-deep .mat-ripple-element{background-color:var(--lightGrey,#d9d9d9);opacity:.3}:host.dark button.mat-flat-button{background-color:transparent}:host.dark button.mat-flat-button:hover:not([disabled]){background:var(--lightGrey,#d9d9d9)}:host.dark button.mat-flat-button:hover:not([disabled]) ::ng-deep span.mat-button-wrapper>span{color:var(--black,#000)}:host.dark button.mat-flat-button:disabled{background-color:var(--darkGrey,#666)}:host.dark button.mat-flat-button:disabled ::ng-deep span.mat-button-wrapper>span{color:var(--white,#fff)}:host.dark button.mat-flat-button ::ng-deep span.mat-button-wrapper>span{color:var(--white,#fff)}"]
                }] }
    ];
    /** @nocollapse */
    DxcButtonComponent.ctorParameters = function () { return [
        { type: CssUtils }
    ]; };
    DxcButtonComponent.propDecorators = {
        mode: [{ type: Input }],
        theme: [{ type: Input }],
        disabled: [{ type: Input }],
        disableRipple: [{ type: Input }],
        label: [{ type: Input }],
        iconSrc: [{ type: Input }],
        iconPosition: [{ type: Input }],
        margin: [{ type: Input }],
        size: [{ type: Input }],
        onClick: [{ type: Output }],
        className: [{ type: HostBinding, args: ["class",] }],
        isLight: [{ type: HostBinding, args: ["class.light",] }],
        isDark: [{ type: HostBinding, args: ["class.dark",] }]
    };
    return DxcButtonComponent;
}());
export { DxcButtonComponent };
if (false) {
    /** @type {?} */
    DxcButtonComponent.prototype.mode;
    /** @type {?} */
    DxcButtonComponent.prototype.theme;
    /** @type {?} */
    DxcButtonComponent.prototype.disabled;
    /** @type {?} */
    DxcButtonComponent.prototype.disableRipple;
    /** @type {?} */
    DxcButtonComponent.prototype.label;
    /** @type {?} */
    DxcButtonComponent.prototype.iconSrc;
    /** @type {?} */
    DxcButtonComponent.prototype.iconPosition;
    /** @type {?} */
    DxcButtonComponent.prototype.margin;
    /** @type {?} */
    DxcButtonComponent.prototype.size;
    /** @type {?} */
    DxcButtonComponent.prototype.onClick;
    /** @type {?} */
    DxcButtonComponent.prototype.className;
    /** @type {?} */
    DxcButtonComponent.prototype.isLight;
    /** @type {?} */
    DxcButtonComponent.prototype.isDark;
    /** @type {?} */
    DxcButtonComponent.prototype.defaultInputs;
    /** @type {?} */
    DxcButtonComponent.prototype.sizes;
    /**
     * @type {?}
     * @private
     */
    DxcButtonComponent.prototype.utils;
}
var templateObject_1, templateObject_2, templateObject_3;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWJ1dHRvbi5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtYnV0dG9uL2R4Yy1idXR0b24uY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBQ1QsS0FBSyxFQUNMLFdBQVcsRUFDWCxNQUFNLEVBQ04sWUFBWSxFQUViLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUN2QyxPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sVUFBVSxDQUFDO0FBRXBDO0lBc0NFLDRCQUFvQixLQUFlO1FBQWYsVUFBSyxHQUFMLEtBQUssQ0FBVTtRQWxCekIsWUFBTyxHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUFHaEIsWUFBTyxHQUFZLElBQUksQ0FBQztRQUN6QixXQUFNLEdBQVksS0FBSyxDQUFDO1FBRW5ELGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsSUFBSSxFQUFFLE9BQU87WUFDYixLQUFLLEVBQUUsT0FBTztZQUNkLFFBQVEsRUFBRSxLQUFLO1lBQ2YsYUFBYSxFQUFFLEtBQUs7WUFDcEIsS0FBSyxFQUFFLElBQUk7WUFDWCxPQUFPLEVBQUUsSUFBSTtZQUNiLFlBQVksRUFBRSxRQUFRO1lBQ3RCLE1BQU0sRUFBRSxJQUFJO1lBQ1osSUFBSSxFQUFFLFlBQVk7U0FDbkIsQ0FBQyxDQUFDO1FBc0NILFVBQUssR0FBRztZQUNOLEtBQUssRUFBRSxNQUFNO1lBQ2IsTUFBTSxFQUFFLE9BQU87WUFDZixLQUFLLEVBQUUsT0FBTztZQUNkLFVBQVUsRUFBRSxNQUFNO1lBQ2xCLFVBQVUsRUFBRSxPQUFPO1NBQ3BCLENBQUM7SUExQ29DLENBQUM7Ozs7O0lBRWhDLHdDQUFXOzs7O0lBQWxCLFVBQW1CLE9BQXNCO1FBQ3ZDLElBQUksSUFBSSxDQUFDLFlBQVksS0FBSyxPQUFPLEVBQUU7WUFDakMsSUFBSSxDQUFDLFlBQVksR0FBRyxRQUFRLENBQUM7U0FDOUI7UUFDRCxJQUFJLElBQUksQ0FBQyxLQUFLLEtBQUssTUFBTSxFQUFFO1lBQ3pCLElBQUksQ0FBQyxPQUFPLEdBQUcsS0FBSyxDQUFDO1lBQ3JCLElBQUksQ0FBQyxNQUFNLEdBQUcsSUFBSSxDQUFDO1NBQ3BCO2FBQU07WUFDTCxJQUFJLENBQUMsT0FBTyxHQUFHLElBQUksQ0FBQztZQUNwQixJQUFJLENBQUMsTUFBTSxHQUFHLEtBQUssQ0FBQztTQUNyQjs7WUFDSyxNQUFNLEdBQUcsTUFBTSxDQUFDLElBQUksQ0FBQyxPQUFPLENBQUMsQ0FBQyxNQUFNOzs7OztRQUFDLFVBQUMsTUFBTSxFQUFFLElBQUk7WUFDdEQsTUFBTSxDQUFDLElBQUksQ0FBQyxHQUFHLE9BQU8sQ0FBQyxJQUFJLENBQUMsQ0FBQyxZQUFZLENBQUM7WUFDMUMsT0FBTyxNQUFNLENBQUM7UUFDaEIsQ0FBQyxHQUFFLEVBQUUsQ0FBQztRQUNOLElBQUksQ0FBQyxhQUFhLENBQUMsSUFBSSxzQkFBTSxJQUFJLENBQUMsYUFBYSxDQUFDLFFBQVEsRUFBRSxFQUFLLE1BQU0sRUFBRyxDQUFDO1FBQ3pFLElBQUksQ0FBQyxTQUFTLEdBQUcsS0FBRyxJQUFJLENBQUMsZUFBZSxDQUFDLElBQUksQ0FBQyxhQUFhLENBQUMsUUFBUSxFQUFFLENBQUcsQ0FBQztJQUM1RSxDQUFDOzs7O0lBRUQscUNBQVE7OztJQUFSO1FBQ0UsSUFBSSxDQUFDLFNBQVMsR0FBRyxLQUFHLElBQUksQ0FBQyxlQUFlLENBQUMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxRQUFRLEVBQUUsQ0FBRyxDQUFDO1FBQzFFLElBQUksSUFBSSxDQUFDLEtBQUssS0FBSyxNQUFNLEVBQUU7WUFDekIsSUFBSSxDQUFDLE9BQU8sR0FBRyxLQUFLLENBQUM7WUFDckIsSUFBSSxDQUFDLE1BQU0sR0FBRyxJQUFJLENBQUM7U0FDcEI7YUFBTTtZQUNMLElBQUksQ0FBQyxPQUFPLEdBQUcsSUFBSSxDQUFDO1lBQ3BCLElBQUksQ0FBQyxNQUFNLEdBQUcsS0FBSyxDQUFDO1NBQ3JCO0lBQ0gsQ0FBQzs7Ozs7SUFFTSwyQ0FBYzs7OztJQUFyQixVQUFzQixNQUFXO1FBQy9CLElBQUksQ0FBQyxPQUFPLENBQUMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxDQUFDO0lBQzVCLENBQUM7Ozs7O0lBVUQsdUNBQVU7Ozs7SUFBVixVQUFXLElBQUk7UUFDYixJQUFJLElBQUksS0FBSyxPQUFPLEVBQUU7WUFDcEIsT0FBTyxHQUFHLG9KQUFBLHlFQUdULEtBQUM7U0FDSDtRQUNELE9BQU8sR0FBRyx1SUFBQSw0REFHVCxLQUFDO0lBQ0osQ0FBQzs7Ozs7SUFFRCw0Q0FBZTs7OztJQUFmLFVBQWdCLE1BQU07UUFDcEIsT0FBTyxHQUFHLDhzRUFBQSxVQUNOLEVBQW9DLHNFQUdwQyxFQUE2Qyx5SUFLM0MsRUFBNEIsbzZEQW1GakMsS0EzRkcsSUFBSSxDQUFDLEtBQUssQ0FBQyxVQUFVLENBQUMsTUFBTSxDQUFDLE1BQU0sQ0FBQyxFQUdwQyxJQUFJLENBQUMsS0FBSyxDQUFDLGNBQWMsQ0FBQyxJQUFJLENBQUMsS0FBSyxFQUFFLE1BQU0sQ0FBQyxFQUszQyxJQUFJLENBQUMsVUFBVSxDQUFDLE1BQU0sQ0FBQyxJQUFJLENBQUMsRUFtRmhDO0lBQ0osQ0FBQzs7Z0JBN0xGLFNBQVMsU0FBQztvQkFDVCxRQUFRLEVBQUUsWUFBWTtvQkFDdEIsNjVEQUEwQztvQkFLMUMsU0FBUyxFQUFFLENBQUMsUUFBUSxDQUFDOztpQkFDdEI7Ozs7Z0JBVlEsUUFBUTs7O3VCQVlkLEtBQUs7d0JBQ0wsS0FBSzsyQkFDTCxLQUFLO2dDQUNMLEtBQUs7d0JBQ0wsS0FBSzswQkFDTCxLQUFLOytCQUNMLEtBQUs7eUJBQ0wsS0FBSzt1QkFDTCxLQUFLOzBCQUVMLE1BQU07NEJBRU4sV0FBVyxTQUFDLE9BQU87MEJBQ25CLFdBQVcsU0FBQyxhQUFhO3lCQUN6QixXQUFXLFNBQUMsWUFBWTs7SUFzSzNCLHlCQUFDO0NBQUEsQUE5TEQsSUE4TEM7U0FyTFksa0JBQWtCOzs7SUFDN0Isa0NBQXNCOztJQUN0QixtQ0FBdUI7O0lBQ3ZCLHNDQUEyQjs7SUFDM0IsMkNBQWdDOztJQUNoQyxtQ0FBdUI7O0lBQ3ZCLHFDQUF5Qjs7SUFDekIsMENBQThCOztJQUM5QixvQ0FBcUI7O0lBQ3JCLGtDQUFzQjs7SUFFdEIscUNBQTRDOztJQUU1Qyx1Q0FBZ0M7O0lBQ2hDLHFDQUFvRDs7SUFDcEQsb0NBQW1EOztJQUVuRCwyQ0FVRzs7SUFzQ0gsbUNBTUU7Ozs7O0lBMUNVLG1DQUF1QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIElucHV0LFxyXG4gIEhvc3RCaW5kaW5nLFxyXG4gIE91dHB1dCxcclxuICBFdmVudEVtaXR0ZXIsXHJcbiAgU2ltcGxlQ2hhbmdlc1xyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gXCJyeGpzXCI7XHJcbmltcG9ydCB7IENzc1V0aWxzIH0gZnJvbSBcIi4uL3V0aWxzXCI7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtYnV0dG9uXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtYnV0dG9uLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgc3R5bGVVcmxzOiBbXHJcbiAgICBcIi4vZHhjLWxpZ2h0LWJ1dHRvbi5jb21wb25lbnQuc2Nzc1wiLFxyXG4gICAgXCIuL2R4Yy1kYXJrLWJ1dHRvbi5jb21wb25lbnQuc2Nzc1wiXHJcbiAgXSxcclxuICBwcm92aWRlcnM6IFtDc3NVdGlsc11cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y0J1dHRvbkNvbXBvbmVudCB7XHJcbiAgQElucHV0KCkgbW9kZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHRoZW1lOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgZGlzYWJsZWQ6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgZGlzYWJsZVJpcHBsZTogYm9vbGVhbjtcclxuICBASW5wdXQoKSBsYWJlbDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGljb25TcmM6IHN0cmluZztcclxuICBASW5wdXQoKSBpY29uUG9zaXRpb246IHN0cmluZztcclxuICBASW5wdXQoKSBtYXJnaW46IGFueTtcclxuICBASW5wdXQoKSBzaXplOiBzdHJpbmc7XHJcblxyXG4gIEBPdXRwdXQoKSBvbkNsaWNrID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcblxyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5saWdodFwiKSBpc0xpZ2h0OiBib29sZWFuID0gdHJ1ZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5kYXJrXCIpIGlzRGFyazogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIG1vZGU6IFwiYmFzaWNcIixcclxuICAgIHRoZW1lOiBcImxpZ2h0XCIsXHJcbiAgICBkaXNhYmxlZDogZmFsc2UsXHJcbiAgICBkaXNhYmxlUmlwcGxlOiBmYWxzZSxcclxuICAgIGxhYmVsOiBudWxsLFxyXG4gICAgaWNvblNyYzogbnVsbCxcclxuICAgIGljb25Qb3NpdGlvbjogXCJiZWZvcmVcIixcclxuICAgIG1hcmdpbjogbnVsbCxcclxuICAgIHNpemU6IFwiZml0Q29udGVudFwiXHJcbiAgfSk7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzKSB7fVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgaWYgKHRoaXMuaWNvblBvc2l0aW9uICE9PSBcImFmdGVyXCIpIHtcclxuICAgICAgdGhpcy5pY29uUG9zaXRpb24gPSBcImJlZm9yZVwiO1xyXG4gICAgfVxyXG4gICAgaWYgKHRoaXMudGhlbWUgPT09IFwiZGFya1wiKSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IGZhbHNlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IHRydWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSB0cnVlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IGZhbHNlO1xyXG4gICAgfVxyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gICAgaWYgKHRoaXMudGhlbWUgPT09IFwiZGFya1wiKSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IGZhbHNlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IHRydWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSB0cnVlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IGZhbHNlO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uQ2xpY2tIYW5kbGVyKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2xpY2suZW1pdCgkZXZlbnQpO1xyXG4gIH1cclxuXHJcbiAgc2l6ZXMgPSB7XHJcbiAgICBzbWFsbDogXCI0MnB4XCIsXHJcbiAgICBtZWRpdW06IFwiMTIwcHhcIixcclxuICAgIGxhcmdlOiBcIjI0MHB4XCIsXHJcbiAgICBmaWxsUGFyZW50OiBcIjEwMCVcIixcclxuICAgIGZpdENvbnRlbnQ6IFwidW5zZXRcIlxyXG4gIH07XHJcblxyXG4gIHNldFBhZGRpbmcoc2l6ZSkge1xyXG4gICAgaWYgKHNpemUgPT09IFwic21hbGxcIikge1xyXG4gICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgIHBhZGRpbmc6IDExcHg7XHJcbiAgICAgICAgbWluLXdpZHRoOiBjYWxjKDEwMCUgLSAyMnB4KTtcclxuICAgICAgYDtcclxuICAgIH1cclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIHBhZGRpbmc6IDEycHggMzBweDtcclxuICAgICAgbWluLXdpZHRoOiB1bnNldDtcclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICAke3RoaXMudXRpbHMuZ2V0TWFyZ2lucyhpbnB1dHMubWFyZ2luKX1cclxuICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICAgIHZlcnRpY2FsLWFsaWduOiBtaWRkbGU7XHJcbiAgICAgICR7dGhpcy51dGlscy5jYWxjdWxhdGVXaWR0aCh0aGlzLnNpemVzLCBpbnB1dHMpfVxyXG4gICAgICBidXR0b24ubWF0LXJhaXNlZC1idXR0b24sXHJcbiAgICAgIGJ1dHRvbi5tYXQtYnV0dG9uLFxyXG4gICAgICBidXR0b24ubWF0LXN0cm9rZWQtYnV0dG9uLFxyXG4gICAgICBidXR0b24ubWF0LWZsYXQtYnV0dG9uIHtcclxuICAgICAgICAke3RoaXMuc2V0UGFkZGluZyhpbnB1dHMuc2l6ZSl9XHJcbiAgICAgICAgYm9yZGVyLXJhZGl1czogNHB4O1xyXG4gICAgICAgIHdpZHRoOiAxMDAlO1xyXG4gICAgICAgIG1pbi1oZWlnaHQ6IDQzcHg7XHJcbiAgICAgICAgbGluZS1oZWlnaHQ6IDE5cHg7XHJcbiAgICAgICAgZm9udC1zaXplOiAxNHB4O1xyXG4gICAgICAgIGZvbnQtd2VpZ2h0OiA1MDA7XHJcbiAgICAgICAgd2hpdGUtc3BhY2U6IG5vcm1hbDtcclxuICAgICAgICBsZXR0ZXItc3BhY2luZzogMXB4O1xyXG4gICAgICAgIGltZyB7XHJcbiAgICAgICAgICBoZWlnaHQ6IDE1cHg7XHJcbiAgICAgICAgICB3aWR0aDogMTVweDtcclxuICAgICAgICAgIHotaW5kZXg6IDIwO1xyXG4gICAgICAgIH1cclxuICAgICAgICAubWF0LXJpcHBsZS1lbGVtZW50IHtcclxuICAgICAgICAgIHRyYW5zaXRpb24tZHVyYXRpb246IDIwMG1zICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgICB0cmFuc2l0aW9uOiBvcGFjaXR5LCB0cmFuc2Zvcm0gMjAwbXMgY3ViaWMtYmV6aWVyKDAuNCwgMCwgMC4yLCAxKSAwbXM7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIHNwYW4ubWF0LWJ1dHRvbi13cmFwcGVyIHtcclxuICAgICAgICAgIHRleHQtdHJhbnNmb3JtOiB1cHBlcmNhc2U7XHJcbiAgICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgICAgIGp1c3RpZnktY29udGVudDogY2VudGVyO1xyXG5cclxuICAgICAgICAgICYgPiBzcGFuIHtcclxuICAgICAgICAgICAgZGlzcGxheTogYmxvY2s7XHJcbiAgICAgICAgICAgIHdpZHRoOiAxMDAlO1xyXG4gICAgICAgICAgICB6LWluZGV4OiAyMDtcclxuICAgICAgICAgICAgd2hpdGUtc3BhY2U6IG5vcm1hbDtcclxuICAgICAgICAgICAgb3ZlcmZsb3c6IGhpZGRlbjtcclxuICAgICAgICAgICAgdGV4dC1vdmVyZmxvdzogZWxsaXBzaXM7XHJcbiAgICAgICAgICAgIHRleHQtYWxpZ246IGNlbnRlcjtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIC5pY29uLWJlZm9yZSB7XHJcbiAgICAgICAgICAgIG1hcmdpbi1yaWdodDogMTBweDtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIC5pY29uLWFmdGVyIHtcclxuICAgICAgICAgICAgbWFyZ2luLWxlZnQ6IDEwcHg7XHJcbiAgICAgICAgICB9XHJcblxyXG4gICAgICAgICAgbWF0LWljb24ge1xyXG4gICAgICAgICAgICBmb250LXNpemU6IDIwcHg7XHJcbiAgICAgICAgICAgIHdpZHRoOiBhdXRvO1xyXG4gICAgICAgICAgICBoZWlnaHQ6IGF1dG87XHJcbiAgICAgICAgICAgIG1hcmdpbi1ib3R0b206IC0yLjVweDtcclxuICAgICAgICAgICAgbWFyZ2luLXRvcDogLTIuNXB4O1xyXG4gICAgICAgICAgfVxyXG5cclxuICAgICAgICAgIGkge1xyXG4gICAgICAgICAgICBmb250LXNpemU6IDE4cHg7XHJcbiAgICAgICAgICAgIG1hcmdpbi1ib3R0b206IC0yLjVweDtcclxuICAgICAgICAgICAgbWFyZ2luLXRvcDogLTIuNXB4O1xyXG4gICAgICAgICAgfVxyXG5cclxuICAgICAgICAgIG1hdC1pY29uOmZpcnN0LWNoaWxkLFxyXG4gICAgICAgICAgaTpmaXJzdC1jaGlsZCB7XHJcbiAgICAgICAgICAgIG1hcmdpbi1yaWdodDogNnB4O1xyXG5cclxuICAgICAgICAgICAgJjpsYXN0LWNoaWxkIHtcclxuICAgICAgICAgICAgICBtYXJnaW4tcmlnaHQ6IDZweDtcclxuICAgICAgICAgICAgICBtYXJnaW4tbGVmdDogNnB4O1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcblxyXG4gICAgICAgICAgc3BhbiArIG1hdC1pY29uLFxyXG4gICAgICAgICAgc3BhbiArIGkge1xyXG4gICAgICAgICAgICBtYXJnaW4tbGVmdDogNnB4O1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgJjphdHRyKGRpc2FibGVkKSB7XHJcbiAgICAgICAgICBjdXJzb3I6IG5vdC1hbGxvd2VkO1xyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgJjpkaXNhYmxlZCB7XHJcbiAgICAgICAgICBjdXJzb3I6IG5vdC1hbGxvd2VkO1xyXG4gICAgICAgICAgb3BhY2l0eTogMC41O1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG5cclxuICAgICAgYnV0dG9uLm1hdC1zdHJva2VkLWJ1dHRvbiB7XHJcbiAgICAgICAgcGFkZGluZzogMTBweCAyOHB4O1xyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxufVxyXG4iXX0=