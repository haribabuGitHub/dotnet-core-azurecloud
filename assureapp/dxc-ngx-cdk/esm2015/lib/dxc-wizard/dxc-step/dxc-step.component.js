/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-wizard/dxc-step/dxc-step.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, HostBinding } from "@angular/core";
import { css } from "emotion";
import { CssUtils } from '../../utils';
import { BehaviorSubject } from 'rxjs';
export class DxcStepComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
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
    ngOnInit() {
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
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
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @return {?}
     */
    ngDoCheck() {
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      display: inline-flex;
      ${inputs.mode === "vertical" ? "" : "align-items: center;"}
      flex-grow: ${inputs.isLast ? "0" : "1"};
      flex-direction: ${inputs.mode === "vertical" ? "column" : "row"};
      ${inputs.mode === "vertical" ? "width: 100%;" : ""}

      .step {
        border: none;
        background: inherit;
        display: flex;
        justify-content: flex-start;
        align-items: center;
        margin: ${inputs.isFirst ?
            inputs.mode === "vertical" ? "0 0 25px 0" : "0 25px 0 0"
            : inputs.isLast ?
                inputs.mode === "vertical" ? "25px 0 0 0" : "0 0 0 25px"
                : inputs.mode === "vertical" ? "25px 0" : "0 25px"};

        padding: 0px;
        ${inputs.disabled ? "cursor: not-allowed;" : ""}

        &:focus {
          outline: none;
        }

        &:hover {
          ${inputs.disabled ? "" : "cursor: pointer;"}
        }
      }

      .stepHeader {
        position: relative;
        display: inline-flex;
        padding-bottom: 3px;
      }

      .iconContainer {
        width: ${!inputs.isCurrent && !inputs.disabled ? "32px" : "36px"};
        height: ${!inputs.isCurrent && !inputs.disabled ? "32px" : "36px"};

        ${!inputs.isCurrent && !inputs.disabled ?
            `border: 2px solid ${inputs.theme === "light" ? "#000000" : "#FFFFFF"};` :
            ""}

        ${inputs.disabled ?
            "background: #D9D9D9 0% 0% no-repeat padding-box;" : ""}

        ${inputs.isCurrent ?
            "background: #FFED00 0% 0% no-repeat padding-box;" : ""}

        border-radius: 45px;
        display: flex;
        justify-content: center;
        align-items: center;
      }

      .icon {
        width: 19px;
        height: 19px;
      }

      .number {
        font: Normal 16px/22px Open Sans;
        letter-spacing: 0.77px;
        color: ${!inputs.isCurrent && !inputs.disabled ?
            inputs.theme === "light" ? "#000000" : "#FFFFFF"
            : inputs.isCurrent ? "#000000" : "#666666"};
        opacity: 1;
        margin: 0;
      }

      .validityIcon {
        width: 18px;
        height: 18px;
        position: absolute;
        bottom: 0px;
        right: 0px;
      }

      .infoContainer {
        margin-left: 10px;
        color: ${inputs.theme === "light" ?
            inputs.position <= inputs.currentStep ? "#000000" : "#666666" :
            inputs.position <= inputs.currentStep ? "#FFFFFF" : "#D9D9D9"};
      }

      .label {
        text-align: left;
        font: Normal 16px/22px Open Sans;
        letter-spacing: 0.77px;
        color: inherit;
        margin: 0;
      }

      .description {
        text-align: left;
        font: Normal 12px/17px Open Sans;
        letter-spacing: 0.58px;
        color: inherit;
        margin: 0;
      }

      .stepSeparator {
        width: ${inputs.mode === "horizontal" ? "" : "0"};
        height: ${inputs.mode === "horizontal" ? "0" : ""};
        ${inputs.mode === "vertical" ? "margin: 0 18px;" : ""}
        border: 1px solid #D9D9D9;
        opacity: 1;
        flex-grow: 1;
      }
    `;
    }
}
DxcStepComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-step',
                template: "<button class=\"step\" [disabled]=\"disabled\">\r\n    <div class=\"stepHeader\">\r\n        <div class=\"iconContainer\">\r\n            <img class=\"icon\" *ngIf=\"iconSrc; else numberBlock\" [src]=\"iconSrc\" />\r\n            <ng-template #numberBlock>\r\n                <p class=\"number\">{{position+1}}</p>\r\n            </ng-template>\r\n        </div>\r\n        <img class=\"validityIcon\" \r\n            *ngIf=\"valid !== undefined && valid\"\r\n            [src]=\"validIcon\"/>\r\n        <img class=\"validityIcon\" \r\n            *ngIf=\"valid !== undefined && !valid\"\r\n            [src]=\"invalidIcon\"/>  \r\n    </div>\r\n    <div class=\"infoContainer\" *ngIf=\"label || description\">\r\n        <p class=\"label\" *ngIf=\"label\"> {{label}}</p>\r\n        <p class=\"description\" *ngIf=\"description\">{{description}}</p>\r\n    </div>\r\n</button>\r\n<div class=\"stepSeparator\" *ngIf=\"!isLast\"></div>"
            }] }
];
/** @nocollapse */
DxcStepComponent.ctorParameters = () => [
    { type: CssUtils }
];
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXN0ZXAuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXdpemFyZC9keGMtc3RlcC9keGMtc3RlcC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUNULEtBQUssRUFHTCxXQUFXLEVBS1osTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sYUFBYSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFNdkMsTUFBTSxPQUFPLGdCQUFnQjs7OztJQWdDM0IsWUFBb0IsS0FBZTtRQUFmLFVBQUssR0FBTCxLQUFLLENBQVU7UUFoQm5DLGNBQVMsR0FBRyxnQ0FBZ0MsQ0FBQztRQUM3QyxnQkFBVyxHQUFHLGtDQUFrQyxDQUFDO1FBSWpELGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsS0FBSyxFQUFFLElBQUk7WUFDWCxXQUFXLEVBQUUsSUFBSTtZQUNqQixPQUFPLEVBQUUsSUFBSTtZQUNiLFFBQVEsRUFBRSxLQUFLO1lBQ2YsS0FBSyxFQUFFLElBQUk7WUFDWCxJQUFJLEVBQUUsWUFBWTtZQUNsQixLQUFLLEVBQUUsT0FBTztZQUNkLFdBQVcsRUFBRSxDQUFDO1NBQ2YsQ0FBQyxDQUFDO0lBRW9DLENBQUM7Ozs7SUFFeEMsUUFBUTtRQUNOLElBQUksQ0FBQyxTQUFTLEdBQUcsR0FBRyxJQUFJLENBQUMsZUFBZSxDQUFDLElBQUksQ0FBQyxhQUFhLENBQUMsUUFBUSxFQUFFLENBQUMsRUFBRSxDQUFDO0lBQzVFLENBQUM7Ozs7O0lBRU0sV0FBVyxDQUFDLE9BQXNCOztjQUNqQyxNQUFNLEdBQUcsTUFBTSxDQUFDLElBQUksQ0FBQyxPQUFPLENBQUMsQ0FBQyxNQUFNOzs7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ekIsb0NBQTJCOztJQUMzQixpQ0FBd0I7O0lBRXhCLG9DQUEwQjs7SUFDMUIscUNBQTRCOztJQUM1QixtQ0FBMEI7O0lBQzFCLGtDQUF5Qjs7SUFFekIsZ0NBQXNCOztJQUN0QixpQ0FBdUI7O0lBQ3ZCLHVDQUE2Qjs7SUFFN0IscUNBQTZDOztJQUM3Qyx1Q0FBaUQ7O0lBRWpELHFDQUFnQzs7SUFFaEMseUNBU0c7Ozs7O0lBRVMsaUNBQXVCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgSW5wdXQsXHJcbiAgT25DaGFuZ2VzLFxyXG4gIFZpZXdDaGlsZCxcclxuICBIb3N0QmluZGluZyxcclxuICBTaW1wbGVDaGFuZ2VzLFxyXG4gIE91dHB1dCxcclxuICBFdmVudEVtaXR0ZXIsXHJcbiAgQ2hhbmdlRGV0ZWN0b3JSZWZcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gJy4uLy4uL3V0aWxzJztcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSAncnhqcyc7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1zdGVwJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vZHhjLXN0ZXAuY29tcG9uZW50Lmh0bWwnXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNTdGVwQ29tcG9uZW50IHtcclxuICBASW5wdXQoKSBsYWJlbDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGRlc2NyaXB0aW9uOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgaWNvblNyYzogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVkOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIHZhbGlkOiBib29sZWFuO1xyXG5cclxuICBASW5wdXQoKSBwb3NpdGlvbjogbnVtYmVyO1xyXG4gIEBJbnB1dCgpIGlzQ3VycmVudDogYm9vbGVhbjtcclxuICBASW5wdXQoKSBpc0ZpcnN0OiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIGlzTGFzdDogYm9vbGVhbjtcclxuXHJcbiAgQElucHV0KCkgbW9kZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHRoZW1lOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgY3VycmVudFN0ZXA6IG51bWJlcjtcclxuXHJcbiAgdmFsaWRJY29uID0gXCIuLi8uLi8uLi9hc3NldHMvdmFsaWRfaWNvbi5zdmdcIjtcclxuICBpbnZhbGlkSWNvbiA9IFwiLi4vLi4vLi4vYXNzZXRzL2ludmFsaWRfaWNvbi5zdmdcIjtcclxuXHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgY2xhc3NOYW1lO1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIGxhYmVsOiBudWxsLFxyXG4gICAgZGVzY3JpcHRpb246IG51bGwsXHJcbiAgICBpY29uU3JjOiBudWxsLFxyXG4gICAgZGlzYWJsZWQ6IGZhbHNlLFxyXG4gICAgdmFsaWQ6IG51bGwsXHJcbiAgICBtb2RlOiBcImhvcml6b250YWxcIixcclxuICAgIHRoZW1lOiBcImxpZ2h0XCIsXHJcbiAgICBjdXJyZW50U3RlcDogMFxyXG4gIH0pO1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIHV0aWxzOiBDc3NVdGlscykgeyB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKTogdm9pZCB7XHJcbiAgICBjb25zdCBpbnB1dHMgPSBPYmplY3Qua2V5cyhjaGFuZ2VzKS5yZWR1Y2UoKHJlc3VsdCwgaXRlbSkgPT4ge1xyXG4gICAgICByZXN1bHRbaXRlbV0gPSBjaGFuZ2VzW2l0ZW1dLmN1cnJlbnRWYWx1ZTtcclxuICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgIH0sIHt9KTtcclxuICAgIHRoaXMuZGVmYXVsdElucHV0cy5uZXh0KHsgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIC4uLmlucHV0cyB9KTtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdEb0NoZWNrKCkge1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIGdldER5bmFtaWNTdHlsZShpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG4gICAgICAke2lucHV0cy5tb2RlID09PSBcInZlcnRpY2FsXCIgPyBcIlwiIDogXCJhbGlnbi1pdGVtczogY2VudGVyO1wifVxyXG4gICAgICBmbGV4LWdyb3c6ICR7aW5wdXRzLmlzTGFzdCA/IFwiMFwiIDogXCIxXCJ9O1xyXG4gICAgICBmbGV4LWRpcmVjdGlvbjogJHtpbnB1dHMubW9kZSA9PT0gXCJ2ZXJ0aWNhbFwiID8gXCJjb2x1bW5cIiA6IFwicm93XCJ9O1xyXG4gICAgICAke2lucHV0cy5tb2RlID09PSBcInZlcnRpY2FsXCIgPyBcIndpZHRoOiAxMDAlO1wiIDogXCJcIn1cclxuXHJcbiAgICAgIC5zdGVwIHtcclxuICAgICAgICBib3JkZXI6IG5vbmU7XHJcbiAgICAgICAgYmFja2dyb3VuZDogaW5oZXJpdDtcclxuICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgIGp1c3RpZnktY29udGVudDogZmxleC1zdGFydDtcclxuICAgICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG4gICAgICAgIG1hcmdpbjogJHsgaW5wdXRzLmlzRmlyc3QgP1xyXG4gICAgICAgICAgaW5wdXRzLm1vZGUgPT09IFwidmVydGljYWxcIiA/IFwiMCAwIDI1cHggMFwiIDogXCIwIDI1cHggMCAwXCJcclxuICAgICAgICAgIDogaW5wdXRzLmlzTGFzdCA/IFxyXG4gICAgICAgICAgaW5wdXRzLm1vZGUgPT09IFwidmVydGljYWxcIiA/IFwiMjVweCAwIDAgMFwiIDogXCIwIDAgMCAyNXB4XCJcclxuICAgICAgICAgIDogaW5wdXRzLm1vZGUgPT09IFwidmVydGljYWxcIiA/IFwiMjVweCAwXCIgOiBcIjAgMjVweFwiXHJcbiAgICAgICAgfTtcclxuXHJcbiAgICAgICAgcGFkZGluZzogMHB4O1xyXG4gICAgICAgICR7aW5wdXRzLmRpc2FibGVkID8gXCJjdXJzb3I6IG5vdC1hbGxvd2VkO1wiIDogXCJcIn1cclxuXHJcbiAgICAgICAgJjpmb2N1cyB7XHJcbiAgICAgICAgICBvdXRsaW5lOiBub25lO1xyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgJjpob3ZlciB7XHJcbiAgICAgICAgICAke2lucHV0cy5kaXNhYmxlZCA/IFwiXCIgOiBcImN1cnNvcjogcG9pbnRlcjtcIn1cclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIC5zdGVwSGVhZGVyIHtcclxuICAgICAgICBwb3NpdGlvbjogcmVsYXRpdmU7XHJcbiAgICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICAgICAgcGFkZGluZy1ib3R0b206IDNweDtcclxuICAgICAgfVxyXG5cclxuICAgICAgLmljb25Db250YWluZXIge1xyXG4gICAgICAgIHdpZHRoOiAkeyFpbnB1dHMuaXNDdXJyZW50ICYmICFpbnB1dHMuZGlzYWJsZWQgPyBcIjMycHhcIiA6IFwiMzZweFwifTtcclxuICAgICAgICBoZWlnaHQ6ICR7IWlucHV0cy5pc0N1cnJlbnQgJiYgIWlucHV0cy5kaXNhYmxlZCA/IFwiMzJweFwiIDogXCIzNnB4XCJ9O1xyXG5cclxuICAgICAgICAkeyFpbnB1dHMuaXNDdXJyZW50ICYmICFpbnB1dHMuZGlzYWJsZWQgP1xyXG4gICAgICAgICAgYGJvcmRlcjogMnB4IHNvbGlkICR7aW5wdXRzLnRoZW1lID09PSBcImxpZ2h0XCIgPyBcIiMwMDAwMDBcIiA6IFwiI0ZGRkZGRlwifTtgIDpcclxuICAgICAgICAgIFwiXCJ9XHJcblxyXG4gICAgICAgICR7aW5wdXRzLmRpc2FibGVkID9cclxuICAgICAgICAgIFwiYmFja2dyb3VuZDogI0Q5RDlEOSAwJSAwJSBuby1yZXBlYXQgcGFkZGluZy1ib3g7XCIgOiBcIlwifVxyXG5cclxuICAgICAgICAke2lucHV0cy5pc0N1cnJlbnQgPyBcclxuICAgICAgICAgIFwiYmFja2dyb3VuZDogI0ZGRUQwMCAwJSAwJSBuby1yZXBlYXQgcGFkZGluZy1ib3g7XCIgOiBcIlwifVxyXG5cclxuICAgICAgICBib3JkZXItcmFkaXVzOiA0NXB4O1xyXG4gICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAganVzdGlmeS1jb250ZW50OiBjZW50ZXI7XHJcbiAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgfVxyXG5cclxuICAgICAgLmljb24ge1xyXG4gICAgICAgIHdpZHRoOiAxOXB4O1xyXG4gICAgICAgIGhlaWdodDogMTlweDtcclxuICAgICAgfVxyXG5cclxuICAgICAgLm51bWJlciB7XHJcbiAgICAgICAgZm9udDogTm9ybWFsIDE2cHgvMjJweCBPcGVuIFNhbnM7XHJcbiAgICAgICAgbGV0dGVyLXNwYWNpbmc6IDAuNzdweDtcclxuICAgICAgICBjb2xvcjogJHshaW5wdXRzLmlzQ3VycmVudCAmJiAhaW5wdXRzLmRpc2FibGVkID9cclxuICAgICAgICAgIGlucHV0cy50aGVtZSA9PT0gXCJsaWdodFwiID8gXCIjMDAwMDAwXCIgOiBcIiNGRkZGRkZcIlxyXG4gICAgICAgICAgOiBpbnB1dHMuaXNDdXJyZW50ID8gXCIjMDAwMDAwXCIgOiBcIiM2NjY2NjZcIn07XHJcbiAgICAgICAgb3BhY2l0eTogMTtcclxuICAgICAgICBtYXJnaW46IDA7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIC52YWxpZGl0eUljb24ge1xyXG4gICAgICAgIHdpZHRoOiAxOHB4O1xyXG4gICAgICAgIGhlaWdodDogMThweDtcclxuICAgICAgICBwb3NpdGlvbjogYWJzb2x1dGU7XHJcbiAgICAgICAgYm90dG9tOiAwcHg7XHJcbiAgICAgICAgcmlnaHQ6IDBweDtcclxuICAgICAgfVxyXG5cclxuICAgICAgLmluZm9Db250YWluZXIge1xyXG4gICAgICAgIG1hcmdpbi1sZWZ0OiAxMHB4O1xyXG4gICAgICAgIGNvbG9yOiAke2lucHV0cy50aGVtZSA9PT0gXCJsaWdodFwiID9cclxuICAgICAgICAgIGlucHV0cy5wb3NpdGlvbiA8PSBpbnB1dHMuY3VycmVudFN0ZXAgPyBcIiMwMDAwMDBcIiA6IFwiIzY2NjY2NlwiIDpcclxuICAgICAgICAgIGlucHV0cy5wb3NpdGlvbiA8PSBpbnB1dHMuY3VycmVudFN0ZXAgPyBcIiNGRkZGRkZcIiA6IFwiI0Q5RDlEOVwifTtcclxuICAgICAgfVxyXG5cclxuICAgICAgLmxhYmVsIHtcclxuICAgICAgICB0ZXh0LWFsaWduOiBsZWZ0O1xyXG4gICAgICAgIGZvbnQ6IE5vcm1hbCAxNnB4LzIycHggT3BlbiBTYW5zO1xyXG4gICAgICAgIGxldHRlci1zcGFjaW5nOiAwLjc3cHg7XHJcbiAgICAgICAgY29sb3I6IGluaGVyaXQ7XHJcbiAgICAgICAgbWFyZ2luOiAwO1xyXG4gICAgICB9XHJcblxyXG4gICAgICAuZGVzY3JpcHRpb24ge1xyXG4gICAgICAgIHRleHQtYWxpZ246IGxlZnQ7XHJcbiAgICAgICAgZm9udDogTm9ybWFsIDEycHgvMTdweCBPcGVuIFNhbnM7XHJcbiAgICAgICAgbGV0dGVyLXNwYWNpbmc6IDAuNThweDtcclxuICAgICAgICBjb2xvcjogaW5oZXJpdDtcclxuICAgICAgICBtYXJnaW46IDA7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIC5zdGVwU2VwYXJhdG9yIHtcclxuICAgICAgICB3aWR0aDogJHtpbnB1dHMubW9kZSA9PT0gXCJob3Jpem9udGFsXCIgPyBcIlwiIDogXCIwXCJ9O1xyXG4gICAgICAgIGhlaWdodDogJHtpbnB1dHMubW9kZSA9PT0gXCJob3Jpem9udGFsXCIgPyBcIjBcIiA6IFwiXCJ9O1xyXG4gICAgICAgICR7aW5wdXRzLm1vZGUgPT09IFwidmVydGljYWxcIiA/IFwibWFyZ2luOiAwIDE4cHg7XCIgOiBcIlwifVxyXG4gICAgICAgIGJvcmRlcjogMXB4IHNvbGlkICNEOUQ5RDk7XHJcbiAgICAgICAgb3BhY2l0eTogMTtcclxuICAgICAgICBmbGV4LWdyb3c6IDE7XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG59XHJcbiJdfQ==