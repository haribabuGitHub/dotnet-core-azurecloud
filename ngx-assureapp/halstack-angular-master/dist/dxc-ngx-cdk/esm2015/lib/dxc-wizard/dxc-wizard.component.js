import { Component, Input, HostBinding, Output, EventEmitter, ContentChildren, QueryList, } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import { DxcWizardStepComponent } from "./dxc-wizard-step/dxc-wizard-step.component";
import { WizardService } from "./services/wizard.service";
import { ChangeDetectorRef } from "@angular/core";
import { coerceNumberProperty } from '@angular/cdk/coercion';
export class DxcWizardComponent {
    constructor(cdRef, utils, service) {
        this.cdRef = cdRef;
        this.utils = utils;
        this.service = service;
        this.mode = "horizontal";
        this.onStepClick = new EventEmitter();
        this.defaultInputs = new BehaviorSubject({
            mode: "horizontal",
            currentStep: null,
            margin: null,
        });
    }
    get tabIndexValue() {
        return this._tabIndexValue;
    }
    set tabIndexValue(value) {
        this._tabIndexValue = coerceNumberProperty(value);
    }
    ngAfterViewInit() {
        this.service.setSteps(this.dxcWizardSteps);
        this.service.newCurrentStep.subscribe((value) => {
            if (value || value === 0) {
                this.handleStepClick(value);
            }
        });
        this.dxcWizardSteps.changes.subscribe(() => {
            this.service.setSteps(this.dxcWizardSteps);
        });
        this.cdRef.detectChanges();
    }
    ngOnInit() {
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        this.service.innerCurrentStep.next(this.currentStep || 0);
        this.service.mode.next(this.mode || "horizontal");
        this.service.tabIndexValue.next(this.tabIndexValue);
    }
    ngOnChanges(changes) {
        this.service.innerCurrentStep.next(this.currentStep);
        this.service.mode.next(this.mode || "horizontal");
        const inputs = Object.keys(changes).reduce((result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }, {});
        this.defaultInputs.next(Object.assign(Object.assign({}, this.defaultInputs.getValue()), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        this.cdRef.detectChanges();
    }
    handleStepClick(i) {
        if (!(this.currentStep || this.currentStep === 0)) {
            this.service.innerCurrentStep.next(i);
        }
        this.onStepClick.emit(i);
    }
    getDynamicStyle(inputs) {
        return css `
      ${this.utils.getMargins(inputs.margin)}
      display: inline-flex;
      flex-direction: ${inputs.mode === "vertical" ? "column" : "row"};
      justify-content: center;
      ${inputs.mode === "vertical" ? "height: 500px" : "width: 100%"};

      svg,
      img {
        width: 19px;
        height: 19px;
        vertical-align: middle;
      }

      dxc-wizard-step {
        :not(.current, .disabled) {
          .iconContainer {
            width: 32px;
            height: 32px;
            border: 2px solid var(--wizard-borderColor);
          }
          .number {
            color: var(--wizard-fontColor);
            font-family: var(--fontFamily);
          }
        }

        .current,
        .disabled {
          .iconContainer {
            width: 36px;
            height: 36px;
            border: none;
          }
        }

        .current {
          .iconContainer {
            background: var(--wizard-selectedBackgroundColor);
            color: var(--wizard-selectedFont);
          }
          .number {
            color: var(--wizard-fontColor);
          }
        }

        .disabled {
          .iconContainer {
            background: var(--wizard-disabledBackground);
            color: var(--wizard-disabledFont);
          }
          .number {
            color: var(--wizard-disabledFont);
          }
        }
      }
    `;
    }
}
DxcWizardComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-wizard",
                template: "<ng-content></ng-content>",
                providers: [CssUtils, WizardService]
            },] }
];
DxcWizardComponent.ctorParameters = () => [
    { type: ChangeDetectorRef },
    { type: CssUtils },
    { type: WizardService }
];
DxcWizardComponent.propDecorators = {
    mode: [{ type: Input }],
    currentStep: [{ type: Input }],
    margin: [{ type: Input }],
    tabIndexValue: [{ type: Input }],
    onStepClick: [{ type: Output }],
    dxcWizardSteps: [{ type: ContentChildren, args: [DxcWizardStepComponent,] }],
    className: [{ type: HostBinding, args: ["class",] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXdpemFyZC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290IjoiQzovUHJvamVjdC9Bc3N1cmVDbGFpbXNEZXYvQXNzdXJlQ2xhaW1zRGV2L25neC1hc3N1cmVhcHAvaGFsc3RhY2stYW5ndWxhci1tYXN0ZXIvcHJvamVjdHMvZHhjLW5neC1jZGsvc3JjLyIsInNvdXJjZXMiOlsibGliL2R4Yy13aXphcmQvZHhjLXdpemFyZC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUNMLFNBQVMsRUFDVCxLQUFLLEVBQ0wsV0FBVyxFQUNYLE1BQU0sRUFDTixZQUFZLEVBRVosZUFBZSxFQUNmLFNBQVMsR0FDVixNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQzlCLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUNwQyxPQUFPLEVBQUUsc0JBQXNCLEVBQUUsTUFBTSw2Q0FBNkMsQ0FBQztBQUNyRixPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0sMkJBQTJCLENBQUM7QUFDMUQsT0FBTyxFQUFFLGlCQUFpQixFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQ2xELE9BQU8sRUFBRSxvQkFBb0IsRUFBRSxNQUFNLHVCQUF1QixDQUFDO0FBTzdELE1BQU0sT0FBTyxrQkFBa0I7SUF5QjdCLFlBQ1UsS0FBd0IsRUFDeEIsS0FBZSxFQUNmLE9BQXNCO1FBRnRCLFVBQUssR0FBTCxLQUFLLENBQW1CO1FBQ3hCLFVBQUssR0FBTCxLQUFLLENBQVU7UUFDZixZQUFPLEdBQVAsT0FBTyxDQUFlO1FBM0J2QixTQUFJLEdBQVcsWUFBWSxDQUFDO1FBVzNCLGdCQUFXLEdBQUcsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQU9oRCxrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLElBQUksRUFBRSxZQUFZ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QyxXQUFXLENBQUMsSUFBSSxDQUFDLENBQUMsQ0FBQyxDQUFDO0lBQzNCLENBQUM7SUFFRCxlQUFlLENBQUMsTUFBTTtRQUNwQixPQUFPLEdBQUcsQ0FBQTtRQUNOLElBQUksQ0FBQyxLQUFLLENBQUMsVUFBVSxDQUFDLE1BQU0sQ0FBQyxNQUFNLENBQUM7O3dCQUVwQixNQUFNLENBQUMsSUFBSSxLQUFLLFVBQVUsQ0FBQyxDQUFDLENBQUMsUUFBUSxDQUFDLENBQUMsQ0FBQyxLQUFLOztRQUU3RCxNQUFNLENBQUMsSUFBSSxLQUFLLFVBQVUsQ0FBQyxDQUFDLENBQUMsZUFBZSxDQUFDLENBQUMsQ0FBQyxhQUFhOzs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7S0FtRC9ELENBQUM7SUFDSixDQUFDOzs7WUF0SUYsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxZQUFZO2dCQUN0QixxQ0FBMEM7Z0JBQzFDLFNBQVMsRUFBRSxDQUFDLFFBQVEsRUFBRSxhQUFhLENBQUM7YUFDckM7OztZQVBRLGlCQUFpQjtZQUhqQixRQUFRO1lBRVIsYUFBYTs7O21CQVVuQixLQUFLOzBCQUNMLEtBQUs7cUJBQ0wsS0FBSzs0QkFDTCxLQUFLOzBCQVFMLE1BQU07NkJBRU4sZUFBZSxTQUFDLHNCQUFzQjt3QkFHdEMsV0FBVyxTQUFDLE9BQU8iLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBJbnB1dCxcclxuICBIb3N0QmluZGluZyxcclxuICBPdXRwdXQsXHJcbiAgRXZlbnRFbWl0dGVyLFxyXG4gIFNpbXBsZUNoYW5nZXMsXHJcbiAgQ29udGVudENoaWxkcmVuLFxyXG4gIFF1ZXJ5TGlzdCxcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tIFwicnhqc1wiO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gXCIuLi91dGlsc1wiO1xyXG5pbXBvcnQgeyBEeGNXaXphcmRTdGVwQ29tcG9uZW50IH0gZnJvbSBcIi4vZHhjLXdpemFyZC1zdGVwL2R4Yy13aXphcmQtc3RlcC5jb21wb25lbnRcIjtcclxuaW1wb3J0IHsgV2l6YXJkU2VydmljZSB9IGZyb20gXCIuL3NlcnZpY2VzL3dpemFyZC5zZXJ2aWNlXCI7XHJcbmltcG9ydCB7IENoYW5nZURldGVjdG9yUmVmIH0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgY29lcmNlTnVtYmVyUHJvcGVydHkgfSBmcm9tICdAYW5ndWxhci9jZGsvY29lcmNpb24nO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLXdpemFyZFwiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLXdpemFyZC5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHByb3ZpZGVyczogW0Nzc1V0aWxzLCBXaXphcmRTZXJ2aWNlXSxcclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y1dpemFyZENvbXBvbmVudCB7XHJcbiAgQElucHV0KCkgbW9kZTogc3RyaW5nID0gXCJob3Jpem9udGFsXCI7XHJcbiAgQElucHV0KCkgY3VycmVudFN0ZXA6IG51bWJlcjtcclxuICBASW5wdXQoKSBtYXJnaW46IGFueTtcclxuICBASW5wdXQoKVxyXG4gIGdldCB0YWJJbmRleFZhbHVlKCk6IG51bWJlciB7XHJcbiAgICByZXR1cm4gdGhpcy5fdGFiSW5kZXhWYWx1ZTtcclxuICB9XHJcbiAgc2V0IHRhYkluZGV4VmFsdWUodmFsdWU6IG51bWJlcikge1xyXG4gICAgdGhpcy5fdGFiSW5kZXhWYWx1ZSA9IGNvZXJjZU51bWJlclByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfdGFiSW5kZXhWYWx1ZTtcclxuICBAT3V0cHV0KCkgb25TdGVwQ2xpY2sgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgQENvbnRlbnRDaGlsZHJlbihEeGNXaXphcmRTdGVwQ29tcG9uZW50KVxyXG4gIGR4Y1dpemFyZFN0ZXBzOiBRdWVyeUxpc3Q8RHhjV2l6YXJkU3RlcENvbXBvbmVudD47XHJcblxyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICBtb2RlOiBcImhvcml6b250YWxcIixcclxuICAgIGN1cnJlbnRTdGVwOiBudWxsLFxyXG4gICAgbWFyZ2luOiBudWxsLFxyXG4gIH0pO1xyXG5cclxuICBjb25zdHJ1Y3RvcihcclxuICAgIHByaXZhdGUgY2RSZWY6IENoYW5nZURldGVjdG9yUmVmLFxyXG4gICAgcHJpdmF0ZSB1dGlsczogQ3NzVXRpbHMsXHJcbiAgICBwcml2YXRlIHNlcnZpY2U6IFdpemFyZFNlcnZpY2VcclxuICApIHt9XHJcblxyXG4gIG5nQWZ0ZXJWaWV3SW5pdCgpOiB2b2lkIHtcclxuICAgIHRoaXMuc2VydmljZS5zZXRTdGVwcyh0aGlzLmR4Y1dpemFyZFN0ZXBzKTtcclxuICAgIHRoaXMuc2VydmljZS5uZXdDdXJyZW50U3RlcC5zdWJzY3JpYmUoKHZhbHVlKSA9PiB7XHJcbiAgICAgIGlmICh2YWx1ZSB8fCB2YWx1ZSA9PT0gMCkge1xyXG4gICAgICAgIHRoaXMuaGFuZGxlU3RlcENsaWNrKHZhbHVlKTtcclxuICAgICAgfVxyXG4gICAgfSk7XHJcbiAgICB0aGlzLmR4Y1dpemFyZFN0ZXBzLmNoYW5nZXMuc3Vic2NyaWJlKCgpID0+IHtcclxuICAgICAgdGhpcy5zZXJ2aWNlLnNldFN0ZXBzKHRoaXMuZHhjV2l6YXJkU3RlcHMpO1xyXG4gICAgfSk7XHJcbiAgICB0aGlzLmNkUmVmLmRldGVjdENoYW5nZXMoKTtcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICAgIHRoaXMuc2VydmljZS5pbm5lckN1cnJlbnRTdGVwLm5leHQodGhpcy5jdXJyZW50U3RlcCB8fCAwKTtcclxuICAgIHRoaXMuc2VydmljZS5tb2RlLm5leHQodGhpcy5tb2RlIHx8IFwiaG9yaXpvbnRhbFwiKTtcclxuICAgIHRoaXMuc2VydmljZS50YWJJbmRleFZhbHVlLm5leHQodGhpcy50YWJJbmRleFZhbHVlKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKTogdm9pZCB7XHJcbiAgICB0aGlzLnNlcnZpY2UuaW5uZXJDdXJyZW50U3RlcC5uZXh0KHRoaXMuY3VycmVudFN0ZXApO1xyXG4gICAgdGhpcy5zZXJ2aWNlLm1vZGUubmV4dCh0aGlzLm1vZGUgfHwgXCJob3Jpem9udGFsXCIpO1xyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG5cclxuICAgIHRoaXMuY2RSZWYuZGV0ZWN0Q2hhbmdlcygpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIGhhbmRsZVN0ZXBDbGljayhpKSB7XHJcbiAgICBpZiAoISh0aGlzLmN1cnJlbnRTdGVwIHx8IHRoaXMuY3VycmVudFN0ZXAgPT09IDApKSB7XHJcbiAgICAgIHRoaXMuc2VydmljZS5pbm5lckN1cnJlbnRTdGVwLm5leHQoaSk7XHJcbiAgICB9XHJcbiAgICB0aGlzLm9uU3RlcENsaWNrLmVtaXQoaSk7XHJcbiAgfVxyXG5cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICAke3RoaXMudXRpbHMuZ2V0TWFyZ2lucyhpbnB1dHMubWFyZ2luKX1cclxuICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICAgIGZsZXgtZGlyZWN0aW9uOiAke2lucHV0cy5tb2RlID09PSBcInZlcnRpY2FsXCIgPyBcImNvbHVtblwiIDogXCJyb3dcIn07XHJcbiAgICAgIGp1c3RpZnktY29udGVudDogY2VudGVyO1xyXG4gICAgICAke2lucHV0cy5tb2RlID09PSBcInZlcnRpY2FsXCIgPyBcImhlaWdodDogNTAwcHhcIiA6IFwid2lkdGg6IDEwMCVcIn07XHJcblxyXG4gICAgICBzdmcsXHJcbiAgICAgIGltZyB7XHJcbiAgICAgICAgd2lkdGg6IDE5cHg7XHJcbiAgICAgICAgaGVpZ2h0OiAxOXB4O1xyXG4gICAgICAgIHZlcnRpY2FsLWFsaWduOiBtaWRkbGU7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIGR4Yy13aXphcmQtc3RlcCB7XHJcbiAgICAgICAgOm5vdCguY3VycmVudCwgLmRpc2FibGVkKSB7XHJcbiAgICAgICAgICAuaWNvbkNvbnRhaW5lciB7XHJcbiAgICAgICAgICAgIHdpZHRoOiAzMnB4O1xyXG4gICAgICAgICAgICBoZWlnaHQ6IDMycHg7XHJcbiAgICAgICAgICAgIGJvcmRlcjogMnB4IHNvbGlkIHZhcigtLXdpemFyZC1ib3JkZXJDb2xvcik7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICAubnVtYmVyIHtcclxuICAgICAgICAgICAgY29sb3I6IHZhcigtLXdpemFyZC1mb250Q29sb3IpO1xyXG4gICAgICAgICAgICBmb250LWZhbWlseTogdmFyKC0tZm9udEZhbWlseSk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICAuY3VycmVudCxcclxuICAgICAgICAuZGlzYWJsZWQge1xyXG4gICAgICAgICAgLmljb25Db250YWluZXIge1xyXG4gICAgICAgICAgICB3aWR0aDogMzZweDtcclxuICAgICAgICAgICAgaGVpZ2h0OiAzNnB4O1xyXG4gICAgICAgICAgICBib3JkZXI6IG5vbmU7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICAuY3VycmVudCB7XHJcbiAgICAgICAgICAuaWNvbkNvbnRhaW5lciB7XHJcbiAgICAgICAgICAgIGJhY2tncm91bmQ6IHZhcigtLXdpemFyZC1zZWxlY3RlZEJhY2tncm91bmRDb2xvcik7XHJcbiAgICAgICAgICAgIGNvbG9yOiB2YXIoLS13aXphcmQtc2VsZWN0ZWRGb250KTtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIC5udW1iZXIge1xyXG4gICAgICAgICAgICBjb2xvcjogdmFyKC0td2l6YXJkLWZvbnRDb2xvcik7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICAuZGlzYWJsZWQge1xyXG4gICAgICAgICAgLmljb25Db250YWluZXIge1xyXG4gICAgICAgICAgICBiYWNrZ3JvdW5kOiB2YXIoLS13aXphcmQtZGlzYWJsZWRCYWNrZ3JvdW5kKTtcclxuICAgICAgICAgICAgY29sb3I6IHZhcigtLXdpemFyZC1kaXNhYmxlZEZvbnQpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgLm51bWJlciB7XHJcbiAgICAgICAgICAgIGNvbG9yOiB2YXIoLS13aXphcmQtZGlzYWJsZWRGb250KTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG59XHJcbiJdfQ==