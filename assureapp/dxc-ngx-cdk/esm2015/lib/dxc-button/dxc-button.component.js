/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-button/dxc-button.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, HostBinding, Output, EventEmitter } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
export class DxcButtonComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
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
    ngOnChanges(changes) {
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
     * @param {?} $event
     * @return {?}
     */
    onClickHandler($event) {
        this.onClick.emit($event);
    }
    /**
     * @param {?} size
     * @return {?}
     */
    setPadding(size) {
        if (size === "small") {
            return css `
        padding: 11px;
        min-width: calc(100% - 22px);
      `;
        }
        return css `
      padding: 12px 30px;
      min-width: unset;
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
      vertical-align: middle;
      ${this.utils.calculateWidth(this.sizes, inputs)}
      button.mat-raised-button,
      button.mat-button,
      button.mat-stroked-button,
      button.mat-flat-button {
        ${this.setPadding(inputs.size)}
        border-radius: 4px;
        width: 100%;
        min-height: 43px;
        line-height: 19px;
        font-size: 14px;
        font-weight: 500;
        white-space: normal;
        letter-spacing: 1px;
        img {
          height: 15px;
          width: 15px;
          z-index: 20;
        }
        .mat-ripple-element {
          transition-duration: 200ms !important;
          transition: opacity, transform 200ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;
        }
        span.mat-button-wrapper {
          text-transform: uppercase;
          display: flex;
          align-items: center;
          justify-content: center;

          & > span {
            display: block;
            width: 100%;
            z-index: 20;
            white-space: normal;
            overflow: hidden;
            text-overflow: ellipsis;
            text-align: center;
          }
          .icon-before {
            margin-right: 10px;
          }
          .icon-after {
            margin-left: 10px;
          }

          mat-icon {
            font-size: 20px;
            width: auto;
            height: auto;
            margin-bottom: -2.5px;
            margin-top: -2.5px;
          }

          i {
            font-size: 18px;
            margin-bottom: -2.5px;
            margin-top: -2.5px;
          }

          mat-icon:first-child,
          i:first-child {
            margin-right: 6px;

            &:last-child {
              margin-right: 6px;
              margin-left: 6px;
            }
          }

          span + mat-icon,
          span + i {
            margin-left: 6px;
          }
        }

        &:attr(disabled) {
          cursor: not-allowed;
        }

        &:disabled {
          cursor: not-allowed;
          opacity: 0.5;
        }
      }

      button.mat-stroked-button {
        padding: 10px 28px;
      }
    `;
    }
}
DxcButtonComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-button",
                template: "<button type=\"button\"\r\n  *ngIf=\"mode !== 'raised' && mode !== 'outlined' && mode !== 'flat'\"\r\n  mat-button\r\n  [disabled]=\"disabled\"\r\n  (click)=\"onClickHandler($event)\"\r\n>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition === 'before'\"\r\n    class=\"icon-before \"\r\n  />\r\n  <span *ngIf=\"label\">{{ label }}</span>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition !== 'before'\"\r\n    class=\" icon-after\"\r\n  />\r\n</button>\r\n<button type=\"button\"\r\n  *ngIf=\"mode === 'raised'\"\r\n  mat-raised-button\r\n  [disabled]=\"disabled\"\r\n  (click)=\"onClickHandler($event)\"\r\n>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition === 'before'\"\r\n    class=\"icon-before\"\r\n  />\r\n  <span *ngIf=\"label\">{{ label }}</span>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition !== 'before'\"\r\n    class=\"icon-after\"\r\n  />\r\n</button>\r\n<button type=\"button\"\r\n  *ngIf=\"mode === 'outlined'\"\r\n  mat-stroked-button\r\n  [disabled]=\"disabled\"\r\n  (click)=\"onClickHandler($event)\"\r\n>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition === 'before'\"\r\n    class=\"icon-before\"\r\n  />\r\n  <span *ngIf=\"label\">{{ label }}</span>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition !== 'before'\"\r\n    class=\"icon-after\"\r\n  />\r\n</button>\r\n<button type=\"button\"\r\n  (click)=\"onClickHandler($event)\"\r\n  *ngIf=\"mode === 'flat'\"\r\n  mat-flat-button\r\n  [disabled]=\"disabled\"\r\n>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition === 'before'\"\r\n    class=\"icon-before \"\r\n  />\r\n  <span *ngIf=\"label\">{{ label }}</span>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc && iconPosition !== 'before'\"\r\n    class=\"icon-after\"\r\n  />\r\n</button>\r\n",
                providers: [CssUtils],
                styles: [":host.light button:disabled ::ng-deep span.mat-button-wrapper>span{color:var(--black,#000)}:host.light button.mat-flat-button:hover:not([disabled]){background-color:var(--lightGrey,#d9d9d9)}:host.light button.mat-button,:host.light button.mat-raised-button{background-color:var(--yellow,#ffed00);color:var(--black,#000)}:host.light button.mat-button:hover:not([disabled]),:host.light button.mat-raised-button:hover:not([disabled]){background-color:var(--black,#000);color:var(--yellow,#ffed00)}:host.light button.mat-button ::ng-deep .mat-ripple-element,:host.light button.mat-raised-button ::ng-deep .mat-ripple-element{background-color:var(--white,#fff);opacity:.3}:host.light button.mat-raised-button{box-shadow:0 1.5px 3px 0 rgba(0,0,0,.16)!important}:host.light button.mat-button{background-color:var(--yellow,#ffed00);color:var(--black,#000)}:host.light button.mat-button .mat-button-focus-overlay .mat-ripple-element,:host.light button.mat-button .mat-button-ripple.mat-ripple .mat-ripple-element{background-color:var(--darkGrey,#666);opacity:.75}:host.light button.mat-button:hover:not([disabled]){background-color:var(--black,#000);color:var(--yellow,#ffed00)}:host.light button.mat-button:hover:not([disabled]) span.mat-button-wrapper{z-index:5}:host.light button.mat-button:hover:not([disabled]) .mat-button-ripple.mat-ripple{background-color:var(--black,#000)}:host.light button.mat-button:hover:not([disabled]) .mat-button-focus-overlay,:host.light button.mat-button:hover:not([disabled]) .mat-button-ripple.mat-ripple{z-index:-5}:host.light button.mat-button:hover:not([disabled]) .mat-button-focus-overlay .mat-ripple-element,:host.light button.mat-button:hover:not([disabled]) .mat-button-ripple.mat-ripple .mat-ripple-element{background-color:var(--darkGrey,#666);opacity:.75}:host.light button.mat-stroked-button ::ng-deep .mat-ripple-element{background-color:var(--darkGrey,#666)}:host.light button.mat-stroked-button:not([disabled]){border:2px solid var(--black,#000)}:host.light button.mat-stroked-button:disabled{border-width:2px;border-color:var(--lightGrey,#d9d9d9)}:host.light button.mat-stroked-button:disabled ::ng-deep span.mat-button-wrapper>span{color:var(--lightGrey,#d9d9d9)}:host.light button.mat-stroked-button:hover:not([disabled]){background-color:transparent;border-color:var(--yellow,#ffed00)}:host.light button.mat-stroked-button:hover:not([disabled]) ::ng-deep .mat-button-focus-overlay{opacity:0}", ":host.dark button:disabled ::ng-deep span.mat-button-wrapper span{color:var(--black,#000);opacity:1}:host.dark button.mat-button,:host.dark button.mat-raised-button{background:var(--yellow,#ffed00)}:host.dark button.mat-button:disabled,:host.dark button.mat-raised-button:disabled{opacity:.5}:host.dark button.mat-button:hover:not([disabled]),:host.dark button.mat-raised-button:hover:not([disabled]){background:var(--lightBlack,#212121);color:var(--yellow,#ffed00)}:host.dark button.mat-button ::ng-deep .mat-ripple-element,:host.dark button.mat-raised-button ::ng-deep .mat-ripple-element{background-color:var(--white,#fff);opacity:.4}:host.dark button.mat-raised-button{box-shadow:0 2px 3px rgba(0,0,0,.16)!important}:host.dark button.mat-stroked-button{color:var(--white,#fff);background:0 0;border-color:var(--white,#fff);border-width:2px;border-radius:2px}:host.dark button.mat-stroked-button:hover:not([disabled]){border-color:var(--yellow,#ffed00)}:host.dark button.mat-stroked-button ::ng-deep span.mat-button-wrapper span{color:var(--white,#fff)}:host.dark button.mat-stroked-button ::ng-deep .mat-ripple-element{background-color:var(--lightGrey,#d9d9d9);opacity:.3}:host.dark button.mat-flat-button{background-color:transparent}:host.dark button.mat-flat-button:hover:not([disabled]){background:var(--lightGrey,#d9d9d9)}:host.dark button.mat-flat-button:hover:not([disabled]) ::ng-deep span.mat-button-wrapper>span{color:var(--black,#000)}:host.dark button.mat-flat-button:disabled{background-color:var(--darkGrey,#666)}:host.dark button.mat-flat-button:disabled ::ng-deep span.mat-button-wrapper>span{color:var(--white,#fff)}:host.dark button.mat-flat-button ::ng-deep span.mat-button-wrapper>span{color:var(--white,#fff)}"]
            }] }
];
/** @nocollapse */
DxcButtonComponent.ctorParameters = () => [
    { type: CssUtils }
];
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWJ1dHRvbi5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtYnV0dG9uL2R4Yy1idXR0b24uY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUNMLFNBQVMsRUFDVCxLQUFLLEVBQ0wsV0FBVyxFQUNYLE1BQU0sRUFDTixZQUFZLEVBRWIsTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFXcEMsTUFBTSxPQUFPLGtCQUFrQjs7OztJQTZCN0IsWUFBb0IsS0FBZTtRQUFmLFVBQUssR0FBTCxLQUFLLENBQVU7UUFsQnpCLFlBQU8sR0FBRyxJQUFJLFlBQVksRUFBTyxDQUFDO1FBR2hCLFlBQU8sR0FBWSxJQUFJLENBQUM7UUFDekIsV0FBTSxHQUFZLEtBQUssQ0FBQztRQUVuRCxrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLElBQUksRUFBRSxPQUFPO1lBQ2IsS0FBSyxFQUFFLE9BQU87WUFDZCxRQUFRLEVBQUUsS0FBSztZQUNmLGFBQWEsRUFBRSxLQUFLO1lBQ3BCLEtBQUssRUFBRSxJQUFJO1lBQ1gsT0FBTyxFQUFFLElBQUk7WUFDYixZQUFZLEVBQUUsUUFBUTtZQUN0QixNQUFNLEVBQUUsSUFBSTtZQUNaLElBQUksRUFBRSxZQUFZO1NBQ25CLENBQUMsQ0FBQztRQXNDSCxVQUFLLEdBQUc7WUFDTixLQUFLLEVBQUUsTUFBTTtZQUNiLE1BQU0sRUFBRSxPQUFPO1lBQ2YsS0FBSyxFQUFFLE9BQU87WUFDZCxVQUFVLEVBQUUsTUFBTTtZQUNsQixVQUFVLEVBQUUsT0FBTztTQUNwQixDQUFDO0lBMUNvQyxDQUFDOzs7OztJQUVoQyxXQUFXLENBQUMsT0FBc0I7UUFDdkMsSUFBSSxJQUFJLENBQUMsWUFBWSxLQUFLLE9BQU8sRUFBRTtZQUNqQyxJQUFJLENBQUMsWUFBWSxHQUFHLFFBQVEsQ0FBQztTQUM5QjtRQUNELElBQUksSUFBSSxDQUFDLEtBQUssS0FBSyxNQUFNLEVBQUU7WUFDekIsSUFBSSxDQUFDLE9BQU8sR0FBRyxLQUFLLENBQUM7WUFDckIsSUFBSSxDQUFDLE1BQU0sR0FBRyxJQUFJLENBQUM7U0FDcEI7YUFBTTtZQUNMLElBQUksQ0FBQyxPQUFPLEdBQUcsSUFBSSxDQUFDO1lBQ3BCLElBQUksQ0FBQyxNQUFNLEdBQUcsS0FBSyxDQUFDO1NBQ3JCOztjQUNLLE1BQU0sR0FBRyxNQUFNLENBQUMsSUFBSSxDQUFDLE9BQU8sQ0FBQyxDQUFDLE1BQU07Ozs7O1FBQUMsQ0FBQyxNQUFNLEVBQUUsSUFBSSxFQUFFLEVBQUU7WUFDMUQsTUFBTSxDQUFDLElBQUksQ0FBQyxHQUFHLE9BQU8sQ0FBQyxJQUFJLENBQUMsQ0FBQyxZQUFZLENBQUM7WUFDMUMsT0FBTyxNQUFNLENBQUM7UUFDaEIsQ0FBQyxHQUFFLEVBQUUsQ0FBQztRQUNOLElBQUksQ0FBQyxhQUFhLENBQUMsSUFBSSxtQkFBTSxJQUFJLENBQUMsYUFBYSxDQUFDLFFBQVEsRUFBRSxFQUFLLE1BQU0sRUFBRyxDQUFDO1FBQ3pFLElBQUksQ0FBQyxTQUFTLEdBQUcsR0FBRyxJQUFJLENBQUMsZUFBZSxDQUFDLElBQUksQ0FBQyxhQUFhLENBQUMsUUFBUSxFQUFFLENBQUMsRUFBRSxDQUFDO0lBQzVFLENBQUM7Ozs7SUFFRCxRQUFRO1FBQ04sSUFBSSxDQUFDLFNBQVMsR0FBRyxHQUFHLElBQUksQ0FBQyxlQUFlLENBQUMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxRQUFRLEVBQUUsQ0FBQyxFQUFFLENBQUM7UUFDMUUsSUFBSSxJQUFJLENBQUMsS0FBSyxLQUFLLE1BQU0sRUFBRTtZQUN6QixJQUFJLENBQUMsT0FBTyxHQUFHLEtBQUssQ0FBQztZQUNyQixJQUFJLENBQUMsTUFBTSxHQUFHLElBQUksQ0FBQztTQUNwQjthQUFNO1lBQ0wsSUFBSSxDQUFDLE9BQU8sR0FBRyxJQUFJLENBQUM7WUFDcEIsSUFBSSxDQUFDLE1BQU0sR0FBRyxLQUFLLENBQUM7U0FDckI7SUFDSCxDQUFDOzs7OztJQUVNLGNBQWMsQ0FBQyxNQUFXO1FBQy9CLElBQUksQ0FBQyxPQUFPLENBQUMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxDQUFDO0lBQzVCLENBQUM7Ozs7O0lBVUQsVUFBVSxDQUFDLElBQUk7UUFDYixJQUFJLElBQUksS0FBSyxPQUFPLEVBQUU7WUFDcEIsT0FBTyxHQUFHLENBQUE7OztPQUdULENBQUM7U0FDSDtRQUNELE9BQU8sR0FBRyxDQUFBOzs7S0FHVCxDQUFDO0lBQ0osQ0FBQzs7Ozs7SUFFRCxlQUFlLENBQUMsTUFBTTtRQUNwQixPQUFPLEdBQUcsQ0FBQTtRQUNOLElBQUksQ0FBQyxLQUFLLENBQUMsVUFBVSxDQUFDLE1BQU0sQ0FBQyxNQUFNLENBQUM7OztRQUdwQyxJQUFJLENBQUMsS0FBSyxDQUFDLGNBQWMsQ0FBQyxJQUFJLENBQUMsS0FBSyxFQUFFLE1BQU0sQ0FBQzs7Ozs7VUFLM0MsSUFBSSxDQUFDLFVBQVUsQ0FBQyxNQUFNLENBQUMsSUFBSSxDQUFDOzs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7OztLQW1GakMsQ0FBQztJQUNKLENBQUM7OztZQTdMRixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLFlBQVk7Z0JBQ3RCLDY1REFBMEM7Z0JBSzFDLFNBQVMsRUFBRSxDQUFDLFFBQVEsQ0FBQzs7YUFDdEI7Ozs7WUFWUSxRQUFROzs7bUJBWWQsS0FBSztvQkFDTCxLQUFLO3VCQUNMLEtBQUs7NEJBQ0wsS0FBSztvQkFDTCxLQUFLO3NCQUNMLEtBQUs7MkJBQ0wsS0FBSztxQkFDTCxLQUFLO21CQUNMLEtBQUs7c0JBRUwsTUFBTTt3QkFFTixXQUFXLFNBQUMsT0FBTztzQkFDbkIsV0FBVyxTQUFDLGFBQWE7cUJBQ3pCLFdBQVcsU0FBQyxZQUFZOzs7O0lBZHpCLGtDQUFzQjs7SUFDdEIsbUNBQXVCOztJQUN2QixzQ0FBMkI7O0lBQzNCLDJDQUFnQzs7SUFDaEMsbUNBQXVCOztJQUN2QixxQ0FBeUI7O0lBQ3pCLDBDQUE4Qjs7SUFDOUIsb0NBQXFCOztJQUNyQixrQ0FBc0I7O0lBRXRCLHFDQUE0Qzs7SUFFNUMsdUNBQWdDOztJQUNoQyxxQ0FBb0Q7O0lBQ3BELG9DQUFtRDs7SUFFbkQsMkNBVUc7O0lBc0NILG1DQU1FOzs7OztJQTFDVSxtQ0FBdUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBJbnB1dCxcclxuICBIb3N0QmluZGluZyxcclxuICBPdXRwdXQsXHJcbiAgRXZlbnRFbWl0dGVyLFxyXG4gIFNpbXBsZUNoYW5nZXNcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tIFwicnhqc1wiO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gXCIuLi91dGlsc1wiO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLWJ1dHRvblwiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLWJ1dHRvbi5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW1xyXG4gICAgXCIuL2R4Yy1saWdodC1idXR0b24uY29tcG9uZW50LnNjc3NcIixcclxuICAgIFwiLi9keGMtZGFyay1idXR0b24uY29tcG9uZW50LnNjc3NcIlxyXG4gIF0sXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHNdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNCdXR0b25Db21wb25lbnQge1xyXG4gIEBJbnB1dCgpIG1vZGU6IHN0cmluZztcclxuICBASW5wdXQoKSB0aGVtZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVkOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVSaXBwbGU6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgbGFiZWw6IHN0cmluZztcclxuICBASW5wdXQoKSBpY29uU3JjOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgaWNvblBvc2l0aW9uOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgbWFyZ2luOiBhbnk7XHJcbiAgQElucHV0KCkgc2l6ZTogc3RyaW5nO1xyXG5cclxuICBAT3V0cHV0KCkgb25DbGljayA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICBASG9zdEJpbmRpbmcoXCJjbGFzc1wiKSBjbGFzc05hbWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MubGlnaHRcIikgaXNMaWdodDogYm9vbGVhbiA9IHRydWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuZGFya1wiKSBpc0Rhcms6IGJvb2xlYW4gPSBmYWxzZTtcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICBtb2RlOiBcImJhc2ljXCIsXHJcbiAgICB0aGVtZTogXCJsaWdodFwiLFxyXG4gICAgZGlzYWJsZWQ6IGZhbHNlLFxyXG4gICAgZGlzYWJsZVJpcHBsZTogZmFsc2UsXHJcbiAgICBsYWJlbDogbnVsbCxcclxuICAgIGljb25TcmM6IG51bGwsXHJcbiAgICBpY29uUG9zaXRpb246IFwiYmVmb3JlXCIsXHJcbiAgICBtYXJnaW46IG51bGwsXHJcbiAgICBzaXplOiBcImZpdENvbnRlbnRcIlxyXG4gIH0pO1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIHV0aWxzOiBDc3NVdGlscykge31cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGlmICh0aGlzLmljb25Qb3NpdGlvbiAhPT0gXCJhZnRlclwiKSB7XHJcbiAgICAgIHRoaXMuaWNvblBvc2l0aW9uID0gXCJiZWZvcmVcIjtcclxuICAgIH1cclxuICAgIGlmICh0aGlzLnRoZW1lID09PSBcImRhcmtcIikge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSBmYWxzZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSBmYWxzZTtcclxuICAgIH1cclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICAgIGlmICh0aGlzLnRoZW1lID09PSBcImRhcmtcIikge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSBmYWxzZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSBmYWxzZTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkNsaWNrSGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNsaWNrLmVtaXQoJGV2ZW50KTtcclxuICB9XHJcblxyXG4gIHNpemVzID0ge1xyXG4gICAgc21hbGw6IFwiNDJweFwiLFxyXG4gICAgbWVkaXVtOiBcIjEyMHB4XCIsXHJcbiAgICBsYXJnZTogXCIyNDBweFwiLFxyXG4gICAgZmlsbFBhcmVudDogXCIxMDAlXCIsXHJcbiAgICBmaXRDb250ZW50OiBcInVuc2V0XCJcclxuICB9O1xyXG5cclxuICBzZXRQYWRkaW5nKHNpemUpIHtcclxuICAgIGlmIChzaXplID09PSBcInNtYWxsXCIpIHtcclxuICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICBwYWRkaW5nOiAxMXB4O1xyXG4gICAgICAgIG1pbi13aWR0aDogY2FsYygxMDAlIC0gMjJweCk7XHJcbiAgICAgIGA7XHJcbiAgICB9XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBwYWRkaW5nOiAxMnB4IDMwcHg7XHJcbiAgICAgIG1pbi13aWR0aDogdW5zZXQ7XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgZ2V0RHluYW1pY1N0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgJHt0aGlzLnV0aWxzLmdldE1hcmdpbnMoaW5wdXRzLm1hcmdpbil9XHJcbiAgICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG4gICAgICB2ZXJ0aWNhbC1hbGlnbjogbWlkZGxlO1xyXG4gICAgICAke3RoaXMudXRpbHMuY2FsY3VsYXRlV2lkdGgodGhpcy5zaXplcywgaW5wdXRzKX1cclxuICAgICAgYnV0dG9uLm1hdC1yYWlzZWQtYnV0dG9uLFxyXG4gICAgICBidXR0b24ubWF0LWJ1dHRvbixcclxuICAgICAgYnV0dG9uLm1hdC1zdHJva2VkLWJ1dHRvbixcclxuICAgICAgYnV0dG9uLm1hdC1mbGF0LWJ1dHRvbiB7XHJcbiAgICAgICAgJHt0aGlzLnNldFBhZGRpbmcoaW5wdXRzLnNpemUpfVxyXG4gICAgICAgIGJvcmRlci1yYWRpdXM6IDRweDtcclxuICAgICAgICB3aWR0aDogMTAwJTtcclxuICAgICAgICBtaW4taGVpZ2h0OiA0M3B4O1xyXG4gICAgICAgIGxpbmUtaGVpZ2h0OiAxOXB4O1xyXG4gICAgICAgIGZvbnQtc2l6ZTogMTRweDtcclxuICAgICAgICBmb250LXdlaWdodDogNTAwO1xyXG4gICAgICAgIHdoaXRlLXNwYWNlOiBub3JtYWw7XHJcbiAgICAgICAgbGV0dGVyLXNwYWNpbmc6IDFweDtcclxuICAgICAgICBpbWcge1xyXG4gICAgICAgICAgaGVpZ2h0OiAxNXB4O1xyXG4gICAgICAgICAgd2lkdGg6IDE1cHg7XHJcbiAgICAgICAgICB6LWluZGV4OiAyMDtcclxuICAgICAgICB9XHJcbiAgICAgICAgLm1hdC1yaXBwbGUtZWxlbWVudCB7XHJcbiAgICAgICAgICB0cmFuc2l0aW9uLWR1cmF0aW9uOiAyMDBtcyAhaW1wb3J0YW50O1xyXG4gICAgICAgICAgdHJhbnNpdGlvbjogb3BhY2l0eSwgdHJhbnNmb3JtIDIwMG1zIGN1YmljLWJlemllcigwLjQsIDAsIDAuMiwgMSkgMG1zO1xyXG4gICAgICAgIH1cclxuICAgICAgICBzcGFuLm1hdC1idXR0b24td3JhcHBlciB7XHJcbiAgICAgICAgICB0ZXh0LXRyYW5zZm9ybTogdXBwZXJjYXNlO1xyXG4gICAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgICAgICBqdXN0aWZ5LWNvbnRlbnQ6IGNlbnRlcjtcclxuXHJcbiAgICAgICAgICAmID4gc3BhbiB7XHJcbiAgICAgICAgICAgIGRpc3BsYXk6IGJsb2NrO1xyXG4gICAgICAgICAgICB3aWR0aDogMTAwJTtcclxuICAgICAgICAgICAgei1pbmRleDogMjA7XHJcbiAgICAgICAgICAgIHdoaXRlLXNwYWNlOiBub3JtYWw7XHJcbiAgICAgICAgICAgIG92ZXJmbG93OiBoaWRkZW47XHJcbiAgICAgICAgICAgIHRleHQtb3ZlcmZsb3c6IGVsbGlwc2lzO1xyXG4gICAgICAgICAgICB0ZXh0LWFsaWduOiBjZW50ZXI7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICAuaWNvbi1iZWZvcmUge1xyXG4gICAgICAgICAgICBtYXJnaW4tcmlnaHQ6IDEwcHg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICAuaWNvbi1hZnRlciB7XHJcbiAgICAgICAgICAgIG1hcmdpbi1sZWZ0OiAxMHB4O1xyXG4gICAgICAgICAgfVxyXG5cclxuICAgICAgICAgIG1hdC1pY29uIHtcclxuICAgICAgICAgICAgZm9udC1zaXplOiAyMHB4O1xyXG4gICAgICAgICAgICB3aWR0aDogYXV0bztcclxuICAgICAgICAgICAgaGVpZ2h0OiBhdXRvO1xyXG4gICAgICAgICAgICBtYXJnaW4tYm90dG9tOiAtMi41cHg7XHJcbiAgICAgICAgICAgIG1hcmdpbi10b3A6IC0yLjVweDtcclxuICAgICAgICAgIH1cclxuXHJcbiAgICAgICAgICBpIHtcclxuICAgICAgICAgICAgZm9udC1zaXplOiAxOHB4O1xyXG4gICAgICAgICAgICBtYXJnaW4tYm90dG9tOiAtMi41cHg7XHJcbiAgICAgICAgICAgIG1hcmdpbi10b3A6IC0yLjVweDtcclxuICAgICAgICAgIH1cclxuXHJcbiAgICAgICAgICBtYXQtaWNvbjpmaXJzdC1jaGlsZCxcclxuICAgICAgICAgIGk6Zmlyc3QtY2hpbGQge1xyXG4gICAgICAgICAgICBtYXJnaW4tcmlnaHQ6IDZweDtcclxuXHJcbiAgICAgICAgICAgICY6bGFzdC1jaGlsZCB7XHJcbiAgICAgICAgICAgICAgbWFyZ2luLXJpZ2h0OiA2cHg7XHJcbiAgICAgICAgICAgICAgbWFyZ2luLWxlZnQ6IDZweDtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfVxyXG5cclxuICAgICAgICAgIHNwYW4gKyBtYXQtaWNvbixcclxuICAgICAgICAgIHNwYW4gKyBpIHtcclxuICAgICAgICAgICAgbWFyZ2luLWxlZnQ6IDZweDtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcblxyXG4gICAgICAgICY6YXR0cihkaXNhYmxlZCkge1xyXG4gICAgICAgICAgY3Vyc29yOiBub3QtYWxsb3dlZDtcclxuICAgICAgICB9XHJcblxyXG4gICAgICAgICY6ZGlzYWJsZWQge1xyXG4gICAgICAgICAgY3Vyc29yOiBub3QtYWxsb3dlZDtcclxuICAgICAgICAgIG9wYWNpdHk6IDAuNTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIGJ1dHRvbi5tYXQtc3Ryb2tlZC1idXR0b24ge1xyXG4gICAgICAgIHBhZGRpbmc6IDEwcHggMjhweDtcclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcbn1cclxuIl19