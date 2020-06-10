/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-dropdown/dxc-dropdown.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, Output, EventEmitter, HostBinding, ViewChild, ChangeDetectionStrategy } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
export class DxcDropdownComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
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
    ngOnInit() {
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        if (this.theme === "dark") {
            this.isLight = false;
            this.isDark = true;
        }
        else {
            this.isLight = true;
            this.isDark = false;
        }
    }
    /**
     * @return {?}
     */
    ngAfterViewChecked() {
        if (this.dropdownButton &&
            this.dropdownButton._elementRef &&
            this.dropdownButton._elementRef.nativeElement &&
            this.dropdownButton._elementRef.nativeElement.offsetWidth) {
            this.width = this.dropdownButton._elementRef.nativeElement.offsetWidth;
            this.menuOptions = `${this.setDxcMenuOptionsStyle(this.defaultInputs.getValue())}`;
            this.menuOptions = `${this.setWidth()}`;
        }
    }
    /**
     * @param {?} theme
     * @return {?}
     */
    getStylesForTheme(theme) {
        if (theme === "light") {
            return this.getStylesForLightTheme();
        }
        else {
            return this.getStylesForDarkTheme();
        }
    }
    /**
     * @param {?} theme
     * @param {?} mode
     * @return {?}
     */
    getBackgroundColorBaseOnModeAndTheme(theme, mode) {
        /** @type {?} */
        let backgroundColor = "";
        /** @type {?} */
        let borderColor = "";
        /** @type {?} */
        let color = "";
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
        return css `
      background-color: ${backgroundColor};
      border-color: ${borderColor};
      margin-top: ${mode === "outlined" ? "-2px" : "2px"};
      .mat-menu-item {
        color: ${color};
      }
    `;
    }
    /**
     * @return {?}
     */
    getStylesForDarkTheme() {
        return css `
      ${this.getBackgroundColorBaseOnModeAndTheme("dark", this.mode)}

      .mat-menu-item {
        &:hover {
          color: black;
          background: var(--darkWhite);
        }
        &:active {
          color: white;
          background: var(--darkGrey);
        }
      }
    `;
    }
    /**
     * @return {?}
     */
    getStylesForLightTheme() {
        return css `
      background-color: var(--black);
      border-bottom-left-radius: 2px;
      border-bottom-right-radius: 2px;
      border-top-left-radius: 0px;
      border-top-right-radius: 0px;
      max-width: ${this.width}px;
      border: ${this.mode === 'outlined' ? '2px solid' : 'none'};
      ${this.getBackgroundColorBaseOnModeAndTheme("light", this.mode)}
      .mat-menu-item {
        &:hover {
          background: var(--darkWhite);
          color: var(--black);
        }
        &:active {
          background: var(--lightGrey);
        }
      }
      &.basic {
        background-color: var(--black);
        .mat-menu-content {
          .mat-menu-item {
            color: var(--white);
            &:hover {
              background: var(--darkWhite);
              color: var(--black);
            }
            &:active {
              background: var(--lightGrey);
              color: var(--black);
            }
          }
        }
      }
    `;
    }
    /**
     * @return {?}
     */
    setWidth() {
        return css `
      .mat-menu-content {
        ${this.getStylesForTheme(this.theme)};
        padding-top: 0px;
        padding-bottom: 0px;
        width:${this.width}px;

      }
    `;
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    setDxcMenuOptionsStyle(inputs) {
        return css `
      border: ${this.mode === "outlined" ? "2px solid" : "transparent"};
      border-color: ${this.theme === "dark" ? "white" : "black"};
      .mat-menu-content {
        ${this.getStylesForTheme(this.theme)};
        padding-top: 0px;
        padding-bottom: 0px;
        width: ${this.width};
        max-width: ${this.width};
      }
      max-width: none;
      ${this.calculateWidth(inputs)};
      min-width: ${this.sizes[inputs.size]};
    `;
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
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
        const inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        (result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(Object.assign({}, this.defaultInputs.getValue(), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @return {?}
     */
    isMenuOpened() {
        this.arrowClass = this.arrowClass === "down" ? "up" : "down";
        this.menuOpened = this.menuOpened === "opened" ? "closed" : "opened";
    }
    /**
     * @param {?} option
     * @return {?}
     */
    selectedOption(option) {
        this.selectOption.emit(option.value);
    }
    /**
     * @return {?}
     */
    hasOptionsOnlyIcons() {
        if (this.options) {
            this.onlyHasIcons = this.options.every((/**
             * @param {?} option
             * @return {?}
             */
            option => option.iconSrc && !option.label));
        }
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    calculateWidth(inputs) {
        if (inputs.size === undefined || inputs.size === null) {
            return css `
        width: unset;
      `;
        }
        if (inputs.size !== "fitContent") {
            return this.utils.calculateWidth(this.sizes, inputs);
        }
        return css `
      width: ${this.sizes[inputs.size]};
    `;
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      ${this.utils.getMargins(inputs.margin)}
      display: inline-flex;
      ${this.calculateWidth(inputs)}
      align-items: center;

      .icon-before {
        img {
          width: 20px;
          height: 20px;
          margin-right: 10px;
        }
      }
      .icon-after {
        img {
          width: 20px;
          height: 20px;
          margin-left: 10px;
        }
      }
      opacity: 1;
      .menu-buttom-label {
        font-size: 16px;
        text-overflow: ellipsis;
        overflow: hidden;
        text-align: left;
        letter-spacing: 0.49px;
        flex-grow: 1;
        opacity: 1;
        vertical-align: middle;
        ${this.calculateWidth(inputs)}
      }

      .dxc-arrow {
        width: 0;
        height: 0;
        border-left: 5px solid transparent;
        border-right: 5px solid transparent;
        margin: 0 4px;
      }
      .mat-button {
        border: 2px solid black;
      }
      .mat-button-wrapper {
        display: flex;
        align-items: center;
        justify-content: space-between;
        width: 100%;
        & > div:first-child {
          overflow: hidden;
          text-overflow: ellipsis;
          align-items: center;
          display: flex;
          width: 100%;
        }
      }
      .icon-after span.mat-button-wrapper > div:first-child {
        display: flex;
        flex-grow: unset;
        flex-direction: row-reverse;
        align-items: center;
        width: 100%;
      }
      .mat-select-arrow-wrapper {
        display: table-cell;
        vertical-align: middle;
      }

      .menu-buttom-label-wrapper {
        ${this.calculateWidth(inputs)}
        min-height: 46px;
        padding-left: 13px;
        padding-right: 13px;
        border-radius: 2px;
        display: inline-flex;
        ${this.utils.getMargins(inputs.margin)}
        &.onlyIcon {
          width: unset !important;
          padding: 10px 15px;
        }

        &.menu-opened {
          border-bottom-left-radius: 0px;
          border-bottom-right-radius: 0px;
        }

      }
      .option.mat-menu-item {
        background-color: #fabada;
      }
    `;
    }
}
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
DxcDropdownComponent.ctorParameters = () => [
    { type: CssUtils }
];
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWRyb3Bkb3duLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL0BkaWFhcy9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtZHJvcGRvd24vZHhjLWRyb3Bkb3duLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBQ1QsS0FBSyxFQUNMLE1BQU0sRUFDTixZQUFZLEVBQ1osV0FBVyxFQUdYLFNBQVMsRUFFVCx1QkFBdUIsRUFDeEIsTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFhcEMsTUFBTSxPQUFPLG9CQUFvQjs7OztJQThDL0IsWUFBb0IsS0FBZTtRQUFmLFVBQUssR0FBTCxLQUFLLENBQVU7UUE1Q0gsWUFBTyxHQUFZLElBQUksQ0FBQztRQUN6QixXQUFNLEdBQVksS0FBSyxDQUFDO1FBRXZDLFVBQUssR0FBVyxPQUFPLENBQUM7UUFFeEIsa0JBQWEsR0FBWSxLQUFLLENBQUM7UUFFL0IsaUJBQVksR0FBVyxRQUFRLENBQUM7UUFDaEMsd0JBQW1CLEdBQVcsUUFBUSxDQUFDO1FBQ3ZDLFNBQUksR0FBVyxPQUFPLENBQUM7UUFJdkIsY0FBUyxHQUFZLElBQUksQ0FBQztRQUcxQixVQUFLLEdBQVcsRUFBRSxDQUFDO1FBQ2xCLGlCQUFZLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7UUFNM0Usa0JBQWEsR0FBRyxJQUFJLGVBQWUsQ0FBTTtZQUN2QyxLQUFLLEVBQUUsT0FBTztZQUNkLE9BQU8sRUFBRSxJQUFJO1lBQ2IsYUFBYSxFQUFFLEtBQUs7WUFDcEIsSUFBSSxFQUFFLElBQUk7WUFDVixZQUFZLEVBQUUsUUFBUTtZQUN0QixtQkFBbUIsRUFBRSxRQUFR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a0NBQ0wsS0FBSzttQkFDTCxLQUFLO3FCQUNMLEtBQUs7bUJBQ0wsS0FBSzt3QkFFTCxLQUFLO3NCQUVMLEtBQUs7b0JBQ0wsS0FBSzsyQkFDTCxNQUFNOzZCQUVOLFNBQVMsU0FBQyxnQkFBZ0IsRUFBRSxFQUFFLE1BQU0sRUFBRSxJQUFJLEVBQUU7Ozs7SUFwQjdDLHlDQUFnQzs7SUFDaEMsdUNBQXdEOztJQUN4RCxzQ0FBdUQ7O0lBRXZELHFDQUF3Qzs7SUFDeEMsdUNBQTRFOztJQUM1RSw2Q0FBK0M7O0lBQy9DLG9DQUE2Qjs7SUFDN0IsNENBQWdEOztJQUNoRCxtREFBdUQ7O0lBQ3ZELG9DQUF1Qzs7SUFDdkMsc0NBQTRCOztJQUM1QixvQ0FBMEI7O0lBRTFCLHlDQUEwQzs7SUFFMUMsdUNBQWdDOztJQUNoQyxxQ0FBbUM7O0lBQ25DLDRDQUEyRTs7SUFFM0UsOENBQThEOztJQUU5RCwyQ0FBb0I7O0lBRXBCLDZDQWNHOztJQUVILDRDQUE2Qjs7SUFDN0IsMENBQW1DOztJQUNuQywwQ0FBcUM7Ozs7O0lBRXJDLHFDQUEyQjs7SUFpTDNCLHFDQU1FOzs7OztJQXRMVSxxQ0FBdUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBJbnB1dCxcclxuICBPdXRwdXQsXHJcbiAgRXZlbnRFbWl0dGVyLFxyXG4gIEhvc3RCaW5kaW5nLFxyXG4gIE9uQ2hhbmdlcyxcclxuICBTaW1wbGVDaGFuZ2VzLFxyXG4gIFZpZXdDaGlsZCxcclxuICBBZnRlclZpZXdDaGVja2VkLFxyXG4gIENoYW5nZURldGVjdGlvblN0cmF0ZWd5XHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tIFwiLi4vdXRpbHNcIjtcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1kcm9wZG93blwiLFxyXG4gIGNoYW5nZURldGVjdGlvbjogQ2hhbmdlRGV0ZWN0aW9uU3RyYXRlZ3kuT25QdXNoLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLWRyb3Bkb3duLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgc3R5bGVVcmxzOiBbXHJcbiAgICBcIi4vZHhjLWRyb3Bkb3duLmNvbXBvbmVudC5zY3NzXCIsXHJcbiAgICBcIi4vZHhjLWxpZ2h0LWRyb3Bkb3duLnNjc3NcIixcclxuICAgIFwiLi9keGMtZGFyay1kcm9wZG93bi5zY3NzXCJcclxuICBdLFxyXG4gIHByb3ZpZGVyczogW0Nzc1V0aWxzXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjRHJvcGRvd25Db21wb25lbnQgaW1wbGVtZW50cyBPbkNoYW5nZXMsIEFmdGVyVmlld0NoZWNrZWQge1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5keGMtbGlnaHRcIikgaXNMaWdodDogYm9vbGVhbiA9IHRydWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuZHhjLWRhcmtcIikgaXNEYXJrOiBib29sZWFuID0gZmFsc2U7XHJcblxyXG4gIEBJbnB1dCgpIHB1YmxpYyB0aGVtZTogc3RyaW5nID0gXCJsaWdodFwiO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBvcHRpb25zOiB7IGxhYmVsPzogc3RyaW5nOyB2YWx1ZTogYW55OyBpY29uU3JjPzogc3RyaW5nIH1bXTtcclxuICBASW5wdXQoKSBwdWJsaWMgZGlzYWJsZVJpcHBsZTogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBuYW1lOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIGljb25Qb3NpdGlvbjogc3RyaW5nID0gXCJiZWZvcmVcIjtcclxuICBASW5wdXQoKSBwdWJsaWMgb3B0aW9uc0ljb25Qb3NpdGlvbjogc3RyaW5nID0gXCJiZWZvcmVcIjtcclxuICBASW5wdXQoKSBwdWJsaWMgbW9kZTogc3RyaW5nID0gXCJiYXNpY1wiO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBtYXJnaW46IGFueTtcclxuICBASW5wdXQoKSBwdWJsaWMgc2l6ZTogYW55O1xyXG5cclxuICBASW5wdXQoKSBwdWJsaWMgc2hvd0NhcmV0OiBib29sZWFuID0gdHJ1ZTtcclxuXHJcbiAgQElucHV0KCkgcHVibGljIGljb25TcmM6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgbGFiZWw6IHN0cmluZyA9IFwiXCI7XHJcbiAgQE91dHB1dCgpIHB1YmxpYyBzZWxlY3RPcHRpb246IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcblxyXG4gIEBWaWV3Q2hpbGQoXCJkcm9wZG93bkJ1dHRvblwiLCB7IHN0YXRpYzogdHJ1ZSB9KSBkcm9wZG93bkJ1dHRvbjtcclxuXHJcbiAgbWVudU9wdGlvbnM6IHN0cmluZztcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICB0aGVtZTogXCJsaWdodFwiLFxyXG4gICAgb3B0aW9uczogbnVsbCxcclxuICAgIGRpc2FibGVSaXBwbGU6IGZhbHNlLFxyXG4gICAgbmFtZTogbnVsbCxcclxuICAgIGljb25Qb3NpdGlvbjogXCJiZWZvcmVcIixcclxuICAgIG9wdGlvbnNJY29uUG9zaXRpb246IFwiYmVmb3JlXCIsXHJcbiAgICBtb2RlOiBcImJhc2ljXCIsXHJcbiAgICBzaG93Q2FyZXQ6IHRydWUsXHJcbiAgICBpY29uU3JjOiBudWxsLFxyXG4gICAgbGFiZWw6IG51bGwsXHJcbiAgICBtYXJnaW46IG51bGwsXHJcbiAgICBwYWRkaW5nOiBudWxsLFxyXG4gICAgc2l6ZTogXCJmaXRDb250ZW50XCJcclxuICB9KTtcclxuXHJcbiAgcHVibGljIG9ubHlIYXNJY29uczogYm9vbGVhbjtcclxuICBwdWJsaWMgYXJyb3dDbGFzczogc3RyaW5nID0gXCJkb3duXCI7XHJcbiAgcHVibGljIG1lbnVPcGVuZWQ6IHN0cmluZyA9IFwiY2xvc2VkXCI7XHJcblxyXG4gIHByaXZhdGUgd2lkdGg6IHN0cmluZyA9IFwiXCI7XHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSB1dGlsczogQ3NzVXRpbHMpIHt9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICAgIGlmICh0aGlzLnRoZW1lID09PSBcImRhcmtcIikge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSBmYWxzZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSBmYWxzZTtcclxuICAgIH1cclxuICB9XHJcbiAgbmdBZnRlclZpZXdDaGVja2VkKCkge1xyXG4gICAgaWYgKFxyXG4gICAgICB0aGlzLmRyb3Bkb3duQnV0dG9uICYmXHJcbiAgICAgIHRoaXMuZHJvcGRvd25CdXR0b24uX2VsZW1lbnRSZWYgJiZcclxuICAgICAgdGhpcy5kcm9wZG93bkJ1dHRvbi5fZWxlbWVudFJlZi5uYXRpdmVFbGVtZW50ICYmXHJcbiAgICAgIHRoaXMuZHJvcGRvd25CdXR0b24uX2VsZW1lbnRSZWYubmF0aXZlRWxlbWVudC5vZmZzZXRXaWR0aFxyXG4gICAgKSB7XHJcbiAgICAgIHRoaXMud2lkdGggPSB0aGlzLmRyb3Bkb3duQnV0dG9uLl9lbGVtZW50UmVmLm5hdGl2ZUVsZW1lbnQub2Zmc2V0V2lkdGg7XHJcblxyXG4gICAgICB0aGlzLm1lbnVPcHRpb25zID0gYCR7dGhpcy5zZXREeGNNZW51T3B0aW9uc1N0eWxlKFxyXG4gICAgICAgIHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpXHJcbiAgICAgICl9YDtcclxuICAgICAgdGhpcy5tZW51T3B0aW9ucyA9IGAke3RoaXMuc2V0V2lkdGgoKX1gO1xyXG4gICAgfVxyXG4gIH1cclxuICBnZXRTdHlsZXNGb3JUaGVtZSh0aGVtZSkge1xyXG4gICAgaWYgKHRoZW1lID09PSBcImxpZ2h0XCIpIHtcclxuICAgICAgcmV0dXJuIHRoaXMuZ2V0U3R5bGVzRm9yTGlnaHRUaGVtZSgpO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgcmV0dXJuIHRoaXMuZ2V0U3R5bGVzRm9yRGFya1RoZW1lKCk7XHJcbiAgICB9XHJcbiAgfVxyXG4gIGdldEJhY2tncm91bmRDb2xvckJhc2VPbk1vZGVBbmRUaGVtZSh0aGVtZSwgbW9kZSkge1xyXG4gICAgbGV0IGJhY2tncm91bmRDb2xvciA9IFwiXCI7XHJcbiAgICBsZXQgYm9yZGVyQ29sb3IgPSBcIlwiO1xyXG4gICAgbGV0IGNvbG9yID0gXCJcIjtcclxuICAgIGlmICh0aGVtZSA9PT0gXCJsaWdodFwiICYmIG1vZGUgPT09IFwib3V0bGluZWRcIikge1xyXG4gICAgICBiYWNrZ3JvdW5kQ29sb3IgPSBcInZhcigtLXdoaXRlKVwiO1xyXG4gICAgICBib3JkZXJDb2xvciA9IFwidmFyKC0tYmxhY2spXCI7XHJcbiAgICAgIGNvbG9yID0gXCJ2YXIoLS1ibGFjaylcIjtcclxuICAgIH0gZWxzZSBpZiAodGhlbWUgPT09IFwibGlnaHRcIiAmJiBtb2RlID09PSBcImJhc2ljXCIpIHtcclxuICAgICAgYmFja2dyb3VuZENvbG9yID0gXCJ2YXIoLS1ibGFjaylcIjtcclxuICAgICAgYm9yZGVyQ29sb3IgPSBcInZhcigtLXdoaXRlKVwiO1xyXG4gICAgICBjb2xvciA9IFwidmFyKC0td2hpdGUpXCI7XHJcbiAgICB9IGVsc2UgaWYgKHRoZW1lID09PSBcImRhcmtcIiAmJiBtb2RlID09PSBcIm91dGxpbmVkXCIpIHtcclxuICAgICAgYmFja2dyb3VuZENvbG9yID0gXCJ2YXIoLS1ibGFjaylcIjtcclxuICAgICAgYm9yZGVyQ29sb3IgPSBcInZhcigtLXdoaXRlKVwiO1xyXG4gICAgICBjb2xvciA9IFwidmFyKC0td2hpdGUpXCI7XHJcbiAgICB9IGVsc2UgaWYgKHRoZW1lID09PSBcImRhcmtcIiAmJiBtb2RlID09PSBcImJhc2ljXCIpIHtcclxuICAgICAgYmFja2dyb3VuZENvbG9yID0gXCJ2YXIoLS13aGl0ZSlcIjtcclxuICAgICAgYm9yZGVyQ29sb3IgPSBcInZhcigtLXdoaXRlKVwiO1xyXG4gICAgICBjb2xvciA9IFwidmFyKC0tYmxhY2spXCI7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICBiYWNrZ3JvdW5kQ29sb3IgPSBcInZhcigtLXdoaXRlKVwiO1xyXG4gICAgICBib3JkZXJDb2xvciA9IFwidmFyKC0tYmxhY2spXCI7XHJcbiAgICAgIGNvbG9yID0gXCJ2YXIoLS1ibGFjaylcIjtcclxuICAgIH1cclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIGJhY2tncm91bmQtY29sb3I6ICR7YmFja2dyb3VuZENvbG9yfTtcclxuICAgICAgYm9yZGVyLWNvbG9yOiAke2JvcmRlckNvbG9yfTtcclxuICAgICAgbWFyZ2luLXRvcDogJHttb2RlID09PSBcIm91dGxpbmVkXCIgPyBcIi0ycHhcIiA6IFwiMnB4XCJ9O1xyXG4gICAgICAubWF0LW1lbnUtaXRlbSB7XHJcbiAgICAgICAgY29sb3I6ICR7Y29sb3J9O1xyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxuICBnZXRTdHlsZXNGb3JEYXJrVGhlbWUoKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICAke3RoaXMuZ2V0QmFja2dyb3VuZENvbG9yQmFzZU9uTW9kZUFuZFRoZW1lKFwiZGFya1wiLCB0aGlzLm1vZGUpfVxyXG5cclxuICAgICAgLm1hdC1tZW51LWl0ZW0ge1xyXG4gICAgICAgICY6aG92ZXIge1xyXG4gICAgICAgICAgY29sb3I6IGJsYWNrO1xyXG4gICAgICAgICAgYmFja2dyb3VuZDogdmFyKC0tZGFya1doaXRlKTtcclxuICAgICAgICB9XHJcbiAgICAgICAgJjphY3RpdmUge1xyXG4gICAgICAgICAgY29sb3I6IHdoaXRlO1xyXG4gICAgICAgICAgYmFja2dyb3VuZDogdmFyKC0tZGFya0dyZXkpO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIGdldFN0eWxlc0ZvckxpZ2h0VGhlbWUoKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1ibGFjayk7XHJcbiAgICAgIGJvcmRlci1ib3R0b20tbGVmdC1yYWRpdXM6IDJweDtcclxuICAgICAgYm9yZGVyLWJvdHRvbS1yaWdodC1yYWRpdXM6IDJweDtcclxuICAgICAgYm9yZGVyLXRvcC1sZWZ0LXJhZGl1czogMHB4O1xyXG4gICAgICBib3JkZXItdG9wLXJpZ2h0LXJhZGl1czogMHB4O1xyXG4gICAgICBtYXgtd2lkdGg6ICR7dGhpcy53aWR0aH1weDtcclxuICAgICAgYm9yZGVyOiAke3RoaXMubW9kZSA9PT0gJ291dGxpbmVkJz8gJzJweCBzb2xpZCc6ICdub25lJ307XHJcbiAgICAgICR7dGhpcy5nZXRCYWNrZ3JvdW5kQ29sb3JCYXNlT25Nb2RlQW5kVGhlbWUoXCJsaWdodFwiLCB0aGlzLm1vZGUpfVxyXG4gICAgICAubWF0LW1lbnUtaXRlbSB7XHJcbiAgICAgICAgJjpob3ZlciB7XHJcbiAgICAgICAgICBiYWNrZ3JvdW5kOiB2YXIoLS1kYXJrV2hpdGUpO1xyXG4gICAgICAgICAgY29sb3I6IHZhcigtLWJsYWNrKTtcclxuICAgICAgICB9XHJcbiAgICAgICAgJjphY3RpdmUge1xyXG4gICAgICAgICAgYmFja2dyb3VuZDogdmFyKC0tbGlnaHRHcmV5KTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgJi5iYXNpYyB7XHJcbiAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tYmxhY2spO1xyXG4gICAgICAgIC5tYXQtbWVudS1jb250ZW50IHtcclxuICAgICAgICAgIC5tYXQtbWVudS1pdGVtIHtcclxuICAgICAgICAgICAgY29sb3I6IHZhcigtLXdoaXRlKTtcclxuICAgICAgICAgICAgJjpob3ZlciB7XHJcbiAgICAgICAgICAgICAgYmFja2dyb3VuZDogdmFyKC0tZGFya1doaXRlKTtcclxuICAgICAgICAgICAgICBjb2xvcjogdmFyKC0tYmxhY2spO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICAgICY6YWN0aXZlIHtcclxuICAgICAgICAgICAgICBiYWNrZ3JvdW5kOiB2YXIoLS1saWdodEdyZXkpO1xyXG4gICAgICAgICAgICAgIGNvbG9yOiB2YXIoLS1ibGFjayk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG4gIHNldFdpZHRoKCkge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgLm1hdC1tZW51LWNvbnRlbnQge1xyXG4gICAgICAgICR7dGhpcy5nZXRTdHlsZXNGb3JUaGVtZSh0aGlzLnRoZW1lKX07XHJcbiAgICAgICAgcGFkZGluZy10b3A6IDBweDtcclxuICAgICAgICBwYWRkaW5nLWJvdHRvbTogMHB4O1xyXG4gICAgICAgIHdpZHRoOiR7dGhpcy53aWR0aH1weDtcclxuXHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG4gIHNldER4Y01lbnVPcHRpb25zU3R5bGUoaW5wdXRzOiBhbnkpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIGJvcmRlcjogJHt0aGlzLm1vZGUgPT09IFwib3V0bGluZWRcIiA/IFwiMnB4IHNvbGlkXCIgOiBcInRyYW5zcGFyZW50XCJ9O1xyXG4gICAgICBib3JkZXItY29sb3I6ICR7dGhpcy50aGVtZSA9PT0gXCJkYXJrXCIgPyBcIndoaXRlXCIgOiBcImJsYWNrXCJ9O1xyXG4gICAgICAubWF0LW1lbnUtY29udGVudCB7XHJcbiAgICAgICAgJHt0aGlzLmdldFN0eWxlc0ZvclRoZW1lKHRoaXMudGhlbWUpfTtcclxuICAgICAgICBwYWRkaW5nLXRvcDogMHB4O1xyXG4gICAgICAgIHBhZGRpbmctYm90dG9tOiAwcHg7XHJcbiAgICAgICAgd2lkdGg6ICR7dGhpcy53aWR0aH07XHJcbiAgICAgICAgbWF4LXdpZHRoOiAke3RoaXMud2lkdGh9O1xyXG4gICAgICB9XHJcbiAgICAgIG1heC13aWR0aDogbm9uZTtcclxuICAgICAgJHt0aGlzLmNhbGN1bGF0ZVdpZHRoKGlucHV0cyl9O1xyXG4gICAgICBtaW4td2lkdGg6ICR7dGhpcy5zaXplc1tpbnB1dHMuc2l6ZV19O1xyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKTogdm9pZCB7XHJcbiAgICBpZiAodGhpcy50aGVtZSA9PT0gXCJkYXJrXCIpIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gZmFsc2U7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gdHJ1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IHRydWU7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgICBpZiAoXHJcbiAgICAgIHRoaXMuZHJvcGRvd25CdXR0b24gJiZcclxuICAgICAgdGhpcy5kcm9wZG93bkJ1dHRvbi5fZWxlbWVudFJlZiAmJlxyXG4gICAgICB0aGlzLmRyb3Bkb3duQnV0dG9uLl9lbGVtZW50UmVmLm5hdGl2ZUVsZW1lbnQgJiZcclxuICAgICAgdGhpcy5kcm9wZG93bkJ1dHRvbi5fZWxlbWVudFJlZi5uYXRpdmVFbGVtZW50Lm9mZnNldFdpZHRoXHJcbiAgICApIHtcclxuICAgICAgdGhpcy53aWR0aCA9IHRoaXMuZHJvcGRvd25CdXR0b24uX2VsZW1lbnRSZWYubmF0aXZlRWxlbWVudC5vZmZzZXRXaWR0aDtcclxuICAgIH1cclxuXHJcbiAgICB0aGlzLmhhc09wdGlvbnNPbmx5SWNvbnMoKTtcclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIHNpemVzID0ge1xyXG4gICAgc21hbGw6IFwiNjBweFwiLFxyXG4gICAgbWVkaXVtOiBcIjI0MHB4XCIsXHJcbiAgICBsYXJnZTogXCI0ODBweFwiLFxyXG4gICAgZmlsbFBhcmVudDogXCIxMDAlXCIsXHJcbiAgICBmaXRDb250ZW50OiBcInVuc2V0XCJcclxuICB9O1xyXG5cclxuICBwdWJsaWMgaXNNZW51T3BlbmVkKCkge1xyXG4gICAgdGhpcy5hcnJvd0NsYXNzID0gdGhpcy5hcnJvd0NsYXNzID09PSBcImRvd25cIiA/IFwidXBcIiA6IFwiZG93blwiO1xyXG4gICAgdGhpcy5tZW51T3BlbmVkID0gdGhpcy5tZW51T3BlbmVkID09PSBcIm9wZW5lZFwiID8gXCJjbG9zZWRcIiA6IFwib3BlbmVkXCI7XHJcbiAgfVxyXG4gIHB1YmxpYyBzZWxlY3RlZE9wdGlvbihvcHRpb246IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5zZWxlY3RPcHRpb24uZW1pdChvcHRpb24udmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIGhhc09wdGlvbnNPbmx5SWNvbnMoKSB7XHJcbiAgICBpZiAodGhpcy5vcHRpb25zKSB7XHJcbiAgICAgIHRoaXMub25seUhhc0ljb25zID0gdGhpcy5vcHRpb25zLmV2ZXJ5KFxyXG4gICAgICAgIG9wdGlvbiA9PiBvcHRpb24uaWNvblNyYyAmJiAhb3B0aW9uLmxhYmVsXHJcbiAgICAgICk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBjYWxjdWxhdGVXaWR0aChpbnB1dHMpIHtcclxuICAgIGlmIChpbnB1dHMuc2l6ZSA9PT0gdW5kZWZpbmVkIHx8IGlucHV0cy5zaXplID09PSBudWxsKSB7XHJcbiAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgd2lkdGg6IHVuc2V0O1xyXG4gICAgICBgO1xyXG4gICAgfVxyXG5cclxuICAgIGlmIChpbnB1dHMuc2l6ZSAhPT0gXCJmaXRDb250ZW50XCIpIHtcclxuICAgICAgcmV0dXJuIHRoaXMudXRpbHMuY2FsY3VsYXRlV2lkdGgodGhpcy5zaXplcywgaW5wdXRzKTtcclxuICAgIH1cclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIHdpZHRoOiAke3RoaXMuc2l6ZXNbaW5wdXRzLnNpemVdfTtcclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICAke3RoaXMudXRpbHMuZ2V0TWFyZ2lucyhpbnB1dHMubWFyZ2luKX1cclxuICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICAgICR7dGhpcy5jYWxjdWxhdGVXaWR0aChpbnB1dHMpfVxyXG4gICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG5cclxuICAgICAgLmljb24tYmVmb3JlIHtcclxuICAgICAgICBpbWcge1xyXG4gICAgICAgICAgd2lkdGg6IDIwcHg7XHJcbiAgICAgICAgICBoZWlnaHQ6IDIwcHg7XHJcbiAgICAgICAgICBtYXJnaW4tcmlnaHQ6IDEwcHg7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIC5pY29uLWFmdGVyIHtcclxuICAgICAgICBpbWcge1xyXG4gICAgICAgICAgd2lkdGg6IDIwcHg7XHJcbiAgICAgICAgICBoZWlnaHQ6IDIwcHg7XHJcbiAgICAgICAgICBtYXJnaW4tbGVmdDogMTBweDtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgb3BhY2l0eTogMTtcclxuICAgICAgLm1lbnUtYnV0dG9tLWxhYmVsIHtcclxuICAgICAgICBmb250LXNpemU6IDE2cHg7XHJcbiAgICAgICAgdGV4dC1vdmVyZmxvdzogZWxsaXBzaXM7XHJcbiAgICAgICAgb3ZlcmZsb3c6IGhpZGRlbjtcclxuICAgICAgICB0ZXh0LWFsaWduOiBsZWZ0O1xyXG4gICAgICAgIGxldHRlci1zcGFjaW5nOiAwLjQ5cHg7XHJcbiAgICAgICAgZmxleC1ncm93OiAxO1xyXG4gICAgICAgIG9wYWNpdHk6IDE7XHJcbiAgICAgICAgdmVydGljYWwtYWxpZ246IG1pZGRsZTtcclxuICAgICAgICAke3RoaXMuY2FsY3VsYXRlV2lkdGgoaW5wdXRzKX1cclxuICAgICAgfVxyXG5cclxuICAgICAgLmR4Yy1hcnJvdyB7XHJcbiAgICAgICAgd2lkdGg6IDA7XHJcbiAgICAgICAgaGVpZ2h0OiAwO1xyXG4gICAgICAgIGJvcmRlci1sZWZ0OiA1cHggc29saWQgdHJhbnNwYXJlbnQ7XHJcbiAgICAgICAgYm9yZGVyLXJpZ2h0OiA1cHggc29saWQgdHJhbnNwYXJlbnQ7XHJcbiAgICAgICAgbWFyZ2luOiAwIDRweDtcclxuICAgICAgfVxyXG4gICAgICAubWF0LWJ1dHRvbiB7XHJcbiAgICAgICAgYm9yZGVyOiAycHggc29saWQgYmxhY2s7XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1idXR0b24td3JhcHBlciB7XHJcbiAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG4gICAgICAgIGp1c3RpZnktY29udGVudDogc3BhY2UtYmV0d2VlbjtcclxuICAgICAgICB3aWR0aDogMTAwJTtcclxuICAgICAgICAmID4gZGl2OmZpcnN0LWNoaWxkIHtcclxuICAgICAgICAgIG92ZXJmbG93OiBoaWRkZW47XHJcbiAgICAgICAgICB0ZXh0LW92ZXJmbG93OiBlbGxpcHNpcztcclxuICAgICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgICAgd2lkdGg6IDEwMCU7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIC5pY29uLWFmdGVyIHNwYW4ubWF0LWJ1dHRvbi13cmFwcGVyID4gZGl2OmZpcnN0LWNoaWxkIHtcclxuICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgIGZsZXgtZ3JvdzogdW5zZXQ7XHJcbiAgICAgICAgZmxleC1kaXJlY3Rpb246IHJvdy1yZXZlcnNlO1xyXG4gICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgICAgd2lkdGg6IDEwMCU7XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1zZWxlY3QtYXJyb3ctd3JhcHBlciB7XHJcbiAgICAgICAgZGlzcGxheTogdGFibGUtY2VsbDtcclxuICAgICAgICB2ZXJ0aWNhbC1hbGlnbjogbWlkZGxlO1xyXG4gICAgICB9XHJcblxyXG4gICAgICAubWVudS1idXR0b20tbGFiZWwtd3JhcHBlciB7XHJcbiAgICAgICAgJHt0aGlzLmNhbGN1bGF0ZVdpZHRoKGlucHV0cyl9XHJcbiAgICAgICAgbWluLWhlaWdodDogNDZweDtcclxuICAgICAgICBwYWRkaW5nLWxlZnQ6IDEzcHg7XHJcbiAgICAgICAgcGFkZGluZy1yaWdodDogMTNweDtcclxuICAgICAgICBib3JkZXItcmFkaXVzOiAycHg7XHJcbiAgICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICAgICAgJHt0aGlzLnV0aWxzLmdldE1hcmdpbnMoaW5wdXRzLm1hcmdpbil9XHJcbiAgICAgICAgJi5vbmx5SWNvbiB7XHJcbiAgICAgICAgICB3aWR0aDogdW5zZXQgIWltcG9ydGFudDtcclxuICAgICAgICAgIHBhZGRpbmc6IDEwcHggMTVweDtcclxuICAgICAgICB9XHJcblxyXG4gICAgICAgICYubWVudS1vcGVuZWQge1xyXG4gICAgICAgICAgYm9yZGVyLWJvdHRvbS1sZWZ0LXJhZGl1czogMHB4O1xyXG4gICAgICAgICAgYm9yZGVyLWJvdHRvbS1yaWdodC1yYWRpdXM6IDBweDtcclxuICAgICAgICB9XHJcblxyXG4gICAgICB9XHJcbiAgICAgIC5vcHRpb24ubWF0LW1lbnUtaXRlbSB7XHJcbiAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogI2ZhYmFkYTtcclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcbn1cclxuIl19