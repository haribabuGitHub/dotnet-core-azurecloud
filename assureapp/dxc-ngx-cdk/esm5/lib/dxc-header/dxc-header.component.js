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
import { spaces, responsiveSizes } from "../variables.js";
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
            return css(templateObject_5 || (templateObject_5 = tslib_1.__makeTemplateObject(["\n        .mat-toolbar-row {\n          background: var(--black);\n          color: var(--white);\n        }\n        .underlined {\n          .mat-toolbar-row {\n            background: var(--white);\n            color: var(--black);\n          }\n          border-bottom: 2px solid var(--black);\n        }\n      "], ["\n        .mat-toolbar-row {\n          background: var(--black);\n          color: var(--white);\n        }\n        .underlined {\n          .mat-toolbar-row {\n            background: var(--white);\n            color: var(--black);\n          }\n          border-bottom: 2px solid var(--black);\n        }\n      "])));
        }
        else {
            return css(templateObject_6 || (templateObject_6 = tslib_1.__makeTemplateObject(["\n        .mat-toolbar-row {\n          background: var(--white);\n          color: var(--black);\n        }\n        .underlined {\n          .mat-toolbar-row {\n            background: var(--black);\n            color: var(--white);\n          }\n          border-bottom: 2px solid var(--white);\n        }\n      "], ["\n        .mat-toolbar-row {\n          background: var(--white);\n          color: var(--black);\n        }\n        .underlined {\n          .mat-toolbar-row {\n            background: var(--black);\n            color: var(--white);\n          }\n          border-bottom: 2px solid var(--white);\n        }\n      "])));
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
            ? "var(--lightGrey)"
            : "var(--darkGrey)", (inputs.theme === "light" && inputs.underline) ||
            (inputs.theme === "dark" && !inputs.underline)
            ? "var(--black)"
            : "var(--white)", inputs.isMenuVisible ? "visible" : "hidden", inputs.isMenuVisible ? "1" : "0", inputs.innerWidth <= responsiveSizes.mobileLarge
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
        return css(templateObject_8 || (templateObject_8 = tslib_1.__makeTemplateObject(["\n      display: flex;\n      flex-direction: column;\n      align-items: flex-start;\n      justify-content: space-evenly;\n      background-color: var(--lightGrey);\n      position: fixed;\n      top: 0;\n      right: 0;\n      z-index: 1000;\n\n      color: var(--black);\n      width: ", ";\n      height: 100vh;\n      padding: 20px;\n\n      ", "\n      transition-property: transform, opacity;\n      transition-duration: 0.6s;\n      transition-timing-function: ease-in-out;\n\n      justify-content: flex-start;\n\n      .responsiveMenu-Header {\n        display: flex;\n        flex-direction: row;\n        width: 100%;\n        .closeIcon {\n          display: flex;\n          justify-content: flex-end;\n          width: 100%;\n          &:hover {\n            cursor: pointer;\n          }\n        }\n      }\n\n      .menuContent {\n        display: flex;\n        flex-direction: column;\n      }\n    "], ["\n      display: flex;\n      flex-direction: column;\n      align-items: flex-start;\n      justify-content: space-evenly;\n      background-color: var(--lightGrey);\n      position: fixed;\n      top: 0;\n      right: 0;\n      z-index: 1000;\n\n      color: var(--black);\n      width: ",
            ";\n      height: 100vh;\n      padding: 20px;\n\n      ", "\n      transition-property: transform, opacity;\n      transition-duration: 0.6s;\n      transition-timing-function: ease-in-out;\n\n      justify-content: flex-start;\n\n      .responsiveMenu-Header {\n        display: flex;\n        flex-direction: row;\n        width: 100%;\n        .closeIcon {\n          display: flex;\n          justify-content: flex-end;\n          width: 100%;\n          &:hover {\n            cursor: pointer;\n          }\n        }\n      }\n\n      .menuContent {\n        display: flex;\n        flex-direction: column;\n      }\n    "])), inputs.innerWidth <= responsiveSizes.laptop &&
            inputs.innerWidth > responsiveSizes.mobileLarge
            ? "calc(60vw - 40px)"
            : "calc(100vw - 40px)", this.checkMenuVisible(inputs.isMenuVisible));
    };
    DxcHeaderComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-header",
                    template: "<mat-toolbar [ngClass]=\"underline ? 'underlined' : ''\" theme>\r\n  <mat-toolbar-row>\r\n    <a class=\"headerAnchor\" (click)=\"onClickHandler($event)\">\r\n      <img [src]=\"getLogoDxc()\" *ngIf=\"!logoSrc\"/>\r\n      <img *ngIf=\"logoSrc\" src=\"{{ logoSrc }}\" />\r\n    </a>\r\n    <div class=\"hamburger\">\r\n      <span (click)=\"showMenu()\" *ngIf=\"isResponsive\" class=\"hamburgerItem\">\r\n        <div class=\"hamburgerIcon\">\r\n          <svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\">\r\n            <path\r\n              d=\"M3,8H21a1,1,0,0,0,0-2H3A1,1,0,0,0,3,8Zm18,8H3a1,1,0,0,0,0,2H21a1,1,0,0,0,0-2Zm0-5H3a1,1,0,0,0,0,2H21a1,1,0,0,0,0-2Z\"\r\n              fill=\"white\"\r\n            />\r\n          </svg>\r\n        </div>\r\n        <span class=\"hamburgerTitle\">Menu</span>\r\n      </span>\r\n    </div>\r\n\r\n    <div *ngIf=\"!isResponsive\" class=\"content\">\r\n            <ng-content select=\"[id=unresponsive]\"></ng-content>\r\n    </div>\r\n  </mat-toolbar-row>\r\n</mat-toolbar>\r\n<div theme [class]=\"responsiveMenu\">\r\n  <div class=\"responsiveMenu-Header\">\r\n    <a class=\"headerAnchor\" (click)=\"onClickHandler($event)\">\r\n      <img [src]=\"getLogoDxc()\" *ngIf=\"!logoSrc\" />\r\n      <img *ngIf=\"logoSrc\" src=\"{{ logoSrc }}\" />\r\n    </a>\r\n    <div class=\"closeIcon\" (click)=\"showMenu()\">\r\n      <svg\r\n        xmlns=\"http://www.w3.org/2000/svg\"\r\n        width=\"24\"\r\n        height=\"24\"\r\n        viewBox=\"0 0 24 24\"\r\n      >\r\n        <path\r\n          d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\"\r\n        />\r\n        <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n      </svg>\r\n    </div>\r\n  </div>\r\n  <div class=\"menuContent\">\r\n    <ng-content select=\"[id=responsive]\"></ng-content>\r\n    <!-- <ng-container *ngTemplateOutlet=\"contentTpl\"></ng-container> -->\r\n  </div>\r\n</div>\r\n<div (click)=\"showMenu()\" *ngIf=\"isMenuVisible\" class=\"overlay\"></div>\r\n<!-- <ng-template #contentTpl><ng-content></ng-content></ng-template> -->\r\n",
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWhlYWRlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLWhlYWRlci9keGMtaGVhZGVyLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUNULEtBQUssRUFDTCxXQUFXLEVBRVgsTUFBTSxFQUNOLFlBQVksRUFFWixZQUFZLEVBQ2IsTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFDcEMsT0FBTyxFQUFFLE1BQU0sRUFBRSxlQUFlLEVBQUUsTUFBTSxpQkFBaUIsQ0FBQztBQUUxRDtJQWdFRSw0QkFBb0IsS0FBZTtRQUFmLFVBQUssR0FBTCxLQUFLLENBQVU7UUF2RDFCLFVBQUssR0FBVyxPQUFPLENBQUM7UUFNdkIsWUFBTyxHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUFFNUMsaUJBQVksR0FBRyxLQUFLLENBQUM7UUFDckIsa0JBQWEsR0FBRyxLQUFLLENBQUM7UUFLdEIsa0JBQWEsR0FBRyxJQUFJLGVBQWUsQ0FBTTtZQUN2QyxLQUFLLEVBQUUsT0FBTztZQUNkLFNBQVMsRUFBRSxLQUFLO1lBQ2hCLE9BQU8sRUFBRSxJQUFJO1lBQ2IsTUFBTSxFQUFFLElBQUk7WUFDWixPQUFPLEVBQUUsSUFBSTtZQUNiLFlBQVksRUFBRSxLQUFLO1lBQ25CLGFBQWEsRUFBRSxLQUFLO1lBQ3BCLFVBQVUsWUFBQTtTQUNYLENBQUMsQ0FBQztJQWdDbUMsQ0FBQzs7Ozs7SUE3QnZDLHFDQUFROzs7O0lBRFIsVUFDUyxLQUFLO1FBQ1osSUFBSSxDQUFDLFVBQVUsR0FBRyxLQUFLLENBQUMsTUFBTSxDQUFDLFVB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Qzs7Z0JBL1NGLFNBQVMsU0FBQztvQkFDVCxRQUFRLEVBQUUsWUFBWTtvQkFDdEIsa21FQUEwQztvQkFFMUMsU0FBUyxFQUFFLENBQUMsUUFBUSxDQUFDOztpQkFDdEI7Ozs7Z0JBUlEsUUFBUTs7OzRCQVVkLFdBQVcsU0FBQyxPQUFPO3dCQUVuQixLQUFLOzRCQUNMLEtBQUs7MEJBQ0wsS0FBSzt5QkFDTCxLQUFLOzBCQUNMLEtBQUs7MEJBRUwsTUFBTTsyQkFtQk4sWUFBWSxTQUFDLGVBQWUsRUFBRSxDQUFDLFFBQVEsQ0FBQzs7SUE4UTNDLHlCQUFDO0NBQUEsQUFoVEQsSUFnVEM7U0ExU1ksa0JBQWtCOzs7SUFDN0IsdUNBQWdDOztJQUVoQyxtQ0FBaUM7O0lBQ2pDLHVDQUE0Qjs7SUFDNUIscUNBQXlCOztJQUN6QixvQ0FBcUI7O0lBQ3JCLHFDQUFzQjs7SUFFdEIscUNBQTRDOztJQUU1QywwQ0FBcUI7O0lBQ3JCLDJDQUFzQjs7SUFDdEIsd0NBQVc7O0lBRVgsNENBQXVCOztJQUV2QiwyQ0FTRzs7Ozs7SUFnQ1MsbUNBQXVCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgSW5wdXQsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgT25DaGFuZ2VzLFxyXG4gIE91dHB1dCxcclxuICBFdmVudEVtaXR0ZXIsXHJcbiAgU2ltcGxlQ2hhbmdlcyxcclxuICBIb3N0TGlzdGVuZXJcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tIFwicnhqc1wiO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gXCIuLi91dGlsc1wiO1xyXG5pbXBvcnQgeyBzcGFjZXMsIHJlc3BvbnNpdmVTaXplcyB9IGZyb20gXCIuLi92YXJpYWJsZXMuanNcIjtcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1oZWFkZXJcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy1oZWFkZXIuY29tcG9uZW50Lmh0bWxcIixcclxuICBzdHlsZVVybHM6IFtcIi4vZHhjLWhlYWRlci5zY3NzXCJdLFxyXG4gIHByb3ZpZGVyczogW0Nzc1V0aWxzXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjSGVhZGVyQ29tcG9uZW50IGltcGxlbWVudHMgT25DaGFuZ2VzIHtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzc1wiKSBjbGFzc05hbWU7XHJcblxyXG4gIEBJbnB1dCgpIHRoZW1lOiBzdHJpbmcgPSBcImxpZ2h0XCI7XHJcbiAgQElucHV0KCkgdW5kZXJsaW5lOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIGxvZ29TcmM6IHN0cmluZztcclxuICBASW5wdXQoKSBtYXJnaW46IGFueTtcclxuICBASW5wdXQoKSBwYWRkaW5nOiBhbnk7XHJcblxyXG4gIEBPdXRwdXQoKSBvbkNsaWNrID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcblxyXG4gIGlzUmVzcG9uc2l2ZSA9IGZhbHNlO1xyXG4gIGlzTWVudVZpc2libGUgPSBmYWxzZTtcclxuICBpbm5lcldpZHRoO1xyXG5cclxuICByZXNwb25zaXZlTWVudTogc3RyaW5nO1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIHRoZW1lOiBcImxpZ2h0XCIsXHJcbiAgICB1bmRlcmxpbmU6IGZhbHNlLFxyXG4gICAgbG9nb1NyYzogbnVsbCxcclxuICAgIG1hcmdpbjogbnVsbCxcclxuICAgIHBhZGRpbmc6IG51bGwsXHJcbiAgICBpc1Jlc3BvbnNpdmU6IGZhbHNlLFxyXG4gICAgaXNNZW51VmlzaWJsZTogZmFsc2UsXHJcbiAgICBpbm5lcldpZHRoXHJcbiAgfSk7XHJcblxyXG4gIEBIb3N0TGlzdGVuZXIoXCJ3aW5kb3c6cmVzaXplXCIsIFtcIiRldmVudFwiXSlcclxuICBvblJlc2l6ZShldmVudCkge1xyXG4gICAgdGhpcy5pbm5lcldpZHRoID0gZXZlbnQudGFyZ2V0LmlubmVyV2lkdGg7XHJcbiAgICBpZiAodGhpcy5pbm5lcldpZHRoIDw9IHJlc3BvbnNpdmVTaXplcy50YWJsZXQpIHtcclxuICAgICAgdGhpcy5pc1Jlc3BvbnNpdmUgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc1Jlc3BvbnNpdmUgPSBmYWxzZTtcclxuICAgIH1cclxuICAgIHRoaXMudXBkYXRlQ3NzKCk7XHJcbiAgfVxyXG5cclxuICB1cGRhdGVDc3MoKSB7XHJcblxyXG5cclxuXHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHtcclxuICAgICAgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksXHJcbiAgICAgIGlzTWVudVZpc2libGU6IHRoaXMuaXNNZW51VmlzaWJsZSxcclxuICAgICAgaXNSZXNwb25zaXZlOiB0aGlzLmlzUmVzcG9uc2l2ZSxcclxuICAgICAgaW5uZXJXaWR0aDogdGhpcy5pbm5lcldpZHRoXHJcbiAgICB9KX1gO1xyXG5cclxuICAgIHRoaXMucmVzcG9uc2l2ZU1lbnUgPSBgJHt0aGlzLmdldFJlc3BvbnNpdmVNZW51U3R5bGUoe1xyXG4gICAgICAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSxcclxuICAgICAgaXNNZW51VmlzaWJsZTogdGhpcy5pc01lbnVWaXNpYmxlLFxyXG4gICAgICBpc1Jlc3BvbnNpdmU6IHRoaXMuaXNSZXNwb25zaXZlLFxyXG4gICAgICBpbm5lcldpZHRoOiB0aGlzLmlubmVyV2lkdGhcclxuICAgIH0pfWA7XHJcbiAgfVxyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIHV0aWxzOiBDc3NVdGlscykge31cclxuXHJcbiAgcHVibGljIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5pbm5lcldpZHRoID0gd2luZG93LmlubmVyV2lkdGg7XHJcbiAgICBpZiAodGhpcy5pbm5lcldpZHRoIDw9IHJlc3BvbnNpdmVTaXplcy50YWJsZXQgJiYgIXRoaXMuaXNSZXNwb25zaXZlKSB7XHJcbiAgICAgIHRoaXMuaXNSZXNwb25zaXZlID0gdHJ1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuaXNSZXNwb25zaXZlID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgICB0aGlzLnVwZGF0ZUNzcygpO1xyXG4gIH1cclxuXHJcbiAgc2hvd01lbnUoKSB7XHJcbiAgICB0aGlzLmlzTWVudVZpc2libGUgPSAhdGhpcy5pc01lbnVWaXNpYmxlO1xyXG4gICAgdGhpcy51cGRhdGVDc3MoKTtcclxuICB9XHJcblxyXG4gIGdldEJvdHRvbU1hcmdpbihtYXJnaW4pIHtcclxuICAgIHJldHVybiBtYXJnaW4gJiYgdHlwZW9mIG1hcmdpbiAhPT0gXCJvYmplY3RcIlxyXG4gICAgICA/IGNzc2BcclxuICAgICAgICAgIG1hcmdpbi1ib3R0b206ICR7c3BhY2VzW21hcmdpbl19O1xyXG4gICAgICAgIGBcclxuICAgICAgOiBtYXJnaW4gJiYgbWFyZ2luICE9PSBudWxsXHJcbiAgICAgID8gY3NzYFxyXG4gICAgICAgICAgbWFyZ2luLWJvdHRvbTogJHtzcGFjZXNbbWFyZ2luW1wiYm90dG9tXCJdXX07XHJcbiAgICAgICAgYFxyXG4gICAgICA6IGNzc2BcclxuICAgICAgICAgIG1hcmdpbi1ib3R0b206IDBweDtcclxuICAgICAgICBgO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy51cGRhdGVDc3MoKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkNsaWNrSGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNsaWNrLmVtaXQoJGV2ZW50KTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBjaGVja01lbnVWaXNpYmxlKGlzTWVudVZpc2libGUpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIHRyYW5zZm9ybTogJHtpc01lbnVWaXNpYmxlID8gXCJ0cmFuc2xhdGVYKDApXCIgOiBcInRyYW5zbGF0ZVgoMTAwdncpXCJ9O1xyXG4gICAgICBvcGFjaXR5OiAke2lzTWVudVZpc2libGUgPyBcIjFcIiA6IFwiMC45NlwifTtcclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGdldFRoZW1lTG9nbyh0aGVtZSkge1xyXG4gICAgaWYgKHRoZW1lID09PSBcImxpZ2h0XCIpIHtcclxuICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICAubWF0LXRvb2xiYXItcm93IHtcclxuICAgICAgICAgIGJhY2tncm91bmQ6IHZhcigtLWJsYWNrKTtcclxuICAgICAgICAgIGNvbG9yOiB2YXIoLS13aGl0ZSk7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIC51bmRlcmxpbmVkIHtcclxuICAgICAgICAgIC5tYXQtdG9vbGJhci1yb3cge1xyXG4gICAgICAgICAgICBiYWNrZ3JvdW5kOiB2YXIoLS13aGl0ZSk7XHJcbiAgICAgICAgICAgIGNvbG9yOiB2YXIoLS1ibGFjayk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBib3JkZXItYm90dG9tOiAycHggc29saWQgdmFyKC0tYmxhY2spO1xyXG4gICAgICAgIH1cclxuICAgICAgYDtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgLm1hdC10b29sYmFyLXJvdyB7XHJcbiAgICAgICAgICBiYWNrZ3JvdW5kOiB2YXIoLS13aGl0ZSk7XHJcbiAgICAgICAgICBjb2xvcjogdmFyKC0tYmxhY2spO1xyXG4gICAgICAgIH1cclxuICAgICAgICAudW5kZXJsaW5lZCB7XHJcbiAgICAgICAgICAubWF0LXRvb2xiYXItcm93IHtcclxuICAgICAgICAgICAgYmFja2dyb3VuZDogdmFyKC0tYmxhY2spO1xyXG4gICAgICAgICAgICBjb2xvcjogdmFyKC0td2hpdGUpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgYm9yZGVyLWJvdHRvbTogMnB4IHNvbGlkIHZhcigtLXdoaXRlKTtcclxuICAgICAgICB9XHJcbiAgICAgIGA7XHJcbiAgICB9XHJcbiAgfVxyXG4gIFxyXG4gIGdldExvZ29EeGMoKXtcclxuICAgIGlmICh0aGlzLnRoZW1lID09PSAnbGlnaHQnKXtcclxuICAgICAgcmV0dXJuIHRoaXMudW5kZXJsaW5lID8gXCIuLi8uLi9hc3NldHMvZHhjX2xvZ29fYmxhY2sucG5nXCIgOiBcIi4uLy4uL2Fzc2V0cy9keGNfbG9nb193aGl0ZS5wbmdcIjtcclxuICAgIH1cclxuICAgIGVsc2V7XHJcbiAgICAgICAgcmV0dXJuICF0aGlzLnVuZGVybGluZSA/IFwiLi4vLi4vYXNzZXRzL2R4Y19sb2dvX2JsYWNrLnBuZ1wiIDogXCIuLi8uLi9hc3NldHMvZHhjX2xvZ29fd2hpdGUucG5nXCI7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBkaXNwbGF5OiBibG9jaztcclxuICAgICAgd2lkdGg6IDEwMCU7XHJcbiAgICAgICR7dGhpcy5nZXRCb3R0b21NYXJnaW4oaW5wdXRzLm1hcmdpbil9XHJcbiAgICAgIC5oZWFkZXJBbmNob3Ige1xyXG4gICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC10b29sYmFyIHtcclxuICAgICAgICBmb250LXNpemU6IHVuc2V0O1xyXG4gICAgICAgIC5tYXQtdG9vbGJhci1yb3cge1xyXG4gICAgICAgICAgbWluLWhlaWdodDogNjRweDtcclxuICAgICAgICB9XHJcbiAgICAgICAgJi51bmRlcmxpbmVkIHtcclxuICAgICAgICAgIG1pbi1oZWlnaHQ6IDYycHg7XHJcbiAgICAgICAgICAubWF0LXRvb2xiYXItcm93IHtcclxuICAgICAgICAgICAgbWluLWhlaWdodDogNjJweDtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgbWF0LXRvb2xiYXItcm93Lm1hdC10b29sYmFyLXJvdyxcclxuICAgICAgLm1hdC10b29sYmFyLXJvdyB7XHJcbiAgICAgICAgcGFkZGluZzogMCAwcHggMCAyMHB4O1xyXG4gICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAganVzdGlmeS1jb250ZW50OiBzcGFjZS1iZXR3ZWVuO1xyXG4gICAgICAgIGhlaWdodDogYXV0bztcclxuICAgICAgfVxyXG4gICAgICAke3RoaXMuZ2V0VGhlbWVMb2dvKGlucHV0cy50aGVtZSl9XHJcbiAgICAgIC5keGMtbG9nbyxcclxuICAgICAgICBpbWcge1xyXG4gICAgICAgICAgbWF4LWhlaWdodDogMzJweDtcclxuICAgICAgICAgIHdpZHRoOiBhdXRvO1xyXG4gICAgICAgICAgdmVydGljYWwtYWxpZ246IG1pZGRsZTtcclxuXHJcbiAgICAgICAgICAmOmhvdmVyIHtcclxuICAgICAgICAgICAgY3Vyc29yOiBwb2ludGVyO1xyXG4gICAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIC5jb250ZW50IHtcclxuICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgIGp1c3RpZnktY29udGVudDogZmxleC1lbmQ7XHJcbiAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgICBmbGV4LXdyYXA6IHdyYXA7XHJcbiAgICAgICAgd2lkdGg6IDEwMCU7XHJcbiAgICAgICAgb3ZlcmZsb3c6IGhpZGRlbjtcclxuICAgICAgICBmb250LWZhbWlseTogXCJPcGVuIFNhbnNcIiwgc2Fucy1zZXJpZjtcclxuICAgICAgICAke3RoaXMudXRpbHMuZ2V0UGFkZGluZ3MoaW5wdXRzLnBhZGRpbmcpfVxyXG4gICAgICB9XHJcblxyXG4gICAgICAuaGFtYnVyZ2VyIHtcclxuICAgICAgICBwYWRkaW5nOiAke3RoaXMudXRpbHMuZ2V0UGFkZGluZ3MoaW5wdXRzLnBhZGRpbmcpfTtcclxuICAgICAgICAuaGFtYnVyZ2VySXRlbSB7XHJcbiAgICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgICAgZmxleC1kaXJlY3Rpb246IGNvbHVtbjtcclxuICAgICAgICAgIGp1c3RpZnktY29udGVudDogY2VudGVyO1xyXG4gICAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgICAgIHdpZHRoOiA1NHB4O1xyXG4gICAgICAgICAgJjpob3ZlciB7XHJcbiAgICAgICAgICAgIGN1cnNvcjogcG9pbnRlcjtcclxuICAgICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogJHsoaW5wdXRzLnRoZW1lID09PSBcImxpZ2h0XCIgJiZcclxuICAgICAgICAgICAgICBpbnB1dHMudW5kZXJsaW5lKSB8fFxyXG4gICAgICAgICAgICAoaW5wdXRzLnRoZW1lID09PSBcImRhcmtcIiAmJiAhaW5wdXRzLnVuZGVybGluZSlcclxuICAgICAgICAgICAgICA/IFwidmFyKC0tbGlnaHRHcmV5KVwiXHJcbiAgICAgICAgICAgICAgOiBcInZhcigtLWRhcmtHcmV5KVwifTtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIC5oYW1idXJnZXJJY29uIHtcclxuICAgICAgICAgICAgd2lkdGg6IDI0cHg7XHJcbiAgICAgICAgICAgIGhlaWdodDogMjRweDtcclxuICAgICAgICAgICAgc3ZnIHBhdGgge1xyXG4gICAgICAgICAgICAgIGZpbGw6ICR7KGlucHV0cy50aGVtZSA9PT0gXCJsaWdodFwiICYmIGlucHV0cy51bmRlcmxpbmUpIHx8XHJcbiAgICAgICAgICAgICAgKGlucHV0cy50aGVtZSA9PT0gXCJkYXJrXCIgJiYgIWlucHV0cy51bmRlcmxpbmUpXHJcbiAgICAgICAgICAgICAgICA/IFwidmFyKC0tYmxhY2spXCJcclxuICAgICAgICAgICAgICAgIDogXCJ2YXIoLS13aGl0ZSlcIn07XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH1cclxuICAgICAgICAgIC5oYW1idXJnZXJUaXRsZSB7XHJcbiAgICAgICAgICAgIGZvbnQtc2l6ZTogMTBweDtcclxuICAgICAgICAgICAgdGV4dC10cmFuc2Zvcm06IHVwcGVyY2FzZTtcclxuICAgICAgICAgICAgZm9udC13ZWlnaHQ6IDYwMDtcclxuICAgICAgICAgICAgbGluZS1oZWlnaHQ6IDE0cHg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIC5vdmVybGF5IHtcclxuICAgICAgICBwb3NpdGlvbjogZml4ZWQ7XHJcbiAgICAgICAgdG9wOiAwO1xyXG4gICAgICAgIGxlZnQ6IDA7XHJcbiAgICAgICAgd2lkdGg6IDEwMHZ3O1xyXG4gICAgICAgIGhlaWdodDogMTAwdmg7XHJcbiAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogIzAwMDAwMGIzO1xyXG4gICAgICAgIHZpc2liaWxpdHk6ICR7aW5wdXRzLmlzTWVudVZpc2libGUgPyBcInZpc2libGVcIiA6IFwiaGlkZGVuXCJ9O1xyXG4gICAgICAgIG9wYWNpdHk6ICR7aW5wdXRzLmlzTWVudVZpc2libGUgPyBcIjFcIiA6IFwiMFwifTtcclxuICAgICAgICBkaXNwbGF5OiAke2lucHV0cy5pbm5lcldpZHRoIDw9IHJlc3BvbnNpdmVTaXplcy5tb2JpbGVMYXJnZVxyXG4gICAgICAgICAgPyBcIm5vbmVcIlxyXG4gICAgICAgICAgOiBcIlwifTtcclxuICAgICAgICB0cmFuc2l0aW9uOiBvcGFjaXR5IDAuMnMgMC4ycyBlYXNlLWluLW91dDtcclxuICAgICAgICB6LWluZGV4OiA5MDA7XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBnZXRSZXNwb25zaXZlTWVudVN0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgZmxleC1kaXJlY3Rpb246IGNvbHVtbjtcclxuICAgICAgYWxpZ24taXRlbXM6IGZsZXgtc3RhcnQ7XHJcbiAgICAgIGp1c3RpZnktY29udGVudDogc3BhY2UtZXZlbmx5O1xyXG4gICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1saWdodEdyZXkpO1xyXG4gICAgICBwb3NpdGlvbjogZml4ZWQ7XHJcbiAgICAgIHRvcDogMDtcclxuICAgICAgcmlnaHQ6IDA7XHJcbiAgICAgIHotaW5kZXg6IDEwMDA7XHJcblxyXG4gICAgICBjb2xvcjogdmFyKC0tYmxhY2spO1xyXG4gICAgICB3aWR0aDogJHtpbnB1dHMuaW5uZXJXaWR0aCA8PSByZXNwb25zaXZlU2l6ZXMubGFwdG9wICYmXHJcbiAgICAgIGlucHV0cy5pbm5lcldpZHRoID4gcmVzcG9uc2l2ZVNpemVzLm1vYmlsZUxhcmdlXHJcbiAgICAgICAgPyBcImNhbGMoNjB2dyAtIDQwcHgpXCJcclxuICAgICAgICA6IFwiY2FsYygxMDB2dyAtIDQwcHgpXCJ9O1xyXG4gICAgICBoZWlnaHQ6IDEwMHZoO1xyXG4gICAgICBwYWRkaW5nOiAyMHB4O1xyXG5cclxuICAgICAgJHt0aGlzLmNoZWNrTWVudVZpc2libGUoaW5wdXRzLmlzTWVudVZpc2libGUpfVxyXG4gICAgICB0cmFuc2l0aW9uLXByb3BlcnR5OiB0cmFuc2Zvcm0sIG9wYWNpdHk7XHJcbiAgICAgIHRyYW5zaXRpb24tZHVyYXRpb246IDAuNnM7XHJcbiAgICAgIHRyYW5zaXRpb24tdGltaW5nLWZ1bmN0aW9uOiBlYXNlLWluLW91dDtcclxuXHJcbiAgICAgIGp1c3RpZnktY29udGVudDogZmxleC1zdGFydDtcclxuXHJcbiAgICAgIC5yZXNwb25zaXZlTWVudS1IZWFkZXIge1xyXG4gICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgZmxleC1kaXJlY3Rpb246IHJvdztcclxuICAgICAgICB3aWR0aDogMTAwJTtcclxuICAgICAgICAuY2xvc2VJY29uIHtcclxuICAgICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgICBqdXN0aWZ5LWNvbnRlbnQ6IGZsZXgtZW5kO1xyXG4gICAgICAgICAgd2lkdGg6IDEwMCU7XHJcbiAgICAgICAgICAmOmhvdmVyIHtcclxuICAgICAgICAgICAgY3Vyc29yOiBwb2ludGVyO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG5cclxuICAgICAgLm1lbnVDb250ZW50IHtcclxuICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgIGZsZXgtZGlyZWN0aW9uOiBjb2x1bW47XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG59XHJcbiJdfQ==