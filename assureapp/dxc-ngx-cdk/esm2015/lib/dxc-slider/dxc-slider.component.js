/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-slider/dxc-slider.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, Output, EventEmitter, HostBinding } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import { coerceBooleanProperty } from '@angular/cdk/coercion';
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
        this._showLimitsValues = false;
        this._showInput = false;
        this.theme = "light";
        this.onDragEnd = new EventEmitter();
        this.onChange = new EventEmitter();
        this.inputMargin = { left: 'medium', top: 'xxsmall' };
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
    get showLimitsValues() { return this._showLimitsValues; }
    /**
     * @param {?} value
     * @return {?}
     */
    set showLimitsValues(value) {
        this._showLimitsValues = coerceBooleanProperty(value);
    }
    /**
     * @return {?}
     */
    get showInput() { return this._showInput; }
    /**
     * @param {?} value
     * @return {?}
     */
    set showInput(value) {
        this._showInput = coerceBooleanProperty(value);
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.renderedValue = this.value;
        this.updateStyles(this.defaultInputs.getValue());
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
        this.renderedValue = this.value;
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
        this.updateStyles(this.defaultInputs.getValue());
    }
    /**
     * @private
     * @param {?} inputs
     * @return {?}
     */
    updateStyles(inputs) {
        this.className = `${this.getDynamicStyle(inputs)}`;
        this.minValueClass = `${this.getMinLabelContainerClass()}`;
        this.maxValueClass = `${this.getMaxLabelContainerClass(inputs)}`;
    }
    /**
     * Executed while  slider value moves or when user press a key in input
     * @param {?} $event
     * @return {?}
     */
    valueChanged($event) {
        /** @type {?} */
        let newValue = ($event.target ? $event.target.value : $event.value) * 1;
        newValue = (newValue < this.minValue ? this.minValue : newValue);
        newValue = (newValue > this.maxValue ? this.maxValue : newValue);
        this.onChange.emit(newValue);
        if (this.value === undefined || this.value === null) {
            this.renderedValue = newValue;
        }
        else {
            $event.value = this.renderedValue;
            $event.source._value = this.renderedValue;
            $event.source._percent = this.renderedValue / 100;
        }
    }
    /**
     * controlled dxc-input behaviour
     *
     * @param {?} $event
     * @return {?}
     */
    inputValueChanged($event) {
        /** @type {?} */
        let newValue = $event * 1;
        newValue = (newValue < this.minValue ? this.minValue : newValue);
        newValue = (newValue > this.maxValue ? this.maxValue : newValue);
        this.onChange.emit(newValue);
        if (this.value === undefined || this.value === null) {
            this.renderedValue = newValue;
        }
    }
    /**
     *  Eexecuted once the user has ended dragging
     * @param {?} $event
     * @return {?}
     */
    mouseUp($event) {
        this.onDragEnd.emit(this.renderedValue);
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
          background-color: var(--lightGrey, #D9D9D9);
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

    `;
    }
    /**
     * @return {?}
     */
    getMinLabelContainerClass() {
        return css `    
      font-size: 16px;
      margin-right: 15px;
    `;
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getMaxLabelContainerClass(inputs) {
        return css `    
      font-size: 16px;
      margin-left: ${inputs.step === 1 ? "15px" : "20px"};
    `;
    }
}
DxcSliderComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-slider",
                template: "<span [ngClass]= \"disabled ? 'disabled-span' : ''\" *ngIf=\"showLimitsValues\" [class]=\"minValueClass\"> {{ minValue }}</span>\r\n<mat-slider\r\n  [min]=\"minValue\"\r\n  [max]=\"maxValue\"\r\n  [step]=\"step\"\r\n  [value]=\"renderedValue\"\r\n  [tickInterval]=\"tickInterval\"\r\n  [disabled]=\"disabled\"\r\n  (input)=\"valueChanged($event)\"\r\n  (mouseup)=\"mouseUp($event)\"\r\n></mat-slider>\r\n<span [ngClass]= \"disabled ? 'disabled-span' : ''\" *ngIf=\"showLimitsValues\" [class]=\"maxValueClass\"> {{ maxValue }}</span>\r\n<dxc-input-text *ngIf=\"showInput\"\r\n  [value]=\"renderedValue\"\r\n  [name]=\"name\"\r\n  [theme]=\"theme\"\r\n  [disabled]=\"disabled\"\r\n  (onChange)=\"inputValueChanged($event)\"\r\n  [size]=\"'small'\"\r\n  [margin]=\"inputMargin\"\r\n></dxc-input-text>\r\n\r\n\r\n",
                providers: [CssUtils],
                styles: [":host.dxc-light mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-track-fill{background-color:var(--black,#000)}:host.dxc-light mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-thumb{background-color:var(--black,#000)}:host.dxc-light mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-track-background{opacity:.54;background-color:var(--lightGrey,#d9d9d9)}:host.dxc-light mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-ticks{background-image:repeating-linear-gradient(to right,#000,#000 4px 4px,transparent 2px,#e2141400);height:4px}:host.dxc-light mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-wrapper{opacity:1;background-color:var(--lightGrey,#d9d9d9)}:host.dxc-light mat-slider:not(.mat-slider-disabled).mat-slider-sliding ::ng-deep .mat-slider-thumb{box-shadow:0 3px 3px 0 rgba(0,0,0,.16)}:host.dxc-light mat-slider:not(.mat-slider-disabled).cdk-focused:not(.mat-slider-sliding) ::ng-deep .mat-slider-focus-ring{opacity:.1;background-color:var(--darkGrey,#666)}:host.dxc-light mat-slider.mat-slider-disabled ::ng-deep .mat-slider-thumb{transform:scale(.7)!important;border-color:var(--lightGrey,#d9d9d9)!important;background-color:var(--lightGrey,#d9d9d9)}", ":host.dxc-dark mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-ticks{background-image:repeating-linear-gradient(to right,#fff,rgba(255,255,255,.7) 4px,transparent 0,transparent);height:4px}:host.dxc-dark mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-thumb,:host.dxc-dark mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-track-fill{border:none;background-color:var(--white,#fff)}:host.dxc-dark mat-slider:not(.mat-slider-disabled) ::ng-deep .mat-slider-track-background{background-color:var(--lightGrey,#d9d9d9);opacity:.54}:host.dxc-dark mat-slider.mat-slider-disabled ::ng-deep .mat-slider-thumb,:host.dxc-dark mat-slider.mat-slider-disabled ::ng-deep .mat-slider-wrapper{background-color:var(--darkGrey,#666);border:none}:host.dxc-dark mat-slider.cdk-focused:not(.mat-slider-sliding):not(.mat-slider-disabled) ::ng-deep .mat-slider-thumb{transform:scale(.7)}:host.dxc-dark mat-slider.cdk-focused:not(.mat-slider-sliding):not(.mat-slider-disabled) ::ng-deep .mat-slider-focus-ring{transform:scale(1.4);opacity:.3;background-color:var(--white,#fff)}:host.dxc-dark mat-slider.mat-slider-sliding ::ng-deep .mat-slider-thumb{background-color:var(--yellow,#ffed00);box-shadow:0 3px 3px 0 rgba(255,255,255,.2)}:host.dxc-dark input,:host.dxc-dark span{color:var(--white,#fff)}:host.dxc-dark mat-form-field ::ng-deep .mat-form-field-ripple,:host.dxc-dark mat-form-field ::ng-deep .mat-form-field-underline{background-color:var(--white,#fff)}"]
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
    theme: [{ type: Input }],
    value: [{ type: Input }],
    name: [{ type: Input }],
    disabled: [{ type: Input }],
    required: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    onDragEnd: [{ type: Output }],
    onChange: [{ type: Output }]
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
    /**
     * @type {?}
     * @private
     */
    DxcSliderComponent.prototype._showLimitsValues;
    /**
     * @type {?}
     * @private
     */
    DxcSliderComponent.prototype._showInput;
    /** @type {?} */
    DxcSliderComponent.prototype.theme;
    /** @type {?} */
    DxcSliderComponent.prototype.value;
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
    DxcSliderComponent.prototype.onDragEnd;
    /** @type {?} */
    DxcSliderComponent.prototype.onChange;
    /** @type {?} */
    DxcSliderComponent.prototype.tickInterval;
    /** @type {?} */
    DxcSliderComponent.prototype.renderedValue;
    /** @type {?} */
    DxcSliderComponent.prototype.minValueClass;
    /** @type {?} */
    DxcSliderComponent.prototype.maxValueClass;
    /** @type {?} */
    DxcSliderComponent.prototype.inputMargin;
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXNsaWRlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXNsaWRlci9keGMtc2xpZGVyLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBQ1QsS0FBSyxFQUNMLE1BQU0sRUFDTixZQUFZLEVBQ1osV0FBVyxFQUlaLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUN2QyxPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sVUFBVSxDQUFDO0FBQ3BDLE9BQU8sRUFBRSxxQkFBcUIsRUFBRSxNQUFNLHVCQUF1QixDQUFDO0FBVzlELE1BQU0sT0FBTyxrQkFBa0I7Ozs7SUFpRTdCLFlBQW9CLEtBQWU7UUFBZixVQUFLLEdBQUwsS0FBSyxDQUFVO1FBL0RILFlBQU8sR0FBWSxJQUFJLENBQUM7UUFDekIsV0FBTSxHQUFZLEtBQUssQ0FBQztRQUN4QixlQUFVLEdBQVksS0FBSyxDQUFDOztRQUdsRCxhQUFRLEdBQVcsQ0FBQyxDQUFDO1FBQ3JCLGFBQVEsR0FBVyxHQUFHLENBQUM7UUFDdkIsU0FBSSxHQUFXLENBQUMsQ0FBQztRQU1sQixzQkFBaUIsR0FBRyxLQUFLLENBQUM7UUFPMUIsZUFBVSxHQUFHLEtBQUssQ0FBQztRQUVsQixVQUFLLEdBQVcsT0FBTyxDQUFDO1FBU3ZCLGNBQVMsR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUN2RCxhQUFRLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7UUFPaEUsZ0JBQVcsR0FBRSxFQUFDLElBQUksRUFBRSxRQUFRLEVBQUUsR0FBRyxFQUFDLFNBQVMsRUFBQyxDQUFDO1FBRTdDLGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMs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M0Isc0NBQTJCOztJQUMzQixvQ0FBcUI7O0lBQ3JCLGtDQUFzQjs7SUFFdEIsdUNBQWlFOztJQUNqRSxzQ0FBZ0U7O0lBRWhFLDBDQUFrQjs7SUFDbEIsMkNBQXNCOztJQUV0QiwyQ0FBbUI7O0lBQ25CLDJDQUFtQjs7SUFDbkIseUNBQTZDOztJQUU3QywyQ0FhRzs7SUFFSCxtQ0FLRTs7Ozs7SUFFVSxtQ0FBdUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBJbnB1dCxcclxuICBPdXRwdXQsXHJcbiAgRXZlbnRFbWl0dGVyLFxyXG4gIEhvc3RCaW5kaW5nLFxyXG4gIE9uQ2hhbmdlcyxcclxuICBPbkluaXQsXHJcbiAgU2ltcGxlQ2hhbmdlc1xyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gXCJyeGpzXCI7XHJcbmltcG9ydCB7IENzc1V0aWxzIH0gZnJvbSBcIi4uL3V0aWxzXCI7XHJcbmltcG9ydCB7IGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSB9IGZyb20gJ0Bhbmd1bGFyL2Nkay9jb2VyY2lvbic7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtc2xpZGVyXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtc2xpZGVyLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgc3R5bGVVcmxzOiBbXHJcbiAgICBcIi4vZHhjLWxpZ2h0LXNsaWRlci5zY3NzXCIsXHJcbiAgICBcIi4vZHhjLWRhcmstc2xpZGVyLnNjc3NcIlxyXG4gIF0sXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHNdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNTbGlkZXJDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQsIE9uQ2hhbmdlcyB7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgY2xhc3NOYW1lO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmR4Yy1saWdodFwiKSBpc0xpZ2h0OiBib29sZWFuID0gdHJ1ZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5keGMtZGFya1wiKSBpc0Rhcms6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5kaXNhYmxlZFwiKSBpc0Rpc2FibGVkOiBib29sZWFuID0gZmFsc2U7XHJcblxyXG4gIC8vRGVmYXVsdCB2YWx1ZXNcclxuICBASW5wdXQoKSBtaW5WYWx1ZTogbnVtYmVyID0gMDtcclxuICBASW5wdXQoKSBtYXhWYWx1ZTogbnVtYmVyID0gMTAwO1xyXG4gIEBJbnB1dCgpIHN0ZXA6IG51bWJlciA9IDE7XHJcbiAgQElucHV0KClcclxuICBnZXQgc2hvd0xpbWl0c1ZhbHVlcygpOiBib29sZWFuIHsgcmV0dXJuIHRoaXMuX3Nob3dMaW1pdHNWYWx1ZXM7IH1cclxuICBzZXQgc2hvd0xpbWl0c1ZhbHVlcyh2YWx1ZTogYm9vbGVhbikge1xyXG4gICAgdGhpcy5fc2hvd0xpbWl0c1ZhbHVlcyA9IGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX3Nob3dMaW1pdHNWYWx1ZXMgPSBmYWxzZTtcclxuXHJcbiAgQElucHV0KClcclxuICBnZXQgc2hvd0lucHV0KCk6IGJvb2xlYW4geyByZXR1cm4gdGhpcy5fc2hvd0lucHV0OyB9XHJcbiAgc2V0IHNob3dJbnB1dCh2YWx1ZTogYm9vbGVhbikge1xyXG4gICAgdGhpcy5fc2hvd0lucHV0ID0gY29lcmNlQm9vbGVhblByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfc2hvd0lucHV0ID0gZmFsc2U7XHJcblxyXG4gIEBJbnB1dCgpIHRoZW1lOiBzdHJpbmcgPSBcImxpZ2h0XCI7XHJcblxyXG4gIEBJbnB1dCgpIHZhbHVlOiBudW1iZXI7XHJcbiAgQElucHV0KCkgbmFtZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVkOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIHJlcXVpcmVkOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIG1hcmdpbjogYW55O1xyXG4gIEBJbnB1dCgpIHNpemU6IHN0cmluZztcclxuXHJcbiAgQE91dHB1dCgpIG9uRHJhZ0VuZDogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgb25DaGFuZ2U6IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcblxyXG4gIHRpY2tJbnRlcnZhbDogYW55O1xyXG4gIHJlbmRlcmVkVmFsdWU6IG51bWJlcjtcclxuICBcclxuICBtaW5WYWx1ZUNsYXNzOiBhbnk7XHJcbiAgbWF4VmFsdWVDbGFzczogYW55O1xyXG4gIGlucHV0TWFyZ2luPSB7bGVmdDogJ21lZGl1bScsIHRvcDoneHhzbWFsbCd9O1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIG1pblZhbHVlOiAwLFxyXG4gICAgbWF4VmFsdWU6IDEwMCxcclxuICAgIHN0ZXA6IDEsXHJcbiAgICBzaG93TGltaXRzVmFsdWVzOiBmYWxzZSxcclxuICAgIHNob3dJbnB1dDogZmFsc2UsXHJcbiAgICB2YWx1ZTogMCxcclxuICAgIHRoZW1lOiBcImxpZ2h0XCIsXHJcbiAgICBuYW1lOiBudWxsLFxyXG4gICAgZGlzYWJsZWQ6IGZhbHNlLFxyXG4gICAgcmVxdWlyZWQ6IGZhbHNlLFxyXG4gICAgbWFyZ2luOiBudWxsLFxyXG4gICAgc2l6ZTogbnVsbFxyXG4gIH0pO1xyXG5cclxuICBzaXplcyA9IHtcclxuICAgIG1lZGl1bTogXCIyNDBweFwiLFxyXG4gICAgbGFyZ2U6IFwiNDgwcHhcIixcclxuICAgIGZpbGxQYXJlbnQ6IFwiMTAwJVwiLFxyXG4gICAgZml0Q29udGVudDogXCJ1bnNldFwiXHJcbiAgfTtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSB1dGlsczogQ3NzVXRpbHMpIHt9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gdGhpcy52YWx1ZTtcclxuXHJcbiAgICB0aGlzLnVwZGF0ZVN0eWxlcyh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSk7XHJcbiAgICBpZiAodGhpcy50aGVtZSA9PT0gXCJkYXJrXCIpIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gZmFsc2U7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gdHJ1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IHRydWU7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgXHJcbiAgICB0aGlzLnRpY2tJbnRlcnZhbCA9IHRoaXMuc3RlcCA+IDEgPyAxIDogMDtcclxuICAgIGlmICh0aGlzLnRoZW1lID09PSBcImRhcmtcIikge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSBmYWxzZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSBmYWxzZTtcclxuICAgIH1cclxuICAgIHRoaXMuaXNEaXNhYmxlZCA9IHRoaXMuZGlzYWJsZWQ7XHJcbiAgICB0aGlzLnJlbmRlcmVkVmFsdWUgPSB0aGlzLnZhbHVlXHJcbiAgICBjb25zdCBpbnB1dHMgPSBPYmplY3Qua2V5cyhjaGFuZ2VzKS5yZWR1Y2UoKHJlc3VsdCwgaXRlbSkgPT4ge1xyXG4gICAgICByZXN1bHRbaXRlbV0gPSBjaGFuZ2VzW2l0ZW1dLmN1cnJlbnRWYWx1ZTtcclxuICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgIH0sIHt9KTtcclxuICAgIHRoaXMuZGVmYXVsdElucHV0cy5uZXh0KHsgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIC4uLmlucHV0cyB9KTtcclxuICAgIHRoaXMudXBkYXRlU3R5bGVzKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgdXBkYXRlU3R5bGVzKGlucHV0czogYW55KSB7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKGlucHV0cyl9YDtcclxuICAgIHRoaXMubWluVmFsdWVDbGFzcyA9IGAke3RoaXMuZ2V0TWluTGFiZWxDb250YWluZXJDbGFzcygpfWA7XHJcbiAgICB0aGlzLm1heFZhbHVlQ2xhc3MgPSBgJHt0aGlzLmdldE1heExhYmVsQ29udGFpbmVyQ2xhc3MoaW5wdXRzKX1gO1xyXG4gIH1cclxuICAvKipcclxuICAgKiBFeGVjdXRlZCB3aGlsZSAgc2xpZGVyIHZhbHVlIG1vdmVzIG9yIHdoZW4gdXNlciBwcmVzcyBhIGtleSBpbiBpbnB1dFxyXG4gICAqICBAcGFyYW0gJGV2ZW50XHJcbiAgICovXHJcbiAgcHVibGljIHZhbHVlQ2hhbmdlZCgkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgbGV0IG5ld1ZhbHVlID0gKCRldmVudC50YXJnZXQgPyAkZXZlbnQudGFyZ2V0LnZhbHVlIDogJGV2ZW50LnZhbHVlKSoxO1xyXG4gICAgbmV3VmFsdWUgPSAobmV3VmFsdWUgPCB0aGlzLm1pblZhbHVlID8gdGhpcy5taW5WYWx1ZSA6IG5ld1ZhbHVlKTtcclxuICAgIG5ld1ZhbHVlID0gKG5ld1ZhbHVlID4gdGhpcy5tYXhWYWx1ZSA/IHRoaXMubWF4VmFsdWUgOiBuZXdWYWx1ZSk7XHJcbiAgICAgICAgXHJcbiAgICB0aGlzLm9uQ2hhbmdlLmVtaXQobmV3VmFsdWUpO1xyXG4gICAgaWYgKHRoaXMudmFsdWUgPT09IHVuZGVmaW5lZCB8fCB0aGlzLnZhbHVlID09PSBudWxsKXtcclxuICAgICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gbmV3VmFsdWU7XHJcbiAgICB9ZWxzZXtcclxuICAgICAgJGV2ZW50LnZhbHVlID0gdGhpcy5yZW5kZXJlZFZhbHVlO1xyXG4gICAgICAkZXZlbnQuc291cmNlLl92YWx1ZT10aGlzLnJlbmRlcmVkVmFsdWU7XHJcbiAgICAgICRldmVudC5zb3VyY2UuX3BlcmNlbnQ9dGhpcy5yZW5kZXJlZFZhbHVlLzEwMDtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIC8qKlxyXG4gICAqIGNvbnRyb2xsZWQgZHhjLWlucHV0IGJlaGF2aW91clxyXG4gICAqIFxyXG4gICAqIEBwYXJhbSAkZXZlbnRcclxuICAgKi9cclxuICBwdWJsaWMgaW5wdXRWYWx1ZUNoYW5nZWQoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIGxldCBuZXdWYWx1ZSA9ICRldmVudCAqIDE7XHJcbiAgICBuZXdWYWx1ZSA9IChuZXdWYWx1ZSA8IHRoaXMubWluVmFsdWUgPyB0aGlzLm1pblZhbHVlIDogbmV3VmFsdWUpO1xyXG4gICAgbmV3VmFsdWUgPSAobmV3VmFsdWUgPiB0aGlzLm1heFZhbHVlID8gdGhpcy5tYXhWYWx1ZSA6IG5ld1ZhbHVlKTtcclxuICAgICAgICBcclxuICAgIHRoaXMub25DaGFuZ2UuZW1pdChuZXdWYWx1ZSk7XHJcbiAgICBpZiAodGhpcy52YWx1ZSA9PT0gdW5kZWZpbmVkIHx8IHRoaXMudmFsdWUgPT09IG51bGwpe1xyXG4gICAgICB0aGlzLnJlbmRlcmVkVmFsdWUgPSBuZXdWYWx1ZTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIC8qKlxyXG4gICAqICBFZXhlY3V0ZWQgb25jZSB0aGUgdXNlciBoYXMgZW5kZWQgZHJhZ2dpbmdcclxuICAgKiBAcGFyYW0gJGV2ZW50XHJcbiAgICovXHJcbiAgcHVibGljIG1vdXNlVXAoJGV2ZW50KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uRHJhZ0VuZC5lbWl0KHRoaXMucmVuZGVyZWRWYWx1ZSk7XHJcbiAgfVxyXG5cclxuICBjYWxjdWxhdGVXaWR0aChpbnB1dHMpIHtcclxuICAgIGlmIChpbnB1dHMuc2l6ZSA9PT0gXCJmaWxsUGFyZW50XCIpIHtcclxuICAgICAgcmV0dXJuIHRoaXMudXRpbHMuY2FsY3VsYXRlV2lkdGgodGhpcy5zaXplcywgaW5wdXRzKTtcclxuICAgIH1cclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIHdpZHRoOiAke3RoaXMuc2l6ZXNbaW5wdXRzLnNpemVdfTtcclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG4gICAgICAke3RoaXMuY2FsY3VsYXRlV2lkdGgoaW5wdXRzKX1cclxuICAgICAgJHt0aGlzLnV0aWxzLmdldE1hcmdpbnMoaW5wdXRzLm1hcmdpbil9XHJcbiAgICAgICYuZGlzYWJsZWQge1xyXG4gICAgICAgIGN1cnNvcjogbm90LWFsbG93ZWQ7XHJcbiAgICAgICAgaW5wdXQge1xyXG4gICAgICAgICAgY3Vyc29yOiBub3QtYWxsb3dlZDtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgLmRpc2FibGVkLXNwYW4ge1xyXG4gICAgICAgIG9wYWNpdHk6IDAuNTQ7XHJcbiAgICAgIH1cclxuICAgICAgbWF0LXNsaWRlciB7XHJcbiAgICAgICAgZmxleC1ncm93OiAxO1xyXG5cclxuICAgICAgICAubWF0LXNsaWRlci10aWNrcy1jb250YWluZXIge1xyXG4gICAgICAgICAgaGVpZ2h0OiA0cHg7XHJcbiAgICAgICAgICB0b3A6IC0xcHg7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIC5tYXQtc2xpZGVyLXRyYWNrLXdyYXBwZXIsXHJcbiAgICAgICAgLm1hdC1zbGlkZXItdHJhY2stYmFja2dyb3VuZCxcclxuICAgICAgICAubWF0LXNsaWRlci13cmFwcGVyIHtcclxuICAgICAgICAgIGhlaWdodDogMXB4O1xyXG4gICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tbGlnaHRHcmV5LCAjRDlEOUQ5KTtcclxuICAgICAgICB9XHJcbiAgICAgICAgLm1hdC1zbGlkZXItdHJhY2stYmFja2dyb3VuZCB7XHJcbiAgICAgICAgICBvcGFjaXR5OiAwLjU0O1xyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgJjpub3QoLm1hdC1zbGlkZXItZGlzYWJsZWQpIHtcclxuICAgICAgICAgICYubWF0LXNsaWRlci1zbGlkaW5nIHtcclxuICAgICAgICAgICAgLm1hdC1zbGlkZXItdGh1bWIge1xyXG4gICAgICAgICAgICAgIGN1cnNvcjogZ3JhYmJpbmc7XHJcbiAgICAgICAgICAgICAgdHJhbnNmb3JtOiBzY2FsZSgxKTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgJi5jZGstZm9jdXNlZDpub3QoLm1hdC1zbGlkZXItc2xpZGluZykge1xyXG4gICAgICAgICAgICAubWF0LXNsaWRlci10aHVtYiB7XHJcbiAgICAgICAgICAgICAgdHJhbnNmb3JtOiBzY2FsZSgwLjcpO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICAgIC5tYXQtc2xpZGVyLWZvY3VzLXJpbmcge1xyXG4gICAgICAgICAgICAgIHRyYW5zZm9ybTogc2NhbGUoMS40KTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgJi5tYXQtc2xpZGVyLWhhcy10aWNrcyB7XHJcbiAgICAgICAgICAgIC5tYXQtc2xpZGVyLXRpY2tzIHtcclxuICAgICAgICAgICAgICBvcGFjaXR5OiAxICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcblxyXG4gICAgICAgICYubWF0LXNsaWRlci1kaXNhYmxlZCB7XHJcbiAgICAgICAgICAubWF0LXNsaWRlci10aHVtYiB7XHJcbiAgICAgICAgICAgIHRyYW5zZm9ybTogc2NhbGUoMC43KSAhaW1wb3J0YW50O1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG5cclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBnZXRNaW5MYWJlbENvbnRhaW5lckNsYXNzKCkgeyBcclxuICAgIHJldHVybiBjc3NgICAgIFxyXG4gICAgICBmb250LXNpemU6IDE2cHg7XHJcbiAgICAgIG1hcmdpbi1yaWdodDogMTVweDtcclxuICAgIGA7fVxyXG5cclxuICBnZXRNYXhMYWJlbENvbnRhaW5lckNsYXNzKGlucHV0czogYW55KSB7IFxyXG4gICAgcmV0dXJuIGNzc2AgICAgXHJcbiAgICAgIGZvbnQtc2l6ZTogMTZweDtcclxuICAgICAgbWFyZ2luLWxlZnQ6ICR7aW5wdXRzLnN0ZXAgPT09IDEgPyBcIjE1cHhcIiA6IFwiMjBweFwifTtcclxuICAgIGA7fVxyXG4gICAgXHJcbn1cclxuIl19