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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWNhcmQuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vQGRpYWFzL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy1jYXJkL2R4Yy1jYXJkLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBRVQsS0FBSyxFQUNMLE1BQU0sRUFDTixXQUFXLEVBQ1gsU0FBUyxFQUNULFVBQVUsRUFDVixZQUFZLEVBRWIsTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFRcEMsTUFBTSxPQUFPLGdCQUFnQjs7OztJQWdEM0IsWUFBb0IsS0FBZTtRQUFmLFVBQUssR0FBTCxLQUFLLENBQVU7UUFyQ3pCLFlBQU8sR0FBRyxJQUFJLFlBQVksRUFBTyxDQUFDO1FBR2hCLFlBQU8sR0FBWSxJQUFJLENBQUM7UUFDekIsV0FBTSxHQUFZLEtBQUssQ0FBQztRQUluRCxrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLFFBQVEsRUFBRSxJQUFJO1lBQ2QsYUFBYSxFQUFFLFFBQVE7WUFDdkIsWUFBWSxFQUFFLElBQUk7WUFDbEIsVUFBVSxFQUFFLEtBQUs7WUFDakIsWUFBWSxFQUFFLE9BQU87WUFDckIsUUFBUSxFQUFFLEtBQUs7WUFDZixLQUFLLEVBQUUsT0FBTztZQUNkLE1BQU0sRUFBRSxJQUFJO1lBQ1osUUFBUSxFQUFFLElBQUk7U0FDZixDQUFDLENBQUM7SUFtQm1DLENBQUM7Ozs7O0lBakJoQyxXQUFXLENBQUMsT0FBc0I7UUFDdkMsSUFBSSxJQUFJLENBQUMsS0FBSyxLQUFLLE1BQU0sRUFBRTtZQUN6QixJQUFJLENBQUMsT0FBTyxHQUFHLEtBQUssQ0FBQztZQUNyQixJQUFJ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TCxLQUFLO3VCQUNMLEtBQUs7c0JBRUwsTUFBTTt3QkFFTixXQUFXLFNBQUMsT0FBTztzQkFDbkIsV0FBVyxTQUFDLGFBQWE7cUJBQ3pCLFdBQVcsU0FBQyxZQUFZO3NCQUV4QixTQUFTLFNBQUMsU0FBUyxFQUFFLEVBQUUsTUFBTSxFQUFFLEtBQUssRUFBRTs7OztJQWhCdkMsb0NBQTBCOztJQUMxQix5Q0FBK0I7O0lBQy9CLHdDQUEyQjs7SUFDM0Isc0NBQTZCOztJQUM3Qix3Q0FBOEI7O0lBQzlCLG9DQUEyQjs7SUFDM0IsaUNBQXVCOztJQUN2QixrQ0FBcUI7O0lBQ3JCLG9DQUEwQjs7SUFFMUIsbUNBQTRDOztJQUU1QyxxQ0FBZ0M7O0lBQ2hDLG1DQUFvRDs7SUFDcEQsa0NBQW1EOztJQUVuRCxtQ0FBNkQ7O0lBRTdELHlDQVVHOzs7OztJQW1CUyxpQ0FBdUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBPbkluaXQsXHJcbiAgSW5wdXQsXHJcbiAgT3V0cHV0LFxyXG4gIEhvc3RCaW5kaW5nLFxyXG4gIFZpZXdDaGlsZCxcclxuICBFbGVtZW50UmVmLFxyXG4gIEV2ZW50RW1pdHRlcixcclxuICBTaW1wbGVDaGFuZ2VzXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tIFwiLi4vdXRpbHNcIjtcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1jYXJkXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtY2FyZC5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW10sXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHNdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNDYXJkQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0IHtcclxuICBASW5wdXQoKSBpbWFnZVNyYzogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGltYWdlUG9zaXRpb246IHN0cmluZztcclxuICBASW5wdXQoKSBpbWFnZVBhZGRpbmc6IGFueTtcclxuICBASW5wdXQoKSBpbWFnZUNvdmVyOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIGltYWdlQmdDb2xvcjogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIG91dGxpbmVkOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIHRoZW1lOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgbWFyZ2luOiBhbnk7XHJcbiAgQElucHV0KCkgbGlua0hyZWY6IHN0cmluZztcclxuXHJcbiAgQE91dHB1dCgpIG9uQ2xpY2sgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgY2xhc3NOYW1lO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmxpZ2h0XCIpIGlzTGlnaHQ6IGJvb2xlYW4gPSB0cnVlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmRhcmtcIikgaXNEYXJrOiBib29sZWFuID0gZmFsc2U7XHJcblxyXG4gIEBWaWV3Q2hpbGQoXCJjb250ZW50XCIsIHsgc3RhdGljOiBmYWxzZSB9KSBjb250ZW50OiBFbGVtZW50UmVmO1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIGltYWdlU3JjOiBudWxsLFxyXG4gICAgaW1hZ2VQb3NpdGlvbjogXCJiZWZvcmVcIixcclxuICAgIGltYWdlUGFkZGluZzogbnVsbCxcclxuICAgIGltYWdlQ292ZXI6IGZhbHNlLFxyXG4gICAgaW1hZ2VCZ0NvbG9yOiBcImJsYWNrXCIsXHJcbiAgICBvdXRsaW5lZDogZmFsc2UsXHJcbiAgICB0aGVtZTogXCJsaWdodFwiLFxyXG4gICAgbWFyZ2luOiBudWxsLFxyXG4gICAgbGlua0hyZWY6IG51bGxcclxuICB9KTtcclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGlmICh0aGlzLnRoZW1lID09PSBcImRhcmtcIikge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSBmYWxzZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSBmYWxzZTtcclxuICAgIH1cclxuXHJcbiAgICBjb25zdCBpbnB1dHMgPSBPYmplY3Qua2V5cyhjaGFuZ2VzKS5yZWR1Y2UoKHJlc3VsdCwgaXRlbSkgPT4ge1xyXG4gICAgICByZXN1bHRbaXRlbV0gPSBjaGFuZ2VzW2l0ZW1dLmN1cnJlbnRWYWx1ZTtcclxuICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgIH0sIHt9KTtcclxuICAgIHRoaXMuZGVmYXVsdElucHV0cy5uZXh0KHsgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIC4uLmlucHV0cyB9KTtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIHV0aWxzOiBDc3NVdGlscykge31cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gIH1cclxuXHJcbiAgbmdBZnRlckNvbnRlbnRDaGVja2VkKCkge1xyXG4gICAgaWYgKFxyXG4gICAgICB0aGlzLmNvbnRlbnQgJiZcclxuICAgICAgdGhpcy5jb250ZW50Lm5hdGl2ZUVsZW1lbnQgJiZcclxuICAgICAgdGhpcy5jb250ZW50Lm5hdGl2ZUVsZW1lbnQuY2hpbGRyZW4ubGVuZ3RoID4gMFxyXG4gICAgKSB7XHJcbiAgICAgIHRoaXMuY29udGVudC5uYXRpdmVFbGVtZW50LmNsYXNzTGlzdC5hZGQoXCJjaGlsZENvbXBvbmVudHNcIik7XHJcbiAgICAgIHRoaXMuY29udGVudC5uYXRpdmVFbGVtZW50LnBhcmVudEVsZW1lbnQuY2xhc3NMaXN0LmFkZChcImhhc0NoaWxkcmVuXCIpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uQ2xpY2tIYW5kbGVyKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2xpY2suZW1pdCgkZXZlbnQpO1xyXG4gIH1cclxuXHJcbiAgYXBwbHlUaGVtZSh0aGVtZSwgaHJlZiwgb3V0bGluZWQpIHtcclxuICAgIGlmICh0aGVtZSA9PT0gXCJkYXJrXCIpIHtcclxuICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICBtYXQtY2FyZCB7XHJcbiAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1ibGFjaywgYmxhY2spO1xyXG4gICAgICAgICAgY29sb3I6IHdoaXRlO1xyXG4gICAgICAgICAgJHshb3V0bGluZWRcclxuICAgICAgICAgICAgPyB0aGlzLnV0aWxzLmdldEJveFNoYWRvdyhcIjFcIilcclxuICAgICAgICAgICAgOiB0aGlzLnV0aWxzLmdldEJveFNoYWRvdygwKX1cclxuICAgICAgICB9XHJcblxyXG4gICAgICAgIG1hdC1jYXJkLm91dGxpbmVkIHtcclxuICAgICAgICAgIGJvcmRlcjogc29saWQgd2hpdGUgMnB4O1xyXG4gICAgICAgICAgY29sb3I6IHdoaXRlO1xyXG4gICAgICAgICAgbWF4LXdpZHRoOiAzOTZweDtcclxuICAgICAgICAgIG1heC1oZWlnaHQ6IDIxNnB4O1xyXG4gICAgICAgIH1cclxuICAgICAgICBtYXQtY2FyZDpob3ZlciB7XHJcbiAgICAgICAgICAkeyFvdXRsaW5lZFxyXG4gICAgICAgICAgICA/IHRoaXMudXRpbHMuZ2V0Qm94U2hhZG93KHRoaXMuZ2V0U2hhZG93RGVwdGhPbkhvdmVyKGhyZWYpKVxyXG4gICAgICAgICAgICA6IHRoaXMudXRpbHMuZ2V0Qm94U2hhZG93KFwiMVwiKX1cclxuICAgICAgICB9XHJcbiAgICAgICAgbWF0LWNhcmQub3V0bGluZWQ6aG92ZXIge1xyXG4gICAgICAgICAgJHt0aGlzLmdldEJvcmRlck9uSG92ZXIoaHJlZil9XHJcbiAgICAgICAgfVxyXG4gICAgICBgO1xyXG4gICAgfSBlbHNlIGlmICh0aGVtZSA9PT0gXCJtZWRpdW1cIikge1xyXG4gICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgIG1hdC1jYXJkIHtcclxuICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLWxpZ2h0QmxhY2ssICMyMTIxMjEpO1xyXG4gICAgICAgICAgY29sb3I6IHdoaXRlO1xyXG4gICAgICAgICAgJHshb3V0bGluZWRcclxuICAgICAgICAgICAgPyB0aGlzLnV0aWxzLmdldEJveFNoYWRvdyhcIjFcIilcclxuICAgICAgICAgICAgOiB0aGlzLnV0aWxzLmdldEJveFNoYWRvdygwKX1cclxuICAgICAgICB9XHJcblxyXG4gICAgICAgIG1hdC1jYXJkLm91dGxpbmVkIHtcclxuICAgICAgICAgIGJvcmRlcjogc29saWQgd2hpdGUgMnB4O1xyXG4gICAgICAgICAgY29sb3I6IHdoaXRlO1xyXG4gICAgICAgICAgbWF4LXdpZHRoOiAzOTZweDtcclxuICAgICAgICAgIG1heC1oZWlnaHQ6IDIxNnB4O1xyXG4gICAgICAgIH1cclxuICAgICAgICBtYXQtY2FyZDpob3ZlciB7XHJcbiAgICAgICAgICAkeyFvdXRsaW5lZFxyXG4gICAgICAgICAgICA/IHRoaXMudXRpbHMuZ2V0Qm94U2hhZG93KHRoaXMuZ2V0U2hhZG93RGVwdGhPbkhvdmVyKGhyZWYpKVxyXG4gICAgICAgICAgICA6IHRoaXMudXRpbHMuZ2V0Qm94U2hhZG93KFwiMVwiKX1cclxuICAgICAgICB9XHJcbiAgICAgICAgbWF0LWNhcmQub3V0bGluZWQ6aG92ZXIge1xyXG4gICAgICAgICAgJHt0aGlzLmdldEJvcmRlck9uSG92ZXIoaHJlZil9XHJcbiAgICAgICAgfVxyXG4gICAgICBgO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICBtYXQtY2FyZCB7XHJcbiAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS13aGl0ZSwgd2hpdGUpO1xyXG4gICAgICAgICAgY29sb3I6IGJsYWNrO1xyXG4gICAgICAgICAgJHshb3V0bGluZWRcclxuICAgICAgICAgICAgPyB0aGlzLnV0aWxzLmdldEJveFNoYWRvdyhcIjFcIilcclxuICAgICAgICAgICAgOiB0aGlzLnV0aWxzLmdldEJveFNoYWRvdygwKX1cclxuICAgICAgICB9XHJcblxyXG4gICAgICAgIG1hdC1jYXJkLm91dGxpbmVkIHtcclxuICAgICAgICAgIGJvcmRlcjogc29saWQgYmxhY2sgMnB4O1xyXG4gICAgICAgICAgY29sb3I6IGJsYWNrO1xyXG4gICAgICAgICAgbWF4LXdpZHRoOiAzOTZweDtcclxuICAgICAgICAgIG1heC1oZWlnaHQ6IDIxNnB4O1xyXG4gICAgICAgIH1cclxuICAgICAgICBtYXQtY2FyZDpob3ZlciB7XHJcbiAgICAgICAgICAkeyFvdXRsaW5lZFxyXG4gICAgICAgICAgICA/IHRoaXMudXRpbHMuZ2V0Qm94U2hhZG93KHRoaXMuZ2V0U2hhZG93RGVwdGhPbkhvdmVyKGhyZWYpKVxyXG4gICAgICAgICAgICA6IHRoaXMudXRpbHMuZ2V0Qm94U2hhZG93KFwiMVwiKX1cclxuICAgICAgICB9XHJcbiAgICAgICAgbWF0LWNhcmQub3V0bGluZWQ6aG92ZXIge1xyXG4gICAgICAgICAgJHt0aGlzLmdldEJvcmRlck9uSG92ZXIoaHJlZil9XHJcbiAgICAgICAgfVxyXG4gICAgICBgO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZ2V0Q3Vyc29yKGhyZWYpIHtcclxuICAgIGlmICh0aGlzLm9uQ2xpY2sub2JzZXJ2ZXJzLmxlbmd0aCA+IDAgfHwgaHJlZikge1xyXG4gICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgIGN1cnNvcjogcG9pbnRlcjtcclxuICAgICAgYDtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHJldHVybiBjc3NgYDtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGdldEJvcmRlck9uSG92ZXIoaHJlZikge1xyXG4gICAgaWYgKHRoaXMub25DbGljay5vYnNlcnZlcnMubGVuZ3RoID4gMCB8fCBocmVmKSB7XHJcbiAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgYm9yZGVyLWNvbG9yOiB2YXIoLS15ZWxsb3csICNGRkVEMDApO1xyXG4gICAgICBgO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgcmV0dXJuIGNzc2BgO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZ2V0U2hhZG93RGVwdGhPbkhvdmVyKGhyZWYpIHtcclxuICAgIGlmICh0aGlzLm9uQ2xpY2sub2JzZXJ2ZXJzLmxlbmd0aCA+IDAgfHwgaHJlZikge1xyXG4gICAgICByZXR1cm4gXCIyXCI7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICByZXR1cm4gXCIxXCI7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBkaXNwbGF5OiBpbmxpbmUtZmxleDtcclxuICAgICAgbWF0LWNhcmQge1xyXG4gICAgICAgICR7dGhpcy51dGlscy5nZXRNYXJnaW5zKGlucHV0cy5tYXJnaW4pfVxyXG4gICAgICAgICR7dGhpcy5nZXRDdXJzb3IoaW5wdXRzLmxpbmtIcmVmKX1cclxuICAgICAgICBmb250LXNpemU6IDE0cHg7XHJcbiAgICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICAgICAgd2lkdGg6IDQwMHB4O1xyXG4gICAgICAgIGhlaWdodDogMjIwcHg7XHJcbiAgICAgICAgcGFkZGluZzogMHB4O1xyXG4gICAgICAgIC5jb250ZW50IHtcclxuICAgICAgICAgIG92ZXJmbG93OiBoaWRkZW47XHJcbiAgICAgICAgICB3aWR0aDogMjYwcHg7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGltZyB7XHJcbiAgICAgICAgICBoZWlnaHQ6IDEwMCU7XHJcbiAgICAgICAgICAke3RoaXMudXRpbHMuY2FsY3VsYXRlV2lkdGhXaXRoU2l6ZShcIjE0MHB4XCIsIGlucHV0cy5pbWFnZVBhZGRpbmcpfVxyXG4gICAgICAgICAgJHtpbnB1dHMuaW1hZ2VDb3ZlciA/IGNzc2BvYmplY3QtZml0OiBjb3ZlcmAgOiBjc3Ngb2JqZWN0LWZpdDogY29udGFpbmB9O1xyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgLmltYWdlQ29udGFpbmVyIHtcclxuICAgICAgICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG4gICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogJHtpbnB1dHMuaW1hZ2VCZ0NvbG9yfTtcclxuICAgICAgICAgICR7dGhpcy51dGlscy5jYWxjdWxhdGVXaWR0aFdpdGhTaXplKFwiMTQwcHhcIiwgaW5wdXRzLmltYWdlUGFkZGluZyl9XHJcbiAgICAgICAgICAke3RoaXMudXRpbHMuZ2V0UGFkZGluZ3MoaW5wdXRzLmltYWdlUGFkZGluZyl9XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcblxyXG4gICAgICBtYXQtY2FyZC5hZnRlciB7XHJcbiAgICAgICAgZmxleC1kaXJlY3Rpb246IHJvdy1yZXZlcnNlO1xyXG4gICAgICAgIGFsaWduLWl0ZW1zOiBzdHJldGNoO1xyXG4gICAgICB9XHJcblxyXG4gICAgICBtYXQtY2FyZC5iZWZvcmUge1xyXG4gICAgICAgIGZsZXgtZGlyZWN0aW9uOiByb3c7XHJcbiAgICAgICAgYWxpZ24taXRlbXM6IHN0cmV0Y2g7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIG1hdC1jYXJkLmFib3ZlIHtcclxuICAgICAgICBmbGV4LWRpcmVjdGlvbjogY29sdW1uO1xyXG4gICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIG1hdC1jYXJkLmJlbG93IHtcclxuICAgICAgICBmbGV4LWRpcmVjdGlvbjogY29sdW1uLXJldmVyc2U7XHJcbiAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgfVxyXG5cclxuICAgICAgbWF0LWNhcmQuYmVmb3JlIHtcclxuICAgICAgICAuaW1hZ2VDb250YWluZXIge1xyXG4gICAgICAgICAgaW1nIHtcclxuICAgICAgICAgICAgYm9yZGVyLXRvcC1sZWZ0LXJhZGl1czogNHB4O1xyXG4gICAgICAgICAgICBib3JkZXItYm90dG9tLWxlZnQtcmFkaXVzOiA0cHg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBib3JkZXItdG9wLWxlZnQtcmFkaXVzOiA0cHg7XHJcbiAgICAgICAgICBib3JkZXItYm90dG9tLWxlZnQtcmFkaXVzOiA0cHg7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcblxyXG4gICAgICBtYXQtY2FyZC5hZnRlciB7XHJcbiAgICAgICAgLmltYWdlQ29udGFpbmVyIHtcclxuICAgICAgICAgIGltZyB7XHJcbiAgICAgICAgICAgIGJvcmRlci10b3AtcmlnaHQtcmFkaXVzOiA0cHg7XHJcbiAgICAgICAgICAgIGJvcmRlci1ib3R0b20tcmlnaHQtcmFkaXVzOiA0cHg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBib3JkZXItdG9wLXJpZ2h0LXJhZGl1czogNHB4O1xyXG4gICAgICAgICAgYm9yZGVyLWJvdHRvbS1yaWdodC1yYWRpdXM6IDRweDtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuXHJcbiAgICAgICR7dGhpcy5hcHBseVRoZW1lKGlucHV0cy50aGVtZSwgaW5wdXRzLmxpbmtIcmVmLCBpbnB1dHMub3V0bGluZWQpfVxyXG4gICAgYDtcclxuICB9XHJcbn1cclxuIl19