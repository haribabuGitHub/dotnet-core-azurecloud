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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWRyb3Bkb3duLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy1kcm9wZG93bi9keGMtZHJvcGRvd24uY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBQ1QsS0FBSyxFQUNMLE1BQU0sRUFDTixZQUFZLEVBQ1osV0FBVyxFQUdYLFNBQVMsRUFFVCx1QkFBdUIsRUFDeEIsTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFFcEM7SUF3REUsOEJBQW9CLEtBQWU7UUFBZixVQUFLLEdBQUwsS0FBSyxDQUFVO1FBM0NILFlBQU8sR0FBWSxJQUFJLENBQUM7UUFDekIsV0FBTSxHQUFZLEtBQUssQ0FBQztRQUV2QyxVQUFLLEdBQVcsT0FBTyxDQUFDO1FBRXhCLGtCQUFhLEdBQVksS0FBSyxDQUFDO1FBRS9CLGlCQUFZLEdBQVcsUUFBUSxDQUFDO1FBQ2hDLHdCQUFtQixHQUFXLFFBQVEsQ0FBQztRQUN2QyxTQUFJLEdBQVcsT0FBTyxDQUFDO1FBSXZCLGNBQVMsR0FBWSxJQUFJLENBQUM7UUFHMUIsVUFBSyxHQUFXLEVBQUUsQ0FBQztRQUNsQixtQkFBYyxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBTTdFLGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsS0FBSyxFQUFFLE9BQU87WUFDZCxPQUFPLEVBQUUsSUFBSTtZQUNiLGFBQWEsRUFBRSxLQUFLO1lBQ3BCLElBQUksRUFBRSxJQUFJO1lBQ1YsWUFBWSxFQUFFLFFBQVE7WUFDdEIsbUJBQW1CLEVBQUUsUUFBUTtZQUM3QixJQUFJLEVBQUUsT0FBTztZQUNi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QTRDO29CQU01QyxTQUFTLEVBQUUsQ0FBQyxRQUFRLENBQUM7O2lCQUN0Qjs7OztnQkFaUSxRQUFROzs7NEJBY2QsV0FBVyxTQUFDLE9BQU87MEJBQ25CLFdBQVcsU0FBQyxpQkFBaUI7eUJBQzdCLFdBQVcsU0FBQyxnQkFBZ0I7d0JBRTVCLEtBQUs7MEJBQ0wsS0FBSztnQ0FDTCxLQUFLO3VCQUNMLEtBQUs7K0JBQ0wsS0FBSztzQ0FDTCxLQUFLO3VCQUNMLEtBQUs7eUJBQ0wsS0FBSzt1QkFDTCxLQUFLOzRCQUVMLEtBQUs7MEJBRUwsS0FBSzt3QkFDTCxLQUFLO2lDQUNMLE1BQU07aUNBRU4sU0FBUyxTQUFDLGdCQUFnQixFQUFFLEVBQUUsTUFBTSxFQUFFLElBQUksRUFBRTs7SUEyVS9DLDJCQUFDO0NBQUEsQUEzV0QsSUEyV0M7U0FoV1ksb0JBQW9COzs7SUFDL0IseUNBQWdDOztJQUNoQyx1Q0FBd0Q7O0lBQ3hELHNDQUF1RDs7SUFFdkQscUNBQXdDOztJQUN4Qyx1Q0FBNEU7O0lBQzVFLDZDQUErQzs7SUFDL0Msb0NBQTZCOztJQUM3Qiw0Q0FBZ0Q7O0lBQ2hELG1EQUF1RDs7SUFDdkQsb0NBQXVDOztJQUN2QyxzQ0FBNEI7O0lBQzVCLG9DQUEwQjs7SUFFMUIseUNBQTBDOztJQUUxQyx1Q0FBZ0M7O0lBQ2hDLHFDQUFtQzs7SUFDbkMsOENBQTZFOztJQUU3RSw4Q0FBOEQ7O0lBRTlELDJDQUFvQjs7SUFFcEIsNkNBYUc7O0lBRUgsNENBQTZCOztJQUM3QiwwQ0FBbUM7O0lBQ25DLDBDQUFxQzs7Ozs7SUFFckMscUNBQTJCOztJQWdMM0IscUNBTUU7Ozs7O0lBckxVLHFDQUF1QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIElucHV0LFxyXG4gIE91dHB1dCxcclxuICBFdmVudEVtaXR0ZXIsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgT25DaGFuZ2VzLFxyXG4gIFNpbXBsZUNoYW5nZXMsXHJcbiAgVmlld0NoaWxkLFxyXG4gIEFmdGVyVmlld0NoZWNrZWQsXHJcbiAgQ2hhbmdlRGV0ZWN0aW9uU3RyYXRlZ3lcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tIFwicnhqc1wiO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gXCIuLi91dGlsc1wiO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLWRyb3Bkb3duXCIsXHJcbiAgY2hhbmdlRGV0ZWN0aW9uOiBDaGFuZ2VEZXRlY3Rpb25TdHJhdGVneS5PblB1c2gsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtZHJvcGRvd24uY29tcG9uZW50Lmh0bWxcIixcclxuICBzdHlsZVVybHM6IFtcclxuICAgIFwiLi9keGMtZHJvcGRvd24uY29tcG9uZW50LnNjc3NcIixcclxuICAgIFwiLi9keGMtbGlnaHQtZHJvcGRvd24uc2Nzc1wiLFxyXG4gICAgXCIuL2R4Yy1kYXJrLWRyb3Bkb3duLnNjc3NcIlxyXG4gIF0sXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHNdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNEcm9wZG93bkNvbXBvbmVudCBpbXBsZW1lbnRzIE9uQ2hhbmdlcywgQWZ0ZXJWaWV3Q2hlY2tlZCB7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgY2xhc3NOYW1lO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmR4Yy1saWdodFwiKSBpc0xpZ2h0OiBib29sZWFuID0gdHJ1ZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5keGMtZGFya1wiKSBpc0Rhcms6IGJvb2xlYW4gPSBmYWxzZTtcclxuXHJcbiAgQElucHV0KCkgcHVibGljIHRoZW1lOiBzdHJpbmcgPSBcImxpZ2h0XCI7XHJcbiAgQElucHV0KCkgcHVibGljIG9wdGlvbnM6IHsgbGFiZWw/OiBzdHJpbmc7IHZhbHVlOiBhbnk7IGljb25TcmM/OiBzdHJpbmcgfVtdO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBkaXNhYmxlUmlwcGxlOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQElucHV0KCkgcHVibGljIG5hbWU6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgaWNvblBvc2l0aW9uOiBzdHJpbmcgPSBcImJlZm9yZVwiO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBvcHRpb25zSWNvblBvc2l0aW9uOiBzdHJpbmcgPSBcImJlZm9yZVwiO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBtb2RlOiBzdHJpbmcgPSBcImJhc2ljXCI7XHJcbiAgQElucHV0KCkgcHVibGljIG1hcmdpbjogYW55O1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBzaXplOiBhbnk7XHJcblxyXG4gIEBJbnB1dCgpIHB1YmxpYyBzaG93Q2FyZXQ6IGJvb2xlYW4gPSB0cnVlO1xyXG5cclxuICBASW5wdXQoKSBwdWJsaWMgaWNvblNyYzogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBsYWJlbDogc3RyaW5nID0gXCJcIjtcclxuICBAT3V0cHV0KCkgcHVibGljIG9uU2VsZWN0T3B0aW9uOiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICBAVmlld0NoaWxkKFwiZHJvcGRvd25CdXR0b25cIiwgeyBzdGF0aWM6IHRydWUgfSkgZHJvcGRvd25CdXR0b247XHJcblxyXG4gIG1lbnVPcHRpb25zOiBzdHJpbmc7XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgdGhlbWU6IFwibGlnaHRcIixcclxuICAgIG9wdGlvbnM6IG51bGwsXHJcbiAgICBkaXNhYmxlUmlwcGxlOiBmYWxzZSxcclxuICAgIG5hbWU6IG51bGwsXHJcbiAgICBpY29uUG9zaXRpb246IFwiYmVmb3JlXCIsXHJcbiAgICBvcHRpb25zSWNvblBvc2l0aW9uOiBcImJlZm9yZVwiLFxyXG4gICAgbW9kZTogXCJiYXNpY1wiLFxyXG4gICAgc2hvd0NhcmV0OiB0cnVlLFxyXG4gICAgaWNvblNyYzogbnVsbCxcclxuICAgIGxhYmVsOiBudWxsLFxyXG4gICAgbWFyZ2luOiBudWxsLFxyXG4gICAgc2l6ZTogXCJmaXRDb250ZW50XCJcclxuICB9KTtcclxuXHJcbiAgcHVibGljIG9ubHlIYXNJY29uczogYm9vbGVhbjtcclxuICBwdWJsaWMgYXJyb3dDbGFzczogc3RyaW5nID0gXCJkb3duXCI7XHJcbiAgcHVibGljIG1lbnVPcGVuZWQ6IHN0cmluZyA9IFwiY2xvc2VkXCI7XHJcblxyXG4gIHByaXZhdGUgd2lkdGg6IHN0cmluZyA9IFwiXCI7XHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSB1dGlsczogQ3NzVXRpbHMpIHt9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICAgIGlmICh0aGlzLnRoZW1lID09PSBcImRhcmtcIikge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSBmYWxzZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSBmYWxzZTtcclxuICAgIH1cclxuICB9XHJcbiAgbmdBZnRlclZpZXdDaGVja2VkKCkge1xyXG4gICAgaWYgKFxyXG4gICAgICB0aGlzLmRyb3Bkb3duQnV0dG9uICYmXHJcbiAgICAgIHRoaXMuZHJvcGRvd25CdXR0b24uX2VsZW1lbnRSZWYgJiZcclxuICAgICAgdGhpcy5kcm9wZG93bkJ1dHRvbi5fZWxlbWVudFJlZi5uYXRpdmVFbGVtZW50ICYmXHJcbiAgICAgIHRoaXMuZHJvcGRvd25CdXR0b24uX2VsZW1lbnRSZWYubmF0aXZlRWxlbWVudC5vZmZzZXRXaWR0aFxyXG4gICAgKSB7XHJcbiAgICAgIHRoaXMud2lkdGggPSB0aGlzLmRyb3Bkb3duQnV0dG9uLl9lbGVtZW50UmVmLm5hdGl2ZUVsZW1lbnQub2Zmc2V0V2lkdGg7XHJcblxyXG4gICAgICB0aGlzLm1lbnVPcHRpb25zID0gYCR7dGhpcy5zZXREeGNNZW51T3B0aW9uc1N0eWxlKFxyXG4gICAgICAgIHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpXHJcbiAgICAgICl9YDtcclxuICAgICAgdGhpcy5tZW51T3B0aW9ucyA9IGAke3RoaXMuc2V0V2lkdGgoKX1gO1xyXG4gICAgfVxyXG4gIH1cclxuICBnZXRTdHlsZXNGb3JUaGVtZSh0aGVtZSkge1xyXG4gICAgaWYgKHRoZW1lID09PSBcImxpZ2h0XCIpIHtcclxuICAgICAgcmV0dXJuIHRoaXMuZ2V0U3R5bGVzRm9yTGlnaHRUaGVtZSgpO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgcmV0dXJuIHRoaXMuZ2V0U3R5bGVzRm9yRGFya1RoZW1lKCk7XHJcbiAgICB9XHJcbiAgfVxyXG4gIGdldEJhY2tncm91bmRDb2xvckJhc2VPbk1vZGVBbmRUaGVtZSh0aGVtZSwgbW9kZSkge1xyXG4gICAgbGV0IGJhY2tncm91bmRDb2xvciA9IFwiXCI7XHJcbiAgICBsZXQgYm9yZGVyQ29sb3IgPSBcIlwiO1xyXG4gICAgbGV0IGNvbG9yID0gXCJcIjtcclxuICAgIGlmICh0aGVtZSA9PT0gXCJsaWdodFwiICYmIG1vZGUgPT09IFwib3V0bGluZWRcIikge1xyXG4gICAgICBiYWNrZ3JvdW5kQ29sb3IgPSBcInZhcigtLXdoaXRlLCB3aGl0ZSlcIjtcclxuICAgICAgYm9yZGVyQ29sb3IgPSBcInZhcigtLWJsYWNrLCBibGFjaylcIjtcclxuICAgICAgY29sb3IgPSBcInZhcigtLWJsYWNrLCBibGFjaylcIjtcclxuICAgIH0gZWxzZSBpZiAodGhlbWUgPT09IFwibGlnaHRcIiAmJiBtb2RlID09PSBcImJhc2ljXCIpIHtcclxuICAgICAgYmFja2dyb3VuZENvbG9yID0gXCJ2YXIoLS1ibGFjaywgYmxhY2spXCI7XHJcbiAgICAgIGJvcmRlckNvbG9yID0gXCJ2YXIoLS13aGl0ZSwgd2hpdGUpXCI7XHJcbiAgICAgIGNvbG9yID0gXCJ2YXIoLS13aGl0ZSwgd2hpdGUpXCI7XHJcbiAgICB9IGVsc2UgaWYgKHRoZW1lID09PSBcImRhcmtcIiAmJiBtb2RlID09PSBcIm91dGxpbmVkXCIpIHtcclxuICAgICAgYmFja2dyb3VuZENvbG9yID0gXCJ2YXIoLS1ibGFjaywgYmxhY2spXCI7XHJcbiAgICAgIGJvcmRlckNvbG9yID0gXCJ2YXIoLS13aGl0ZSwgd2hpdGUpXCI7XHJcbiAgICAgIGNvbG9yID0gXCJ2YXIoLS13aGl0ZSwgd2hpdGUpXCI7XHJcbiAgICB9IGVsc2UgaWYgKHRoZW1lID09PSBcImRhcmtcIiAmJiBtb2RlID09PSBcImJhc2ljXCIpIHtcclxuICAgICAgYmFja2dyb3VuZENvbG9yID0gXCJ2YXIoLS13aGl0ZSwgd2hpdGUpXCI7XHJcbiAgICAgIGJvcmRlckNvbG9yID0gXCJ2YXIoLS13aGl0ZSwgd2hpdGUpXCI7XHJcbiAgICAgIGNvbG9yID0gXCJ2YXIoLS1ibGFjaywgYmxhY2spXCI7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICBiYWNrZ3JvdW5kQ29sb3IgPSBcInZhcigtLXdoaXRlLCB3aGl0ZSlcIjtcclxuICAgICAgYm9yZGVyQ29sb3IgPSBcInZhcigtLWJsYWNrLCBibGFjaylcIjtcclxuICAgICAgY29sb3IgPSBcInZhcigtLWJsYWNrLCBibGFjaylcIjtcclxuICAgIH1cclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIG1hcmdpbi10b3A6ICR7bW9kZSA9PT0gXCJvdXRsaW5lZFwiID8gXCItMnB4XCIgOiBcIjJweFwifTtcclxuICAgICAgLm1hdC1tZW51LWl0ZW0ge1xyXG4gICAgICAgIGNvbG9yOiAke2NvbG9yfTtcclxuICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiAke2JhY2tncm91bmRDb2xvcn07XHJcbiAgICAgICAgYm9yZGVyLWNvbG9yOiAke2JvcmRlckNvbG9yfTtcclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcbiAgZ2V0U3R5bGVzRm9yRGFya1RoZW1lKCkge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgJHt0aGlzLmdldEJhY2tncm91bmRDb2xvckJhc2VPbk1vZGVBbmRUaGVtZShcImRhcmtcIiwgdGhpcy5tb2RlKX1cclxuXHJcbiAgICAgIC5tYXQtbWVudS1pdGVtIHtcclxuICAgICAgICAmOmhvdmVyIHtcclxuICAgICAgICAgIGNvbG9yOiBibGFjaztcclxuICAgICAgICAgIGJhY2tncm91bmQ6IHZhcigtLWRhcmtXaGl0ZSwgI0VFRUVFRSk7XHJcbiAgICAgICAgfVxyXG4gICAgICAgICY6YWN0aXZlIHtcclxuICAgICAgICAgIGNvbG9yOiB3aGl0ZTtcclxuICAgICAgICAgIGJhY2tncm91bmQ6IHZhcigtLWRhcmtHcmV5LCAjNjY2NjY2KTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBnZXRTdHlsZXNGb3JMaWdodFRoZW1lKCkge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgYm9yZGVyLWJvdHRvbS1sZWZ0LXJhZGl1czogMnB4O1xyXG4gICAgICBib3JkZXItYm90dG9tLXJpZ2h0LXJhZGl1czogMnB4O1xyXG4gICAgICBib3JkZXItdG9wLWxlZnQtcmFkaXVzOiAwcHg7XHJcbiAgICAgIGJvcmRlci10b3AtcmlnaHQtcmFkaXVzOiAwcHg7XHJcbiAgICAgIG1heC13aWR0aDogJHt0aGlzLndpZHRofXB4O1xyXG4gICAgICBib3JkZXI6ICR7dGhpcy5tb2RlID09PSAnb3V0bGluZWQnPyAnMnB4IHNvbGlkJzogJ25vbmUnfTtcclxuICAgICAgJHt0aGlzLmdldEJhY2tncm91bmRDb2xvckJhc2VPbk1vZGVBbmRUaGVtZShcImxpZ2h0XCIsIHRoaXMubW9kZSl9XHJcbiAgICAgIC5tYXQtbWVudS1pdGVtIHtcclxuICAgICAgICAmOmhvdmVyIHtcclxuICAgICAgICAgIGJhY2tncm91bmQ6IHZhcigtLWRhcmtXaGl0ZSwgI0VFRUVFRSk7XHJcbiAgICAgICAgICBjb2xvcjogdmFyKC0tYmxhY2ssIGJsYWNrKTtcclxuICAgICAgICB9XHJcbiAgICAgICAgJjphY3RpdmUge1xyXG4gICAgICAgICAgYmFja2dyb3VuZDogdmFyKC0tbGlnaHRHcmV5LCAjRDlEOUQ5KTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgJi5iYXNpYyB7XHJcbiAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tYmxhY2ssIGJsYWNrKTtcclxuICAgICAgICAubWF0LW1lbnUtY29udGVudCB7XHJcbiAgICAgICAgICAubWF0LW1lbnUtaXRlbSB7XHJcbiAgICAgICAgICAgIGNvbG9yOiB2YXIoLS13aGl0ZSwgd2hpdGUpO1xyXG4gICAgICAgICAgICAmOmhvdmVyIHtcclxuICAgICAgICAgICAgICBiYWNrZ3JvdW5kOiB2YXIoLS1kYXJrV2hpdGUsICNFRUVFRUUpO1xyXG4gICAgICAgICAgICAgIGNvbG9yOiB2YXIoLS1ibGFjaywgYmxhY2spO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICAgICY6YWN0aXZlIHtcclxuICAgICAgICAgICAgICBiYWNrZ3JvdW5kOiB2YXIoLS1saWdodEdyZXksICNEOUQ5RDkpO1xyXG4gICAgICAgICAgICAgIGNvbG9yOiB2YXIoLS1ibGFjaywgYmxhY2spO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxuICBzZXRXaWR0aCgpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIC5tYXQtbWVudS1jb250ZW50IHtcclxuICAgICAgICAke3RoaXMuZ2V0U3R5bGVzRm9yVGhlbWUodGhpcy50aGVtZSl9O1xyXG4gICAgICAgIHBhZGRpbmctdG9wOiAwcHggIWltcG9ydGFudDtcclxuICAgICAgICBwYWRkaW5nLWJvdHRvbTogMHB4ICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgd2lkdGg6JHt0aGlzLndpZHRofXB4O1xyXG5cclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcbiAgc2V0RHhjTWVudU9wdGlvbnNTdHlsZShpbnB1dHM6IGFueSkge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgYm9yZGVyOiAke3RoaXMubW9kZSA9PT0gXCJvdXRsaW5lZFwiID8gXCIycHggc29saWRcIiA6IFwidHJhbnNwYXJlbnRcIn07XHJcbiAgICAgIGJvcmRlci1jb2xvcjogJHt0aGlzLnRoZW1lID09PSBcImRhcmtcIiA/IFwid2hpdGVcIiA6IFwiYmxhY2tcIn07XHJcbiAgICAgIC5tYXQtbWVudS1jb250ZW50IHtcclxuICAgICAgICAke3RoaXMuZ2V0U3R5bGVzRm9yVGhlbWUodGhpcy50aGVtZSl9O1xyXG4gICAgICAgIHBhZGRpbmctdG9wOiAwcHggIWltcG9ydGFudDtcclxuICAgICAgICBwYWRkaW5nLWJvdHRvbTogMHB4ICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgd2lkdGg6ICR7dGhpcy53aWR0aH07XHJcbiAgICAgICAgbWF4LXdpZHRoOiAke3RoaXMud2lkdGh9O1xyXG4gICAgICB9XHJcbiAgICAgIG1heC13aWR0aDogbm9uZTtcclxuICAgICAgJHt0aGlzLmNhbGN1bGF0ZVdpZHRoKGlucHV0cyl9O1xyXG4gICAgICBtaW4td2lkdGg6ICR7dGhpcy5zaXplc1tpbnB1dHMuc2l6ZV19O1xyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKTogdm9pZCB7XHJcbiAgICBpZiAodGhpcy50aGVtZSA9PT0gXCJkYXJrXCIpIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gZmFsc2U7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gdHJ1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IHRydWU7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgICBpZiAoXHJcbiAgICAgIHRoaXMuZHJvcGRvd25CdXR0b24gJiZcclxuICAgICAgdGhpcy5kcm9wZG93bkJ1dHRvbi5fZWxlbWVudFJlZiAmJlxyXG4gICAgICB0aGlzLmRyb3Bkb3duQnV0dG9uLl9lbGVtZW50UmVmLm5hdGl2ZUVsZW1lbnQgJiZcclxuICAgICAgdGhpcy5kcm9wZG93bkJ1dHRvbi5fZWxlbWVudFJlZi5uYXRpdmVFbGVtZW50Lm9mZnNldFdpZHRoXHJcbiAgICApIHtcclxuICAgICAgdGhpcy53aWR0aCA9IHRoaXMuZHJvcGRvd25CdXR0b24uX2VsZW1lbnRSZWYubmF0aXZlRWxlbWVudC5vZmZzZXRXaWR0aDtcclxuICAgIH1cclxuXHJcbiAgICB0aGlzLmhhc09wdGlvbnNPbmx5SWNvbnMoKTtcclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIHNpemVzID0ge1xyXG4gICAgc21hbGw6IFwiNjBweFwiLFxyXG4gICAgbWVkaXVtOiBcIjI0MHB4XCIsXHJcbiAgICBsYXJnZTogXCI0ODBweFwiLFxyXG4gICAgZmlsbFBhcmVudDogXCIxMDAlXCIsXHJcbiAgICBmaXRDb250ZW50OiBcInVuc2V0XCJcclxuICB9O1xyXG5cclxuICBwdWJsaWMgaXNNZW51T3BlbmVkKCkge1xyXG4gICAgdGhpcy5hcnJvd0NsYXNzID0gdGhpcy5hcnJvd0NsYXNzID09PSBcImRvd25cIiA/IFwidXBcIiA6IFwiZG93blwiO1xyXG4gICAgdGhpcy5tZW51T3BlbmVkID0gdGhpcy5tZW51T3BlbmVkID09PSBcIm9wZW5lZFwiID8gXCJjbG9zZWRcIiA6IFwib3BlbmVkXCI7XHJcbiAgfVxyXG4gIHB1YmxpYyBzZWxlY3RlZE9wdGlvbihvcHRpb246IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vblNlbGVjdE9wdGlvbi5lbWl0KG9wdGlvbi52YWx1ZSk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgaGFzT3B0aW9uc09ubHlJY29ucygpIHtcclxuICAgIGlmICh0aGlzLm9wdGlvbnMpIHtcclxuICAgICAgdGhpcy5vbmx5SGFzSWNvbnMgPSB0aGlzLm9wdGlvbnMuZXZlcnkoXHJcbiAgICAgICAgb3B0aW9uID0+IG9wdGlvbi5pY29uU3JjICYmICFvcHRpb24ubGFiZWxcclxuICAgICAgKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGNhbGN1bGF0ZVdpZHRoKGlucHV0cykge1xyXG4gICAgaWYgKGlucHV0cy5zaXplID09PSB1bmRlZmluZWQgfHwgaW5wdXRzLnNpemUgPT09IG51bGwpIHtcclxuICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICB3aWR0aDogdW5zZXQ7XHJcbiAgICAgIGA7XHJcbiAgICB9XHJcblxyXG4gICAgaWYgKGlucHV0cy5zaXplICE9PSBcImZpdENvbnRlbnRcIikge1xyXG4gICAgICByZXR1cm4gdGhpcy51dGlscy5jYWxjdWxhdGVXaWR0aCh0aGlzLnNpemVzLCBpbnB1dHMpO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgd2lkdGg6ICR7dGhpcy5zaXplc1tpbnB1dHMuc2l6ZV19O1xyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIGdldER5bmFtaWNTdHlsZShpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgICR7dGhpcy51dGlscy5nZXRNYXJnaW5zKGlucHV0cy5tYXJnaW4pfVxyXG4gICAgICBkaXNwbGF5OiBpbmxpbmUtZmxleDtcclxuICAgICAgJHt0aGlzLmNhbGN1bGF0ZVdpZHRoKGlucHV0cyl9XHJcbiAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcblxyXG4gICAgICAuaWNvbi1iZWZvcmUge1xyXG4gICAgICAgIGltZyB7XHJcbiAgICAgICAgICB3aWR0aDogMjBweDtcclxuICAgICAgICAgIGhlaWdodDogMjBweDtcclxuICAgICAgICAgIG1hcmdpbi1yaWdodDogMTBweDtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgLmljb24tYWZ0ZXIge1xyXG4gICAgICAgIGltZyB7XHJcbiAgICAgICAgICB3aWR0aDogMjBweDtcclxuICAgICAgICAgIGhlaWdodDogMjBweDtcclxuICAgICAgICAgIG1hcmdpbi1sZWZ0OiAxMHB4O1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICBvcGFjaXR5OiAxO1xyXG4gICAgICAubWVudS1idXR0b20tbGFiZWwge1xyXG4gICAgICAgIGZvbnQtc2l6ZTogMTZweDtcclxuICAgICAgICB0ZXh0LW92ZXJmbG93OiBlbGxpcHNpcztcclxuICAgICAgICBvdmVyZmxvdzogaGlkZGVuO1xyXG4gICAgICAgIHRleHQtYWxpZ246IGxlZnQ7XHJcbiAgICAgICAgbGV0dGVyLXNwYWNpbmc6IDAuNDlweDtcclxuICAgICAgICBmbGV4LWdyb3c6IDE7XHJcbiAgICAgICAgb3BhY2l0eTogMTtcclxuICAgICAgICB2ZXJ0aWNhbC1hbGlnbjogbWlkZGxlO1xyXG4gICAgICAgICR7dGhpcy5jYWxjdWxhdGVXaWR0aChpbnB1dHMpfVxyXG4gICAgICB9XHJcblxyXG4gICAgICAuZHhjLWFycm93IHtcclxuICAgICAgICB3aWR0aDogMDtcclxuICAgICAgICBoZWlnaHQ6IDA7XHJcbiAgICAgICAgYm9yZGVyLWxlZnQ6IDVweCBzb2xpZCB0cmFuc3BhcmVudDtcclxuICAgICAgICBib3JkZXItcmlnaHQ6IDVweCBzb2xpZCB0cmFuc3BhcmVudDtcclxuICAgICAgICBtYXJnaW46IDAgNHB4O1xyXG4gICAgICB9XHJcbiAgICAgIC5tYXQtYnV0dG9uIHtcclxuICAgICAgICBib3JkZXI6IDJweCBzb2xpZCBibGFjaztcclxuICAgICAgfVxyXG4gICAgICAubWF0LWJ1dHRvbi13cmFwcGVyIHtcclxuICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgICAganVzdGlmeS1jb250ZW50OiBzcGFjZS1iZXR3ZWVuO1xyXG4gICAgICAgIHdpZHRoOiAxMDAlO1xyXG4gICAgICAgICYgPiBkaXY6Zmlyc3QtY2hpbGQge1xyXG4gICAgICAgICAgb3ZlcmZsb3c6IGhpZGRlbjtcclxuICAgICAgICAgIHRleHQtb3ZlcmZsb3c6IGVsbGlwc2lzO1xyXG4gICAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgICB3aWR0aDogMTAwJTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgLmljb24tYWZ0ZXIgc3Bhbi5tYXQtYnV0dG9uLXdyYXBwZXIgPiBkaXY6Zmlyc3QtY2hpbGQge1xyXG4gICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgZmxleC1ncm93OiB1bnNldDtcclxuICAgICAgICBmbGV4LWRpcmVjdGlvbjogcm93LXJldmVyc2U7XHJcbiAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgICB3aWR0aDogMTAwJTtcclxuICAgICAgfVxyXG4gICAgICAubWF0LXNlbGVjdC1hcnJvdy13cmFwcGVyIHtcclxuICAgICAgICBkaXNwbGF5OiB0YWJsZS1jZWxsO1xyXG4gICAgICAgIHZlcnRpY2FsLWFsaWduOiBtaWRkbGU7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIC5tZW51LWJ1dHRvbS1sYWJlbC13cmFwcGVyIHtcclxuICAgICAgICAke3RoaXMuY2FsY3VsYXRlV2lkdGgoaW5wdXRzKX1cclxuICAgICAgICBtaW4taGVpZ2h0OiA0NnB4O1xyXG4gICAgICAgIHBhZGRpbmctbGVmdDogMTNweDtcclxuICAgICAgICBwYWRkaW5nLXJpZ2h0OiAxM3B4O1xyXG4gICAgICAgIGJvcmRlci1yYWRpdXM6IDJweDtcclxuICAgICAgICBkaXNwbGF5OiBpbmxpbmUtZmxleDtcclxuICAgICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG4gICAgICAgICYub25seUljb24ge1xyXG4gICAgICAgICAgd2lkdGg6IHVuc2V0ICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgICBwYWRkaW5nOiAxMHB4IDE1cHg7XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICAmLm1lbnUtb3BlbmVkIHtcclxuICAgICAgICAgIGJvcmRlci1ib3R0b20tbGVmdC1yYWRpdXM6IDBweDtcclxuICAgICAgICAgIGJvcmRlci1ib3R0b20tcmlnaHQtcmFkaXVzOiAwcHg7XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgfVxyXG4gICAgICAub3B0aW9uLm1hdC1tZW51LWl0ZW0ge1xyXG4gICAgICAgIGJhY2tncm91bmQtY29sb3I6ICNmYWJhZGE7XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG59XHJcbiJdfQ==