/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-header/dxc-header.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, HostBinding, Output, EventEmitter, HostListener } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import { spaces, responsiveSizes } from '../variables';
export class DxcHeaderComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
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
            innerWidth
        });
    }
    /**
     * @param {?} event
     * @return {?}
     */
    onResize(event) {
        this.innerWidth = event.target.innerWidth;
        if (this.innerWidth <= responsiveSizes.tablet) {
            this.isResponsive = true;
        }
        else {
            this.isResponsive = false;
        }
        this.updateCss();
    }
    /**
     * @return {?}
     */
    updateCss() {
        this.className = `${this.getDynamicStyle(Object.assign({}, this.defaultInputs.getValue(), { isMenuVisible: this.isMenuVisible, isResponsive: this.isResponsive, innerWidth: this.innerWidth }))}`;
        this.responsiveMenu = `${this.getResponsiveMenuStyle(Object.assign({}, this.defaultInputs.getValue(), { isMenuVisible: this.isMenuVisible, isResponsive: this.isResponsive, innerWidth: this.innerWidth }))}`;
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.innerWidth = window.innerWidth;
        if (this.innerWidth <= responsiveSizes.tablet && !this.isResponsive) {
            this.isResponsive = true;
        }
        else {
            this.isResponsive = false;
        }
        this.updateCss();
    }
    /**
     * @return {?}
     */
    showMenu() {
        this.isMenuVisible = !this.isMenuVisible;
        this.updateCss();
    }
    /**
     * @param {?} margin
     * @return {?}
     */
    getBottomMargin(margin) {
        return margin && typeof margin !== "object"
            ? css `
          margin-bottom: ${spaces[margin]};
        `
            : margin && margin !== null
                ? css `
          margin-bottom: ${spaces[margin["bottom"]]};
        `
                : css `
          margin-bottom: 0px;
        `;
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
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
        this.updateCss();
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onClickHandler($event) {
        this.onClick.emit($event);
    }
    /**
     * @param {?} isMenuVisible
     * @return {?}
     */
    checkMenuVisible(isMenuVisible) {
        return css `
      transform: ${isMenuVisible ? "translateX(0)" : "translateX(100vw)"};
      opacity: ${isMenuVisible ? "1" : "0.96"};
    `;
    }
    /**
     * @private
     * @param {?} theme
     * @return {?}
     */
    getThemeLogo(theme) {
        if (theme === "light") {
            return css `
        .mat-toolbar-row {
          background: var(--black, black);
          color: var(--white, white);
        }
        .underlined {
          .mat-toolbar-row {
            background: var(--white, white);
            color: var(--black, black);
          }
          border-bottom: 2px solid var(--black, black);
        }
      `;
        }
        else {
            return css `
        .mat-toolbar-row {
          background: var(--white, white);
          color: var(--black, black);
        }
        .underlined {
          .mat-toolbar-row {
            background: var(--black, black);
            color: var(--white, white);
          }
          border-bottom: 2px solid var(--white, white);
        }
      `;
        }
    }
    /**
     * @return {?}
     */
    getLogoDxc() {
        if (this.theme === 'light') {
            return this.underline ? "../../assets/dxc_logo_black.png" : "../../assets/dxc_logo_white.png";
        }
        else {
            return !this.underline ? "../../assets/dxc_logo_black.png" : "../../assets/dxc_logo_white.png";
        }
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      display: block;
      width: 100%;
      ${this.getBottomMargin(inputs.margin)}
      .headerAnchor {
        display: flex;
      }
      .mat-toolbar {
        font-size: unset;
        .mat-toolbar-row {
          min-height: 64px;
        }
        &.underlined {
          min-height: 62px;
          .mat-toolbar-row {
            min-height: 62px;
          }
        }
      }
      mat-toolbar-row.mat-toolbar-row,
      .mat-toolbar-row {
        padding: 0 0px 0 20px;
        display: flex;
        justify-content: space-between;
        height: auto;
      }
      ${this.getThemeLogo(inputs.theme)}
      .dxc-logo,
        img {
          max-height: 32px;
          width: auto;
          vertical-align: middle;

          &:hover {
            cursor: pointer;
          }
      }
      .content {
        display: flex;
        justify-content: flex-end;
        align-items: center;
        flex-wrap: wrap;
        width: 100%;
        overflow: hidden;
        font-family: "Open Sans", sans-serif;
        ${this.utils.getPaddings(inputs.padding)}
      }

      .hamburger {
        padding: ${this.utils.getPaddings(inputs.padding)};
        .hamburgerItem {
          display: flex;
          flex-direction: column;
          justify-content: center;
          align-items: center;
          width: 54px;
          &:hover {
            cursor: pointer;
            background-color: ${(inputs.theme === "light" &&
            inputs.underline) ||
            (inputs.theme === "dark" && !inputs.underline)
            ? "var(--lightGrey, #D9D9D9)"
            : "var(--darkGrey, #666666)"};
          }
          .hamburgerIcon {
            width: 24px;
            height: 24px;
            svg path {
              fill: ${(inputs.theme === "light" && inputs.underline) ||
            (inputs.theme === "dark" && !inputs.underline)
            ? "var(--black, black)"
            : "var(--white, white)"};
            }
          }
          .hamburgerTitle {
            font-size: 10px;
            text-transform: uppercase;
            font-weight: 600;
            line-height: 14px;
          }
        }
      }
      .overlay {
        position: fixed;
        top: 0;
        left: 0;
        width: 100vw;
        height: 100vh;
        background-color: #000000b3;
        visibility: ${inputs.isMenuVisible ? "visible" : "hidden"};
        opacity: ${inputs.isMenuVisible ? "1" : "0"};
        display: ${inputs.innerWidth <= responsiveSizes.mobileLarge
            ? "none"
            : ""};
        transition: opacity 0.2s 0.2s ease-in-out;
        z-index: 900;
      }
    `;
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getResponsiveMenuStyle(inputs) {
        return css `
      display: flex;
      flex-direction: column;
      align-items: flex-start;
      justify-content: space-evenly;
      background-color: var(--lightGrey, #D9D9D9);
      position: fixed;
      top: 0;
      right: 0;
      z-index: 1000;

      color: var(--black, black);
      width: ${inputs.innerWidth <= responsiveSizes.laptop &&
            inputs.innerWidth > responsiveSizes.mobileLarge
            ? "calc(60vw - 40px)"
            : "calc(100vw - 40px)"};
      height: 100vh;
      padding: 20px;

      ${this.checkMenuVisible(inputs.isMenuVisible)}
      transition-property: transform, opacity;
      transition-duration: 0.6s;
      transition-timing-function: ease-in-out;

      justify-content: flex-start;

      .responsiveMenu-Header {
        display: flex;
        flex-direction: row;
        width: 100%;
        .closeIcon {
          display: flex;
          justify-content: flex-end;
          width: 100%;
          &:hover {
            cursor: pointer;
          }
        }
      }

      .menuContent {
        display: flex;
        flex-direction: column;
      }
    `;
    }
}
DxcHeaderComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-header",
                template: "<mat-toolbar [ngClass]=\"underline ? 'underlined' : ''\">\r\n  <mat-toolbar-row>\r\n    <a class=\"headerAnchor\" (click)=\"onClickHandler($event)\">\r\n      <img [src]=\"getLogoDxc()\" *ngIf=\"!logoSrc\"/>\r\n      <img *ngIf=\"logoSrc\" src=\"{{ logoSrc }}\" />\r\n    </a>\r\n    <div class=\"hamburger\">\r\n      <span (click)=\"showMenu()\" *ngIf=\"isResponsive\" class=\"hamburgerItem\">\r\n        <div class=\"hamburgerIcon\">\r\n          <svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\">\r\n            <path\r\n              d=\"M3,8H21a1,1,0,0,0,0-2H3A1,1,0,0,0,3,8Zm18,8H3a1,1,0,0,0,0,2H21a1,1,0,0,0,0-2Zm0-5H3a1,1,0,0,0,0,2H21a1,1,0,0,0,0-2Z\"\r\n              fill=\"white\"\r\n            />\r\n          </svg>\r\n        </div>\r\n        <span class=\"hamburgerTitle\">Menu</span>\r\n      </span>\r\n    </div>\r\n\r\n    <div *ngIf=\"!isResponsive\" class=\"content\">\r\n            <ng-content select=\"[id=unresponsive]\"></ng-content>\r\n    </div>\r\n  </mat-toolbar-row>\r\n</mat-toolbar>\r\n<div [class]=\"responsiveMenu\">\r\n  <div class=\"responsiveMenu-Header\">\r\n    <a class=\"headerAnchor\" (click)=\"onClickHandler($event)\">\r\n      <img [src]=\"getLogoDxc()\" *ngIf=\"!logoSrc\" />\r\n      <img *ngIf=\"logoSrc\" src=\"{{ logoSrc }}\" />\r\n    </a>\r\n    <div class=\"closeIcon\" (click)=\"showMenu()\">\r\n      <svg\r\n        xmlns=\"http://www.w3.org/2000/svg\"\r\n        width=\"24\"\r\n        height=\"24\"\r\n        viewBox=\"0 0 24 24\"\r\n      >\r\n        <path\r\n          d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\"\r\n        />\r\n        <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n      </svg>\r\n    </div>\r\n  </div>\r\n  <div class=\"menuContent\">\r\n    <ng-content select=\"[id=responsive]\"></ng-content>\r\n  </div>\r\n</div>\r\n<div (click)=\"showMenu()\" *ngIf=\"isMenuVisible\" class=\"overlay\"></div>\r\n",
                providers: [CssUtils],
                styles: [""]
            }] }
];
/** @nocollapse */
DxcHeaderComponent.ctorParameters = () => [
    { type: CssUtils }
];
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWhlYWRlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtaGVhZGVyL2R4Yy1oZWFkZXIuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUNMLFNBQVMsRUFDVCxLQUFLLEVBQ0wsV0FBVyxFQUVYLE1BQU0sRUFDTixZQUFZLEVBRVosWUFBWSxFQUNiLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUN2QyxPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sVUFBVSxDQUFDO0FBQ3BDLE9BQU8sRUFBRSxNQUFNLEVBQUUsZUFBZSxFQUFFLE1BQU0sY0FBYyxDQUFDO0FBUXZELE1BQU0sT0FBTyxrQkFBa0I7Ozs7SUF3RDdCLFlBQW9CLEtBQWU7UUFBZixVQUFLLEdBQUwsS0FBSyxDQUFVO1FBckQxQixVQUFLLEdBQVcsT0FBTyxDQUFDO1FBTXZCLFlBQU8sR0FBRyxJQUFJLFlBQVksRUFBTyxDQUFDO1FBRTVDLGlCQUFZLEdBQUcsS0FBSyxDQUFDO1FBQ3JCLGtCQUFhLEdBQUcsS0FBSyxDQUFDO1FBS3RCLGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsS0FBSyxFQUFFLE9BQU87WUFDZCxTQUFTLEVBQUUsS0FBSztZQUNoQixPQUFPLEVBQUUsSUFBSTtZQUNiLE1BQU0sRUFBRSxJQUFJO1lBQ1osT0FBTyxFQUFFLElBQUk7WUFDYixZQUFZLEVBQUUsS0FBSztZQUNuQixhQUFhLEVBQUUsS0FBSztZQUNwQixVQUFVO1NBQ1gsQ0FBQyxDQUFDO0lBOEJtQyxDQUFDOzs7OztJQTNCdkMsUUFBUSxDQUFDLEtBQUs7UUFDWixJQUFJLENBQUMsVUFBVSxHQUFHLEtBQUssQ0FBQyxNQUFNLENBQUMsVUFBVSxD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QUFLO3NCQUNMLEtBQUs7cUJBQ0wsS0FBSztzQkFDTCxLQUFLO3NCQUVMLE1BQU07dUJBbUJOLFlBQVksU0FBQyxlQUFlLEVBQUUsQ0FBQyxRQUFRLENBQUM7Ozs7SUEzQnpDLHVDQUFnQzs7SUFFaEMsbUNBQWlDOztJQUNqQyx1Q0FBNEI7O0lBQzVCLHFDQUF5Qjs7SUFDekIsb0NBQXFCOztJQUNyQixxQ0FBc0I7O0lBRXRCLHFDQUE0Qzs7SUFFNUMsMENBQXFCOztJQUNyQiwyQ0FBc0I7O0lBQ3RCLHdDQUFXOztJQUVYLDRDQUF1Qjs7SUFFdkIsMkNBU0c7Ozs7O0lBOEJTLG1DQUF1QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIElucHV0LFxyXG4gIEhvc3RCaW5kaW5nLFxyXG4gIE9uQ2hhbmdlcyxcclxuICBPdXRwdXQsXHJcbiAgRXZlbnRFbWl0dGVyLFxyXG4gIFNpbXBsZUNoYW5nZXMsXHJcbiAgSG9zdExpc3RlbmVyXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tIFwiLi4vdXRpbHNcIjtcclxuaW1wb3J0IHsgc3BhY2VzLCByZXNwb25zaXZlU2l6ZXMgfSBmcm9tICcuLi92YXJpYWJsZXMnO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLWhlYWRlclwiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLWhlYWRlci5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW1wiLi9keGMtaGVhZGVyLnNjc3NcIl0sXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHNdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNIZWFkZXJDb21wb25lbnQgaW1wbGVtZW50cyBPbkNoYW5nZXMge1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuXHJcbiAgQElucHV0KCkgdGhlbWU6IHN0cmluZyA9IFwibGlnaHRcIjtcclxuICBASW5wdXQoKSB1bmRlcmxpbmU6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgbG9nb1NyYzogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIG1hcmdpbjogYW55O1xyXG4gIEBJbnB1dCgpIHBhZGRpbmc6IGFueTtcclxuXHJcbiAgQE91dHB1dCgpIG9uQ2xpY2sgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgaXNSZXNwb25zaXZlID0gZmFsc2U7XHJcbiAgaXNNZW51VmlzaWJsZSA9IGZhbHNlO1xyXG4gIGlubmVyV2lkdGg7XHJcblxyXG4gIHJlc3BvbnNpdmVNZW51OiBzdHJpbmc7XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgdGhlbWU6IFwibGlnaHRcIixcclxuICAgIHVuZGVybGluZTogZmFsc2UsXHJcbiAgICBsb2dvU3JjOiBudWxsLFxyXG4gICAgbWFyZ2luOiBudWxsLFxyXG4gICAgcGFkZGluZzogbnVsbCxcclxuICAgIGlzUmVzcG9uc2l2ZTogZmFsc2UsXHJcbiAgICBpc01lbnVWaXNpYmxlOiBmYWxzZSxcclxuICAgIGlubmVyV2lkdGhcclxuICB9KTtcclxuXHJcbiAgQEhvc3RMaXN0ZW5lcihcIndpbmRvdzpyZXNpemVcIiwgW1wiJGV2ZW50XCJdKVxyXG4gIG9uUmVzaXplKGV2ZW50KSB7XHJcbiAgICB0aGlzLmlubmVyV2lkdGggPSBldmVudC50YXJnZXQuaW5uZXJXaWR0aDtcclxuICAgIGlmICh0aGlzLmlubmVyV2lkdGggPD0gcmVzcG9uc2l2ZVNpemVzLnRhYmxldCkge1xyXG4gICAgICB0aGlzLmlzUmVzcG9uc2l2ZSA9IHRydWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzUmVzcG9uc2l2ZSA9IGZhbHNlO1xyXG4gICAgfVxyXG4gICAgdGhpcy51cGRhdGVDc3MoKTtcclxuICB9XHJcblxyXG4gIHVwZGF0ZUNzcygpIHtcclxuXHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHtcclxuICAgICAgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksXHJcbiAgICAgIGlzTWVudVZpc2libGU6IHRoaXMuaXNNZW51VmlzaWJsZSxcclxuICAgICAgaXNSZXNwb25zaXZlOiB0aGlzLmlzUmVzcG9uc2l2ZSxcclxuICAgICAgaW5uZXJXaWR0aDogdGhpcy5pbm5lcldpZHRoXHJcbiAgICB9KX1gO1xyXG5cclxuICAgIHRoaXMucmVzcG9uc2l2ZU1lbnUgPSBgJHt0aGlzLmdldFJlc3BvbnNpdmVNZW51U3R5bGUoe1xyXG4gICAgICAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSxcclxuICAgICAgaXNNZW51VmlzaWJsZTogdGhpcy5pc01lbnVWaXNpYmxlLFxyXG4gICAgICBpc1Jlc3BvbnNpdmU6IHRoaXMuaXNSZXNwb25zaXZlLFxyXG4gICAgICBpbm5lcldpZHRoOiB0aGlzLmlubmVyV2lkdGhcclxuICAgIH0pfWA7XHJcbiAgfVxyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIHV0aWxzOiBDc3NVdGlscykge31cclxuXHJcbiAgcHVibGljIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5pbm5lcldpZHRoID0gd2luZG93LmlubmVyV2lkdGg7XHJcbiAgICBpZiAodGhpcy5pbm5lcldpZHRoIDw9IHJlc3BvbnNpdmVTaXplcy50YWJsZXQgJiYgIXRoaXMuaXNSZXNwb25zaXZlKSB7XHJcbiAgICAgIHRoaXMuaXNSZXNwb25zaXZlID0gdHJ1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuaXNSZXNwb25zaXZlID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgICB0aGlzLnVwZGF0ZUNzcygpO1xyXG4gIH1cclxuXHJcbiAgc2hvd01lbnUoKSB7XHJcbiAgICB0aGlzLmlzTWVudVZpc2libGUgPSAhdGhpcy5pc01lbnVWaXNpYmxlO1xyXG4gICAgdGhpcy51cGRhdGVDc3MoKTtcclxuICB9XHJcblxyXG4gIGdldEJvdHRvbU1hcmdpbihtYXJnaW4pIHtcclxuICAgIHJldHVybiBtYXJnaW4gJiYgdHlwZW9mIG1hcmdpbiAhPT0gXCJvYmplY3RcIlxyXG4gICAgICA/IGNzc2BcclxuICAgICAgICAgIG1hcmdpbi1ib3R0b206ICR7c3BhY2VzW21hcmdpbl19O1xyXG4gICAgICAgIGBcclxuICAgICAgOiBtYXJnaW4gJiYgbWFyZ2luICE9PSBudWxsXHJcbiAgICAgID8gY3NzYFxyXG4gICAgICAgICAgbWFyZ2luLWJvdHRvbTogJHtzcGFjZXNbbWFyZ2luW1wiYm90dG9tXCJdXX07XHJcbiAgICAgICAgYFxyXG4gICAgICA6IGNzc2BcclxuICAgICAgICAgIG1hcmdpbi1ib3R0b206IDBweDtcclxuICAgICAgICBgO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy51cGRhdGVDc3MoKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkNsaWNrSGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNsaWNrLmVtaXQoJGV2ZW50KTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBjaGVja01lbnVWaXNpYmxlKGlzTWVudVZpc2libGUpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIHRyYW5zZm9ybTogJHtpc01lbnVWaXNpYmxlID8gXCJ0cmFuc2xhdGVYKDApXCIgOiBcInRyYW5zbGF0ZVgoMTAwdncpXCJ9O1xyXG4gICAgICBvcGFjaXR5OiAke2lzTWVudVZpc2libGUgPyBcIjFcIiA6IFwiMC45NlwifTtcclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGdldFRoZW1lTG9nbyh0aGVtZSkge1xyXG4gICAgaWYgKHRoZW1lID09PSBcImxpZ2h0XCIpIHtcclxuICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICAubWF0LXRvb2xiYXItcm93IHtcclxuICAgICAgICAgIGJhY2tncm91bmQ6IHZhcigtLWJsYWNrLCBibGFjayk7XHJcbiAgICAgICAgICBjb2xvcjogdmFyKC0td2hpdGUsIHdoaXRlKTtcclxuICAgICAgICB9XHJcbiAgICAgICAgLnVuZGVybGluZWQge1xyXG4gICAgICAgICAgLm1hdC10b29sYmFyLXJvdyB7XHJcbiAgICAgICAgICAgIGJhY2tncm91bmQ6IHZhcigtLXdoaXRlLCB3aGl0ZSk7XHJcbiAgICAgICAgICAgIGNvbG9yOiB2YXIoLS1ibGFjaywgYmxhY2spO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgYm9yZGVyLWJvdHRvbTogMnB4IHNvbGlkIHZhcigtLWJsYWNrLCBibGFjayk7XHJcbiAgICAgICAgfVxyXG4gICAgICBgO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICAubWF0LXRvb2xiYXItcm93IHtcclxuICAgICAgICAgIGJhY2tncm91bmQ6IHZhcigtLXdoaXRlLCB3aGl0ZSk7XHJcbiAgICAgICAgICBjb2xvcjogdmFyKC0tYmxhY2ssIGJsYWNrKTtcclxuICAgICAgICB9XHJcbiAgICAgICAgLnVuZGVybGluZWQge1xyXG4gICAgICAgICAgLm1hdC10b29sYmFyLXJvdyB7XHJcbiAgICAgICAgICAgIGJhY2tncm91bmQ6IHZhcigtLWJsYWNrLCBibGFjayk7XHJcbiAgICAgICAgICAgIGNvbG9yOiB2YXIoLS13aGl0ZSwgd2hpdGUpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgYm9yZGVyLWJvdHRvbTogMnB4IHNvbGlkIHZhcigtLXdoaXRlLCB3aGl0ZSk7XHJcbiAgICAgICAgfVxyXG4gICAgICBgO1xyXG4gICAgfVxyXG4gIH1cclxuICBcclxuICBnZXRMb2dvRHhjKCl7XHJcbiAgICBpZiAodGhpcy50aGVtZSA9PT0gJ2xpZ2h0Jyl7XHJcbiAgICAgIHJldHVybiB0aGlzLnVuZGVybGluZSA/IFwiLi4vLi4vYXNzZXRzL2R4Y19sb2dvX2JsYWNrLnBuZ1wiIDogXCIuLi8uLi9hc3NldHMvZHhjX2xvZ29fd2hpdGUucG5nXCI7XHJcbiAgICB9XHJcbiAgICBlbHNle1xyXG4gICAgICAgIHJldHVybiAhdGhpcy51bmRlcmxpbmUgPyBcIi4uLy4uL2Fzc2V0cy9keGNfbG9nb19ibGFjay5wbmdcIiA6IFwiLi4vLi4vYXNzZXRzL2R4Y19sb2dvX3doaXRlLnBuZ1wiO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZ2V0RHluYW1pY1N0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgZGlzcGxheTogYmxvY2s7XHJcbiAgICAgIHdpZHRoOiAxMDAlO1xyXG4gICAgICAke3RoaXMuZ2V0Qm90dG9tTWFyZ2luKGlucHV0cy5tYXJnaW4pfVxyXG4gICAgICAuaGVhZGVyQW5jaG9yIHtcclxuICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICB9XHJcbiAgICAgIC5tYXQtdG9vbGJhciB7XHJcbiAgICAgICAgZm9udC1zaXplOiB1bnNldDtcclxuICAgICAgICAubWF0LXRvb2xiYXItcm93IHtcclxuICAgICAgICAgIG1pbi1oZWlnaHQ6IDY0cHg7XHJcbiAgICAgICAgfVxyXG4gICAgICAgICYudW5kZXJsaW5lZCB7XHJcbiAgICAgICAgICBtaW4taGVpZ2h0OiA2MnB4O1xyXG4gICAgICAgICAgLm1hdC10b29sYmFyLXJvdyB7XHJcbiAgICAgICAgICAgIG1pbi1oZWlnaHQ6IDYycHg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIG1hdC10b29sYmFyLXJvdy5tYXQtdG9vbGJhci1yb3csXHJcbiAgICAgIC5tYXQtdG9vbGJhci1yb3cge1xyXG4gICAgICAgIHBhZGRpbmc6IDAgMHB4IDAgMjBweDtcclxuICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgIGp1c3RpZnktY29udGVudDogc3BhY2UtYmV0d2VlbjtcclxuICAgICAgICBoZWlnaHQ6IGF1dG87XHJcbiAgICAgIH1cclxuICAgICAgJHt0aGlzLmdldFRoZW1lTG9nbyhpbnB1dHMudGhlbWUpfVxyXG4gICAgICAuZHhjLWxvZ28sXHJcbiAgICAgICAgaW1nIHtcclxuICAgICAgICAgIG1heC1oZWlnaHQ6IDMycHg7XHJcbiAgICAgICAgICB3aWR0aDogYXV0bztcclxuICAgICAgICAgIHZlcnRpY2FsLWFsaWduOiBtaWRkbGU7XHJcblxyXG4gICAgICAgICAgJjpob3ZlciB7XHJcbiAgICAgICAgICAgIGN1cnNvcjogcG9pbnRlcjtcclxuICAgICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICAuY29udGVudCB7XHJcbiAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICBqdXN0aWZ5LWNvbnRlbnQ6IGZsZXgtZW5kO1xyXG4gICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgICAgZmxleC13cmFwOiB3cmFwO1xyXG4gICAgICAgIHdpZHRoOiAxMDAlO1xyXG4gICAgICAgIG92ZXJmbG93OiBoaWRkZW47XHJcbiAgICAgICAgZm9udC1mYW1pbHk6IFwiT3BlbiBTYW5zXCIsIHNhbnMtc2VyaWY7XHJcbiAgICAgICAgJHt0aGlzLnV0aWxzLmdldFBhZGRpbmdzKGlucHV0cy5wYWRkaW5nKX1cclxuICAgICAgfVxyXG5cclxuICAgICAgLmhhbWJ1cmdlciB7XHJcbiAgICAgICAgcGFkZGluZzogJHt0aGlzLnV0aWxzLmdldFBhZGRpbmdzKGlucHV0cy5wYWRkaW5nKX07XHJcbiAgICAgICAgLmhhbWJ1cmdlckl0ZW0ge1xyXG4gICAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICAgIGZsZXgtZGlyZWN0aW9uOiBjb2x1bW47XHJcbiAgICAgICAgICBqdXN0aWZ5LWNvbnRlbnQ6IGNlbnRlcjtcclxuICAgICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgICAgICB3aWR0aDogNTRweDtcclxuICAgICAgICAgICY6aG92ZXIge1xyXG4gICAgICAgICAgICBjdXJzb3I6IHBvaW50ZXI7XHJcbiAgICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6ICR7KGlucHV0cy50aGVtZSA9PT0gXCJsaWdodFwiICYmXHJcbiAgICAgICAgICAgICAgaW5wdXRzLnVuZGVybGluZSkgfHxcclxuICAgICAgICAgICAgKGlucHV0cy50aGVtZSA9PT0gXCJkYXJrXCIgJiYgIWlucHV0cy51bmRlcmxpbmUpXHJcbiAgICAgICAgICAgICAgPyBcInZhcigtLWxpZ2h0R3JleSwgI0Q5RDlEOSlcIlxyXG4gICAgICAgICAgICAgIDogXCJ2YXIoLS1kYXJrR3JleSwgIzY2NjY2NilcIn07XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICAuaGFtYnVyZ2VySWNvbiB7XHJcbiAgICAgICAgICAgIHdpZHRoOiAyNHB4O1xyXG4gICAgICAgICAgICBoZWlnaHQ6IDI0cHg7XHJcbiAgICAgICAgICAgIHN2ZyBwYXRoIHtcclxuICAgICAgICAgICAgICBmaWxsOiAkeyhpbnB1dHMudGhlbWUgPT09IFwibGlnaHRcIiAmJiBpbnB1dHMudW5kZXJsaW5lKSB8fFxyXG4gICAgICAgICAgICAgIChpbnB1dHMudGhlbWUgPT09IFwiZGFya1wiICYmICFpbnB1dHMudW5kZXJsaW5lKVxyXG4gICAgICAgICAgICAgICAgPyBcInZhcigtLWJsYWNrLCBibGFjaylcIlxyXG4gICAgICAgICAgICAgICAgOiBcInZhcigtLXdoaXRlLCB3aGl0ZSlcIn07XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH1cclxuICAgICAgICAgIC5oYW1idXJnZXJUaXRsZSB7XHJcbiAgICAgICAgICAgIGZvbnQtc2l6ZTogMTBweDtcclxuICAgICAgICAgICAgdGV4dC10cmFuc2Zvcm06IHVwcGVyY2FzZTtcclxuICAgICAgICAgICAgZm9udC13ZWlnaHQ6IDYwMDtcclxuICAgICAgICAgICAgbGluZS1oZWlnaHQ6IDE0cHg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIC5vdmVybGF5IHtcclxuICAgICAgICBwb3NpdGlvbjogZml4ZWQ7XHJcbiAgICAgICAgdG9wOiAwO1xyXG4gICAgICAgIGxlZnQ6IDA7XHJcbiAgICAgICAgd2lkdGg6IDEwMHZ3O1xyXG4gICAgICAgIGhlaWdodDogMTAwdmg7XHJcbiAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogIzAwMDAwMGIzO1xyXG4gICAgICAgIHZpc2liaWxpdHk6ICR7aW5wdXRzLmlzTWVudVZpc2libGUgPyBcInZpc2libGVcIiA6IFwiaGlkZGVuXCJ9O1xyXG4gICAgICAgIG9wYWNpdHk6ICR7aW5wdXRzLmlzTWVudVZpc2libGUgPyBcIjFcIiA6IFwiMFwifTtcclxuICAgICAgICBkaXNwbGF5OiAke2lucHV0cy5pbm5lcldpZHRoIDw9IHJlc3BvbnNpdmVTaXplcy5tb2JpbGVMYXJnZVxyXG4gICAgICAgICAgPyBcIm5vbmVcIlxyXG4gICAgICAgICAgOiBcIlwifTtcclxuICAgICAgICB0cmFuc2l0aW9uOiBvcGFjaXR5IDAuMnMgMC4ycyBlYXNlLWluLW91dDtcclxuICAgICAgICB6LWluZGV4OiA5MDA7XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBnZXRSZXNwb25zaXZlTWVudVN0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgZmxleC1kaXJlY3Rpb246IGNvbHVtbjtcclxuICAgICAgYWxpZ24taXRlbXM6IGZsZXgtc3RhcnQ7XHJcbiAgICAgIGp1c3RpZnktY29udGVudDogc3BhY2UtZXZlbmx5O1xyXG4gICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1saWdodEdyZXksICNEOUQ5RDkpO1xyXG4gICAgICBwb3NpdGlvbjogZml4ZWQ7XHJcbiAgICAgIHRvcDogMDtcclxuICAgICAgcmlnaHQ6IDA7XHJcbiAgICAgIHotaW5kZXg6IDEwMDA7XHJcblxyXG4gICAgICBjb2xvcjogdmFyKC0tYmxhY2ssIGJsYWNrKTtcclxuICAgICAgd2lkdGg6ICR7aW5wdXRzLmlubmVyV2lkdGggPD0gcmVzcG9uc2l2ZVNpemVzLmxhcHRvcCAmJlxyXG4gICAgICBpbnB1dHMuaW5uZXJXaWR0aCA+IHJlc3BvbnNpdmVTaXplcy5tb2JpbGVMYXJnZVxyXG4gICAgICAgID8gXCJjYWxjKDYwdncgLSA0MHB4KVwiXHJcbiAgICAgICAgOiBcImNhbGMoMTAwdncgLSA0MHB4KVwifTtcclxuICAgICAgaGVpZ2h0OiAxMDB2aDtcclxuICAgICAgcGFkZGluZzogMjBweDtcclxuXHJcbiAgICAgICR7dGhpcy5jaGVja01lbnVWaXNpYmxlKGlucHV0cy5pc01lbnVWaXNpYmxlKX1cclxuICAgICAgdHJhbnNpdGlvbi1wcm9wZXJ0eTogdHJhbnNmb3JtLCBvcGFjaXR5O1xyXG4gICAgICB0cmFuc2l0aW9uLWR1cmF0aW9uOiAwLjZzO1xyXG4gICAgICB0cmFuc2l0aW9uLXRpbWluZy1mdW5jdGlvbjogZWFzZS1pbi1vdXQ7XHJcblxyXG4gICAgICBqdXN0aWZ5LWNvbnRlbnQ6IGZsZXgtc3RhcnQ7XHJcblxyXG4gICAgICAucmVzcG9uc2l2ZU1lbnUtSGVhZGVyIHtcclxuICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgIGZsZXgtZGlyZWN0aW9uOiByb3c7XHJcbiAgICAgICAgd2lkdGg6IDEwMCU7XHJcbiAgICAgICAgLmNsb3NlSWNvbiB7XHJcbiAgICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgICAganVzdGlmeS1jb250ZW50OiBmbGV4LWVuZDtcclxuICAgICAgICAgIHdpZHRoOiAxMDAlO1xyXG4gICAgICAgICAgJjpob3ZlciB7XHJcbiAgICAgICAgICAgIGN1cnNvcjogcG9pbnRlcjtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIC5tZW51Q29udGVudCB7XHJcbiAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICBmbGV4LWRpcmVjdGlvbjogY29sdW1uO1xyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxufVxyXG4iXX0=