/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-wizard/dxc-wizard.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Component, Input, HostBinding, Output, EventEmitter } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from 'rxjs';
import { CssUtils } from '../utils';
var DxcWizardComponent = /** @class */ (function () {
    function DxcWizardComponent(utils) {
        this.utils = utils;
        this.onStepClick = new EventEmitter();
        this.defaultInputs = new BehaviorSubject({
            mode: "horizontal",
            theme: "light",
            currentStep: 0,
            margin: null,
            steps: null
        });
    }
    /**
     * @return {?}
     */
    DxcWizardComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
    };
    /**
     * @param {?} changes
     * @return {?}
     */
    DxcWizardComponent.prototype.ngOnChanges = /**
     * @param {?} changes
     * @return {?}
     */
    function (changes) {
        this.innerCurrentStep = this.currentStep || 0;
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
     * @param {?} i
     * @return {?}
     */
    DxcWizardComponent.prototype.handleStepClick = /**
     * @param {?} i
     * @return {?}
     */
    function (i) {
        if (this.currentStep == null) {
            this.innerCurrentStep = i;
        }
        if (this.onStepClick) {
            this.onStepClick.emit(i);
        }
    };
    /**
     * @param {?} inputs
     * @return {?}
     */
    DxcWizardComponent.prototype.getDynamicStyle = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        return css(templateObject_1 || (templateObject_1 = tslib_1.__makeTemplateObject(["\n        ", "\n        display: inline-flex;\n        flex-direction: ", ";\n        justify-content: center;\n        ", ";\n    "], ["\n        ", "\n        display: inline-flex;\n        flex-direction: ", ";\n        justify-content: center;\n        ", ";\n    "])), this.utils.getMargins(inputs.margin), inputs.mode === "vertical" ? "column" : "row", inputs.mode === "vertical" ? "height: 500px" : "width: 100%");
    };
    DxcWizardComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-wizard',
                    template: "<dxc-step \r\n    *ngFor=\"let step of steps; let i = index\"\r\n    [label]=\"step.label\"\r\n    [description]=\"step.description\"\r\n    [iconSrc]=\"step.iconSrc\"\r\n    [disabled]=\"step.disabled\"\r\n    [valid]=\"step.valid\"\r\n    [position]=\"i\"\r\n    [isCurrent]=\"i === innerCurrentStep\"\r\n    [isFirst]=\"i === 0\"\r\n    [isLast]=\"i === this.steps.length-1\"\r\n    [mode]=\"mode ? mode : 'horizontal'\"\r\n    [theme]=\"theme ? theme : 'light'\"\r\n    [currentStep]=\"innerCurrentStep\"\r\n    (click)=\"!step.disabled ? handleStepClick(i) : ''\">\r\n</dxc-step>",
                    providers: [CssUtils],
                    styles: [""]
                }] }
    ];
    /** @nocollapse */
    DxcWizardComponent.ctorParameters = function () { return [
        { type: CssUtils }
    ]; };
    DxcWizardComponent.propDecorators = {
        mode: [{ type: Input }],
        theme: [{ type: Input }],
        currentStep: [{ type: Input }],
        margin: [{ type: Input }],
        steps: [{ type: Input }],
        onStepClick: [{ type: Output }],
        className: [{ type: HostBinding, args: ["class",] }]
    };
    return DxcWizardComponent;
}());
export { DxcWizardComponent };
if (false) {
    /** @type {?} */
    DxcWizardComponent.prototype.mode;
    /** @type {?} */
    DxcWizardComponent.prototype.theme;
    /** @type {?} */
    DxcWizardComponent.prototype.currentStep;
    /** @type {?} */
    DxcWizardComponent.prototype.margin;
    /** @type {?} */
    DxcWizardComponent.prototype.steps;
    /** @type {?} */
    DxcWizardComponent.prototype.onStepClick;
    /** @type {?} */
    DxcWizardComponent.prototype.innerCurrentStep;
    /** @type {?} */
    DxcWizardComponent.prototype.className;
    /** @type {?} */
    DxcWizardComponent.prototype.defaultInputs;
    /**
     * @type {?}
     * @private
     */
    DxcWizardComponent.prototype.utils;
}
var templateObject_1;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXdpemFyZC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXdpemFyZC9keGMtd2l6YXJkLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUNULEtBQUssRUFDTCxXQUFXLEVBQ1gsTUFBTSxFQUNOLFlBQVksRUFJYixNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQzlCLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUdwQztJQTJCRSw0QkFBb0IsS0FBZTtRQUFmLFVBQUssR0FBTCxLQUFLLENBQVU7UUFmeEIsZ0JBQVcsR0FBRyxJQUFJLFlBQVksRUFBTyxDQUFDO1FBTWpELGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsSUFBSSxFQUFFLFlBQVk7WUFDbEIsS0FBSyxFQUFFLE9BQU87WUFDZCxXQUFXLEVBQUUsQ0FBQztZQUNkLE1BQU0sRUFBRSxJQUFJO1lBQ1osS0FBSyxFQUFFLElBQUk7U0FDWixDQUFDLENBQUM7SUFHb0MsQ0FBQzs7OztJQUV4QyxxQ0FBUTs7O0lBQVI7UUFDRSxJQUFJLENBQUMsU0FBUyxHQUFHLEtBQUcsSUFBSSxDQUFDLGVBQWUsQ0FBQyxJQUFJLENBQUMsYUFBYSxDQUFDLFFBQVEsRUFBRSxDQUFHLENBQUM7SUFDNUUsQ0FBQzs7Ozs7SUFFTSx3Q0FBVzs7OztJQUFsQixVQUFtQixPQUFzQjtRQUN2QyxJQUFJLENBQUMsZ0JBQWdCLEdBQUcsSUFBSSxDQUFDLFdBQVcsSUFBSSxDQUFDLENBQUM7O1lBQ3hDLE1BQU0sR0FBRyxNQUFNLENBQUMsSUFBSSxDQUFDLE9BQU8sQ0FBQyxDQUFDLE1BQU07Ozs7O1FBQUMsVUFBQyxNQUFNLEVBQUUsSUFBSTtZQUN0RCxNQUFNLENBQUMsSUFBSSxDQUFDLEdBQUcsT0FBTyxDQUFDLElBQUksQ0FBQyxDQUFDLFlBQVksQ0FBQztZQUMxQyxPQUFPLE1BQU0sQ0FBQztRQUNoQixDQUFDLEdBQUUsRUFBRSxDQUFDO1FBQ04sSUFBSSxDQUFDLGFBQWEsQ0FBQyxJQUFJLHNCQUFNLElBQUksQ0FBQyxhQUFhLENBQUMsUUFBUSxFQUFFLEVBQUssTUFBTSxFQUFHLENBQUM7UUFDekUsSUFBSSxDQUFDLFNBQVMsR0FBRyxLQUFHLElBQUksQ0FBQyxlQUFlLENBQUMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxRQUFRLEVBQUUsQ0FBRyxDQUFDO0lBQzVFLENBQUM7Ozs7O0lBRU0sNENBQWU7Ozs7SUFBdEIsVUFBdUIsQ0FBQztRQUN0QixJQUFJLElBQUksQ0FBQyxXQUFXLElBQUksSUFBSSxFQUFFO1lBQUUsSUFBSSxDQUFDLGdCQUFnQixHQUFHLENBQUMsQ0FBQztTQUFFO1FBRTVELElBQUksSUFBSSxDQUFDLFdBQVcsRUFBRTtZQUFFLElBQUksQ0FBQyxXQUFXLENBQUMsSUFBSSxDQUFDLENBQUMsQ0FBQyxDQUFDO1NBQUU7SUFDckQsQ0FBQzs7Ozs7SUFFRCw0Q0FBZTs7OztJQUFmLFVBQWdCLE1BQU07UUFDcEIsT0FBTyxHQUFHLGdOQUFBLFlBQ0osRUFBb0MsMkRBRXBCLEVBQTZDLCtDQUU3RCxFQUE0RCxTQUNqRSxLQUxLLElBQUksQ0FBQyxLQUFLLENBQUMsVUFBVSxDQUFDLE1BQU0sQ0FBQyxNQUFNLENBQUMsRUFFcEIsTUFBTSxDQUFDLElBQUksS0FBSyxVQUFVLENBQUMsQ0FBQyxDQUFDLFFBQVEsQ0FBQyxDQUFDLENBQUMsS0FBSyxFQUU3RCxNQUFNLENBQUMsSUFBSSxLQUFLLFVBQVUsQ0FBQyxDQUFDLENBQUMsZUFBZSxDQUFDLENBQUMsQ0FBQyxhQUFhLEVBQ2hFO0lBQ0osQ0FBQzs7Z0JBekRGLFNBQVMsU0FBQztvQkFDVCxRQUFRLEVBQUUsWUFBWTtvQkFDdEIsb2xCQUEwQztvQkFFMUMsU0FBUyxFQUFFLENBQUMsUUFBUSxDQUFDOztpQkFDdEI7Ozs7Z0JBUlEsUUFBUTs7O3VCQVVkLEtBQUs7d0JBQ0wsS0FBSzs4QkFDTCxLQUFLO3lCQUNMLEtBQUs7d0JBQ0wsS0FBSzs4QkFDTCxNQUFNOzRCQUlOLFdBQVcsU0FBQyxPQUFPOztJQTJDdEIseUJBQUM7Q0FBQSxBQTNERCxJQTJEQztTQXJEWSxrQkFBa0I7OztJQUM3QixrQ0FBc0I7O0lBQ3RCLG1DQUF1Qjs7SUFDdkIseUNBQTZCOztJQUM3QixvQ0FBcUI7O0lBQ3JCLG1DQUEyQjs7SUFDM0IseUNBQWlEOztJQUVqRCw4Q0FBeUI7O0lBRXpCLHVDQUFnQzs7SUFFaEMsMkNBTUc7Ozs7O0lBR1MsbUNBQXVCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgSW5wdXQsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgT3V0cHV0LFxyXG4gIEV2ZW50RW1pdHRlcixcclxuICBTaW1wbGVDaGFuZ2VzLFxyXG4gIENvbnRlbnRDaGlsZHJlbixcclxuICBRdWVyeUxpc3RcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tICcuLi91dGlscyc7XHJcbmltcG9ydCB7IER4Y1N0ZXBDb21wb25lbnQgfSBmcm9tICcuL2R4Yy1zdGVwL2R4Yy1zdGVwLmNvbXBvbmVudCc7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy13aXphcmQnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9keGMtd2l6YXJkLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9keGMtd2l6YXJkLmNvbXBvbmVudC5jc3MnXSxcclxuICBwcm92aWRlcnM6IFtDc3NVdGlsc11cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y1dpemFyZENvbXBvbmVudCB7XHJcbiAgQElucHV0KCkgbW9kZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHRoZW1lOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgY3VycmVudFN0ZXA6IG51bWJlcjtcclxuICBASW5wdXQoKSBtYXJnaW46IGFueTtcclxuICBASW5wdXQoKSBzdGVwczogQXJyYXk8YW55PjtcclxuICBAT3V0cHV0KCkgIG9uU3RlcENsaWNrID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcblxyXG4gIGlubmVyQ3VycmVudFN0ZXA6IG51bWJlcjtcclxuXHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgY2xhc3NOYW1lO1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIG1vZGU6IFwiaG9yaXpvbnRhbFwiLFxyXG4gICAgdGhlbWU6IFwibGlnaHRcIixcclxuICAgIGN1cnJlbnRTdGVwOiAwLFxyXG4gICAgbWFyZ2luOiBudWxsLFxyXG4gICAgc3RlcHM6IG51bGxcclxuICB9KTtcclxuXHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzKSB7IH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIHRoaXMuaW5uZXJDdXJyZW50U3RlcCA9IHRoaXMuY3VycmVudFN0ZXAgfHwgMDtcclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBoYW5kbGVTdGVwQ2xpY2soaSkge1xyXG4gICAgaWYgKHRoaXMuY3VycmVudFN0ZXAgPT0gbnVsbCkgeyB0aGlzLmlubmVyQ3VycmVudFN0ZXAgPSBpOyB9XHJcbiAgICBcclxuICAgIGlmICh0aGlzLm9uU3RlcENsaWNrKSB7IHRoaXMub25TdGVwQ2xpY2suZW1pdChpKTsgfVxyXG4gIH1cclxuXHJcbiAgZ2V0RHluYW1pY1N0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgICAke3RoaXMudXRpbHMuZ2V0TWFyZ2lucyhpbnB1dHMubWFyZ2luKX1cclxuICAgICAgICBkaXNwbGF5OiBpbmxpbmUtZmxleDtcclxuICAgICAgICBmbGV4LWRpcmVjdGlvbjogJHtpbnB1dHMubW9kZSA9PT0gXCJ2ZXJ0aWNhbFwiID8gXCJjb2x1bW5cIiA6IFwicm93XCJ9O1xyXG4gICAgICAgIGp1c3RpZnktY29udGVudDogY2VudGVyO1xyXG4gICAgICAgICR7aW5wdXRzLm1vZGUgPT09IFwidmVydGljYWxcIiA/IFwiaGVpZ2h0OiA1MDBweFwiIDogXCJ3aWR0aDogMTAwJVwifTtcclxuICAgIGA7XHJcbiAgfVxyXG5cclxufVxyXG4iXX0=