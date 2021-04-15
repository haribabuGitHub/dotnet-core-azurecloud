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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXdpemFyZC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtd2l6YXJkL2R4Yy13aXphcmQuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBQ1QsS0FBSyxFQUNMLFdBQVcsRUFDWCxNQUFNLEVBQ04sWUFBWSxFQUliLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUN2QyxPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sVUFBVSxDQUFDO0FBR3BDO0lBMkJFLDRCQUFvQixLQUFlO1FBQWYsVUFBSyxHQUFMLEtBQUssQ0FBVTtRQWZ4QixnQkFBVyxHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUFNakQsa0JBQWEsR0FBRyxJQUFJLGVBQWUsQ0FBTTtZQUN2QyxJQUFJLEVBQUUsWUFBWTtZQUNsQixLQUFLLEVBQUUsT0FBTztZQUNkLFdBQVcsRUFBRSxDQUFDO1lBQ2QsTUFBTSxFQUFFLElBQUk7WUFDWixLQUFLLEVBQUUsSUFBSTtTQUNaLENBQUMsQ0FBQztJQUdvQyxDQUFDOzs7O0lBRXhDLHFDQUFROzs7SUFBUjtRQUNFLElBQUksQ0FBQyxTQUFTLEdBQUcsS0FBRyxJQUFJLENBQUMsZUFBZSxDQUFDLElBQUksQ0FBQyxhQUFhLENBQUMsUUFBUSxFQUFFLENBQUcsQ0FBQztJQUM1RSxDQUFDOzs7OztJQUVNLHdDQUFXOzs7O0lBQWxCLFVBQW1CLE9BQXNCO1FBQ3ZDLElBQUksQ0FBQyxnQkFBZ0IsR0FBRyxJQUFJLENBQUMsV0FBVyxJQUFJLENBQUMsQ0FBQzs7WUFDeEMsTUFBTSxHQUFHLE1BQU0sQ0FBQyxJQUFJLENBQUMsT0FBTyxDQUFDLENBQUMsTUFBTTs7Ozs7UUFBQyxVQUFDLE1BQU0sRUFBRSxJQUFJO1lBQ3RELE1BQU0sQ0FBQyxJQUFJLENBQUMsR0FBRyxPQUFPLENBQUMsSUFBSSxDQUFDLENBQUMsWUFBWSxDQUFDO1lBQzFDLE9BQU8sTUFBTSxDQUFDO1FBQ2hCLENBQUMsR0FBRSxFQUFFLENBQUM7UUFDTixJQUFJLENBQUMsYUFBYSxDQUFDLElBQUksc0JBQU0sSUFBSSxDQUFDLGFBQWEsQ0FBQyxRQUFRLEVBQUUsRUFBSyxNQUFNLEVBQUcsQ0FBQztRQUN6RSxJQUFJLENBQUMsU0FBUyxHQUFHLEtBQUcsSUFBSSxDQUFDLGVBQWUsQ0FBQyxJQUFJLENBQUMsYUFBYSxDQUFDLFFBQVEsRUFBRSxDQUFHLENBQUM7SUFDNUUsQ0FBQzs7Ozs7SUFFTSw0Q0FBZTs7OztJQUF0QixVQUF1QixDQUFDO1FBQ3RCLElBQUksSUFBSSxDQUFDLFdBQVcsSUFBSSxJQUFJLEVBQUU7WUFBRSxJQUFJLENBQUMsZ0JBQWdCLEdBQUcsQ0FBQyxDQUFDO1NBQUU7UUFFNUQsSUFBSSxJQUFJLENBQUMsV0FBVyxFQUFFO1lBQUUsSUFBSSxDQUFDLFdBQVcsQ0FBQyxJQUFJLENBQUMsQ0FBQyxDQUFDLENBQUM7U0FBRTtJQUNyRCxDQUFDOzs7OztJQUVELDRDQUFlOzs7O0lBQWYsVUFBZ0IsTUFBTTtRQUNwQixPQUFPLEdBQUcsZ05BQUEsWUFDSixFQUFvQywyREFFcEIsRUFBNkMsK0NBRTdELEVBQTRELFNBQ2pFLEtBTEssSUFBSSxDQUFDLEtBQUssQ0FBQyxVQUFVLENBQUMsTUFBTSxDQUFDLE1BQU0sQ0FBQyxFQUVwQixNQUFNLENBQUMsSUFBSSxLQUFLLFVBQVUsQ0FBQyxDQUFDLENBQUMsUUFBUSxDQUFDLENBQUMsQ0FBQyxLQUFLLEVBRTdELE1BQU0sQ0FBQyxJQUFJLEtBQUssVUFBVSxDQUFDLENBQUMsQ0FBQyxlQUFlLENBQUMsQ0FBQyxDQUFDLGFBQWEsRUFDaEU7SUFDSixDQUFDOztnQkF6REYsU0FBUyxTQUFDO29CQUNULFFBQVEsRUFBRSxZQUFZO29CQUN0QixvbEJBQTBDO29CQUUxQyxTQUFTLEVBQUUsQ0FBQyxRQUFRLENBQUM7O2lCQUN0Qjs7OztnQkFSUSxRQUFROzs7dUJBVWQsS0FBSzt3QkFDTCxLQUFLOzhCQUNMLEtBQUs7eUJBQ0wsS0FBSzt3QkFDTCxLQUFLOzhCQUNMLE1BQU07NEJBSU4sV0FBVyxTQUFDLE9BQU87O0lBMkN0Qix5QkFBQztDQUFBLEFBM0RELElBMkRDO1NBckRZLGtCQUFrQjs7O0lBQzdCLGtDQUFzQjs7SUFDdEIsbUNBQXVCOztJQUN2Qix5Q0FBNkI7O0lBQzdCLG9DQUFxQjs7SUFDckIsbUNBQTJCOztJQUMzQix5Q0FBaUQ7O0lBRWpELDhDQUF5Qjs7SUFFekIsdUNBQWdDOztJQUVoQywyQ0FNRzs7Ozs7SUFHUyxtQ0FBdUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBJbnB1dCxcclxuICBIb3N0QmluZGluZyxcclxuICBPdXRwdXQsXHJcbiAgRXZlbnRFbWl0dGVyLFxyXG4gIFNpbXBsZUNoYW5nZXMsXHJcbiAgQ29udGVudENoaWxkcmVuLFxyXG4gIFF1ZXJ5TGlzdFxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gJ3J4anMnO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gJy4uL3V0aWxzJztcclxuaW1wb3J0IHsgRHhjU3RlcENvbXBvbmVudCB9IGZyb20gJy4vZHhjLXN0ZXAvZHhjLXN0ZXAuY29tcG9uZW50JztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLXdpemFyZCcsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL2R4Yy13aXphcmQuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2R4Yy13aXphcmQuY29tcG9uZW50LmNzcyddLFxyXG4gIHByb3ZpZGVyczogW0Nzc1V0aWxzXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjV2l6YXJkQ29tcG9uZW50IHtcclxuICBASW5wdXQoKSBtb2RlOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgdGhlbWU6IHN0cmluZztcclxuICBASW5wdXQoKSBjdXJyZW50U3RlcDogbnVtYmVyO1xyXG4gIEBJbnB1dCgpIG1hcmdpbjogYW55O1xyXG4gIEBJbnB1dCgpIHN0ZXBzOiBBcnJheTxhbnk+O1xyXG4gIEBPdXRwdXQoKSAgb25TdGVwQ2xpY2sgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgaW5uZXJDdXJyZW50U3RlcDogbnVtYmVyO1xyXG5cclxuICBASG9zdEJpbmRpbmcoXCJjbGFzc1wiKSBjbGFzc05hbWU7XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgbW9kZTogXCJob3Jpem9udGFsXCIsXHJcbiAgICB0aGVtZTogXCJsaWdodFwiLFxyXG4gICAgY3VycmVudFN0ZXA6IDAsXHJcbiAgICBtYXJnaW46IG51bGwsXHJcbiAgICBzdGVwczogbnVsbFxyXG4gIH0pO1xyXG5cclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSB1dGlsczogQ3NzVXRpbHMpIHsgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgdGhpcy5pbm5lckN1cnJlbnRTdGVwID0gdGhpcy5jdXJyZW50U3RlcCB8fCAwO1xyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIGhhbmRsZVN0ZXBDbGljayhpKSB7XHJcbiAgICBpZiAodGhpcy5jdXJyZW50U3RlcCA9PSBudWxsKSB7IHRoaXMuaW5uZXJDdXJyZW50U3RlcCA9IGk7IH1cclxuICAgIFxyXG4gICAgaWYgKHRoaXMub25TdGVwQ2xpY2spIHsgdGhpcy5vblN0ZXBDbGljay5lbWl0KGkpOyB9XHJcbiAgfVxyXG5cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgICR7dGhpcy51dGlscy5nZXRNYXJnaW5zKGlucHV0cy5tYXJnaW4pfVxyXG4gICAgICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG4gICAgICAgIGZsZXgtZGlyZWN0aW9uOiAke2lucHV0cy5tb2RlID09PSBcInZlcnRpY2FsXCIgPyBcImNvbHVtblwiIDogXCJyb3dcIn07XHJcbiAgICAgICAganVzdGlmeS1jb250ZW50OiBjZW50ZXI7XHJcbiAgICAgICAgJHtpbnB1dHMubW9kZSA9PT0gXCJ2ZXJ0aWNhbFwiID8gXCJoZWlnaHQ6IDUwMHB4XCIgOiBcIndpZHRoOiAxMDAlXCJ9O1xyXG4gICAgYDtcclxuICB9XHJcblxyXG59XHJcbiJdfQ==