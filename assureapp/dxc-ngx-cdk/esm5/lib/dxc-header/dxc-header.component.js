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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWhlYWRlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLWhlYWRlci9keGMtaGVhZGVyLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUNULEtBQUssRUFDTCxXQUFXLEVBRVgsTUFBTSxFQUNOLFlBQVksRUFFWixZQUFZLEVBQ2IsTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFDcEMsT0FBTyxFQUFFLE1BQU0sRUFBRSxlQUFlLEVBQUUsTUFBTSxjQUFjLENBQUM7QUFFdkQ7SUE4REUsNEJBQW9CLEtBQWU7UUFBZixVQUFLLEdBQUwsS0FBSyxDQUFVO1FBckQxQixVQUFLLEdBQVcsT0FBTyxDQUFDO1FBTXZCLFlBQU8sR0FBRyxJQUFJLFlBQVksRUFBTyxDQUFDO1FBRTVDLGlCQUFZLEdBQUcsS0FBSyxDQUFDO1FBQ3JCLGtCQUFhLEdBQUcsS0FBSyxDQUFDO1FBS3RCLGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsS0FBSyxFQUFFLE9BQU87WUFDZCxTQUFTLEVBQUUsS0FBSztZQUNoQixPQUFPLEVBQUUsSUFBSTtZQUNiLE1BQU0sRUFBRSxJQUFJO1lBQ1osT0FBTyxFQUFFLElBQUk7WUFDYixZQUFZLEVBQUUsS0FBSztZQUNuQixhQUFhLEVBQUUsS0FBSztZQUNwQixVQUFVLFlBQUE7U0FDWCxDQUFDLENBQUM7SUE4Qm1DLENBQUM7Ozs7O0lBM0J2QyxxQ0FBUTs7OztJQURSLFVBQ1MsS0FBSztRQUNaLElBQUksQ0FBQyxVQUFVLEdBQUcsS0FBSyxDQUFDLE1BQU0sQ0FBQyxVQUFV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QUNKLENBQUM7O2dCQTdTRixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLFlBQVk7b0JBQ3RCLDA3REFBMEM7b0JBRTFDLFNBQVMsRUFBRSxDQUFDLFFBQVEsQ0FBQzs7aUJBQ3RCOzs7O2dCQVJRLFFBQVE7Ozs0QkFVZCxXQUFXLFNBQUMsT0FBTzt3QkFFbkIsS0FBSzs0QkFDTCxLQUFLOzBCQUNMLEtBQUs7eUJBQ0wsS0FBSzswQkFDTCxLQUFLOzBCQUVMLE1BQU07MkJBbUJOLFlBQVksU0FBQyxlQUFlLEVBQUUsQ0FBQyxRQUFRLENBQUM7O0lBNFEzQyx5QkFBQztDQUFBLEFBOVNELElBOFNDO1NBeFNZLGtCQUFrQjs7O0lBQzdCLHVDQUFnQzs7SUFFaEMsbUNBQWlDOztJQUNqQyx1Q0FBNEI7O0lBQzVCLHFDQUF5Qjs7SUFDekIsb0NBQXFCOztJQUNyQixxQ0FBc0I7O0lBRXRCLHFDQUE0Qzs7SUFFNUMsMENBQXFCOztJQUNyQiwyQ0FBc0I7O0lBQ3RCLHdDQUFXOztJQUVYLDRDQUF1Qjs7SUFFdkIsMkNBU0c7Ozs7O0lBOEJTLG1DQUF1QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIElucHV0LFxyXG4gIEhvc3RCaW5kaW5nLFxyXG4gIE9uQ2hhbmdlcyxcclxuICBPdXRwdXQsXHJcbiAgRXZlbnRFbWl0dGVyLFxyXG4gIFNpbXBsZUNoYW5nZXMsXHJcbiAgSG9zdExpc3RlbmVyXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tIFwiLi4vdXRpbHNcIjtcclxuaW1wb3J0IHsgc3BhY2VzLCByZXNwb25zaXZlU2l6ZXMgfSBmcm9tICcuLi92YXJpYWJsZXMnO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLWhlYWRlclwiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLWhlYWRlci5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW1wiLi9keGMtaGVhZGVyLnNjc3NcIl0sXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHNdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNIZWFkZXJDb21wb25lbnQgaW1wbGVtZW50cyBPbkNoYW5nZXMge1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuXHJcbiAgQElucHV0KCkgdGhlbWU6IHN0cmluZyA9IFwibGlnaHRcIjtcclxuICBASW5wdXQoKSB1bmRlcmxpbmU6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgbG9nb1NyYzogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIG1hcmdpbjogYW55O1xyXG4gIEBJbnB1dCgpIHBhZGRpbmc6IGFueTtcclxuXHJcbiAgQE91dHB1dCgpIG9uQ2xpY2sgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgaXNSZXNwb25zaXZlID0gZmFsc2U7XHJcbiAgaXNNZW51VmlzaWJsZSA9IGZhbHNlO1xyXG4gIGlubmVyV2lkdGg7XHJcblxyXG4gIHJlc3BvbnNpdmVNZW51OiBzdHJpbmc7XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgdGhlbWU6IFwibGlnaHRcIixcclxuICAgIHVuZGVybGluZTogZmFsc2UsXHJcbiAgICBsb2dvU3JjOiBudWxsLFxyXG4gICAgbWFyZ2luOiBudWxsLFxyXG4gICAgcGFkZGluZzogbnVsbCxcclxuICAgIGlzUmVzcG9uc2l2ZTogZmFsc2UsXHJcbiAgICBpc01lbnVWaXNpYmxlOiBmYWxzZSxcclxuICAgIGlubmVyV2lkdGhcclxuICB9KTtcclxuXHJcbiAgQEhvc3RMaXN0ZW5lcihcIndpbmRvdzpyZXNpemVcIiwgW1wiJGV2ZW50XCJdKVxyXG4gIG9uUmVzaXplKGV2ZW50KSB7XHJcbiAgICB0aGlzLmlubmVyV2lkdGggPSBldmVudC50YXJnZXQuaW5uZXJXaWR0aDtcclxuICAgIGlmICh0aGlzLmlubmVyV2lkdGggPD0gcmVzcG9uc2l2ZVNpemVzLnRhYmxldCkge1xyXG4gICAgICB0aGlzLmlzUmVzcG9uc2l2ZSA9IHRydWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzUmVzcG9uc2l2ZSA9IGZhbHNlO1xyXG4gICAgfVxyXG4gICAgdGhpcy51cGRhdGVDc3MoKTtcclxuICB9XHJcblxyXG4gIHVwZGF0ZUNzcygpIHtcclxuXHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHtcclxuICAgICAgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksXHJcbiAgICAgIGlzTWVudVZpc2libGU6IHRoaXMuaXNNZW51VmlzaWJsZSxcclxuICAgICAgaXNSZXNwb25zaXZlOiB0aGlzLmlzUmVzcG9uc2l2ZSxcclxuICAgICAgaW5uZXJXaWR0aDogdGhpcy5pbm5lcldpZHRoXHJcbiAgICB9KX1gO1xyXG5cclxuICAgIHRoaXMucmVzcG9uc2l2ZU1lbnUgPSBgJHt0aGlzLmdldFJlc3BvbnNpdmVNZW51U3R5bGUoe1xyXG4gICAgICAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSxcclxuICAgICAgaXNNZW51VmlzaWJsZTogdGhpcy5pc01lbnVWaXNpYmxlLFxyXG4gICAgICBpc1Jlc3BvbnNpdmU6IHRoaXMuaXNSZXNwb25zaXZlLFxyXG4gICAgICBpbm5lcldpZHRoOiB0aGlzLmlubmVyV2lkdGhcclxuICAgIH0pfWA7XHJcbiAgfVxyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIHV0aWxzOiBDc3NVdGlscykge31cclxuXHJcbiAgcHVibGljIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5pbm5lcldpZHRoID0gd2luZG93LmlubmVyV2lkdGg7XHJcbiAgICBpZiAodGhpcy5pbm5lcldpZHRoIDw9IHJlc3BvbnNpdmVTaXplcy50YWJsZXQgJiYgIXRoaXMuaXNSZXNwb25zaXZlKSB7XHJcbiAgICAgIHRoaXMuaXNSZXNwb25zaXZlID0gdHJ1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuaXNSZXNwb25zaXZlID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgICB0aGlzLnVwZGF0ZUNzcygpO1xyXG4gIH1cclxuXHJcbiAgc2hvd01lbnUoKSB7XHJcbiAgICB0aGlzLmlzTWVudVZpc2libGUgPSAhdGhpcy5pc01lbnVWaXNpYmxlO1xyXG4gICAgdGhpcy51cGRhdGVDc3MoKTtcclxuICB9XHJcblxyXG4gIGdldEJvdHRvbU1hcmdpbihtYXJnaW4pIHtcclxuICAgIHJldHVybiBtYXJnaW4gJiYgdHlwZW9mIG1hcmdpbiAhPT0gXCJvYmplY3RcIlxyXG4gICAgICA/IGNzc2BcclxuICAgICAgICAgIG1hcmdpbi1ib3R0b206ICR7c3BhY2VzW21hcmdpbl19O1xyXG4gICAgICAgIGBcclxuICAgICAgOiBtYXJnaW4gJiYgbWFyZ2luICE9PSBudWxsXHJcbiAgICAgID8gY3NzYFxyXG4gICAgICAgICAgbWFyZ2luLWJvdHRvbTogJHtzcGFjZXNbbWFyZ2luW1wiYm90dG9tXCJdXX07XHJcbiAgICAgICAgYFxyXG4gICAgICA6IGNzc2BcclxuICAgICAgICAgIG1hcmdpbi1ib3R0b206IDBweDtcclxuICAgICAgICBgO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy51cGRhdGVDc3MoKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkNsaWNrSGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNsaWNrLmVtaXQoJGV2ZW50KTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBjaGVja01lbnVWaXNpYmxlKGlzTWVudVZpc2libGUpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIHRyYW5zZm9ybTogJHtpc01lbnVWaXNpYmxlID8gXCJ0cmFuc2xhdGVYKDApXCIgOiBcInRyYW5zbGF0ZVgoMTAwdncpXCJ9O1xyXG4gICAgICBvcGFjaXR5OiAke2lzTWVudVZpc2libGUgPyBcIjFcIiA6IFwiMC45NlwifTtcclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGdldFRoZW1lTG9nbyh0aGVtZSkge1xyXG4gICAgaWYgKHRoZW1lID09PSBcImxpZ2h0XCIpIHtcclxuICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICAubWF0LXRvb2xiYXItcm93IHtcclxuICAgICAgICAgIGJhY2tncm91bmQ6IHZhcigtLWJsYWNrLCBibGFjayk7XHJcbiAgICAgICAgICBjb2xvcjogdmFyKC0td2hpdGUsIHdoaXRlKTtcclxuICAgICAgICB9XHJcbiAgICAgICAgLnVuZGVybGluZWQge1xyXG4gICAgICAgICAgLm1hdC10b29sYmFyLXJvdyB7XHJcbiAgICAgICAgICAgIGJhY2tncm91bmQ6IHZhcigtLXdoaXRlLCB3aGl0ZSk7XHJcbiAgICAgICAgICAgIGNvbG9yOiB2YXIoLS1ibGFjaywgYmxhY2spO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgYm9yZGVyLWJvdHRvbTogMnB4IHNvbGlkIHZhcigtLWJsYWNrLCBibGFjayk7XHJcbiAgICAgICAgfVxyXG4gICAgICBgO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICAubWF0LXRvb2xiYXItcm93IHtcclxuICAgICAgICAgIGJhY2tncm91bmQ6IHZhcigtLXdoaXRlLCB3aGl0ZSk7XHJcbiAgICAgICAgICBjb2xvcjogdmFyKC0tYmxhY2ssIGJsYWNrKTtcclxuICAgICAgICB9XHJcbiAgICAgICAgLnVuZGVybGluZWQge1xyXG4gICAgICAgICAgLm1hdC10b29sYmFyLXJvdyB7XHJcbiAgICAgICAgICAgIGJhY2tncm91bmQ6IHZhcigtLWJsYWNrLCBibGFjayk7XHJcbiAgICAgICAgICAgIGNvbG9yOiB2YXIoLS13aGl0ZSwgd2hpdGUpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgYm9yZGVyLWJvdHRvbTogMnB4IHNvbGlkIHZhcigtLXdoaXRlLCB3aGl0ZSk7XHJcbiAgICAgICAgfVxyXG4gICAgICBgO1xyXG4gICAgfVxyXG4gIH1cclxuICBcclxuICBnZXRMb2dvRHhjKCl7XHJcbiAgICBpZiAodGhpcy50aGVtZSA9PT0gJ2xpZ2h0Jyl7XHJcbiAgICAgIHJldHVybiB0aGlzLnVuZGVybGluZSA/IFwiLi4vLi4vYXNzZXRzL2R4Y19sb2dvX2JsYWNrLnBuZ1wiIDogXCIuLi8uLi9hc3NldHMvZHhjX2xvZ29fd2hpdGUucG5nXCI7XHJcbiAgICB9XHJcbiAgICBlbHNle1xyXG4gICAgICAgIHJldHVybiAhdGhpcy51bmRlcmxpbmUgPyBcIi4uLy4uL2Fzc2V0cy9keGNfbG9nb19ibGFjay5wbmdcIiA6IFwiLi4vLi4vYXNzZXRzL2R4Y19sb2dvX3doaXRlLnBuZ1wiO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZ2V0RHluYW1pY1N0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgZGlzcGxheTogYmxvY2s7XHJcbiAgICAgIHdpZHRoOiAxMDAlO1xyXG4gICAgICAke3RoaXMuZ2V0Qm90dG9tTWFyZ2luKGlucHV0cy5tYXJnaW4pfVxyXG4gICAgICAuaGVhZGVyQW5jaG9yIHtcclxuICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICB9XHJcbiAgICAgIC5tYXQtdG9vbGJhciB7XHJcbiAgICAgICAgZm9udC1zaXplOiB1bnNldDtcclxuICAgICAgICAubWF0LXRvb2xiYXItcm93IHtcclxuICAgICAgICAgIG1pbi1oZWlnaHQ6IDY0cHg7XHJcbiAgICAgICAgfVxyXG4gICAgICAgICYudW5kZXJsaW5lZCB7XHJcbiAgICAgICAgICBtaW4taGVpZ2h0OiA2MnB4O1xyXG4gICAgICAgICAgLm1hdC10b29sYmFyLXJvdyB7XHJcbiAgICAgICAgICAgIG1pbi1oZWlnaHQ6IDYycHg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIG1hdC10b29sYmFyLXJvdy5tYXQtdG9vbGJhci1yb3csXHJcbiAgICAgIC5tYXQtdG9vbGJhci1yb3cge1xyXG4gICAgICAgIHBhZGRpbmc6IDAgMHB4IDAgMjBweDtcclxuICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgIGp1c3RpZnktY29udGVudDogc3BhY2UtYmV0d2VlbjtcclxuICAgICAgICBoZWlnaHQ6IGF1dG87XHJcbiAgICAgIH1cclxuICAgICAgJHt0aGlzLmdldFRoZW1lTG9nbyhpbnB1dHMudGhlbWUpfVxyXG4gICAgICAuZHhjLWxvZ28sXHJcbiAgICAgICAgaW1nIHtcclxuICAgICAgICAgIG1heC1oZWlnaHQ6IDMycHg7XHJcbiAgICAgICAgICB3aWR0aDogYXV0bztcclxuICAgICAgICAgIHZlcnRpY2FsLWFsaWduOiBtaWRkbGU7XHJcblxyXG4gICAgICAgICAgJjpob3ZlciB7XHJcbiAgICAgICAgICAgIGN1cnNvcjogcG9pbnRlcjtcclxuICAgICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICAuY29udGVudCB7XHJcbiAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICBqdXN0aWZ5LWNvbnRlbnQ6IGZsZXgtZW5kO1xyXG4gICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgICAgZmxleC13cmFwOiB3cmFwO1xyXG4gICAgICAgIHdpZHRoOiAxMDAlO1xyXG4gICAgICAgIG92ZXJmbG93OiBoaWRkZW47XHJcbiAgICAgICAgZm9udC1mYW1pbHk6IFwiT3BlbiBTYW5zXCIsIHNhbnMtc2VyaWY7XHJcbiAgICAgICAgJHt0aGlzLnV0aWxzLmdldFBhZGRpbmdzKGlucHV0cy5wYWRkaW5nKX1cclxuICAgICAgfVxyXG5cclxuICAgICAgLmhhbWJ1cmdlciB7XHJcbiAgICAgICAgcGFkZGluZzogJHt0aGlzLnV0aWxzLmdldFBhZGRpbmdzKGlucHV0cy5wYWRkaW5nKX07XHJcbiAgICAgICAgLmhhbWJ1cmdlckl0ZW0ge1xyXG4gICAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICAgIGZsZXgtZGlyZWN0aW9uOiBjb2x1bW47XHJcbiAgICAgICAgICBqdXN0aWZ5LWNvbnRlbnQ6IGNlbnRlcjtcclxuICAgICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgICAgICB3aWR0aDogNTRweDtcclxuICAgICAgICAgICY6aG92ZXIge1xyXG4gICAgICAgICAgICBjdXJzb3I6IHBvaW50ZXI7XHJcbiAgICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6ICR7KGlucHV0cy50aGVtZSA9PT0gXCJsaWdodFwiICYmXHJcbiAgICAgICAgICAgICAgaW5wdXRzLnVuZGVybGluZSkgfHxcclxuICAgICAgICAgICAgKGlucHV0cy50aGVtZSA9PT0gXCJkYXJrXCIgJiYgIWlucHV0cy51bmRlcmxpbmUpXHJcbiAgICAgICAgICAgICAgPyBcInZhcigtLWxpZ2h0R3JleSwgI0Q5RDlEOSlcIlxyXG4gICAgICAgICAgICAgIDogXCJ2YXIoLS1kYXJrR3JleSwgIzY2NjY2NilcIn07XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICAuaGFtYnVyZ2VySWNvbiB7XHJcbiAgICAgICAgICAgIHdpZHRoOiAyNHB4O1xyXG4gICAgICAgICAgICBoZWlnaHQ6IDI0cHg7XHJcbiAgICAgICAgICAgIHN2ZyBwYXRoIHtcclxuICAgICAgICAgICAgICBmaWxsOiAkeyhpbnB1dHMudGhlbWUgPT09IFwibGlnaHRcIiAmJiBpbnB1dHMudW5kZXJsaW5lKSB8fFxyXG4gICAgICAgICAgICAgIChpbnB1dHMudGhlbWUgPT09IFwiZGFya1wiICYmICFpbnB1dHMudW5kZXJsaW5lKVxyXG4gICAgICAgICAgICAgICAgPyBcInZhcigtLWJsYWNrLCBibGFjaylcIlxyXG4gICAgICAgICAgICAgICAgOiBcInZhcigtLXdoaXRlLCB3aGl0ZSlcIn07XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH1cclxuICAgICAgICAgIC5oYW1idXJnZXJUaXRsZSB7XHJcbiAgICAgICAgICAgIGZvbnQtc2l6ZTogMTBweDtcclxuICAgICAgICAgICAgdGV4dC10cmFuc2Zvcm06IHVwcGVyY2FzZTtcclxuICAgICAgICAgICAgZm9udC13ZWlnaHQ6IDYwMDtcclxuICAgICAgICAgICAgbGluZS1oZWlnaHQ6IDE0cHg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIC5vdmVybGF5IHtcclxuICAgICAgICBwb3NpdGlvbjogZml4ZWQ7XHJcbiAgICAgICAgdG9wOiAwO1xyXG4gICAgICAgIGxlZnQ6IDA7XHJcbiAgICAgICAgd2lkdGg6IDEwMHZ3O1xyXG4gICAgICAgIGhlaWdodDogMTAwdmg7XHJcbiAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogIzAwMDAwMGIzO1xyXG4gICAgICAgIHZpc2liaWxpdHk6ICR7aW5wdXRzLmlzTWVudVZpc2libGUgPyBcInZpc2libGVcIiA6IFwiaGlkZGVuXCJ9O1xyXG4gICAgICAgIG9wYWNpdHk6ICR7aW5wdXRzLmlzTWVudVZpc2libGUgPyBcIjFcIiA6IFwiMFwifTtcclxuICAgICAgICBkaXNwbGF5OiAke2lucHV0cy5pbm5lcldpZHRoIDw9IHJlc3BvbnNpdmVTaXplcy5tb2JpbGVMYXJnZVxyXG4gICAgICAgICAgPyBcIm5vbmVcIlxyXG4gICAgICAgICAgOiBcIlwifTtcclxuICAgICAgICB0cmFuc2l0aW9uOiBvcGFjaXR5IDAuMnMgMC4ycyBlYXNlLWluLW91dDtcclxuICAgICAgICB6LWluZGV4OiA5MDA7XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBnZXRSZXNwb25zaXZlTWVudVN0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgZmxleC1kaXJlY3Rpb246IGNvbHVtbjtcclxuICAgICAgYWxpZ24taXRlbXM6IGZsZXgtc3RhcnQ7XHJcbiAgICAgIGp1c3RpZnktY29udGVudDogc3BhY2UtZXZlbmx5O1xyXG4gICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1saWdodEdyZXksICNEOUQ5RDkpO1xyXG4gICAgICBwb3NpdGlvbjogZml4ZWQ7XHJcbiAgICAgIHRvcDogMDtcclxuICAgICAgcmlnaHQ6IDA7XHJcbiAgICAgIHotaW5kZXg6IDEwMDA7XHJcblxyXG4gICAgICBjb2xvcjogdmFyKC0tYmxhY2ssIGJsYWNrKTtcclxuICAgICAgd2lkdGg6ICR7aW5wdXRzLmlubmVyV2lkdGggPD0gcmVzcG9uc2l2ZVNpemVzLmxhcHRvcCAmJlxyXG4gICAgICBpbnB1dHMuaW5uZXJXaWR0aCA+IHJlc3BvbnNpdmVTaXplcy5tb2JpbGVMYXJnZVxyXG4gICAgICAgID8gXCJjYWxjKDYwdncgLSA0MHB4KVwiXHJcbiAgICAgICAgOiBcImNhbGMoMTAwdncgLSA0MHB4KVwifTtcclxuICAgICAgaGVpZ2h0OiAxMDB2aDtcclxuICAgICAgcGFkZGluZzogMjBweDtcclxuXHJcbiAgICAgICR7dGhpcy5jaGVja01lbnVWaXNpYmxlKGlucHV0cy5pc01lbnVWaXNpYmxlKX1cclxuICAgICAgdHJhbnNpdGlvbi1wcm9wZXJ0eTogdHJhbnNmb3JtLCBvcGFjaXR5O1xyXG4gICAgICB0cmFuc2l0aW9uLWR1cmF0aW9uOiAwLjZzO1xyXG4gICAgICB0cmFuc2l0aW9uLXRpbWluZy1mdW5jdGlvbjogZWFzZS1pbi1vdXQ7XHJcblxyXG4gICAgICBqdXN0aWZ5LWNvbnRlbnQ6IGZsZXgtc3RhcnQ7XHJcblxyXG4gICAgICAucmVzcG9uc2l2ZU1lbnUtSGVhZGVyIHtcclxuICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgIGZsZXgtZGlyZWN0aW9uOiByb3c7XHJcbiAgICAgICAgd2lkdGg6IDEwMCU7XHJcbiAgICAgICAgLmNsb3NlSWNvbiB7XHJcbiAgICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgICAganVzdGlmeS1jb250ZW50OiBmbGV4LWVuZDtcclxuICAgICAgICAgIHdpZHRoOiAxMDAlO1xyXG4gICAgICAgICAgJjpob3ZlciB7XHJcbiAgICAgICAgICAgIGN1cnNvcjogcG9pbnRlcjtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIC5tZW51Q29udGVudCB7XHJcbiAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICBmbGV4LWRpcmVjdGlvbjogY29sdW1uO1xyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxufVxyXG4iXX0=