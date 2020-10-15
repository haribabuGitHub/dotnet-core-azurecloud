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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXN0ZXAuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXdpemFyZC9keGMtc3RlcC9keGMtc3RlcC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7O0FBQUEsT0FBTyxFQUNMLFNBQVMsRUFDVCxLQUFLLEVBR0wsV0FBVyxFQUtaLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLGFBQWEsQ0FBQztBQUN2QyxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBRXZDO0lBb0NFLDBCQUFvQixLQUFlO1FBQWYsVUFBSyxHQUFMLEtBQUssQ0FBVTtRQWhCbkMsY0FBUyxHQUFHLGdDQUFnQyxDQUFDO1FBQzdDLGdCQUFXLEdBQUcsa0NBQWtDLENBQUM7UUFJakQsa0JBQWEsR0FBRyxJQUFJLGVBQWUsQ0FBTTtZQUN2QyxLQUFLLEVBQUUsSUFBSTtZQUNYLFdBQVcsRUFBRSxJQUFJO1lBQ2pCLE9BQU8sRUFBRSxJQUFJO1lBQ2IsUUFBUSxFQUFFLEtBQUs7WUFDZixLQUFLLEVBQUUsSUFBSTtZQUNYLElBQUksRUFBRSxZQUFZO1lBQ2xCLEtBQUssRUFBRSxPQUFPO1lBQ2QsV0FBVyxFQUFFLENBQUM7U0FDZixDQUFDLENBQUM7SUFFb0MsQ0FBQzs7OztJQUV4QyxtQ0FBUTs7O0lBQVI7UUFDRSxJQUFJLENBQUMsU0FBUyxHQUFHLEtBQUcsSUFBSSxDQUFDLGVBQWUsQ0FBQyxJQUFJLENBQUMsYUFBYSxDQUFDLFFBQVEsRUFBRSxDQUFHLENBQUM7SUFDNUUsQ0FBQzs7Ozs7SUFFTSxzQ0FBVzs7OztJQUFsQixVQUFtQixPQUFzQjs7WUFDakMsTUFBTSxHQUFHLE1BQU0sQ0FBQyxJQUFJLENBQUMsT0FBTyxDQUFDLENBQUMsTUFBTTs7Ozs7UUFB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QkFDTCxLQUFLO3lCQUNMLEtBQUs7dUJBRUwsS0FBSzt3QkFDTCxLQUFLOzhCQUNMLEtBQUs7NEJBS0wsV0FBVyxTQUFDLE9BQU87O0lBbUp0Qix1QkFBQztDQUFBLEFBMUtELElBMEtDO1NBdEtZLGdCQUFnQjs7O0lBQzNCLGlDQUF1Qjs7SUFDdkIsdUNBQTZCOztJQUM3QixtQ0FBeUI7O0lBQ3pCLG9DQUEyQjs7SUFDM0IsaUNBQXdCOztJQUV4QixvQ0FBMEI7O0lBQzFCLHFDQUE0Qjs7SUFDNUIsbUNBQTBCOztJQUMxQixrQ0FBeUI7O0lBRXpCLGdDQUFzQjs7SUFDdEIsaUNBQXVCOztJQUN2Qix1Q0FBNkI7O0lBRTdCLHFDQUE2Qzs7SUFDN0MsdUNBQWlEOztJQUVqRCxxQ0FBZ0M7O0lBRWhDLHlDQVNHOzs7OztJQUVTLGlDQUF1QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIElucHV0LFxyXG4gIE9uQ2hhbmdlcyxcclxuICBWaWV3Q2hpbGQsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgU2ltcGxlQ2hhbmdlcyxcclxuICBPdXRwdXQsXHJcbiAgRXZlbnRFbWl0dGVyLFxyXG4gIENoYW5nZURldGVjdG9yUmVmXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tICcuLi8uLi91dGlscyc7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gJ3J4anMnO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtc3RlcCcsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL2R4Yy1zdGVwLmNvbXBvbmVudC5odG1sJ1xyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjU3RlcENvbXBvbmVudCB7XHJcbiAgQElucHV0KCkgbGFiZWw6IHN0cmluZztcclxuICBASW5wdXQoKSBkZXNjcmlwdGlvbjogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGljb25TcmM6IHN0cmluZztcclxuICBASW5wdXQoKSBkaXNhYmxlZDogYm9vbGVhbjtcclxuICBASW5wdXQoKSB2YWxpZDogYm9vbGVhbjtcclxuXHJcbiAgQElucHV0KCkgcG9zaXRpb246IG51bWJlcjtcclxuICBASW5wdXQoKSBpc0N1cnJlbnQ6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgaXNGaXJzdDogYm9vbGVhbjtcclxuICBASW5wdXQoKSBpc0xhc3Q6IGJvb2xlYW47XHJcblxyXG4gIEBJbnB1dCgpIG1vZGU6IHN0cmluZztcclxuICBASW5wdXQoKSB0aGVtZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGN1cnJlbnRTdGVwOiBudW1iZXI7XHJcblxyXG4gIHZhbGlkSWNvbiA9IFwiLi4vLi4vLi4vYXNzZXRzL3ZhbGlkX2ljb24uc3ZnXCI7XHJcbiAgaW52YWxpZEljb24gPSBcIi4uLy4uLy4uL2Fzc2V0cy9pbnZhbGlkX2ljb24uc3ZnXCI7XHJcblxyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICBsYWJlbDogbnVsbCxcclxuICAgIGRlc2NyaXB0aW9uOiBudWxsLFxyXG4gICAgaWNvblNyYzogbnVsbCxcclxuICAgIGRpc2FibGVkOiBmYWxzZSxcclxuICAgIHZhbGlkOiBudWxsLFxyXG4gICAgbW9kZTogXCJob3Jpem9udGFsXCIsXHJcbiAgICB0aGVtZTogXCJsaWdodFwiLFxyXG4gICAgY3VycmVudFN0ZXA6IDBcclxuICB9KTtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSB1dGlsczogQ3NzVXRpbHMpIHsgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nRG9DaGVjaygpIHtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBkaXNwbGF5OiBpbmxpbmUtZmxleDtcclxuICAgICAgJHtpbnB1dHMubW9kZSA9PT0gXCJ2ZXJ0aWNhbFwiID8gXCJcIiA6IFwiYWxpZ24taXRlbXM6IGNlbnRlcjtcIn1cclxuICAgICAgZmxleC1ncm93OiAke2lucHV0cy5pc0xhc3QgPyBcIjBcIiA6IFwiMVwifTtcclxuICAgICAgZmxleC1kaXJlY3Rpb246ICR7aW5wdXRzLm1vZGUgPT09IFwidmVydGljYWxcIiA/IFwiY29sdW1uXCIgOiBcInJvd1wifTtcclxuICAgICAgJHtpbnB1dHMubW9kZSA9PT0gXCJ2ZXJ0aWNhbFwiID8gXCJ3aWR0aDogMTAwJTtcIiA6IFwiXCJ9XHJcblxyXG4gICAgICAuc3RlcCB7XHJcbiAgICAgICAgYm9yZGVyOiBub25lO1xyXG4gICAgICAgIGJhY2tncm91bmQ6IGluaGVyaXQ7XHJcbiAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICBqdXN0aWZ5LWNvbnRlbnQ6IGZsZXgtc3RhcnQ7XHJcbiAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgICBtYXJnaW46ICR7IGlucHV0cy5pc0ZpcnN0ID9cclxuICAgICAgICAgIGlucHV0cy5tb2RlID09PSBcInZlcnRpY2FsXCIgPyBcIjAgMCAyNXB4IDBcIiA6IFwiMCAyNXB4IDAgMFwiXHJcbiAgICAgICAgICA6IGlucHV0cy5pc0xhc3QgPyBcclxuICAgICAgICAgIGlucHV0cy5tb2RlID09PSBcInZlcnRpY2FsXCIgPyBcIjI1cHggMCAwIDBcIiA6IFwiMCAwIDAgMjVweFwiXHJcbiAgICAgICAgICA6IGlucHV0cy5tb2RlID09PSBcInZlcnRpY2FsXCIgPyBcIjI1cHggMFwiIDogXCIwIDI1cHhcIlxyXG4gICAgICAgIH07XHJcblxyXG4gICAgICAgIHBhZGRpbmc6IDBweDtcclxuICAgICAgICAke2lucHV0cy5kaXNhYmxlZCA/IFwiY3Vyc29yOiBub3QtYWxsb3dlZDtcIiA6IFwiXCJ9XHJcblxyXG4gICAgICAgICY6Zm9jdXMge1xyXG4gICAgICAgICAgb3V0bGluZTogbm9uZTtcclxuICAgICAgICB9XHJcblxyXG4gICAgICAgICY6aG92ZXIge1xyXG4gICAgICAgICAgJHtpbnB1dHMuZGlzYWJsZWQgPyBcIlwiIDogXCJjdXJzb3I6IHBvaW50ZXI7XCJ9XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcblxyXG4gICAgICAuc3RlcEhlYWRlciB7XHJcbiAgICAgICAgcG9zaXRpb246IHJlbGF0aXZlO1xyXG4gICAgICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG4gICAgICAgIHBhZGRpbmctYm90dG9tOiAzcHg7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIC5pY29uQ29udGFpbmVyIHtcclxuICAgICAgICB3aWR0aDogJHshaW5wdXRzLmlzQ3VycmVudCAmJiAhaW5wdXRzLmRpc2FibGVkID8gXCIzMnB4XCIgOiBcIjM2cHhcIn07XHJcbiAgICAgICAgaGVpZ2h0OiAkeyFpbnB1dHMuaXNDdXJyZW50ICYmICFpbnB1dHMuZGlzYWJsZWQgPyBcIjMycHhcIiA6IFwiMzZweFwifTtcclxuXHJcbiAgICAgICAgJHshaW5wdXRzLmlzQ3VycmVudCAmJiAhaW5wdXRzLmRpc2FibGVkID9cclxuICAgICAgICAgIGBib3JkZXI6IDJweCBzb2xpZCAke2lucHV0cy50aGVtZSA9PT0gXCJsaWdodFwiID8gXCIjMDAwMDAwXCIgOiBcIiNGRkZGRkZcIn07YCA6XHJcbiAgICAgICAgICBcIlwifVxyXG5cclxuICAgICAgICAke2lucHV0cy5kaXNhYmxlZCA/XHJcbiAgICAgICAgICBcImJhY2tncm91bmQ6ICNEOUQ5RDkgMCUgMCUgbm8tcmVwZWF0IHBhZGRpbmctYm94O1wiIDogXCJcIn1cclxuXHJcbiAgICAgICAgJHtpbnB1dHMuaXNDdXJyZW50ID8gXHJcbiAgICAgICAgICBcImJhY2tncm91bmQ6ICNGRkVEMDAgMCUgMCUgbm8tcmVwZWF0IHBhZGRpbmctYm94O1wiIDogXCJcIn1cclxuXHJcbiAgICAgICAgYm9yZGVyLXJhZGl1czogNDVweDtcclxuICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgIGp1c3RpZnktY29udGVudDogY2VudGVyO1xyXG4gICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIC5pY29uIHtcclxuICAgICAgICB3aWR0aDogMTlweDtcclxuICAgICAgICBoZWlnaHQ6IDE5cHg7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIC5udW1iZXIge1xyXG4gICAgICAgIGZvbnQ6IE5vcm1hbCAxNnB4LzIycHggT3BlbiBTYW5zO1xyXG4gICAgICAgIGxldHRlci1zcGFjaW5nOiAwLjc3cHg7XHJcbiAgICAgICAgY29sb3I6ICR7IWlucHV0cy5pc0N1cnJlbnQgJiYgIWlucHV0cy5kaXNhYmxlZCA/XHJcbiAgICAgICAgICBpbnB1dHMudGhlbWUgPT09IFwibGlnaHRcIiA/IFwiIzAwMDAwMFwiIDogXCIjRkZGRkZGXCJcclxuICAgICAgICAgIDogaW5wdXRzLmlzQ3VycmVudCA/IFwiIzAwMDAwMFwiIDogXCIjNjY2NjY2XCJ9O1xyXG4gICAgICAgIG9wYWNpdHk6IDE7XHJcbiAgICAgICAgbWFyZ2luOiAwO1xyXG4gICAgICB9XHJcblxyXG4gICAgICAudmFsaWRpdHlJY29uIHtcclxuICAgICAgICB3aWR0aDogMThweDtcclxuICAgICAgICBoZWlnaHQ6IDE4cHg7XHJcbiAgICAgICAgcG9zaXRpb246IGFic29sdXRlO1xyXG4gICAgICAgIGJvdHRvbTogMHB4O1xyXG4gICAgICAgIHJpZ2h0OiAwcHg7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIC5pbmZvQ29udGFpbmVyIHtcclxuICAgICAgICBtYXJnaW4tbGVmdDogMTBweDtcclxuICAgICAgICBjb2xvcjogJHtpbnB1dHMudGhlbWUgPT09IFwibGlnaHRcIiA/XHJcbiAgICAgICAgICBpbnB1dHMucG9zaXRpb24gPD0gaW5wdXRzLmN1cnJlbnRTdGVwID8gXCIjMDAwMDAwXCIgOiBcIiM2NjY2NjZcIiA6XHJcbiAgICAgICAgICBpbnB1dHMucG9zaXRpb24gPD0gaW5wdXRzLmN1cnJlbnRTdGVwID8gXCIjRkZGRkZGXCIgOiBcIiNEOUQ5RDlcIn07XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIC5sYWJlbCB7XHJcbiAgICAgICAgdGV4dC1hbGlnbjogbGVmdDtcclxuICAgICAgICBmb250OiBOb3JtYWwgMTZweC8yMnB4IE9wZW4gU2FucztcclxuICAgICAgICBsZXR0ZXItc3BhY2luZzogMC43N3B4O1xyXG4gICAgICAgIGNvbG9yOiBpbmhlcml0O1xyXG4gICAgICAgIG1hcmdpbjogMDtcclxuICAgICAgfVxyXG5cclxuICAgICAgLmRlc2NyaXB0aW9uIHtcclxuICAgICAgICB0ZXh0LWFsaWduOiBsZWZ0O1xyXG4gICAgICAgIGZvbnQ6IE5vcm1hbCAxMnB4LzE3cHggT3BlbiBTYW5zO1xyXG4gICAgICAgIGxldHRlci1zcGFjaW5nOiAwLjU4cHg7XHJcbiAgICAgICAgY29sb3I6IGluaGVyaXQ7XHJcbiAgICAgICAgbWFyZ2luOiAwO1xyXG4gICAgICB9XHJcblxyXG4gICAgICAuc3RlcFNlcGFyYXRvciB7XHJcbiAgICAgICAgd2lkdGg6ICR7aW5wdXRzLm1vZGUgPT09IFwiaG9yaXpvbnRhbFwiID8gXCJcIiA6IFwiMFwifTtcclxuICAgICAgICBoZWlnaHQ6ICR7aW5wdXRzLm1vZGUgPT09IFwiaG9yaXpvbnRhbFwiID8gXCIwXCIgOiBcIlwifTtcclxuICAgICAgICAke2lucHV0cy5tb2RlID09PSBcInZlcnRpY2FsXCIgPyBcIm1hcmdpbjogMCAxOHB4O1wiIDogXCJcIn1cclxuICAgICAgICBib3JkZXI6IDFweCBzb2xpZCAjRDlEOUQ5O1xyXG4gICAgICAgIG9wYWNpdHk6IDE7XHJcbiAgICAgICAgZmxleC1ncm93OiAxO1xyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxufVxyXG4iXX0=