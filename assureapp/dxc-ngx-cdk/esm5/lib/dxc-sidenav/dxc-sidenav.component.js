/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-sidenav/dxc-sidenav.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Component, Input, HostListener, ViewChild, ElementRef, ChangeDetectorRef } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { css } from "emotion";
import { CssUtils } from "../utils";
import { responsiveSizes } from "../variables";
import { coerceBooleanProperty } from "@angular/cdk/coercion";
var DxcSidenavComponent = /** @class */ (function () {
    function DxcSidenavComponent(utils, cdr) {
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
    Object.defineProperty(DxcSidenavComponent.prototype, "displayArrow", {
        get: /**
         * @return {?}
         */
        function () {
            return this._displayArrow;
        },
        set: /**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            this._displayArrow = coerceBooleanProperty(value);
        },
        enumerable: true,
        configurable: true
    });
    /**
     * @param {?} event
     * @return {?}
     */
    DxcSidenavComponent.prototype.onResize = /**
     * @param {?} event
     * @return {?}
     */
    function (event) {
        if (this.isResponsive === false && this.displayArrow === false) {
            this.isShown = true;
        }
        this.updateCss();
    };
    /**
     * @return {?}
     */
    DxcSidenavComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.className = "" + this.getDynamicStyle(tslib_1.__assign({}, this.defaultInputs.getValue(), { mode: this.mode, innerWidth: this.innerWidth, isResponsive: this.isResponsive, isShown: this.isShown }));
    };
    /**
     * @return {?}
     */
    DxcSidenavComponent.prototype.arrowClicked = /**
     * @return {?}
     */
    function () {
        this.isShown = !this.isShown;
        this.updateCss();
    };
    /**
     * @param {?} changes
     * @return {?}
     */
    DxcSidenavComponent.prototype.ngOnChanges = /**
     * @param {?} changes
     * @return {?}
     */
    function (changes) {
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
        if (this.sidenav) {
            this.updateCss();
        }
    };
    /**
     * @return {?}
     */
    DxcSidenavComponent.prototype.ngAfterViewInit = /**
     * @return {?}
     */
    function () {
        this.updateCss();
        this.cdr.detectChanges();
    };
    /**
     * @return {?}
     */
    DxcSidenavComponent.prototype.updateCss = /**
     * @return {?}
     */
    function () {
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
        this.className = "" + this.getDynamicStyle(tslib_1.__assign({}, this.defaultInputs.getValue(), { mode: this.mode, innerWidth: this.innerWidth, isResponsive: this.isResponsive, isShown: this.isShown }));
    };
    /**
     * @param {?} inputs
     * @return {?}
     */
    DxcSidenavComponent.prototype.getDynamicStyle = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        return css(templateObject_1 || (templateObject_1 = tslib_1.__makeTemplateObject(["\n      .sidenavContainerClass {\n        display: flex;\n        position: relative;\n\n        .sidenavArrow {\n          width: 42px;\n          height: 42px;\n          background-color: #D9D9D980;\n          border-radius: 50%;\n          display: flex;\n          align-items: center;\n          justify-content: center;\n          position: absolute;\n          left: ", ";\n          top: ", ";\n          transform: ", ";\n          transition: transform 0.4s ease-in-out;\n          cursor: pointer;\n          z-index: ", ";\n          .sidenavArrowImage {\n            height: 18px;\n            width: 18px;\n            display: flex;\n            align-items: center;\n            margin-left: ", ";\n            transform: ", ";\n            transition: margin 0.4s ease-in, transform 0.4s ease-in-out;\n          }\n        }\n\n        dxc-sidenav-menu {\n          display: flex;\n          flex-direction: column;\n          background-color: #f8f8f8;\n          width: ", ";\n          box-sizing: border-box;\n          ", "\n          z-index: ", ";\n          transform: ", ";\n          opacity: ", ";\n          visibility: ", ";\n          transition: transform 0.4s ease-in-out, opacity 0.4s ease-in-out, visibility 0.4s ease-in-out;\n        }\n\n        dxc-sidenav-content {\n          box-sizing: border-box;\n          flex-grow: 1;\n          height: 100%;\n          ", "\n          margin-left: ", ";\n          transition: margin 0.4s ease-in-out;\n          width: ", ";\n        }\n      }\n    "], ["\n      .sidenavContainerClass {\n        display: flex;\n        position: relative;\n\n        .sidenavArrow {\n          width: 42px;\n          height: 42px;\n          background-color: #D9D9D980;\n          border-radius: 50%;\n          display: flex;\n          align-items: center;\n          justify-content: center;\n          position: absolute;\n          left: ",
            ";\n          top: ",
            ";\n          transform: ",
            ";\n          transition: transform 0.4s ease-in-out;\n          cursor: pointer;\n          z-index: ",
            ";\n          .sidenavArrowImage {\n            height: 18px;\n            width: 18px;\n            display: flex;\n            align-items: center;\n            margin-left: ", ";\n            transform: ", ";\n            transition: margin 0.4s ease-in, transform 0.4s ease-in-out;\n          }\n        }\n\n        dxc-sidenav-menu {\n          display: flex;\n          flex-direction: column;\n          background-color: #f8f8f8;\n          width: ",
            ";\n          box-sizing: border-box;\n          ", "\n          z-index: ", ";\n          transform: ",
            ";\n          opacity: ", ";\n          visibility: ", ";\n          transition: transform 0.4s ease-in-out, opacity 0.4s ease-in-out, visibility 0.4s ease-in-out;\n        }\n\n        dxc-sidenav-content {\n          box-sizing: border-box;\n          flex-grow: 1;\n          height: 100%;\n          ", "\n          margin-left: ",
            ";\n          transition: margin 0.4s ease-in-out;\n          width: ",
            ";\n        }\n      }\n    "])), inputs.innerWidth <= responsiveSizes.tablet
            ? "calc(60% - 21px)"
            : "279px", inputs.arrowDistance ? inputs.arrowDistance : "calc(50% - 21px)", inputs.isShown
            ? "translateX(0)"
            : !inputs.isShown
                ? inputs.innerWidth <= responsiveSizes.tablet
                    ? "translateX(-" + (inputs.innerWidth * 0.6) + "px)"
                    : "translateX(-297px)"
                : "", inputs.mode === "overlay" || this.isResponsive ? "401" : "auto", inputs.isShown ? "0px" : "10px", inputs.isShown ? "rotate(-180deg)" : "rotate(0deg)", inputs.innerWidth <= responsiveSizes.tablet ? "60%" : "300px", this.utils.getPaddings(inputs.padding), inputs.mode === "overlay" || inputs.isResponsive ? "400" : "auto", inputs.isShown
            ? "translateX(0)"
            : !inputs.isShown
                ? "translateX(-100%)"
                : "", inputs.isShown ? "1" : "0", inputs.isShown ? "visible" : "hidden", this.utils.getPaddings(inputs.padding), inputs.isShown && inputs.mode === "push" && !inputs.isResponsive
            ? ""
            : !inputs.isResponsive
                ? "-300px"
                : "-60%", inputs.isShown && inputs.mode === "push" && !inputs.isResponsive
            ? "calc(100% - 300px)"
            : "calc(100%)");
    };
    DxcSidenavComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-sidenav",
                    template: "<div [class]=\"className\">\r\n  <div #sidenavContainer class=\"sidenavContainerClass\">\r\n    <ng-content></ng-content>\r\n    <div *ngIf=\"displayArrow || isResponsive\" class=\"sidenavArrow\" (click)=\"arrowClicked()\">\r\n      <span class=\"sidenavArrowImage\">\r\n        <svg\r\n          xmlns=\"http://www.w3.org/2000/svg\"\r\n          width=\"15.995\"\r\n          height=\"10.01\"\r\n          viewBox=\"0 0 15.995 10.01\"\r\n        >\r\n          <path\r\n            id=\"arrow-to-right\"\r\n            d=\"M17.71,11.29l-4-4a1,1,0,0,0-1.42,1.42L14.59,11H3a1,1,0,0,0,0,2H14.59l-2.3,2.29a1,1,0,1,0,1.42,1.42l4-4a1.034,1.034,0,0,0,0-1.42Z\"\r\n            transform=\"translate(-2 -6.996)\"\r\n          />\r\n        </svg>\r\n      </span>\r\n    </div>\r\n  </div>\r\n</div>",
                    providers: [CssUtils],
                    styles: [":host{width:100%}"]
                }] }
    ];
    /** @nocollapse */
    DxcSidenavComponent.ctorParameters = function () { return [
        { type: CssUtils },
        { type: ChangeDetectorRef }
    ]; };
    DxcSidenavComponent.propDecorators = {
        arrowDistance: [{ type: Input }],
        mode: [{ type: Input }],
        padding: [{ type: Input }],
        displayArrow: [{ type: Input }],
        sidenav: [{ type: ViewChild, args: ["sidenavContainer", { static: false },] }],
        onResize: [{ type: HostListener, args: ["window:resize", ["$event"],] }]
    };
    return DxcSidenavComponent;
}());
export { DxcSidenavComponent };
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
var templateObject_1;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXNpZGVuYXYuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vQGRpYWFzL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy1zaWRlbmF2L2R4Yy1zaWRlbmF2LmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUVULEtBQUssRUFHTCxZQUFZLEVBQ1osU0FBUyxFQUNULFVBQVUsRUFDVixpQkFBaUIsRUFDbEIsTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUN2QyxPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQzlCLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFDcEMsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLGNBQWMsQ0FBQztBQUMvQyxPQUFPLEVBQUUscUJBQXFCLEVBQUUsTUFBTSx1QkFBdUIsQ0FBQztBQUU5RDtJQWlDRSw2QkFBb0IsS0FBZSxFQUFVLEdBQXNCO1FBQS9DLFVBQUssR0FBTCxLQUFLLENBQVU7UUFBVSxRQUFHLEdBQUgsR0FBRyxDQUFtQjtRQXhCMUQsU0FBSSxHQUFXLFNBQVMsQ0FBQztRQVMxQixrQkFBYSxHQUFHLElBQUksQ0FBQztRQU03QixrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLGFBQWEsRUFBRSxFQUFFO1lBQ2pCLE9BQU8sRUFBRSxJQUFJO1lBQ2IsWUFBWSxFQUFFLElBQUk7U0FDbkIsQ0FBQyxDQUFDO0lBS21FLENBQUM7SUF0QnZFLHNCQUNJLDZDQUFZOzs7O1FBRGhCO1lBRUUsT0FBTyxJQUFJLENBQUMsYUFBYSxDQUFDO1FBQzVCLENBQUM7Ozs7O1FBQ0QsVUFBaUIsS0FBYztZQUM3QixJQUFJLENBQUMsYUFBYSxHQUFHLHFCQUFxQixDQUFDLEtBQUssQ0FBQyxDQUFDO1FBQ3BELENBQUM7OztPQUhBOzs7OztJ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OztnQ0FnQmhCLEtBQUs7dUJBQ0wsS0FBSzswQkFDTCxLQUFLOytCQUNMLEtBQUs7MEJBbUJMLFNBQVMsU0FBQyxrQkFBa0IsRUFBRSxFQUFFLE1BQU0sRUFBRSxLQUFLLEVBQUU7MkJBSy9DLFlBQVksU0FBQyxlQUFlLEVBQUUsQ0FBQyxRQUFRLENBQUM7O0lBNEozQywwQkFBQztDQUFBLEFBL0xELElBK0xDO1NBekxZLG1CQUFtQjs7O0lBQzlCLHdDQUFVOztJQUNWLDRDQUErQjs7SUFDL0IsbUNBQWtDOztJQUNsQyxzQ0FBc0I7Ozs7O0lBUXRCLDRDQUE2Qjs7SUFFN0IseUNBQVc7O0lBQ1gsMkNBQWE7O0lBQ2Isc0NBQWlCOztJQUVqQiw0Q0FJRzs7SUFFSCxzQ0FBc0U7O0lBQ3RFLDJDQUFrQjs7Ozs7SUFFTixvQ0FBdUI7Ozs7O0lBQUUsa0NBQThCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgT25Jbml0LFxyXG4gIElucHV0LFxyXG4gIFNpbXBsZUNoYW5nZXMsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgSG9zdExpc3RlbmVyLFxyXG4gIFZpZXdDaGlsZCxcclxuICBFbGVtZW50UmVmLFxyXG4gIENoYW5nZURldGVjdG9yUmVmXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tIFwiLi4vdXRpbHNcIjtcclxuaW1wb3J0IHsgcmVzcG9uc2l2ZVNpemVzIH0gZnJvbSBcIi4uL3ZhcmlhYmxlc1wiO1xyXG5pbXBvcnQgeyBjb2VyY2VCb29sZWFuUHJvcGVydHkgfSBmcm9tIFwiQGFuZ3VsYXIvY2RrL2NvZXJjaW9uXCI7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtc2lkZW5hdlwiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLXNpZGVuYXYuY29tcG9uZW50Lmh0bWxcIixcclxuICBzdHlsZVVybHM6IFtcIi4vZHhjLXNpZGVuYXYuY29tcG9uZW50LnNjc3NcIl0sXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHNdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNTaWRlbmF2Q29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0IHtcclxuICBjbGFzc05hbWU7XHJcbiAgQElucHV0KCkgYXJyb3dEaXN0YW5jZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIG1vZGU6IHN0cmluZyA9IFwib3ZlcmxheVwiO1xyXG4gIEBJbnB1dCgpIHBhZGRpbmc6IGFueTtcclxuICBASW5wdXQoKVxyXG4gIGdldCBkaXNwbGF5QXJyb3coKTogYm9vbGVhbiB7XHJcbiAgICByZXR1cm4gdGhpcy5fZGlzcGxheUFycm93O1xyXG4gIH1cclxuICBzZXQgZGlzcGxheUFycm93KHZhbHVlOiBib29sZWFuKSB7XHJcbiAgICB0aGlzLl9kaXNwbGF5QXJyb3cgPSBjb2VyY2VCb29sZWFuUHJvcGVydHkodmFsdWUpO1xyXG4gIH1cclxuICBwcml2YXRlIF9kaXNwbGF5QXJyb3cgPSB0cnVlO1xyXG5cclxuICBpbm5lcldpZHRoO1xyXG4gIGlzUmVzcG9uc2l2ZTtcclxuICBpc1Nob3duOiBib29sZWFuO1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIGFycm93RGlzdGFuY2U6IFwiXCIsXHJcbiAgICBwYWRkaW5nOiBudWxsLFxyXG4gICAgZGlzcGxheUFycm93OiB0cnVlXHJcbiAgfSk7XHJcblxyXG4gIEBWaWV3Q2hpbGQoXCJzaWRlbmF2Q29udGFpbmVyXCIsIHsgc3RhdGljOiBmYWxzZSB9KSBzaWRlbmF2OiBFbGVtZW50UmVmO1xyXG4gIHNpZGVuYXZBcnJvdzogYW55O1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIHV0aWxzOiBDc3NVdGlscywgcHJpdmF0ZSBjZHI6IENoYW5nZURldGVjdG9yUmVmKSB7fVxyXG5cclxuICBASG9zdExpc3RlbmVyKFwid2luZG93OnJlc2l6ZVwiLCBbXCIkZXZlbnRcIl0pXHJcbiAgb25SZXNpemUoZXZlbnQpIHtcclxuICAgIGlmICh0aGlzLmlzUmVzcG9uc2l2ZSA9PT0gZmFsc2UgJiYgdGhpcy5kaXNwbGF5QXJyb3cgPT09IGZhbHNlKSB7XHJcbiAgICAgIHRoaXMuaXNTaG93biA9IHRydWU7XHJcbiAgICB9XHJcbiAgICB0aGlzLnVwZGF0ZUNzcygpO1xyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHtcclxuICAgICAgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksXHJcbiAgICAgIG1vZGU6IHRoaXMubW9kZSxcclxuICAgICAgaW5uZXJXaWR0aDogdGhpcy5pbm5lcldpZHRoLFxyXG4gICAgICBpc1Jlc3BvbnNpdmU6IHRoaXMuaXNSZXNwb25zaXZlLFxyXG4gICAgICBpc1Nob3duOiB0aGlzLmlzU2hvd25cclxuICAgIH0pfWA7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgYXJyb3dDbGlja2VkKCkge1xyXG4gICAgdGhpcy5pc1Nob3duID0gIXRoaXMuaXNTaG93bjtcclxuICAgIHRoaXMudXBkYXRlQ3NzKCk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICBpZiAodGhpcy5zaWRlbmF2KSB7XHJcbiAgICAgIHRoaXMudXBkYXRlQ3NzKCk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBuZ0FmdGVyVmlld0luaXQoKSB7XHJcbiAgICB0aGlzLnVwZGF0ZUNzcygpO1xyXG4gICAgdGhpcy5jZHIuZGV0ZWN0Q2hhbmdlcygpO1xyXG4gIH1cclxuXHJcbiAgdXBkYXRlQ3NzKCkge1xyXG4gICAgdGhpcy5pbm5lcldpZHRoID0gdGhpcy5zaWRlbmF2Lm5hdGl2ZUVsZW1lbnQuY2xpZW50V2lkdGg7XHJcbiAgICBpZiAodGhpcy5pbm5lcldpZHRoIDw9IHJlc3BvbnNpdmVTaXplcy50YWJsZXQpIHtcclxuICAgICAgdGhpcy5pc1Jlc3BvbnNpdmUgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc1Jlc3BvbnNpdmUgPSBmYWxzZTtcclxuICAgICAgaWYoIXRoaXMuZGlzcGxheUFycm93ICYmICF0aGlzLmlzU2hvd24pIHtcclxuICAgICAgICB0aGlzLmlzU2hvd24gPSB0cnVlO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgICB0aGlzLmlzU2hvd24gPVxyXG4gICAgICB0aGlzLmlzU2hvd24gIT09IHVuZGVmaW5lZFxyXG4gICAgICAgID8gdGhpcy5pc1Nob3duXHJcbiAgICAgICAgOiB0aGlzLmlubmVyV2lkdGggPD0gcmVzcG9uc2l2ZVNpemVzLnRhYmxldFxyXG4gICAgICAgID8gZmFsc2VcclxuICAgICAgICA6IHRydWU7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHtcclxuICAgICAgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksXHJcbiAgICAgIG1vZGU6IHRoaXMubW9kZSxcclxuICAgICAgaW5uZXJXaWR0aDogdGhpcy5pbm5lcldpZHRoLFxyXG4gICAgICBpc1Jlc3BvbnNpdmU6IHRoaXMuaXNSZXNwb25zaXZlLFxyXG4gICAgICBpc1Nob3duOiB0aGlzLmlzU2hvd25cclxuICAgIH0pfWA7XHJcbiAgfVxyXG5cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICAuc2lkZW5hdkNvbnRhaW5lckNsYXNzIHtcclxuICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgIHBvc2l0aW9uOiByZWxhdGl2ZTtcclxuXHJcbiAgICAgICAgLnNpZGVuYXZBcnJvdyB7XHJcbiAgICAgICAgICB3aWR0aDogNDJweDtcclxuICAgICAgICAgIGhlaWdodDogNDJweDtcclxuICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6ICNEOUQ5RDk4MDtcclxuICAgICAgICAgIGJvcmRlci1yYWRpdXM6IDUwJTtcclxuICAgICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG4gICAgICAgICAganVzdGlmeS1jb250ZW50OiBjZW50ZXI7XHJcbiAgICAgICAgICBwb3NpdGlvbjogYWJzb2x1dGU7XHJcbiAgICAgICAgICBsZWZ0OiAke1xyXG4gICAgICAgICAgICBpbnB1dHMuaW5uZXJXaWR0aCA8PSByZXNwb25zaXZlU2l6ZXMudGFibGV0XHJcbiAgICAgICAgICAgICAgPyBcImNhbGMoNjAlIC0gMjFweClcIlxyXG4gICAgICAgICAgICAgIDogXCIyNzlweFwiXHJcbiAgICAgICAgICB9O1xyXG4gICAgICAgICAgdG9wOiAke1xyXG4gICAgICAgICAgICBpbnB1dHMuYXJyb3dEaXN0YW5jZSA/IGlucHV0cy5hcnJvd0Rpc3RhbmNlIDogXCJjYWxjKDUwJSAtIDIxcHgpXCJcclxuICAgICAgICAgIH07XHJcbiAgICAgICAgICB0cmFuc2Zvcm06ICR7XHJcbiAgICAgICAgICAgIGlucHV0cy5pc1Nob3duXHJcbiAgICAgICAgICAgICAgPyBcInRyYW5zbGF0ZVgoMClcIlxyXG4gICAgICAgICAgICAgIDogIWlucHV0cy5pc1Nob3duXHJcbiAgICAgICAgICAgICAgPyBpbnB1dHMuaW5uZXJXaWR0aCA8PSByZXNwb25zaXZlU2l6ZXMudGFibGV0XHJcbiAgICAgICAgICAgICAgICAgID8gXCJ0cmFuc2xhdGVYKC1cIiArIChpbnB1dHMuaW5uZXJXaWR0aCAqIDAuNikgKyBcInB4KVwiXHJcbiAgICAgICAgICAgICAgICA6IFwidHJhbnNsYXRlWCgtMjk3cHgpXCJcclxuICAgICAgICAgICAgICA6IFwiXCJcclxuICAgICAgICAgIH07XHJcbiAgICAgICAgICB0cmFuc2l0aW9uOiB0cmFuc2Zvcm0gMC40cyBlYXNlLWluLW91dDtcclxuICAgICAgICAgIGN1cnNvcjogcG9pbnRlcjtcclxuICAgICAgICAgIHotaW5kZXg6ICR7XHJcbiAgICAgICAgICAgIGlucHV0cy5tb2RlID09PSBcIm92ZXJsYXlcIiB8fCB0aGlzLmlzUmVzcG9uc2l2ZSA/IFwiNDAxXCIgOiBcImF1dG9cIlxyXG4gICAgICAgICAgfTtcclxuICAgICAgICAgIC5zaWRlbmF2QXJyb3dJbWFnZSB7XHJcbiAgICAgICAgICAgIGhlaWdodDogMThweDtcclxuICAgICAgICAgICAgd2lkdGg6IDE4cHg7XHJcbiAgICAgICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgICAgICAgIG1hcmdpbi1sZWZ0OiAke2lucHV0cy5pc1Nob3duID8gXCIwcHhcIiA6IFwiMTBweFwifTtcclxuICAgICAgICAgICAgdHJhbnNmb3JtOiAke2lucHV0cy5pc1Nob3duID8gXCJyb3RhdGUoLTE4MGRlZylcIiA6IFwicm90YXRlKDBkZWcpXCJ9O1xyXG4gICAgICAgICAgICB0cmFuc2l0aW9uOiBtYXJnaW4gMC40cyBlYXNlLWluLCB0cmFuc2Zvcm0gMC40cyBlYXNlLWluLW91dDtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcblxyXG4gICAgICAgIGR4Yy1zaWRlbmF2LW1lbnUge1xyXG4gICAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICAgIGZsZXgtZGlyZWN0aW9uOiBjb2x1bW47XHJcbiAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiAjZjhmOGY4O1xyXG4gICAgICAgICAgd2lkdGg6ICR7XHJcbiAgICAgICAgICAgIGlucHV0cy5pbm5lcldpZHRoIDw9IHJlc3BvbnNpdmVTaXplcy50YWJsZXQgPyBcIjYwJVwiIDogXCIzMDBweFwiXHJcbiAgICAgICAgICB9O1xyXG4gICAgICAgICAgYm94LXNpemluZzogYm9yZGVyLWJveDtcclxuICAgICAgICAgICR7dGhpcy51dGlscy5nZXRQYWRkaW5ncyhpbnB1dHMucGFkZGluZyl9XHJcbiAgICAgICAgICB6LWluZGV4OiAke2lucHV0cy5tb2RlID09PSBcIm92ZXJsYXlcIiB8fCBpbnB1dHMuaXNSZXNwb25zaXZlID8gXCI0MDBcIiA6IFwiYXV0b1wifTtcclxuICAgICAgICAgIHRyYW5zZm9ybTogJHtcclxuICAgICAgICAgICAgaW5wdXRzLmlzU2hvd25cclxuICAgICAgICAgICAgICA/IFwidHJhbnNsYXRlWCgwKVwiXHJcbiAgICAgICAgICAgICAgOiAhaW5wdXRzLmlzU2hvd25cclxuICAgICAgICAgICAgICA/IFwidHJhbnNsYXRlWCgtMTAwJSlcIlxyXG4gICAgICAgICAgICAgIDogXCJcIlxyXG4gICAgICAgICAgfTtcclxuICAgICAgICAgIG9wYWNpdHk6ICR7aW5wdXRzLmlzU2hvd24gPyBcIjFcIiA6IFwiMFwifTtcclxuICAgICAgICAgIHZpc2liaWxpdHk6ICR7aW5wdXRzLmlzU2hvd24gPyBcInZpc2libGVcIiA6IFwiaGlkZGVuXCJ9O1xyXG4gICAgICAgICAgdHJhbnNpdGlvbjogdHJhbnNmb3JtIDAuNHMgZWFzZS1pbi1vdXQsIG9wYWNpdHkgMC40cyBlYXNlLWluLW91dCwgdmlzaWJpbGl0eSAwLjRzIGVhc2UtaW4tb3V0O1xyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgZHhjLXNpZGVuYXYtY29udGVudCB7XHJcbiAgICAgICAgICBib3gtc2l6aW5nOiBib3JkZXItYm94O1xyXG4gICAgICAgICAgZmxleC1ncm93OiAxO1xyXG4gICAgICAgICAgaGVpZ2h0OiAxMDAlO1xyXG4gICAgICAgICAgJHt0aGlzLnV0aWxzLmdldFBhZGRpbmdzKGlucHV0cy5wYWRkaW5nKX1cclxuICAgICAgICAgIG1hcmdpbi1sZWZ0OiAke1xyXG4gICAgICAgICAgICBpbnB1dHMuaXNTaG93biAmJiBpbnB1dHMubW9kZSA9PT0gXCJwdXNoXCIgJiYgIWlucHV0cy5pc1Jlc3BvbnNpdmVcclxuICAgICAgICAgICAgICA/IFwiXCJcclxuICAgICAgICAgICAgICA6ICFpbnB1dHMuaXNSZXNwb25zaXZlXHJcbiAgICAgICAgICAgICAgPyBcIi0zMDBweFwiXHJcbiAgICAgICAgICAgICAgOiBcIi02MCVcIlxyXG4gICAgICAgICAgfTtcclxuICAgICAgICAgIHRyYW5zaXRpb246IG1hcmdpbiAwLjRzIGVhc2UtaW4tb3V0O1xyXG4gICAgICAgICAgd2lkdGg6ICR7XHJcbiAgICAgICAgICAgIGlucHV0cy5pc1Nob3duICYmIGlucHV0cy5tb2RlID09PSBcInB1c2hcIiAmJiAhaW5wdXRzLmlzUmVzcG9uc2l2ZVxyXG4gICAgICAgICAgICAgID8gXCJjYWxjKDEwMCUgLSAzMDBweClcIlxyXG4gICAgICAgICAgICAgIDogXCJjYWxjKDEwMCUpXCJcclxuICAgICAgICAgIH07XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxufVxyXG4iXX0=