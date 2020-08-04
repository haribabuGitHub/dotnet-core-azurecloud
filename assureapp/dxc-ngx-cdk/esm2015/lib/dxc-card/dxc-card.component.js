/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-card/dxc-card.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, Output, HostBinding, ViewChild, ElementRef, EventEmitter } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
export class DxcCardComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
        this.utils = utils;
        this.onClick = new EventEmitter();
        this.isLight = true;
        this.isDark = false;
        this.defaultInputs = new BehaviorSubject({
            imageSrc: null,
            imagePosition: "before",
            imagePadding: null,
            imageCover: false,
            imageBgColor: "black",
            outlined: false,
            theme: "light",
            margin: null,
            linkHref: null
        });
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
    }
    /**
     * @return {?}
     */
    ngAfterContentChecked() {
        if (this.content &&
            this.content.nativeElement &&
            this.content.nativeElement.children.length > 0) {
            this.content.nativeElement.classList.add("childComponents");
            this.content.nativeElement.parentElement.classList.add("hasChildren");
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
     * @param {?} theme
     * @param {?} href
     * @param {?} outlined
     * @return {?}
     */
    applyTheme(theme, href, outlined) {
        if (theme === "dark") {
            return css `
        mat-card {
          background-color: var(--black, black);
          color: white;
          ${!outlined
                ? this.utils.getBoxShadow("1")
                : this.utils.getBoxShadow(0)}
        }

        mat-card.outlined {
          border: solid white 2px;
          color: white;
          max-width: 396px;
          max-height: 216px;
        }
        mat-card:hover {
          ${!outlined
                ? this.utils.getBoxShadow(this.getShadowDepthOnHover(href))
                : this.utils.getBoxShadow("1")}
        }
        mat-card.outlined:hover {
          ${this.getBorderOnHover(href)}
        }
      `;
        }
        else if (theme === "medium") {
            return css `
        mat-card {
          background-color: var(--lightBlack, #212121);
          color: white;
          ${!outlined
                ? this.utils.getBoxShadow("1")
                : this.utils.getBoxShadow(0)}
        }

        mat-card.outlined {
          border: solid white 2px;
          color: white;
          max-width: 396px;
          max-height: 216px;
        }
        mat-card:hover {
          ${!outlined
                ? this.utils.getBoxShadow(this.getShadowDepthOnHover(href))
                : this.utils.getBoxShadow("1")}
        }
        mat-card.outlined:hover {
          ${this.getBorderOnHover(href)}
        }
      `;
        }
        else {
            return css `
        mat-card {
          background-color: var(--white, white);
          color: black;
          ${!outlined
                ? this.utils.getBoxShadow("1")
                : this.utils.getBoxShadow(0)}
        }

        mat-card.outlined {
          border: solid black 2px;
          color: black;
          max-width: 396px;
          max-height: 216px;
        }
        mat-card:hover {
          ${!outlined
                ? this.utils.getBoxShadow(this.getShadowDepthOnHover(href))
                : this.utils.getBoxShadow("1")}
        }
        mat-card.outlined:hover {
          ${this.getBorderOnHover(href)}
        }
      `;
        }
    }
    /**
     * @param {?} href
     * @return {?}
     */
    getCursor(href) {
        if (this.onClick.observers.length > 0 || href) {
            return css `
        cursor: pointer;
      `;
        }
        else {
            return css ``;
        }
    }
    /**
     * @param {?} href
     * @return {?}
     */
    getBorderOnHover(href) {
        if (this.onClick.observers.length > 0 || href) {
            return css `
        border-color: var(--yellow, #FFED00);
      `;
        }
        else {
            return css ``;
        }
    }
    /**
     * @param {?} href
     * @return {?}
     */
    getShadowDepthOnHover(href) {
        if (this.onClick.observers.length > 0 || href) {
            return "2";
        }
        else {
            return "1";
        }
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      display: inline-flex;
      mat-card {
        ${this.utils.getMargins(inputs.margin)}
        ${this.getCursor(inputs.linkHref)}
        font-size: 14px;
        display: inline-flex;
        width: 400px;
        height: 220px;
        padding: 0px;
        .content {
          overflow: hidden;
          width: 260px;
        }
        img {
          height: 100%;
          ${this.utils.calculateWidthWithSize("140px", inputs.imagePadding)}
          ${inputs.imageCover ? css `object-fit: cover` : css `object-fit: contain`};
        }

        .imageContainer {
          display: inline-flex;
          background-color: ${inputs.imageBgColor};
          ${this.utils.calculateWidthWithSize("140px", inputs.imagePadding)}
          ${this.utils.getPaddings(inputs.imagePadding)}
        }
      }

      mat-card.after {
        flex-direction: row-reverse;
        align-items: stretch;
      }

      mat-card.before {
        flex-direction: row;
        align-items: stretch;
      }

      mat-card.above {
        flex-direction: column;
        align-items: center;
      }

      mat-card.below {
        flex-direction: column-reverse;
        align-items: center;
      }

      mat-card.before {
        .imageContainer {
          img {
            border-top-left-radius: 4px;
            border-bottom-left-radius: 4px;
          }
          border-top-left-radius: 4px;
          border-bottom-left-radius: 4px;
        }
      }

      mat-card.after {
        .imageContainer {
          img {
            border-top-right-radius: 4px;
            border-bottom-right-radius: 4px;
          }
          border-top-right-radius: 4px;
          border-bottom-right-radius: 4px;
        }
      }

      ${this.applyTheme(inputs.theme, inputs.linkHref, inputs.outlined)}
    `;
    }
}
DxcCardComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-card",
                template: "<mat-card\r\n  (click)=\"onClickHandler($event)\"\r\n  [ngClass]=\"[\r\n    outlined ? 'outlined' : '',\r\n    imagePosition === 'before'\r\n      ? 'before'\r\n      : imagePosition === 'after'\r\n      ? 'after'\r\n      : 'before'\r\n  ]\"\r\n>\r\n  <div class=\"imageContainer\">\r\n    <img *ngIf=\"imageSrc\" src=\"{{ imageSrc }}\" />\r\n  </div>\r\n  <div class=\"content\" #content>\r\n    <ng-content></ng-content>\r\n  </div>\r\n</mat-card>\r\n",
                providers: [CssUtils]
            }] }
];
/** @nocollapse */
DxcCardComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcCardComponent.propDecorators = {
    imageSrc: [{ type: Input }],
    imagePosition: [{ type: Input }],
    imagePadding: [{ type: Input }],
    imageCover: [{ type: Input }],
    imageBgColor: [{ type: Input }],
    outlined: [{ type: Input }],
    theme: [{ type: Input }],
    margin: [{ type: Input }],
    linkHref: [{ type: Input }],
    onClick: [{ type: Output }],
    className: [{ type: HostBinding, args: ["class",] }],
    isLight: [{ type: HostBinding, args: ["class.light",] }],
    isDark: [{ type: HostBinding, args: ["class.dark",] }],
    content: [{ type: ViewChild, args: ["content", { static: false },] }]
};
if (false) {
    /** @type {?} */
    DxcCardComponent.prototype.imageSrc;
    /** @type {?} */
    DxcCardComponent.prototype.imagePosition;
    /** @type {?} */
    DxcCardComponent.prototype.imagePadding;
    /** @type {?} */
    DxcCardComponent.prototype.imageCover;
    /** @type {?} */
    DxcCardComponent.prototype.imageBgColor;
    /** @type {?} */
    DxcCardComponent.prototype.outlined;
    /** @type {?} */
    DxcCardComponent.prototype.theme;
    /** @type {?} */
    DxcCardComponent.prototype.margin;
    /** @type {?} */
    DxcCardComponent.prototype.linkHref;
    /** @type {?} */
    DxcCardComponent.prototype.onClick;
    /** @type {?} */
    DxcCardComponent.prototype.className;
    /** @type {?} */
    DxcCardComponent.prototype.isLight;
    /** @type {?} */
    DxcCardComponent.prototype.isDark;
    /** @type {?} */
    DxcCardComponent.prototype.content;
    /** @type {?} */
    DxcCardComponent.prototype.defaultInputs;
    /**
     * @type {?}
     * @private
     */
    DxcCardComponent.prototype.utils;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWNhcmQuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLWNhcmQvZHhjLWNhcmQuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUNMLFNBQVMsRUFFVCxLQUFLLEVBQ0wsTUFBTSxFQUNOLFdBQVcsRUFDWCxTQUFTLEVBQ1QsVUFBVSxFQUNWLFlBQVksRUFFYixNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQzlCLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQVFwQyxNQUFNLE9BQU8sZ0JBQWdCOzs7O0lBZ0QzQixZQUFvQixLQUFlO1FBQWYsVUFBSyxHQUFMLEtBQUssQ0FBVTtRQXJDekIsWUFBTyxHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUFHaEIsWUFBTyxHQUFZLElBQUksQ0FBQztRQUN6QixXQUFNLEdBQVksS0FBSyxDQUFDO1FBSW5ELGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsUUFBUSxFQUFFLElBQUk7WUFDZCxhQUFhLEVBQUUsUUFBUTtZQUN2QixZQUFZLEVBQUUsSUFBSTtZQUNsQixVQUFVLEVBQUUsS0FBSztZQUNqQixZQUFZLEVBQUUsT0FBTztZQUNyQixRQUFRLEVBQUUsS0FBSztZQUNmLEtBQUssRUFBRSxPQUFPO1lBQ2QsTUFBTSxFQUFFLElBQUk7WUFDWixRQUFRLEVBQUUsSUFBSTtTQUNmLENBQUMsQ0FBQztJQW1CbUMsQ0FBQzs7Ozs7SUFqQmhDLFdBQVcsQ0FBQyxPQUFzQjtRQUN2QyxJQUFJLElBQUksQ0FBQyxLQUFLLEtBQUssTUFBTSxFQUFFO1lBQ3pCLElBQUksQ0FBQyxPQUFPLEdBQUcsS0FBSyxDQUFDO1lBQ3JCLElBQUksQ0FBQyxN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dUJBQ0wsS0FBSztzQkFFTCxNQUFNO3dCQUVOLFdBQVcsU0FBQyxPQUFPO3NCQUNuQixXQUFXLFNBQUMsYUFBYTtxQkFDekIsV0FBVyxTQUFDLFlBQVk7c0JBRXhCLFNBQVMsU0FBQyxTQUFTLEVBQUUsRUFBRSxNQUFNLEVBQUUsS0FBSyxFQUFFOzs7O0lBaEJ2QyxvQ0FBMEI7O0lBQzFCLHlDQUErQjs7SUFDL0Isd0NBQTJCOztJQUMzQixzQ0FBNkI7O0lBQzdCLHdDQUE4Qjs7SUFDOUIsb0NBQTJCOztJQUMzQixpQ0FBdUI7O0lBQ3ZCLGtDQUFxQjs7SUFDckIsb0NBQTBCOztJQUUxQixtQ0FBNEM7O0lBRTVDLHFDQUFnQzs7SUFDaEMsbUNBQW9EOztJQUNwRCxrQ0FBbUQ7O0lBRW5ELG1DQUE2RDs7SUFFN0QseUNBVUc7Ozs7O0lBbUJTLGlDQUF1QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIE9uSW5pdCxcclxuICBJbnB1dCxcclxuICBPdXRwdXQsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgVmlld0NoaWxkLFxyXG4gIEVsZW1lbnRSZWYsXHJcbiAgRXZlbnRFbWl0dGVyLFxyXG4gIFNpbXBsZUNoYW5nZXNcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tIFwicnhqc1wiO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gXCIuLi91dGlsc1wiO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLWNhcmRcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy1jYXJkLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgc3R5bGVVcmxzOiBbXSxcclxuICBwcm92aWRlcnM6IFtDc3NVdGlsc11cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y0NhcmRDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQge1xyXG4gIEBJbnB1dCgpIGltYWdlU3JjOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgaW1hZ2VQb3NpdGlvbjogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGltYWdlUGFkZGluZzogYW55O1xyXG4gIEBJbnB1dCgpIGltYWdlQ292ZXI6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgaW1hZ2VCZ0NvbG9yOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgb3V0bGluZWQ6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgdGhlbWU6IHN0cmluZztcclxuICBASW5wdXQoKSBtYXJnaW46IGFueTtcclxuICBASW5wdXQoKSBsaW5rSHJlZjogc3RyaW5nO1xyXG5cclxuICBAT3V0cHV0KCkgb25DbGljayA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICBASG9zdEJpbmRpbmcoXCJjbGFzc1wiKSBjbGFzc05hbWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MubGlnaHRcIikgaXNMaWdodDogYm9vbGVhbiA9IHRydWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuZGFya1wiKSBpc0Rhcms6IGJvb2xlYW4gPSBmYWxzZTtcclxuXHJcbiAgQFZpZXdDaGlsZChcImNvbnRlbnRcIiwgeyBzdGF0aWM6IGZhbHNlIH0pIGNvbnRlbnQ6IEVsZW1lbnRSZWY7XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgaW1hZ2VTcmM6IG51bGwsXHJcbiAgICBpbWFnZVBvc2l0aW9uOiBcImJlZm9yZVwiLFxyXG4gICAgaW1hZ2VQYWRkaW5nOiBudWxsLFxyXG4gICAgaW1hZ2VDb3ZlcjogZmFsc2UsXHJcbiAgICBpbWFnZUJnQ29sb3I6IFwiYmxhY2tcIixcclxuICAgIG91dGxpbmVkOiBmYWxzZSxcclxuICAgIHRoZW1lOiBcImxpZ2h0XCIsXHJcbiAgICBtYXJnaW46IG51bGwsXHJcbiAgICBsaW5rSHJlZjogbnVsbFxyXG4gIH0pO1xyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgaWYgKHRoaXMudGhlbWUgPT09IFwiZGFya1wiKSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IGZhbHNlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IHRydWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSB0cnVlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IGZhbHNlO1xyXG4gICAgfVxyXG5cclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzKSB7fVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuICBuZ0FmdGVyQ29udGVudENoZWNrZWQoKSB7XHJcbiAgICBpZiAoXHJcbiAgICAgIHRoaXMuY29udGVudCAmJlxyXG4gICAgICB0aGlzLmNvbnRlbnQubmF0aXZlRWxlbWVudCAmJlxyXG4gICAgICB0aGlzLmNvbnRlbnQubmF0aXZlRWxlbWVudC5jaGlsZHJlbi5sZW5ndGggPiAwXHJcbiAgICApIHtcclxuICAgICAgdGhpcy5jb250ZW50Lm5hdGl2ZUVsZW1lbnQuY2xhc3NMaXN0LmFkZChcImNoaWxkQ29tcG9uZW50c1wiKTtcclxuICAgICAgdGhpcy5jb250ZW50Lm5hdGl2ZUVsZW1lbnQucGFyZW50RWxlbWVudC5jbGFzc0xpc3QuYWRkKFwiaGFzQ2hpbGRyZW5cIik7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25DbGlja0hhbmRsZXIoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25DbGljay5lbWl0KCRldmVudCk7XHJcbiAgfVxyXG5cclxuICBhcHBseVRoZW1lKHRoZW1lLCBocmVmLCBvdXRsaW5lZCkge1xyXG4gICAgaWYgKHRoZW1lID09PSBcImRhcmtcIikge1xyXG4gICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgIG1hdC1jYXJkIHtcclxuICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLWJsYWNrLCBibGFjayk7XHJcbiAgICAgICAgICBjb2xvcjogd2hpdGU7XHJcbiAgICAgICAgICAkeyFvdXRsaW5lZFxyXG4gICAgICAgICAgICA/IHRoaXMudXRpbHMuZ2V0Qm94U2hhZG93KFwiMVwiKVxyXG4gICAgICAgICAgICA6IHRoaXMudXRpbHMuZ2V0Qm94U2hhZG93KDApfVxyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgbWF0LWNhcmQub3V0bGluZWQge1xyXG4gICAgICAgICAgYm9yZGVyOiBzb2xpZCB3aGl0ZSAycHg7XHJcbiAgICAgICAgICBjb2xvcjogd2hpdGU7XHJcbiAgICAgICAgICBtYXgtd2lkdGg6IDM5NnB4O1xyXG4gICAgICAgICAgbWF4LWhlaWdodDogMjE2cHg7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIG1hdC1jYXJkOmhvdmVyIHtcclxuICAgICAgICAgICR7IW91dGxpbmVkXHJcbiAgICAgICAgICAgID8gdGhpcy51dGlscy5nZXRCb3hTaGFkb3codGhpcy5nZXRTaGFkb3dEZXB0aE9uSG92ZXIoaHJlZikpXHJcbiAgICAgICAgICAgIDogdGhpcy51dGlscy5nZXRCb3hTaGFkb3coXCIxXCIpfVxyXG4gICAgICAgIH1cclxuICAgICAgICBtYXQtY2FyZC5vdXRsaW5lZDpob3ZlciB7XHJcbiAgICAgICAgICAke3RoaXMuZ2V0Qm9yZGVyT25Ib3ZlcihocmVmKX1cclxuICAgICAgICB9XHJcbiAgICAgIGA7XHJcbiAgICB9IGVsc2UgaWYgKHRoZW1lID09PSBcIm1lZGl1bVwiKSB7XHJcbiAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgbWF0LWNhcmQge1xyXG4gICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tbGlnaHRCbGFjaywgIzIxMjEyMSk7XHJcbiAgICAgICAgICBjb2xvcjogd2hpdGU7XHJcbiAgICAgICAgICAkeyFvdXRsaW5lZFxyXG4gICAgICAgICAgICA/IHRoaXMudXRpbHMuZ2V0Qm94U2hhZG93KFwiMVwiKVxyXG4gICAgICAgICAgICA6IHRoaXMudXRpbHMuZ2V0Qm94U2hhZG93KDApfVxyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgbWF0LWNhcmQub3V0bGluZWQge1xyXG4gICAgICAgICAgYm9yZGVyOiBzb2xpZCB3aGl0ZSAycHg7XHJcbiAgICAgICAgICBjb2xvcjogd2hpdGU7XHJcbiAgICAgICAgICBtYXgtd2lkdGg6IDM5NnB4O1xyXG4gICAgICAgICAgbWF4LWhlaWdodDogMjE2cHg7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIG1hdC1jYXJkOmhvdmVyIHtcclxuICAgICAgICAgICR7IW91dGxpbmVkXHJcbiAgICAgICAgICAgID8gdGhpcy51dGlscy5nZXRCb3hTaGFkb3codGhpcy5nZXRTaGFkb3dEZXB0aE9uSG92ZXIoaHJlZikpXHJcbiAgICAgICAgICAgIDogdGhpcy51dGlscy5nZXRCb3hTaGFkb3coXCIxXCIpfVxyXG4gICAgICAgIH1cclxuICAgICAgICBtYXQtY2FyZC5vdXRsaW5lZDpob3ZlciB7XHJcbiAgICAgICAgICAke3RoaXMuZ2V0Qm9yZGVyT25Ib3ZlcihocmVmKX1cclxuICAgICAgICB9XHJcbiAgICAgIGA7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgIG1hdC1jYXJkIHtcclxuICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLXdoaXRlLCB3aGl0ZSk7XHJcbiAgICAgICAgICBjb2xvcjogYmxhY2s7XHJcbiAgICAgICAgICAkeyFvdXRsaW5lZFxyXG4gICAgICAgICAgICA/IHRoaXMudXRpbHMuZ2V0Qm94U2hhZG93KFwiMVwiKVxyXG4gICAgICAgICAgICA6IHRoaXMudXRpbHMuZ2V0Qm94U2hhZG93KDApfVxyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgbWF0LWNhcmQub3V0bGluZWQge1xyXG4gICAgICAgICAgYm9yZGVyOiBzb2xpZCBibGFjayAycHg7XHJcbiAgICAgICAgICBjb2xvcjogYmxhY2s7XHJcbiAgICAgICAgICBtYXgtd2lkdGg6IDM5NnB4O1xyXG4gICAgICAgICAgbWF4LWhlaWdodDogMjE2cHg7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIG1hdC1jYXJkOmhvdmVyIHtcclxuICAgICAgICAgICR7IW91dGxpbmVkXHJcbiAgICAgICAgICAgID8gdGhpcy51dGlscy5nZXRCb3hTaGFkb3codGhpcy5nZXRTaGFkb3dEZXB0aE9uSG92ZXIoaHJlZikpXHJcbiAgICAgICAgICAgIDogdGhpcy51dGlscy5nZXRCb3hTaGFkb3coXCIxXCIpfVxyXG4gICAgICAgIH1cclxuICAgICAgICBtYXQtY2FyZC5vdXRsaW5lZDpob3ZlciB7XHJcbiAgICAgICAgICAke3RoaXMuZ2V0Qm9yZGVyT25Ib3ZlcihocmVmKX1cclxuICAgICAgICB9XHJcbiAgICAgIGA7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBnZXRDdXJzb3IoaHJlZikge1xyXG4gICAgaWYgKHRoaXMub25DbGljay5vYnNlcnZlcnMubGVuZ3RoID4gMCB8fCBocmVmKSB7XHJcbiAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgY3Vyc29yOiBwb2ludGVyO1xyXG4gICAgICBgO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgcmV0dXJuIGNzc2BgO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZ2V0Qm9yZGVyT25Ib3ZlcihocmVmKSB7XHJcbiAgICBpZiAodGhpcy5vbkNsaWNrLm9ic2VydmVycy5sZW5ndGggPiAwIHx8IGhyZWYpIHtcclxuICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICBib3JkZXItY29sb3I6IHZhcigtLXllbGxvdywgI0ZGRUQwMCk7XHJcbiAgICAgIGA7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICByZXR1cm4gY3NzYGA7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBnZXRTaGFkb3dEZXB0aE9uSG92ZXIoaHJlZikge1xyXG4gICAgaWYgKHRoaXMub25DbGljay5vYnNlcnZlcnMubGVuZ3RoID4gMCB8fCBocmVmKSB7XHJcbiAgICAgIHJldHVybiBcIjJcIjtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHJldHVybiBcIjFcIjtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGdldER5bmFtaWNTdHlsZShpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG4gICAgICBtYXQtY2FyZCB7XHJcbiAgICAgICAgJHt0aGlzLnV0aWxzLmdldE1hcmdpbnMoaW5wdXRzLm1hcmdpbil9XHJcbiAgICAgICAgJHt0aGlzLmdldEN1cnNvcihpbnB1dHMubGlua0hyZWYpfVxyXG4gICAgICAgIGZvbnQtc2l6ZTogMTRweDtcclxuICAgICAgICBkaXNwbGF5OiBpbmxpbmUtZmxleDtcclxuICAgICAgICB3aWR0aDogNDAwcHg7XHJcbiAgICAgICAgaGVpZ2h0OiAyMjBweDtcclxuICAgICAgICBwYWRkaW5nOiAwcHg7XHJcbiAgICAgICAgLmNvbnRlbnQge1xyXG4gICAgICAgICAgb3ZlcmZsb3c6IGhpZGRlbjtcclxuICAgICAgICAgIHdpZHRoOiAyNjBweDtcclxuICAgICAgICB9XHJcbiAgICAgICAgaW1nIHtcclxuICAgICAgICAgIGhlaWdodDogMTAwJTtcclxuICAgICAgICAgICR7dGhpcy51dGlscy5jYWxjdWxhdGVXaWR0aFdpdGhTaXplKFwiMTQwcHhcIiwgaW5wdXRzLmltYWdlUGFkZGluZyl9XHJcbiAgICAgICAgICAke2lucHV0cy5pbWFnZUNvdmVyID8gY3NzYG9iamVjdC1maXQ6IGNvdmVyYCA6IGNzc2BvYmplY3QtZml0OiBjb250YWluYH07XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICAuaW1hZ2VDb250YWluZXIge1xyXG4gICAgICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiAke2lucHV0cy5pbWFnZUJnQ29sb3J9O1xyXG4gICAgICAgICAgJHt0aGlzLnV0aWxzLmNhbGN1bGF0ZVdpZHRoV2l0aFNpemUoXCIxNDBweFwiLCBpbnB1dHMuaW1hZ2VQYWRkaW5nKX1cclxuICAgICAgICAgICR7dGhpcy51dGlscy5nZXRQYWRkaW5ncyhpbnB1dHMuaW1hZ2VQYWRkaW5nKX1cclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIG1hdC1jYXJkLmFmdGVyIHtcclxuICAgICAgICBmbGV4LWRpcmVjdGlvbjogcm93LXJldmVyc2U7XHJcbiAgICAgICAgYWxpZ24taXRlbXM6IHN0cmV0Y2g7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIG1hdC1jYXJkLmJlZm9yZSB7XHJcbiAgICAgICAgZmxleC1kaXJlY3Rpb246IHJvdztcclxuICAgICAgICBhbGlnbi1pdGVtczogc3RyZXRjaDtcclxuICAgICAgfVxyXG5cclxuICAgICAgbWF0LWNhcmQuYWJvdmUge1xyXG4gICAgICAgIGZsZXgtZGlyZWN0aW9uOiBjb2x1bW47XHJcbiAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgfVxyXG5cclxuICAgICAgbWF0LWNhcmQuYmVsb3cge1xyXG4gICAgICAgIGZsZXgtZGlyZWN0aW9uOiBjb2x1bW4tcmV2ZXJzZTtcclxuICAgICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG4gICAgICB9XHJcblxyXG4gICAgICBtYXQtY2FyZC5iZWZvcmUge1xyXG4gICAgICAgIC5pbWFnZUNvbnRhaW5lciB7XHJcbiAgICAgICAgICBpbWcge1xyXG4gICAgICAgICAgICBib3JkZXItdG9wLWxlZnQtcmFkaXVzOiA0cHg7XHJcbiAgICAgICAgICAgIGJvcmRlci1ib3R0b20tbGVmdC1yYWRpdXM6IDRweDtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIGJvcmRlci10b3AtbGVmdC1yYWRpdXM6IDRweDtcclxuICAgICAgICAgIGJvcmRlci1ib3R0b20tbGVmdC1yYWRpdXM6IDRweDtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIG1hdC1jYXJkLmFmdGVyIHtcclxuICAgICAgICAuaW1hZ2VDb250YWluZXIge1xyXG4gICAgICAgICAgaW1nIHtcclxuICAgICAgICAgICAgYm9yZGVyLXRvcC1yaWdodC1yYWRpdXM6IDRweDtcclxuICAgICAgICAgICAgYm9yZGVyLWJvdHRvbS1yaWdodC1yYWRpdXM6IDRweDtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIGJvcmRlci10b3AtcmlnaHQtcmFkaXVzOiA0cHg7XHJcbiAgICAgICAgICBib3JkZXItYm90dG9tLXJpZ2h0LXJhZGl1czogNHB4O1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG5cclxuICAgICAgJHt0aGlzLmFwcGx5VGhlbWUoaW5wdXRzLnRoZW1lLCBpbnB1dHMubGlua0hyZWYsIGlucHV0cy5vdXRsaW5lZCl9XHJcbiAgICBgO1xyXG4gIH1cclxufVxyXG4iXX0=