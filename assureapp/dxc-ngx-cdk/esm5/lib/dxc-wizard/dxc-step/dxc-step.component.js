/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-wizard/dxc-step/dxc-step.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Component, Input, HostBinding } from "@angular/core";
import { css } from "emotion";
import { CssUtils } from '../../utils';
import { BehaviorSubject } from 'rxjs';
var DxcStepComponent = /** @class */ (function () {
    function DxcStepComponent(utils) {
        this.utils = utils;
        this.validIcon = "../../../assets/valid_icon.svg";
        this.invalidIcon = "../../../assets/invalid_icon.svg";
        this.defaultInputs = new BehaviorSubject({
            label: null,
            description: null,
            iconSrc: null,
            disabled: false,
            valid: null,
            mode: "horizontal",
            theme: "light",
            currentStep: 0
        });
    }
    /**
     * @return {?}
     */
    DxcStepComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
    };
    /**
     * @param {?} changes
     * @return {?}
     */
    DxcStepComponent.prototype.ngOnChanges = /**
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
        this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
    };
    /**
     * @return {?}
     */
    DxcStepComponent.prototype.ngDoCheck = /**
     * @return {?}
     */
    function () {
        this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
    };
    /**
     * @param {?} inputs
     * @return {?}
     */
    DxcStepComponent.prototype.getDynamicStyle = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        return css(templateObject_1 || (templateObject_1 = tslib_1.__makeTemplateObject(["\n      display: inline-flex;\n      ", "\n      flex-grow: ", ";\n      flex-direction: ", ";\n      ", "\n\n      .step {\n        border: none;\n        background: inherit;\n        display: flex;\n        justify-content: flex-start;\n        align-items: center;\n        margin: ", ";\n\n        padding: 0px;\n        ", "\n\n        &:focus {\n          outline: none;\n        }\n\n        &:hover {\n          ", "\n        }\n      }\n\n      .stepHeader {\n        position: relative;\n        display: inline-flex;\n        padding-bottom: 3px;\n      }\n\n      .iconContainer {\n        width: ", ";\n        height: ", ";\n\n        ", "\n\n        ", "\n\n        ", "\n\n        border-radius: 45px;\n        display: flex;\n        justify-content: center;\n        align-items: center;\n      }\n\n      .icon {\n        width: 19px;\n        height: 19px;\n      }\n\n      .number {\n        font: Normal 16px/22px Open Sans;\n        letter-spacing: 0.77px;\n        color: ", ";\n        opacity: 1;\n        margin: 0;\n      }\n\n      .validityIcon {\n        width: 18px;\n        height: 18px;\n        position: absolute;\n        bottom: 0px;\n        right: 0px;\n      }\n\n      .infoContainer {\n        margin-left: 10px;\n        color: ", ";\n      }\n\n      .label {\n        text-align: left;\n        font: Normal 16px/22px Open Sans;\n        letter-spacing: 0.77px;\n        color: inherit;\n        margin: 0;\n      }\n\n      .description {\n        text-align: left;\n        font: Normal 12px/17px Open Sans;\n        letter-spacing: 0.58px;\n        color: inherit;\n        margin: 0;\n      }\n\n      .stepSeparator {\n        width: ", ";\n        height: ", ";\n        ", "\n        border: 1px solid #D9D9D9;\n        opacity: 1;\n        flex-grow: 1;\n      }\n    "], ["\n      display: inline-flex;\n      ", "\n      flex-grow: ", ";\n      flex-direction: ", ";\n      ", "\n\n      .step {\n        border: none;\n        background: inherit;\n        display: flex;\n        justify-content: flex-start;\n        align-items: center;\n        margin: ",
            ";\n\n        padding: 0px;\n        ", "\n\n        &:focus {\n          outline: none;\n        }\n\n        &:hover {\n          ", "\n        }\n      }\n\n      .stepHeader {\n        position: relative;\n        display: inline-flex;\n        padding-bottom: 3px;\n      }\n\n      .iconContainer {\n        width: ", ";\n        height: ", ";\n\n        ",
            "\n\n        ",
            "\n\n        ",
            "\n\n        border-radius: 45px;\n        display: flex;\n        justify-content: center;\n        align-items: center;\n      }\n\n      .icon {\n        width: 19px;\n        height: 19px;\n      }\n\n      .number {\n        font: Normal 16px/22px Open Sans;\n        letter-spacing: 0.77px;\n        color: ",
            ";\n        opacity: 1;\n        margin: 0;\n      }\n\n      .validityIcon {\n        width: 18px;\n        height: 18px;\n        position: absolute;\n        bottom: 0px;\n        right: 0px;\n      }\n\n      .infoContainer {\n        margin-left: 10px;\n        color: ",
            ";\n      }\n\n      .label {\n        text-align: left;\n        font: Normal 16px/22px Open Sans;\n        letter-spacing: 0.77px;\n        color: inherit;\n        margin: 0;\n      }\n\n      .description {\n        text-align: left;\n        font: Normal 12px/17px Open Sans;\n        letter-spacing: 0.58px;\n        color: inherit;\n        margin: 0;\n      }\n\n      .stepSeparator {\n        width: ", ";\n        height: ", ";\n        ", "\n        border: 1px solid #D9D9D9;\n        opacity: 1;\n        flex-grow: 1;\n      }\n    "])), inputs.mode === "vertical" ? "" : "align-items: center;", inputs.isLast ? "0" : "1", inputs.mode === "vertical" ? "column" : "row", inputs.mode === "vertical" ? "width: 100%;" : "", inputs.isFirst ?
            inputs.mode === "vertical" ? "0 0 25px 0" : "0 25px 0 0"
            : inputs.isLast ?
                inputs.mode === "vertical" ? "25px 0 0 0" : "0 0 0 25px"
                : inputs.mode === "vertical" ? "25px 0" : "0 25px", inputs.disabled ? "cursor: not-allowed;" : "", inputs.disabled ? "" : "cursor: pointer;", !inputs.isCurrent && !inputs.disabled ? "32px" : "36px", !inputs.isCurrent && !inputs.disabled ? "32px" : "36px", !inputs.isCurrent && !inputs.disabled ?
            "border: 2px solid " + (inputs.theme === "light" ? "#000000" : "#FFFFFF") + ";" :
            "", inputs.disabled ?
            "background: #D9D9D9 0% 0% no-repeat padding-box;" : "", inputs.isCurrent ?
            "background: #FFED00 0% 0% no-repeat padding-box;" : "", !inputs.isCurrent && !inputs.disabled ?
            inputs.theme === "light" ? "#000000" : "#FFFFFF"
            : inputs.isCurrent ? "#000000" : "#666666", inputs.theme === "light" ?
            inputs.position <= inputs.currentStep ? "#000000" : "#666666" :
            inputs.position <= inputs.currentStep ? "#FFFFFF" : "#D9D9D9", inputs.mode === "horizontal" ? "" : "0", inputs.mode === "horizontal" ? "0" : "", inputs.mode === "vertical" ? "margin: 0 18px;" : "");
    };
    DxcStepComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-step',
                    template: "<button class=\"step\" [disabled]=\"disabled\">\r\n    <div class=\"stepHeader\">\r\n        <div class=\"iconContainer\">\r\n            <img class=\"icon\" *ngIf=\"iconSrc; else numberBlock\" [src]=\"iconSrc\" />\r\n            <ng-template #numberBlock>\r\n                <p class=\"number\">{{position+1}}</p>\r\n            </ng-template>\r\n        </div>\r\n        <img class=\"validityIcon\" \r\n            *ngIf=\"valid !== undefined && valid\"\r\n            [src]=\"validIcon\"/>\r\n        <img class=\"validityIcon\" \r\n            *ngIf=\"valid !== undefined && !valid\"\r\n            [src]=\"invalidIcon\"/>  \r\n    </div>\r\n    <div class=\"infoContainer\" *ngIf=\"label || description\">\r\n        <p class=\"label\" *ngIf=\"label\"> {{label}}</p>\r\n        <p class=\"description\" *ngIf=\"description\">{{description}}</p>\r\n    </div>\r\n</button>\r\n<div class=\"stepSeparator\" *ngIf=\"!isLast\"></div>"
                }] }
    ];
    /** @nocollapse */
    DxcStepComponent.ctorParameters = function () { return [
        { type: CssUtils }
    ]; };
    DxcStepComponent.propDecorators = {
        label: [{ type: Input }],
        description: [{ type: Input }],
        iconSrc: [{ type: Input }],
        disabled: [{ type: Input }],
        valid: [{ type: Input }],
        position: [{ type: Input }],
        isCurrent: [{ type: Input }],
        isFirst: [{ type: Input }],
        isLast: [{ type: Input }],
        mode: [{ type: Input }],
        theme: [{ type: Input }],
        currentStep: [{ type: Input }],
        className: [{ type: HostBinding, args: ["class",] }]
    };
    return DxcStepComponent;
}());
export { DxcStepComponent };
if (false) {
    /** @type {?} */
    DxcStepComponent.prototype.label;
    /** @type {?} */
    DxcStepComponent.prototype.description;
    /** @type {?} */
    DxcStepComponent.prototype.iconSrc;
    /** @type {?} */
    DxcStepComponent.prototype.disabled;
    /** @type {?} */
    DxcStepComponent.prototype.valid;
    /** @type {?} */
    DxcStepComponent.prototype.position;
    /** @type {?} */
    DxcStepComponent.prototype.isCurrent;
    /** @type {?} */
    DxcStepComponent.prototype.isFirst;
    /** @type {?} */
    DxcStepComponent.prototype.isLast;
    /** @type {?} */
    DxcStepComponent.prototype.mode;
    /** @type {?} */
    DxcStepComponent.prototype.theme;
    /** @type {?} */
    DxcStepComponent.prototype.currentStep;
    /** @type {?} */
    DxcStepComponent.prototype.validIcon;
    /** @type {?} */
    DxcStepComponent.prototype.invalidIcon;
    /** @type {?} */
    DxcStepComponent.prototype.className;
    /** @type {?} */
    DxcStepComponent.prototype.defaultInputs;
    /**
     * @type {?}
     * @private
     */
    DxcStepComponent.prototype.utils;
}
var templateObject_1;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXN0ZXAuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vQGRpYWFzL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy13aXphcmQvZHhjLXN0ZXAvZHhjLXN0ZXAuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBQ1QsS0FBSyxFQUdMLFdBQVcsRUFLWixNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQzlCLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxhQUFhLENBQUM7QUFDdkMsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUV2QztJQW9DRSwwQkFBb0IsS0FBZTtRQUFmLFVBQUssR0FBTCxLQUFLLENBQVU7UUFoQm5DLGNBQVMsR0FBRyxnQ0FBZ0MsQ0FBQztRQUM3QyxnQkFBVyxHQUFHLGtDQUFrQyxDQUFDO1FBSWpELGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsS0FBSyxFQUFFLElBQUk7WUFDWCxXQUFXLEVBQUUsSUFBSTtZQUNqQixPQUFPLEVBQUUsSUFBSTtZQUNiLFFBQVEsRUFBRSxLQUFLO1lBQ2YsS0FBSyxFQUFFLElBQUk7WUFDWCxJQUFJLEVBQUUsWUFBWTtZQUNsQixLQUFLLEVBQUUsT0FBTztZQUNkLFdBQVcsRUFBRSxDQUFDO1NBQ2YsQ0FBQyxDQUFDO0lBRW9DLENBQUM7Ozs7SUFFeEMsbUNBQVE7OztJQUFSO1FBQ0UsSUFBSSxDQUFDLFNBQVMsR0FBRyxLQUFHLElBQUksQ0FBQyxlQUFlLENBQUMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxRQUFRLEVBQUUsQ0FBRyxDQUFDO0lBQzVFLENBQUM7Ozs7O0lBRU0sc0NBQVc7Ozs7SUFBbEIsVUFBbUIsT0FBc0I7O1lBQ2pDLE1BQU0sR0FBRyxNQUFNLENBQUMsSUFBSSxDQUFDLE9BQU8sQ0FBQyxDQUFDLE1BQU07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LEtBQUs7MEJBQ0wsS0FBSzt5QkFDTCxLQUFLO3VCQUVMLEtBQUs7d0JBQ0wsS0FBSzs4QkFDTCxLQUFLOzRCQUtMLFdBQVcsU0FBQyxPQUFPOztJQW1KdEIsdUJBQUM7Q0FBQSxBQTFLRCxJQTBLQztTQXRLWSxnQkFBZ0I7OztJQUMzQixpQ0FBdUI7O0lBQ3ZCLHVDQUE2Qjs7SUFDN0IsbUNBQXlCOztJQUN6QixvQ0FBMkI7O0lBQzNCLGlDQUF3Qjs7SUFFeEIsb0NBQTBCOztJQUMxQixxQ0FBNEI7O0lBQzVCLG1DQUEwQjs7SUFDMUIsa0NBQXlCOztJQUV6QixnQ0FBc0I7O0lBQ3RCLGlDQUF1Qjs7SUFDdkIsdUNBQTZCOztJQUU3QixxQ0FBNkM7O0lBQzdDLHVDQUFpRDs7SUFFakQscUNBQWdDOztJQUVoQyx5Q0FTRzs7Ozs7SUFFUyxpQ0FBdUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBJbnB1dCxcclxuICBPbkNoYW5nZXMsXHJcbiAgVmlld0NoaWxkLFxyXG4gIEhvc3RCaW5kaW5nLFxyXG4gIFNpbXBsZUNoYW5nZXMsXHJcbiAgT3V0cHV0LFxyXG4gIEV2ZW50RW1pdHRlcixcclxuICBDaGFuZ2VEZXRlY3RvclJlZlxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IENzc1V0aWxzIH0gZnJvbSAnLi4vLi4vdXRpbHMnO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tICdyeGpzJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLXN0ZXAnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9keGMtc3RlcC5jb21wb25lbnQuaHRtbCdcclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y1N0ZXBDb21wb25lbnQge1xyXG4gIEBJbnB1dCgpIGxhYmVsOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgZGVzY3JpcHRpb246IHN0cmluZztcclxuICBASW5wdXQoKSBpY29uU3JjOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgZGlzYWJsZWQ6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgdmFsaWQ6IGJvb2xlYW47XHJcblxyXG4gIEBJbnB1dCgpIHBvc2l0aW9uOiBudW1iZXI7XHJcbiAgQElucHV0KCkgaXNDdXJyZW50OiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIGlzRmlyc3Q6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgaXNMYXN0OiBib29sZWFuO1xyXG5cclxuICBASW5wdXQoKSBtb2RlOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgdGhlbWU6IHN0cmluZztcclxuICBASW5wdXQoKSBjdXJyZW50U3RlcDogbnVtYmVyO1xyXG5cclxuICB2YWxpZEljb24gPSBcIi4uLy4uLy4uL2Fzc2V0cy92YWxpZF9pY29uLnN2Z1wiO1xyXG4gIGludmFsaWRJY29uID0gXCIuLi8uLi8uLi9hc3NldHMvaW52YWxpZF9pY29uLnN2Z1wiO1xyXG5cclxuICBASG9zdEJpbmRpbmcoXCJjbGFzc1wiKSBjbGFzc05hbWU7XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgbGFiZWw6IG51bGwsXHJcbiAgICBkZXNjcmlwdGlvbjogbnVsbCxcclxuICAgIGljb25TcmM6IG51bGwsXHJcbiAgICBkaXNhYmxlZDogZmFsc2UsXHJcbiAgICB2YWxpZDogbnVsbCxcclxuICAgIG1vZGU6IFwiaG9yaXpvbnRhbFwiLFxyXG4gICAgdGhlbWU6IFwibGlnaHRcIixcclxuICAgIGN1cnJlbnRTdGVwOiAwXHJcbiAgfSk7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzKSB7IH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBuZ0RvQ2hlY2soKSB7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gIH1cclxuXHJcbiAgZ2V0RHluYW1pY1N0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICAgICR7aW5wdXRzLm1vZGUgPT09IFwidmVydGljYWxcIiA/IFwiXCIgOiBcImFsaWduLWl0ZW1zOiBjZW50ZXI7XCJ9XHJcbiAgICAgIGZsZXgtZ3JvdzogJHtpbnB1dHMuaXNMYXN0ID8gXCIwXCIgOiBcIjFcIn07XHJcbiAgICAgIGZsZXgtZGlyZWN0aW9uOiAke2lucHV0cy5tb2RlID09PSBcInZlcnRpY2FsXCIgPyBcImNvbHVtblwiIDogXCJyb3dcIn07XHJcbiAgICAgICR7aW5wdXRzLm1vZGUgPT09IFwidmVydGljYWxcIiA/IFwid2lkdGg6IDEwMCU7XCIgOiBcIlwifVxyXG5cclxuICAgICAgLnN0ZXAge1xyXG4gICAgICAgIGJvcmRlcjogbm9uZTtcclxuICAgICAgICBiYWNrZ3JvdW5kOiBpbmhlcml0O1xyXG4gICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAganVzdGlmeS1jb250ZW50OiBmbGV4LXN0YXJ0O1xyXG4gICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgICAgbWFyZ2luOiAkeyBpbnB1dHMuaXNGaXJzdCA/XHJcbiAgICAgICAgICBpbnB1dHMubW9kZSA9PT0gXCJ2ZXJ0aWNhbFwiID8gXCIwIDAgMjVweCAwXCIgOiBcIjAgMjVweCAwIDBcIlxyXG4gICAgICAgICAgOiBpbnB1dHMuaXNMYXN0ID8gXHJcbiAgICAgICAgICBpbnB1dHMubW9kZSA9PT0gXCJ2ZXJ0aWNhbFwiID8gXCIyNXB4IDAgMCAwXCIgOiBcIjAgMCAwIDI1cHhcIlxyXG4gICAgICAgICAgOiBpbnB1dHMubW9kZSA9PT0gXCJ2ZXJ0aWNhbFwiID8gXCIyNXB4IDBcIiA6IFwiMCAyNXB4XCJcclxuICAgICAgICB9O1xyXG5cclxuICAgICAgICBwYWRkaW5nOiAwcHg7XHJcbiAgICAgICAgJHtpbnB1dHMuZGlzYWJsZWQgPyBcImN1cnNvcjogbm90LWFsbG93ZWQ7XCIgOiBcIlwifVxyXG5cclxuICAgICAgICAmOmZvY3VzIHtcclxuICAgICAgICAgIG91dGxpbmU6IG5vbmU7XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICAmOmhvdmVyIHtcclxuICAgICAgICAgICR7aW5wdXRzLmRpc2FibGVkID8gXCJcIiA6IFwiY3Vyc29yOiBwb2ludGVyO1wifVxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG5cclxuICAgICAgLnN0ZXBIZWFkZXIge1xyXG4gICAgICAgIHBvc2l0aW9uOiByZWxhdGl2ZTtcclxuICAgICAgICBkaXNwbGF5OiBpbmxpbmUtZmxleDtcclxuICAgICAgICBwYWRkaW5nLWJvdHRvbTogM3B4O1xyXG4gICAgICB9XHJcblxyXG4gICAgICAuaWNvbkNvbnRhaW5lciB7XHJcbiAgICAgICAgd2lkdGg6ICR7IWlucHV0cy5pc0N1cnJlbnQgJiYgIWlucHV0cy5kaXNhYmxlZCA/IFwiMzJweFwiIDogXCIzNnB4XCJ9O1xyXG4gICAgICAgIGhlaWdodDogJHshaW5wdXRzLmlzQ3VycmVudCAmJiAhaW5wdXRzLmRpc2FibGVkID8gXCIzMnB4XCIgOiBcIjM2cHhcIn07XHJcblxyXG4gICAgICAgICR7IWlucHV0cy5pc0N1cnJlbnQgJiYgIWlucHV0cy5kaXNhYmxlZCA/XHJcbiAgICAgICAgICBgYm9yZGVyOiAycHggc29saWQgJHtpbnB1dHMudGhlbWUgPT09IFwibGlnaHRcIiA/IFwiIzAwMDAwMFwiIDogXCIjRkZGRkZGXCJ9O2AgOlxyXG4gICAgICAgICAgXCJcIn1cclxuXHJcbiAgICAgICAgJHtpbnB1dHMuZGlzYWJsZWQgP1xyXG4gICAgICAgICAgXCJiYWNrZ3JvdW5kOiAjRDlEOUQ5IDAlIDAlIG5vLXJlcGVhdCBwYWRkaW5nLWJveDtcIiA6IFwiXCJ9XHJcblxyXG4gICAgICAgICR7aW5wdXRzLmlzQ3VycmVudCA/IFxyXG4gICAgICAgICAgXCJiYWNrZ3JvdW5kOiAjRkZFRDAwIDAlIDAlIG5vLXJlcGVhdCBwYWRkaW5nLWJveDtcIiA6IFwiXCJ9XHJcblxyXG4gICAgICAgIGJvcmRlci1yYWRpdXM6IDQ1cHg7XHJcbiAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICBqdXN0aWZ5LWNvbnRlbnQ6IGNlbnRlcjtcclxuICAgICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG4gICAgICB9XHJcblxyXG4gICAgICAuaWNvbiB7XHJcbiAgICAgICAgd2lkdGg6IDE5cHg7XHJcbiAgICAgICAgaGVpZ2h0OiAxOXB4O1xyXG4gICAgICB9XHJcblxyXG4gICAgICAubnVtYmVyIHtcclxuICAgICAgICBmb250OiBOb3JtYWwgMTZweC8yMnB4IE9wZW4gU2FucztcclxuICAgICAgICBsZXR0ZXItc3BhY2luZzogMC43N3B4O1xyXG4gICAgICAgIGNvbG9yOiAkeyFpbnB1dHMuaXNDdXJyZW50ICYmICFpbnB1dHMuZGlzYWJsZWQgP1xyXG4gICAgICAgICAgaW5wdXRzLnRoZW1lID09PSBcImxpZ2h0XCIgPyBcIiMwMDAwMDBcIiA6IFwiI0ZGRkZGRlwiXHJcbiAgICAgICAgICA6IGlucHV0cy5pc0N1cnJlbnQgPyBcIiMwMDAwMDBcIiA6IFwiIzY2NjY2NlwifTtcclxuICAgICAgICBvcGFjaXR5OiAxO1xyXG4gICAgICAgIG1hcmdpbjogMDtcclxuICAgICAgfVxyXG5cclxuICAgICAgLnZhbGlkaXR5SWNvbiB7XHJcbiAgICAgICAgd2lkdGg6IDE4cHg7XHJcbiAgICAgICAgaGVpZ2h0OiAxOHB4O1xyXG4gICAgICAgIHBvc2l0aW9uOiBhYnNvbHV0ZTtcclxuICAgICAgICBib3R0b206IDBweDtcclxuICAgICAgICByaWdodDogMHB4O1xyXG4gICAgICB9XHJcblxyXG4gICAgICAuaW5mb0NvbnRhaW5lciB7XHJcbiAgICAgICAgbWFyZ2luLWxlZnQ6IDEwcHg7XHJcbiAgICAgICAgY29sb3I6ICR7aW5wdXRzLnRoZW1lID09PSBcImxpZ2h0XCIgP1xyXG4gICAgICAgICAgaW5wdXRzLnBvc2l0aW9uIDw9IGlucHV0cy5jdXJyZW50U3RlcCA/IFwiIzAwMDAwMFwiIDogXCIjNjY2NjY2XCIgOlxyXG4gICAgICAgICAgaW5wdXRzLnBvc2l0aW9uIDw9IGlucHV0cy5jdXJyZW50U3RlcCA/IFwiI0ZGRkZGRlwiIDogXCIjRDlEOUQ5XCJ9O1xyXG4gICAgICB9XHJcblxyXG4gICAgICAubGFiZWwge1xyXG4gICAgICAgIHRleHQtYWxpZ246IGxlZnQ7XHJcbiAgICAgICAgZm9udDogTm9ybWFsIDE2cHgvMjJweCBPcGVuIFNhbnM7XHJcbiAgICAgICAgbGV0dGVyLXNwYWNpbmc6IDAuNzdweDtcclxuICAgICAgICBjb2xvcjogaW5oZXJpdDtcclxuICAgICAgICBtYXJnaW46IDA7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIC5kZXNjcmlwdGlvbiB7XHJcbiAgICAgICAgdGV4dC1hbGlnbjogbGVmdDtcclxuICAgICAgICBmb250OiBOb3JtYWwgMTJweC8xN3B4IE9wZW4gU2FucztcclxuICAgICAgICBsZXR0ZXItc3BhY2luZzogMC41OHB4O1xyXG4gICAgICAgIGNvbG9yOiBpbmhlcml0O1xyXG4gICAgICAgIG1hcmdpbjogMDtcclxuICAgICAgfVxyXG5cclxuICAgICAgLnN0ZXBTZXBhcmF0b3Ige1xyXG4gICAgICAgIHdpZHRoOiAke2lucHV0cy5tb2RlID09PSBcImhvcml6b250YWxcIiA/IFwiXCIgOiBcIjBcIn07XHJcbiAgICAgICAgaGVpZ2h0OiAke2lucHV0cy5tb2RlID09PSBcImhvcml6b250YWxcIiA/IFwiMFwiIDogXCJcIn07XHJcbiAgICAgICAgJHtpbnB1dHMubW9kZSA9PT0gXCJ2ZXJ0aWNhbFwiID8gXCJtYXJnaW46IDAgMThweDtcIiA6IFwiXCJ9XHJcbiAgICAgICAgYm9yZGVyOiAxcHggc29saWQgI0Q5RDlEOTtcclxuICAgICAgICBvcGFjaXR5OiAxO1xyXG4gICAgICAgIGZsZXgtZ3JvdzogMTtcclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcbn1cclxuIl19