/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-header/dxc-header.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Component, Input, HostBinding, Output, EventEmitter, HostListener } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import { spaces, responsiveSizes } from '../variables';
var DxcHeaderComponent = /** @class */ (function () {
    function DxcHeaderComponent(utils) {
        this.utils = utils;
        this.theme = "light";
        this.onClick = new EventEmitter();
        this.isResponsive = false;
        this.isMenuVisible = false;
        this.defaultInputs = new BehaviorSubject({
            theme: "light",
            underline: false,
            logoSrc: null,
            margin: null,
            padding: null,
            isResponsive: false,
            isMenuVisible: false,
            innerWidth: innerWidth
        });
    }
    /**
     * @param {?} event
     * @return {?}
     */
    DxcHeaderComponent.prototype.onResize = /**
     * @param {?} event
     * @return {?}
     */
    function (event) {
        this.innerWidth = event.target.innerWidth;
        if (this.innerWidth <= responsiveSizes.tablet) {
            this.isResponsive = true;
        }
        else {
            this.isResponsive = false;
        }
        this.updateCss();
    };
    /**
     * @return {?}
     */
    DxcHeaderComponent.prototype.updateCss = /**
     * @return {?}
     */
    function () {
        this.className = "" + this.getDynamicStyle(tslib_1.__assign({}, this.defaultInputs.getValue(), { isMenuVisible: this.isMenuVisible, isResponsive: this.isResponsive, innerWidth: this.innerWidth }));
        this.responsiveMenu = "" + this.getResponsiveMenuStyle(tslib_1.__assign({}, this.defaultInputs.getValue(), { isMenuVisible: this.isMenuVisible, isResponsive: this.isResponsive, innerWidth: this.innerWidth }));
    };
    /**
     * @return {?}
     */
    DxcHeaderComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.innerWidth = window.innerWidth;
        if (this.innerWidth <= responsiveSizes.tablet && !this.isResponsive) {
            this.isResponsive = true;
        }
        else {
            this.isResponsive = false;
        }
        this.updateCss();
    };
    /**
     * @return {?}
     */
    DxcHeaderComponent.prototype.showMenu = /**
     * @return {?}
     */
    function () {
        this.isMenuVisible = !this.isMenuVisible;
        this.updateCss();
    };
    /**
     * @param {?} margin
     * @return {?}
     */
    DxcHeaderComponent.prototype.getBottomMargin = /**
     * @param {?} margin
     * @return {?}
     */
    function (margin) {
        return margin && typeof margin !== "object"
            ? css(templateObject_1 || (templateObject_1 = tslib_1.__makeTemplateObject(["\n          margin-bottom: ", ";\n        "], ["\n          margin-bottom: ", ";\n        "])), spaces[margin]) : margin && margin !== null
            ? css(templateObject_2 || (templateObject_2 = tslib_1.__makeTemplateObject(["\n          margin-bottom: ", ";\n        "], ["\n          margin-bottom: ", ";\n        "])), spaces[margin["bottom"]]) : css(templateObject_3 || (templateObject_3 = tslib_1.__makeTemplateObject(["\n          margin-bottom: 0px;\n        "], ["\n          margin-bottom: 0px;\n        "])));
    };
    /**
     * @param {?} changes
     * @return {?}
     */
    DxcHeaderComponent.prototype.ngOnChanges = /**
     * @param {?} changes
     * @return {?}
     */
    function (changes) {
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
        this.updateCss();
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    DxcHeaderComponent.prototype.onClickHandler = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.onClick.emit($event);
    };
    /**
     * @param {?} isMenuVisible
     * @return {?}
     */
    DxcHeaderComponent.prototype.checkMenuVisible = /**
     * @param {?} isMenuVisible
     * @return {?}
     */
    function (isMenuVisible) {
        return css(templateObject_4 || (templateObject_4 = tslib_1.__makeTemplateObject(["\n      transform: ", ";\n      opacity: ", ";\n    "], ["\n      transform: ", ";\n      opacity: ", ";\n    "])), isMenuVisible ? "translateX(0)" : "translateX(100vw)", isMenuVisible ? "1" : "0.96");
    };
    /**
     * @private
     * @param {?} theme
     * @return {?}
     */
    DxcHeaderComponent.prototype.getThemeLogo = /**
     * @private
     * @param {?} theme
     * @return {?}
     */
    function (theme) {
        if (theme === "light") {
            return css(templateObject_5 || (templateObject_5 = tslib_1.__makeTemplateObject(["\n        .mat-toolbar-row {\n          background: var(--black, black);\n          color: var(--white, white);\n        }\n        .underlined {\n          .mat-toolbar-row {\n            background: var(--white, white);\n            color: var(--black, black);\n          }\n          border-bottom: 2px solid var(--black, black);\n        }\n      "], ["\n        .mat-toolbar-row {\n          background: var(--black, black);\n          color: var(--white, white);\n        }\n        .underlined {\n          .mat-toolbar-row {\n            background: var(--white, white);\n            color: var(--black, black);\n          }\n          border-bottom: 2px solid var(--black, black);\n        }\n      "])));
        }
        else {
            return css(templateObject_6 || (templateObject_6 = tslib_1.__makeTemplateObject(["\n        .mat-toolbar-row {\n          background: var(--white, white);\n          color: var(--black, black);\n        }\n        .underlined {\n          .mat-toolbar-row {\n            background: var(--black, black);\n            color: var(--white, white);\n          }\n          border-bottom: 2px solid var(--white, white);\n        }\n      "], ["\n        .mat-toolbar-row {\n          background: var(--white, white);\n          color: var(--black, black);\n        }\n        .underlined {\n          .mat-toolbar-row {\n            background: var(--black, black);\n            color: var(--white, white);\n          }\n          border-bottom: 2px solid var(--white, white);\n        }\n      "])));
        }
    };
    /**
     * @return {?}
     */
    DxcHeaderComponent.prototype.getLogoDxc = /**
     * @return {?}
     */
    function () {
        if (this.theme === 'light') {
            return this.underline ? "../../assets/dxc_logo_black.png" : "../../assets/dxc_logo_white.png";
        }
        else {
            return !this.underline ? "../../assets/dxc_logo_black.png" : "../../assets/dxc_logo_white.png";
        }
    };
    /**
     * @param {?} inputs
     * @return {?}
     */
    DxcHeaderComponent.prototype.getDynamicStyle = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        return css(templateObject_7 || (templateObject_7 = tslib_1.__makeTemplateObject(["\n      display: block;\n      width: 100%;\n      ", "\n      .headerAnchor {\n        display: flex;\n      }\n      .mat-toolbar {\n        font-size: unset;\n        .mat-toolbar-row {\n          min-height: 64px;\n        }\n        &.underlined {\n          min-height: 62px;\n          .mat-toolbar-row {\n            min-height: 62px;\n          }\n        }\n      }\n      mat-toolbar-row.mat-toolbar-row,\n      .mat-toolbar-row {\n        padding: 0 0px 0 20px;\n        display: flex;\n        justify-content: space-between;\n        height: auto;\n      }\n      ", "\n      .dxc-logo,\n        img {\n          max-height: 32px;\n          width: auto;\n          vertical-align: middle;\n\n          &:hover {\n            cursor: pointer;\n          }\n      }\n      .content {\n        display: flex;\n        justify-content: flex-end;\n        align-items: center;\n        flex-wrap: wrap;\n        width: 100%;\n        overflow: hidden;\n        font-family: \"Open Sans\", sans-serif;\n        ", "\n      }\n\n      .hamburger {\n        padding: ", ";\n        .hamburgerItem {\n          display: flex;\n          flex-direction: column;\n          justify-content: center;\n          align-items: center;\n          width: 54px;\n          &:hover {\n            cursor: pointer;\n            background-color: ", ";\n          }\n          .hamburgerIcon {\n            width: 24px;\n            height: 24px;\n            svg path {\n              fill: ", ";\n            }\n          }\n          .hamburgerTitle {\n            font-size: 10px;\n            text-transform: uppercase;\n            font-weight: 600;\n            line-height: 14px;\n          }\n        }\n      }\n      .overlay {\n        position: fixed;\n        top: 0;\n        left: 0;\n        width: 100vw;\n        height: 100vh;\n        background-color: #000000b3;\n        visibility: ", ";\n        opacity: ", ";\n        display: ", ";\n        transition: opacity 0.2s 0.2s ease-in-out;\n        z-index: 900;\n      }\n    "], ["\n      display: block;\n      width: 100%;\n      ", "\n      .headerAnchor {\n        display: flex;\n      }\n      .mat-toolbar {\n        font-size: unset;\n        .mat-toolbar-row {\n          min-height: 64px;\n        }\n        &.underlined {\n          min-height: 62px;\n          .mat-toolbar-row {\n            min-height: 62px;\n          }\n        }\n      }\n      mat-toolbar-row.mat-toolbar-row,\n      .mat-toolbar-row {\n        padding: 0 0px 0 20px;\n        display: flex;\n        justify-content: space-between;\n        height: auto;\n      }\n      ", "\n      .dxc-logo,\n        img {\n          max-height: 32px;\n          width: auto;\n          vertical-align: middle;\n\n          &:hover {\n            cursor: pointer;\n          }\n      }\n      .content {\n        display: flex;\n        justify-content: flex-end;\n        align-items: center;\n        flex-wrap: wrap;\n        width: 100%;\n        overflow: hidden;\n        font-family: \"Open Sans\", sans-serif;\n        ", "\n      }\n\n      .hamburger {\n        padding: ", ";\n        .hamburgerItem {\n          display: flex;\n          flex-direction: column;\n          justify-content: center;\n          align-items: center;\n          width: 54px;\n          &:hover {\n            cursor: pointer;\n            background-color: ",
            ";\n          }\n          .hamburgerIcon {\n            width: 24px;\n            height: 24px;\n            svg path {\n              fill: ",
            ";\n            }\n          }\n          .hamburgerTitle {\n            font-size: 10px;\n            text-transform: uppercase;\n            font-weight: 600;\n            line-height: 14px;\n          }\n        }\n      }\n      .overlay {\n        position: fixed;\n        top: 0;\n        left: 0;\n        width: 100vw;\n        height: 100vh;\n        background-color: #000000b3;\n        visibility: ", ";\n        opacity: ", ";\n        display: ",
            ";\n        transition: opacity 0.2s 0.2s ease-in-out;\n        z-index: 900;\n      }\n    "])), this.getBottomMargin(inputs.margin), this.getThemeLogo(inputs.theme), this.utils.getPaddings(inputs.padding), this.utils.getPaddings(inputs.padding), (inputs.theme === "light" &&
            inputs.underline) ||
            (inputs.theme === "dark" && !inputs.underline)
            ? "var(--lightGrey, #D9D9D9)"
            : "var(--darkGrey, #666666)", (inputs.theme === "light" && inputs.underline) ||
            (inputs.theme === "dark" && !inputs.underline)
            ? "var(--black, black)"
            : "var(--white, white)", inputs.isMenuVisible ? "visible" : "hidden", inputs.isMenuVisible ? "1" : "0", inputs.innerWidth <= responsiveSizes.mobileLarge
            ? "none"
            : "");
    };
    /**
     * @param {?} inputs
     * @return {?}
     */
    DxcHeaderComponent.prototype.getResponsiveMenuStyle = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        return css(templateObject_8 || (templateObject_8 = tslib_1.__makeTemplateObject(["\n      display: flex;\n      flex-direction: column;\n      align-items: flex-start;\n      justify-content: space-evenly;\n      background-color: var(--lightGrey, #D9D9D9);\n      position: fixed;\n      top: 0;\n      right: 0;\n      z-index: 1000;\n\n      color: var(--black, black);\n      width: ", ";\n      height: 100vh;\n      padding: 20px;\n\n      ", "\n      transition-property: transform, opacity;\n      transition-duration: 0.6s;\n      transition-timing-function: ease-in-out;\n\n      justify-content: flex-start;\n\n      .responsiveMenu-Header {\n        display: flex;\n        flex-direction: row;\n        width: 100%;\n        .closeIcon {\n          display: flex;\n          justify-content: flex-end;\n          width: 100%;\n          &:hover {\n            cursor: pointer;\n          }\n        }\n      }\n\n      .menuContent {\n        display: flex;\n        flex-direction: column;\n      }\n    "], ["\n      display: flex;\n      flex-direction: column;\n      align-items: flex-start;\n      justify-content: space-evenly;\n      background-color: var(--lightGrey, #D9D9D9);\n      position: fixed;\n      top: 0;\n      right: 0;\n      z-index: 1000;\n\n      color: var(--black, black);\n      width: ",
            ";\n      height: 100vh;\n      padding: 20px;\n\n      ", "\n      transition-property: transform, opacity;\n      transition-duration: 0.6s;\n      transition-timing-function: ease-in-out;\n\n      justify-content: flex-start;\n\n      .responsiveMenu-Header {\n        display: flex;\n        flex-direction: row;\n        width: 100%;\n        .closeIcon {\n          display: flex;\n          justify-content: flex-end;\n          width: 100%;\n          &:hover {\n            cursor: pointer;\n          }\n        }\n      }\n\n      .menuContent {\n        display: flex;\n        flex-direction: column;\n      }\n    "])), inputs.innerWidth <= responsiveSizes.laptop &&
            inputs.innerWidth > responsiveSizes.mobileLarge
            ? "calc(60vw - 40px)"
            : "calc(100vw - 40px)", this.checkMenuVisible(inputs.isMenuVisible));
    };
    DxcHeaderComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-header",
                    template: "<mat-toolbar [ngClass]=\"underline ? 'underlined' : ''\">\r\n  <mat-toolbar-row>\r\n    <a class=\"headerAnchor\" (click)=\"onClickHandler($event)\">\r\n      <img [src]=\"getLogoDxc()\" *ngIf=\"!logoSrc\"/>\r\n      <img *ngIf=\"logoSrc\" src=\"{{ logoSrc }}\" />\r\n    </a>\r\n    <div class=\"hamburger\">\r\n      <span (click)=\"showMenu()\" *ngIf=\"isResponsive\" class=\"hamburgerItem\">\r\n        <div class=\"hamburgerIcon\">\r\n          <svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\">\r\n            <path\r\n              d=\"M3,8H21a1,1,0,0,0,0-2H3A1,1,0,0,0,3,8Zm18,8H3a1,1,0,0,0,0,2H21a1,1,0,0,0,0-2Zm0-5H3a1,1,0,0,0,0,2H21a1,1,0,0,0,0-2Z\"\r\n              fill=\"white\"\r\n            />\r\n          </svg>\r\n        </div>\r\n        <span class=\"hamburgerTitle\">Menu</span>\r\n      </span>\r\n    </div>\r\n\r\n    <div *ngIf=\"!isResponsive\" class=\"content\">\r\n            <ng-content select=\"[id=unresponsive]\"></ng-content>\r\n    </div>\r\n  </mat-toolbar-row>\r\n</mat-toolbar>\r\n<div [class]=\"responsiveMenu\">\r\n  <div class=\"responsiveMenu-Header\">\r\n    <a class=\"headerAnchor\" (click)=\"onClickHandler($event)\">\r\n      <img [src]=\"getLogoDxc()\" *ngIf=\"!logoSrc\" />\r\n      <img *ngIf=\"logoSrc\" src=\"{{ logoSrc }}\" />\r\n    </a>\r\n    <div class=\"closeIcon\" (click)=\"showMenu()\">\r\n      <svg\r\n        xmlns=\"http://www.w3.org/2000/svg\"\r\n        width=\"24\"\r\n        height=\"24\"\r\n        viewBox=\"0 0 24 24\"\r\n      >\r\n        <path\r\n          d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\"\r\n        />\r\n        <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n      </svg>\r\n    </div>\r\n  </div>\r\n  <div class=\"menuContent\">\r\n    <ng-content select=\"[id=responsive]\"></ng-content>\r\n  </div>\r\n</div>\r\n<div (click)=\"showMenu()\" *ngIf=\"isMenuVisible\" class=\"overlay\"></div>\r\n",
                    providers: [CssUtils],
                    styles: [""]
                }] }
    ];
    /** @nocollapse */
    DxcHeaderComponent.ctorParameters = function () { return [
        { type: CssUtils }
    ]; };
    DxcHeaderComponent.propDecorators = {
        className: [{ type: HostBinding, args: ["class",] }],
        theme: [{ type: Input }],
        underline: [{ type: Input }],
        logoSrc: [{ type: Input }],
        margin: [{ type: Input }],
        padding: [{ type: Input }],
        onClick: [{ type: Output }],
        onResize: [{ type: HostListener, args: ["window:resize", ["$event"],] }]
    };
    return DxcHeaderComponent;
}());
export { DxcHeaderComponent };
if (false) {
    /** @type {?} */
    DxcHeaderComponent.prototype.className;
    /** @type {?} */
    DxcHeaderComponent.prototype.theme;
    /** @type {?} */
    DxcHeaderComponent.prototype.underline;
    /** @type {?} */
    DxcHeaderComponent.prototype.logoSrc;
    /** @type {?} */
    DxcHeaderComponent.prototype.margin;
    /** @type {?} */
    DxcHeaderComponent.prototype.padding;
    /** @type {?} */
    DxcHeaderComponent.prototype.onClick;
    /** @type {?} */
    DxcHeaderComponent.prototype.isResponsive;
    /** @type {?} */
    DxcHeaderComponent.prototype.isMenuVisible;
    /** @type {?} */
    DxcHeaderComponent.prototype.innerWidth;
    /** @type {?} */
    DxcHeaderComponent.prototype.responsiveMenu;
    /** @type {?} */
    DxcHeaderComponent.prototype.defaultInputs;
    /**
     * @type {?}
     * @private
     */
    DxcHeaderComponent.prototype.utils;
}
var templateObject_1, templateObject_2, templateObject_3, templateObject_4, templateObject_5, templateObject_6, templateObject_7, templateObject_8;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWhlYWRlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtaGVhZGVyL2R4Yy1oZWFkZXIuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBQ1QsS0FBSyxFQUNMLFdBQVcsRUFFWCxNQUFNLEVBQ04sWUFBWSxFQUVaLFlBQVksRUFDYixNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQzlCLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUNwQyxPQUFPLEVBQUUsTUFBTSxFQUFFLGVBQWUsRUFBRSxNQUFNLGNBQWMsQ0FBQztBQUV2RDtJQThERSw0QkFBb0IsS0FBZTtRQUFmLFVBQUssR0FBTCxLQUFLLENBQVU7UUFyRDFCLFVBQUssR0FBVyxPQUFPLENBQUM7UUFNdkIsWUFBTyxHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUFFNUMsaUJBQVksR0FBRyxLQUFLLENBQUM7UUFDckIsa0JBQWEsR0FBRyxLQUFLLENBQUM7UUFLdEIsa0JBQWEsR0FBRyxJQUFJLGVBQWUsQ0FBTTtZQUN2QyxLQUFLLEVBQUUsT0FBTztZQUNkLFNBQVMsRUFBRSxLQUFLO1lBQ2hCLE9BQU8sRUFBRSxJQUFJO1lBQ2IsTUFBTSxFQUFFLElBQUk7WUFDWixPQUFPLEVBQUUsSUFBSTtZQUNiLFlBQVksRUFBRSxLQUFLO1lBQ25CLGFBQWEsRUFBRSxLQUFLO1lBQ3BCLFVBQVUsWUFBQTtTQUNYLENBQUMsQ0FBQztJQThCbUMsQ0FBQzs7Ozs7SUEzQnZDLHFDQUFROzs7O0lBRFIsVUFDUyxLQUFLO1FBQ1osSUFBSSxDQUFDLFVBQVUsR0FBRyxLQUFLLENBQUMsTUFBTSxDQUFDLFVBQVUsQ0FBQztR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Qzs7Z0JBN1NGLFNBQVMsU0FBQztvQkFDVCxRQUFRLEVBQUUsWUFBWTtvQkFDdEIsMDdEQUEwQztvQkFFMUMsU0FBUyxFQUFFLENBQUMsUUFBUSxDQUFDOztpQkFDdEI7Ozs7Z0JBUlEsUUFBUTs7OzRCQVVkLFdBQVcsU0FBQyxPQUFPO3dCQUVuQixLQUFLOzRCQUNMLEtBQUs7MEJBQ0wsS0FBSzt5QkFDTCxLQUFLOzBCQUNMLEtBQUs7MEJBRUwsTUFBTTsyQkFtQk4sWUFBWSxTQUFDLGVBQWUsRUFBRSxDQUFDLFFBQVEsQ0FBQzs7SUE0UTNDLHlCQUFDO0NBQUEsQUE5U0QsSUE4U0M7U0F4U1ksa0JBQWtCOzs7SUFDN0IsdUNBQWdDOztJQUVoQyxtQ0FBaUM7O0lBQ2pDLHVDQUE0Qjs7SUFDNUIscUNBQXlCOztJQUN6QixvQ0FBcUI7O0lBQ3JCLHFDQUFzQjs7SUFFdEIscUNBQTRDOztJQUU1QywwQ0FBcUI7O0lBQ3JCLDJDQUFzQjs7SUFDdEIsd0NBQVc7O0lBRVgsNENBQXVCOztJQUV2QiwyQ0FTRzs7Ozs7SUE4QlMsbUNBQXVCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgSW5wdXQsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgT25DaGFuZ2VzLFxyXG4gIE91dHB1dCxcclxuICBFdmVudEVtaXR0ZXIsXHJcbiAgU2ltcGxlQ2hhbmdlcyxcclxuICBIb3N0TGlzdGVuZXJcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tIFwicnhqc1wiO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gXCIuLi91dGlsc1wiO1xyXG5pbXBvcnQgeyBzcGFjZXMsIHJlc3BvbnNpdmVTaXplcyB9IGZyb20gJy4uL3ZhcmlhYmxlcyc7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtaGVhZGVyXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtaGVhZGVyLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgc3R5bGVVcmxzOiBbXCIuL2R4Yy1oZWFkZXIuc2Nzc1wiXSxcclxuICBwcm92aWRlcnM6IFtDc3NVdGlsc11cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y0hlYWRlckNvbXBvbmVudCBpbXBsZW1lbnRzIE9uQ2hhbmdlcyB7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgY2xhc3NOYW1lO1xyXG5cclxuICBASW5wdXQoKSB0aGVtZTogc3RyaW5nID0gXCJsaWdodFwiO1xyXG4gIEBJbnB1dCgpIHVuZGVybGluZTogYm9vbGVhbjtcclxuICBASW5wdXQoKSBsb2dvU3JjOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgbWFyZ2luOiBhbnk7XHJcbiAgQElucHV0KCkgcGFkZGluZzogYW55O1xyXG5cclxuICBAT3V0cHV0KCkgb25DbGljayA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICBpc1Jlc3BvbnNpdmUgPSBmYWxzZTtcclxuICBpc01lbnVWaXNpYmxlID0gZmFsc2U7XHJcbiAgaW5uZXJXaWR0aDtcclxuXHJcbiAgcmVzcG9uc2l2ZU1lbnU6IHN0cmluZztcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICB0aGVtZTogXCJsaWdodFwiLFxyXG4gICAgdW5kZXJsaW5lOiBmYWxzZSxcclxuICAgIGxvZ29TcmM6IG51bGwsXHJcbiAgICBtYXJnaW46IG51bGwsXHJcbiAgICBwYWRkaW5nOiBudWxsLFxyXG4gICAgaXNSZXNwb25zaXZlOiBmYWxzZSxcclxuICAgIGlzTWVudVZpc2libGU6IGZhbHNlLFxyXG4gICAgaW5uZXJXaWR0aFxyXG4gIH0pO1xyXG5cclxuICBASG9zdExpc3RlbmVyKFwid2luZG93OnJlc2l6ZVwiLCBbXCIkZXZlbnRcIl0pXHJcbiAgb25SZXNpemUoZXZlbnQpIHtcclxuICAgIHRoaXMuaW5uZXJXaWR0aCA9IGV2ZW50LnRhcmdldC5pbm5lcldpZHRoO1xyXG4gICAgaWYgKHRoaXMuaW5uZXJXaWR0aCA8PSByZXNwb25zaXZlU2l6ZXMudGFibGV0KSB7XHJcbiAgICAgIHRoaXMuaXNSZXNwb25zaXZlID0gdHJ1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuaXNSZXNwb25zaXZlID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgICB0aGlzLnVwZGF0ZUNzcygpO1xyXG4gIH1cclxuXHJcbiAgdXBkYXRlQ3NzKCkge1xyXG5cclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUoe1xyXG4gICAgICAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSxcclxuICAgICAgaXNNZW51VmlzaWJsZTogdGhpcy5pc01lbnVWaXNpYmxlLFxyXG4gICAgICBpc1Jlc3BvbnNpdmU6IHRoaXMuaXNSZXNwb25zaXZlLFxyXG4gICAgICBpbm5lcldpZHRoOiB0aGlzLmlubmVyV2lkdGhcclxuICAgIH0pfWA7XHJcblxyXG4gICAgdGhpcy5yZXNwb25zaXZlTWVudSA9IGAke3RoaXMuZ2V0UmVzcG9uc2l2ZU1lbnVTdHlsZSh7XHJcbiAgICAgIC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLFxyXG4gICAgICBpc01lbnVWaXNpYmxlOiB0aGlzLmlzTWVudVZpc2libGUsXHJcbiAgICAgIGlzUmVzcG9uc2l2ZTogdGhpcy5pc1Jlc3BvbnNpdmUsXHJcbiAgICAgIGlubmVyV2lkdGg6IHRoaXMuaW5uZXJXaWR0aFxyXG4gICAgfSl9YDtcclxuICB9XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzKSB7fVxyXG5cclxuICBwdWJsaWMgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLmlubmVyV2lkdGggPSB3aW5kb3cuaW5uZXJXaWR0aDtcclxuICAgIGlmICh0aGlzLmlubmVyV2lkdGggPD0gcmVzcG9uc2l2ZVNpemVzLnRhYmxldCAmJiAhdGhpcy5pc1Jlc3BvbnNpdmUpIHtcclxuICAgICAgdGhpcy5pc1Jlc3BvbnNpdmUgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc1Jlc3BvbnNpdmUgPSBmYWxzZTtcclxuICAgIH1cclxuICAgIHRoaXMudXBkYXRlQ3NzKCk7XHJcbiAgfVxyXG5cclxuICBzaG93TWVudSgpIHtcclxuICAgIHRoaXMuaXNNZW51VmlzaWJsZSA9ICF0aGlzLmlzTWVudVZpc2libGU7XHJcbiAgICB0aGlzLnVwZGF0ZUNzcygpO1xyXG4gIH1cclxuXHJcbiAgZ2V0Qm90dG9tTWFyZ2luKG1hcmdpbikge1xyXG4gICAgcmV0dXJuIG1hcmdpbiAmJiB0eXBlb2YgbWFyZ2luICE9PSBcIm9iamVjdFwiXHJcbiAgICAgID8gY3NzYFxyXG4gICAgICAgICAgbWFyZ2luLWJvdHRvbTogJHtzcGFjZXNbbWFyZ2luXX07XHJcbiAgICAgICAgYFxyXG4gICAgICA6IG1hcmdpbiAmJiBtYXJnaW4gIT09IG51bGxcclxuICAgICAgPyBjc3NgXHJcbiAgICAgICAgICBtYXJnaW4tYm90dG9tOiAke3NwYWNlc1ttYXJnaW5bXCJib3R0b21cIl1dfTtcclxuICAgICAgICBgXHJcbiAgICAgIDogY3NzYFxyXG4gICAgICAgICAgbWFyZ2luLWJvdHRvbTogMHB4O1xyXG4gICAgICAgIGA7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLnVwZGF0ZUNzcygpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uQ2xpY2tIYW5kbGVyKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2xpY2suZW1pdCgkZXZlbnQpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIGNoZWNrTWVudVZpc2libGUoaXNNZW51VmlzaWJsZSkge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgdHJhbnNmb3JtOiAke2lzTWVudVZpc2libGUgPyBcInRyYW5zbGF0ZVgoMClcIiA6IFwidHJhbnNsYXRlWCgxMDB2dylcIn07XHJcbiAgICAgIG9wYWNpdHk6ICR7aXNNZW51VmlzaWJsZSA/IFwiMVwiIDogXCIwLjk2XCJ9O1xyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgZ2V0VGhlbWVMb2dvKHRoZW1lKSB7XHJcbiAgICBpZiAodGhlbWUgPT09IFwibGlnaHRcIikge1xyXG4gICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgIC5tYXQtdG9vbGJhci1yb3cge1xyXG4gICAgICAgICAgYmFja2dyb3VuZDogdmFyKC0tYmxhY2ssIGJsYWNrKTtcclxuICAgICAgICAgIGNvbG9yOiB2YXIoLS13aGl0ZSwgd2hpdGUpO1xyXG4gICAgICAgIH1cclxuICAgICAgICAudW5kZXJsaW5lZCB7XHJcbiAgICAgICAgICAubWF0LXRvb2xiYXItcm93IHtcclxuICAgICAgICAgICAgYmFja2dyb3VuZDogdmFyKC0td2hpdGUsIHdoaXRlKTtcclxuICAgICAgICAgICAgY29sb3I6IHZhcigtLWJsYWNrLCBibGFjayk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBib3JkZXItYm90dG9tOiAycHggc29saWQgdmFyKC0tYmxhY2ssIGJsYWNrKTtcclxuICAgICAgICB9XHJcbiAgICAgIGA7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgIC5tYXQtdG9vbGJhci1yb3cge1xyXG4gICAgICAgICAgYmFja2dyb3VuZDogdmFyKC0td2hpdGUsIHdoaXRlKTtcclxuICAgICAgICAgIGNvbG9yOiB2YXIoLS1ibGFjaywgYmxhY2spO1xyXG4gICAgICAgIH1cclxuICAgICAgICAudW5kZXJsaW5lZCB7XHJcbiAgICAgICAgICAubWF0LXRvb2xiYXItcm93IHtcclxuICAgICAgICAgICAgYmFja2dyb3VuZDogdmFyKC0tYmxhY2ssIGJsYWNrKTtcclxuICAgICAgICAgICAgY29sb3I6IHZhcigtLXdoaXRlLCB3aGl0ZSk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBib3JkZXItYm90dG9tOiAycHggc29saWQgdmFyKC0td2hpdGUsIHdoaXRlKTtcclxuICAgICAgICB9XHJcbiAgICAgIGA7XHJcbiAgICB9XHJcbiAgfVxyXG4gIFxyXG4gIGdldExvZ29EeGMoKXtcclxuICAgIGlmICh0aGlzLnRoZW1lID09PSAnbGlnaHQnKXtcclxuICAgICAgcmV0dXJuIHRoaXMudW5kZXJsaW5lID8gXCIuLi8uLi9hc3NldHMvZHhjX2xvZ29fYmxhY2sucG5nXCIgOiBcIi4uLy4uL2Fzc2V0cy9keGNfbG9nb193aGl0ZS5wbmdcIjtcclxuICAgIH1cclxuICAgIGVsc2V7XHJcbiAgICAgICAgcmV0dXJuICF0aGlzLnVuZGVybGluZSA/IFwiLi4vLi4vYXNzZXRzL2R4Y19sb2dvX2JsYWNrLnBuZ1wiIDogXCIuLi8uLi9hc3NldHMvZHhjX2xvZ29fd2hpdGUucG5nXCI7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBkaXNwbGF5OiBibG9jaztcclxuICAgICAgd2lkdGg6IDEwMCU7XHJcbiAgICAgICR7dGhpcy5nZXRCb3R0b21NYXJnaW4oaW5wdXRzLm1hcmdpbil9XHJcbiAgICAgIC5oZWFkZXJBbmNob3Ige1xyXG4gICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC10b29sYmFyIHtcclxuICAgICAgICBmb250LXNpemU6IHVuc2V0O1xyXG4gICAgICAgIC5tYXQtdG9vbGJhci1yb3cge1xyXG4gICAgICAgICAgbWluLWhlaWdodDogNjRweDtcclxuICAgICAgICB9XHJcbiAgICAgICAgJi51bmRlcmxpbmVkIHtcclxuICAgICAgICAgIG1pbi1oZWlnaHQ6IDYycHg7XHJcbiAgICAgICAgICAubWF0LXRvb2xiYXItcm93IHtcclxuICAgICAgICAgICAgbWluLWhlaWdodDogNjJweDtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgbWF0LXRvb2xiYXItcm93Lm1hdC10b29sYmFyLXJvdyxcclxuICAgICAgLm1hdC10b29sYmFyLXJvdyB7XHJcbiAgICAgICAgcGFkZGluZzogMCAwcHggMCAyMHB4O1xyXG4gICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAganVzdGlmeS1jb250ZW50OiBzcGFjZS1iZXR3ZWVuO1xyXG4gICAgICAgIGhlaWdodDogYXV0bztcclxuICAgICAgfVxyXG4gICAgICAke3RoaXMuZ2V0VGhlbWVMb2dvKGlucHV0cy50aGVtZSl9XHJcbiAgICAgIC5keGMtbG9nbyxcclxuICAgICAgICBpbWcge1xyXG4gICAgICAgICAgbWF4LWhlaWdodDogMzJweDtcclxuICAgICAgICAgIHdpZHRoOiBhdXRvO1xyXG4gICAgICAgICAgdmVydGljYWwtYWxpZ246IG1pZGRsZTtcclxuXHJcbiAgICAgICAgICAmOmhvdmVyIHtcclxuICAgICAgICAgICAgY3Vyc29yOiBwb2ludGVyO1xyXG4gICAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIC5jb250ZW50IHtcclxuICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgIGp1c3RpZnktY29udGVudDogZmxleC1lbmQ7XHJcbiAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgICBmbGV4LXdyYXA6IHdyYXA7XHJcbiAgICAgICAgd2lkdGg6IDEwMCU7XHJcbiAgICAgICAgb3ZlcmZsb3c6IGhpZGRlbjtcclxuICAgICAgICBmb250LWZhbWlseTogXCJPcGVuIFNhbnNcIiwgc2Fucy1zZXJpZjtcclxuICAgICAgICAke3RoaXMudXRpbHMuZ2V0UGFkZGluZ3MoaW5wdXRzLnBhZGRpbmcpfVxyXG4gICAgICB9XHJcblxyXG4gICAgICAuaGFtYnVyZ2VyIHtcclxuICAgICAgICBwYWRkaW5nOiAke3RoaXMudXRpbHMuZ2V0UGFkZGluZ3MoaW5wdXRzLnBhZGRpbmcpfTtcclxuICAgICAgICAuaGFtYnVyZ2VySXRlbSB7XHJcbiAgICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgICAgZmxleC1kaXJlY3Rpb246IGNvbHVtbjtcclxuICAgICAgICAgIGp1c3RpZnktY29udGVudDogY2VudGVyO1xyXG4gICAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgICAgIHdpZHRoOiA1NHB4O1xyXG4gICAgICAgICAgJjpob3ZlciB7XHJcbiAgICAgICAgICAgIGN1cnNvcjogcG9pbnRlcjtcclxuICAgICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogJHsoaW5wdXRzLnRoZW1lID09PSBcImxpZ2h0XCIgJiZcclxuICAgICAgICAgICAgICBpbnB1dHMudW5kZXJsaW5lKSB8fFxyXG4gICAgICAgICAgICAoaW5wdXRzLnRoZW1lID09PSBcImRhcmtcIiAmJiAhaW5wdXRzLnVuZGVybGluZSlcclxuICAgICAgICAgICAgICA/IFwidmFyKC0tbGlnaHRHcmV5LCAjRDlEOUQ5KVwiXHJcbiAgICAgICAgICAgICAgOiBcInZhcigtLWRhcmtHcmV5LCAjNjY2NjY2KVwifTtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIC5oYW1idXJnZXJJY29uIHtcclxuICAgICAgICAgICAgd2lkdGg6IDI0cHg7XHJcbiAgICAgICAgICAgIGhlaWdodDogMjRweDtcclxuICAgICAgICAgICAgc3ZnIHBhdGgge1xyXG4gICAgICAgICAgICAgIGZpbGw6ICR7KGlucHV0cy50aGVtZSA9PT0gXCJsaWdodFwiICYmIGlucHV0cy51bmRlcmxpbmUpIHx8XHJcbiAgICAgICAgICAgICAgKGlucHV0cy50aGVtZSA9PT0gXCJkYXJrXCIgJiYgIWlucHV0cy51bmRlcmxpbmUpXHJcbiAgICAgICAgICAgICAgICA/IFwidmFyKC0tYmxhY2ssIGJsYWNrKVwiXHJcbiAgICAgICAgICAgICAgICA6IFwidmFyKC0td2hpdGUsIHdoaXRlKVwifTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgLmhhbWJ1cmdlclRpdGxlIHtcclxuICAgICAgICAgICAgZm9udC1zaXplOiAxMHB4O1xyXG4gICAgICAgICAgICB0ZXh0LXRyYW5zZm9ybTogdXBwZXJjYXNlO1xyXG4gICAgICAgICAgICBmb250LXdlaWdodDogNjAwO1xyXG4gICAgICAgICAgICBsaW5lLWhlaWdodDogMTRweDtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgLm92ZXJsYXkge1xyXG4gICAgICAgIHBvc2l0aW9uOiBmaXhlZDtcclxuICAgICAgICB0b3A6IDA7XHJcbiAgICAgICAgbGVmdDogMDtcclxuICAgICAgICB3aWR0aDogMTAwdnc7XHJcbiAgICAgICAgaGVpZ2h0OiAxMDB2aDtcclxuICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiAjMDAwMDAwYjM7XHJcbiAgICAgICAgdmlzaWJpbGl0eTogJHtpbnB1dHMuaXNNZW51VmlzaWJsZSA/IFwidmlzaWJsZVwiIDogXCJoaWRkZW5cIn07XHJcbiAgICAgICAgb3BhY2l0eTogJHtpbnB1dHMuaXNNZW51VmlzaWJsZSA/IFwiMVwiIDogXCIwXCJ9O1xyXG4gICAgICAgIGRpc3BsYXk6ICR7aW5wdXRzLmlubmVyV2lkdGggPD0gcmVzcG9uc2l2ZVNpemVzLm1vYmlsZUxhcmdlXHJcbiAgICAgICAgICA/IFwibm9uZVwiXHJcbiAgICAgICAgICA6IFwiXCJ9O1xyXG4gICAgICAgIHRyYW5zaXRpb246IG9wYWNpdHkgMC4ycyAwLjJzIGVhc2UtaW4tb3V0O1xyXG4gICAgICAgIHotaW5kZXg6IDkwMDtcclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIGdldFJlc3BvbnNpdmVNZW51U3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICBmbGV4LWRpcmVjdGlvbjogY29sdW1uO1xyXG4gICAgICBhbGlnbi1pdGVtczogZmxleC1zdGFydDtcclxuICAgICAganVzdGlmeS1jb250ZW50OiBzcGFjZS1ldmVubHk7XHJcbiAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLWxpZ2h0R3JleSwgI0Q5RDlEOSk7XHJcbiAgICAgIHBvc2l0aW9uOiBmaXhlZDtcclxuICAgICAgdG9wOiAwO1xyXG4gICAgICByaWdodDogMDtcclxuICAgICAgei1pbmRleDogMTAwMDtcclxuXHJcbiAgICAgIGNvbG9yOiB2YXIoLS1ibGFjaywgYmxhY2spO1xyXG4gICAgICB3aWR0aDogJHtpbnB1dHMuaW5uZXJXaWR0aCA8PSByZXNwb25zaXZlU2l6ZXMubGFwdG9wICYmXHJcbiAgICAgIGlucHV0cy5pbm5lcldpZHRoID4gcmVzcG9uc2l2ZVNpemVzLm1vYmlsZUxhcmdlXHJcbiAgICAgICAgPyBcImNhbGMoNjB2dyAtIDQwcHgpXCJcclxuICAgICAgICA6IFwiY2FsYygxMDB2dyAtIDQwcHgpXCJ9O1xyXG4gICAgICBoZWlnaHQ6IDEwMHZoO1xyXG4gICAgICBwYWRkaW5nOiAyMHB4O1xyXG5cclxuICAgICAgJHt0aGlzLmNoZWNrTWVudVZpc2libGUoaW5wdXRzLmlzTWVudVZpc2libGUpfVxyXG4gICAgICB0cmFuc2l0aW9uLXByb3BlcnR5OiB0cmFuc2Zvcm0sIG9wYWNpdHk7XHJcbiAgICAgIHRyYW5zaXRpb24tZHVyYXRpb246IDAuNnM7XHJcbiAgICAgIHRyYW5zaXRpb24tdGltaW5nLWZ1bmN0aW9uOiBlYXNlLWluLW91dDtcclxuXHJcbiAgICAgIGp1c3RpZnktY29udGVudDogZmxleC1zdGFydDtcclxuXHJcbiAgICAgIC5yZXNwb25zaXZlTWVudS1IZWFkZXIge1xyXG4gICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgZmxleC1kaXJlY3Rpb246IHJvdztcclxuICAgICAgICB3aWR0aDogMTAwJTtcclxuICAgICAgICAuY2xvc2VJY29uIHtcclxuICAgICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgICBqdXN0aWZ5LWNvbnRlbnQ6IGZsZXgtZW5kO1xyXG4gICAgICAgICAgd2lkdGg6IDEwMCU7XHJcbiAgICAgICAgICAmOmhvdmVyIHtcclxuICAgICAgICAgICAgY3Vyc29yOiBwb2ludGVyO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG5cclxuICAgICAgLm1lbnVDb250ZW50IHtcclxuICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgIGZsZXgtZGlyZWN0aW9uOiBjb2x1bW47XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG59XHJcbiJdfQ==