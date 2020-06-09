/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-slider/dxc-slider.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, Output, EventEmitter, HostBinding, ViewChild, ElementRef } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
export class DxcSliderComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
        this.utils = utils;
        this.isLight = true;
        this.isDark = false;
        this.isDisabled = false;
        //Default values
        this.minValue = 0;
        this.maxValue = 100;
        this.step = 1;
        this.showLimitsValues = false;
        this.showInput = false;
        this.value = 0;
        this.theme = "light";
        this.dragEnd = new EventEmitter();
        this.valueChange = new EventEmitter();
        this.inputBlur = new EventEmitter();
        this.defaultInputs = new BehaviorSubject({
            minValue: 0,
            maxValue: 100,
            step: 1,
            showLimitsValues: false,
            showInput: false,
            value: 0,
            theme: "light",
            name: null,
            disabled: false,
            required: false,
            margin: null,
            size: null
        });
        this.sizes = {
            medium: "240px",
            large: "480px",
            fillParent: "100%",
            fitContent: "unset"
        };
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        if (this.theme === "dark") {
            this.isLight = false;
            this.isDark = true;
        }
        else {
            this.isLight = true;
            this.isDark = false;
        }
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
        this.tickInterval = this.step > 1 ? 1 : 0;
        if (this.theme === "dark") {
            this.isLight = false;
            this.isDark = true;
        }
        else {
            this.isLight = true;
            this.isDark = false;
        }
        this.isDisabled = this.disabled;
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
     * Executed while  slider value moves or when user press a key in input
     * @param {?} $event
     * @return {?}
     */
    valueChanged($event) {
        /** @type {?} */
        let newValue;
        if ($event.target) {
            newValue = $event.target.value;
        }
        else {
            newValue = $event.value;
        }
        if (newValue > this.maxValue) {
            newValue = this.maxValue;
        }
        if (newValue < this.minValue) {
            newValue = this.minValue;
        }
        this.value = newValue;
        this.input.nativeElement.value = newValue;
        this.valueChange.emit(newValue);
    }
    /**
     *  Eexecuted once the user has ended dragging
     * @param {?} $event
     * @return {?}
     */
    mouseUp($event) {
        this.dragEnd.emit(this.value || this.input.nativeElement.value);
    }
    /**
     * Executed when input lost the focus
     * @param {?} $event
     * @return {?}
     */
    onBlur($event) {
        this.inputBlur.emit($event.target.value);
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    calculateWidth(inputs) {
        if (inputs.size === "fillParent") {
            return this.utils.calculateWidth(this.sizes, inputs);
        }
        return css `
      width: ${this.sizes[inputs.size]};
    `;
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      display: flex;
      align-items: center;
      ${this.calculateWidth(inputs)}
      ${this.utils.getMargins(inputs.margin)}
      &.disabled {
        cursor: not-allowed;
        input {
          cursor: not-allowed;
        }
      }
      .disabled-span {
        opacity: 0.54;
      }
      mat-slider {
        flex-grow: 1;

        .mat-slider-ticks-container {
          height: 4px;
          top: -1px;
        }
        .mat-slider-track-wrapper,
        .mat-slider-track-background,
        .mat-slider-wrapper {
          height: 1px;
          background-color: var(--lightGrey);
        }
        .mat-slider-track-background {
          opacity: 0.54;
        }

        &:not(.mat-slider-disabled) {
          &.mat-slider-sliding {
            .mat-slider-thumb {
              cursor: grabbing;
              transform: scale(1);
            }
          }
          &.cdk-focused:not(.mat-slider-sliding) {
            .mat-slider-thumb {
              transform: scale(0.7);
            }
            .mat-slider-focus-ring {
              transform: scale(1.4);
            }
          }
          &.mat-slider-has-ticks {
            .mat-slider-ticks {
              opacity: 1 !important;
            }
          }
        }

        &.mat-slider-disabled {
          .mat-slider-thumb {
            transform: scale(0.7) !important;
          }
        }
      }
      mat-form-field {
        width: 42px;
        margin-left: 15px;
        &.mat-form-field-disabled {
          opacity: 0.54;
        }

        .mat-form-field-infix {
          padding: 0px;
          border-top-width: 0px;
        }
      }

      span,
      input {
        font-size: 16px;
      }
    `;
    }
}
DxcSliderComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-slider",
                template: "<span theme [ngClass]= \"disabled ? 'disabled-span' : ''\" *ngIf=\"showLimitsValues\"> {{ minValue }}</span>\r\n<mat-slider\r\n  theme\r\n  [min]=\"minValue\"\r\n  [max]=\"maxValue\"\r\n  [step]=\"step\"\r\n  [value] =\"value\"\r\n  [tickInterval] = \"tickInterval\"\r\n  [disabled]=\"disabled\"\r\n  (input)=\"valueChanged($event)\"\r\n  (mouseup)=\"mouseUp($event)\"\r\n></mat-slider>\r\n<span theme [ngClass]= \"disabled ? 'disabled-span' : ''\" *ngIf=\"showLimitsValues\"> {{ maxValue }}</span>\r\n<mat-form-field [appearance]=\"'standard'\" [style.display]=\"showInput ? 'block' : 'none'\" [class.required] = \"required\">\r\n  <input\r\n    matInput\r\n    #input\r\n    [type] = \"'number'\"\r\n    [max] = \"maxValue\"\r\n    [min] = \"minValue\"\r\n    (input) = \"valueChanged($event)\"\r\n    (blur) = \"onBlur($event)\"\r\n    [name]=\"name\"\r\n    [value] =\"value\"\r\n    [disabled]=\"disabled\"\r\n    [required]=\"required\" \r\n  />\r\n</mat-form-field>\r\n",
                providers: [CssUtils],
                styles: [":host.dxc-light mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-track-fill{background-color:var(--black)}:host.dxc-light mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-thumb{background-color:var(--black)}:host.dxc-light mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-track-background{opacity:.54;background-color:var(--lightGrey)}:host.dxc-light mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-ticks{background-image:repeating-linear-gradient(to right,#000,#000 4px 4px,transparent 2px,#e2141400);height:4px}:host.dxc-light mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-wrapper{opacity:1;background-color:var(--lightGrey)}:host.dxc-light mat-slider:not(.mat-slider-disabled).mat-slider-sliding ::ng-deep .mat-slider-thumb{box-shadow:0 3px 3px 0 rgba(0,0,0,.16)}:host.dxc-light mat-slider:not(.mat-slider-disabled).cdk-focused:not(.mat-slider-sliding) ::ng-deep .mat-slider-focus-ring{opacity:.1;background-color:var(--darkGrey)}:host.dxc-light mat-slider.mat-slider-disabled ::ng-deep .mat-slider-thumb{-webkit-transform:scale(.7)!important;transform:scale(.7)!important;border-color:var(--lightGrey)!important;background-color:var(--lightGrey)}", ":host.dxc-dark mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-ticks{background-image:repeating-linear-gradient(to right,#fff,rgba(255,255,255,.7) 4px,transparent 0,transparent);height:4px}:host.dxc-dark mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-thumb,:host.dxc-dark mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-track-fill{border:none;background-color:var(--white)}:host.dxc-dark mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-track-background{background-color:var(--lightGrey);opacity:.54}:host.dxc-dark mat-slider.mat-slider-disabled ::ng-deep .mat-slider-thumb,:host.dxc-dark mat-slider.mat-slider-disabled ::ng-deep .mat-slider-wrapper{background-color:var(--darkGrey);border:none}:host.dxc-dark mat-slider.cdk-focused:not(.mat-slider-sliding):not(.mat-slider-disabled) ::ng-deep .mat-slider-thumb{-webkit-transform:scale(.7);transform:scale(.7)}:host.dxc-dark mat-slider.cdk-focused:not(.mat-slider-sliding):not(.mat-slider-disabled) ::ng-deep .mat-slider-focus-ring{-webkit-transform:scale(1.4);transform:scale(1.4);opacity:.3;background-color:var(--white)}:host.dxc-dark mat-slider.mat-slider-sliding ::ng-deep .mat-slider-thumb{background-color:var(--yellow);box-shadow:0 3px 3px 0 rgba(255,255,255,.2)}:host.dxc-dark input,:host.dxc-dark span{color:var(--white)}:host.dxc-dark mat-form-field ::ng-deep .mat-form-field-ripple,:host.dxc-dark mat-form-field ::ng-deep .mat-form-field-underline{background-color:var(--white)}"]
            }] }
];
/** @nocollapse */
DxcSliderComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcSliderComponent.propDecorators = {
    className: [{ type: HostBinding, args: ["class",] }],
    isLight: [{ type: HostBinding, args: ["class.dxc-light",] }],
    isDark: [{ type: HostBinding, args: ["class.dxc-dark",] }],
    isDisabled: [{ type: HostBinding, args: ["class.disabled",] }],
    minValue: [{ type: Input }],
    maxValue: [{ type: Input }],
    step: [{ type: Input }],
    showLimitsValues: [{ type: Input }],
    showInput: [{ type: Input }],
    value: [{ type: Input }],
    theme: [{ type: Input }],
    name: [{ type: Input }],
    disabled: [{ type: Input }],
    required: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    dragEnd: [{ type: Output }],
    valueChange: [{ type: Output }],
    inputBlur: [{ type: Output }],
    input: [{ type: ViewChild, args: ["input", { static: true },] }]
};
if (false) {
    /** @type {?} */
    DxcSliderComponent.prototype.className;
    /** @type {?} */
    DxcSliderComponent.prototype.isLight;
    /** @type {?} */
    DxcSliderComponent.prototype.isDark;
    /** @type {?} */
    DxcSliderComponent.prototype.isDisabled;
    /** @type {?} */
    DxcSliderComponent.prototype.minValue;
    /** @type {?} */
    DxcSliderComponent.prototype.maxValue;
    /** @type {?} */
    DxcSliderComponent.prototype.step;
    /** @type {?} */
    DxcSliderComponent.prototype.showLimitsValues;
    /** @type {?} */
    DxcSliderComponent.prototype.showInput;
    /** @type {?} */
    DxcSliderComponent.prototype.value;
    /** @type {?} */
    DxcSliderComponent.prototype.theme;
    /** @type {?} */
    DxcSliderComponent.prototype.name;
    /** @type {?} */
    DxcSliderComponent.prototype.disabled;
    /** @type {?} */
    DxcSliderComponent.prototype.required;
    /** @type {?} */
    DxcSliderComponent.prototype.margin;
    /** @type {?} */
    DxcSliderComponent.prototype.size;
    /** @type {?} */
    DxcSliderComponent.prototype.dragEnd;
    /** @type {?} */
    DxcSliderComponent.prototype.valueChange;
    /** @type {?} */
    DxcSliderComponent.prototype.inputBlur;
    /** @type {?} */
    DxcSliderComponent.prototype.input;
    /** @type {?} */
    DxcSliderComponent.prototype.tickInterval;
    /** @type {?} */
    DxcSliderComponent.prototype.defaultInputs;
    /** @type {?} */
    DxcSliderComponent.prototype.sizes;
    /**
     * @type {?}
     * @private
     */
    DxcSliderComponent.prototype.utils;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXNsaWRlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXNsaWRlci9keGMtc2xpZGVyLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBQ1QsS0FBSyxFQUNMLE1BQU0sRUFDTixZQUFZLEVBQ1osV0FBVyxFQUdYLFNBQVMsRUFDVCxVQUFVLEVBRVgsTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFXcEMsTUFBTSxPQUFPLGtCQUFrQjs7OztJQWtEN0IsWUFBb0IsS0FBZTtRQUFmLFVBQUssR0FBTCxLQUFLLENBQVU7UUFoREgsWUFBTyxHQUFZLElBQUksQ0FBQztRQUN6QixXQUFNLEdBQVksS0FBSyxDQUFDO1FBQ3hCLGVBQVUsR0FBWSxLQUFLLENBQUM7O1FBR2xELGFBQVEsR0FBVyxDQUFDLENBQUM7UUFDckIsYUFBUSxHQUFXLEdBQUcsQ0FBQztRQUN2QixTQUFJLEdBQVcsQ0FBQyxDQUFDO1FBQ2pCLHFCQUFnQixHQUFZLEtBQUssQ0FBQztRQUNsQyxjQUFTLEdBQVksS0FBSyxDQUFDO1FBQzNCLFVBQUssR0FBVyxDQUFDLENBQUM7UUFDbEIsVUFBSyxHQUFXLE9BQU8sQ0FBQztRQVF2QixZQUFPLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7UUFDckQsZ0JBQVcsR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUN6RCxjQUFTLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7UUFLakUsa0JBQWEsR0FBRyxJQUFJLGVBQWUsQ0FBTTtZQUN2QyxRQUFRLEVBQUUsQ0FBQztZQUNYLFFBQVEsRUFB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QUFRLENBQUM7O2FBQ3RCOzs7O1lBVlEsUUFBUTs7O3dCQVlkLFdBQVcsU0FBQyxPQUFPO3NCQUNuQixXQUFXLFNBQUMsaUJBQWlCO3FCQUM3QixXQUFXLFNBQUMsZ0JBQWdCO3lCQUM1QixXQUFXLFNBQUMsZ0JBQWdCO3VCQUc1QixLQUFLO3VCQUNMLEtBQUs7bUJBQ0wsS0FBSzsrQkFDTCxLQUFLO3dCQUNMLEtBQUs7b0JBQ0wsS0FBSztvQkFDTCxLQUFLO21CQUVMLEtBQUs7dUJBQ0wsS0FBSzt1QkFDTCxLQUFLO3FCQUNMLEtBQUs7bUJBQ0wsS0FBSztzQkFFTCxNQUFNOzBCQUNOLE1BQU07d0JBQ04sTUFBTTtvQkFDTixTQUFTLFNBQUMsT0FBTyxFQUFFLEVBQUUsTUFBTSxFQUFFLElBQUksRUFBRTs7OztJQXZCcEMsdUNBQWdDOztJQUNoQyxxQ0FBd0Q7O0lBQ3hELG9DQUF1RDs7SUFDdkQsd0NBQTJEOztJQUczRCxzQ0FBOEI7O0lBQzlCLHNDQUFnQzs7SUFDaEMsa0NBQTBCOztJQUMxQiw4Q0FBMkM7O0lBQzNDLHVDQUFvQzs7SUFDcEMsbUNBQTJCOztJQUMzQixtQ0FBaUM7O0lBRWpDLGtDQUFzQjs7SUFDdEIsc0NBQTJCOztJQUMzQixzQ0FBMkI7O0lBQzNCLG9DQUFxQjs7SUFDckIsa0NBQXNCOztJQUV0QixxQ0FBK0Q7O0lBQy9ELHlDQUFtRTs7SUFDbkUsdUNBQWlFOztJQUNqRSxtQ0FBd0Q7O0lBRXhELDBDQUFrQjs7SUFFbEIsMkNBYUc7O0lBRUgsbUNBS0U7Ozs7O0lBRVUsbUNBQXVCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgSW5wdXQsXHJcbiAgT3V0cHV0LFxyXG4gIEV2ZW50RW1pdHRlcixcclxuICBIb3N0QmluZGluZyxcclxuICBPbkNoYW5nZXMsXHJcbiAgT25Jbml0LFxyXG4gIFZpZXdDaGlsZCxcclxuICBFbGVtZW50UmVmLFxyXG4gIFNpbXBsZUNoYW5nZXNcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tIFwicnhqc1wiO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gXCIuLi91dGlsc1wiO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLXNsaWRlclwiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLXNsaWRlci5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW1xyXG4gICAgXCIuL2R4Yy1saWdodC1zbGlkZXIuc2Nzc1wiLFxyXG4gICAgXCIuL2R4Yy1kYXJrLXNsaWRlci5zY3NzXCJcclxuICBdLFxyXG4gIHByb3ZpZGVyczogW0Nzc1V0aWxzXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjU2xpZGVyQ29tcG9uZW50IGltcGxlbWVudHMgT25DaGFuZ2VzIHtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzc1wiKSBjbGFzc05hbWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuZHhjLWxpZ2h0XCIpIGlzTGlnaHQ6IGJvb2xlYW4gPSB0cnVlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmR4Yy1kYXJrXCIpIGlzRGFyazogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmRpc2FibGVkXCIpIGlzRGlzYWJsZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuXHJcbiAgLy9EZWZhdWx0IHZhbHVlc1xyXG4gIEBJbnB1dCgpIG1pblZhbHVlOiBudW1iZXIgPSAwO1xyXG4gIEBJbnB1dCgpIG1heFZhbHVlOiBudW1iZXIgPSAxMDA7XHJcbiAgQElucHV0KCkgc3RlcDogbnVtYmVyID0gMTtcclxuICBASW5wdXQoKSBzaG93TGltaXRzVmFsdWVzOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQElucHV0KCkgc2hvd0lucHV0OiBib29sZWFuID0gZmFsc2U7XHJcbiAgQElucHV0KCkgdmFsdWU6IG51bWJlciA9IDA7XHJcbiAgQElucHV0KCkgdGhlbWU6IHN0cmluZyA9IFwibGlnaHRcIjtcclxuXHJcbiAgQElucHV0KCkgbmFtZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVkOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIHJlcXVpcmVkOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIG1hcmdpbjogYW55O1xyXG4gIEBJbnB1dCgpIHNpemU6IHN0cmluZztcclxuXHJcbiAgQE91dHB1dCgpIGRyYWdFbmQ6IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIHZhbHVlQ2hhbmdlOiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBpbnB1dEJsdXI6IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQFZpZXdDaGlsZChcImlucHV0XCIsIHsgc3RhdGljOiB0cnVlIH0pIGlucHV0OiBFbGVtZW50UmVmO1xyXG5cclxuICB0aWNrSW50ZXJ2YWw6IGFueTtcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICBtaW5WYWx1ZTogMCxcclxuICAgIG1heFZhbHVlOiAxMDAsXHJcbiAgICBzdGVwOiAxLFxyXG4gICAgc2hvd0xpbWl0c1ZhbHVlczogZmFsc2UsXHJcbiAgICBzaG93SW5wdXQ6IGZhbHNlLFxyXG4gICAgdmFsdWU6IDAsXHJcbiAgICB0aGVtZTogXCJsaWdodFwiLFxyXG4gICAgbmFtZTogbnVsbCxcclxuICAgIGRpc2FibGVkOiBmYWxzZSxcclxuICAgIHJlcXVpcmVkOiBmYWxzZSxcclxuICAgIG1hcmdpbjogbnVsbCxcclxuICAgIHNpemU6IG51bGxcclxuICB9KTtcclxuXHJcbiAgc2l6ZXMgPSB7XHJcbiAgICBtZWRpdW06IFwiMjQwcHhcIixcclxuICAgIGxhcmdlOiBcIjQ4MHB4XCIsXHJcbiAgICBmaWxsUGFyZW50OiBcIjEwMCVcIixcclxuICAgIGZpdENvbnRlbnQ6IFwidW5zZXRcIlxyXG4gIH07XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzKSB7fVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgICBpZiAodGhpcy50aGVtZSA9PT0gXCJkYXJrXCIpIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gZmFsc2U7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gdHJ1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IHRydWU7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgdGhpcy50aWNrSW50ZXJ2YWwgPSB0aGlzLnN0ZXAgPiAxID8gMSA6IDA7XHJcbiAgICBpZiAodGhpcy50aGVtZSA9PT0gXCJkYXJrXCIpIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gZmFsc2U7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gdHJ1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IHRydWU7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgICB0aGlzLmlzRGlzYWJsZWQgPSB0aGlzLmRpc2FibGVkO1xyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gIH1cclxuXHJcbiAgLyoqXHJcbiAgICogRXhlY3V0ZWQgd2hpbGUgIHNsaWRlciB2YWx1ZSBtb3ZlcyBvciB3aGVuIHVzZXIgcHJlc3MgYSBrZXkgaW4gaW5wdXRcclxuICAgKiAgQHBhcmFtICRldmVudFxyXG4gICAqL1xyXG4gIHB1YmxpYyB2YWx1ZUNoYW5nZWQoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIGxldCBuZXdWYWx1ZTtcclxuICAgIGlmICgkZXZlbnQudGFyZ2V0KSB7XHJcbiAgICAgIG5ld1ZhbHVlID0gJGV2ZW50LnRhcmdldC52YWx1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIG5ld1ZhbHVlID0gJGV2ZW50LnZhbHVlO1xyXG4gICAgfVxyXG5cclxuICAgIGlmIChuZXdWYWx1ZSA+IHRoaXMubWF4VmFsdWUpIHtcclxuICAgICAgbmV3VmFsdWUgPSB0aGlzLm1heFZhbHVlO1xyXG4gICAgfVxyXG4gICAgaWYgKG5ld1ZhbHVlIDwgdGhpcy5taW5WYWx1ZSkge1xyXG4gICAgICBuZXdWYWx1ZSA9IHRoaXMubWluVmFsdWU7XHJcbiAgICB9XHJcbiAgICB0aGlzLnZhbHVlID0gbmV3VmFsdWU7XHJcbiAgICB0aGlzLmlucHV0Lm5hdGl2ZUVsZW1lbnQudmFsdWUgPSBuZXdWYWx1ZTtcclxuICAgIHRoaXMudmFsdWVDaGFuZ2UuZW1pdChuZXdWYWx1ZSk7XHJcbiAgfVxyXG5cclxuICAvKipcclxuICAgKiAgRWV4ZWN1dGVkIG9uY2UgdGhlIHVzZXIgaGFzIGVuZGVkIGRyYWdnaW5nXHJcbiAgICogQHBhcmFtICRldmVudFxyXG4gICAqL1xyXG4gIHB1YmxpYyBtb3VzZVVwKCRldmVudCk6IHZvaWQge1xyXG4gICAgdGhpcy5kcmFnRW5kLmVtaXQodGhpcy52YWx1ZSB8fCB0aGlzLmlucHV0Lm5hdGl2ZUVsZW1lbnQudmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgLyoqXHJcbiAgICpFeGVjdXRlZCB3aGVuIGlucHV0IGxvc3QgdGhlIGZvY3VzXHJcbiAgICovXHJcbiAgcHVibGljIG9uQmx1cigkZXZlbnQpOiB2b2lkIHtcclxuICAgIHRoaXMuaW5wdXRCbHVyLmVtaXQoJGV2ZW50LnRhcmdldC52YWx1ZSk7XHJcbiAgfVxyXG5cclxuICBjYWxjdWxhdGVXaWR0aChpbnB1dHMpIHtcclxuICAgIGlmIChpbnB1dHMuc2l6ZSA9PT0gXCJmaWxsUGFyZW50XCIpIHtcclxuICAgICAgcmV0dXJuIHRoaXMudXRpbHMuY2FsY3VsYXRlV2lkdGgodGhpcy5zaXplcywgaW5wdXRzKTtcclxuICAgIH1cclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIHdpZHRoOiAke3RoaXMuc2l6ZXNbaW5wdXRzLnNpemVdfTtcclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG4gICAgICAke3RoaXMuY2FsY3VsYXRlV2lkdGgoaW5wdXRzKX1cclxuICAgICAgJHt0aGlzLnV0aWxzLmdldE1hcmdpbnMoaW5wdXRzLm1hcmdpbil9XHJcbiAgICAgICYuZGlzYWJsZWQge1xyXG4gICAgICAgIGN1cnNvcjogbm90LWFsbG93ZWQ7XHJcbiAgICAgICAgaW5wdXQge1xyXG4gICAgICAgICAgY3Vyc29yOiBub3QtYWxsb3dlZDtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgLmRpc2FibGVkLXNwYW4ge1xyXG4gICAgICAgIG9wYWNpdHk6IDAuNTQ7XHJcbiAgICAgIH1cclxuICAgICAgbWF0LXNsaWRlciB7XHJcbiAgICAgICAgZmxleC1ncm93OiAxO1xyXG5cclxuICAgICAgICAubWF0LXNsaWRlci10aWNrcy1jb250YWluZXIge1xyXG4gICAgICAgICAgaGVpZ2h0OiA0cHg7XHJcbiAgICAgICAgICB0b3A6IC0xcHg7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIC5tYXQtc2xpZGVyLXRyYWNrLXdyYXBwZXIsXHJcbiAgICAgICAgLm1hdC1zbGlkZXItdHJhY2stYmFja2dyb3VuZCxcclxuICAgICAgICAubWF0LXNsaWRlci13cmFwcGVyIHtcclxuICAgICAgICAgIGhlaWdodDogMXB4O1xyXG4gICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tbGlnaHRHcmV5KTtcclxuICAgICAgICB9XHJcbiAgICAgICAgLm1hdC1zbGlkZXItdHJhY2stYmFja2dyb3VuZCB7XHJcbiAgICAgICAgICBvcGFjaXR5OiAwLjU0O1xyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgJjpub3QoLm1hdC1zbGlkZXItZGlzYWJsZWQpIHtcclxuICAgICAgICAgICYubWF0LXNsaWRlci1zbGlkaW5nIHtcclxuICAgICAgICAgICAgLm1hdC1zbGlkZXItdGh1bWIge1xyXG4gICAgICAgICAgICAgIGN1cnNvcjogZ3JhYmJpbmc7XHJcbiAgICAgICAgICAgICAgdHJhbnNmb3JtOiBzY2FsZSgxKTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgJi5jZGstZm9jdXNlZDpub3QoLm1hdC1zbGlkZXItc2xpZGluZykge1xyXG4gICAgICAgICAgICAubWF0LXNsaWRlci10aHVtYiB7XHJcbiAgICAgICAgICAgICAgdHJhbnNmb3JtOiBzY2FsZSgwLjcpO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICAgIC5tYXQtc2xpZGVyLWZvY3VzLXJpbmcge1xyXG4gICAgICAgICAgICAgIHRyYW5zZm9ybTogc2NhbGUoMS40KTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgJi5tYXQtc2xpZGVyLWhhcy10aWNrcyB7XHJcbiAgICAgICAgICAgIC5tYXQtc2xpZGVyLXRpY2tzIHtcclxuICAgICAgICAgICAgICBvcGFjaXR5OiAxICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcblxyXG4gICAgICAgICYubWF0LXNsaWRlci1kaXNhYmxlZCB7XHJcbiAgICAgICAgICAubWF0LXNsaWRlci10aHVtYiB7XHJcbiAgICAgICAgICAgIHRyYW5zZm9ybTogc2NhbGUoMC43KSAhaW1wb3J0YW50O1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICBtYXQtZm9ybS1maWVsZCB7XHJcbiAgICAgICAgd2lkdGg6IDQycHg7XHJcbiAgICAgICAgbWFyZ2luLWxlZnQ6IDE1cHg7XHJcbiAgICAgICAgJi5tYXQtZm9ybS1maWVsZC1kaXNhYmxlZCB7XHJcbiAgICAgICAgICBvcGFjaXR5OiAwLjU0O1xyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgLm1hdC1mb3JtLWZpZWxkLWluZml4IHtcclxuICAgICAgICAgIHBhZGRpbmc6IDBweDtcclxuICAgICAgICAgIGJvcmRlci10b3Atd2lkdGg6IDBweDtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIHNwYW4sXHJcbiAgICAgIGlucHV0IHtcclxuICAgICAgICBmb250LXNpemU6IDE2cHg7XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG59XHJcbiJdfQ==