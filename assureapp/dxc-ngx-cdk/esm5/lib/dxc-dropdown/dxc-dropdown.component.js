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
        this.onSelectOption = new EventEmitter();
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
            backgroundColor = "var(--white, white)";
            borderColor = "var(--black, black)";
            color = "var(--black, black)";
        }
        else if (theme === "light" && mode === "basic") {
            backgroundColor = "var(--black, black)";
            borderColor = "var(--white, white)";
            color = "var(--white, white)";
        }
        else if (theme === "dark" && mode === "outlined") {
            backgroundColor = "var(--black, black)";
            borderColor = "var(--white, white)";
            color = "var(--white, white)";
        }
        else if (theme === "dark" && mode === "basic") {
            backgroundColor = "var(--white, white)";
            borderColor = "var(--white, white)";
            color = "var(--black, black)";
        }
        else {
            backgroundColor = "var(--white, white)";
            borderColor = "var(--black, black)";
            color = "var(--black, black)";
        }
        return css(templateObject_1 || (templateObject_1 = tslib_1.__makeTemplateObject(["\n      margin-top: ", ";\n      .mat-menu-item {\n        color: ", ";\n        background-color: ", ";\n        border-color: ", ";\n      }\n    "], ["\n      margin-top: ", ";\n      .mat-menu-item {\n        color: ", ";\n        background-color: ", ";\n        border-color: ", ";\n      }\n    "])), mode === "outlined" ? "-2px" : "2px", color, backgroundColor, borderColor);
    };
    /**
     * @return {?}
     */
    DxcDropdownComponent.prototype.getStylesForDarkTheme = /**
     * @return {?}
     */
    function () {
        return css(templateObject_2 || (templateObject_2 = tslib_1.__makeTemplateObject(["\n      ", "\n\n      .mat-menu-item {\n        &:hover {\n          color: black;\n          background: var(--darkWhite, #EEEEEE);\n        }\n        &:active {\n          color: white;\n          background: var(--darkGrey, #666666);\n        }\n      }\n    "], ["\n      ", "\n\n      .mat-menu-item {\n        &:hover {\n          color: black;\n          background: var(--darkWhite, #EEEEEE);\n        }\n        &:active {\n          color: white;\n          background: var(--darkGrey, #666666);\n        }\n      }\n    "])), this.getBackgroundColorBaseOnModeAndTheme("dark", this.mode));
    };
    /**
     * @return {?}
     */
    DxcDropdownComponent.prototype.getStylesForLightTheme = /**
     * @return {?}
     */
    function () {
        return css(templateObject_3 || (templateObject_3 = tslib_1.__makeTemplateObject(["\n      border-bottom-left-radius: 2px;\n      border-bottom-right-radius: 2px;\n      border-top-left-radius: 0px;\n      border-top-right-radius: 0px;\n      max-width: ", "px;\n      border: ", ";\n      ", "\n      .mat-menu-item {\n        &:hover {\n          background: var(--darkWhite, #EEEEEE);\n          color: var(--black, black);\n        }\n        &:active {\n          background: var(--lightGrey, #D9D9D9);\n        }\n      }\n      &.basic {\n        background-color: var(--black, black);\n        .mat-menu-content {\n          .mat-menu-item {\n            color: var(--white, white);\n            &:hover {\n              background: var(--darkWhite, #EEEEEE);\n              color: var(--black, black);\n            }\n            &:active {\n              background: var(--lightGrey, #D9D9D9);\n              color: var(--black, black);\n            }\n          }\n        }\n      }\n    "], ["\n      border-bottom-left-radius: 2px;\n      border-bottom-right-radius: 2px;\n      border-top-left-radius: 0px;\n      border-top-right-radius: 0px;\n      max-width: ", "px;\n      border: ", ";\n      ", "\n      .mat-menu-item {\n        &:hover {\n          background: var(--darkWhite, #EEEEEE);\n          color: var(--black, black);\n        }\n        &:active {\n          background: var(--lightGrey, #D9D9D9);\n        }\n      }\n      &.basic {\n        background-color: var(--black, black);\n        .mat-menu-content {\n          .mat-menu-item {\n            color: var(--white, white);\n            &:hover {\n              background: var(--darkWhite, #EEEEEE);\n              color: var(--black, black);\n            }\n            &:active {\n              background: var(--lightGrey, #D9D9D9);\n              color: var(--black, black);\n            }\n          }\n        }\n      }\n    "])), this.width, this.mode === 'outlined' ? '2px solid' : 'none', this.getBackgroundColorBaseOnModeAndTheme("light", this.mode));
    };
    /**
     * @return {?}
     */
    DxcDropdownComponent.prototype.setWidth = /**
     * @return {?}
     */
    function () {
        return css(templateObject_4 || (templateObject_4 = tslib_1.__makeTemplateObject(["\n      .mat-menu-content {\n        ", ";\n        padding-top: 0px !important;\n        padding-bottom: 0px !important;\n        width:", "px;\n\n      }\n    "], ["\n      .mat-menu-content {\n        ", ";\n        padding-top: 0px !important;\n        padding-bottom: 0px !important;\n        width:", "px;\n\n      }\n    "])), this.getStylesForTheme(this.theme), this.width);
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
        return css(templateObject_5 || (templateObject_5 = tslib_1.__makeTemplateObject(["\n      border: ", ";\n      border-color: ", ";\n      .mat-menu-content {\n        ", ";\n        padding-top: 0px !important;\n        padding-bottom: 0px !important;\n        width: ", ";\n        max-width: ", ";\n      }\n      max-width: none;\n      ", ";\n      min-width: ", ";\n    "], ["\n      border: ", ";\n      border-color: ", ";\n      .mat-menu-content {\n        ", ";\n        padding-top: 0px !important;\n        padding-bottom: 0px !important;\n        width: ", ";\n        max-width: ", ";\n      }\n      max-width: none;\n      ", ";\n      min-width: ", ";\n    "])), this.mode === "outlined" ? "2px solid" : "transparent", this.theme === "dark" ? "white" : "black", this.getStylesForTheme(this.theme), this.width, this.width, this.calculateWidth(inputs), this.sizes[inputs.size]);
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
        this.onSelectOption.emit(option.value);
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
        return css(templateObject_8 || (templateObject_8 = tslib_1.__makeTemplateObject(["\n      ", "\n      display: inline-flex;\n      ", "\n      align-items: center;\n\n      .icon-before {\n        img {\n          width: 20px;\n          height: 20px;\n          margin-right: 10px;\n        }\n      }\n      .icon-after {\n        img {\n          width: 20px;\n          height: 20px;\n          margin-left: 10px;\n        }\n      }\n      opacity: 1;\n      .menu-buttom-label {\n        font-size: 16px;\n        text-overflow: ellipsis;\n        overflow: hidden;\n        text-align: left;\n        letter-spacing: 0.49px;\n        flex-grow: 1;\n        opacity: 1;\n        vertical-align: middle;\n        ", "\n      }\n\n      .dxc-arrow {\n        width: 0;\n        height: 0;\n        border-left: 5px solid transparent;\n        border-right: 5px solid transparent;\n        margin: 0 4px;\n      }\n      .mat-button {\n        border: 2px solid black;\n      }\n      .mat-button-wrapper {\n        display: flex;\n        align-items: center;\n        justify-content: space-between;\n        width: 100%;\n        & > div:first-child {\n          overflow: hidden;\n          text-overflow: ellipsis;\n          align-items: center;\n          display: flex;\n          width: 100%;\n        }\n      }\n      .icon-after span.mat-button-wrapper > div:first-child {\n        display: flex;\n        flex-grow: unset;\n        flex-direction: row-reverse;\n        align-items: center;\n        width: 100%;\n      }\n      .mat-select-arrow-wrapper {\n        display: table-cell;\n        vertical-align: middle;\n      }\n\n      .menu-buttom-label-wrapper {\n        ", "\n        min-height: 46px;\n        padding-left: 13px;\n        padding-right: 13px;\n        border-radius: 2px;\n        display: inline-flex;\n        align-items: center;\n        &.onlyIcon {\n          width: unset !important;\n          padding: 10px 15px;\n        }\n\n        &.menu-opened {\n          border-bottom-left-radius: 0px;\n          border-bottom-right-radius: 0px;\n        }\n\n      }\n      .option.mat-menu-item {\n        background-color: #fabada;\n      }\n    "], ["\n      ", "\n      display: inline-flex;\n      ", "\n      align-items: center;\n\n      .icon-before {\n        img {\n          width: 20px;\n          height: 20px;\n          margin-right: 10px;\n        }\n      }\n      .icon-after {\n        img {\n          width: 20px;\n          height: 20px;\n          margin-left: 10px;\n        }\n      }\n      opacity: 1;\n      .menu-buttom-label {\n        font-size: 16px;\n        text-overflow: ellipsis;\n        overflow: hidden;\n        text-align: left;\n        letter-spacing: 0.49px;\n        flex-grow: 1;\n        opacity: 1;\n        vertical-align: middle;\n        ", "\n      }\n\n      .dxc-arrow {\n        width: 0;\n        height: 0;\n        border-left: 5px solid transparent;\n        border-right: 5px solid transparent;\n        margin: 0 4px;\n      }\n      .mat-button {\n        border: 2px solid black;\n      }\n      .mat-button-wrapper {\n        display: flex;\n        align-items: center;\n        justify-content: space-between;\n        width: 100%;\n        & > div:first-child {\n          overflow: hidden;\n          text-overflow: ellipsis;\n          align-items: center;\n          display: flex;\n          width: 100%;\n        }\n      }\n      .icon-after span.mat-button-wrapper > div:first-child {\n        display: flex;\n        flex-grow: unset;\n        flex-direction: row-reverse;\n        align-items: center;\n        width: 100%;\n      }\n      .mat-select-arrow-wrapper {\n        display: table-cell;\n        vertical-align: middle;\n      }\n\n      .menu-buttom-label-wrapper {\n        ", "\n        min-height: 46px;\n        padding-left: 13px;\n        padding-right: 13px;\n        border-radius: 2px;\n        display: inline-flex;\n        align-items: center;\n        &.onlyIcon {\n          width: unset !important;\n          padding: 10px 15px;\n        }\n\n        &.menu-opened {\n          border-bottom-left-radius: 0px;\n          border-bottom-right-radius: 0px;\n        }\n\n      }\n      .option.mat-menu-item {\n        background-color: #fabada;\n      }\n    "])), this.utils.getMargins(inputs.margin), this.calculateWidth(inputs), this.calculateWidth(inputs), this.calculateWidth(inputs));
    };
    DxcDropdownComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-dropdown",
                    changeDetection: ChangeDetectionStrategy.OnPush,
                    template: "<button\r\n  #dropdownButton\r\n  mat-button\r\n  (menuClosed)=\"isMenuOpened()\"\r\n  (menuOpened)=\"isMenuOpened()\"\r\n  [matMenuTriggerFor]=\"menu\"\r\n  [disableRipple]=\"true\"\r\n  class=\"menu-buttom-label-wrapper menu-{{ menuOpened }}\"\r\n  [ngClass]=\"{'icon-after': iconPosition === 'after', 'icon-before': iconPosition === 'before',\r\n    'basic': mode === 'basic', 'outlined': mode === 'outlined', \r\n    'onlyIcon': label === '' && !showCaret}\">\r\n\r\n  <div>\r\n    <img *ngIf=\"iconSrc\" src=\"{{ iconSrc }}\" />\r\n    <span class=\"menu-buttom-label\" *ngIf=\"label\">{{ label }}</span>\r\n  </div>\r\n\r\n  <div class=\"mat-select-arrow-wrapper\" *ngIf=\"showCaret\">\r\n    <div class=\"dxc-arrow arrow-{{ arrowClass }}\"></div>\r\n  </div>\r\n\r\n</button>\r\n\r\n<mat-menu\r\n  #menu=\"matMenu\"\r\n  disableRipple=\"disableRipple\"\r\n  [class] = \"menuOptions\"\r\n  class=\"\r\n    {{ onlyHasIcons ? 'dxc-dropdown-menu only-icons' : 'dxc-dropdown-menu' }} \r\n    {{ isDark ? 'dxc-dark' : '' }}\r\n    {{ mode === 'basic' ? 'basic' : 'outlined' }}\r\n  \">\r\n\r\n  <button\r\n    *ngFor=\"let option of options; index as i\"\r\n    mat-menu-item\r\n    [ngClass]=\"optionsIconPosition === 'after' ? 'icon-after' : 'icon-before'\"\r\n    (click)=\"selectedOption(option)\"\r\n    class=\"option\">\r\n    <div>\r\n      <img *ngIf=\"option.iconSrc\" src=\"{{ option.iconSrc }}\" />\r\n      <span *ngIf=\"option.label\" class=\"label-span\">{{ option.label }}</span>\r\n    </div>\r\n  </button>\r\n</mat-menu>\r\n",
                    providers: [CssUtils],
                    styles: ["::ng-deep .dxc-dropdown-menu{box-shadow:none;margin-top:-2px;width:230px;overflow-x:hidden;border-radius:0 0 4px 4px!important}::ng-deep .dxc-dropdown-menu::-webkit-scrollbar{width:3px}::ng-deep .dxc-dropdown-menu::-webkit-scrollbar-track{background-color:var(--lightGrey,#d9d9d9);border-radius:3px}::ng-deep .dxc-dropdown-menu::-webkit-scrollbar-thumb{background-color:var(--darkGrey,#666);border-radius:3px}::ng-deep .dxc-dropdown-menu.basic{margin-top:2px}::ng-deep .dxc-dropdown-menu.only-icons{width:115px}::ng-deep .dxc-dropdown-menu.only-icons .mat-menu-content,::ng-deep .dxc-dropdown-menu.only-icons .mat-menu-item{min-width:111px;width:111px}::ng-deep .dxc-dropdown-menu .icon-before img{width:20px;height:20px;margin-right:10px;vertical-align:middle}::ng-deep .dxc-dropdown-menu .icon-after img{width:20px;height:20px;margin-left:10px;vertical-align:middle}::ng-deep .dxc-dropdown-menu .mat-menu-content{min-width:226px;border-radius:2px;padding:0;padding-top:0!important;padding-bottom:0!important}::ng-deep .dxc-dropdown-menu .mat-menu-item{padding-left:18px;padding-right:13px}::ng-deep .dxc-dropdown-menu .mat-menu-item.icon-after div{display:flex;flex-grow:unset;width:-webkit-fit-content;width:-moz-fit-content;width:fit-content;flex-direction:row-reverse;align-items:center}::ng-deep .dxc-dropdown-menu .mat-menu-item span{text-overflow:ellipsis;vertical-align:middle;font-size:16px}::ng-deep .cdk-overlay-pane{max-height:200px}", ":host.dxc-light .menu-buttom-label-wrapper{background:var(--white,#fff) 0 0 no-repeat padding-box;border:2px solid var(--black,#000)}:host.dxc-light .menu-buttom-label-wrapper.menu-opened{background:var(--darkWhite,#eee)}:host.dxc-light .menu-buttom-label{color:var(--black,#000)}:host.dxc-light .arrow-down{border-top:5px solid var(--black,#000)}:host.dxc-light .arrow-up{border-bottom:5px solid var(--black,#000)}:host.dxc-light button.mat-button.basic{background-color:var(--black,#000);color:var(--white,#fff);border:none}:host.dxc-light button.mat-button.basic .menu-buttom-label{color:var(--white,#fff)}:host.dxc-light button.mat-button.basic .arrow-down{border-top:5px solid var(--white,#fff)}:host.dxc-light button.mat-button.basic .arrow-up{border-bottom:5px solid var(--white,#fff)}::ng-deep .dxc-dropdown-menu .mat-menu-content{border:2px solid var(--black,#000)}::ng-deep .dxc-dropdown-menu .mat-menu-item:hover{background:var(--darkWhite,#eee)}::ng-deep .dxc-dropdown-menu .mat-menu-item:active{background:var(--lightGrey,#d9d9d9)}::ng-deep .dxc-dropdown-menu.basic{background-color:var(--black,#000)}::ng-deep .dxc-dropdown-menu.basic .mat-menu-content{border:none}::ng-deep .dxc-dropdown-menu.basic .mat-menu-content .mat-menu-item{color:var(--white,#fff)}::ng-deep .dxc-dropdown-menu.basic .mat-menu-content .mat-menu-item:hover{background:var(--darkWhite,#eee);color:var(--black,#000)}::ng-deep .dxc-dropdown-menu.basic .mat-menu-content .mat-menu-item:active{background:var(--lightGrey,#d9d9d9);color:var(--black,#000)}", ":host.dxc-dark .menu-buttom-label-wrapper{color:var(--white,#fff);background:var(--black,#000)}:host.dxc-dark .menu-buttom-label-wrapper.menu-opened{background:var(--lightBlack,#212121)}:host.dxc-dark .menu-buttom-label{color:var(--white,#fff)}:host.dxc-dark .arrow-down{border-top:5px solid var(--white,#fff)}:host.dxc-dark .arrow-up{border-bottom:5px solid var(--white,#fff)}:host.dxc-dark button.mat-button.basic{background-color:var(--white,#fff);color:var(--black,#000);border:none}:host.dxc-dark button.mat-button.basic .menu-buttom-label{color:var(--black,#000)}:host.dxc-dark button.mat-button.basic .arrow-down{border-top:5px solid var(--black,#000)}:host.dxc-dark button.mat-button.basic .arrow-up{border-bottom:5px solid var(--black,#000)}::ng-deep .dxc-dropdown-menu.dxc-dark .mat-menu-content{background:var(--black,#000)}::ng-deep .dxc-dropdown-menu.dxc-dark .mat-menu-content .mat-menu-item:hover{color:var(--black,#000);background:var(--darkWhite,#eee)}::ng-deep .dxc-dropdown-menu.dxc-dark .mat-menu-content .mat-menu-item:active{color:var(--white,#fff);background:var(--darkGrey,#666)}::ng-deep .dxc-dropdown-menu.dxc-dark.basic{background-color:var(--white,#fff)}::ng-deep .dxc-dropdown-menu.dxc-dark.basic .mat-menu-content{background-color:var(--white,#fff)}::ng-deep .dxc-dropdown-menu.dxc-dark.basic .mat-menu-content .mat-menu-item{color:var(--black,#000)}"]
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
        onSelectOption: [{ type: Output }],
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
    DxcDropdownComponent.prototype.onSelectOption;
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWRyb3Bkb3duLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL0BkaWFhcy9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtZHJvcGRvd24vZHhjLWRyb3Bkb3duLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUNULEtBQUssRUFDTCxNQUFNLEVBQ04sWUFBWSxFQUNaLFdBQVcsRUFHWCxTQUFTLEVBRVQsdUJBQXVCLEVBQ3hCLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUN2QyxPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sVUFBVSxDQUFDO0FBRXBDO0lBd0RFLDhCQUFvQixLQUFlO1FBQWYsVUFBSyxHQUFMLEtBQUssQ0FBVTtRQTNDSCxZQUFPLEdBQVksSUFBSSxDQUFDO1FBQ3pCLFdBQU0sR0FBWSxLQUFLLENBQUM7UUFFdkMsVUFBSyxHQUFXLE9BQU8sQ0FBQztRQUV4QixrQkFBYSxHQUFZLEtBQUssQ0FBQztRQUUvQixpQkFBWSxHQUFXLFFBQVEsQ0FBQztRQUNoQyx3QkFBbUIsR0FBVyxRQUFRLENBQUM7UUFDdkMsU0FBSSxHQUFXLE9BQU8sQ0FBQztRQUl2QixjQUFTLEdBQVksSUFBSSxDQUFDO1FBRzFCLFVBQUssR0FBVyxFQUFFLENBQUM7UUFDbEIsbUJBQWMsR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQU03RSxrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLEtBQUssRUFBRSxPQUFPO1lBQ2QsT0FBTyxFQUFFLElBQUk7WUFDYixhQUFhLEVBQUUsS0FBSztZQUNwQixJQUFJLEVBQUUsSUFBSTtZQUNWLFlBQVksRUFBRSxRQUFRO1lBQ3RCLG1CQUFtQixFQUFFLFFBQVE7WUFDN0IsSUFBSSxFQUFFLE9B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L0Msb2hEQUE0QztvQkFNNUMsU0FBUyxFQUFFLENBQUMsUUFBUSxDQUFDOztpQkFDdEI7Ozs7Z0JBWlEsUUFBUTs7OzRCQWNkLFdBQVcsU0FBQyxPQUFPOzBCQUNuQixXQUFXLFNBQUMsaUJBQWlCO3lCQUM3QixXQUFXLFNBQUMsZ0JBQWdCO3dCQUU1QixLQUFLOzBCQUNMLEtBQUs7Z0NBQ0wsS0FBSzt1QkFDTCxLQUFLOytCQUNMLEtBQUs7c0NBQ0wsS0FBSzt1QkFDTCxLQUFLO3lCQUNMLEtBQUs7dUJBQ0wsS0FBSzs0QkFFTCxLQUFLOzBCQUVMLEtBQUs7d0JBQ0wsS0FBSztpQ0FDTCxNQUFNO2lDQUVOLFNBQVMsU0FBQyxnQkFBZ0IsRUFBRSxFQUFFLE1BQU0sRUFBRSxJQUFJLEVBQUU7O0lBMlUvQywyQkFBQztDQUFBLEFBM1dELElBMldDO1NBaFdZLG9CQUFvQjs7O0lBQy9CLHlDQUFnQzs7SUFDaEMsdUNBQXdEOztJQUN4RCxzQ0FBdUQ7O0lBRXZELHFDQUF3Qzs7SUFDeEMsdUNBQTRFOztJQUM1RSw2Q0FBK0M7O0lBQy9DLG9DQUE2Qjs7SUFDN0IsNENBQWdEOztJQUNoRCxtREFBdUQ7O0lBQ3ZELG9DQUF1Qzs7SUFDdkMsc0NBQTRCOztJQUM1QixvQ0FBMEI7O0lBRTFCLHlDQUEwQzs7SUFFMUMsdUNBQWdDOztJQUNoQyxxQ0FBbUM7O0lBQ25DLDhDQUE2RTs7SUFFN0UsOENBQThEOztJQUU5RCwyQ0FBb0I7O0lBRXBCLDZDQWFHOztJQUVILDRDQUE2Qjs7SUFDN0IsMENBQW1DOztJQUNuQywwQ0FBcUM7Ozs7O0lBRXJDLHFDQUEyQjs7SUFnTDNCLHFDQU1FOzs7OztJQXJMVSxxQ0FBdUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBJbnB1dCxcclxuICBPdXRwdXQsXHJcbiAgRXZlbnRFbWl0dGVyLFxyXG4gIEhvc3RCaW5kaW5nLFxyXG4gIE9uQ2hhbmdlcyxcclxuICBTaW1wbGVDaGFuZ2VzLFxyXG4gIFZpZXdDaGlsZCxcclxuICBBZnRlclZpZXdDaGVja2VkLFxyXG4gIENoYW5nZURldGVjdGlvblN0cmF0ZWd5XHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tIFwiLi4vdXRpbHNcIjtcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1kcm9wZG93blwiLFxyXG4gIGNoYW5nZURldGVjdGlvbjogQ2hhbmdlRGV0ZWN0aW9uU3RyYXRlZ3kuT25QdXNoLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLWRyb3Bkb3duLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgc3R5bGVVcmxzOiBbXHJcbiAgICBcIi4vZHhjLWRyb3Bkb3duLmNvbXBvbmVudC5zY3NzXCIsXHJcbiAgICBcIi4vZHhjLWxpZ2h0LWRyb3Bkb3duLnNjc3NcIixcclxuICAgIFwiLi9keGMtZGFyay1kcm9wZG93bi5zY3NzXCJcclxuICBdLFxyXG4gIHByb3ZpZGVyczogW0Nzc1V0aWxzXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjRHJvcGRvd25Db21wb25lbnQgaW1wbGVtZW50cyBPbkNoYW5nZXMsIEFmdGVyVmlld0NoZWNrZWQge1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5keGMtbGlnaHRcIikgaXNMaWdodDogYm9vbGVhbiA9IHRydWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuZHhjLWRhcmtcIikgaXNEYXJrOiBib29sZWFuID0gZmFsc2U7XHJcblxyXG4gIEBJbnB1dCgpIHB1YmxpYyB0aGVtZTogc3RyaW5nID0gXCJsaWdodFwiO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBvcHRpb25zOiB7IGxhYmVsPzogc3RyaW5nOyB2YWx1ZTogYW55OyBpY29uU3JjPzogc3RyaW5nIH1bXTtcclxuICBASW5wdXQoKSBwdWJsaWMgZGlzYWJsZVJpcHBsZTogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBuYW1lOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIGljb25Qb3NpdGlvbjogc3RyaW5nID0gXCJiZWZvcmVcIjtcclxuICBASW5wdXQoKSBwdWJsaWMgb3B0aW9uc0ljb25Qb3NpdGlvbjogc3RyaW5nID0gXCJiZWZvcmVcIjtcclxuICBASW5wdXQoKSBwdWJsaWMgbW9kZTogc3RyaW5nID0gXCJiYXNpY1wiO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBtYXJnaW46IGFueTtcclxuICBASW5wdXQoKSBwdWJsaWMgc2l6ZTogYW55O1xyXG5cclxuICBASW5wdXQoKSBwdWJsaWMgc2hvd0NhcmV0OiBib29sZWFuID0gdHJ1ZTtcclxuXHJcbiAgQElucHV0KCkgcHVibGljIGljb25TcmM6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgbGFiZWw6IHN0cmluZyA9IFwiXCI7XHJcbiAgQE91dHB1dCgpIHB1YmxpYyBvblNlbGVjdE9wdGlvbjogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgQFZpZXdDaGlsZChcImRyb3Bkb3duQnV0dG9uXCIsIHsgc3RhdGljOiB0cnVlIH0pIGRyb3Bkb3duQnV0dG9uO1xyXG5cclxuICBtZW51T3B0aW9uczogc3RyaW5nO1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIHRoZW1lOiBcImxpZ2h0XCIsXHJcbiAgICBvcHRpb25zOiBudWxsLFxyXG4gICAgZGlzYWJsZVJpcHBsZTogZmFsc2UsXHJcbiAgICBuYW1lOiBudWxsLFxyXG4gICAgaWNvblBvc2l0aW9uOiBcImJlZm9yZVwiLFxyXG4gICAgb3B0aW9uc0ljb25Qb3NpdGlvbjogXCJiZWZvcmVcIixcclxuICAgIG1vZGU6IFwiYmFzaWNcIixcclxuICAgIHNob3dDYXJldDogdHJ1ZSxcclxuICAgIGljb25TcmM6IG51bGwsXHJcbiAgICBsYWJlbDogbnVsbCxcclxuICAgIG1hcmdpbjogbnVsbCxcclxuICAgIHNpemU6IFwiZml0Q29udGVudFwiXHJcbiAgfSk7XHJcblxyXG4gIHB1YmxpYyBvbmx5SGFzSWNvbnM6IGJvb2xlYW47XHJcbiAgcHVibGljIGFycm93Q2xhc3M6IHN0cmluZyA9IFwiZG93blwiO1xyXG4gIHB1YmxpYyBtZW51T3BlbmVkOiBzdHJpbmcgPSBcImNsb3NlZFwiO1xyXG5cclxuICBwcml2YXRlIHdpZHRoOiBzdHJpbmcgPSBcIlwiO1xyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzKSB7fVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgICBpZiAodGhpcy50aGVtZSA9PT0gXCJkYXJrXCIpIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gZmFsc2U7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gdHJ1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IHRydWU7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgfVxyXG4gIG5nQWZ0ZXJWaWV3Q2hlY2tlZCgpIHtcclxuICAgIGlmIChcclxuICAgICAgdGhpcy5kcm9wZG93bkJ1dHRvbiAmJlxyXG4gICAgICB0aGlzLmRyb3Bkb3duQnV0dG9uLl9lbGVtZW50UmVmICYmXHJcbiAgICAgIHRoaXMuZHJvcGRvd25CdXR0b24uX2VsZW1lbnRSZWYubmF0aXZlRWxlbWVudCAmJlxyXG4gICAgICB0aGlzLmRyb3Bkb3duQnV0dG9uLl9lbGVtZW50UmVmLm5hdGl2ZUVsZW1lbnQub2Zmc2V0V2lkdGhcclxuICAgICkge1xyXG4gICAgICB0aGlzLndpZHRoID0gdGhpcy5kcm9wZG93bkJ1dHRvbi5fZWxlbWVudFJlZi5uYXRpdmVFbGVtZW50Lm9mZnNldFdpZHRoO1xyXG5cclxuICAgICAgdGhpcy5tZW51T3B0aW9ucyA9IGAke3RoaXMuc2V0RHhjTWVudU9wdGlvbnNTdHlsZShcclxuICAgICAgICB0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKVxyXG4gICAgICApfWA7XHJcbiAgICAgIHRoaXMubWVudU9wdGlvbnMgPSBgJHt0aGlzLnNldFdpZHRoKCl9YDtcclxuICAgIH1cclxuICB9XHJcbiAgZ2V0U3R5bGVzRm9yVGhlbWUodGhlbWUpIHtcclxuICAgIGlmICh0aGVtZSA9PT0gXCJsaWdodFwiKSB7XHJcbiAgICAgIHJldHVybiB0aGlzLmdldFN0eWxlc0ZvckxpZ2h0VGhlbWUoKTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHJldHVybiB0aGlzLmdldFN0eWxlc0ZvckRhcmtUaGVtZSgpO1xyXG4gICAgfVxyXG4gIH1cclxuICBnZXRCYWNrZ3JvdW5kQ29sb3JCYXNlT25Nb2RlQW5kVGhlbWUodGhlbWUsIG1vZGUpIHtcclxuICAgIGxldCBiYWNrZ3JvdW5kQ29sb3IgPSBcIlwiO1xyXG4gICAgbGV0IGJvcmRlckNvbG9yID0gXCJcIjtcclxuICAgIGxldCBjb2xvciA9IFwiXCI7XHJcbiAgICBpZiAodGhlbWUgPT09IFwibGlnaHRcIiAmJiBtb2RlID09PSBcIm91dGxpbmVkXCIpIHtcclxuICAgICAgYmFja2dyb3VuZENvbG9yID0gXCJ2YXIoLS13aGl0ZSwgd2hpdGUpXCI7XHJcbiAgICAgIGJvcmRlckNvbG9yID0gXCJ2YXIoLS1ibGFjaywgYmxhY2spXCI7XHJcbiAgICAgIGNvbG9yID0gXCJ2YXIoLS1ibGFjaywgYmxhY2spXCI7XHJcbiAgICB9IGVsc2UgaWYgKHRoZW1lID09PSBcImxpZ2h0XCIgJiYgbW9kZSA9PT0gXCJiYXNpY1wiKSB7XHJcbiAgICAgIGJhY2tncm91bmRDb2xvciA9IFwidmFyKC0tYmxhY2ssIGJsYWNrKVwiO1xyXG4gICAgICBib3JkZXJDb2xvciA9IFwidmFyKC0td2hpdGUsIHdoaXRlKVwiO1xyXG4gICAgICBjb2xvciA9IFwidmFyKC0td2hpdGUsIHdoaXRlKVwiO1xyXG4gICAgfSBlbHNlIGlmICh0aGVtZSA9PT0gXCJkYXJrXCIgJiYgbW9kZSA9PT0gXCJvdXRsaW5lZFwiKSB7XHJcbiAgICAgIGJhY2tncm91bmRDb2xvciA9IFwidmFyKC0tYmxhY2ssIGJsYWNrKVwiO1xyXG4gICAgICBib3JkZXJDb2xvciA9IFwidmFyKC0td2hpdGUsIHdoaXRlKVwiO1xyXG4gICAgICBjb2xvciA9IFwidmFyKC0td2hpdGUsIHdoaXRlKVwiO1xyXG4gICAgfSBlbHNlIGlmICh0aGVtZSA9PT0gXCJkYXJrXCIgJiYgbW9kZSA9PT0gXCJiYXNpY1wiKSB7XHJcbiAgICAgIGJhY2tncm91bmRDb2xvciA9IFwidmFyKC0td2hpdGUsIHdoaXRlKVwiO1xyXG4gICAgICBib3JkZXJDb2xvciA9IFwidmFyKC0td2hpdGUsIHdoaXRlKVwiO1xyXG4gICAgICBjb2xvciA9IFwidmFyKC0tYmxhY2ssIGJsYWNrKVwiO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgYmFja2dyb3VuZENvbG9yID0gXCJ2YXIoLS13aGl0ZSwgd2hpdGUpXCI7XHJcbiAgICAgIGJvcmRlckNvbG9yID0gXCJ2YXIoLS1ibGFjaywgYmxhY2spXCI7XHJcbiAgICAgIGNvbG9yID0gXCJ2YXIoLS1ibGFjaywgYmxhY2spXCI7XHJcbiAgICB9XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBtYXJnaW4tdG9wOiAke21vZGUgPT09IFwib3V0bGluZWRcIiA/IFwiLTJweFwiIDogXCIycHhcIn07XHJcbiAgICAgIC5tYXQtbWVudS1pdGVtIHtcclxuICAgICAgICBjb2xvcjogJHtjb2xvcn07XHJcbiAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogJHtiYWNrZ3JvdW5kQ29sb3J9O1xyXG4gICAgICAgIGJvcmRlci1jb2xvcjogJHtib3JkZXJDb2xvcn07XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG4gIGdldFN0eWxlc0ZvckRhcmtUaGVtZSgpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgICR7dGhpcy5nZXRCYWNrZ3JvdW5kQ29sb3JCYXNlT25Nb2RlQW5kVGhlbWUoXCJkYXJrXCIsIHRoaXMubW9kZSl9XHJcblxyXG4gICAgICAubWF0LW1lbnUtaXRlbSB7XHJcbiAgICAgICAgJjpob3ZlciB7XHJcbiAgICAgICAgICBjb2xvcjogYmxhY2s7XHJcbiAgICAgICAgICBiYWNrZ3JvdW5kOiB2YXIoLS1kYXJrV2hpdGUsICNFRUVFRUUpO1xyXG4gICAgICAgIH1cclxuICAgICAgICAmOmFjdGl2ZSB7XHJcbiAgICAgICAgICBjb2xvcjogd2hpdGU7XHJcbiAgICAgICAgICBiYWNrZ3JvdW5kOiB2YXIoLS1kYXJrR3JleSwgIzY2NjY2Nik7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgZ2V0U3R5bGVzRm9yTGlnaHRUaGVtZSgpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIGJvcmRlci1ib3R0b20tbGVmdC1yYWRpdXM6IDJweDtcclxuICAgICAgYm9yZGVyLWJvdHRvbS1yaWdodC1yYWRpdXM6IDJweDtcclxuICAgICAgYm9yZGVyLXRvcC1sZWZ0LXJhZGl1czogMHB4O1xyXG4gICAgICBib3JkZXItdG9wLXJpZ2h0LXJhZGl1czogMHB4O1xyXG4gICAgICBtYXgtd2lkdGg6ICR7dGhpcy53aWR0aH1weDtcclxuICAgICAgYm9yZGVyOiAke3RoaXMubW9kZSA9PT0gJ291dGxpbmVkJz8gJzJweCBzb2xpZCc6ICdub25lJ307XHJcbiAgICAgICR7dGhpcy5nZXRCYWNrZ3JvdW5kQ29sb3JCYXNlT25Nb2RlQW5kVGhlbWUoXCJsaWdodFwiLCB0aGlzLm1vZGUpfVxyXG4gICAgICAubWF0LW1lbnUtaXRlbSB7XHJcbiAgICAgICAgJjpob3ZlciB7XHJcbiAgICAgICAgICBiYWNrZ3JvdW5kOiB2YXIoLS1kYXJrV2hpdGUsICNFRUVFRUUpO1xyXG4gICAgICAgICAgY29sb3I6IHZhcigtLWJsYWNrLCBibGFjayk7XHJcbiAgICAgICAgfVxyXG4gICAgICAgICY6YWN0aXZlIHtcclxuICAgICAgICAgIGJhY2tncm91bmQ6IHZhcigtLWxpZ2h0R3JleSwgI0Q5RDlEOSk7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgICYuYmFzaWMge1xyXG4gICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLWJsYWNrLCBibGFjayk7XHJcbiAgICAgICAgLm1hdC1tZW51LWNvbnRlbnQge1xyXG4gICAgICAgICAgLm1hdC1tZW51LWl0ZW0ge1xyXG4gICAgICAgICAgICBjb2xvcjogdmFyKC0td2hpdGUsIHdoaXRlKTtcclxuICAgICAgICAgICAgJjpob3ZlciB7XHJcbiAgICAgICAgICAgICAgYmFja2dyb3VuZDogdmFyKC0tZGFya1doaXRlLCAjRUVFRUVFKTtcclxuICAgICAgICAgICAgICBjb2xvcjogdmFyKC0tYmxhY2ssIGJsYWNrKTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICAmOmFjdGl2ZSB7XHJcbiAgICAgICAgICAgICAgYmFja2dyb3VuZDogdmFyKC0tbGlnaHRHcmV5LCAjRDlEOUQ5KTtcclxuICAgICAgICAgICAgICBjb2xvcjogdmFyKC0tYmxhY2ssIGJsYWNrKTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcbiAgc2V0V2lkdGgoKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICAubWF0LW1lbnUtY29udGVudCB7XHJcbiAgICAgICAgJHt0aGlzLmdldFN0eWxlc0ZvclRoZW1lKHRoaXMudGhlbWUpfTtcclxuICAgICAgICBwYWRkaW5nLXRvcDogMHB4ICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgcGFkZGluZy1ib3R0b206IDBweCAhaW1wb3J0YW50O1xyXG4gICAgICAgIHdpZHRoOiR7dGhpcy53aWR0aH1weDtcclxuXHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG4gIHNldER4Y01lbnVPcHRpb25zU3R5bGUoaW5wdXRzOiBhbnkpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIGJvcmRlcjogJHt0aGlzLm1vZGUgPT09IFwib3V0bGluZWRcIiA/IFwiMnB4IHNvbGlkXCIgOiBcInRyYW5zcGFyZW50XCJ9O1xyXG4gICAgICBib3JkZXItY29sb3I6ICR7dGhpcy50aGVtZSA9PT0gXCJkYXJrXCIgPyBcIndoaXRlXCIgOiBcImJsYWNrXCJ9O1xyXG4gICAgICAubWF0LW1lbnUtY29udGVudCB7XHJcbiAgICAgICAgJHt0aGlzLmdldFN0eWxlc0ZvclRoZW1lKHRoaXMudGhlbWUpfTtcclxuICAgICAgICBwYWRkaW5nLXRvcDogMHB4ICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgcGFkZGluZy1ib3R0b206IDBweCAhaW1wb3J0YW50O1xyXG4gICAgICAgIHdpZHRoOiAke3RoaXMud2lkdGh9O1xyXG4gICAgICAgIG1heC13aWR0aDogJHt0aGlzLndpZHRofTtcclxuICAgICAgfVxyXG4gICAgICBtYXgtd2lkdGg6IG5vbmU7XHJcbiAgICAgICR7dGhpcy5jYWxjdWxhdGVXaWR0aChpbnB1dHMpfTtcclxuICAgICAgbWluLXdpZHRoOiAke3RoaXMuc2l6ZXNbaW5wdXRzLnNpemVdfTtcclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgaWYgKHRoaXMudGhlbWUgPT09IFwiZGFya1wiKSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IGZhbHNlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IHRydWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSB0cnVlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IGZhbHNlO1xyXG4gICAgfVxyXG4gICAgaWYgKFxyXG4gICAgICB0aGlzLmRyb3Bkb3duQnV0dG9uICYmXHJcbiAgICAgIHRoaXMuZHJvcGRvd25CdXR0b24uX2VsZW1lbnRSZWYgJiZcclxuICAgICAgdGhpcy5kcm9wZG93bkJ1dHRvbi5fZWxlbWVudFJlZi5uYXRpdmVFbGVtZW50ICYmXHJcbiAgICAgIHRoaXMuZHJvcGRvd25CdXR0b24uX2VsZW1lbnRSZWYubmF0aXZlRWxlbWVudC5vZmZzZXRXaWR0aFxyXG4gICAgKSB7XHJcbiAgICAgIHRoaXMud2lkdGggPSB0aGlzLmRyb3Bkb3duQnV0dG9uLl9lbGVtZW50UmVmLm5hdGl2ZUVsZW1lbnQub2Zmc2V0V2lkdGg7XHJcbiAgICB9XHJcblxyXG4gICAgdGhpcy5oYXNPcHRpb25zT25seUljb25zKCk7XHJcbiAgICBjb25zdCBpbnB1dHMgPSBPYmplY3Qua2V5cyhjaGFuZ2VzKS5yZWR1Y2UoKHJlc3VsdCwgaXRlbSkgPT4ge1xyXG4gICAgICByZXN1bHRbaXRlbV0gPSBjaGFuZ2VzW2l0ZW1dLmN1cnJlbnRWYWx1ZTtcclxuICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgIH0sIHt9KTtcclxuICAgIHRoaXMuZGVmYXVsdElucHV0cy5uZXh0KHsgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIC4uLmlucHV0cyB9KTtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuICBzaXplcyA9IHtcclxuICAgIHNtYWxsOiBcIjYwcHhcIixcclxuICAgIG1lZGl1bTogXCIyNDBweFwiLFxyXG4gICAgbGFyZ2U6IFwiNDgwcHhcIixcclxuICAgIGZpbGxQYXJlbnQ6IFwiMTAwJVwiLFxyXG4gICAgZml0Q29udGVudDogXCJ1bnNldFwiXHJcbiAgfTtcclxuXHJcbiAgcHVibGljIGlzTWVudU9wZW5lZCgpIHtcclxuICAgIHRoaXMuYXJyb3dDbGFzcyA9IHRoaXMuYXJyb3dDbGFzcyA9PT0gXCJkb3duXCIgPyBcInVwXCIgOiBcImRvd25cIjtcclxuICAgIHRoaXMubWVudU9wZW5lZCA9IHRoaXMubWVudU9wZW5lZCA9PT0gXCJvcGVuZWRcIiA/IFwiY2xvc2VkXCIgOiBcIm9wZW5lZFwiO1xyXG4gIH1cclxuICBwdWJsaWMgc2VsZWN0ZWRPcHRpb24ob3B0aW9uOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25TZWxlY3RPcHRpb24uZW1pdChvcHRpb24udmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIGhhc09wdGlvbnNPbmx5SWNvbnMoKSB7XHJcbiAgICBpZiAodGhpcy5vcHRpb25zKSB7XHJcbiAgICAgIHRoaXMub25seUhhc0ljb25zID0gdGhpcy5vcHRpb25zLmV2ZXJ5KFxyXG4gICAgICAgIG9wdGlvbiA9PiBvcHRpb24uaWNvblNyYyAmJiAhb3B0aW9uLmxhYmVsXHJcbiAgICAgICk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBjYWxjdWxhdGVXaWR0aChpbnB1dHMpIHtcclxuICAgIGlmIChpbnB1dHMuc2l6ZSA9PT0gdW5kZWZpbmVkIHx8IGlucHV0cy5zaXplID09PSBudWxsKSB7XHJcbiAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgd2lkdGg6IHVuc2V0O1xyXG4gICAgICBgO1xyXG4gICAgfVxyXG5cclxuICAgIGlmIChpbnB1dHMuc2l6ZSAhPT0gXCJmaXRDb250ZW50XCIpIHtcclxuICAgICAgcmV0dXJuIHRoaXMudXRpbHMuY2FsY3VsYXRlV2lkdGgodGhpcy5zaXplcywgaW5wdXRzKTtcclxuICAgIH1cclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIHdpZHRoOiAke3RoaXMuc2l6ZXNbaW5wdXRzLnNpemVdfTtcclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICAke3RoaXMudXRpbHMuZ2V0TWFyZ2lucyhpbnB1dHMubWFyZ2luKX1cclxuICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICAgICR7dGhpcy5jYWxjdWxhdGVXaWR0aChpbnB1dHMpfVxyXG4gICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG5cclxuICAgICAgLmljb24tYmVmb3JlIHtcclxuICAgICAgICBpbWcge1xyXG4gICAgICAgICAgd2lkdGg6IDIwcHg7XHJcbiAgICAgICAgICBoZWlnaHQ6IDIwcHg7XHJcbiAgICAgICAgICBtYXJnaW4tcmlnaHQ6IDEwcHg7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIC5pY29uLWFmdGVyIHtcclxuICAgICAgICBpbWcge1xyXG4gICAgICAgICAgd2lkdGg6IDIwcHg7XHJcbiAgICAgICAgICBoZWlnaHQ6IDIwcHg7XHJcbiAgICAgICAgICBtYXJnaW4tbGVmdDogMTBweDtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgb3BhY2l0eTogMTtcclxuICAgICAgLm1lbnUtYnV0dG9tLWxhYmVsIHtcclxuICAgICAgICBmb250LXNpemU6IDE2cHg7XHJcbiAgICAgICAgdGV4dC1vdmVyZmxvdzogZWxsaXBzaXM7XHJcbiAgICAgICAgb3ZlcmZsb3c6IGhpZGRlbjtcclxuICAgICAgICB0ZXh0LWFsaWduOiBsZWZ0O1xyXG4gICAgICAgIGxldHRlci1zcGFjaW5nOiAwLjQ5cHg7XHJcbiAgICAgICAgZmxleC1ncm93OiAxO1xyXG4gICAgICAgIG9wYWNpdHk6IDE7XHJcbiAgICAgICAgdmVydGljYWwtYWxpZ246IG1pZGRsZTtcclxuICAgICAgICAke3RoaXMuY2FsY3VsYXRlV2lkdGgoaW5wdXRzKX1cclxuICAgICAgfVxyXG5cclxuICAgICAgLmR4Yy1hcnJvdyB7XHJcbiAgICAgICAgd2lkdGg6IDA7XHJcbiAgICAgICAgaGVpZ2h0OiAwO1xyXG4gICAgICAgIGJvcmRlci1sZWZ0OiA1cHggc29saWQgdHJhbnNwYXJlbnQ7XHJcbiAgICAgICAgYm9yZGVyLXJpZ2h0OiA1cHggc29saWQgdHJhbnNwYXJlbnQ7XHJcbiAgICAgICAgbWFyZ2luOiAwIDRweDtcclxuICAgICAgfVxyXG4gICAgICAubWF0LWJ1dHRvbiB7XHJcbiAgICAgICAgYm9yZGVyOiAycHggc29saWQgYmxhY2s7XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1idXR0b24td3JhcHBlciB7XHJcbiAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG4gICAgICAgIGp1c3RpZnktY29udGVudDogc3BhY2UtYmV0d2VlbjtcclxuICAgICAgICB3aWR0aDogMTAwJTtcclxuICAgICAgICAmID4gZGl2OmZpcnN0LWNoaWxkIHtcclxuICAgICAgICAgIG92ZXJmbG93OiBoaWRkZW47XHJcbiAgICAgICAgICB0ZXh0LW92ZXJmbG93OiBlbGxpcHNpcztcclxuICAgICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgICAgd2lkdGg6IDEwMCU7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIC5pY29uLWFmdGVyIHNwYW4ubWF0LWJ1dHRvbi13cmFwcGVyID4gZGl2OmZpcnN0LWNoaWxkIHtcclxuICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgIGZsZXgtZ3JvdzogdW5zZXQ7XHJcbiAgICAgICAgZmxleC1kaXJlY3Rpb246IHJvdy1yZXZlcnNlO1xyXG4gICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgICAgd2lkdGg6IDEwMCU7XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1zZWxlY3QtYXJyb3ctd3JhcHBlciB7XHJcbiAgICAgICAgZGlzcGxheTogdGFibGUtY2VsbDtcclxuICAgICAgICB2ZXJ0aWNhbC1hbGlnbjogbWlkZGxlO1xyXG4gICAgICB9XHJcblxyXG4gICAgICAubWVudS1idXR0b20tbGFiZWwtd3JhcHBlciB7XHJcbiAgICAgICAgJHt0aGlzLmNhbGN1bGF0ZVdpZHRoKGlucHV0cyl9XHJcbiAgICAgICAgbWluLWhlaWdodDogNDZweDtcclxuICAgICAgICBwYWRkaW5nLWxlZnQ6IDEzcHg7XHJcbiAgICAgICAgcGFkZGluZy1yaWdodDogMTNweDtcclxuICAgICAgICBib3JkZXItcmFkaXVzOiAycHg7XHJcbiAgICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgICAmLm9ubHlJY29uIHtcclxuICAgICAgICAgIHdpZHRoOiB1bnNldCAhaW1wb3J0YW50O1xyXG4gICAgICAgICAgcGFkZGluZzogMTBweCAxNXB4O1xyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgJi5tZW51LW9wZW5lZCB7XHJcbiAgICAgICAgICBib3JkZXItYm90dG9tLWxlZnQtcmFkaXVzOiAwcHg7XHJcbiAgICAgICAgICBib3JkZXItYm90dG9tLXJpZ2h0LXJhZGl1czogMHB4O1xyXG4gICAgICAgIH1cclxuXHJcbiAgICAgIH1cclxuICAgICAgLm9wdGlvbi5tYXQtbWVudS1pdGVtIHtcclxuICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiAjZmFiYWRhO1xyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxufVxyXG4iXX0=