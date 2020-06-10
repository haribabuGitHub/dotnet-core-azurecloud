/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-dropdown/dxc-dropdown.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Component, Input, Output, EventEmitter, HostBinding, ViewChild, ChangeDetectionStrategy } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
var DxcDropdownComponent = /** @class */ (function () {
    function DxcDropdownComponent(utils) {
        this.utils = utils;
        this.isLight = true;
        this.isDark = false;
        this.theme = "light";
        this.disableRipple = false;
        this.iconPosition = "before";
        this.optionsIconPosition = "before";
        this.mode = "basic";
        this.showCaret = true;
        this.label = "";
        this.selectOption = new EventEmitter();
        this.defaultInputs = new BehaviorSubject({
            theme: "light",
            options: null,
            disableRipple: false,
            name: null,
            iconPosition: "before",
            optionsIconPosition: "before",
            mode: "basic",
            showCaret: true,
            iconSrc: null,
            label: null,
            margin: null,
            padding: null,
            size: "fitContent"
        });
        this.arrowClass = "down";
        this.menuOpened = "closed";
        this.width = "";
        this.sizes = {
            small: "60px",
            medium: "240px",
            large: "480px",
            fillParent: "100%",
            fitContent: "unset"
        };
    }
    /**
     * @return {?}
     */
    DxcDropdownComponent.prototype.ngOnInit = /**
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
     * @return {?}
     */
    DxcDropdownComponent.prototype.ngAfterViewChecked = /**
     * @return {?}
     */
    function () {
        if (this.dropdownButton &&
            this.dropdownButton._elementRef &&
            this.dropdownButton._elementRef.nativeElement &&
            this.dropdownButton._elementRef.nativeElement.offsetWidth) {
            this.width = this.dropdownButton._elementRef.nativeElement.offsetWidth;
            this.menuOptions = "" + this.setDxcMenuOptionsStyle(this.defaultInputs.getValue());
            this.menuOptions = "" + this.setWidth();
        }
    };
    /**
     * @param {?} theme
     * @return {?}
     */
    DxcDropdownComponent.prototype.getStylesForTheme = /**
     * @param {?} theme
     * @return {?}
     */
    function (theme) {
        if (theme === "light") {
            return this.getStylesForLightTheme();
        }
        else {
            return this.getStylesForDarkTheme();
        }
    };
    /**
     * @param {?} theme
     * @param {?} mode
     * @return {?}
     */
    DxcDropdownComponent.prototype.getBackgroundColorBaseOnModeAndTheme = /**
     * @param {?} theme
     * @param {?} mode
     * @return {?}
     */
    function (theme, mode) {
        /** @type {?} */
        var backgroundColor = "";
        /** @type {?} */
        var borderColor = "";
        /** @type {?} */
        var color = "";
        if (theme === "light" && mode === "outlined") {
            backgroundColor = "var(--white)";
            borderColor = "var(--black)";
            color = "var(--black)";
        }
        else if (theme === "light" && mode === "basic") {
            backgroundColor = "var(--black)";
            borderColor = "var(--white)";
            color = "var(--white)";
        }
        else if (theme === "dark" && mode === "outlined") {
            backgroundColor = "var(--black)";
            borderColor = "var(--white)";
            color = "var(--white)";
        }
        else if (theme === "dark" && mode === "basic") {
            backgroundColor = "var(--white)";
            borderColor = "var(--white)";
            color = "var(--black)";
        }
        else {
            backgroundColor = "var(--white)";
            borderColor = "var(--black)";
            color = "var(--black)";
        }
        return css(templateObject_1 || (templateObject_1 = tslib_1.__makeTemplateObject(["\n      background-color: ", ";\n      border-color: ", ";\n      margin-top: ", ";\n      .mat-menu-item {\n        color: ", ";\n      }\n    "], ["\n      background-color: ", ";\n      border-color: ", ";\n      margin-top: ", ";\n      .mat-menu-item {\n        color: ", ";\n      }\n    "])), backgroundColor, borderColor, mode === "outlined" ? "-2px" : "2px", color);
    };
    /**
     * @return {?}
     */
    DxcDropdownComponent.prototype.getStylesForDarkTheme = /**
     * @return {?}
     */
    function () {
        return css(templateObject_2 || (templateObject_2 = tslib_1.__makeTemplateObject(["\n      ", "\n\n      .mat-menu-item {\n        &:hover {\n          color: black;\n          background: var(--darkWhite);\n        }\n        &:active {\n          color: white;\n          background: var(--darkGrey);\n        }\n      }\n    "], ["\n      ", "\n\n      .mat-menu-item {\n        &:hover {\n          color: black;\n          background: var(--darkWhite);\n        }\n        &:active {\n          color: white;\n          background: var(--darkGrey);\n        }\n      }\n    "])), this.getBackgroundColorBaseOnModeAndTheme("dark", this.mode));
    };
    /**
     * @return {?}
     */
    DxcDropdownComponent.prototype.getStylesForLightTheme = /**
     * @return {?}
     */
    function () {
        return css(templateObject_3 || (templateObject_3 = tslib_1.__makeTemplateObject(["\n      background-color: var(--black);\n      border-bottom-left-radius: 2px;\n      border-bottom-right-radius: 2px;\n      border-top-left-radius: 0px;\n      border-top-right-radius: 0px;\n      max-width: ", "px;\n      border: ", ";\n      ", "\n      .mat-menu-item {\n        &:hover {\n          background: var(--darkWhite);\n          color: var(--black);\n        }\n        &:active {\n          background: var(--lightGrey);\n        }\n      }\n      &.basic {\n        background-color: var(--black);\n        .mat-menu-content {\n          .mat-menu-item {\n            color: var(--white);\n            &:hover {\n              background: var(--darkWhite);\n              color: var(--black);\n            }\n            &:active {\n              background: var(--lightGrey);\n              color: var(--black);\n            }\n          }\n        }\n      }\n    "], ["\n      background-color: var(--black);\n      border-bottom-left-radius: 2px;\n      border-bottom-right-radius: 2px;\n      border-top-left-radius: 0px;\n      border-top-right-radius: 0px;\n      max-width: ", "px;\n      border: ", ";\n      ", "\n      .mat-menu-item {\n        &:hover {\n          background: var(--darkWhite);\n          color: var(--black);\n        }\n        &:active {\n          background: var(--lightGrey);\n        }\n      }\n      &.basic {\n        background-color: var(--black);\n        .mat-menu-content {\n          .mat-menu-item {\n            color: var(--white);\n            &:hover {\n              background: var(--darkWhite);\n              color: var(--black);\n            }\n            &:active {\n              background: var(--lightGrey);\n              color: var(--black);\n            }\n          }\n        }\n      }\n    "])), this.width, this.mode === 'outlined' ? '2px solid' : 'none', this.getBackgroundColorBaseOnModeAndTheme("light", this.mode));
    };
    /**
     * @return {?}
     */
    DxcDropdownComponent.prototype.setWidth = /**
     * @return {?}
     */
    function () {
        return css(templateObject_4 || (templateObject_4 = tslib_1.__makeTemplateObject(["\n      .mat-menu-content {\n        ", ";\n        padding-top: 0px;\n        padding-bottom: 0px;\n        width:", "px;\n\n      }\n    "], ["\n      .mat-menu-content {\n        ", ";\n        padding-top: 0px;\n        padding-bottom: 0px;\n        width:", "px;\n\n      }\n    "])), this.getStylesForTheme(this.theme), this.width);
    };
    /**
     * @param {?} inputs
     * @return {?}
     */
    DxcDropdownComponent.prototype.setDxcMenuOptionsStyle = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        return css(templateObject_5 || (templateObject_5 = tslib_1.__makeTemplateObject(["\n      border: ", ";\n      border-color: ", ";\n      .mat-menu-content {\n        ", ";\n        padding-top: 0px;\n        padding-bottom: 0px;\n        width: ", ";\n        max-width: ", ";\n      }\n      max-width: none;\n      ", ";\n      min-width: ", ";\n    "], ["\n      border: ", ";\n      border-color: ", ";\n      .mat-menu-content {\n        ", ";\n        padding-top: 0px;\n        padding-bottom: 0px;\n        width: ", ";\n        max-width: ", ";\n      }\n      max-width: none;\n      ", ";\n      min-width: ", ";\n    "])), this.mode === "outlined" ? "2px solid" : "transparent", this.theme === "dark" ? "white" : "black", this.getStylesForTheme(this.theme), this.width, this.width, this.calculateWidth(inputs), this.sizes[inputs.size]);
    };
    /**
     * @param {?} changes
     * @return {?}
     */
    DxcDropdownComponent.prototype.ngOnChanges = /**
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
        if (this.dropdownButton &&
            this.dropdownButton._elementRef &&
            this.dropdownButton._elementRef.nativeElement &&
            this.dropdownButton._elementRef.nativeElement.offsetWidth) {
            this.width = this.dropdownButton._elementRef.nativeElement.offsetWidth;
        }
        this.hasOptionsOnlyIcons();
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
    DxcDropdownComponent.prototype.isMenuOpened = /**
     * @return {?}
     */
    function () {
        this.arrowClass = this.arrowClass === "down" ? "up" : "down";
        this.menuOpened = this.menuOpened === "opened" ? "closed" : "opened";
    };
    /**
     * @param {?} option
     * @return {?}
     */
    DxcDropdownComponent.prototype.selectedOption = /**
     * @param {?} option
     * @return {?}
     */
    function (option) {
        this.selectOption.emit(option.value);
    };
    /**
     * @return {?}
     */
    DxcDropdownComponent.prototype.hasOptionsOnlyIcons = /**
     * @return {?}
     */
    function () {
        if (this.options) {
            this.onlyHasIcons = this.options.every((/**
             * @param {?} option
             * @return {?}
             */
            function (option) { return option.iconSrc && !option.label; }));
        }
    };
    /**
     * @param {?} inputs
     * @return {?}
     */
    DxcDropdownComponent.prototype.calculateWidth = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        if (inputs.size === undefined || inputs.size === null) {
            return css(templateObject_6 || (templateObject_6 = tslib_1.__makeTemplateObject(["\n        width: unset;\n      "], ["\n        width: unset;\n      "])));
        }
        if (inputs.size !== "fitContent") {
            return this.utils.calculateWidth(this.sizes, inputs);
        }
        return css(templateObject_7 || (templateObject_7 = tslib_1.__makeTemplateObject(["\n      width: ", ";\n    "], ["\n      width: ", ";\n    "])), this.sizes[inputs.size]);
    };
    /**
     * @param {?} inputs
     * @return {?}
     */
    DxcDropdownComponent.prototype.getDynamicStyle = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        return css(templateObject_8 || (templateObject_8 = tslib_1.__makeTemplateObject(["\n      ", "\n      display: inline-flex;\n      ", "\n      align-items: center;\n\n      .icon-before {\n        img {\n          width: 20px;\n          height: 20px;\n          margin-right: 10px;\n        }\n      }\n      .icon-after {\n        img {\n          width: 20px;\n          height: 20px;\n          margin-left: 10px;\n        }\n      }\n      opacity: 1;\n      .menu-buttom-label {\n        font-size: 16px;\n        text-overflow: ellipsis;\n        overflow: hidden;\n        text-align: left;\n        letter-spacing: 0.49px;\n        flex-grow: 1;\n        opacity: 1;\n        vertical-align: middle;\n        ", "\n      }\n\n      .dxc-arrow {\n        width: 0;\n        height: 0;\n        border-left: 5px solid transparent;\n        border-right: 5px solid transparent;\n        margin: 0 4px;\n      }\n      .mat-button {\n        border: 2px solid black;\n      }\n      .mat-button-wrapper {\n        display: flex;\n        align-items: center;\n        justify-content: space-between;\n        width: 100%;\n        & > div:first-child {\n          overflow: hidden;\n          text-overflow: ellipsis;\n          align-items: center;\n          display: flex;\n          width: 100%;\n        }\n      }\n      .icon-after span.mat-button-wrapper > div:first-child {\n        display: flex;\n        flex-grow: unset;\n        flex-direction: row-reverse;\n        align-items: center;\n        width: 100%;\n      }\n      .mat-select-arrow-wrapper {\n        display: table-cell;\n        vertical-align: middle;\n      }\n\n      .menu-buttom-label-wrapper {\n        ", "\n        min-height: 46px;\n        padding-left: 13px;\n        padding-right: 13px;\n        border-radius: 2px;\n        display: inline-flex;\n        ", "\n        &.onlyIcon {\n          width: unset !important;\n          padding: 10px 15px;\n        }\n\n        &.menu-opened {\n          border-bottom-left-radius: 0px;\n          border-bottom-right-radius: 0px;\n        }\n\n      }\n      .option.mat-menu-item {\n        background-color: #fabada;\n      }\n    "], ["\n      ", "\n      display: inline-flex;\n      ", "\n      align-items: center;\n\n      .icon-before {\n        img {\n          width: 20px;\n          height: 20px;\n          margin-right: 10px;\n        }\n      }\n      .icon-after {\n        img {\n          width: 20px;\n          height: 20px;\n          margin-left: 10px;\n        }\n      }\n      opacity: 1;\n      .menu-buttom-label {\n        font-size: 16px;\n        text-overflow: ellipsis;\n        overflow: hidden;\n        text-align: left;\n        letter-spacing: 0.49px;\n        flex-grow: 1;\n        opacity: 1;\n        vertical-align: middle;\n        ", "\n      }\n\n      .dxc-arrow {\n        width: 0;\n        height: 0;\n        border-left: 5px solid transparent;\n        border-right: 5px solid transparent;\n        margin: 0 4px;\n      }\n      .mat-button {\n        border: 2px solid black;\n      }\n      .mat-button-wrapper {\n        display: flex;\n        align-items: center;\n        justify-content: space-between;\n        width: 100%;\n        & > div:first-child {\n          overflow: hidden;\n          text-overflow: ellipsis;\n          align-items: center;\n          display: flex;\n          width: 100%;\n        }\n      }\n      .icon-after span.mat-button-wrapper > div:first-child {\n        display: flex;\n        flex-grow: unset;\n        flex-direction: row-reverse;\n        align-items: center;\n        width: 100%;\n      }\n      .mat-select-arrow-wrapper {\n        display: table-cell;\n        vertical-align: middle;\n      }\n\n      .menu-buttom-label-wrapper {\n        ", "\n        min-height: 46px;\n        padding-left: 13px;\n        padding-right: 13px;\n        border-radius: 2px;\n        display: inline-flex;\n        ", "\n        &.onlyIcon {\n          width: unset !important;\n          padding: 10px 15px;\n        }\n\n        &.menu-opened {\n          border-bottom-left-radius: 0px;\n          border-bottom-right-radius: 0px;\n        }\n\n      }\n      .option.mat-menu-item {\n        background-color: #fabada;\n      }\n    "])), this.utils.getMargins(inputs.margin), this.calculateWidth(inputs), this.calculateWidth(inputs), this.calculateWidth(inputs), this.utils.getMargins(inputs.margin));
    };
    DxcDropdownComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-dropdown",
                    changeDetection: ChangeDetectionStrategy.OnPush,
                    template: "<button\r\n#dropdownButton\r\n  mat-button\r\n  (menuClosed)=\"isMenuOpened()\"\r\n  (menuOpened)=\"isMenuOpened()\"\r\n  [matMenuTriggerFor]=\"menu\"\r\n  [disableRipple]=\"true\"\r\n  class=\"menu-buttom-label-wrapper menu-{{ menuOpened }}\"\r\n  [ngClass]=\"{'icon-after': iconPosition === 'after', 'icon-before': iconPosition === 'before',\r\n    'basic': mode === 'basic', 'outlined': mode === 'outlined', \r\n    'onlyIcon': label === '' && !showCaret}\"\r\n>\r\n\r\n  <div>\r\n    <img *ngIf=\"iconSrc\" src=\"{{ iconSrc }}\" />\r\n    <span class=\"menu-buttom-label\" *ngIf=\"label\">{{ label }}</span>\r\n  </div>\r\n\r\n  <div class=\"mat-select-arrow-wrapper\" *ngIf=\"showCaret\">\r\n    <div class=\"dxc-arrow arrow-{{ arrowClass }}\"></div>\r\n  </div>\r\n\r\n</button>\r\n<mat-menu\r\n  #menu=\"matMenu\"\r\n  disableRipple=\"disableRipple\"\r\n  [class] = \"menuOptions\"\r\n  class=\"\r\n    {{ onlyHasIcons ? 'dxc-dropdown-menu only-icons' : 'dxc-dropdown-menu' }} \r\n    {{ isDark ? 'dxc-dark' : '' }}\r\n    {{ mode === 'basic' ? 'basic' : 'outlined' }}\r\n  \"\r\n>\r\n  <button\r\n    *ngFor=\"let option of options; index as i\"\r\n    mat-menu-item\r\n    [ngClass]=\"optionsIconPosition === 'after' ? 'icon-after' : 'icon-before'\"\r\n    (click)=\"selectedOption(option)\"\r\n    class=\"option\"\r\n  >\r\n    <div>\r\n      <img *ngIf=\"option.iconSrc\" src=\"{{ option.iconSrc }}\" />\r\n      <span *ngIf=\"option.label\" class=\"label-span\">{{ option.label }}</span>\r\n    </div>\r\n  </button>\r\n</mat-menu>\r\n",
                    providers: [CssUtils],
                    styles: ["::ng-deep .dxc-dropdown-menu{box-shadow:none;margin-top:-2px;width:230px;overflow-x:hidden;border-radius:0 0 4px 4px!important}::ng-deep .dxc-dropdown-menu::-webkit-scrollbar{width:3px}::ng-deep .dxc-dropdown-menu::-webkit-scrollbar-track{background-color:var(--lightGrey);border-radius:3px}::ng-deep .dxc-dropdown-menu::-webkit-scrollbar-thumb{background-color:var(--darkGrey);border-radius:3px}::ng-deep .dxc-dropdown-menu.basic{margin-top:2px}::ng-deep .dxc-dropdown-menu.only-icons{width:115px}::ng-deep .dxc-dropdown-menu.only-icons .mat-menu-content,::ng-deep .dxc-dropdown-menu.only-icons .mat-menu-item{min-width:111px;width:111px}::ng-deep .dxc-dropdown-menu .icon-before img{width:20px;height:20px;margin-right:10px;vertical-align:middle}::ng-deep .dxc-dropdown-menu .icon-after img{width:20px;height:20px;margin-left:10px;vertical-align:middle}::ng-deep .dxc-dropdown-menu .mat-menu-content{min-width:226px;border-radius:2px;padding:0;padding-top:0!important;padding-bottom:0!important}::ng-deep .dxc-dropdown-menu .mat-menu-item{padding-left:18px;padding-right:13px}::ng-deep .dxc-dropdown-menu .mat-menu-item.icon-after div{display:-webkit-box;display:flex;-webkit-box-flex:unset;flex-grow:unset;width:-webkit-fit-content;width:-moz-fit-content;width:fit-content;-webkit-box-orient:horizontal;-webkit-box-direction:reverse;flex-direction:row-reverse;-webkit-box-align:center;align-items:center}::ng-deep .dxc-dropdown-menu .mat-menu-item span{text-overflow:ellipsis;vertical-align:middle;font-size:16px}::ng-deep .cdk-overlay-pane{max-height:200px}", ":host.dxc-light .menu-buttom-label-wrapper{background:var(--white) 0 0 no-repeat padding-box;border:2px solid var(--black)}:host.dxc-light .menu-buttom-label-wrapper.menu-opened{background:var(--darkWhite)}:host.dxc-light .menu-buttom-label{color:var(--black)}:host.dxc-light .arrow-down{border-top:5px solid var(--black)}:host.dxc-light .arrow-up{border-bottom:5px solid var(--black)}:host.dxc-light button.mat-button.basic{background-color:var(--black);color:var(--white);border:none}:host.dxc-light button.mat-button.basic .menu-buttom-label{color:var(--white)}:host.dxc-light button.mat-button.basic .arrow-down{border-top:5px solid var(--white)}:host.dxc-light button.mat-button.basic .arrow-up{border-bottom:5px solid var(--white)}::ng-deep .dxc-dropdown-menu .mat-menu-content{border:2px solid var(--black)}::ng-deep .dxc-dropdown-menu .mat-menu-item:hover{background:var(--darkWhite)}::ng-deep .dxc-dropdown-menu .mat-menu-item:active{background:var(--lightGrey)}::ng-deep .dxc-dropdown-menu.basic{background-color:var(--black)}::ng-deep .dxc-dropdown-menu.basic .mat-menu-content{border:none}::ng-deep .dxc-dropdown-menu.basic .mat-menu-content .mat-menu-item{color:var(--white)}::ng-deep .dxc-dropdown-menu.basic .mat-menu-content .mat-menu-item:hover{background:var(--darkWhite);color:var(--black)}::ng-deep .dxc-dropdown-menu.basic .mat-menu-content .mat-menu-item:active{background:var(--lightGrey);color:var(--black)}", ":host.dxc-dark .menu-buttom-label-wrapper{color:var(--white);background:var(--black)}:host.dxc-dark .menu-buttom-label-wrapper.menu-opened{background:var(--lightBlack)}:host.dxc-dark .menu-buttom-label{color:var(--white)}:host.dxc-dark .arrow-down{border-top:5px solid var(--white)}:host.dxc-dark .arrow-up{border-bottom:5px solid var(--white)}:host.dxc-dark button.mat-button.basic{background-color:var(--white);color:var(--black);border:none}:host.dxc-dark button.mat-button.basic .menu-buttom-label{color:var(--black)}:host.dxc-dark button.mat-button.basic .arrow-down{border-top:5px solid var(--black)}:host.dxc-dark button.mat-button.basic .arrow-up{border-bottom:5px solid var(--black)}::ng-deep .dxc-dropdown-menu.dxc-dark .mat-menu-content{background:var(--black)}::ng-deep .dxc-dropdown-menu.dxc-dark .mat-menu-content .mat-menu-item:hover{color:var(--black);background:var(--darkWhite)}::ng-deep .dxc-dropdown-menu.dxc-dark .mat-menu-content .mat-menu-item:active{color:var(--white);background:var(--darkGrey)}::ng-deep .dxc-dropdown-menu.dxc-dark.basic{background-color:var(--white)}::ng-deep .dxc-dropdown-menu.dxc-dark.basic .mat-menu-content{background-color:var(--white)}::ng-deep .dxc-dropdown-menu.dxc-dark.basic .mat-menu-content .mat-menu-item{color:var(--black)}"]
                }] }
    ];
    /** @nocollapse */
    DxcDropdownComponent.ctorParameters = function () { return [
        { type: CssUtils }
    ]; };
    DxcDropdownComponent.propDecorators = {
        className: [{ type: HostBinding, args: ["class",] }],
        isLight: [{ type: HostBinding, args: ["class.dxc-light",] }],
        isDark: [{ type: HostBinding, args: ["class.dxc-dark",] }],
        theme: [{ type: Input }],
        options: [{ type: Input }],
        disableRipple: [{ type: Input }],
        name: [{ type: Input }],
        iconPosition: [{ type: Input }],
        optionsIconPosition: [{ type: Input }],
        mode: [{ type: Input }],
        margin: [{ type: Input }],
        size: [{ type: Input }],
        showCaret: [{ type: Input }],
        iconSrc: [{ type: Input }],
        label: [{ type: Input }],
        selectOption: [{ type: Output }],
        dropdownButton: [{ type: ViewChild, args: ["dropdownButton", { static: true },] }]
    };
    return DxcDropdownComponent;
}());
export { DxcDropdownComponent };
if (false) {
    /** @type {?} */
    DxcDropdownComponent.prototype.className;
    /** @type {?} */
    DxcDropdownComponent.prototype.isLight;
    /** @type {?} */
    DxcDropdownComponent.prototype.isDark;
    /** @type {?} */
    DxcDropdownComponent.prototype.theme;
    /** @type {?} */
    DxcDropdownComponent.prototype.options;
    /** @type {?} */
    DxcDropdownComponent.prototype.disableRipple;
    /** @type {?} */
    DxcDropdownComponent.prototype.name;
    /** @type {?} */
    DxcDropdownComponent.prototype.iconPosition;
    /** @type {?} */
    DxcDropdownComponent.prototype.optionsIconPosition;
    /** @type {?} */
    DxcDropdownComponent.prototype.mode;
    /** @type {?} */
    DxcDropdownComponent.prototype.margin;
    /** @type {?} */
    DxcDropdownComponent.prototype.size;
    /** @type {?} */
    DxcDropdownComponent.prototype.showCaret;
    /** @type {?} */
    DxcDropdownComponent.prototype.iconSrc;
    /** @type {?} */
    DxcDropdownComponent.prototype.label;
    /** @type {?} */
    DxcDropdownComponent.prototype.selectOption;
    /** @type {?} */
    DxcDropdownComponent.prototype.dropdownButton;
    /** @type {?} */
    DxcDropdownComponent.prototype.menuOptions;
    /** @type {?} */
    DxcDropdownComponent.prototype.defaultInputs;
    /** @type {?} */
    DxcDropdownComponent.prototype.onlyHasIcons;
    /** @type {?} */
    DxcDropdownComponent.prototype.arrowClass;
    /** @type {?} */
    DxcDropdownComponent.prototype.menuOpened;
    /**
     * @type {?}
     * @private
     */
    DxcDropdownComponent.prototype.width;
    /** @type {?} */
    DxcDropdownComponent.prototype.sizes;
    /**
     * @type {?}
     * @private
     */
    DxcDropdownComponent.prototype.utils;
}
var templateObject_1, templateObject_2, templateObject_3, templateObject_4, templateObject_5, templateObject_6, templateObject_7, templateObject_8;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWRyb3Bkb3duLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL0BkaWFhcy9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtZHJvcGRvd24vZHhjLWRyb3Bkb3duLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUNULEtBQUssRUFDTCxNQUFNLEVBQ04sWUFBWSxFQUNaLFdBQVcsRUFHWCxTQUFTLEVBRVQsdUJBQXVCLEVBQ3hCLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUN2QyxPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sVUFBVSxDQUFDO0FBRXBDO0lBeURFLDhCQUFvQixLQUFlO1FBQWYsVUFBSyxHQUFMLEtBQUssQ0FBVTtRQTVDSCxZQUFPLEdBQVksSUFBSSxDQUFDO1FBQ3pCLFdBQU0sR0FBWSxLQUFLLENBQUM7UUFFdkMsVUFBSyxHQUFXLE9BQU8sQ0FBQztRQUV4QixrQkFBYSxHQUFZLEtBQUssQ0FBQztRQUUvQixpQkFBWSxHQUFXLFFBQVEsQ0FBQztRQUNoQyx3QkFBbUIsR0FBVyxRQUFRLENBQUM7UUFDdkMsU0FBSSxHQUFXLE9BQU8sQ0FBQztRQUl2QixjQUFTLEdBQVksSUFBSSxDQUFDO1FBRzFCLFVBQUssR0FBVyxFQUFFLENBQUM7UUFDbEIsaUJBQVksR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQU0zRSxrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLEtBQUssRUFBRSxPQUFPO1lBQ2QsT0FBTyxFQUFFLElBQUk7WUFDYixhQUFhLEVBQUUsS0FBSztZQUNwQixJQUFJLEVBQUUsSUFBSTtZQUNWLFlBQVksRUFBRSxRQUFRO1lBQ3RCLG1CQUFtQixFQUFFLFFBQVE7WUFDN0IsSUFBSSxFQUFFLE9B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QkFDVCxRQUFRLEVBQUUsY0FBYztvQkFDeEIsZUFBZSxFQUFFLHVCQUF1QixDQUFDLE1BQU07b0JBQy9DLHdoREFBNEM7b0JBTTVDLFNBQVMsRUFBRSxDQUFDLFFBQVEsQ0FBQzs7aUJBQ3RCOzs7O2dCQVpRLFFBQVE7Ozs0QkFjZCxXQUFXLFNBQUMsT0FBTzswQkFDbkIsV0FBVyxTQUFDLGlCQUFpQjt5QkFDN0IsV0FBVyxTQUFDLGdCQUFnQjt3QkFFNUIsS0FBSzswQkFDTCxLQUFLO2dDQUNMLEtBQUs7dUJBQ0wsS0FBSzsrQkFDTCxLQUFLO3NDQUNMLEtBQUs7dUJBQ0wsS0FBSzt5QkFDTCxLQUFLO3VCQUNMLEtBQUs7NEJBRUwsS0FBSzswQkFFTCxLQUFLO3dCQUNMLEtBQUs7K0JBQ0wsTUFBTTtpQ0FFTixTQUFTLFNBQUMsZ0JBQWdCLEVBQUUsRUFBRSxNQUFNLEVBQUUsSUFBSSxFQUFFOztJQTZVL0MsMkJBQUM7Q0FBQSxBQTdXRCxJQTZXQztTQWxXWSxvQkFBb0I7OztJQUMvQix5Q0FBZ0M7O0lBQ2hDLHVDQUF3RDs7SUFDeEQsc0NBQXVEOztJQUV2RCxxQ0FBd0M7O0lBQ3hDLHVDQUE0RTs7SUFDNUUsNkNBQStDOztJQUMvQyxvQ0FBNkI7O0lBQzdCLDRDQUFnRDs7SUFDaEQsbURBQXVEOztJQUN2RCxvQ0FBdUM7O0lBQ3ZDLHNDQUE0Qjs7SUFDNUIsb0NBQTBCOztJQUUxQix5Q0FBMEM7O0lBRTFDLHVDQUFnQzs7SUFDaEMscUNBQW1DOztJQUNuQyw0Q0FBMkU7O0lBRTNFLDhDQUE4RDs7SUFFOUQsMkNBQW9COztJQUVwQiw2Q0FjRzs7SUFFSCw0Q0FBNkI7O0lBQzdCLDBDQUFtQzs7SUFDbkMsMENBQXFDOzs7OztJQUVyQyxxQ0FBMkI7O0lBaUwzQixxQ0FNRTs7Ozs7SUF0TFUscUNBQXVCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgSW5wdXQsXHJcbiAgT3V0cHV0LFxyXG4gIEV2ZW50RW1pdHRlcixcclxuICBIb3N0QmluZGluZyxcclxuICBPbkNoYW5nZXMsXHJcbiAgU2ltcGxlQ2hhbmdlcyxcclxuICBWaWV3Q2hpbGQsXHJcbiAgQWZ0ZXJWaWV3Q2hlY2tlZCxcclxuICBDaGFuZ2VEZXRlY3Rpb25TdHJhdGVneVxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gXCJyeGpzXCI7XHJcbmltcG9ydCB7IENzc1V0aWxzIH0gZnJvbSBcIi4uL3V0aWxzXCI7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtZHJvcGRvd25cIixcclxuICBjaGFuZ2VEZXRlY3Rpb246IENoYW5nZURldGVjdGlvblN0cmF0ZWd5Lk9uUHVzaCxcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy1kcm9wZG93bi5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW1xyXG4gICAgXCIuL2R4Yy1kcm9wZG93bi5jb21wb25lbnQuc2Nzc1wiLFxyXG4gICAgXCIuL2R4Yy1saWdodC1kcm9wZG93bi5zY3NzXCIsXHJcbiAgICBcIi4vZHhjLWRhcmstZHJvcGRvd24uc2Nzc1wiXHJcbiAgXSxcclxuICBwcm92aWRlcnM6IFtDc3NVdGlsc11cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y0Ryb3Bkb3duQ29tcG9uZW50IGltcGxlbWVudHMgT25DaGFuZ2VzLCBBZnRlclZpZXdDaGVja2VkIHtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzc1wiKSBjbGFzc05hbWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuZHhjLWxpZ2h0XCIpIGlzTGlnaHQ6IGJvb2xlYW4gPSB0cnVlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmR4Yy1kYXJrXCIpIGlzRGFyazogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICBASW5wdXQoKSBwdWJsaWMgdGhlbWU6IHN0cmluZyA9IFwibGlnaHRcIjtcclxuICBASW5wdXQoKSBwdWJsaWMgb3B0aW9uczogeyBsYWJlbD86IHN0cmluZzsgdmFsdWU6IGFueTsgaWNvblNyYz86IHN0cmluZyB9W107XHJcbiAgQElucHV0KCkgcHVibGljIGRpc2FibGVSaXBwbGU6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBASW5wdXQoKSBwdWJsaWMgbmFtZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBpY29uUG9zaXRpb246IHN0cmluZyA9IFwiYmVmb3JlXCI7XHJcbiAgQElucHV0KCkgcHVibGljIG9wdGlvbnNJY29uUG9zaXRpb246IHN0cmluZyA9IFwiYmVmb3JlXCI7XHJcbiAgQElucHV0KCkgcHVibGljIG1vZGU6IHN0cmluZyA9IFwiYmFzaWNcIjtcclxuICBASW5wdXQoKSBwdWJsaWMgbWFyZ2luOiBhbnk7XHJcbiAgQElucHV0KCkgcHVibGljIHNpemU6IGFueTtcclxuXHJcbiAgQElucHV0KCkgcHVibGljIHNob3dDYXJldDogYm9vbGVhbiA9IHRydWU7XHJcblxyXG4gIEBJbnB1dCgpIHB1YmxpYyBpY29uU3JjOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIGxhYmVsOiBzdHJpbmcgPSBcIlwiO1xyXG4gIEBPdXRwdXQoKSBwdWJsaWMgc2VsZWN0T3B0aW9uOiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICBAVmlld0NoaWxkKFwiZHJvcGRvd25CdXR0b25cIiwgeyBzdGF0aWM6IHRydWUgfSkgZHJvcGRvd25CdXR0b247XHJcblxyXG4gIG1lbnVPcHRpb25zOiBzdHJpbmc7XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgdGhlbWU6IFwibGlnaHRcIixcclxuICAgIG9wdGlvbnM6IG51bGwsXHJcbiAgICBkaXNhYmxlUmlwcGxlOiBmYWxzZSxcclxuICAgIG5hbWU6IG51bGwsXHJcbiAgICBpY29uUG9zaXRpb246IFwiYmVmb3JlXCIsXHJcbiAgICBvcHRpb25zSWNvblBvc2l0aW9uOiBcImJlZm9yZVwiLFxyXG4gICAgbW9kZTogXCJiYXNpY1wiLFxyXG4gICAgc2hvd0NhcmV0OiB0cnVlLFxyXG4gICAgaWNvblNyYzogbnVsbCxcclxuICAgIGxhYmVsOiBudWxsLFxyXG4gICAgbWFyZ2luOiBudWxsLFxyXG4gICAgcGFkZGluZzogbnVsbCxcclxuICAgIHNpemU6IFwiZml0Q29udGVudFwiXHJcbiAgfSk7XHJcblxyXG4gIHB1YmxpYyBvbmx5SGFzSWNvbnM6IGJvb2xlYW47XHJcbiAgcHVibGljIGFycm93Q2xhc3M6IHN0cmluZyA9IFwiZG93blwiO1xyXG4gIHB1YmxpYyBtZW51T3BlbmVkOiBzdHJpbmcgPSBcImNsb3NlZFwiO1xyXG5cclxuICBwcml2YXRlIHdpZHRoOiBzdHJpbmcgPSBcIlwiO1xyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzKSB7fVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgICBpZiAodGhpcy50aGVtZSA9PT0gXCJkYXJrXCIpIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gZmFsc2U7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gdHJ1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IHRydWU7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgfVxyXG4gIG5nQWZ0ZXJWaWV3Q2hlY2tlZCgpIHtcclxuICAgIGlmIChcclxuICAgICAgdGhpcy5kcm9wZG93bkJ1dHRvbiAmJlxyXG4gICAgICB0aGlzLmRyb3Bkb3duQnV0dG9uLl9lbGVtZW50UmVmICYmXHJcbiAgICAgIHRoaXMuZHJvcGRvd25CdXR0b24uX2VsZW1lbnRSZWYubmF0aXZlRWxlbWVudCAmJlxyXG4gICAgICB0aGlzLmRyb3Bkb3duQnV0dG9uLl9lbGVtZW50UmVmLm5hdGl2ZUVsZW1lbnQub2Zmc2V0V2lkdGhcclxuICAgICkge1xyXG4gICAgICB0aGlzLndpZHRoID0gdGhpcy5kcm9wZG93bkJ1dHRvbi5fZWxlbWVudFJlZi5uYXRpdmVFbGVtZW50Lm9mZnNldFdpZHRoO1xyXG5cclxuICAgICAgdGhpcy5tZW51T3B0aW9ucyA9IGAke3RoaXMuc2V0RHhjTWVudU9wdGlvbnNTdHlsZShcclxuICAgICAgICB0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKVxyXG4gICAgICApfWA7XHJcbiAgICAgIHRoaXMubWVudU9wdGlvbnMgPSBgJHt0aGlzLnNldFdpZHRoKCl9YDtcclxuICAgIH1cclxuICB9XHJcbiAgZ2V0U3R5bGVzRm9yVGhlbWUodGhlbWUpIHtcclxuICAgIGlmICh0aGVtZSA9PT0gXCJsaWdodFwiKSB7XHJcbiAgICAgIHJldHVybiB0aGlzLmdldFN0eWxlc0ZvckxpZ2h0VGhlbWUoKTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHJldHVybiB0aGlzLmdldFN0eWxlc0ZvckRhcmtUaGVtZSgpO1xyXG4gICAgfVxyXG4gIH1cclxuICBnZXRCYWNrZ3JvdW5kQ29sb3JCYXNlT25Nb2RlQW5kVGhlbWUodGhlbWUsIG1vZGUpIHtcclxuICAgIGxldCBiYWNrZ3JvdW5kQ29sb3IgPSBcIlwiO1xyXG4gICAgbGV0IGJvcmRlckNvbG9yID0gXCJcIjtcclxuICAgIGxldCBjb2xvciA9IFwiXCI7XHJcbiAgICBpZiAodGhlbWUgPT09IFwibGlnaHRcIiAmJiBtb2RlID09PSBcIm91dGxpbmVkXCIpIHtcclxuICAgICAgYmFja2dyb3VuZENvbG9yID0gXCJ2YXIoLS13aGl0ZSlcIjtcclxuICAgICAgYm9yZGVyQ29sb3IgPSBcInZhcigtLWJsYWNrKVwiO1xyXG4gICAgICBjb2xvciA9IFwidmFyKC0tYmxhY2spXCI7XHJcbiAgICB9IGVsc2UgaWYgKHRoZW1lID09PSBcImxpZ2h0XCIgJiYgbW9kZSA9PT0gXCJiYXNpY1wiKSB7XHJcbiAgICAgIGJhY2tncm91bmRDb2xvciA9IFwidmFyKC0tYmxhY2spXCI7XHJcbiAgICAgIGJvcmRlckNvbG9yID0gXCJ2YXIoLS13aGl0ZSlcIjtcclxuICAgICAgY29sb3IgPSBcInZhcigtLXdoaXRlKVwiO1xyXG4gICAgfSBlbHNlIGlmICh0aGVtZSA9PT0gXCJkYXJrXCIgJiYgbW9kZSA9PT0gXCJvdXRsaW5lZFwiKSB7XHJcbiAgICAgIGJhY2tncm91bmRDb2xvciA9IFwidmFyKC0tYmxhY2spXCI7XHJcbiAgICAgIGJvcmRlckNvbG9yID0gXCJ2YXIoLS13aGl0ZSlcIjtcclxuICAgICAgY29sb3IgPSBcInZhcigtLXdoaXRlKVwiO1xyXG4gICAgfSBlbHNlIGlmICh0aGVtZSA9PT0gXCJkYXJrXCIgJiYgbW9kZSA9PT0gXCJiYXNpY1wiKSB7XHJcbiAgICAgIGJhY2tncm91bmRDb2xvciA9IFwidmFyKC0td2hpdGUpXCI7XHJcbiAgICAgIGJvcmRlckNvbG9yID0gXCJ2YXIoLS13aGl0ZSlcIjtcclxuICAgICAgY29sb3IgPSBcInZhcigtLWJsYWNrKVwiO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgYmFja2dyb3VuZENvbG9yID0gXCJ2YXIoLS13aGl0ZSlcIjtcclxuICAgICAgYm9yZGVyQ29sb3IgPSBcInZhcigtLWJsYWNrKVwiO1xyXG4gICAgICBjb2xvciA9IFwidmFyKC0tYmxhY2spXCI7XHJcbiAgICB9XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBiYWNrZ3JvdW5kLWNvbG9yOiAke2JhY2tncm91bmRDb2xvcn07XHJcbiAgICAgIGJvcmRlci1jb2xvcjogJHtib3JkZXJDb2xvcn07XHJcbiAgICAgIG1hcmdpbi10b3A6ICR7bW9kZSA9PT0gXCJvdXRsaW5lZFwiID8gXCItMnB4XCIgOiBcIjJweFwifTtcclxuICAgICAgLm1hdC1tZW51LWl0ZW0ge1xyXG4gICAgICAgIGNvbG9yOiAke2NvbG9yfTtcclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcbiAgZ2V0U3R5bGVzRm9yRGFya1RoZW1lKCkge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgJHt0aGlzLmdldEJhY2tncm91bmRDb2xvckJhc2VPbk1vZGVBbmRUaGVtZShcImRhcmtcIiwgdGhpcy5tb2RlKX1cclxuXHJcbiAgICAgIC5tYXQtbWVudS1pdGVtIHtcclxuICAgICAgICAmOmhvdmVyIHtcclxuICAgICAgICAgIGNvbG9yOiBibGFjaztcclxuICAgICAgICAgIGJhY2tncm91bmQ6IHZhcigtLWRhcmtXaGl0ZSk7XHJcbiAgICAgICAgfVxyXG4gICAgICAgICY6YWN0aXZlIHtcclxuICAgICAgICAgIGNvbG9yOiB3aGl0ZTtcclxuICAgICAgICAgIGJhY2tncm91bmQ6IHZhcigtLWRhcmtHcmV5KTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBnZXRTdHlsZXNGb3JMaWdodFRoZW1lKCkge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tYmxhY2spO1xyXG4gICAgICBib3JkZXItYm90dG9tLWxlZnQtcmFkaXVzOiAycHg7XHJcbiAgICAgIGJvcmRlci1ib3R0b20tcmlnaHQtcmFkaXVzOiAycHg7XHJcbiAgICAgIGJvcmRlci10b3AtbGVmdC1yYWRpdXM6IDBweDtcclxuICAgICAgYm9yZGVyLXRvcC1yaWdodC1yYWRpdXM6IDBweDtcclxuICAgICAgbWF4LXdpZHRoOiAke3RoaXMud2lkdGh9cHg7XHJcbiAgICAgIGJvcmRlcjogJHt0aGlzLm1vZGUgPT09ICdvdXRsaW5lZCc/ICcycHggc29saWQnOiAnbm9uZSd9O1xyXG4gICAgICAke3RoaXMuZ2V0QmFja2dyb3VuZENvbG9yQmFzZU9uTW9kZUFuZFRoZW1lKFwibGlnaHRcIiwgdGhpcy5tb2RlKX1cclxuICAgICAgLm1hdC1tZW51LWl0ZW0ge1xyXG4gICAgICAgICY6aG92ZXIge1xyXG4gICAgICAgICAgYmFja2dyb3VuZDogdmFyKC0tZGFya1doaXRlKTtcclxuICAgICAgICAgIGNvbG9yOiB2YXIoLS1ibGFjayk7XHJcbiAgICAgICAgfVxyXG4gICAgICAgICY6YWN0aXZlIHtcclxuICAgICAgICAgIGJhY2tncm91bmQ6IHZhcigtLWxpZ2h0R3JleSk7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgICYuYmFzaWMge1xyXG4gICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLWJsYWNrKTtcclxuICAgICAgICAubWF0LW1lbnUtY29udGVudCB7XHJcbiAgICAgICAgICAubWF0LW1lbnUtaXRlbSB7XHJcbiAgICAgICAgICAgIGNvbG9yOiB2YXIoLS13aGl0ZSk7XHJcbiAgICAgICAgICAgICY6aG92ZXIge1xyXG4gICAgICAgICAgICAgIGJhY2tncm91bmQ6IHZhcigtLWRhcmtXaGl0ZSk7XHJcbiAgICAgICAgICAgICAgY29sb3I6IHZhcigtLWJsYWNrKTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICAmOmFjdGl2ZSB7XHJcbiAgICAgICAgICAgICAgYmFja2dyb3VuZDogdmFyKC0tbGlnaHRHcmV5KTtcclxuICAgICAgICAgICAgICBjb2xvcjogdmFyKC0tYmxhY2spO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxuICBzZXRXaWR0aCgpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIC5tYXQtbWVudS1jb250ZW50IHtcclxuICAgICAgICAke3RoaXMuZ2V0U3R5bGVzRm9yVGhlbWUodGhpcy50aGVtZSl9O1xyXG4gICAgICAgIHBhZGRpbmctdG9wOiAwcHg7XHJcbiAgICAgICAgcGFkZGluZy1ib3R0b206IDBweDtcclxuICAgICAgICB3aWR0aDoke3RoaXMud2lkdGh9cHg7XHJcblxyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxuICBzZXREeGNNZW51T3B0aW9uc1N0eWxlKGlucHV0czogYW55KSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBib3JkZXI6ICR7dGhpcy5tb2RlID09PSBcIm91dGxpbmVkXCIgPyBcIjJweCBzb2xpZFwiIDogXCJ0cmFuc3BhcmVudFwifTtcclxuICAgICAgYm9yZGVyLWNvbG9yOiAke3RoaXMudGhlbWUgPT09IFwiZGFya1wiID8gXCJ3aGl0ZVwiIDogXCJibGFja1wifTtcclxuICAgICAgLm1hdC1tZW51LWNvbnRlbnQge1xyXG4gICAgICAgICR7dGhpcy5nZXRTdHlsZXNGb3JUaGVtZSh0aGlzLnRoZW1lKX07XHJcbiAgICAgICAgcGFkZGluZy10b3A6IDBweDtcclxuICAgICAgICBwYWRkaW5nLWJvdHRvbTogMHB4O1xyXG4gICAgICAgIHdpZHRoOiAke3RoaXMud2lkdGh9O1xyXG4gICAgICAgIG1heC13aWR0aDogJHt0aGlzLndpZHRofTtcclxuICAgICAgfVxyXG4gICAgICBtYXgtd2lkdGg6IG5vbmU7XHJcbiAgICAgICR7dGhpcy5jYWxjdWxhdGVXaWR0aChpbnB1dHMpfTtcclxuICAgICAgbWluLXdpZHRoOiAke3RoaXMuc2l6ZXNbaW5wdXRzLnNpemVdfTtcclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgaWYgKHRoaXMudGhlbWUgPT09IFwiZGFya1wiKSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IGZhbHNlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IHRydWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSB0cnVlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IGZhbHNlO1xyXG4gICAgfVxyXG4gICAgaWYgKFxyXG4gICAgICB0aGlzLmRyb3Bkb3duQnV0dG9uICYmXHJcbiAgICAgIHRoaXMuZHJvcGRvd25CdXR0b24uX2VsZW1lbnRSZWYgJiZcclxuICAgICAgdGhpcy5kcm9wZG93bkJ1dHRvbi5fZWxlbWVudFJlZi5uYXRpdmVFbGVtZW50ICYmXHJcbiAgICAgIHRoaXMuZHJvcGRvd25CdXR0b24uX2VsZW1lbnRSZWYubmF0aXZlRWxlbWVudC5vZmZzZXRXaWR0aFxyXG4gICAgKSB7XHJcbiAgICAgIHRoaXMud2lkdGggPSB0aGlzLmRyb3Bkb3duQnV0dG9uLl9lbGVtZW50UmVmLm5hdGl2ZUVsZW1lbnQub2Zmc2V0V2lkdGg7XHJcbiAgICB9XHJcblxyXG4gICAgdGhpcy5oYXNPcHRpb25zT25seUljb25zKCk7XHJcbiAgICBjb25zdCBpbnB1dHMgPSBPYmplY3Qua2V5cyhjaGFuZ2VzKS5yZWR1Y2UoKHJlc3VsdCwgaXRlbSkgPT4ge1xyXG4gICAgICByZXN1bHRbaXRlbV0gPSBjaGFuZ2VzW2l0ZW1dLmN1cnJlbnRWYWx1ZTtcclxuICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgIH0sIHt9KTtcclxuICAgIHRoaXMuZGVmYXVsdElucHV0cy5uZXh0KHsgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIC4uLmlucHV0cyB9KTtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuICBzaXplcyA9IHtcclxuICAgIHNtYWxsOiBcIjYwcHhcIixcclxuICAgIG1lZGl1bTogXCIyNDBweFwiLFxyXG4gICAgbGFyZ2U6IFwiNDgwcHhcIixcclxuICAgIGZpbGxQYXJlbnQ6IFwiMTAwJVwiLFxyXG4gICAgZml0Q29udGVudDogXCJ1bnNldFwiXHJcbiAgfTtcclxuXHJcbiAgcHVibGljIGlzTWVudU9wZW5lZCgpIHtcclxuICAgIHRoaXMuYXJyb3dDbGFzcyA9IHRoaXMuYXJyb3dDbGFzcyA9PT0gXCJkb3duXCIgPyBcInVwXCIgOiBcImRvd25cIjtcclxuICAgIHRoaXMubWVudU9wZW5lZCA9IHRoaXMubWVudU9wZW5lZCA9PT0gXCJvcGVuZWRcIiA/IFwiY2xvc2VkXCIgOiBcIm9wZW5lZFwiO1xyXG4gIH1cclxuICBwdWJsaWMgc2VsZWN0ZWRPcHRpb24ob3B0aW9uOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMuc2VsZWN0T3B0aW9uLmVtaXQob3B0aW9uLnZhbHVlKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBoYXNPcHRpb25zT25seUljb25zKCkge1xyXG4gICAgaWYgKHRoaXMub3B0aW9ucykge1xyXG4gICAgICB0aGlzLm9ubHlIYXNJY29ucyA9IHRoaXMub3B0aW9ucy5ldmVyeShcclxuICAgICAgICBvcHRpb24gPT4gb3B0aW9uLmljb25TcmMgJiYgIW9wdGlvbi5sYWJlbFxyXG4gICAgICApO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgY2FsY3VsYXRlV2lkdGgoaW5wdXRzKSB7XHJcbiAgICBpZiAoaW5wdXRzLnNpemUgPT09IHVuZGVmaW5lZCB8fCBpbnB1dHMuc2l6ZSA9PT0gbnVsbCkge1xyXG4gICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgIHdpZHRoOiB1bnNldDtcclxuICAgICAgYDtcclxuICAgIH1cclxuXHJcbiAgICBpZiAoaW5wdXRzLnNpemUgIT09IFwiZml0Q29udGVudFwiKSB7XHJcbiAgICAgIHJldHVybiB0aGlzLnV0aWxzLmNhbGN1bGF0ZVdpZHRoKHRoaXMuc2l6ZXMsIGlucHV0cyk7XHJcbiAgICB9XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICB3aWR0aDogJHt0aGlzLnNpemVzW2lucHV0cy5zaXplXX07XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgZ2V0RHluYW1pY1N0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgJHt0aGlzLnV0aWxzLmdldE1hcmdpbnMoaW5wdXRzLm1hcmdpbil9XHJcbiAgICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG4gICAgICAke3RoaXMuY2FsY3VsYXRlV2lkdGgoaW5wdXRzKX1cclxuICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuXHJcbiAgICAgIC5pY29uLWJlZm9yZSB7XHJcbiAgICAgICAgaW1nIHtcclxuICAgICAgICAgIHdpZHRoOiAyMHB4O1xyXG4gICAgICAgICAgaGVpZ2h0OiAyMHB4O1xyXG4gICAgICAgICAgbWFyZ2luLXJpZ2h0OiAxMHB4O1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICAuaWNvbi1hZnRlciB7XHJcbiAgICAgICAgaW1nIHtcclxuICAgICAgICAgIHdpZHRoOiAyMHB4O1xyXG4gICAgICAgICAgaGVpZ2h0OiAyMHB4O1xyXG4gICAgICAgICAgbWFyZ2luLWxlZnQ6IDEwcHg7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIG9wYWNpdHk6IDE7XHJcbiAgICAgIC5tZW51LWJ1dHRvbS1sYWJlbCB7XHJcbiAgICAgICAgZm9udC1zaXplOiAxNnB4O1xyXG4gICAgICAgIHRleHQtb3ZlcmZsb3c6IGVsbGlwc2lzO1xyXG4gICAgICAgIG92ZXJmbG93OiBoaWRkZW47XHJcbiAgICAgICAgdGV4dC1hbGlnbjogbGVmdDtcclxuICAgICAgICBsZXR0ZXItc3BhY2luZzogMC40OXB4O1xyXG4gICAgICAgIGZsZXgtZ3JvdzogMTtcclxuICAgICAgICBvcGFjaXR5OiAxO1xyXG4gICAgICAgIHZlcnRpY2FsLWFsaWduOiBtaWRkbGU7XHJcbiAgICAgICAgJHt0aGlzLmNhbGN1bGF0ZVdpZHRoKGlucHV0cyl9XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIC5keGMtYXJyb3cge1xyXG4gICAgICAgIHdpZHRoOiAwO1xyXG4gICAgICAgIGhlaWdodDogMDtcclxuICAgICAgICBib3JkZXItbGVmdDogNXB4IHNvbGlkIHRyYW5zcGFyZW50O1xyXG4gICAgICAgIGJvcmRlci1yaWdodDogNXB4IHNvbGlkIHRyYW5zcGFyZW50O1xyXG4gICAgICAgIG1hcmdpbjogMCA0cHg7XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1idXR0b24ge1xyXG4gICAgICAgIGJvcmRlcjogMnB4IHNvbGlkIGJsYWNrO1xyXG4gICAgICB9XHJcbiAgICAgIC5tYXQtYnV0dG9uLXdyYXBwZXIge1xyXG4gICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgICBqdXN0aWZ5LWNvbnRlbnQ6IHNwYWNlLWJldHdlZW47XHJcbiAgICAgICAgd2lkdGg6IDEwMCU7XHJcbiAgICAgICAgJiA+IGRpdjpmaXJzdC1jaGlsZCB7XHJcbiAgICAgICAgICBvdmVyZmxvdzogaGlkZGVuO1xyXG4gICAgICAgICAgdGV4dC1vdmVyZmxvdzogZWxsaXBzaXM7XHJcbiAgICAgICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG4gICAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICAgIHdpZHRoOiAxMDAlO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICAuaWNvbi1hZnRlciBzcGFuLm1hdC1idXR0b24td3JhcHBlciA+IGRpdjpmaXJzdC1jaGlsZCB7XHJcbiAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICBmbGV4LWdyb3c6IHVuc2V0O1xyXG4gICAgICAgIGZsZXgtZGlyZWN0aW9uOiByb3ctcmV2ZXJzZTtcclxuICAgICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG4gICAgICAgIHdpZHRoOiAxMDAlO1xyXG4gICAgICB9XHJcbiAgICAgIC5tYXQtc2VsZWN0LWFycm93LXdyYXBwZXIge1xyXG4gICAgICAgIGRpc3BsYXk6IHRhYmxlLWNlbGw7XHJcbiAgICAgICAgdmVydGljYWwtYWxpZ246IG1pZGRsZTtcclxuICAgICAgfVxyXG5cclxuICAgICAgLm1lbnUtYnV0dG9tLWxhYmVsLXdyYXBwZXIge1xyXG4gICAgICAgICR7dGhpcy5jYWxjdWxhdGVXaWR0aChpbnB1dHMpfVxyXG4gICAgICAgIG1pbi1oZWlnaHQ6IDQ2cHg7XHJcbiAgICAgICAgcGFkZGluZy1sZWZ0OiAxM3B4O1xyXG4gICAgICAgIHBhZGRpbmctcmlnaHQ6IDEzcHg7XHJcbiAgICAgICAgYm9yZGVyLXJhZGl1czogMnB4O1xyXG4gICAgICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG4gICAgICAgICR7dGhpcy51dGlscy5nZXRNYXJnaW5zKGlucHV0cy5tYXJnaW4pfVxyXG4gICAgICAgICYub25seUljb24ge1xyXG4gICAgICAgICAgd2lkdGg6IHVuc2V0ICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgICBwYWRkaW5nOiAxMHB4IDE1cHg7XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICAmLm1lbnUtb3BlbmVkIHtcclxuICAgICAgICAgIGJvcmRlci1ib3R0b20tbGVmdC1yYWRpdXM6IDBweDtcclxuICAgICAgICAgIGJvcmRlci1ib3R0b20tcmlnaHQtcmFkaXVzOiAwcHg7XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgfVxyXG4gICAgICAub3B0aW9uLm1hdC1tZW51LWl0ZW0ge1xyXG4gICAgICAgIGJhY2tncm91bmQtY29sb3I6ICNmYWJhZGE7XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG59XHJcbiJdfQ==