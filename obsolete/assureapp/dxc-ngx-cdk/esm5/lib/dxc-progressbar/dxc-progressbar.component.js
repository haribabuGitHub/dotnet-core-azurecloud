/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-progressbar/dxc-progressbar.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Component, Input, HostBinding } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
var DxcProgressbarComponent = /** @class */ (function () {
    function DxcProgressbarComponent(utils) {
        this.utils = utils;
        this.mode = "indeterminate";
        this.theme = "light";
        this.overlay = false;
        this.isLight = true;
        this.isDark = false;
        this.isAbsolute = false;
        this.defaultInputs = new BehaviorSubject({
            theme: "light",
            showValue: false,
            mode: "large"
        });
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    DxcProgressbarComponent.prototype.ngOnChanges = /**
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
        if (this.value || this.value === 0) {
            if (this.value <= 100 && this.value >= 0) {
                this.mode = "determinate";
            }
            else {
                if (this.value > 100) {
                    this.mode = "determinate";
                    this.value = 100;
                }
                else if (this.value < 0) {
                    this.mode = "determinate";
                    this.value = 0;
                }
                else {
                    this.value = undefined;
                    this.mode = "indeterminate";
                }
            }
        }
        else {
            this.mode = "indeterminate";
        }
        if (this.overlay === true) {
            this.isAbsolute = true;
        }
        else {
            this.isAbsolute = false;
        }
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
    DxcProgressbarComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        if (this.value) {
            this.mode = "determinate";
        }
    };
    /**
     * @param {?} inputs
     * @return {?}
     */
    DxcProgressbarComponent.prototype.getDynamicStyle = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        return css(templateObject_3 || (templateObject_3 = tslib_1.__makeTemplateObject(["\n      ", "\n      .backOverlay {\n          top: 0;\n          left: 0;\n          right: 0;\n          bottom: 0;\n          position: fixed;\n          opacity: 1;\n          ", "\n          transition: opacity 225ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n        }\n    "], ["\n      ", "\n      .backOverlay {\n          top: 0;\n          left: 0;\n          right: 0;\n          bottom: 0;\n          position: fixed;\n          opacity: 1;\n          ",
            "\n          transition: opacity 225ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;\n        }\n    "])), this.utils.getMargins(inputs.margin), inputs.overlay
            ? css(templateObject_1 || (templateObject_1 = tslib_1.__makeTemplateObject(["\n                background-color: rgba(0, 0, 0, 0.7);\n              "], ["\n                background-color: rgba(0, 0, 0, 0.7);\n              "]))) : css(templateObject_2 || (templateObject_2 = tslib_1.__makeTemplateObject(["\n                background-color: transparent;\n              "], ["\n                background-color: transparent;\n              "]))));
    };
    DxcProgressbarComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-progressbar",
                    template: "<div class=\"progressContainer\" [ngClass]=\"[overlay ? 'overlayed' : '']\">\r\n  <div class=\"backOverlay\" *ngIf=\"overlay\"></div>\r\n  <div class=\"labelContainer\" [ngClass]=\"[overlay ? '' : 'notOverlayed']\">\r\n    <span class=\"label\" *ngIf=\"label\">{{ label }}</span>\r\n    <span class=\"value\" *ngIf=\"(value || value === 0) && showValue\"\r\n      >{{ value }}%</span\r\n    >\r\n  </div>\r\n  <mat-progress-bar value=\"{{ value }}\" mode=\"{{ mode }}\"></mat-progress-bar>\r\n</div>\r\n",
                    providers: [CssUtils],
                    styles: [":host{display:block;max-width:80%;min-width:685px;margin:15px;height:auto}:host .progressContainer{width:100%}:host.absolute{position:absolute;max-width:100%;width:100%;margin:0;height:100%}:host.absolute ::ng-deep mat-progress-bar{width:80%}:host.absolute .labelContainer{width:80%}:host .backOverlay{top:0;left:0;right:0;bottom:0;position:fixed;opacity:1;transition:opacity 225ms cubic-bezier(.4,0,.2,1);background-color:#000000b3}:host .overlayed{height:100%;justify-content:center;align-items:center;top:0;left:0;flex-direction:column;position:fixed;z-index:3120;display:flex}:host ::ng-deep mat-progress-bar{border-radius:50px;height:9px;max-width:100%;min-width:685px;z-index:1;width:auto}:host ::ng-deep mat-progress-bar .mat-progress-bar-fill::after{background-color:var(--yellow,#ffed00)}:host ::ng-deep mat-progress-bar .mat-progress-bar-background{fill:transparent}:host .labelContainer{z-index:1;font-size:12px;font-family:\"Open Sans\",sans-serif;max-width:100%;min-width:685px;margin-bottom:8px;display:flex}:host .labelContainer .label{display:block;text-align:left;width:95%;text-transform:uppercase;text-overflow:ellipsis;overflow:hidden;white-space:nowrap}:host .labelContainer .value{display:inline-flex;justify-content:flex-end;width:5%}", ":host.light{color:var(--white,#fff)}:host.light .notOverlayed{color:var(--black,#000)}:host.light mat-progress-bar ::ng-deep .mat-progress-bar-buffer{background-color:#0000004d}", ":host.dark{color:var(--white,#fff)}:host.dark .notOverlayed{color:var(--white,#fff)}:host.dark mat-progress-bar ::ng-deep .mat-progress-bar-buffer{background-color:#ffffff4d}"]
                }] }
    ];
    /** @nocollapse */
    DxcProgressbarComponent.ctorParameters = function () { return [
        { type: CssUtils }
    ]; };
    DxcProgressbarComponent.propDecorators = {
        theme: [{ type: Input }],
        value: [{ type: Input }],
        label: [{ type: Input }],
        showValue: [{ type: Input }],
        overlay: [{ type: Input }],
        margin: [{ type: Input }],
        className: [{ type: HostBinding, args: ["class",] }],
        isLight: [{ type: HostBinding, args: ["class.light",] }],
        isDark: [{ type: HostBinding, args: ["class.dark",] }],
        isAbsolute: [{ type: HostBinding, args: ["class.absolute",] }]
    };
    return DxcProgressbarComponent;
}());
export { DxcProgressbarComponent };
if (false) {
    /** @type {?} */
    DxcProgressbarComponent.prototype.mode;
    /** @type {?} */
    DxcProgressbarComponent.prototype.theme;
    /** @type {?} */
    DxcProgressbarComponent.prototype.value;
    /** @type {?} */
    DxcProgressbarComponent.prototype.label;
    /** @type {?} */
    DxcProgressbarComponent.prototype.showValue;
    /** @type {?} */
    DxcProgressbarComponent.prototype.overlay;
    /** @type {?} */
    DxcProgressbarComponent.prototype.margin;
    /** @type {?} */
    DxcProgressbarComponent.prototype.className;
    /** @type {?} */
    DxcProgressbarComponent.prototype.isLight;
    /** @type {?} */
    DxcProgressbarComponent.prototype.isDark;
    /** @type {?} */
    DxcProgressbarComponent.prototype.isAbsolute;
    /** @type {?} */
    DxcProgressbarComponent.prototype.defaultInputs;
    /**
     * @type {?}
     * @private
     */
    DxcProgressbarComponent.prototype.utils;
}
var templateObject_1, templateObject_2, templateObject_3;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXByb2dyZXNzYmFyLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy1wcm9ncmVzc2Jhci9keGMtcHJvZ3Jlc3NiYXIuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBRVQsS0FBSyxFQUNMLFdBQVcsRUFJWixNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQzlCLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUVwQztJQThCRSxpQ0FBb0IsS0FBZTtRQUFmLFVBQUssR0FBTCxLQUFLLENBQVU7UUFuQm5DLFNBQUksR0FBVyxlQUFlLENBQUM7UUFDdEIsVUFBSyxHQUFXLE9BQU8sQ0FBQztRQUl4QixZQUFPLEdBQVksS0FBSyxDQUFDO1FBSU4sWUFBTyxHQUFZLElBQUksQ0FBQztRQUN6QixXQUFNLEdBQVksS0FBSyxDQUFDO1FBQ3BCLGVBQVUsR0FBWSxLQUFLLENBQUM7UUFFM0Qsa0JBQWEsR0FBRyxJQUFJLGVBQWUsQ0FBTTtZQUN2QyxLQUFLLEVBQUUsT0FBTztZQUNkLFNBQVMsRUFBRSxLQUFLO1lBQ2hCLElBQUksRUFBRSxPQUFPO1NBQ2QsQ0FBQyxDQUFDO0lBRW1DLENBQUM7Ozs7O0lBRWhDLDZDQUFXOzs7O0lBQWxCLFVBQW1CLE9BQXNCO1FBQ3ZDLElBQUksSUFBSSxDQUFDLEtBQUssS0FBSyxNQUFNLEVBQUU7WUFDekIsSUFBSSxDQUFDLE9BQU8sR0FBRyxLQUFLLENBQUM7WUFDckIsSUFBSSxDQUFDLE1BQU0sR0FBRyxJQUFJLENBQUM7U0FDcEI7YUFBTTtZQUNMLElBQUksQ0FBQyxPQUFPLEdBQUcsSUFBSSxDQUFDO1lBQ3BCLElBQUksQ0FBQyxNQUFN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LGdCQUFnQjs7SUE2RS9CLDhCQUFDO0NBQUEsQUFuR0QsSUFtR0M7U0F6RlksdUJBQXVCOzs7SUFDbEMsdUNBQStCOztJQUMvQix3Q0FBaUM7O0lBQ2pDLHdDQUF1Qjs7SUFDdkIsd0NBQXVCOztJQUN2Qiw0Q0FBNEI7O0lBQzVCLDBDQUFrQzs7SUFDbEMseUNBQXFCOztJQUVyQiw0Q0FBZ0M7O0lBQ2hDLDBDQUFvRDs7SUFDcEQseUNBQW1EOztJQUNuRCw2Q0FBMkQ7O0lBRTNELGdEQUlHOzs7OztJQUVTLHdDQUF1QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIE9uSW5pdCxcclxuICBJbnB1dCxcclxuICBIb3N0QmluZGluZyxcclxuICBPdXRwdXQsXHJcbiAgRXZlbnRFbWl0dGVyLFxyXG4gIFNpbXBsZUNoYW5nZXNcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tIFwicnhqc1wiO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gXCIuLi91dGlsc1wiO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLXByb2dyZXNzYmFyXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtcHJvZ3Jlc3NiYXIuY29tcG9uZW50Lmh0bWxcIixcclxuICBzdHlsZVVybHM6IFtcclxuICAgIFwiLi9keGMtcHJvZ3Jlc3NiYXIuY29tcG9uZW50LnNjc3NcIixcclxuICAgIFwiLi9keGMtbGlnaHQtcHJvZ3Jlc3NiYXIuY29tcG9uZW50LnNjc3NcIixcclxuICAgIFwiLi9keGMtZGFyay1wcm9ncmVzc2Jhci5jb21wb25lbnQuc2Nzc1wiXHJcbiAgXSxcclxuICBwcm92aWRlcnM6IFtDc3NVdGlsc11cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y1Byb2dyZXNzYmFyQ29tcG9uZW50IHtcclxuICBtb2RlOiBzdHJpbmcgPSBcImluZGV0ZXJtaW5hdGVcIjtcclxuICBASW5wdXQoKSB0aGVtZTogc3RyaW5nID0gXCJsaWdodFwiO1xyXG4gIEBJbnB1dCgpIHZhbHVlOiBudW1iZXI7XHJcbiAgQElucHV0KCkgbGFiZWw6IHN0cmluZztcclxuICBASW5wdXQoKSBzaG93VmFsdWU6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgb3ZlcmxheTogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIG1hcmdpbjogYW55O1xyXG5cclxuICBASG9zdEJpbmRpbmcoXCJjbGFzc1wiKSBjbGFzc05hbWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MubGlnaHRcIikgaXNMaWdodDogYm9vbGVhbiA9IHRydWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuZGFya1wiKSBpc0Rhcms6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5hYnNvbHV0ZVwiKSBpc0Fic29sdXRlOiBib29sZWFuID0gZmFsc2U7XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgdGhlbWU6IFwibGlnaHRcIixcclxuICAgIHNob3dWYWx1ZTogZmFsc2UsXHJcbiAgICBtb2RlOiBcImxhcmdlXCJcclxuICB9KTtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSB1dGlsczogQ3NzVXRpbHMpIHt9XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKTogdm9pZCB7XHJcbiAgICBpZiAodGhpcy50aGVtZSA9PT0gXCJkYXJrXCIpIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gZmFsc2U7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gdHJ1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IHRydWU7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgICBpZiAodGhpcy52YWx1ZSB8fCB0aGlzLnZhbHVlID09PSAwKSB7XHJcbiAgICAgIGlmICh0aGlzLnZhbHVlIDw9IDEwMCAmJiB0aGlzLnZhbHVlID49IDApIHtcclxuICAgICAgICB0aGlzLm1vZGUgPSBcImRldGVybWluYXRlXCI7XHJcbiAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgaWYgKHRoaXMudmFsdWUgPiAxMDApIHtcclxuICAgICAgICAgIHRoaXMubW9kZSA9IFwiZGV0ZXJtaW5hdGVcIjtcclxuICAgICAgICAgIHRoaXMudmFsdWUgPSAxMDA7XHJcbiAgICAgICAgfSBlbHNlIGlmICh0aGlzLnZhbHVlIDwgMCkge1xyXG4gICAgICAgICAgdGhpcy5tb2RlID0gXCJkZXRlcm1pbmF0ZVwiO1xyXG4gICAgICAgICAgdGhpcy52YWx1ZSA9IDA7XHJcbiAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgIHRoaXMudmFsdWUgPSB1bmRlZmluZWQ7XHJcbiAgICAgICAgICB0aGlzLm1vZGUgPSBcImluZGV0ZXJtaW5hdGVcIjtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMubW9kZSA9IFwiaW5kZXRlcm1pbmF0ZVwiO1xyXG4gICAgfVxyXG4gICAgaWYgKHRoaXMub3ZlcmxheSA9PT0gdHJ1ZSkge1xyXG4gICAgICB0aGlzLmlzQWJzb2x1dGUgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc0Fic29sdXRlID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgICBjb25zdCBpbnB1dHMgPSBPYmplY3Qua2V5cyhjaGFuZ2VzKS5yZWR1Y2UoKHJlc3VsdCwgaXRlbSkgPT4ge1xyXG4gICAgICByZXN1bHRbaXRlbV0gPSBjaGFuZ2VzW2l0ZW1dLmN1cnJlbnRWYWx1ZTtcclxuICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgIH0sIHt9KTtcclxuICAgIHRoaXMuZGVmYXVsdElucHV0cy5uZXh0KHsgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIC4uLmlucHV0cyB9KTtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkluaXQoKTogdm9pZCB7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG5cclxuICAgIGlmICh0aGlzLnZhbHVlKSB7XHJcbiAgICAgIHRoaXMubW9kZSA9IFwiZGV0ZXJtaW5hdGVcIjtcclxuICAgIH1cclxuICB9XHJcbiAgZ2V0RHluYW1pY1N0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgJHt0aGlzLnV0aWxzLmdldE1hcmdpbnMoaW5wdXRzLm1hcmdpbil9XHJcbiAgICAgIC5iYWNrT3ZlcmxheSB7XHJcbiAgICAgICAgICB0b3A6IDA7XHJcbiAgICAgICAgICBsZWZ0OiAwO1xyXG4gICAgICAgICAgcmlnaHQ6IDA7XHJcbiAgICAgICAgICBib3R0b206IDA7XHJcbiAgICAgICAgICBwb3NpdGlvbjogZml4ZWQ7XHJcbiAgICAgICAgICBvcGFjaXR5OiAxO1xyXG4gICAgICAgICAgJHtpbnB1dHMub3ZlcmxheVxyXG4gICAgICAgICAgICA/IGNzc2BcclxuICAgICAgICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6IHJnYmEoMCwgMCwgMCwgMC43KTtcclxuICAgICAgICAgICAgICBgXHJcbiAgICAgICAgICAgIDogY3NzYFxyXG4gICAgICAgICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdHJhbnNwYXJlbnQ7XHJcbiAgICAgICAgICAgICAgYH1cclxuICAgICAgICAgIHRyYW5zaXRpb246IG9wYWNpdHkgMjI1bXMgY3ViaWMtYmV6aWVyKDAuNCwgMCwgMC4yLCAxKSAwbXM7XHJcbiAgICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcbn1cclxuIl19