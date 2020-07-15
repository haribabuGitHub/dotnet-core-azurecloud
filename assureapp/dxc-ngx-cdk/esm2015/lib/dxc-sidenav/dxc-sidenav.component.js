/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-sidenav/dxc-sidenav.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, HostListener, ViewChild, ElementRef, ChangeDetectorRef } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { css } from "emotion";
import { CssUtils } from "../utils";
import { responsiveSizes } from "../variables";
import { coerceBooleanProperty } from "@angular/cdk/coercion";
export class DxcSidenavComponent {
    /**
     * @param {?} utils
     * @param {?} cdr
     */
    constructor(utils, cdr) {
        this.utils = utils;
        this.cdr = cdr;
        this.mode = "overlay";
        this._displayArrow = true;
        this.defaultInputs = new BehaviorSubject({
            arrowDistance: "",
            padding: null,
            displayArrow: true
        });
    }
    /**
     * @return {?}
     */
    get displayArrow() {
        return this._displayArrow;
    }
    /**
     * @param {?} value
     * @return {?}
     */
    set displayArrow(value) {
        this._displayArrow = coerceBooleanProperty(value);
    }
    /**
     * @param {?} event
     * @return {?}
     */
    onResize(event) {
        if (this.isResponsive === false && this.displayArrow === false) {
            this.isShown = true;
        }
        this.updateCss();
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.className = `${this.getDynamicStyle(Object.assign({}, this.defaultInputs.getValue(), { mode: this.mode, innerWidth: this.innerWidth, isResponsive: this.isResponsive, isShown: this.isShown }))}`;
    }
    /**
     * @return {?}
     */
    arrowClicked() {
        this.isShown = !this.isShown;
        this.updateCss();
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
        if (this.sidenav) {
            this.updateCss();
        }
    }
    /**
     * @return {?}
     */
    ngAfterViewInit() {
        this.updateCss();
        this.cdr.detectChanges();
    }
    /**
     * @return {?}
     */
    updateCss() {
        this.innerWidth = this.sidenav.nativeElement.clientWidth;
        if (this.innerWidth <= responsiveSizes.tablet) {
            this.isResponsive = true;
        }
        else {
            this.isResponsive = false;
            if (!this.displayArrow && !this.isShown) {
                this.isShown = true;
            }
        }
        this.isShown =
            this.isShown !== undefined
                ? this.isShown
                : this.innerWidth <= responsiveSizes.tablet
                    ? false
                    : true;
        this.className = `${this.getDynamicStyle(Object.assign({}, this.defaultInputs.getValue(), { mode: this.mode, innerWidth: this.innerWidth, isResponsive: this.isResponsive, isShown: this.isShown }))}`;
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      .sidenavContainerClass {
        display: flex;
        position: relative;

        .sidenavArrow {
          width: 42px;
          height: 42px;
          background-color: #D9D9D980;
          border-radius: 50%;
          display: flex;
          align-items: center;
          justify-content: center;
          position: absolute;
          left: ${inputs.innerWidth <= responsiveSizes.tablet
            ? "calc(60% - 21px)"
            : "279px"};
          top: ${inputs.arrowDistance ? inputs.arrowDistance : "calc(50% - 21px)"};
          transform: ${inputs.isShown
            ? "translateX(0)"
            : !inputs.isShown
                ? inputs.innerWidth <= responsiveSizes.tablet
                    ? "translateX(-" + (inputs.innerWidth * 0.6) + "px)"
                    : "translateX(-297px)"
                : ""};
          transition: transform 0.4s ease-in-out;
          cursor: pointer;
          z-index: ${inputs.mode === "overlay" || this.isResponsive ? "401" : "auto"};
          .sidenavArrowImage {
            height: 18px;
            width: 18px;
            display: flex;
            align-items: center;
            margin-left: ${inputs.isShown ? "0px" : "10px"};
            transform: ${inputs.isShown ? "rotate(-180deg)" : "rotate(0deg)"};
            transition: margin 0.4s ease-in, transform 0.4s ease-in-out;
          }
        }

        dxc-sidenav-menu {
          display: flex;
          flex-direction: column;
          background-color: #f8f8f8;
          width: ${inputs.innerWidth <= responsiveSizes.tablet ? "60%" : "300px"};
          box-sizing: border-box;
          ${this.utils.getPaddings(inputs.padding)}
          z-index: ${inputs.mode === "overlay" || inputs.isResponsive ? "400" : "auto"};
          transform: ${inputs.isShown
            ? "translateX(0)"
            : !inputs.isShown
                ? "translateX(-100%)"
                : ""};
          opacity: ${inputs.isShown ? "1" : "0"};
          visibility: ${inputs.isShown ? "visible" : "hidden"};
          transition: transform 0.4s ease-in-out, opacity 0.4s ease-in-out, visibility 0.4s ease-in-out;
        }

        dxc-sidenav-content {
          box-sizing: border-box;
          flex-grow: 1;
          height: 100%;
          ${this.utils.getPaddings(inputs.padding)}
          margin-left: ${inputs.isShown && inputs.mode === "push" && !inputs.isResponsive
            ? ""
            : !inputs.isResponsive
                ? "-300px"
                : "-60%"};
          transition: margin 0.4s ease-in-out;
          width: ${inputs.isShown && inputs.mode === "push" && !inputs.isResponsive
            ? "calc(100% - 300px)"
            : "calc(100%)"};
        }
      }
    `;
    }
}
DxcSidenavComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-sidenav",
                template: "<div [class]=\"className\">\r\n  <div #sidenavContainer class=\"sidenavContainerClass\">\r\n    <ng-content></ng-content>\r\n    <div *ngIf=\"displayArrow || isResponsive\" class=\"sidenavArrow\" (click)=\"arrowClicked()\">\r\n      <span class=\"sidenavArrowImage\">\r\n        <svg\r\n          xmlns=\"http://www.w3.org/2000/svg\"\r\n          width=\"15.995\"\r\n          height=\"10.01\"\r\n          viewBox=\"0 0 15.995 10.01\"\r\n        >\r\n          <path\r\n            id=\"arrow-to-right\"\r\n            d=\"M17.71,11.29l-4-4a1,1,0,0,0-1.42,1.42L14.59,11H3a1,1,0,0,0,0,2H14.59l-2.3,2.29a1,1,0,1,0,1.42,1.42l4-4a1.034,1.034,0,0,0,0-1.42Z\"\r\n            transform=\"translate(-2 -6.996)\"\r\n          />\r\n        </svg>\r\n      </span>\r\n    </div>\r\n  </div>\r\n</div>",
                providers: [CssUtils],
                styles: [":host{width:100%}"]
            }] }
];
/** @nocollapse */
DxcSidenavComponent.ctorParameters = () => [
    { type: CssUtils },
    { type: ChangeDetectorRef }
];
DxcSidenavComponent.propDecorators = {
    arrowDistance: [{ type: Input }],
    mode: [{ type: Input }],
    padding: [{ type: Input }],
    displayArrow: [{ type: Input }],
    sidenav: [{ type: ViewChild, args: ["sidenavContainer", { static: false },] }],
    onResize: [{ type: HostListener, args: ["window:resize", ["$event"],] }]
};
if (false) {
    /** @type {?} */
    DxcSidenavComponent.prototype.className;
    /** @type {?} */
    DxcSidenavComponent.prototype.arrowDistance;
    /** @type {?} */
    DxcSidenavComponent.prototype.mode;
    /** @type {?} */
    DxcSidenavComponent.prototype.padding;
    /**
     * @type {?}
     * @private
     */
    DxcSidenavComponent.prototype._displayArrow;
    /** @type {?} */
    DxcSidenavComponent.prototype.innerWidth;
    /** @type {?} */
    DxcSidenavComponent.prototype.isResponsive;
    /** @type {?} */
    DxcSidenavComponent.prototype.isShown;
    /** @type {?} */
    DxcSidenavComponent.prototype.defaultInputs;
    /** @type {?} */
    DxcSidenavComponent.prototype.sidenav;
    /** @type {?} */
    DxcSidenavComponent.prototype.sidenavArrow;
    /**
     * @type {?}
     * @private
     */
    DxcSidenavComponent.prototype.utils;
    /**
     * @type {?}
     * @private
     */
    DxcSidenavComponent.prototype.cdr;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXNpZGVuYXYuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vQGRpYWFzL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy1zaWRlbmF2L2R4Yy1zaWRlbmF2LmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBRVQsS0FBSyxFQUdMLFlBQVksRUFDWixTQUFTLEVBQ1QsVUFBVSxFQUNWLGlCQUFpQixFQUNsQixNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUNwQyxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sY0FBYyxDQUFDO0FBQy9DLE9BQU8sRUFBRSxxQkFBcUIsRUFBRSxNQUFNLHVCQUF1QixDQUFDO0FBUTlELE1BQU0sT0FBTyxtQkFBbUI7Ozs7O0lBMkI5QixZQUFvQixLQUFlLEVBQVUsR0FBc0I7UUFBL0MsVUFBSyxHQUFMLEtBQUssQ0FBVTtRQUFVLFFBQUcsR0FBSCxHQUFHLENBQW1CO1FBeEIxRCxTQUFJLEdBQVcsU0FBUyxDQUFDO1FBUzFCLGtCQUFhLEdBQUcsSUFBSSxDQUFDO1FBTTdCLGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsYUFBYSxFQUFFLEVBQUU7WUFDakIsT0FBTyxFQUFFLElBQUk7WUFDYixZQUFZLEVBQUUsSUFBSTtTQUNuQixDQUFDLENBQUM7SUFLbUUsQ0FBQzs7OztJQXRCdkUsSUFDSSxZQUFZO1FBQ2QsT0FBTyxJQUFJLENBQUMsYUFBYSxDQUFDO0lBQzVCLENBQUM7Ozs7O0lBQ0QsSUFBSSxZQUFZLENBQUMsS0FBYztRQUM3QixJQUFJLENBQUMsYUFBYSxHQUFHLHFCQUFxQixDQUFDLEtBQUssQ0FBQyxDQUFDO0lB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Viw0Q0FBK0I7O0lBQy9CLG1DQUFrQzs7SUFDbEMsc0NBQXNCOzs7OztJQVF0Qiw0Q0FBNkI7O0lBRTdCLHlDQUFXOztJQUNYLDJDQUFhOztJQUNiLHNDQUFpQjs7SUFFakIsNENBSUc7O0lBRUgsc0NBQXNFOztJQUN0RSwyQ0FBa0I7Ozs7O0lBRU4sb0NBQXVCOzs7OztJQUFFLGtDQUE4QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIE9uSW5pdCxcclxuICBJbnB1dCxcclxuICBTaW1wbGVDaGFuZ2VzLFxyXG4gIEhvc3RCaW5kaW5nLFxyXG4gIEhvc3RMaXN0ZW5lcixcclxuICBWaWV3Q2hpbGQsXHJcbiAgRWxlbWVudFJlZixcclxuICBDaGFuZ2VEZXRlY3RvclJlZlxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gXCJyeGpzXCI7XHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IENzc1V0aWxzIH0gZnJvbSBcIi4uL3V0aWxzXCI7XHJcbmltcG9ydCB7IHJlc3BvbnNpdmVTaXplcyB9IGZyb20gXCIuLi92YXJpYWJsZXNcIjtcclxuaW1wb3J0IHsgY29lcmNlQm9vbGVhblByb3BlcnR5IH0gZnJvbSBcIkBhbmd1bGFyL2Nkay9jb2VyY2lvblwiO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLXNpZGVuYXZcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy1zaWRlbmF2LmNvbXBvbmVudC5odG1sXCIsXHJcbiAgc3R5bGVVcmxzOiBbXCIuL2R4Yy1zaWRlbmF2LmNvbXBvbmVudC5zY3NzXCJdLFxyXG4gIHByb3ZpZGVyczogW0Nzc1V0aWxzXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjU2lkZW5hdkNvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCB7XHJcbiAgY2xhc3NOYW1lO1xyXG4gIEBJbnB1dCgpIGFycm93RGlzdGFuY2U6IHN0cmluZztcclxuICBASW5wdXQoKSBtb2RlOiBzdHJpbmcgPSBcIm92ZXJsYXlcIjtcclxuICBASW5wdXQoKSBwYWRkaW5nOiBhbnk7XHJcbiAgQElucHV0KClcclxuICBnZXQgZGlzcGxheUFycm93KCk6IGJvb2xlYW4ge1xyXG4gICAgcmV0dXJuIHRoaXMuX2Rpc3BsYXlBcnJvdztcclxuICB9XHJcbiAgc2V0IGRpc3BsYXlBcnJvdyh2YWx1ZTogYm9vbGVhbikge1xyXG4gICAgdGhpcy5fZGlzcGxheUFycm93ID0gY29lcmNlQm9vbGVhblByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfZGlzcGxheUFycm93ID0gdHJ1ZTtcclxuXHJcbiAgaW5uZXJXaWR0aDtcclxuICBpc1Jlc3BvbnNpdmU7XHJcbiAgaXNTaG93bjogYm9vbGVhbjtcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICBhcnJvd0Rpc3RhbmNlOiBcIlwiLFxyXG4gICAgcGFkZGluZzogbnVsbCxcclxuICAgIGRpc3BsYXlBcnJvdzogdHJ1ZVxyXG4gIH0pO1xyXG5cclxuICBAVmlld0NoaWxkKFwic2lkZW5hdkNvbnRhaW5lclwiLCB7IHN0YXRpYzogZmFsc2UgfSkgc2lkZW5hdjogRWxlbWVudFJlZjtcclxuICBzaWRlbmF2QXJyb3c6IGFueTtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSB1dGlsczogQ3NzVXRpbHMsIHByaXZhdGUgY2RyOiBDaGFuZ2VEZXRlY3RvclJlZikge31cclxuXHJcbiAgQEhvc3RMaXN0ZW5lcihcIndpbmRvdzpyZXNpemVcIiwgW1wiJGV2ZW50XCJdKVxyXG4gIG9uUmVzaXplKGV2ZW50KSB7XHJcbiAgICBpZiAodGhpcy5pc1Jlc3BvbnNpdmUgPT09IGZhbHNlICYmIHRoaXMuZGlzcGxheUFycm93ID09PSBmYWxzZSkge1xyXG4gICAgICB0aGlzLmlzU2hvd24gPSB0cnVlO1xyXG4gICAgfVxyXG4gICAgdGhpcy51cGRhdGVDc3MoKTtcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh7XHJcbiAgICAgIC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLFxyXG4gICAgICBtb2RlOiB0aGlzLm1vZGUsXHJcbiAgICAgIGlubmVyV2lkdGg6IHRoaXMuaW5uZXJXaWR0aCxcclxuICAgICAgaXNSZXNwb25zaXZlOiB0aGlzLmlzUmVzcG9uc2l2ZSxcclxuICAgICAgaXNTaG93bjogdGhpcy5pc1Nob3duXHJcbiAgICB9KX1gO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIGFycm93Q2xpY2tlZCgpIHtcclxuICAgIHRoaXMuaXNTaG93biA9ICF0aGlzLmlzU2hvd247XHJcbiAgICB0aGlzLnVwZGF0ZUNzcygpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgaWYgKHRoaXMuc2lkZW5hdikge1xyXG4gICAgICB0aGlzLnVwZGF0ZUNzcygpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgbmdBZnRlclZpZXdJbml0KCkge1xyXG4gICAgdGhpcy51cGRhdGVDc3MoKTtcclxuICAgIHRoaXMuY2RyLmRldGVjdENoYW5nZXMoKTtcclxuICB9XHJcblxyXG4gIHVwZGF0ZUNzcygpIHtcclxuICAgIHRoaXMuaW5uZXJXaWR0aCA9IHRoaXMuc2lkZW5hdi5uYXRpdmVFbGVtZW50LmNsaWVudFdpZHRoO1xyXG4gICAgaWYgKHRoaXMuaW5uZXJXaWR0aCA8PSByZXNwb25zaXZlU2l6ZXMudGFibGV0KSB7XHJcbiAgICAgIHRoaXMuaXNSZXNwb25zaXZlID0gdHJ1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuaXNSZXNwb25zaXZlID0gZmFsc2U7XHJcbiAgICAgIGlmKCF0aGlzLmRpc3BsYXlBcnJvdyAmJiAhdGhpcy5pc1Nob3duKSB7XHJcbiAgICAgICAgdGhpcy5pc1Nob3duID0gdHJ1ZTtcclxuICAgICAgfVxyXG4gICAgfVxyXG4gICAgdGhpcy5pc1Nob3duID1cclxuICAgICAgdGhpcy5pc1Nob3duICE9PSB1bmRlZmluZWRcclxuICAgICAgICA/IHRoaXMuaXNTaG93blxyXG4gICAgICAgIDogdGhpcy5pbm5lcldpZHRoIDw9IHJlc3BvbnNpdmVTaXplcy50YWJsZXRcclxuICAgICAgICA/IGZhbHNlXHJcbiAgICAgICAgOiB0cnVlO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh7XHJcbiAgICAgIC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLFxyXG4gICAgICBtb2RlOiB0aGlzLm1vZGUsXHJcbiAgICAgIGlubmVyV2lkdGg6IHRoaXMuaW5uZXJXaWR0aCxcclxuICAgICAgaXNSZXNwb25zaXZlOiB0aGlzLmlzUmVzcG9uc2l2ZSxcclxuICAgICAgaXNTaG93bjogdGhpcy5pc1Nob3duXHJcbiAgICB9KX1gO1xyXG4gIH1cclxuXHJcbiAgZ2V0RHluYW1pY1N0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgLnNpZGVuYXZDb250YWluZXJDbGFzcyB7XHJcbiAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICBwb3NpdGlvbjogcmVsYXRpdmU7XHJcblxyXG4gICAgICAgIC5zaWRlbmF2QXJyb3cge1xyXG4gICAgICAgICAgd2lkdGg6IDQycHg7XHJcbiAgICAgICAgICBoZWlnaHQ6IDQycHg7XHJcbiAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiAjRDlEOUQ5ODA7XHJcbiAgICAgICAgICBib3JkZXItcmFkaXVzOiA1MCU7XHJcbiAgICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgICAgIGp1c3RpZnktY29udGVudDogY2VudGVyO1xyXG4gICAgICAgICAgcG9zaXRpb246IGFic29sdXRlO1xyXG4gICAgICAgICAgbGVmdDogJHtcclxuICAgICAgICAgICAgaW5wdXRzLmlubmVyV2lkdGggPD0gcmVzcG9uc2l2ZVNpemVzLnRhYmxldFxyXG4gICAgICAgICAgICAgID8gXCJjYWxjKDYwJSAtIDIxcHgpXCJcclxuICAgICAgICAgICAgICA6IFwiMjc5cHhcIlxyXG4gICAgICAgICAgfTtcclxuICAgICAgICAgIHRvcDogJHtcclxuICAgICAgICAgICAgaW5wdXRzLmFycm93RGlzdGFuY2UgPyBpbnB1dHMuYXJyb3dEaXN0YW5jZSA6IFwiY2FsYyg1MCUgLSAyMXB4KVwiXHJcbiAgICAgICAgICB9O1xyXG4gICAgICAgICAgdHJhbnNmb3JtOiAke1xyXG4gICAgICAgICAgICBpbnB1dHMuaXNTaG93blxyXG4gICAgICAgICAgICAgID8gXCJ0cmFuc2xhdGVYKDApXCJcclxuICAgICAgICAgICAgICA6ICFpbnB1dHMuaXNTaG93blxyXG4gICAgICAgICAgICAgID8gaW5wdXRzLmlubmVyV2lkdGggPD0gcmVzcG9uc2l2ZVNpemVzLnRhYmxldFxyXG4gICAgICAgICAgICAgICAgICA/IFwidHJhbnNsYXRlWCgtXCIgKyAoaW5wdXRzLmlubmVyV2lkdGggKiAwLjYpICsgXCJweClcIlxyXG4gICAgICAgICAgICAgICAgOiBcInRyYW5zbGF0ZVgoLTI5N3B4KVwiXHJcbiAgICAgICAgICAgICAgOiBcIlwiXHJcbiAgICAgICAgICB9O1xyXG4gICAgICAgICAgdHJhbnNpdGlvbjogdHJhbnNmb3JtIDAuNHMgZWFzZS1pbi1vdXQ7XHJcbiAgICAgICAgICBjdXJzb3I6IHBvaW50ZXI7XHJcbiAgICAgICAgICB6LWluZGV4OiAke1xyXG4gICAgICAgICAgICBpbnB1dHMubW9kZSA9PT0gXCJvdmVybGF5XCIgfHwgdGhpcy5pc1Jlc3BvbnNpdmUgPyBcIjQwMVwiIDogXCJhdXRvXCJcclxuICAgICAgICAgIH07XHJcbiAgICAgICAgICAuc2lkZW5hdkFycm93SW1hZ2Uge1xyXG4gICAgICAgICAgICBoZWlnaHQ6IDE4cHg7XHJcbiAgICAgICAgICAgIHdpZHRoOiAxOHB4O1xyXG4gICAgICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG4gICAgICAgICAgICBtYXJnaW4tbGVmdDogJHtpbnB1dHMuaXNTaG93biA/IFwiMHB4XCIgOiBcIjEwcHhcIn07XHJcbiAgICAgICAgICAgIHRyYW5zZm9ybTogJHtpbnB1dHMuaXNTaG93biA/IFwicm90YXRlKC0xODBkZWcpXCIgOiBcInJvdGF0ZSgwZGVnKVwifTtcclxuICAgICAgICAgICAgdHJhbnNpdGlvbjogbWFyZ2luIDAuNHMgZWFzZS1pbiwgdHJhbnNmb3JtIDAuNHMgZWFzZS1pbi1vdXQ7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICBkeGMtc2lkZW5hdi1tZW51IHtcclxuICAgICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgICBmbGV4LWRpcmVjdGlvbjogY29sdW1uO1xyXG4gICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogI2Y4ZjhmODtcclxuICAgICAgICAgIHdpZHRoOiAke1xyXG4gICAgICAgICAgICBpbnB1dHMuaW5uZXJXaWR0aCA8PSByZXNwb25zaXZlU2l6ZXMudGFibGV0ID8gXCI2MCVcIiA6IFwiMzAwcHhcIlxyXG4gICAgICAgICAgfTtcclxuICAgICAgICAgIGJveC1zaXppbmc6IGJvcmRlci1ib3g7XHJcbiAgICAgICAgICAke3RoaXMudXRpbHMuZ2V0UGFkZGluZ3MoaW5wdXRzLnBhZGRpbmcpfVxyXG4gICAgICAgICAgei1pbmRleDogJHtpbnB1dHMubW9kZSA9PT0gXCJvdmVybGF5XCIgfHwgaW5wdXRzLmlzUmVzcG9uc2l2ZSA/IFwiNDAwXCIgOiBcImF1dG9cIn07XHJcbiAgICAgICAgICB0cmFuc2Zvcm06ICR7XHJcbiAgICAgICAgICAgIGlucHV0cy5pc1Nob3duXHJcbiAgICAgICAgICAgICAgPyBcInRyYW5zbGF0ZVgoMClcIlxyXG4gICAgICAgICAgICAgIDogIWlucHV0cy5pc1Nob3duXHJcbiAgICAgICAgICAgICAgPyBcInRyYW5zbGF0ZVgoLTEwMCUpXCJcclxuICAgICAgICAgICAgICA6IFwiXCJcclxuICAgICAgICAgIH07XHJcbiAgICAgICAgICBvcGFjaXR5OiAke2lucHV0cy5pc1Nob3duID8gXCIxXCIgOiBcIjBcIn07XHJcbiAgICAgICAgICB2aXNpYmlsaXR5OiAke2lucHV0cy5pc1Nob3duID8gXCJ2aXNpYmxlXCIgOiBcImhpZGRlblwifTtcclxuICAgICAgICAgIHRyYW5zaXRpb246IHRyYW5zZm9ybSAwLjRzIGVhc2UtaW4tb3V0LCBvcGFjaXR5IDAuNHMgZWFzZS1pbi1vdXQsIHZpc2liaWxpdHkgMC40cyBlYXNlLWluLW91dDtcclxuICAgICAgICB9XHJcblxyXG4gICAgICAgIGR4Yy1zaWRlbmF2LWNvbnRlbnQge1xyXG4gICAgICAgICAgYm94LXNpemluZzogYm9yZGVyLWJveDtcclxuICAgICAgICAgIGZsZXgtZ3JvdzogMTtcclxuICAgICAgICAgIGhlaWdodDogMTAwJTtcclxuICAgICAgICAgICR7dGhpcy51dGlscy5nZXRQYWRkaW5ncyhpbnB1dHMucGFkZGluZyl9XHJcbiAgICAgICAgICBtYXJnaW4tbGVmdDogJHtcclxuICAgICAgICAgICAgaW5wdXRzLmlzU2hvd24gJiYgaW5wdXRzLm1vZGUgPT09IFwicHVzaFwiICYmICFpbnB1dHMuaXNSZXNwb25zaXZlXHJcbiAgICAgICAgICAgICAgPyBcIlwiXHJcbiAgICAgICAgICAgICAgOiAhaW5wdXRzLmlzUmVzcG9uc2l2ZVxyXG4gICAgICAgICAgICAgID8gXCItMzAwcHhcIlxyXG4gICAgICAgICAgICAgIDogXCItNjAlXCJcclxuICAgICAgICAgIH07XHJcbiAgICAgICAgICB0cmFuc2l0aW9uOiBtYXJnaW4gMC40cyBlYXNlLWluLW91dDtcclxuICAgICAgICAgIHdpZHRoOiAke1xyXG4gICAgICAgICAgICBpbnB1dHMuaXNTaG93biAmJiBpbnB1dHMubW9kZSA9PT0gXCJwdXNoXCIgJiYgIWlucHV0cy5pc1Jlc3BvbnNpdmVcclxuICAgICAgICAgICAgICA/IFwiY2FsYygxMDAlIC0gMzAwcHgpXCJcclxuICAgICAgICAgICAgICA6IFwiY2FsYygxMDAlKVwiXHJcbiAgICAgICAgICB9O1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcbn1cclxuIl19