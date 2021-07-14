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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXNpZGVuYXYuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXNpZGVuYXYvZHhjLXNpZGVuYXYuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBRVQsS0FBSyxFQUdMLFlBQVksRUFDWixTQUFTLEVBQ1QsVUFBVSxFQUNWLGlCQUFpQixFQUNsQixNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUNwQyxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sY0FBYyxDQUFDO0FBQy9DLE9BQU8sRUFBRSxxQkFBcUIsRUFBRSxNQUFNLHVCQUF1QixDQUFDO0FBRTlEO0lBaUNFLDZCQUFvQixLQUFlLEVBQVUsR0FBc0I7UUFBL0MsVUFBSyxHQUFMLEtBQUssQ0FBVTtRQUFVLFFBQUcsR0FBSCxHQUFHLENBQW1CO1FBeEIxRCxTQUFJLEdBQVcsU0FBUyxDQUFDO1FBUzFCLGtCQUFhLEdBQUcsSUFBSSxDQUFDO1FBTTdCLGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsYUFBYSxFQUFFLEVBQUU7WUFDakIsT0FBTyxFQUFFLElBQUk7WUFDYixZQUFZLEVBQUUsSUFBSTtTQUNuQixDQUFDLENBQUM7SUFLbUUsQ0FBQztJQXRCdkUsc0JBQ0ksNkNBQVk7Ozs7UUFEaEI7WUFFRSxPQUFPLElBQUksQ0FBQyxhQUFhLENBQUM7UUFDNUIsQ0FBQzs7Ozs7UUFDRCxVQUFpQixLQUFjO1lBQzdCLElBQUksQ0FBQyxhQUFhLEdBQUcscUJBQXFCLENBQUMsS0FBSyxDQUFDLENBQUM7UUFDcEQsQ0FBQzs7O09BSEE7Ozs7O0lBc0JELHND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aEIsS0FBSzt1QkFDTCxLQUFLOzBCQUNMLEtBQUs7K0JBQ0wsS0FBSzswQkFtQkwsU0FBUyxTQUFDLGtCQUFrQixFQUFFLEVBQUUsTUFBTSxFQUFFLEtBQUssRUFBRTsyQkFLL0MsWUFBWSxTQUFDLGVBQWUsRUFBRSxDQUFDLFFBQVEsQ0FBQzs7SUE0SjNDLDBCQUFDO0NBQUEsQUEvTEQsSUErTEM7U0F6TFksbUJBQW1COzs7SUFDOUIsd0NBQVU7O0lBQ1YsNENBQStCOztJQUMvQixtQ0FBa0M7O0lBQ2xDLHNDQUFzQjs7Ozs7SUFRdEIsNENBQTZCOztJQUU3Qix5Q0FBVzs7SUFDWCwyQ0FBYTs7SUFDYixzQ0FBaUI7O0lBRWpCLDRDQUlHOztJQUVILHNDQUFzRTs7SUFDdEUsMkNBQWtCOzs7OztJQUVOLG9DQUF1Qjs7Ozs7SUFBRSxrQ0FBOEIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBPbkluaXQsXHJcbiAgSW5wdXQsXHJcbiAgU2ltcGxlQ2hhbmdlcyxcclxuICBIb3N0QmluZGluZyxcclxuICBIb3N0TGlzdGVuZXIsXHJcbiAgVmlld0NoaWxkLFxyXG4gIEVsZW1lbnRSZWYsXHJcbiAgQ2hhbmdlRGV0ZWN0b3JSZWZcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tIFwicnhqc1wiO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gXCIuLi91dGlsc1wiO1xyXG5pbXBvcnQgeyByZXNwb25zaXZlU2l6ZXMgfSBmcm9tIFwiLi4vdmFyaWFibGVzXCI7XHJcbmltcG9ydCB7IGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSB9IGZyb20gXCJAYW5ndWxhci9jZGsvY29lcmNpb25cIjtcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1zaWRlbmF2XCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtc2lkZW5hdi5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW1wiLi9keGMtc2lkZW5hdi5jb21wb25lbnQuc2Nzc1wiXSxcclxuICBwcm92aWRlcnM6IFtDc3NVdGlsc11cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y1NpZGVuYXZDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQge1xyXG4gIGNsYXNzTmFtZTtcclxuICBASW5wdXQoKSBhcnJvd0Rpc3RhbmNlOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgbW9kZTogc3RyaW5nID0gXCJvdmVybGF5XCI7XHJcbiAgQElucHV0KCkgcGFkZGluZzogYW55O1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IGRpc3BsYXlBcnJvdygpOiBib29sZWFuIHtcclxuICAgIHJldHVybiB0aGlzLl9kaXNwbGF5QXJyb3c7XHJcbiAgfVxyXG4gIHNldCBkaXNwbGF5QXJyb3codmFsdWU6IGJvb2xlYW4pIHtcclxuICAgIHRoaXMuX2Rpc3BsYXlBcnJvdyA9IGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX2Rpc3BsYXlBcnJvdyA9IHRydWU7XHJcblxyXG4gIGlubmVyV2lkdGg7XHJcbiAgaXNSZXNwb25zaXZlO1xyXG4gIGlzU2hvd246IGJvb2xlYW47XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgYXJyb3dEaXN0YW5jZTogXCJcIixcclxuICAgIHBhZGRpbmc6IG51bGwsXHJcbiAgICBkaXNwbGF5QXJyb3c6IHRydWVcclxuICB9KTtcclxuXHJcbiAgQFZpZXdDaGlsZChcInNpZGVuYXZDb250YWluZXJcIiwgeyBzdGF0aWM6IGZhbHNlIH0pIHNpZGVuYXY6IEVsZW1lbnRSZWY7XHJcbiAgc2lkZW5hdkFycm93OiBhbnk7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzLCBwcml2YXRlIGNkcjogQ2hhbmdlRGV0ZWN0b3JSZWYpIHt9XHJcblxyXG4gIEBIb3N0TGlzdGVuZXIoXCJ3aW5kb3c6cmVzaXplXCIsIFtcIiRldmVudFwiXSlcclxuICBvblJlc2l6ZShldmVudCkge1xyXG4gICAgaWYgKHRoaXMuaXNSZXNwb25zaXZlID09PSBmYWxzZSAmJiB0aGlzLmRpc3BsYXlBcnJvdyA9PT0gZmFsc2UpIHtcclxuICAgICAgdGhpcy5pc1Nob3duID0gdHJ1ZTtcclxuICAgIH1cclxuICAgIHRoaXMudXBkYXRlQ3NzKCk7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUoe1xyXG4gICAgICAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSxcclxuICAgICAgbW9kZTogdGhpcy5tb2RlLFxyXG4gICAgICBpbm5lcldpZHRoOiB0aGlzLmlubmVyV2lkdGgsXHJcbiAgICAgIGlzUmVzcG9uc2l2ZTogdGhpcy5pc1Jlc3BvbnNpdmUsXHJcbiAgICAgIGlzU2hvd246IHRoaXMuaXNTaG93blxyXG4gICAgfSl9YDtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBhcnJvd0NsaWNrZWQoKSB7XHJcbiAgICB0aGlzLmlzU2hvd24gPSAhdGhpcy5pc1Nob3duO1xyXG4gICAgdGhpcy51cGRhdGVDc3MoKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKTogdm9pZCB7XHJcbiAgICBjb25zdCBpbnB1dHMgPSBPYmplY3Qua2V5cyhjaGFuZ2VzKS5yZWR1Y2UoKHJlc3VsdCwgaXRlbSkgPT4ge1xyXG4gICAgICByZXN1bHRbaXRlbV0gPSBjaGFuZ2VzW2l0ZW1dLmN1cnJlbnRWYWx1ZTtcclxuICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgIH0sIHt9KTtcclxuICAgIHRoaXMuZGVmYXVsdElucHV0cy5uZXh0KHsgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIC4uLmlucHV0cyB9KTtcclxuICAgIGlmICh0aGlzLnNpZGVuYXYpIHtcclxuICAgICAgdGhpcy51cGRhdGVDc3MoKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIG5nQWZ0ZXJWaWV3SW5pdCgpIHtcclxuICAgIHRoaXMudXBkYXRlQ3NzKCk7XHJcbiAgICB0aGlzLmNkci5kZXRlY3RDaGFuZ2VzKCk7XHJcbiAgfVxyXG5cclxuICB1cGRhdGVDc3MoKSB7XHJcbiAgICB0aGlzLmlubmVyV2lkdGggPSB0aGlzLnNpZGVuYXYubmF0aXZlRWxlbWVudC5jbGllbnRXaWR0aDtcclxuICAgIGlmICh0aGlzLmlubmVyV2lkdGggPD0gcmVzcG9uc2l2ZVNpemVzLnRhYmxldCkge1xyXG4gICAgICB0aGlzLmlzUmVzcG9uc2l2ZSA9IHRydWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzUmVzcG9uc2l2ZSA9IGZhbHNlO1xyXG4gICAgICBpZighdGhpcy5kaXNwbGF5QXJyb3cgJiYgIXRoaXMuaXNTaG93bikge1xyXG4gICAgICAgIHRoaXMuaXNTaG93biA9IHRydWU7XHJcbiAgICAgIH1cclxuICAgIH1cclxuICAgIHRoaXMuaXNTaG93biA9XHJcbiAgICAgIHRoaXMuaXNTaG93biAhPT0gdW5kZWZpbmVkXHJcbiAgICAgICAgPyB0aGlzLmlzU2hvd25cclxuICAgICAgICA6IHRoaXMuaW5uZXJXaWR0aCA8PSByZXNwb25zaXZlU2l6ZXMudGFibGV0XHJcbiAgICAgICAgPyBmYWxzZVxyXG4gICAgICAgIDogdHJ1ZTtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUoe1xyXG4gICAgICAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSxcclxuICAgICAgbW9kZTogdGhpcy5tb2RlLFxyXG4gICAgICBpbm5lcldpZHRoOiB0aGlzLmlubmVyV2lkdGgsXHJcbiAgICAgIGlzUmVzcG9uc2l2ZTogdGhpcy5pc1Jlc3BvbnNpdmUsXHJcbiAgICAgIGlzU2hvd246IHRoaXMuaXNTaG93blxyXG4gICAgfSl9YDtcclxuICB9XHJcblxyXG4gIGdldER5bmFtaWNTdHlsZShpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIC5zaWRlbmF2Q29udGFpbmVyQ2xhc3Mge1xyXG4gICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgcG9zaXRpb246IHJlbGF0aXZlO1xyXG5cclxuICAgICAgICAuc2lkZW5hdkFycm93IHtcclxuICAgICAgICAgIHdpZHRoOiA0MnB4O1xyXG4gICAgICAgICAgaGVpZ2h0OiA0MnB4O1xyXG4gICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogI0Q5RDlEOTgwO1xyXG4gICAgICAgICAgYm9yZGVyLXJhZGl1czogNTAlO1xyXG4gICAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgICAgICBqdXN0aWZ5LWNvbnRlbnQ6IGNlbnRlcjtcclxuICAgICAgICAgIHBvc2l0aW9uOiBhYnNvbHV0ZTtcclxuICAgICAgICAgIGxlZnQ6ICR7XHJcbiAgICAgICAgICAgIGlucHV0cy5pbm5lcldpZHRoIDw9IHJlc3BvbnNpdmVTaXplcy50YWJsZXRcclxuICAgICAgICAgICAgICA/IFwiY2FsYyg2MCUgLSAyMXB4KVwiXHJcbiAgICAgICAgICAgICAgOiBcIjI3OXB4XCJcclxuICAgICAgICAgIH07XHJcbiAgICAgICAgICB0b3A6ICR7XHJcbiAgICAgICAgICAgIGlucHV0cy5hcnJvd0Rpc3RhbmNlID8gaW5wdXRzLmFycm93RGlzdGFuY2UgOiBcImNhbGMoNTAlIC0gMjFweClcIlxyXG4gICAgICAgICAgfTtcclxuICAgICAgICAgIHRyYW5zZm9ybTogJHtcclxuICAgICAgICAgICAgaW5wdXRzLmlzU2hvd25cclxuICAgICAgICAgICAgICA/IFwidHJhbnNsYXRlWCgwKVwiXHJcbiAgICAgICAgICAgICAgOiAhaW5wdXRzLmlzU2hvd25cclxuICAgICAgICAgICAgICA/IGlucHV0cy5pbm5lcldpZHRoIDw9IHJlc3BvbnNpdmVTaXplcy50YWJsZXRcclxuICAgICAgICAgICAgICAgICAgPyBcInRyYW5zbGF0ZVgoLVwiICsgKGlucHV0cy5pbm5lcldpZHRoICogMC42KSArIFwicHgpXCJcclxuICAgICAgICAgICAgICAgIDogXCJ0cmFuc2xhdGVYKC0yOTdweClcIlxyXG4gICAgICAgICAgICAgIDogXCJcIlxyXG4gICAgICAgICAgfTtcclxuICAgICAgICAgIHRyYW5zaXRpb246IHRyYW5zZm9ybSAwLjRzIGVhc2UtaW4tb3V0O1xyXG4gICAgICAgICAgY3Vyc29yOiBwb2ludGVyO1xyXG4gICAgICAgICAgei1pbmRleDogJHtcclxuICAgICAgICAgICAgaW5wdXRzLm1vZGUgPT09IFwib3ZlcmxheVwiIHx8IHRoaXMuaXNSZXNwb25zaXZlID8gXCI0MDFcIiA6IFwiYXV0b1wiXHJcbiAgICAgICAgICB9O1xyXG4gICAgICAgICAgLnNpZGVuYXZBcnJvd0ltYWdlIHtcclxuICAgICAgICAgICAgaGVpZ2h0OiAxOHB4O1xyXG4gICAgICAgICAgICB3aWR0aDogMThweDtcclxuICAgICAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgICAgICAgbWFyZ2luLWxlZnQ6ICR7aW5wdXRzLmlzU2hvd24gPyBcIjBweFwiIDogXCIxMHB4XCJ9O1xyXG4gICAgICAgICAgICB0cmFuc2Zvcm06ICR7aW5wdXRzLmlzU2hvd24gPyBcInJvdGF0ZSgtMTgwZGVnKVwiIDogXCJyb3RhdGUoMGRlZylcIn07XHJcbiAgICAgICAgICAgIHRyYW5zaXRpb246IG1hcmdpbiAwLjRzIGVhc2UtaW4sIHRyYW5zZm9ybSAwLjRzIGVhc2UtaW4tb3V0O1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgZHhjLXNpZGVuYXYtbWVudSB7XHJcbiAgICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgICAgZmxleC1kaXJlY3Rpb246IGNvbHVtbjtcclxuICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6ICNmOGY4Zjg7XHJcbiAgICAgICAgICB3aWR0aDogJHtcclxuICAgICAgICAgICAgaW5wdXRzLmlubmVyV2lkdGggPD0gcmVzcG9uc2l2ZVNpemVzLnRhYmxldCA/IFwiNjAlXCIgOiBcIjMwMHB4XCJcclxuICAgICAgICAgIH07XHJcbiAgICAgICAgICBib3gtc2l6aW5nOiBib3JkZXItYm94O1xyXG4gICAgICAgICAgJHt0aGlzLnV0aWxzLmdldFBhZGRpbmdzKGlucHV0cy5wYWRkaW5nKX1cclxuICAgICAgICAgIHotaW5kZXg6ICR7aW5wdXRzLm1vZGUgPT09IFwib3ZlcmxheVwiIHx8IGlucHV0cy5pc1Jlc3BvbnNpdmUgPyBcIjQwMFwiIDogXCJhdXRvXCJ9O1xyXG4gICAgICAgICAgdHJhbnNmb3JtOiAke1xyXG4gICAgICAgICAgICBpbnB1dHMuaXNTaG93blxyXG4gICAgICAgICAgICAgID8gXCJ0cmFuc2xhdGVYKDApXCJcclxuICAgICAgICAgICAgICA6ICFpbnB1dHMuaXNTaG93blxyXG4gICAgICAgICAgICAgID8gXCJ0cmFuc2xhdGVYKC0xMDAlKVwiXHJcbiAgICAgICAgICAgICAgOiBcIlwiXHJcbiAgICAgICAgICB9O1xyXG4gICAgICAgICAgb3BhY2l0eTogJHtpbnB1dHMuaXNTaG93biA/IFwiMVwiIDogXCIwXCJ9O1xyXG4gICAgICAgICAgdmlzaWJpbGl0eTogJHtpbnB1dHMuaXNTaG93biA/IFwidmlzaWJsZVwiIDogXCJoaWRkZW5cIn07XHJcbiAgICAgICAgICB0cmFuc2l0aW9uOiB0cmFuc2Zvcm0gMC40cyBlYXNlLWluLW91dCwgb3BhY2l0eSAwLjRzIGVhc2UtaW4tb3V0LCB2aXNpYmlsaXR5IDAuNHMgZWFzZS1pbi1vdXQ7XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICBkeGMtc2lkZW5hdi1jb250ZW50IHtcclxuICAgICAgICAgIGJveC1zaXppbmc6IGJvcmRlci1ib3g7XHJcbiAgICAgICAgICBmbGV4LWdyb3c6IDE7XHJcbiAgICAgICAgICBoZWlnaHQ6IDEwMCU7XHJcbiAgICAgICAgICAke3RoaXMudXRpbHMuZ2V0UGFkZGluZ3MoaW5wdXRzLnBhZGRpbmcpfVxyXG4gICAgICAgICAgbWFyZ2luLWxlZnQ6ICR7XHJcbiAgICAgICAgICAgIGlucHV0cy5pc1Nob3duICYmIGlucHV0cy5tb2RlID09PSBcInB1c2hcIiAmJiAhaW5wdXRzLmlzUmVzcG9uc2l2ZVxyXG4gICAgICAgICAgICAgID8gXCJcIlxyXG4gICAgICAgICAgICAgIDogIWlucHV0cy5pc1Jlc3BvbnNpdmVcclxuICAgICAgICAgICAgICA/IFwiLTMwMHB4XCJcclxuICAgICAgICAgICAgICA6IFwiLTYwJVwiXHJcbiAgICAgICAgICB9O1xyXG4gICAgICAgICAgdHJhbnNpdGlvbjogbWFyZ2luIDAuNHMgZWFzZS1pbi1vdXQ7XHJcbiAgICAgICAgICB3aWR0aDogJHtcclxuICAgICAgICAgICAgaW5wdXRzLmlzU2hvd24gJiYgaW5wdXRzLm1vZGUgPT09IFwicHVzaFwiICYmICFpbnB1dHMuaXNSZXNwb25zaXZlXHJcbiAgICAgICAgICAgICAgPyBcImNhbGMoMTAwJSAtIDMwMHB4KVwiXHJcbiAgICAgICAgICAgICAgOiBcImNhbGMoMTAwJSlcIlxyXG4gICAgICAgICAgfTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG59XHJcbiJdfQ==