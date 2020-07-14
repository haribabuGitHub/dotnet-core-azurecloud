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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXN0ZXAuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vQGRpYWFzL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy13aXphcmQvZHhjLXN0ZXAvZHhjLXN0ZXAuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUNMLFNBQVMsRUFDVCxLQUFLLEVBR0wsV0FBVyxFQUtaLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLGFBQWEsQ0FBQztBQUN2QyxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBTXZDLE1BQU0sT0FBTyxnQkFBZ0I7Ozs7SUFnQzNCLFlBQW9CLEtBQWU7UUFBZixVQUFLLEdBQUwsS0FBSyxDQUFVO1FBaEJuQyxjQUFTLEdBQUcsZ0NBQWdDLENBQUM7UUFDN0MsZ0JBQVcsR0FBRyxrQ0FBa0MsQ0FBQztRQUlqRCxrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLEtBQUssRUFBRSxJQUFJO1lBQ1gsV0FBVyxFQUFFLElBQUk7WUFDakIsT0FBTyxFQUFFLElBQUk7WUFDYixRQUFRLEVBQUUsS0FBSztZQUNmLEtBQUssRUFBRSxJQUFJO1lBQ1gsSUFBSSxFQUFFLFlBQVk7WUFDbEIsS0FBSyxFQUFFLE9BQU87WUFDZCxXQUFXLEVBQUUsQ0FBQztTQUNmLENBQUMsQ0FBQztJQUVvQyxDQUFDOzs7O0lBRXhDLFFBQVE7UUFDTixJQUFJLENBQUMsU0FBUyxHQUFHLEdBQUcsSUFBSSxDQUFDLGVBQWUsQ0FBQyxJQUFJLENBQUMsYUFBYSxDQUFDLFFBQVEsRUFBRSxDQUFDLEVBQUUsQ0FBQztJQUM1RSxDQUFDOzs7OztJQUVNLFdBQVcsQ0FBQyxPQUFzQjs7Y0FDakMsTUFBTSxHQUFHLE1BQU0sQ0FBQyxJQUFJLENBQUMsT0FBTyxDQUFDLENBQUMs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eUI7O0lBQ3pCLG9DQUEyQjs7SUFDM0IsaUNBQXdCOztJQUV4QixvQ0FBMEI7O0lBQzFCLHFDQUE0Qjs7SUFDNUIsbUNBQTBCOztJQUMxQixrQ0FBeUI7O0lBRXpCLGdDQUFzQjs7SUFDdEIsaUNBQXVCOztJQUN2Qix1Q0FBNkI7O0lBRTdCLHFDQUE2Qzs7SUFDN0MsdUNBQWlEOztJQUVqRCxxQ0FBZ0M7O0lBRWhDLHlDQVNHOzs7OztJQUVTLGlDQUF1QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIElucHV0LFxyXG4gIE9uQ2hhbmdlcyxcclxuICBWaWV3Q2hpbGQsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgU2ltcGxlQ2hhbmdlcyxcclxuICBPdXRwdXQsXHJcbiAgRXZlbnRFbWl0dGVyLFxyXG4gIENoYW5nZURldGVjdG9yUmVmXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tICcuLi8uLi91dGlscyc7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gJ3J4anMnO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtc3RlcCcsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL2R4Yy1zdGVwLmNvbXBvbmVudC5odG1sJ1xyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjU3RlcENvbXBvbmVudCB7XHJcbiAgQElucHV0KCkgbGFiZWw6IHN0cmluZztcclxuICBASW5wdXQoKSBkZXNjcmlwdGlvbjogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGljb25TcmM6IHN0cmluZztcclxuICBASW5wdXQoKSBkaXNhYmxlZDogYm9vbGVhbjtcclxuICBASW5wdXQoKSB2YWxpZDogYm9vbGVhbjtcclxuXHJcbiAgQElucHV0KCkgcG9zaXRpb246IG51bWJlcjtcclxuICBASW5wdXQoKSBpc0N1cnJlbnQ6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgaXNGaXJzdDogYm9vbGVhbjtcclxuICBASW5wdXQoKSBpc0xhc3Q6IGJvb2xlYW47XHJcblxyXG4gIEBJbnB1dCgpIG1vZGU6IHN0cmluZztcclxuICBASW5wdXQoKSB0aGVtZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGN1cnJlbnRTdGVwOiBudW1iZXI7XHJcblxyXG4gIHZhbGlkSWNvbiA9IFwiLi4vLi4vLi4vYXNzZXRzL3ZhbGlkX2ljb24uc3ZnXCI7XHJcbiAgaW52YWxpZEljb24gPSBcIi4uLy4uLy4uL2Fzc2V0cy9pbnZhbGlkX2ljb24uc3ZnXCI7XHJcblxyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICBsYWJlbDogbnVsbCxcclxuICAgIGRlc2NyaXB0aW9uOiBudWxsLFxyXG4gICAgaWNvblNyYzogbnVsbCxcclxuICAgIGRpc2FibGVkOiBmYWxzZSxcclxuICAgIHZhbGlkOiBudWxsLFxyXG4gICAgbW9kZTogXCJob3Jpem9udGFsXCIsXHJcbiAgICB0aGVtZTogXCJsaWdodFwiLFxyXG4gICAgY3VycmVudFN0ZXA6IDBcclxuICB9KTtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSB1dGlsczogQ3NzVXRpbHMpIHsgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nRG9DaGVjaygpIHtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBkaXNwbGF5OiBpbmxpbmUtZmxleDtcclxuICAgICAgJHtpbnB1dHMubW9kZSA9PT0gXCJ2ZXJ0aWNhbFwiID8gXCJcIiA6IFwiYWxpZ24taXRlbXM6IGNlbnRlcjtcIn1cclxuICAgICAgZmxleC1ncm93OiAke2lucHV0cy5pc0xhc3QgPyBcIjBcIiA6IFwiMVwifTtcclxuICAgICAgZmxleC1kaXJlY3Rpb246ICR7aW5wdXRzLm1vZGUgPT09IFwidmVydGljYWxcIiA/IFwiY29sdW1uXCIgOiBcInJvd1wifTtcclxuICAgICAgJHtpbnB1dHMubW9kZSA9PT0gXCJ2ZXJ0aWNhbFwiID8gXCJ3aWR0aDogMTAwJTtcIiA6IFwiXCJ9XHJcblxyXG4gICAgICAuc3RlcCB7XHJcbiAgICAgICAgYm9yZGVyOiBub25lO1xyXG4gICAgICAgIGJhY2tncm91bmQ6IGluaGVyaXQ7XHJcbiAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICBqdXN0aWZ5LWNvbnRlbnQ6IGZsZXgtc3RhcnQ7XHJcbiAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgICBtYXJnaW46ICR7IGlucHV0cy5pc0ZpcnN0ID9cclxuICAgICAgICAgIGlucHV0cy5tb2RlID09PSBcInZlcnRpY2FsXCIgPyBcIjAgMCAyNXB4IDBcIiA6IFwiMCAyNXB4IDAgMFwiXHJcbiAgICAgICAgICA6IGlucHV0cy5pc0xhc3QgPyBcclxuICAgICAgICAgIGlucHV0cy5tb2RlID09PSBcInZlcnRpY2FsXCIgPyBcIjI1cHggMCAwIDBcIiA6IFwiMCAwIDAgMjVweFwiXHJcbiAgICAgICAgICA6IGlucHV0cy5tb2RlID09PSBcInZlcnRpY2FsXCIgPyBcIjI1cHggMFwiIDogXCIwIDI1cHhcIlxyXG4gICAgICAgIH07XHJcblxyXG4gICAgICAgIHBhZGRpbmc6IDBweDtcclxuICAgICAgICAke2lucHV0cy5kaXNhYmxlZCA/IFwiY3Vyc29yOiBub3QtYWxsb3dlZDtcIiA6IFwiXCJ9XHJcblxyXG4gICAgICAgICY6Zm9jdXMge1xyXG4gICAgICAgICAgb3V0bGluZTogbm9uZTtcclxuICAgICAgICB9XHJcblxyXG4gICAgICAgICY6aG92ZXIge1xyXG4gICAgICAgICAgJHtpbnB1dHMuZGlzYWJsZWQgPyBcIlwiIDogXCJjdXJzb3I6IHBvaW50ZXI7XCJ9XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcblxyXG4gICAgICAuc3RlcEhlYWRlciB7XHJcbiAgICAgICAgcG9zaXRpb246IHJlbGF0aXZlO1xyXG4gICAgICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG4gICAgICAgIHBhZGRpbmctYm90dG9tOiAzcHg7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIC5pY29uQ29udGFpbmVyIHtcclxuICAgICAgICB3aWR0aDogJHshaW5wdXRzLmlzQ3VycmVudCAmJiAhaW5wdXRzLmRpc2FibGVkID8gXCIzMnB4XCIgOiBcIjM2cHhcIn07XHJcbiAgICAgICAgaGVpZ2h0OiAkeyFpbnB1dHMuaXNDdXJyZW50ICYmICFpbnB1dHMuZGlzYWJsZWQgPyBcIjMycHhcIiA6IFwiMzZweFwifTtcclxuXHJcbiAgICAgICAgJHshaW5wdXRzLmlzQ3VycmVudCAmJiAhaW5wdXRzLmRpc2FibGVkID9cclxuICAgICAgICAgIGBib3JkZXI6IDJweCBzb2xpZCAke2lucHV0cy50aGVtZSA9PT0gXCJsaWdodFwiID8gXCIjMDAwMDAwXCIgOiBcIiNGRkZGRkZcIn07YCA6XHJcbiAgICAgICAgICBcIlwifVxyXG5cclxuICAgICAgICAke2lucHV0cy5kaXNhYmxlZCA/XHJcbiAgICAgICAgICBcImJhY2tncm91bmQ6ICNEOUQ5RDkgMCUgMCUgbm8tcmVwZWF0IHBhZGRpbmctYm94O1wiIDogXCJcIn1cclxuXHJcbiAgICAgICAgJHtpbnB1dHMuaXNDdXJyZW50ID8gXHJcbiAgICAgICAgICBcImJhY2tncm91bmQ6ICNGRkVEMDAgMCUgMCUgbm8tcmVwZWF0IHBhZGRpbmctYm94O1wiIDogXCJcIn1cclxuXHJcbiAgICAgICAgYm9yZGVyLXJhZGl1czogNDVweDtcclxuICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgIGp1c3RpZnktY29udGVudDogY2VudGVyO1xyXG4gICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIC5pY29uIHtcclxuICAgICAgICB3aWR0aDogMTlweDtcclxuICAgICAgICBoZWlnaHQ6IDE5cHg7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIC5udW1iZXIge1xyXG4gICAgICAgIGZvbnQ6IE5vcm1hbCAxNnB4LzIycHggT3BlbiBTYW5zO1xyXG4gICAgICAgIGxldHRlci1zcGFjaW5nOiAwLjc3cHg7XHJcbiAgICAgICAgY29sb3I6ICR7IWlucHV0cy5pc0N1cnJlbnQgJiYgIWlucHV0cy5kaXNhYmxlZCA/XHJcbiAgICAgICAgICBpbnB1dHMudGhlbWUgPT09IFwibGlnaHRcIiA/IFwiIzAwMDAwMFwiIDogXCIjRkZGRkZGXCJcclxuICAgICAgICAgIDogaW5wdXRzLmlzQ3VycmVudCA/IFwiIzAwMDAwMFwiIDogXCIjNjY2NjY2XCJ9O1xyXG4gICAgICAgIG9wYWNpdHk6IDE7XHJcbiAgICAgICAgbWFyZ2luOiAwO1xyXG4gICAgICB9XHJcblxyXG4gICAgICAudmFsaWRpdHlJY29uIHtcclxuICAgICAgICB3aWR0aDogMThweDtcclxuICAgICAgICBoZWlnaHQ6IDE4cHg7XHJcbiAgICAgICAgcG9zaXRpb246IGFic29sdXRlO1xyXG4gICAgICAgIGJvdHRvbTogMHB4O1xyXG4gICAgICAgIHJpZ2h0OiAwcHg7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIC5pbmZvQ29udGFpbmVyIHtcclxuICAgICAgICBtYXJnaW4tbGVmdDogMTBweDtcclxuICAgICAgICBjb2xvcjogJHtpbnB1dHMudGhlbWUgPT09IFwibGlnaHRcIiA/XHJcbiAgICAgICAgICBpbnB1dHMucG9zaXRpb24gPD0gaW5wdXRzLmN1cnJlbnRTdGVwID8gXCIjMDAwMDAwXCIgOiBcIiM2NjY2NjZcIiA6XHJcbiAgICAgICAgICBpbnB1dHMucG9zaXRpb24gPD0gaW5wdXRzLmN1cnJlbnRTdGVwID8gXCIjRkZGRkZGXCIgOiBcIiNEOUQ5RDlcIn07XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIC5sYWJlbCB7XHJcbiAgICAgICAgdGV4dC1hbGlnbjogbGVmdDtcclxuICAgICAgICBmb250OiBOb3JtYWwgMTZweC8yMnB4IE9wZW4gU2FucztcclxuICAgICAgICBsZXR0ZXItc3BhY2luZzogMC43N3B4O1xyXG4gICAgICAgIGNvbG9yOiBpbmhlcml0O1xyXG4gICAgICAgIG1hcmdpbjogMDtcclxuICAgICAgfVxyXG5cclxuICAgICAgLmRlc2NyaXB0aW9uIHtcclxuICAgICAgICB0ZXh0LWFsaWduOiBsZWZ0O1xyXG4gICAgICAgIGZvbnQ6IE5vcm1hbCAxMnB4LzE3cHggT3BlbiBTYW5zO1xyXG4gICAgICAgIGxldHRlci1zcGFjaW5nOiAwLjU4cHg7XHJcbiAgICAgICAgY29sb3I6IGluaGVyaXQ7XHJcbiAgICAgICAgbWFyZ2luOiAwO1xyXG4gICAgICB9XHJcblxyXG4gICAgICAuc3RlcFNlcGFyYXRvciB7XHJcbiAgICAgICAgd2lkdGg6ICR7aW5wdXRzLm1vZGUgPT09IFwiaG9yaXpvbnRhbFwiID8gXCJcIiA6IFwiMFwifTtcclxuICAgICAgICBoZWlnaHQ6ICR7aW5wdXRzLm1vZGUgPT09IFwiaG9yaXpvbnRhbFwiID8gXCIwXCIgOiBcIlwifTtcclxuICAgICAgICAke2lucHV0cy5tb2RlID09PSBcInZlcnRpY2FsXCIgPyBcIm1hcmdpbjogMCAxOHB4O1wiIDogXCJcIn1cclxuICAgICAgICBib3JkZXI6IDFweCBzb2xpZCAjRDlEOUQ5O1xyXG4gICAgICAgIG9wYWNpdHk6IDE7XHJcbiAgICAgICAgZmxleC1ncm93OiAxO1xyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxufVxyXG4iXX0=