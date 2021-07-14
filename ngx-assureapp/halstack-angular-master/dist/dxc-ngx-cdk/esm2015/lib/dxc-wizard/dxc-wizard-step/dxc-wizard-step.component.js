import { coerceBooleanProperty } from '@angular/cdk/coercion';
import { Component, Input, HostBinding, ContentChildren, QueryList, ChangeDetectorRef, } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { DxcWizardIconComponent } from "../dxc-wizard-icon/dxc-wizard-icon.component";
import { WizardService } from "../services/wizard.service";
export class DxcWizardStepComponent {
    constructor(cdRef, service) {
        this.cdRef = cdRef;
        this.service = service;
        this._disabled = false;
        //Props controlled by father component
        this.position = 0;
        this.isCurrent = false;
        this.mode = "horizontal";
        this.isVisited = false;
        this.tabIndexValue = 0;
        this.validIcon = "assets/valid_icon.svg";
        this.invalidIcon = "assets/invalid_icon.svg";
        this.containsIcon = false;
        this.defaultInputs = new BehaviorSubject({
            label: null,
            description: null,
            disabled: false,
            valid: null,
        });
        this.service.mode.subscribe((value) => {
            if (value) {
                this.mode = value;
            }
        });
        this.service.tabIndexValue.subscribe((value) => {
            if (value) {
                this.tabIndexValue = value;
            }
        });
    }
    get disabled() {
        return this._disabled;
    }
    set disabled(value) {
        this._disabled = coerceBooleanProperty(value);
    }
    get valid() {
        return this._valid;
    }
    set valid(value) {
        this._valid = coerceBooleanProperty(value);
    }
    ngOnInit() {
        this.defaultInputs.next(Object.assign(Object.assign({}, this.defaultInputs.getValue()), { mode: this.mode }));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    ngAfterViewInit() {
        this.containsIcon = this.dxcWizardIcon.length !== 0;
        this.cdRef.detectChanges();
    }
    setIsLast(value) {
        this.isLast = value;
        this.cdRef.detectChanges();
    }
    setIsCurrent(value, newCurrent) {
        this.isCurrent = value;
        this.position <= newCurrent
            ? (this.isVisited = true)
            : (this.isVisited = false);
        this.cdRef.detectChanges();
    }
    ngOnChanges(changes) {
        const inputs = Object.keys(changes).reduce((result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }, {});
        this.defaultInputs.next(Object.assign(Object.assign(Object.assign({}, this.defaultInputs.getValue()), inputs), { mode: this.mode }));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    handleStepClick() {
        if (this.position || this.position === 0) {
            this.service.newCurrentStep.next(this.position);
        }
    }
    getDynamicStyle(inputs) {
        return css `
      display: inline-flex;
      ${inputs.mode === "vertical" ? "" : "align-items: center;"}
      flex-grow: 1;
      flex-direction: ${inputs.mode === "vertical" ? "column" : "row"};
      ${inputs.mode === "vertical" ? "width: 100%;" : ""}
      .last {
        flex-grow: 0;
        margin: ${inputs.mode === "vertical"
            ? "25px 0 0 0"
            : "0 0 0 25px"} !important;
        &:focus {
          margin: ${inputs.mode === "vertical"
            ? "25px 1px 1px 1px"
            : "1px 1px 1px 25px"} !important;
        }
      }
      .first {
        margin: ${inputs.mode === "vertical"
            ? "0 0 25px 0"
            : "0 25px 0 0"} !important;
        &:focus {
          margin: ${inputs.mode === "vertical"
            ? "1px 1px 25px 1px"
            : "1px 25px 1px 1px"} !important;
        }
      }
      .step {
        border: none;
        background: inherit;
        display: flex;
        justify-content: flex-start;
        align-items: center;
        margin: ${inputs.mode === "vertical" ? "25px 0" : "0 25px"};
        padding: 0px;
        ${inputs.disabled ? "cursor: not-allowed;" : ""}
        outline-color: var(--wizard-focusColor);
        &:focus {
          padding: 2px;
          outline: -webkit-focus-ring-color auto 1px;
          margin: ${inputs.mode === "vertical" ? "25px 1px" : "1px 25px"};
          outline-color: var(--wizard-focusColor);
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
      .iconContainer:not(.current) {
        width: ${!inputs.disabled ? "32px" : "36px"};
        height: ${!inputs.disabled ? "32px" : "36px"};
        ${!inputs.disabled ? `border: 2px solid #000000;` : ""}
        ${inputs.disabled
            ? "background: var(--wizard-disabledBackground) 0% 0% no-repeat padding-box;"
            : ""}
      }
      .current .iconContainer {
        width: 36px;
        height: 36px;
        background: var(--wizard-selectedBackgroundColor) 0% 0% no-repeat
          padding-box;
        p {
          color: var(--wizard-selectedFont) !important;
        }
      }
      .iconContainer {
        border-radius: 45px;
        display: flex;
        justify-content: center;
        align-items: center;
      }
      .number:not(.current) {
        color: ${!inputs.disabled
            ? "var(--wizard-fontColor)"
            : "var(--wizard-disabledFont)"};
      }
      .current .number {
        color: var(--wizard-fontColor);
      }
      .number {
        font: Normal 16px/22px var(--fontFamily);
        letter-spacing: 0.77px;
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
      .infoContainer:not(.visited){
        color: var(--wizard-disabledFont);
      }
      .visited .infoContainer{
        color: var(--wizard-fontColor);
      }
      .infoContainer {
        margin-left: 10px;
      }
      .label {
        text-align: left;
        font: Normal 16px/22px var(--fontFamily);
        letter-spacing: 0.77px;
        color: inherit;
        margin: 0;
      }
      .description {
        text-align: left;
        font: Normal 12px/17px var(--fontFamily);
        letter-spacing: 0.58px;
        color: inherit;
        margin: 0;
      }
      .stepSeparator {
        width: ${inputs.mode === "horizontal" ? "" : "0"};
        height: ${inputs.mode === "horizontal" ? "0" : ""};
        ${inputs.mode === "vertical" ? "margin: 0 18px;" : ""}
        border: 1px solid var(--wizard-lineColor);
        opacity: 1;
        flex-grow: 1;
      }
    `;
    }
}
DxcWizardStepComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-wizard-step",
                template: "<button\r\n  class=\"step\"\r\n  [ngClass]=\"{\r\n    current: isCurrent,\r\n    disabled: disabled,\r\n    last: isLast,\r\n    first: isFirst,\r\n    visited: isVisited\r\n  }\"\r\n  [disabled]=\"disabled\"\r\n  (click)=\"!disabled ? handleStepClick() : ''\"\r\n  [tabindex]=\"disabled ? -1 : tabIndexValue\"\r\n>\r\n  <div class=\"stepHeader\">\r\n    <div class=\"iconContainer\">\r\n      <ng-content\r\n        select=\"dxc-wizard-icon\"\r\n        *ngIf=\"containsIcon; else numberBlock\"\r\n      ></ng-content>\r\n      <ng-template #numberBlock>\r\n        <p class=\"number\">{{ position + 1 }}</p>\r\n      </ng-template>\r\n    </div>\r\n    <img\r\n      class=\"validityIcon\"\r\n      *ngIf=\"valid !== undefined && valid\"\r\n      [src]=\"validIcon\"\r\n    />\r\n    <img\r\n      class=\"validityIcon\"\r\n      *ngIf=\"valid !== undefined && !valid\"\r\n      [src]=\"invalidIcon\"\r\n    />\r\n  </div>\r\n  <div class=\"infoContainer\" *ngIf=\"label || description\">\r\n    <p class=\"label\" *ngIf=\"label\">{{ label }}</p>\r\n    <p class=\"description\" *ngIf=\"description\">{{ description }}</p>\r\n  </div>\r\n</button>\r\n<div class=\"stepSeparator\" *ngIf=\"!isLast\"></div>\r\n"
            },] }
];
DxcWizardStepComponent.ctorParameters = () => [
    { type: ChangeDetectorRef },
    { type: WizardService }
];
DxcWizardStepComponent.propDecorators = {
    label: [{ type: Input }],
    description: [{ type: Input }],
    disabled: [{ type: Input }],
    valid: [{ type: Input }],
    dxcWizardIcon: [{ type: ContentChildren, args: [DxcWizardIconComponent,] }],
    className: [{ type: HostBinding, args: ["class",] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXdpemFyZC1zdGVwLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJDOi9Qcm9qZWN0L0Fzc3VyZUNsYWltc0Rldi9Bc3N1cmVDbGFpbXNEZXYvbmd4LWFzc3VyZWFwcC9oYWxzdGFjay1hbmd1bGFyLW1hc3Rlci9wcm9qZWN0cy9keGMtbmd4LWNkay9zcmMvIiwic291cmNlcyI6WyJsaWIvZHhjLXdpemFyZC9keGMtd2l6YXJkLXN0ZXAvZHhjLXdpemFyZC1zdGVwLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiQUFBQSxPQUFPLEVBQUUscUJBQXFCLEVBQXdCLE1BQU0sdUJBQXVCLENBQUM7QUFDcEYsT0FBTyxFQUNMLFNBQVMsRUFDVCxLQUFLLEVBQ0wsV0FBVyxFQUVYLGVBQWUsRUFDZixTQUFTLEVBQ1QsaUJBQWlCLEdBQ2xCLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUN2QyxPQUFPLEVBQUUsc0JBQXNCLEVBQUUsTUFBTSw4Q0FBOEMsQ0FBQztBQUN0RixPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0sNEJBQTRCLENBQUM7QUFNM0QsTUFBTSxPQUFPLHNCQUFzQjtJQTZDakMsWUFDVSxLQUF3QixFQUN4QixPQUFzQjtRQUR0QixVQUFLLEdBQUwsS0FBSyxDQUFtQjtRQUN4QixZQUFPLEdBQVAsT0FBTyxDQUFlO1FBckN4QixjQUFTLEdBQUcsS0FBSyxDQUFDO1FBVTFCLHNDQUFzQztRQUMvQixhQUFRLEdBQVcsQ0FBQyxDQUFDO1FBR3JCLGNBQVMsR0FBWSxLQUFLLENBQUM7UUFDM0IsU0FBSSxHQUFXLFlBQVksQ0FBQztRQUM1QixjQUFTLEdBQVksS0FBSyxDQUFDO1FBQzNCLGtCQUFhLEdBQVcsQ0FBQyxDQUFDO1FBS2pDLGNBQVMsR0FBRyx1QkFBdUIsQ0FBQztRQUNwQyxnQkFBVyxHQUFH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QS9PRixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLGlCQUFpQjtnQkFDM0Isc3NDQUErQzthQUNoRDs7O1lBVkMsaUJBQWlCO1lBS1YsYUFBYTs7O29CQU9uQixLQUFLOzBCQUNMLEtBQUs7dUJBQ0wsS0FBSztvQkFRTCxLQUFLOzRCQWtCTCxlQUFlLFNBQUMsc0JBQXNCO3dCQU90QyxXQUFXLFNBQUMsT0FBTyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSwgY29lcmNlTnVtYmVyUHJvcGVydHkgfSBmcm9tICdAYW5ndWxhci9jZGsvY29lcmNpb24nO1xyXG5pbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBJbnB1dCxcclxuICBIb3N0QmluZGluZyxcclxuICBTaW1wbGVDaGFuZ2VzLFxyXG4gIENvbnRlbnRDaGlsZHJlbixcclxuICBRdWVyeUxpc3QsXHJcbiAgQ2hhbmdlRGV0ZWN0b3JSZWYsXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgRHhjV2l6YXJkSWNvbkNvbXBvbmVudCB9IGZyb20gXCIuLi9keGMtd2l6YXJkLWljb24vZHhjLXdpemFyZC1pY29uLmNvbXBvbmVudFwiO1xyXG5pbXBvcnQgeyBXaXphcmRTZXJ2aWNlIH0gZnJvbSBcIi4uL3NlcnZpY2VzL3dpemFyZC5zZXJ2aWNlXCI7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtd2l6YXJkLXN0ZXBcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy13aXphcmQtc3RlcC5jb21wb25lbnQuaHRtbFwiLFxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjV2l6YXJkU3RlcENvbXBvbmVudCB7XHJcbiAgQElucHV0KCkgbGFiZWw6IHN0cmluZztcclxuICBASW5wdXQoKSBkZXNjcmlwdGlvbjogc3RyaW5nO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IGRpc2FibGVkKCk6IGJvb2xlYW4ge1xyXG4gICAgcmV0dXJuIHRoaXMuX2Rpc2FibGVkO1xyXG4gIH1cclxuICBzZXQgZGlzYWJsZWQodmFsdWU6IGJvb2xlYW4pIHtcclxuICAgIHRoaXMuX2Rpc2FibGVkID0gY29lcmNlQm9vbGVhblByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfZGlzYWJsZWQgPSBmYWxzZTtcclxuICBASW5wdXQoKVxyXG4gIGdldCB2YWxpZCgpOiBib29sZWFuIHtcclxuICAgIHJldHVybiB0aGlzLl92YWxpZDtcclxuICB9XHJcbiAgc2V0IHZhbGlkKHZhbHVlOiBib29sZWFuKSB7XHJcbiAgICB0aGlzLl92YWxpZCA9IGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX3ZhbGlkO1xyXG5cclxuICAvL1Byb3BzIGNvbnRyb2xsZWQgYnkgZmF0aGVyIGNvbXBvbmVudFxyXG4gIHB1YmxpYyBwb3NpdGlvbjogbnVtYmVyID0gMDtcclxuICBwdWJsaWMgaXNGaXJzdDogYm9vbGVhbjtcclxuICBwdWJsaWMgaXNMYXN0OiBib29sZWFuO1xyXG4gIHB1YmxpYyBpc0N1cnJlbnQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBwdWJsaWMgbW9kZTogc3RyaW5nID0gXCJob3Jpem9udGFsXCI7XHJcbiAgcHVibGljIGlzVmlzaXRlZDogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIHB1YmxpYyB0YWJJbmRleFZhbHVlOiBudW1iZXIgPSAwO1xyXG5cclxuICBAQ29udGVudENoaWxkcmVuKER4Y1dpemFyZEljb25Db21wb25lbnQpXHJcbiAgZHhjV2l6YXJkSWNvbjogUXVlcnlMaXN0PER4Y1dpemFyZEljb25Db21wb25lbnQ+O1xyXG5cclxuICB2YWxpZEljb24gPSBcImFzc2V0cy92YWxpZF9pY29uLnN2Z1wiO1xyXG4gIGludmFsaWRJY29uID0gXCJhc3NldHMvaW52YWxpZF9pY29uLnN2Z1wiO1xyXG4gIGNvbnRhaW5zSWNvbiA9IGZhbHNlO1xyXG5cclxuICBASG9zdEJpbmRpbmcoXCJjbGFzc1wiKSBjbGFzc05hbWU7XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgbGFiZWw6IG51bGwsXHJcbiAgICBkZXNjcmlwdGlvbjogbnVsbCxcclxuICAgIGRpc2FibGVkOiBmYWxzZSxcclxuICAgIHZhbGlkOiBudWxsLFxyXG4gIH0pO1xyXG5cclxuICBjb25zdHJ1Y3RvcihcclxuICAgIHByaXZhdGUgY2RSZWY6IENoYW5nZURldGVjdG9yUmVmLFxyXG4gICAgcHJpdmF0ZSBzZXJ2aWNlOiBXaXphcmRTZXJ2aWNlXHJcbiAgKSB7XHJcbiAgICB0aGlzLnNlcnZpY2UubW9kZS5zdWJzY3JpYmUoKHZhbHVlKSA9PiB7XHJcbiAgICAgIGlmICh2YWx1ZSkge1xyXG4gICAgICAgIHRoaXMubW9kZSA9IHZhbHVlO1xyXG4gICAgICB9XHJcbiAgICB9KTtcclxuICAgIHRoaXMuc2VydmljZS50YWJJbmRleFZhbHVlLnN1YnNjcmliZSgodmFsdWUpID0+IHtcclxuICAgICAgaWYgKHZhbHVlKSB7XHJcbiAgICAgICAgdGhpcy50YWJJbmRleFZhbHVlID0gdmFsdWU7XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7XHJcbiAgICAgIC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLFxyXG4gICAgICBtb2RlOiB0aGlzLm1vZGUsXHJcbiAgICB9KTtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuICBuZ0FmdGVyVmlld0luaXQoKTogdm9pZCB7XHJcbiAgICB0aGlzLmNvbnRhaW5zSWNvbiA9IHRoaXMuZHhjV2l6YXJkSWNvbi5sZW5ndGggIT09IDA7XHJcbiAgICB0aGlzLmNkUmVmLmRldGVjdENoYW5nZXMoKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBzZXRJc0xhc3QodmFsdWU6IGJvb2xlYW4pOiB2b2lkIHtcclxuICAgIHRoaXMuaXNMYXN0ID0gdmFsdWU7XHJcbiAgICB0aGlzLmNkUmVmLmRldGVjdENoYW5nZXMoKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBzZXRJc0N1cnJlbnQodmFsdWU6IGJvb2xlYW4sIG5ld0N1cnJlbnQ6IG51bWJlcik6IHZvaWQge1xyXG4gICAgdGhpcy5pc0N1cnJlbnQgPSB2YWx1ZTtcclxuICAgIHRoaXMucG9zaXRpb24gPD0gbmV3Q3VycmVudFxyXG4gICAgICA/ICh0aGlzLmlzVmlzaXRlZCA9IHRydWUpXHJcbiAgICAgIDogKHRoaXMuaXNWaXNpdGVkID0gZmFsc2UpO1xyXG4gICAgdGhpcy5jZFJlZi5kZXRlY3RDaGFuZ2VzKCk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7XHJcbiAgICAgIC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLFxyXG4gICAgICAuLi5pbnB1dHMsXHJcbiAgICAgIG1vZGU6IHRoaXMubW9kZSxcclxuICAgIH0pO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBoYW5kbGVTdGVwQ2xpY2soKSB7XHJcbiAgICBpZiAodGhpcy5wb3NpdGlvbiB8fCB0aGlzLnBvc2l0aW9uID09PSAwKSB7XHJcbiAgICAgIHRoaXMuc2VydmljZS5uZXdDdXJyZW50U3RlcC5uZXh0KHRoaXMucG9zaXRpb24pO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZ2V0RHluYW1pY1N0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICAgICR7aW5wdXRzLm1vZGUgPT09IFwidmVydGljYWxcIiA/IFwiXCIgOiBcImFsaWduLWl0ZW1zOiBjZW50ZXI7XCJ9XHJcbiAgICAgIGZsZXgtZ3JvdzogMTtcclxuICAgICAgZmxleC1kaXJlY3Rpb246ICR7aW5wdXRzLm1vZGUgPT09IFwidmVydGljYWxcIiA/IFwiY29sdW1uXCIgOiBcInJvd1wifTtcclxuICAgICAgJHtpbnB1dHMubW9kZSA9PT0gXCJ2ZXJ0aWNhbFwiID8gXCJ3aWR0aDogMTAwJTtcIiA6IFwiXCJ9XHJcbiAgICAgIC5sYXN0IHtcclxuICAgICAgICBmbGV4LWdyb3c6IDA7XHJcbiAgICAgICAgbWFyZ2luOiAke2lucHV0cy5tb2RlID09PSBcInZlcnRpY2FsXCJcclxuICAgICAgICAgID8gXCIyNXB4IDAgMCAwXCJcclxuICAgICAgICAgIDogXCIwIDAgMCAyNXB4XCJ9ICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgJjpmb2N1cyB7XHJcbiAgICAgICAgICBtYXJnaW46ICR7aW5wdXRzLm1vZGUgPT09IFwidmVydGljYWxcIlxyXG4gICAgICAgICAgICA/IFwiMjVweCAxcHggMXB4IDFweFwiXHJcbiAgICAgICAgICAgIDogXCIxcHggMXB4IDFweCAyNXB4XCJ9ICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIC5maXJzdCB7XHJcbiAgICAgICAgbWFyZ2luOiAke2lucHV0cy5tb2RlID09PSBcInZlcnRpY2FsXCJcclxuICAgICAgICAgID8gXCIwIDAgMjVweCAwXCJcclxuICAgICAgICAgIDogXCIwIDI1cHggMCAwXCJ9ICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgJjpmb2N1cyB7XHJcbiAgICAgICAgICBtYXJnaW46ICR7aW5wdXRzLm1vZGUgPT09IFwidmVydGljYWxcIlxyXG4gICAgICAgICAgICA/IFwiMXB4IDFweCAyNXB4IDFweFwiXHJcbiAgICAgICAgICAgIDogXCIxcHggMjVweCAxcHggMXB4XCJ9ICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIC5zdGVwIHtcclxuICAgICAgICBib3JkZXI6IG5vbmU7XHJcbiAgICAgICAgYmFja2dyb3VuZDogaW5oZXJpdDtcclxuICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgIGp1c3RpZnktY29udGVudDogZmxleC1zdGFydDtcclxuICAgICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG4gICAgICAgIG1hcmdpbjogJHtpbnB1dHMubW9kZSA9PT0gXCJ2ZXJ0aWNhbFwiID8gXCIyNXB4IDBcIiA6IFwiMCAyNXB4XCJ9O1xyXG4gICAgICAgIHBhZGRpbmc6IDBweDtcclxuICAgICAgICAke2lucHV0cy5kaXNhYmxlZCA/IFwiY3Vyc29yOiBub3QtYWxsb3dlZDtcIiA6IFwiXCJ9XHJcbiAgICAgICAgb3V0bGluZS1jb2xvcjogdmFyKC0td2l6YXJkLWZvY3VzQ29sb3IpO1xyXG4gICAgICAgICY6Zm9jdXMge1xyXG4gICAgICAgICAgcGFkZGluZzogMnB4O1xyXG4gICAgICAgICAgb3V0bGluZTogLXdlYmtpdC1mb2N1cy1yaW5nLWNvbG9yIGF1dG8gMXB4O1xyXG4gICAgICAgICAgbWFyZ2luOiAke2lucHV0cy5tb2RlID09PSBcInZlcnRpY2FsXCIgPyBcIjI1cHggMXB4XCIgOiBcIjFweCAyNXB4XCJ9O1xyXG4gICAgICAgICAgb3V0bGluZS1jb2xvcjogdmFyKC0td2l6YXJkLWZvY3VzQ29sb3IpO1xyXG4gICAgICAgIH1cclxuICAgICAgICAmOmhvdmVyIHtcclxuICAgICAgICAgICR7aW5wdXRzLmRpc2FibGVkID8gXCJcIiA6IFwiY3Vyc29yOiBwb2ludGVyO1wifVxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICAuc3RlcEhlYWRlciB7XHJcbiAgICAgICAgcG9zaXRpb246IHJlbGF0aXZlO1xyXG4gICAgICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG4gICAgICAgIHBhZGRpbmctYm90dG9tOiAzcHg7XHJcbiAgICAgIH1cclxuICAgICAgLmljb25Db250YWluZXI6bm90KC5jdXJyZW50KSB7XHJcbiAgICAgICAgd2lkdGg6ICR7IWlucHV0cy5kaXNhYmxlZCA/IFwiMzJweFwiIDogXCIzNnB4XCJ9O1xyXG4gICAgICAgIGhlaWdodDogJHshaW5wdXRzLmRpc2FibGVkID8gXCIzMnB4XCIgOiBcIjM2cHhcIn07XHJcbiAgICAgICAgJHshaW5wdXRzLmRpc2FibGVkID8gYGJvcmRlcjogMnB4IHNvbGlkICMwMDAwMDA7YCA6IFwiXCJ9XHJcbiAgICAgICAgJHtpbnB1dHMuZGlzYWJsZWRcclxuICAgICAgICAgID8gXCJiYWNrZ3JvdW5kOiB2YXIoLS13aXphcmQtZGlzYWJsZWRCYWNrZ3JvdW5kKSAwJSAwJSBuby1yZXBlYXQgcGFkZGluZy1ib3g7XCJcclxuICAgICAgICAgIDogXCJcIn1cclxuICAgICAgfVxyXG4gICAgICAuY3VycmVudCAuaWNvbkNvbnRhaW5lciB7XHJcbiAgICAgICAgd2lkdGg6IDM2cHg7XHJcbiAgICAgICAgaGVpZ2h0OiAzNnB4O1xyXG4gICAgICAgIGJhY2tncm91bmQ6IHZhcigtLXdpemFyZC1zZWxlY3RlZEJhY2tncm91bmRDb2xvcikgMCUgMCUgbm8tcmVwZWF0XHJcbiAgICAgICAgICBwYWRkaW5nLWJveDtcclxuICAgICAgICBwIHtcclxuICAgICAgICAgIGNvbG9yOiB2YXIoLS13aXphcmQtc2VsZWN0ZWRGb250KSAhaW1wb3J0YW50O1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICAuaWNvbkNvbnRhaW5lciB7XHJcbiAgICAgICAgYm9yZGVyLXJhZGl1czogNDVweDtcclxuICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgIGp1c3RpZnktY29udGVudDogY2VudGVyO1xyXG4gICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgIH1cclxuICAgICAgLm51bWJlcjpub3QoLmN1cnJlbnQpIHtcclxuICAgICAgICBjb2xvcjogJHshaW5wdXRzLmRpc2FibGVkXHJcbiAgICAgICAgICA/IFwidmFyKC0td2l6YXJkLWZvbnRDb2xvcilcIlxyXG4gICAgICAgICAgOiBcInZhcigtLXdpemFyZC1kaXNhYmxlZEZvbnQpXCJ9O1xyXG4gICAgICB9XHJcbiAgICAgIC5jdXJyZW50IC5udW1iZXIge1xyXG4gICAgICAgIGNvbG9yOiB2YXIoLS13aXphcmQtZm9udENvbG9yKTtcclxuICAgICAgfVxyXG4gICAgICAubnVtYmVyIHtcclxuICAgICAgICBmb250OiBOb3JtYWwgMTZweC8yMnB4IHZhcigtLWZvbnRGYW1pbHkpO1xyXG4gICAgICAgIGxldHRlci1zcGFjaW5nOiAwLjc3cHg7XHJcbiAgICAgICAgb3BhY2l0eTogMTtcclxuICAgICAgICBtYXJnaW46IDA7XHJcbiAgICAgIH1cclxuICAgICAgLnZhbGlkaXR5SWNvbiB7XHJcbiAgICAgICAgd2lkdGg6IDE4cHg7XHJcbiAgICAgICAgaGVpZ2h0OiAxOHB4O1xyXG4gICAgICAgIHBvc2l0aW9uOiBhYnNvbHV0ZTtcclxuICAgICAgICBib3R0b206IDBweDtcclxuICAgICAgICByaWdodDogMHB4O1xyXG4gICAgICB9XHJcbiAgICAgIC5pbmZvQ29udGFpbmVyOm5vdCgudmlzaXRlZCl7XHJcbiAgICAgICAgY29sb3I6IHZhcigtLXdpemFyZC1kaXNhYmxlZEZvbnQpO1xyXG4gICAgICB9XHJcbiAgICAgIC52aXNpdGVkIC5pbmZvQ29udGFpbmVye1xyXG4gICAgICAgIGNvbG9yOiB2YXIoLS13aXphcmQtZm9udENvbG9yKTtcclxuICAgICAgfVxyXG4gICAgICAuaW5mb0NvbnRhaW5lciB7XHJcbiAgICAgICAgbWFyZ2luLWxlZnQ6IDEwcHg7XHJcbiAgICAgIH1cclxuICAgICAgLmxhYmVsIHtcclxuICAgICAgICB0ZXh0LWFsaWduOiBsZWZ0O1xyXG4gICAgICAgIGZvbnQ6IE5vcm1hbCAxNnB4LzIycHggdmFyKC0tZm9udEZhbWlseSk7XHJcbiAgICAgICAgbGV0dGVyLXNwYWNpbmc6IDAuNzdweDtcclxuICAgICAgICBjb2xvcjogaW5oZXJpdDtcclxuICAgICAgICBtYXJnaW46IDA7XHJcbiAgICAgIH1cclxuICAgICAgLmRlc2NyaXB0aW9uIHtcclxuICAgICAgICB0ZXh0LWFsaWduOiBsZWZ0O1xyXG4gICAgICAgIGZvbnQ6IE5vcm1hbCAxMnB4LzE3cHggdmFyKC0tZm9udEZhbWlseSk7XHJcbiAgICAgICAgbGV0dGVyLXNwYWNpbmc6IDAuNThweDtcclxuICAgICAgICBjb2xvcjogaW5oZXJpdDtcclxuICAgICAgICBtYXJnaW46IDA7XHJcbiAgICAgIH1cclxuICAgICAgLnN0ZXBTZXBhcmF0b3Ige1xyXG4gICAgICAgIHdpZHRoOiAke2lucHV0cy5tb2RlID09PSBcImhvcml6b250YWxcIiA/IFwiXCIgOiBcIjBcIn07XHJcbiAgICAgICAgaGVpZ2h0OiAke2lucHV0cy5tb2RlID09PSBcImhvcml6b250YWxcIiA/IFwiMFwiIDogXCJcIn07XHJcbiAgICAgICAgJHtpbnB1dHMubW9kZSA9PT0gXCJ2ZXJ0aWNhbFwiID8gXCJtYXJnaW46IDAgMThweDtcIiA6IFwiXCJ9XHJcbiAgICAgICAgYm9yZGVyOiAxcHggc29saWQgdmFyKC0td2l6YXJkLWxpbmVDb2xvcik7XHJcbiAgICAgICAgb3BhY2l0eTogMTtcclxuICAgICAgICBmbGV4LWdyb3c6IDE7XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG59XHJcbiJdfQ==