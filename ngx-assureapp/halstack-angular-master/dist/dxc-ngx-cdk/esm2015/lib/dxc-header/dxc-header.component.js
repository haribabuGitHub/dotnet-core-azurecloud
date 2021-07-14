import { Component, Input, HostBinding, Output, EventEmitter, HostListener, ElementRef, } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import { spaces, responsiveSizes } from "../variables";
import { coerceBooleanProperty, coerceNumberProperty } from '@angular/cdk/coercion';
export class DxcHeaderComponent {
    constructor(utils, elRef) {
        this.utils = utils;
        this.elRef = elRef;
        this.onClick = new EventEmitter();
        this.isResponsive = false;
        this.isMenuVisible = false;
        this.isClickDefined = false;
        this.defaultInputs = new BehaviorSubject({
            logoSrc: null,
            logoResponsiveSrc: null,
            margin: null,
            padding: null,
            isResponsive: false,
            isMenuVisible: false,
            innerWidth,
            innerHeight,
            underlined: false,
            tabIndexValue: 0,
        });
    }
    get underlined() {
        return this._underlined;
    }
    set underlined(value) {
        this._underlined = coerceBooleanProperty(value);
    }
    get tabIndexValue() {
        return this._tabIndexValue;
    }
    set tabIndexValue(value) {
        this._tabIndexValue = coerceNumberProperty(value);
    }
    onResize(event) {
        this.innerWidth = event.target.innerWidth;
        this.innerHeight = event.target.innerHeight;
        if (this.innerWidth <= responsiveSizes.tablet) {
            this.isResponsive = true;
        }
        else {
            this.isResponsive = false;
            this.isMenuVisible = false;
        }
        this.updateCss();
    }
    updateCss() {
        if (this.isMenuVisible) {
            this.elRef.nativeElement.ownerDocument.body.style.overflow = "hidden";
        }
        else {
            this.elRef.nativeElement.ownerDocument.body.style.overflow = null;
        }
        this.className = `${this.getDynamicStyle(Object.assign(Object.assign({}, this.defaultInputs.getValue()), { isMenuVisible: this.isMenuVisible, isResponsive: this.isResponsive, innerWidth: this.innerWidth, innerHeight: this.innerHeight }))}`;
        this.responsiveMenu = `${this.getResponsiveMenuStyle(Object.assign(Object.assign({}, this.defaultInputs.getValue()), { isMenuVisible: this.isMenuVisible, isResponsive: this.isResponsive, innerWidth: this.innerWidth, innerHeight: this.innerHeight }))}`;
    }
    ngOnInit() {
        var _a;
        this.isClickDefined = ((_a = this.onClick.observers) === null || _a === void 0 ? void 0 : _a.length) > 0;
        this.innerWidth = window.innerWidth;
        this.innerHeight = window.innerHeight;
        if (this.innerWidth <= responsiveSizes.tablet && !this.isResponsive) {
            this.isResponsive = true;
        }
        else {
            this.isResponsive = false;
        }
        this.updateCss();
    }
    showMenu() {
        this.isMenuVisible = !this.isMenuVisible;
        this.updateCss();
    }
    showMenuKey($event) {
        if ($event.keyCode === 32) {
            this.isMenuVisible = !this.isMenuVisible;
            this.updateCss();
        }
    }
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
    ngOnChanges(changes) {
        const inputs = Object.keys(changes).reduce((result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }, {});
        this.defaultInputs.next(Object.assign(Object.assign({}, this.defaultInputs.getValue()), inputs));
        this.updateCss();
    }
    onClickHandler($event) {
        this.onClick.emit($event);
    }
    checkMenuVisible(isMenuVisible) {
        return css `
      transform: ${isMenuVisible ? "translateX(0)" : "translateX(100vw)"};
      opacity: ${isMenuVisible ? "1" : "0.96"};
    `;
    }
    getLogoDxc() {
        return document.body.getAttribute("header-logo");
    }
    getLogoResponsiveDxc() {
        return document.body.getAttribute("header-logoResponsive");
    }
    getDynamicStyle(inputs) {
        return css `
      display: block;
      width: 100%;
      ${this.getBottomMargin(inputs.margin)}
      .headerAnchor {
        display: flex;
        cursor: ${this.isClickDefined ? "pointer" : "default"};
        ${!this.isClickDefined ? "outline:none;" : ""};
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
      .mat-toolbar-row {
        background: var(--header-backgroundColor);
        color: var(--header-fontColor);
      }
      .underlined {
        .mat-toolbar-row {
          color: var(--header-fontColor);
        }
        border-bottom: 2px solid var(--header-underlinedColor);
      }
      .dxc-logo,
      img {
        max-height: 32px;
        width: auto;
        vertical-align: middle;
      }
      .content {
        display: flex;
        justify-content: flex-end;
        align-items: center;
        flex-wrap: wrap;
        width: 100%;
        overflow: hidden;
        font-family: var(--fontFamily);
        ${this.utils.getPaddings(inputs.padding)}
      }
      .hamburger {
        color: var(--header-fontColor);
        ${this.utils.getPaddings(inputs.padding)}
        .hamburgerItem {
          display: flex;
          flex-direction: column;
          justify-content: center;
          align-items: center;
          width: 54px;
          &:hover {
            cursor: pointer;
            background-color: var(--header-hoverHamburguerColor);
          }
          &:focus {
            outline: var(--header-focusColor) solid 1px;
          }
          .hamburgerIcon {
            width: 24px;
            height: 24px;
            svg path {
              fill: var(--header-hamburguerColor) !important;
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
        height: ${inputs.innerHeight}px;
        background-color: var(--header-overlayColor);
        opacity: 0.7 !important;
        visibility: ${inputs.isMenuVisible ? "visible" : "hidden"};
        display: ${inputs.innerWidth <= responsiveSizes.mobileLarge
            ? "none"
            : ""};
        transition: opacity 0.2s 0.2s ease-in-out;
        z-index: 900;
      }
    `;
    }
    getResponsiveMenuStyle(inputs) {
        return css `
      display: flex;
      flex-direction: column;
      align-items: flex-start;
      justify-content: space-evenly;
      background-color: var(--header-backgroundColorMenu);
      position: fixed;
      top: 0;
      right: 0;
      z-index: 1000;

      color: var(--header-fontColorMenu);
      width: ${inputs.innerWidth <= responsiveSizes.laptop &&
            inputs.innerWidth > responsiveSizes.mobileLarge
            ? "calc(60vw - 40px)"
            : "calc(100vw - 40px)"};
      height: ${inputs.innerHeight}px;
      padding: 20px;

      ${this.checkMenuVisible(inputs.isMenuVisible)}
      transition-property: transform, opacity;
      transition-duration: 0.6s;
      transition-timing-function: ease-in-out;

      justify-content: flex-start;

      overflow-y: auto;

      .responsiveMenu-Header {
        display: flex;
        flex-direction: row;
        justify-content: space-between;
        width: 100%;
        .closeIcon {
          display: flex;
          justify-content: flex-end;
          width: 24px;
          &:hover {
            cursor: pointer;
          }
          &:focus {
            outline: var(--header-focusColor) solid 1px;
          }
          svg {
            fill: var(--header-fontColorMenu);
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
                template: "<mat-toolbar [ngClass]=\"underlined ? 'underlined' : ''\">\r\n  <mat-toolbar-row>\r\n    <a class=\"headerAnchor\" (click)=\"onClickHandler($event)\" [tabindex]=\"isClickDefined ? tabIndexValue : -1\">\r\n      <img [src]=\"getLogoDxc()\" *ngIf=\"!logoSrc\" />\r\n      <img *ngIf=\"logoSrc\" src=\"{{ logoSrc }}\" />\r\n    </a>\r\n    <div class=\"hamburger\">\r\n      <span\r\n        id=\"hamburguer\"\r\n        [tabindex]=\"tabIndexValue\"\r\n        (keydown)=\"showMenuKey($event)\"\r\n        (click)=\"showMenu()\"\r\n        *ngIf=\"isResponsive\"\r\n        class=\"hamburgerItem\"\r\n      >\r\n        <div class=\"hamburgerIcon\">\r\n          <svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\">\r\n            <path\r\n              d=\"M3,8H21a1,1,0,0,0,0-2H3A1,1,0,0,0,3,8Zm18,8H3a1,1,0,0,0,0,2H21a1,1,0,0,0,0-2Zm0-5H3a1,1,0,0,0,0,2H21a1,1,0,0,0,0-2Z\"\r\n              fill=\"white\"\r\n            />\r\n          </svg>\r\n        </div>\r\n        <span class=\"hamburgerTitle\">Menu</span>\r\n      </span>\r\n    </div>\r\n\r\n    <div *ngIf=\"!isResponsive\" class=\"content\">\r\n      <ng-content select=\"[id=unresponsive]\"></ng-content>\r\n    </div>\r\n  </mat-toolbar-row>\r\n</mat-toolbar>\r\n<div [class]=\"responsiveMenu\">\r\n  <div class=\"responsiveMenu-Header\">\r\n    <a class=\"headerAnchor\" (click)=\"onClickHandler($event)\" [tabindex]=\"isClickDefined ? tabIndexValue : -1\">\r\n      <img [src]=\"getLogoResponsiveDxc()\" *ngIf=\"!logoResponsiveSrc\" />\r\n      <img *ngIf=\"logoResponsiveSrc\" src=\"{{ logoResponsiveSrc }}\" />\r\n    </a>\r\n    <div\r\n      class=\"closeIcon\"\r\n      (keydown)=\"showMenuKey($event)\"\r\n      (click)=\"showMenu()\"\r\n      id=\"closeIcon\"\r\n      [tabIndex]=\"tabIndexValue\"\r\n    >\r\n      <svg\r\n        xmlns=\"http://www.w3.org/2000/svg\"\r\n        width=\"24\"\r\n        height=\"24\"\r\n        viewBox=\"0 0 24 24\"\r\n      >\r\n        <path\r\n          d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\"\r\n        />\r\n        <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n      </svg>\r\n    </div>\r\n  </div>\r\n  <div class=\"menuContent\">\r\n    <ng-content select=\"[id=responsive]\"></ng-content>\r\n  </div>\r\n</div>\r\n<div (click)=\"showMenu()\" *ngIf=\"isMenuVisible\" class=\"overlay\"></div>\r\n",
                providers: [CssUtils]
            },] }
];
DxcHeaderComponent.ctorParameters = () => [
    { type: CssUtils },
    { type: ElementRef }
];
DxcHeaderComponent.propDecorators = {
    className: [{ type: HostBinding, args: ["class",] }],
    logoSrc: [{ type: Input }],
    logoResponsiveSrc: [{ type: Input }],
    margin: [{ type: Input }],
    padding: [{ type: Input }],
    underlined: [{ type: Input }],
    tabIndexValue: [{ type: Input }],
    onClick: [{ type: Output }],
    onResize: [{ type: HostListener, args: ["window:resize", ["$event"],] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWhlYWRlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290IjoiQzovUHJvamVjdC9Bc3N1cmVDbGFpbXNEZXYvQXNzdXJlQ2xhaW1zRGV2L25neC1hc3N1cmVhcHAvaGFsc3RhY2stYW5ndWxhci1tYXN0ZXIvcHJvamVjdHMvZHhjLW5neC1jZGsvc3JjLyIsInNvdXJjZXMiOlsibGliL2R4Yy1oZWFkZXIvZHhjLWhlYWRlci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUNMLFNBQVMsRUFDVCxLQUFLLEVBQ0wsV0FBVyxFQUVYLE1BQU0sRUFDTixZQUFZLEVBRVosWUFBWSxFQUNaLFVBQVUsR0FDWCxNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQzlCLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUNwQyxPQUFPLEVBQUUsTUFBTSxFQUFFLGVBQWUsRUFBRSxNQUFNLGNBQWMsQ0FBQztBQUN2RCxPQUFPLEVBQUUscUJBQXFCLEVBQUUsb0JBQW9CLEVBQUUsTUFBTSx1QkFBdUIsQ0FBQztBQU9wRixNQUFNLE9BQU8sa0JBQWtCO0lBMEQ3QixZQUFvQixLQUFlLEVBQVUsS0FBaUI7UUFBMUMsVUFBSyxHQUFMLEtBQUssQ0FBVTtRQUFVLFVBQUssR0FBTCxLQUFLLENBQVk7UUFuQ3BELFlBQU8sR0FBRyxJQUFJLFlBQVksRUFBTyxDQUFDO1FBRTVDLGlCQUFZLEdBQUcsS0FBSyxDQUFDO1FBQ3JCLGtCQUFhLEdBQUcsS0FBSyxDQUFDO1FBSXRCLG1CQUFjLEdBQUcsS0FBSyxDQUFDO1FBRXZCLGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsT0FBTyxFQUFFLElBQUk7WUFDYixpQkFBaUIsRUFBRSxJQUFJO1lBQ3ZCLE1BQU0sRUFBRSxJQUFJO1lBQ1osT0FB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QVc7OztzQkFHZCxNQUFNLENBQUMsYUFBYSxDQUFDLENBQUMsQ0FBQyxTQUFTLENBQUMsQ0FBQyxDQUFDLFFBQVE7bUJBQzlDLE1BQU0sQ0FBQyxVQUFVLElBQUksZUFBZSxDQUFDLFdBQVc7WUFDekQsQ0FBQyxDQUFDLE1BQU07WUFDUixDQUFDLENBQUMsRUFBRTs7OztLQUlULENBQUM7SUFDSixDQUFDO0lBRUQsc0JBQXNCLENBQUMsTUFBTTtRQUMzQixPQUFPLEdBQUcsQ0FBQTs7Ozs7Ozs7Ozs7O2VBWUMsTUFBTSxDQUFDLFVBQVUsSUFBSSxlQUFlLENBQUMsTUFBTTtZQUNwRCxNQUFNLENBQUMsVUFBVSxHQUFHLGVBQWUsQ0FBQyxXQUFXO1lBQzdDLENBQUMsQ0FBQyxtQkFBbUI7WUFDckIsQ0FBQyxDQUFDLG9CQUFvQjtnQkFDZCxNQUFNLENBQUMsV0FBVzs7O1FBRzFCLElBQUksQ0FBQyxnQkFBZ0IsQ0FBQyxNQUFNLENBQUMsYUFBYSxDQUFDOzs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7O0tBa0M5QyxDQUFDO0lBQ0osQ0FBQzs7O1lBelRGLFNBQVMsU0FBQztnQkFDVCxRQUFRLEVBQUUsWUFBWTtnQkFDdEIsczJFQUEwQztnQkFDMUMsU0FBUyxFQUFFLENBQUMsUUFBUSxDQUFDO2FBQ3RCOzs7WUFSUSxRQUFRO1lBSmYsVUFBVTs7O3dCQWNULFdBQVcsU0FBQyxPQUFPO3NCQUNuQixLQUFLO2dDQUNMLEtBQUs7cUJBQ0wsS0FBSztzQkFDTCxLQUFLO3lCQUNMLEtBQUs7NEJBUUwsS0FBSztzQkFTTCxNQUFNO3VCQXNCTixZQUFZLFNBQUMsZUFBZSxFQUFFLENBQUMsUUFBUSxDQUFDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgSW5wdXQsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgT25DaGFuZ2VzLFxyXG4gIE91dHB1dCxcclxuICBFdmVudEVtaXR0ZXIsXHJcbiAgU2ltcGxlQ2hhbmdlcyxcclxuICBIb3N0TGlzdGVuZXIsXHJcbiAgRWxlbWVudFJlZixcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tIFwicnhqc1wiO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gXCIuLi91dGlsc1wiO1xyXG5pbXBvcnQgeyBzcGFjZXMsIHJlc3BvbnNpdmVTaXplcyB9IGZyb20gXCIuLi92YXJpYWJsZXNcIjtcclxuaW1wb3J0IHsgY29lcmNlQm9vbGVhblByb3BlcnR5LCBjb2VyY2VOdW1iZXJQcm9wZXJ0eSB9IGZyb20gJ0Bhbmd1bGFyL2Nkay9jb2VyY2lvbic7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtaGVhZGVyXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtaGVhZGVyLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHNdLFxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjSGVhZGVyQ29tcG9uZW50IGltcGxlbWVudHMgT25DaGFuZ2VzIHtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzc1wiKSBjbGFzc05hbWU7XHJcbiAgQElucHV0KCkgbG9nb1NyYzogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGxvZ29SZXNwb25zaXZlU3JjOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgbWFyZ2luOiBhbnk7XHJcbiAgQElucHV0KCkgcGFkZGluZzogYW55O1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHVuZGVybGluZWQoKTogYm9vbGVhbiB7XHJcbiAgICByZXR1cm4gdGhpcy5fdW5kZXJsaW5lZDtcclxuICB9XHJcbiAgc2V0IHVuZGVybGluZWQodmFsdWU6IGJvb2xlYW4pIHtcclxuICAgIHRoaXMuX3VuZGVybGluZWQgPSBjb2VyY2VCb29sZWFuUHJvcGVydHkodmFsdWUpO1xyXG4gIH1cclxuICBwcml2YXRlIF91bmRlcmxpbmVkO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHRhYkluZGV4VmFsdWUoKTogbnVtYmVyIHtcclxuICAgIHJldHVybiB0aGlzLl90YWJJbmRleFZhbHVlO1xyXG4gIH1cclxuICBzZXQgdGFiSW5kZXhWYWx1ZSh2YWx1ZTogbnVtYmVyKSB7XHJcbiAgICB0aGlzLl90YWJJbmRleFZhbHVlID0gY29lcmNlTnVtYmVyUHJvcGVydHkodmFsdWUpO1xyXG4gIH1cclxuICBwcml2YXRlIF90YWJJbmRleFZhbHVlO1xyXG5cclxuICBAT3V0cHV0KCkgb25DbGljayA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICBpc1Jlc3BvbnNpdmUgPSBmYWxzZTtcclxuICBpc01lbnVWaXNpYmxlID0gZmFsc2U7XHJcbiAgaW5uZXJXaWR0aDtcclxuICBpbm5lckhlaWdodDtcclxuICByZXNwb25zaXZlTWVudTogc3RyaW5nO1xyXG4gIGlzQ2xpY2tEZWZpbmVkID0gZmFsc2U7XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgbG9nb1NyYzogbnVsbCxcclxuICAgIGxvZ29SZXNwb25zaXZlU3JjOiBudWxsLFxyXG4gICAgbWFyZ2luOiBudWxsLFxyXG4gICAgcGFkZGluZzogbnVsbCxcclxuICAgIGlzUmVzcG9uc2l2ZTogZmFsc2UsXHJcbiAgICBpc01lbnVWaXNpYmxlOiBmYWxzZSxcclxuICAgIGlubmVyV2lkdGgsXHJcbiAgICBpbm5lckhlaWdodCxcclxuICAgIHVuZGVybGluZWQ6ZmFsc2UsXHJcbiAgICB0YWJJbmRleFZhbHVlOiAwLFxyXG4gIH0pO1xyXG5cclxuICBASG9zdExpc3RlbmVyKFwid2luZG93OnJlc2l6ZVwiLCBbXCIkZXZlbnRcIl0pXHJcbiAgb25SZXNpemUoZXZlbnQpIHtcclxuICAgIHRoaXMuaW5uZXJXaWR0aCA9IGV2ZW50LnRhcmdldC5pbm5lcldpZHRoO1xyXG4gICAgdGhpcy5pbm5lckhlaWdodCA9IGV2ZW50LnRhcmdldC5pbm5lckhlaWdodDtcclxuICAgIGlmICh0aGlzLmlubmVyV2lkdGggPD0gcmVzcG9uc2l2ZVNpemVzLnRhYmxldCkge1xyXG4gICAgICB0aGlzLmlzUmVzcG9uc2l2ZSA9IHRydWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzUmVzcG9uc2l2ZSA9IGZhbHNlO1xyXG4gICAgICB0aGlzLmlzTWVudVZpc2libGUgPSBmYWxzZTtcclxuICAgIH1cclxuICAgIHRoaXMudXBkYXRlQ3NzKCk7XHJcbiAgfVxyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIHV0aWxzOiBDc3NVdGlscywgcHJpdmF0ZSBlbFJlZjogRWxlbWVudFJlZikge31cclxuXHJcbiAgdXBkYXRlQ3NzKCkge1xyXG4gICAgaWYgKHRoaXMuaXNNZW51VmlzaWJsZSkge1xyXG4gICAgICB0aGlzLmVsUmVmLm5hdGl2ZUVsZW1lbnQub3duZXJEb2N1bWVudC5ib2R5LnN0eWxlLm92ZXJmbG93ID0gXCJoaWRkZW5cIjtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuZWxSZWYubmF0aXZlRWxlbWVudC5vd25lckRvY3VtZW50LmJvZHkuc3R5bGUub3ZlcmZsb3cgPSBudWxsO1xyXG4gICAgfVxyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh7XHJcbiAgICAgIC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLFxyXG4gICAgICBpc01lbnVWaXNpYmxlOiB0aGlzLmlzTWVudVZpc2libGUsXHJcbiAgICAgIGlzUmVzcG9uc2l2ZTogdGhpcy5pc1Jlc3BvbnNpdmUsXHJcbiAgICAgIGlubmVyV2lkdGg6IHRoaXMuaW5uZXJXaWR0aCxcclxuICAgICAgaW5uZXJIZWlnaHQ6IHRoaXMuaW5uZXJIZWlnaHQsXHJcbiAgICB9KX1gO1xyXG5cclxuICAgIHRoaXMucmVzcG9uc2l2ZU1lbnUgPSBgJHt0aGlzLmdldFJlc3BvbnNpdmVNZW51U3R5bGUoe1xyXG4gICAgICAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSxcclxuICAgICAgaXNNZW51VmlzaWJsZTogdGhpcy5pc01lbnVWaXNpYmxlLFxyXG4gICAgICBpc1Jlc3BvbnNpdmU6IHRoaXMuaXNSZXNwb25zaXZlLFxyXG4gICAgICBpbm5lcldpZHRoOiB0aGlzLmlubmVyV2lkdGgsXHJcbiAgICAgIGlubmVySGVpZ2h0OiB0aGlzLmlubmVySGVpZ2h0LFxyXG4gICAgfSl9YDtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuaXNDbGlja0RlZmluZWQgPSB0aGlzLm9uQ2xpY2sub2JzZXJ2ZXJzPy5sZW5ndGggPiAwO1xyXG4gICAgdGhpcy5pbm5lcldpZHRoID0gd2luZG93LmlubmVyV2lkdGg7XHJcbiAgICB0aGlzLmlubmVySGVpZ2h0ID0gd2luZG93LmlubmVySGVpZ2h0O1xyXG4gICAgaWYgKHRoaXMuaW5uZXJXaWR0aCA8PSByZXNwb25zaXZlU2l6ZXMudGFibGV0ICYmICF0aGlzLmlzUmVzcG9uc2l2ZSkge1xyXG4gICAgICB0aGlzLmlzUmVzcG9uc2l2ZSA9IHRydWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzUmVzcG9uc2l2ZSA9IGZhbHNlO1xyXG4gICAgfVxyXG4gICAgdGhpcy51cGRhdGVDc3MoKTtcclxuICB9XHJcblxyXG4gIHNob3dNZW51KCkge1xyXG4gICAgdGhpcy5pc01lbnVWaXNpYmxlID0gIXRoaXMuaXNNZW51VmlzaWJsZTtcclxuICAgIHRoaXMudXBkYXRlQ3NzKCk7XHJcbiAgfVxyXG5cclxuICBzaG93TWVudUtleSgkZXZlbnQpIHtcclxuICAgIGlmICgkZXZlbnQua2V5Q29kZSA9PT0gMzIpIHtcclxuICAgICAgdGhpcy5pc01lbnVWaXNpYmxlID0gIXRoaXMuaXNNZW51VmlzaWJsZTtcclxuICAgICAgdGhpcy51cGRhdGVDc3MoKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGdldEJvdHRvbU1hcmdpbihtYXJnaW4pIHtcclxuICAgIHJldHVybiBtYXJnaW4gJiYgdHlwZW9mIG1hcmdpbiAhPT0gXCJvYmplY3RcIlxyXG4gICAgICA/IGNzc2BcclxuICAgICAgICAgIG1hcmdpbi1ib3R0b206ICR7c3BhY2VzW21hcmdpbl19O1xyXG4gICAgICAgIGBcclxuICAgICAgOiBtYXJnaW4gJiYgbWFyZ2luICE9PSBudWxsXHJcbiAgICAgID8gY3NzYFxyXG4gICAgICAgICAgbWFyZ2luLWJvdHRvbTogJHtzcGFjZXNbbWFyZ2luW1wiYm90dG9tXCJdXX07XHJcbiAgICAgICAgYFxyXG4gICAgICA6IGNzc2BcclxuICAgICAgICAgIG1hcmdpbi1ib3R0b206IDBweDtcclxuICAgICAgICBgO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy51cGRhdGVDc3MoKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkNsaWNrSGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNsaWNrLmVtaXQoJGV2ZW50KTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBjaGVja01lbnVWaXNpYmxlKGlzTWVudVZpc2libGUpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIHRyYW5zZm9ybTogJHtpc01lbnVWaXNpYmxlID8gXCJ0cmFuc2xhdGVYKDApXCIgOiBcInRyYW5zbGF0ZVgoMTAwdncpXCJ9O1xyXG4gICAgICBvcGFjaXR5OiAke2lzTWVudVZpc2libGUgPyBcIjFcIiA6IFwiMC45NlwifTtcclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBnZXRMb2dvRHhjKCkge1xyXG4gICAgcmV0dXJuIGRvY3VtZW50LmJvZHkuZ2V0QXR0cmlidXRlKFwiaGVhZGVyLWxvZ29cIik7XHJcbiAgfVxyXG5cclxuICBnZXRMb2dvUmVzcG9uc2l2ZUR4YygpIHtcclxuICAgIHJldHVybiBkb2N1bWVudC5ib2R5LmdldEF0dHJpYnV0ZShcImhlYWRlci1sb2dvUmVzcG9uc2l2ZVwiKTtcclxuICB9XHJcblxyXG4gIGdldER5bmFtaWNTdHlsZShpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIGRpc3BsYXk6IGJsb2NrO1xyXG4gICAgICB3aWR0aDogMTAwJTtcclxuICAgICAgJHt0aGlzLmdldEJvdHRvbU1hcmdpbihpbnB1dHMubWFyZ2luKX1cclxuICAgICAgLmhlYWRlckFuY2hvciB7XHJcbiAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICBjdXJzb3I6ICR7dGhpcy5pc0NsaWNrRGVmaW5lZCA/IFwicG9pbnRlclwiIDogXCJkZWZhdWx0XCJ9O1xyXG4gICAgICAgICR7IXRoaXMuaXNDbGlja0RlZmluZWQgPyBcIm91dGxpbmU6bm9uZTtcIiA6IFwiXCJ9O1xyXG4gICAgICB9XHJcbiAgICAgIC5tYXQtdG9vbGJhciB7XHJcbiAgICAgICAgZm9udC1zaXplOiB1bnNldDtcclxuICAgICAgICAubWF0LXRvb2xiYXItcm93IHtcclxuICAgICAgICAgIG1pbi1oZWlnaHQ6IDY0cHg7XHJcbiAgICAgICAgfVxyXG4gICAgICAgICYudW5kZXJsaW5lZCB7XHJcbiAgICAgICAgICBtaW4taGVpZ2h0OiA2MnB4O1xyXG4gICAgICAgICAgLm1hdC10b29sYmFyLXJvdyB7XHJcbiAgICAgICAgICAgIG1pbi1oZWlnaHQ6IDYycHg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIG1hdC10b29sYmFyLXJvdy5tYXQtdG9vbGJhci1yb3csXHJcbiAgICAgIC5tYXQtdG9vbGJhci1yb3cge1xyXG4gICAgICAgIHBhZGRpbmc6IDAgMHB4IDAgMjBweDtcclxuICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgIGp1c3RpZnktY29udGVudDogc3BhY2UtYmV0d2VlbjtcclxuICAgICAgICBoZWlnaHQ6IGF1dG87XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC10b29sYmFyLXJvdyB7XHJcbiAgICAgICAgYmFja2dyb3VuZDogdmFyKC0taGVhZGVyLWJhY2tncm91bmRDb2xvcik7XHJcbiAgICAgICAgY29sb3I6IHZhcigtLWhlYWRlci1mb250Q29sb3IpO1xyXG4gICAgICB9XHJcbiAgICAgIC51bmRlcmxpbmVkIHtcclxuICAgICAgICAubWF0LXRvb2xiYXItcm93IHtcclxuICAgICAgICAgIGNvbG9yOiB2YXIoLS1oZWFkZXItZm9udENvbG9yKTtcclxuICAgICAgICB9XHJcbiAgICAgICAgYm9yZGVyLWJvdHRvbTogMnB4IHNvbGlkIHZhcigtLWhlYWRlci11bmRlcmxpbmVkQ29sb3IpO1xyXG4gICAgICB9XHJcbiAgICAgIC5keGMtbG9nbyxcclxuICAgICAgaW1nIHtcclxuICAgICAgICBtYXgtaGVpZ2h0OiAzMnB4O1xyXG4gICAgICAgIHdpZHRoOiBhdXRvO1xyXG4gICAgICAgIHZlcnRpY2FsLWFsaWduOiBtaWRkbGU7XHJcbiAgICAgIH1cclxuICAgICAgLmNvbnRlbnQge1xyXG4gICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAganVzdGlmeS1jb250ZW50OiBmbGV4LWVuZDtcclxuICAgICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG4gICAgICAgIGZsZXgtd3JhcDogd3JhcDtcclxuICAgICAgICB3aWR0aDogMTAwJTtcclxuICAgICAgICBvdmVyZmxvdzogaGlkZGVuO1xyXG4gICAgICAgIGZvbnQtZmFtaWx5OiB2YXIoLS1mb250RmFtaWx5KTtcclxuICAgICAgICAke3RoaXMudXRpbHMuZ2V0UGFkZGluZ3MoaW5wdXRzLnBhZGRpbmcpfVxyXG4gICAgICB9XHJcbiAgICAgIC5oYW1idXJnZXIge1xyXG4gICAgICAgIGNvbG9yOiB2YXIoLS1oZWFkZXItZm9udENvbG9yKTtcclxuICAgICAgICAke3RoaXMudXRpbHMuZ2V0UGFkZGluZ3MoaW5wdXRzLnBhZGRpbmcpfVxyXG4gICAgICAgIC5oYW1idXJnZXJJdGVtIHtcclxuICAgICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgICBmbGV4LWRpcmVjdGlvbjogY29sdW1uO1xyXG4gICAgICAgICAganVzdGlmeS1jb250ZW50OiBjZW50ZXI7XHJcbiAgICAgICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG4gICAgICAgICAgd2lkdGg6IDU0cHg7XHJcbiAgICAgICAgICAmOmhvdmVyIHtcclxuICAgICAgICAgICAgY3Vyc29yOiBwb2ludGVyO1xyXG4gICAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1oZWFkZXItaG92ZXJIYW1idXJndWVyQ29sb3IpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgJjpmb2N1cyB7XHJcbiAgICAgICAgICAgIG91dGxpbmU6IHZhcigtLWhlYWRlci1mb2N1c0NvbG9yKSBzb2xpZCAxcHg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICAuaGFtYnVyZ2VySWNvbiB7XHJcbiAgICAgICAgICAgIHdpZHRoOiAyNHB4O1xyXG4gICAgICAgICAgICBoZWlnaHQ6IDI0cHg7XHJcbiAgICAgICAgICAgIHN2ZyBwYXRoIHtcclxuICAgICAgICAgICAgICBmaWxsOiB2YXIoLS1oZWFkZXItaGFtYnVyZ3VlckNvbG9yKSAhaW1wb3J0YW50O1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICAuaGFtYnVyZ2VyVGl0bGUge1xyXG4gICAgICAgICAgICBmb250LXNpemU6IDEwcHg7XHJcbiAgICAgICAgICAgIHRleHQtdHJhbnNmb3JtOiB1cHBlcmNhc2U7XHJcbiAgICAgICAgICAgIGZvbnQtd2VpZ2h0OiA2MDA7XHJcbiAgICAgICAgICAgIGxpbmUtaGVpZ2h0OiAxNHB4O1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICAub3ZlcmxheSB7XHJcbiAgICAgICAgcG9zaXRpb246IGZpeGVkO1xyXG4gICAgICAgIHRvcDogMDtcclxuICAgICAgICBsZWZ0OiAwO1xyXG4gICAgICAgIHdpZHRoOiAxMDB2dztcclxuICAgICAgICBoZWlnaHQ6ICR7aW5wdXRzLmlubmVySGVpZ2h0fXB4O1xyXG4gICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLWhlYWRlci1vdmVybGF5Q29sb3IpO1xyXG4gICAgICAgIG9wYWNpdHk6IDAuNyAhaW1wb3J0YW50O1xyXG4gICAgICAgIHZpc2liaWxpdHk6ICR7aW5wdXRzLmlzTWVudVZpc2libGUgPyBcInZpc2libGVcIiA6IFwiaGlkZGVuXCJ9O1xyXG4gICAgICAgIGRpc3BsYXk6ICR7aW5wdXRzLmlubmVyV2lkdGggPD0gcmVzcG9uc2l2ZVNpemVzLm1vYmlsZUxhcmdlXHJcbiAgICAgICAgICA/IFwibm9uZVwiXHJcbiAgICAgICAgICA6IFwiXCJ9O1xyXG4gICAgICAgIHRyYW5zaXRpb246IG9wYWNpdHkgMC4ycyAwLjJzIGVhc2UtaW4tb3V0O1xyXG4gICAgICAgIHotaW5kZXg6IDkwMDtcclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIGdldFJlc3BvbnNpdmVNZW51U3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICBmbGV4LWRpcmVjdGlvbjogY29sdW1uO1xyXG4gICAgICBhbGlnbi1pdGVtczogZmxleC1zdGFydDtcclxuICAgICAganVzdGlmeS1jb250ZW50OiBzcGFjZS1ldmVubHk7XHJcbiAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLWhlYWRlci1iYWNrZ3JvdW5kQ29sb3JNZW51KTtcclxuICAgICAgcG9zaXRpb246IGZpeGVkO1xyXG4gICAgICB0b3A6IDA7XHJcbiAgICAgIHJpZ2h0OiAwO1xyXG4gICAgICB6LWluZGV4OiAxMDAwO1xyXG5cclxuICAgICAgY29sb3I6IHZhcigtLWhlYWRlci1mb250Q29sb3JNZW51KTtcclxuICAgICAgd2lkdGg6ICR7aW5wdXRzLmlubmVyV2lkdGggPD0gcmVzcG9uc2l2ZVNpemVzLmxhcHRvcCAmJlxyXG4gICAgICBpbnB1dHMuaW5uZXJXaWR0aCA+IHJlc3BvbnNpdmVTaXplcy5tb2JpbGVMYXJnZVxyXG4gICAgICAgID8gXCJjYWxjKDYwdncgLSA0MHB4KVwiXHJcbiAgICAgICAgOiBcImNhbGMoMTAwdncgLSA0MHB4KVwifTtcclxuICAgICAgaGVpZ2h0OiAke2lucHV0cy5pbm5lckhlaWdodH1weDtcclxuICAgICAgcGFkZGluZzogMjBweDtcclxuXHJcbiAgICAgICR7dGhpcy5jaGVja01lbnVWaXNpYmxlKGlucHV0cy5pc01lbnVWaXNpYmxlKX1cclxuICAgICAgdHJhbnNpdGlvbi1wcm9wZXJ0eTogdHJhbnNmb3JtLCBvcGFjaXR5O1xyXG4gICAgICB0cmFuc2l0aW9uLWR1cmF0aW9uOiAwLjZzO1xyXG4gICAgICB0cmFuc2l0aW9uLXRpbWluZy1mdW5jdGlvbjogZWFzZS1pbi1vdXQ7XHJcblxyXG4gICAgICBqdXN0aWZ5LWNvbnRlbnQ6IGZsZXgtc3RhcnQ7XHJcblxyXG4gICAgICBvdmVyZmxvdy15OiBhdXRvO1xyXG5cclxuICAgICAgLnJlc3BvbnNpdmVNZW51LUhlYWRlciB7XHJcbiAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICBmbGV4LWRpcmVjdGlvbjogcm93O1xyXG4gICAgICAgIGp1c3RpZnktY29udGVudDogc3BhY2UtYmV0d2VlbjtcclxuICAgICAgICB3aWR0aDogMTAwJTtcclxuICAgICAgICAuY2xvc2VJY29uIHtcclxuICAgICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgICBqdXN0aWZ5LWNvbnRlbnQ6IGZsZXgtZW5kO1xyXG4gICAgICAgICAgd2lkdGg6IDI0cHg7XHJcbiAgICAgICAgICAmOmhvdmVyIHtcclxuICAgICAgICAgICAgY3Vyc29yOiBwb2ludGVyO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgJjpmb2N1cyB7XHJcbiAgICAgICAgICAgIG91dGxpbmU6IHZhcigtLWhlYWRlci1mb2N1c0NvbG9yKSBzb2xpZCAxcHg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBzdmcge1xyXG4gICAgICAgICAgICBmaWxsOiB2YXIoLS1oZWFkZXItZm9udENvbG9yTWVudSk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcblxyXG4gICAgICAubWVudUNvbnRlbnQge1xyXG4gICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgZmxleC1kaXJlY3Rpb246IGNvbHVtbjtcclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcbn1cclxuIl19