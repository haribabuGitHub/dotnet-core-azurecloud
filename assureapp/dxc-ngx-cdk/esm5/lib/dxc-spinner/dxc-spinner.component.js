/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-spinner/dxc-spinner.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Component, Input, HostBinding } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
var DxcSpinnerComponent = /** @class */ (function () {
    function DxcSpinnerComponent(utils) {
        this.utils = utils;
        this.type = "indeterminate";
        this.theme = "light";
        this.showValue = false;
        this.mode = "large";
        this.isLight = true;
        this.isDark = false;
        this.isOverlayed = false;
        this.isSmall = false;
        this.isLarge = true;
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
    DxcSpinnerComponent.prototype.ngOnChanges = /**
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
                this.type = "determinate";
            }
            else {
                if (this.value > 100) {
                    this.type = "determinate";
                    this.value = 100;
                }
                else if (this.value < 0) {
                    this.type = "determinate";
                    this.value = 0;
                }
                else {
                    this.value = undefined;
                    this.type = "indeterminate";
                }
            }
        }
        else {
            this.type = "indeterminate";
        }
        if (this.mode === "overlay") {
            this.isOverlayed = true;
            this.isLarge = false;
            this.isSmall = false;
        }
        else if (this.mode === "small") {
            this.isOverlayed = false;
            this.isLarge = false;
            this.isSmall = true;
        }
        else if (this.mode === "large") {
            this.isOverlayed = false;
            this.isLarge = true;
            this.isSmall = false;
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
    DxcSpinnerComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        if (this.value) {
            this.type = "determinate";
        }
    };
    /**
     * @param {?} inputs
     * @return {?}
     */
    DxcSpinnerComponent.prototype.getDynamicStyle = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        return css(templateObject_1 || (templateObject_1 = tslib_1.__makeTemplateObject(["\n      ", "\n    "], ["\n      ", "\n    "])), this.utils.getMargins(inputs.margin));
    };
    DxcSpinnerComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-spinner",
                    template: "<div theme class=\"spinnerContainer\" [ngClass] = \"{'overlayed': mode === 'overlay', 'smaller': mode === 'small', 'larger': mode === 'large'}\">\r\n  <div\r\n    class=\"backOverlay\"\r\n    *ngIf=\"mode === 'overlay'\"\r\n  ></div>\r\n  <mat-progress-spinner class=\"backCircle\" value=\"100\"></mat-progress-spinner>\r\n  <mat-progress-spinner value=\"{{ value }}\" mode=\"{{ type }}\" class=\"spinner\">\r\n  </mat-progress-spinner>\r\n  <div *ngIf=\"mode!=='small'\" [ngClass]=\"{'notOverlayed': mode !== 'overlay'}\" class=\"labelsContainer\">\r\n    <p class=\"label\">{{label}}</p>\r\n    <p class=\"value\" *ngIf=\"(value || value === 0) && showValue\">{{ value }}%</p>\r\n  </div>\r\n</div>\r\n",
                    providers: [CssUtils],
                    styles: [":host{display:inline-block}:host.large{height:140px;width:140px}:host.small{height:30px;width:30px}:host.overlay{height:100vh;width:100vw;display:-webkit-box;display:flex;position:fixed;top:0;left:0;-webkit-box-pack:center;justify-content:center;-webkit-box-align:center;align-items:center;z-index:312}:host .spinnerContainer{height:inherit;width:inherit;position:relative;display:-webkit-box;display:flex;-webkit-box-align:center;align-items:center;-webkit-box-pack:center;justify-content:center}:host .spinnerContainer .backOverlay{width:100vw;height:100vh;opacity:1;-webkit-transition:opacity 225ms cubic-bezier(.4,0,.2,1);transition:opacity 225ms cubic-bezier(.4,0,.2,1);position:fixed;top:0;left:0}:host .spinnerContainer.overlayed{width:140px;height:140px}:host .spinnerContainer.notOverlayed{height:auto;width:auto;position:fixed;top:0;left:0;z-index:1}:host .spinnerContainer .mat-progress-spinner ::ng-deep,:host .spinnerContainer .mat-spinner ::ng-deep{width:inherit!important;height:inherit!important}:host .spinnerContainer .mat-progress-spinner ::ng-deep svg,:host .spinnerContainer .mat-spinner ::ng-deep svg{width:inherit!important;height:inherit!important}:host .spinnerContainer .mat-progress-spinner ::ng-deep circle,:host .spinnerContainer .mat-spinner ::ng-deep circle{stroke-width:6px!important}:host .spinnerContainer.smaller .mat-progress-spinner ::ng-deep circle,:host .spinnerContainer.smaller .mat-spinner ::ng-deep circle{stroke-width:16px!important}:host .spinnerContainer .labelsContainer{position:absolute;margin:0 auto;display:block;width:110px;font-size:12px}:host .spinnerContainer .labelsContainer p{margin:0}:host .spinnerContainer .labelsContainer p.label,:host .spinnerContainer .labelsContainer p.value{width:100%;white-space:nowrap;overflow:hidden;text-overflow:ellipsis;text-align:center;text-transform:uppercase}:host .mat-progress-spinner ::ng-deep,:host .mat-spinner ::ng-deep{position:absolute}", ":host.light .spinnerContainer .backOverlay{background-color:#000000b3}:host.light .spinnerContainer .labelsContainer{color:var(--white)}:host.light .spinnerContainer .labelsContainer.notOverlayed{color:var(--black)}:host.light .mat-progress-spinner.backCircle ::ng-deep circle{stroke:var(--white)}:host.light .mat-progress-spinner.spinner ::ng-deep circle,:host.light .mat-spinner.spinner ::ng-deep circle{stroke:var(--yellow)}", ":host.dark .spinnerContainer .backOverlay{background-color:#000000B3}:host.dark .spinnerContainer .labelsContainer{color:var(--white)}:host.dark .spinnerContainer .labelsContainer.overlayed{color:var(--white)}:host.dark .mat-progress-spinner.backCircle ::ng-deep circle{stroke:var(--white)}:host.dark .mat-progress-spinner.spinner ::ng-deep circle,:host.dark .mat-spinner.spinner ::ng-deep circle{stroke:var(--yellow)}"]
                }] }
    ];
    /** @nocollapse */
    DxcSpinnerComponent.ctorParameters = function () { return [
        { type: CssUtils }
    ]; };
    DxcSpinnerComponent.propDecorators = {
        theme: [{ type: Input }],
        value: [{ type: Input }],
        label: [{ type: Input }],
        showValue: [{ type: Input }],
        overlay: [{ type: Input }],
        mode: [{ type: Input }],
        margin: [{ type: Input }],
        className: [{ type: HostBinding, args: ["class",] }],
        isLight: [{ type: HostBinding, args: ["class.light",] }],
        isDark: [{ type: HostBinding, args: ["class.dark",] }],
        isOverlayed: [{ type: HostBinding, args: ["class.overlay",] }],
        isSmall: [{ type: HostBinding, args: ["class.small",] }],
        isLarge: [{ type: HostBinding, args: ["class.large",] }]
    };
    return DxcSpinnerComponent;
}());
export { DxcSpinnerComponent };
if (false) {
    /** @type {?} */
    DxcSpinnerComponent.prototype.type;
    /** @type {?} */
    DxcSpinnerComponent.prototype.theme;
    /** @type {?} */
    DxcSpinnerComponent.prototype.value;
    /** @type {?} */
    DxcSpinnerComponent.prototype.label;
    /** @type {?} */
    DxcSpinnerComponent.prototype.showValue;
    /** @type {?} */
    DxcSpinnerComponent.prototype.overlay;
    /** @type {?} */
    DxcSpinnerComponent.prototype.mode;
    /** @type {?} */
    DxcSpinnerComponent.prototype.margin;
    /** @type {?} */
    DxcSpinnerComponent.prototype.className;
    /** @type {?} */
    DxcSpinnerComponent.prototype.isLight;
    /** @type {?} */
    DxcSpinnerComponent.prototype.isDark;
    /** @type {?} */
    DxcSpinnerComponent.prototype.isOverlayed;
    /** @type {?} */
    DxcSpinnerComponent.prototype.isSmall;
    /** @type {?} */
    DxcSpinnerComponent.prototype.isLarge;
    /** @type {?} */
    DxcSpinnerComponent.prototype.defaultInputs;
    /**
     * @type {?}
     * @private
     */
    DxcSpinnerComponent.prototype.utils;
}
var templateObject_1;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXNwaW5uZXIuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vQGRpYWFzL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy1zcGlubmVyL2R4Yy1zcGlubmVyLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUVULEtBQUssRUFDTCxXQUFXLEVBRVosTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFFcEM7SUFrQ0UsNkJBQW9CLEtBQWU7UUFBZixVQUFLLEdBQUwsS0FBSyxDQUFVO1FBdkJuQyxTQUFJLEdBQVcsZUFBZSxDQUFDO1FBQ3RCLFVBQUssR0FBVyxPQUFPLENBQUM7UUFHeEIsY0FBUyxHQUFZLEtBQUssQ0FBQztRQUUzQixTQUFJLEdBQVcsT0FBTyxDQUFDO1FBSUosWUFBTyxHQUFZLElBQUksQ0FBQztRQUN6QixXQUFNLEdBQVksS0FBSyxDQUFDO1FBRXJCLGdCQUFXLEdBQVksS0FBSyxDQUFDO1FBQy9CLFlBQU8sR0FBWSxLQUFLLENBQUM7UUFDekIsWUFBTyxHQUFZLElBQUksQ0FBQztRQUVwRCxrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLEtBQUssRUFBRSxPQUFPO1lBQ2QsU0FBUyxFQUFFLEtBQUs7WUFDaEIsSUFBSSxFQUFFLE9BQU87U0FDZCxDQUFDLENBQUM7SUFFbUMsQ0FBQzs7Ozs7SUFFaEMseUNBQVc7Ozs7SUFBbEIsVUFBbUIsT0FBc0I7UUFDdkMsSUFBSSxJQUFJLENBQUMsS0FBSyxLQUFLLE1BQU0sRUFBRTtZQUN6QixJQUFJLENBQUMsT0FBTyxHQUFHLEtBQUssQ0FBQztZQUNyQixJQUFJLENBQUMsTUFBTSxHQUFHLElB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LFVBQVUsQ0FBQyxNQUFNLENBQUMsTUFBTSxDQUFDLEVBQ3RDO0lBQ0osQ0FBQzs7Z0JBOUZGLFNBQVMsU0FBQztvQkFDVCxRQUFRLEVBQUUsYUFBYTtvQkFDdkIsNHNCQUEyQztvQkFNM0MsU0FBUyxFQUFFLENBQUMsUUFBUSxDQUFDOztpQkFDdEI7Ozs7Z0JBWFEsUUFBUTs7O3dCQWNkLEtBQUs7d0JBQ0wsS0FBSzt3QkFDTCxLQUFLOzRCQUNMLEtBQUs7MEJBQ0wsS0FBSzt1QkFDTCxLQUFLO3lCQUNMLEtBQUs7NEJBRUwsV0FBVyxTQUFDLE9BQU87MEJBQ25CLFdBQVcsU0FBQyxhQUFhO3lCQUN6QixXQUFXLFNBQUMsWUFBWTs4QkFFeEIsV0FBVyxTQUFDLGVBQWU7MEJBQzNCLFdBQVcsU0FBQyxhQUFhOzBCQUN6QixXQUFXLFNBQUMsYUFBYTs7SUFxRTVCLDBCQUFDO0NBQUEsQUEvRkQsSUErRkM7U0FyRlksbUJBQW1COzs7SUFDOUIsbUNBQStCOztJQUMvQixvQ0FBaUM7O0lBQ2pDLG9DQUF1Qjs7SUFDdkIsb0NBQXVCOztJQUN2Qix3Q0FBb0M7O0lBQ3BDLHNDQUEwQjs7SUFDMUIsbUNBQWdDOztJQUNoQyxxQ0FBcUI7O0lBRXJCLHdDQUFnQzs7SUFDaEMsc0NBQW9EOztJQUNwRCxxQ0FBbUQ7O0lBRW5ELDBDQUEyRDs7SUFDM0Qsc0NBQXFEOztJQUNyRCxzQ0FBb0Q7O0lBRXBELDRDQUlHOzs7OztJQUVTLG9DQUF1QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIE9uSW5pdCxcclxuICBJbnB1dCxcclxuICBIb3N0QmluZGluZyxcclxuICBTaW1wbGVDaGFuZ2VzXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tIFwiLi4vdXRpbHNcIjtcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1zcGlubmVyXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtc3Bpbm5lci5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW1xyXG4gICAgXCIuL2R4Yy1zcGlubmVyLmNvbXBvbmVudC5zY3NzXCIsXHJcbiAgICBcIi4vZHhjLWxpZ2h0LXNwaW5uZXIuY29tcG9uZW50LnNjc3NcIixcclxuICAgIFwiLi9keGMtZGFyay1zcGlubmVyLmNvbXBvbmVudC5zY3NzXCJcclxuICBdLFxyXG4gIHByb3ZpZGVyczogW0Nzc1V0aWxzXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjU3Bpbm5lckNvbXBvbmVudCB7XHJcbiAgdHlwZTogc3RyaW5nID0gXCJpbmRldGVybWluYXRlXCI7XHJcbiAgQElucHV0KCkgdGhlbWU6IHN0cmluZyA9IFwibGlnaHRcIjtcclxuICBASW5wdXQoKSB2YWx1ZTogbnVtYmVyO1xyXG4gIEBJbnB1dCgpIGxhYmVsOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgc2hvd1ZhbHVlOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQElucHV0KCkgb3ZlcmxheTogYm9vbGVhbjtcclxuICBASW5wdXQoKSBtb2RlOiBzdHJpbmcgPSBcImxhcmdlXCI7XHJcbiAgQElucHV0KCkgbWFyZ2luOiBhbnk7XHJcbiAgXHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgY2xhc3NOYW1lO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmxpZ2h0XCIpIGlzTGlnaHQ6IGJvb2xlYW4gPSB0cnVlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmRhcmtcIikgaXNEYXJrOiBib29sZWFuID0gZmFsc2U7XHJcblxyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLm92ZXJsYXlcIikgaXNPdmVybGF5ZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5zbWFsbFwiKSBpc1NtYWxsOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MubGFyZ2VcIikgaXNMYXJnZTogYm9vbGVhbiA9IHRydWU7XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgdGhlbWU6IFwibGlnaHRcIixcclxuICAgIHNob3dWYWx1ZTogZmFsc2UsXHJcbiAgICBtb2RlOiBcImxhcmdlXCJcclxuICB9KTtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSB1dGlsczogQ3NzVXRpbHMpIHt9XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKTogdm9pZCB7XHJcbiAgICBpZiAodGhpcy50aGVtZSA9PT0gXCJkYXJrXCIpIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gZmFsc2U7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gdHJ1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IHRydWU7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgICBpZiAodGhpcy52YWx1ZSB8fCB0aGlzLnZhbHVlID09PSAwKSB7XHJcbiAgICAgIGlmICh0aGlzLnZhbHVlIDw9IDEwMCAmJiB0aGlzLnZhbHVlID49IDApIHtcclxuICAgICAgICB0aGlzLnR5cGUgPSBcImRldGVybWluYXRlXCI7XHJcbiAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgaWYodGhpcy52YWx1ZSA+IDEwMCkge1xyXG4gICAgICAgICAgdGhpcy50eXBlID0gXCJkZXRlcm1pbmF0ZVwiO1xyXG4gICAgICAgICAgdGhpcy52YWx1ZSA9IDEwMDtcclxuICAgICAgICB9IGVsc2UgaWYodGhpcy52YWx1ZSA8IDApe1xyXG4gICAgICAgICAgdGhpcy50eXBlID0gXCJkZXRlcm1pbmF0ZVwiO1xyXG4gICAgICAgICAgdGhpcy52YWx1ZSA9IDA7XHJcbiAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgIHRoaXMudmFsdWUgPSB1bmRlZmluZWQ7XHJcbiAgICAgICAgICB0aGlzLnR5cGUgPSBcImluZGV0ZXJtaW5hdGVcIjtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMudHlwZSA9IFwiaW5kZXRlcm1pbmF0ZVwiO1xyXG4gICAgfVxyXG4gICAgaWYgKHRoaXMubW9kZSA9PT0gXCJvdmVybGF5XCIpIHtcclxuICAgICAgdGhpcy5pc092ZXJsYXllZCA9IHRydWU7XHJcbiAgICAgIHRoaXMuaXNMYXJnZSA9IGZhbHNlO1xyXG4gICAgICB0aGlzLmlzU21hbGwgPSBmYWxzZTtcclxuICAgIH0gZWxzZSBpZiAodGhpcy5tb2RlID09PSBcInNtYWxsXCIpIHtcclxuICAgICAgdGhpcy5pc092ZXJsYXllZCA9IGZhbHNlO1xyXG4gICAgICB0aGlzLmlzTGFyZ2UgPSBmYWxzZTtcclxuICAgICAgdGhpcy5pc1NtYWxsID0gdHJ1ZTtcclxuICAgIH0gZWxzZSBpZiAodGhpcy5tb2RlID09PSBcImxhcmdlXCIpIHtcclxuICAgICAgdGhpcy5pc092ZXJsYXllZCA9IGZhbHNlO1xyXG4gICAgICB0aGlzLmlzTGFyZ2UgPSB0cnVlO1xyXG4gICAgICB0aGlzLmlzU21hbGwgPSBmYWxzZTtcclxuICAgIH1cclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBuZ09uSW5pdCgpOiB2b2lkIHtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgICBpZiAodGhpcy52YWx1ZSkge1xyXG4gICAgICB0aGlzLnR5cGUgPSBcImRldGVybWluYXRlXCI7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICAke3RoaXMudXRpbHMuZ2V0TWFyZ2lucyhpbnB1dHMubWFyZ2luKX1cclxuICAgIGA7XHJcbiAgfVxyXG59XHJcbiJdfQ==