/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-wizard/dxc-wizard.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, HostBinding, Output, EventEmitter } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from 'rxjs';
import { CssUtils } from '../utils';
export class DxcWizardComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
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
    ngOnInit() {
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
        this.innerCurrentStep = this.currentStep || 0;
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
     * @param {?} i
     * @return {?}
     */
    handleStepClick(i) {
        if (this.currentStep == null) {
            this.innerCurrentStep = i;
        }
        if (this.onStepClick) {
            this.onStepClick.emit(i);
        }
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
        ${this.utils.getMargins(inputs.margin)}
        display: inline-flex;
        flex-direction: ${inputs.mode === "vertical" ? "column" : "row"};
        justify-content: center;
        ${inputs.mode === "vertical" ? "height: 500px" : "width: 100%"};
    `;
    }
}
DxcWizardComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-wizard',
                template: "<dxc-step \r\n    *ngFor=\"let step of steps; let i = index\"\r\n    [label]=\"step.label\"\r\n    [description]=\"step.description\"\r\n    [iconSrc]=\"step.iconSrc\"\r\n    [disabled]=\"step.disabled\"\r\n    [valid]=\"step.valid\"\r\n    [position]=\"i\"\r\n    [isCurrent]=\"i === innerCurrentStep\"\r\n    [isFirst]=\"i === 0\"\r\n    [isLast]=\"i === this.steps.length-1\"\r\n    [mode]=\"mode ? mode : 'horizontal'\"\r\n    [theme]=\"theme ? theme : 'light'\"\r\n    [currentStep]=\"innerCurrentStep\"\r\n    (click)=\"!step.disabled ? handleStepClick(i) : ''\">\r\n</dxc-step>",
                providers: [CssUtils],
                styles: [""]
            }] }
];
/** @nocollapse */
DxcWizardComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcWizardComponent.propDecorators = {
    mode: [{ type: Input }],
    theme: [{ type: Input }],
    currentStep: [{ type: Input }],
    margin: [{ type: Input }],
    steps: [{ type: Input }],
    onStepClick: [{ type: Output }],
    className: [{ type: HostBinding, args: ["class",] }]
};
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXdpemFyZC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXdpemFyZC9keGMtd2l6YXJkLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBQ1QsS0FBSyxFQUNMLFdBQVcsRUFDWCxNQUFNLEVBQ04sWUFBWSxFQUliLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUN2QyxPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sVUFBVSxDQUFDO0FBU3BDLE1BQU0sT0FBTyxrQkFBa0I7Ozs7SUFxQjdCLFlBQW9CLEtBQWU7UUFBZixVQUFLLEdBQUwsS0FBSyxDQUFVO1FBZnhCLGdCQUFXLEdBQUcsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQU1qRCxrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLElBQUksRUFBRSxZQUFZO1lBQ2xCLEtBQUssRUFBRSxPQUFPO1lBQ2QsV0FBVyxFQUFFLENBQUM7WUFDZCxNQUFNLEVBQUUsSUFBSTtZQUNaLEtBQUssRUFBRSxJQUFJO1NBQ1osQ0FBQyxDQUFDO0lBR29DLENBQUM7Ozs7SUFFeEMsUUFBUTtRQUNOLElBQUksQ0FBQyxTQUFTLEdBQUcsR0FBRyxJQUFJLENBQUMsZUFBZSxDQUFDLElBQUksQ0FBQyxhQUFhLENBQUMsUUFBUSxFQUFFLENBQUMsRUFBRSxDQUFDO0lBQzVFLENBQUM7Ozs7O0lBRU0sV0FBVyxDQUFDLE9BQXNCO1FBQ3ZDLElBQUksQ0FBQyxnQkFBZ0IsR0FBRyxJQUFJLENBQUMsV0FBVyxJQUFJLENBQUMsQ0FBQzs7Y0FDeEMsTUFBTSxHQUFHLE1BQU0sQ0FBQyxJQUFJLENBQUMsT0FBTyxDQUFDLENBQUMsTUFBTTs7Ozs7UUFBQyxDQUFDLE1BQU0sRUFBRSxJQUFJLEVBQUUsRUFBRTtZQUMxRCxNQUFNLENBQUMsSUFBSSxDQUFDLEdBQUcsT0FBTyxDQUFDLElBQUksQ0FBQyxDQUFDLFlBQVksQ0FBQztZQUMxQyxPQUFPLE1BQU0sQ0FBQztRQUNoQixDQUFDLEdBQUUsRUFBRSxDQUFDO1FBQ04sSUFBSSxDQUFDLGFBQWEsQ0FBQyxJQUFJLG1CQUFNLElBQUksQ0FBQyxhQUFhLENBQUMsUUFBUSxFQUFFLEVBQUssTUFBTSxFQUFHLENBQUM7UUFDekUsSUFBSSxDQUFDLFNBQVMsR0FBRyxHQUFHLElBQUksQ0FBQyxlQUFlLENBQUMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxRQUFRLEVBQUUsQ0FBQyxFQUFFLENBQUM7SUFDNUUsQ0FBQzs7Ozs7SUFFTSxlQUFlLENBQUMsQ0FBQztRQUN0QixJQUFJLElBQUksQ0FBQyxXQUFXLElBQUksSUFBSSxFQUFFO1lBQUUsSUFBSSxDQUFDLGdCQUFnQixHQUFHLENBQUMsQ0FBQztTQUFFO1FBRTVELElBQUksSUFBSSxDQUFDLFdBQVcsRUFBRTtZQUFFLElBQUksQ0FBQyxXQUFXLENBQUMsSUFBSSxDQUFDLENBQUMsQ0FBQyxDQUFDO1NBQUU7SUFDckQsQ0FBQzs7Ozs7SUFFRCxlQUFlLENBQUMsTUFBTTtRQUNwQixPQUFPLEdBQUcsQ0FBQTtVQUNKLElBQUksQ0FBQyxLQUFLLENBQUMsVUFBVSxDQUFDLE1BQU0sQ0FBQyxNQUFNLENBQUM7OzBCQUVwQixNQUFNLENBQUMsSUFBSSxLQUFLLFVBQVUsQ0FBQyxDQUFDLENBQUMsUUFBUSxDQUFDLENBQUMsQ0FBQyxLQUFLOztVQUU3RCxNQUFNLENBQUMsSUFBSSxLQUFLLFVBQVUsQ0FBQyxDQUFDLENBQUMsZUFBZSxDQUFDLENBQUMsQ0FBQyxhQUFhO0tBQ2pFLENBQUM7SUFDSixDQUFDOzs7WUF6REYsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxZQUFZO2dCQUN0QixvbEJBQTBDO2dCQUUxQyxTQUFTLEVBQUUsQ0FBQyxRQUFRLENBQUM7O2FBQ3RCOzs7O1lBUlEsUUFBUTs7O21CQVVkLEtBQUs7b0JBQ0wsS0FBSzswQkFDTCxLQUFLO3FCQUNMLEtBQUs7b0JBQ0wsS0FBSzswQkFDTCxNQUFNO3dCQUlOLFdBQVcsU0FBQyxPQUFPOzs7O0lBVHBCLGtDQUFzQjs7SUFDdEIsbUNBQXVCOztJQUN2Qix5Q0FBNkI7O0lBQzdCLG9DQUFxQjs7SUFDckIsbUNBQTJCOztJQUMzQix5Q0FBaUQ7O0lBRWpELDhDQUF5Qjs7SUFFekIsdUNBQWdDOztJQUVoQywyQ0FNRzs7Ozs7SUFHUyxtQ0FBdUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBJbnB1dCxcclxuICBIb3N0QmluZGluZyxcclxuICBPdXRwdXQsXHJcbiAgRXZlbnRFbWl0dGVyLFxyXG4gIFNpbXBsZUNoYW5nZXMsXHJcbiAgQ29udGVudENoaWxkcmVuLFxyXG4gIFF1ZXJ5TGlzdFxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gJ3J4anMnO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gJy4uL3V0aWxzJztcclxuaW1wb3J0IHsgRHhjU3RlcENvbXBvbmVudCB9IGZyb20gJy4vZHhjLXN0ZXAvZHhjLXN0ZXAuY29tcG9uZW50JztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLXdpemFyZCcsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL2R4Yy13aXphcmQuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2R4Yy13aXphcmQuY29tcG9uZW50LmNzcyddLFxyXG4gIHByb3ZpZGVyczogW0Nzc1V0aWxzXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjV2l6YXJkQ29tcG9uZW50IHtcclxuICBASW5wdXQoKSBtb2RlOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgdGhlbWU6IHN0cmluZztcclxuICBASW5wdXQoKSBjdXJyZW50U3RlcDogbnVtYmVyO1xyXG4gIEBJbnB1dCgpIG1hcmdpbjogYW55O1xyXG4gIEBJbnB1dCgpIHN0ZXBzOiBBcnJheTxhbnk+O1xyXG4gIEBPdXRwdXQoKSAgb25TdGVwQ2xpY2sgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgaW5uZXJDdXJyZW50U3RlcDogbnVtYmVyO1xyXG5cclxuICBASG9zdEJpbmRpbmcoXCJjbGFzc1wiKSBjbGFzc05hbWU7XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgbW9kZTogXCJob3Jpem9udGFsXCIsXHJcbiAgICB0aGVtZTogXCJsaWdodFwiLFxyXG4gICAgY3VycmVudFN0ZXA6IDAsXHJcbiAgICBtYXJnaW46IG51bGwsXHJcbiAgICBzdGVwczogbnVsbFxyXG4gIH0pO1xyXG5cclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSB1dGlsczogQ3NzVXRpbHMpIHsgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgdGhpcy5pbm5lckN1cnJlbnRTdGVwID0gdGhpcy5jdXJyZW50U3RlcCB8fCAwO1xyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIGhhbmRsZVN0ZXBDbGljayhpKSB7XHJcbiAgICBpZiAodGhpcy5jdXJyZW50U3RlcCA9PSBudWxsKSB7IHRoaXMuaW5uZXJDdXJyZW50U3RlcCA9IGk7IH1cclxuICAgIFxyXG4gICAgaWYgKHRoaXMub25TdGVwQ2xpY2spIHsgdGhpcy5vblN0ZXBDbGljay5lbWl0KGkpOyB9XHJcbiAgfVxyXG5cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgICR7dGhpcy51dGlscy5nZXRNYXJnaW5zKGlucHV0cy5tYXJnaW4pfVxyXG4gICAgICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG4gICAgICAgIGZsZXgtZGlyZWN0aW9uOiAke2lucHV0cy5tb2RlID09PSBcInZlcnRpY2FsXCIgPyBcImNvbHVtblwiIDogXCJyb3dcIn07XHJcbiAgICAgICAganVzdGlmeS1jb250ZW50OiBjZW50ZXI7XHJcbiAgICAgICAgJHtpbnB1dHMubW9kZSA9PT0gXCJ2ZXJ0aWNhbFwiID8gXCJoZWlnaHQ6IDUwMHB4XCIgOiBcIndpZHRoOiAxMDAlXCJ9O1xyXG4gICAgYDtcclxuICB9XHJcblxyXG59XHJcbiJdfQ==