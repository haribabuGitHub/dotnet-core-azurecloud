import { Component, Input, Output, EventEmitter, HostBinding, } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import { coerceBooleanProperty, coerceNumberProperty } from '@angular/cdk/coercion';
export class DxcSliderComponent {
    constructor(utils) {
        this.utils = utils;
        this.isDisabled = false;
        //Default values
        this.minValue = 0;
        this.maxValue = 100;
        this.step = 1;
        this._showLimitsValues = false;
        this._showInput = false;
        this.onDragEnd = new EventEmitter();
        this.onChange = new EventEmitter();
        this.inputMargin = { left: "medium", top: "xxsmall" };
        this.defaultInputs = new BehaviorSubject({
            minValue: 0,
            maxValue: 100,
            step: 1,
            showLimitsValues: false,
            showInput: false,
            value: 0,
            name: null,
            disabled: false,
            required: false,
            margin: null,
            size: null,
            tabIndexValue: 0,
        });
        this.sizes = {
            medium: "240px",
            large: "480px",
            fillParent: "100%",
            fitContent: "unset",
        };
    }
    get showLimitsValues() {
        return this._showLimitsValues;
    }
    set showLimitsValues(value) {
        this._showLimitsValues = coerceBooleanProperty(value);
    }
    get showInput() {
        return this._showInput;
    }
    set showInput(value) {
        this._showInput = coerceBooleanProperty(value);
    }
    get disabled() {
        return this._disabled;
    }
    set disabled(value) {
        this._disabled = coerceBooleanProperty(value);
    }
    get required() {
        return this._required;
    }
    set required(value) {
        this._required = coerceBooleanProperty(value);
    }
    get tabIndexValue() {
        return this._tabIndexValue;
    }
    set tabIndexValue(value) {
        this._tabIndexValue = coerceNumberProperty(value);
    }
    ngOnInit() {
        this.renderedValue = this.value;
        if (this.labelFormatCallback) {
            this.minValueLabel = this.labelFormatCallback(this.minValue).toString();
            this.maxValueLabel = this.labelFormatCallback(this.maxValue).toString();
        }
        else {
            this.minValueLabel = this.minValue;
            this.maxValueLabel = this.maxValue;
        }
        this.updateStyles(this.defaultInputs.getValue());
    }
    ngOnChanges(changes) {
        this.tickInterval = this.step > 1 ? 1 : 0;
        this.isDisabled = this.disabled;
        this.renderedValue = this.value;
        const inputs = Object.keys(changes).reduce((result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }, {});
        this.defaultInputs.next(Object.assign(Object.assign({}, this.defaultInputs.getValue()), inputs));
        this.updateStyles(this.defaultInputs.getValue());
    }
    updateStyles(inputs) {
        this.className = `${this.getDynamicStyle(inputs)}`;
        this.minValueClass = `${this.getMinLabelContainerClass()}`;
        this.maxValueClass = `${this.getMaxLabelContainerClass(inputs)}`;
    }
    /**
     * Executed while  slider value moves or when user press a key in input
     *  @param $event
     */
    valueChanged($event) {
        let newValue = ($event.target ? $event.target.value : $event.value) * 1;
        newValue = newValue < this.minValue ? this.minValue : newValue;
        newValue = newValue > this.maxValue ? this.maxValue : newValue;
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
     * @param $event
     */
    inputValueChanged($event) {
        let newValue = $event * 1;
        newValue = newValue < this.minValue ? this.minValue : newValue;
        newValue = newValue > this.maxValue ? this.maxValue : newValue;
        this.onChange.emit(newValue);
        if (this.value === undefined || this.value === null) {
            this.renderedValue = newValue;
        }
    }
    /**
     *  Eexecuted once the user has ended dragging
     * @param $event
     */
    mouseUp($event) {
        this.onDragEnd.emit(this.renderedValue);
    }
    calculateWidth(inputs) {
        if (inputs.size === "fillParent") {
            return this.utils.calculateWidth(this.sizes, inputs);
        }
        return css `
      width: ${this.sizes[inputs.size]};
    `;
    }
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
        }
        .mat-slider-focus-ring{
          background-color: transparent;
        }
        &:not(.mat-slider-disabled) {
          .mat-slider-track-fill {
            background-color: var(--slider-trackLine);
          }
          .mat-slider-thumb {
            background-color: var(--slider-thumbBackgroundColor);
            border-color: var(--slider-thumbBackgroundColor) !important;
          }
          .mat-slider-track-background {
            background-color: var(--slider-totalLine) !important;
          }
          .mat-slider-ticks {
            background-image: repeating-linear-gradient(
              to right,
              var(--slider-dotsBackgroundColor),
              var(--slider-dotsBackgroundColor) 4px 4px,
              transparent 2px,
              #e2141400
            );
            height: 4px;
          }
          &.mat-slider-sliding {
            .mat-slider-thumb {
              cursor: grabbing;
              transform: scale(1);
            }
          }
          &:focus:not(.mat-slider-sliding) {
            .mat-slider-thumb {
              transform: scale(0.7);
              outline: -webkit-focus-ring-color auto 1px;
              outline-color: var(--slider-focusColor);
              outline-offset: 3px;
            }
            .mat-slider-focus-ring {
              width: 0px;
              height: 0px;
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
            border-color: var(--slider-disabledThumbBackgroundColor) !important;
            background-color: var(--slider-disabledThumbBackgroundColor);
          }
          .mat-slider-track-background {
            background-color: var(--slider-disabledtotalLine) !important;
          }
          .mat-slider-track-fill {
            background-color: var(--slider-disabledTrackLine) !important;
          }
          .mat-slider-ticks {
            background-image: repeating-linear-gradient(
              to right,
              var(--slider-disabledDotsBackgroundColor),
              var(--slider-disabledDotsBackgroundColor) 4px 4px,
              transparent 2px,
              #e2141400
            );
            height: 4px;
          }
        }
      }
    `;
    }
    getMinLabelContainerClass() {
        return css `
      font-size: 16px;
      font-family: var(--fontFamily);
      margin-right: 15px;
    `;
    }
    getMaxLabelContainerClass(inputs) {
        return css `
      font-size: 16px;
      font-family: var(--fontFamily);
      margin-left: ${inputs.step === 1 ? "15px" : "20px"};
    `;
    }
}
DxcSliderComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-slider",
                template: "<span\r\n  [ngClass]=\"disabled ? 'disabled-span' : ''\"\r\n  *ngIf=\"showLimitsValues\"\r\n  [class]=\"minValueClass\"\r\n>\r\n  {{ minValueLabel }}</span\r\n>\r\n<mat-slider\r\n  disableRipple\r\n  [min]=\"minValue\"\r\n  [max]=\"maxValue\"\r\n  [step]=\"step\"\r\n  [value]=\"renderedValue\"\r\n  [tickInterval]=\"tickInterval\"\r\n  [disabled]=\"disabled\"\r\n  (input)=\"valueChanged($event)\"\r\n  (mouseup)=\"mouseUp($event)\"\r\n  [tabIndex]=\"tabIndexValue\"\r\n></mat-slider>\r\n<span\r\n  [ngClass]=\"disabled ? 'disabled-span' : ''\"\r\n  *ngIf=\"showLimitsValues\"\r\n  [class]=\"maxValueClass\"\r\n>\r\n  {{ maxValueLabel }}</span\r\n>\r\n<dxc-input-text\r\n  *ngIf=\"showInput\"\r\n  [value]=\"renderedValue\"\r\n  [name]=\"name\"\r\n  [disabled]=\"disabled\"\r\n  (onChange)=\"inputValueChanged($event)\"\r\n  [size]=\"'small'\"\r\n  [margin]=\"inputMargin\"\r\n  [tabIndexValue]=\"tabIndexValue\"\r\n></dxc-input-text>\r\n",
                providers: [CssUtils]
            },] }
];
DxcSliderComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcSliderComponent.propDecorators = {
    className: [{ type: HostBinding, args: ["class",] }],
    isDisabled: [{ type: HostBinding, args: ["class.disabled",] }],
    minValue: [{ type: Input }],
    maxValue: [{ type: Input }],
    step: [{ type: Input }],
    showLimitsValues: [{ type: Input }],
    showInput: [{ type: Input }],
    value: [{ type: Input }],
    name: [{ type: Input }],
    disabled: [{ type: Input }],
    required: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    labelFormatCallback: [{ type: Input }],
    tabIndexValue: [{ type: Input }],
    onDragEnd: [{ type: Output }],
    onChange: [{ type: Output }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXNsaWRlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290IjoiQzovUHJvamVjdC9Bc3N1cmVDbGFpbXNEZXYvQXNzdXJlQ2xhaW1zRGV2L25neC1hc3N1cmVhcHAvaGFsc3RhY2stYW5ndWxhci1tYXN0ZXIvcHJvamVjdHMvZHhjLW5neC1jZGsvc3JjLyIsInNvdXJjZXMiOlsibGliL2R4Yy1zbGlkZXIvZHhjLXNsaWRlci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUNMLFNBQVMsRUFDVCxLQUFLLEVBQ0wsTUFBTSxFQUNOLFlBQVksRUFDWixXQUFXLEdBSVosTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFDcEMsT0FBTyxFQUFFLHFCQUFxQixFQUFFLG9CQUFvQixFQUFFLE1BQU0sdUJBQXVCLENBQUM7QUFNcEYsTUFBTSxPQUFPLGtCQUFrQjtJQTJGN0IsWUFBb0IsS0FBZTtRQUFmLFVBQUssR0FBTCxLQUFLLENBQVU7UUF6RkosZUFBVSxHQUFZLEtBQUssQ0FBQztRQUUzRCxnQkFBZ0I7UUFDUCxhQUFRLEdBQVcsQ0FBQyxDQUFDO1FBQ3JCLGFBQVEsR0FBVyxHQUFHLENBQUM7UUFDdkIsU0FBSSxHQUFXLENBQUMsQ0FBQztRQVFsQixzQkFBaUIsR0FBRyxLQUFLLENBQUM7UUFTMUIsZUFBVSxHQUFHLEtBQUssQ0FBQztRQWdDakIsY0FBUyxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBQ3ZELGFBQVEsR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQU9oRSxnQkFBVyxHQUFHLEVBQUUsSUFBSSxFQUFFLFFBQVEsRUFBRSxHQUFHLEVBQUUsU0FBUyxFQUFFLENBQUM7UUFLakQsa0JBQWEsR0FBRyxJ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Q0wsS0FBSzsrQkFDTCxLQUFLO3dCQVNMLEtBQUs7b0JBU0wsS0FBSzttQkFDTCxLQUFLO3VCQUNMLEtBQUs7dUJBUUwsS0FBSztxQkFRTCxLQUFLO21CQUNMLEtBQUs7a0NBQ0wsS0FBSzs0QkFDTCxLQUFLO3dCQVNMLE1BQU07dUJBQ04sTUFBTSIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIElucHV0LFxyXG4gIE91dHB1dCxcclxuICBFdmVudEVtaXR0ZXIsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgT25DaGFuZ2VzLFxyXG4gIE9uSW5pdCxcclxuICBTaW1wbGVDaGFuZ2VzLFxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gXCJyeGpzXCI7XHJcbmltcG9ydCB7IENzc1V0aWxzIH0gZnJvbSBcIi4uL3V0aWxzXCI7XHJcbmltcG9ydCB7IGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSwgY29lcmNlTnVtYmVyUHJvcGVydHkgfSBmcm9tICdAYW5ndWxhci9jZGsvY29lcmNpb24nO1xyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtc2xpZGVyXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtc2xpZGVyLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHNdLFxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjU2xpZGVyQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0LCBPbkNoYW5nZXMge1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5kaXNhYmxlZFwiKSBpc0Rpc2FibGVkOiBib29sZWFuID0gZmFsc2U7XHJcblxyXG4gIC8vRGVmYXVsdCB2YWx1ZXNcclxuICBASW5wdXQoKSBtaW5WYWx1ZTogbnVtYmVyID0gMDtcclxuICBASW5wdXQoKSBtYXhWYWx1ZTogbnVtYmVyID0gMTAwO1xyXG4gIEBJbnB1dCgpIHN0ZXA6IG51bWJlciA9IDE7XHJcbiAgQElucHV0KClcclxuICBnZXQgc2hvd0xpbWl0c1ZhbHVlcygpOiBib29sZWFuIHtcclxuICAgIHJldHVybiB0aGlzLl9zaG93TGltaXRzVmFsdWVzO1xyXG4gIH1cclxuICBzZXQgc2hvd0xpbWl0c1ZhbHVlcyh2YWx1ZTogYm9vbGVhbikge1xyXG4gICAgdGhpcy5fc2hvd0xpbWl0c1ZhbHVlcyA9IGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX3Nob3dMaW1pdHNWYWx1ZXMgPSBmYWxzZTtcclxuXHJcbiAgQElucHV0KClcclxuICBnZXQgc2hvd0lucHV0KCk6IGJvb2xlYW4ge1xyXG4gICAgcmV0dXJuIHRoaXMuX3Nob3dJbnB1dDtcclxuICB9XHJcbiAgc2V0IHNob3dJbnB1dCh2YWx1ZTogYm9vbGVhbikge1xyXG4gICAgdGhpcy5fc2hvd0lucHV0ID0gY29lcmNlQm9vbGVhblByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfc2hvd0lucHV0ID0gZmFsc2U7XHJcblxyXG4gIEBJbnB1dCgpIHZhbHVlOiBudW1iZXI7XHJcbiAgQElucHV0KCkgbmFtZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IGRpc2FibGVkKCk6IGJvb2xlYW4ge1xyXG4gICAgcmV0dXJuIHRoaXMuX2Rpc2FibGVkO1xyXG4gIH1cclxuICBzZXQgZGlzYWJsZWQodmFsdWU6IGJvb2xlYW4pIHtcclxuICAgIHRoaXMuX2Rpc2FibGVkID0gY29lcmNlQm9vbGVhblByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfZGlzYWJsZWQ7XHJcbiAgQElucHV0KClcclxuICBnZXQgcmVxdWlyZWQoKTogYm9vbGVhbiB7XHJcbiAgICByZXR1cm4gdGhpcy5fcmVxdWlyZWQ7XHJcbiAgfVxyXG4gIHNldCByZXF1aXJlZCh2YWx1ZTogYm9vbGVhbikge1xyXG4gICAgdGhpcy5fcmVxdWlyZWQgPSBjb2VyY2VCb29sZWFuUHJvcGVydHkodmFsdWUpO1xyXG4gIH1cclxuICBwcml2YXRlIF9yZXF1aXJlZDtcclxuICBASW5wdXQoKSBtYXJnaW46IGFueTtcclxuICBASW5wdXQoKSBzaXplOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgbGFiZWxGb3JtYXRDYWxsYmFjazogKHZhbHVlOiBudW1iZXIpID0+IHN0cmluZyB8IG51bWJlcjtcclxuICBASW5wdXQoKVxyXG4gIGdldCB0YWJJbmRleFZhbHVlKCk6IG51bWJlciB7XHJcbiAgICByZXR1cm4gdGhpcy5fdGFiSW5kZXhWYWx1ZTtcclxuICB9XHJcbiAgc2V0IHRhYkluZGV4VmFsdWUodmFsdWU6IG51bWJlcikge1xyXG4gICAgdGhpcy5fdGFiSW5kZXhWYWx1ZSA9IGNvZXJjZU51bWJlclByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfdGFiSW5kZXhWYWx1ZTtcclxuXHJcbiAgQE91dHB1dCgpIG9uRHJhZ0VuZDogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgb25DaGFuZ2U6IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcblxyXG4gIHRpY2tJbnRlcnZhbDogYW55O1xyXG4gIHJlbmRlcmVkVmFsdWU6IG51bWJlcjtcclxuXHJcbiAgbWluVmFsdWVDbGFzczogYW55O1xyXG4gIG1heFZhbHVlQ2xhc3M6IGFueTtcclxuICBpbnB1dE1hcmdpbiA9IHsgbGVmdDogXCJtZWRpdW1cIiwgdG9wOiBcInh4c21hbGxcIiB9O1xyXG5cclxuICBtaW5WYWx1ZUxhYmVsOiBhbnk7XHJcbiAgbWF4VmFsdWVMYWJlbDogYW55O1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIG1pblZhbHVlOiAwLFxyXG4gICAgbWF4VmFsdWU6IDEwMCxcclxuICAgIHN0ZXA6IDEsXHJcbiAgICBzaG93TGltaXRzVmFsdWVzOiBmYWxzZSxcclxuICAgIHNob3dJbnB1dDogZmFsc2UsXHJcbiAgICB2YWx1ZTogMCxcclxuICAgIG5hbWU6IG51bGwsXHJcbiAgICBkaXNhYmxlZDogZmFsc2UsXHJcbiAgICByZXF1aXJlZDogZmFsc2UsXHJcbiAgICBtYXJnaW46IG51bGwsXHJcbiAgICBzaXplOiBudWxsLFxyXG4gICAgdGFiSW5kZXhWYWx1ZTogMCxcclxuICB9KTtcclxuXHJcbiAgc2l6ZXMgPSB7XHJcbiAgICBtZWRpdW06IFwiMjQwcHhcIixcclxuICAgIGxhcmdlOiBcIjQ4MHB4XCIsXHJcbiAgICBmaWxsUGFyZW50OiBcIjEwMCVcIixcclxuICAgIGZpdENvbnRlbnQ6IFwidW5zZXRcIixcclxuICB9O1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIHV0aWxzOiBDc3NVdGlscykge31cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLnJlbmRlcmVkVmFsdWUgPSB0aGlzLnZhbHVlO1xyXG4gICAgaWYgKHRoaXMubGFiZWxGb3JtYXRDYWxsYmFjaykge1xyXG4gICAgICB0aGlzLm1pblZhbHVlTGFiZWwgPSB0aGlzLmxhYmVsRm9ybWF0Q2FsbGJhY2sodGhpcy5taW5WYWx1ZSEpLnRvU3RyaW5nKCk7XHJcbiAgICAgIHRoaXMubWF4VmFsdWVMYWJlbCA9IHRoaXMubGFiZWxGb3JtYXRDYWxsYmFjayh0aGlzLm1heFZhbHVlISkudG9TdHJpbmcoKTtcclxuICAgIH1cclxuICAgIGVsc2V7XHJcbiAgICAgIHRoaXMubWluVmFsdWVMYWJlbCA9IHRoaXMubWluVmFsdWU7XHJcbiAgICAgIHRoaXMubWF4VmFsdWVMYWJlbCA9IHRoaXMubWF4VmFsdWU7XHJcbiAgICB9XHJcbiAgICB0aGlzLnVwZGF0ZVN0eWxlcyh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgdGhpcy50aWNrSW50ZXJ2YWwgPSB0aGlzLnN0ZXAgPiAxID8gMSA6IDA7XHJcbiAgICB0aGlzLmlzRGlzYWJsZWQgPSB0aGlzLmRpc2FibGVkO1xyXG4gICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gdGhpcy52YWx1ZTtcclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy51cGRhdGVTdHlsZXModGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSB1cGRhdGVTdHlsZXMoaW5wdXRzOiBhbnkpIHtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUoaW5wdXRzKX1gO1xyXG4gICAgdGhpcy5taW5WYWx1ZUNsYXNzID0gYCR7dGhpcy5nZXRNaW5MYWJlbENvbnRhaW5lckNsYXNzKCl9YDtcclxuICAgIHRoaXMubWF4VmFsdWVDbGFzcyA9IGAke3RoaXMuZ2V0TWF4TGFiZWxDb250YWluZXJDbGFzcyhpbnB1dHMpfWA7XHJcbiAgfVxyXG4gIC8qKlxyXG4gICAqIEV4ZWN1dGVkIHdoaWxlICBzbGlkZXIgdmFsdWUgbW92ZXMgb3Igd2hlbiB1c2VyIHByZXNzIGEga2V5IGluIGlucHV0XHJcbiAgICogIEBwYXJhbSAkZXZlbnRcclxuICAgKi9cclxuICBwdWJsaWMgdmFsdWVDaGFuZ2VkKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICBsZXQgbmV3VmFsdWUgPSAoJGV2ZW50LnRhcmdldCA/ICRldmVudC50YXJnZXQudmFsdWUgOiAkZXZlbnQudmFsdWUpICogMTtcclxuICAgIG5ld1ZhbHVlID0gbmV3VmFsdWUgPCB0aGlzLm1pblZhbHVlID8gdGhpcy5taW5WYWx1ZSA6IG5ld1ZhbHVlO1xyXG4gICAgbmV3VmFsdWUgPSBuZXdWYWx1ZSA+IHRoaXMubWF4VmFsdWUgPyB0aGlzLm1heFZhbHVlIDogbmV3VmFsdWU7XHJcblxyXG4gICAgdGhpcy5vbkNoYW5nZS5lbWl0KG5ld1ZhbHVlKTtcclxuICAgIGlmICh0aGlzLnZhbHVlID09PSB1bmRlZmluZWQgfHwgdGhpcy52YWx1ZSA9PT0gbnVsbCkge1xyXG4gICAgICB0aGlzLnJlbmRlcmVkVmFsdWUgPSBuZXdWYWx1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgICRldmVudC52YWx1ZSA9IHRoaXMucmVuZGVyZWRWYWx1ZTtcclxuICAgICAgJGV2ZW50LnNvdXJjZS5fdmFsdWUgPSB0aGlzLnJlbmRlcmVkVmFsdWU7XHJcbiAgICAgICRldmVudC5zb3VyY2UuX3BlcmNlbnQgPSB0aGlzLnJlbmRlcmVkVmFsdWUgLyAxMDA7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICAvKipcclxuICAgKiBjb250cm9sbGVkIGR4Yy1pbnB1dCBiZWhhdmlvdXJcclxuICAgKlxyXG4gICAqIEBwYXJhbSAkZXZlbnRcclxuICAgKi9cclxuICBwdWJsaWMgaW5wdXRWYWx1ZUNoYW5nZWQoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIGxldCBuZXdWYWx1ZSA9ICRldmVudCAqIDE7XHJcbiAgICBuZXdWYWx1ZSA9IG5ld1ZhbHVlIDwgdGhpcy5taW5WYWx1ZSA/IHRoaXMubWluVmFsdWUgOiBuZXdWYWx1ZTtcclxuICAgIG5ld1ZhbHVlID0gbmV3VmFsdWUgPiB0aGlzLm1heFZhbHVlID8gdGhpcy5tYXhWYWx1ZSA6IG5ld1ZhbHVlO1xyXG5cclxuICAgIHRoaXMub25DaGFuZ2UuZW1pdChuZXdWYWx1ZSk7XHJcbiAgICBpZiAodGhpcy52YWx1ZSA9PT0gdW5kZWZpbmVkIHx8IHRoaXMudmFsdWUgPT09IG51bGwpIHtcclxuICAgICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gbmV3VmFsdWU7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICAvKipcclxuICAgKiAgRWV4ZWN1dGVkIG9uY2UgdGhlIHVzZXIgaGFzIGVuZGVkIGRyYWdnaW5nXHJcbiAgICogQHBhcmFtICRldmVudFxyXG4gICAqL1xyXG4gIHB1YmxpYyBtb3VzZVVwKCRldmVudCk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkRyYWdFbmQuZW1pdCh0aGlzLnJlbmRlcmVkVmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgY2FsY3VsYXRlV2lkdGgoaW5wdXRzKSB7XHJcbiAgICBpZiAoaW5wdXRzLnNpemUgPT09IFwiZmlsbFBhcmVudFwiKSB7XHJcbiAgICAgIHJldHVybiB0aGlzLnV0aWxzLmNhbGN1bGF0ZVdpZHRoKHRoaXMuc2l6ZXMsIGlucHV0cyk7XHJcbiAgICB9XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICB3aWR0aDogJHt0aGlzLnNpemVzW2lucHV0cy5zaXplXX07XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgZ2V0RHluYW1pY1N0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgJHt0aGlzLmNhbGN1bGF0ZVdpZHRoKGlucHV0cyl9XHJcbiAgICAgICR7dGhpcy51dGlscy5nZXRNYXJnaW5zKGlucHV0cy5tYXJnaW4pfVxyXG4gICAgICAmLmRpc2FibGVkIHtcclxuICAgICAgICBjdXJzb3I6IG5vdC1hbGxvd2VkO1xyXG4gICAgICAgIGlucHV0IHtcclxuICAgICAgICAgIGN1cnNvcjogbm90LWFsbG93ZWQ7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIG1hdC1zbGlkZXIge1xyXG4gICAgICAgIGZsZXgtZ3JvdzogMTtcclxuICAgICAgICAubWF0LXNsaWRlci10aWNrcy1jb250YWluZXIge1xyXG4gICAgICAgICAgaGVpZ2h0OiA0cHg7XHJcbiAgICAgICAgICB0b3A6IC0xcHg7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIC5tYXQtc2xpZGVyLXRyYWNrLXdyYXBwZXIsXHJcbiAgICAgICAgLm1hdC1zbGlkZXItdHJhY2stYmFja2dyb3VuZCxcclxuICAgICAgICAubWF0LXNsaWRlci13cmFwcGVyIHtcclxuICAgICAgICAgIGhlaWdodDogMXB4O1xyXG4gICAgICAgIH1cclxuICAgICAgICAubWF0LXNsaWRlci1mb2N1cy1yaW5ne1xyXG4gICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdHJhbnNwYXJlbnQ7XHJcbiAgICAgICAgfVxyXG4gICAgICAgICY6bm90KC5tYXQtc2xpZGVyLWRpc2FibGVkKSB7XHJcbiAgICAgICAgICAubWF0LXNsaWRlci10cmFjay1maWxsIHtcclxuICAgICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tc2xpZGVyLXRyYWNrTGluZSk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICAubWF0LXNsaWRlci10aHVtYiB7XHJcbiAgICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLXNsaWRlci10aHVtYkJhY2tncm91bmRDb2xvcik7XHJcbiAgICAgICAgICAgIGJvcmRlci1jb2xvcjogdmFyKC0tc2xpZGVyLXRodW1iQmFja2dyb3VuZENvbG9yKSAhaW1wb3J0YW50O1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgLm1hdC1zbGlkZXItdHJhY2stYmFja2dyb3VuZCB7XHJcbiAgICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLXNsaWRlci10b3RhbExpbmUpICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICAubWF0LXNsaWRlci10aWNrcyB7XHJcbiAgICAgICAgICAgIGJhY2tncm91bmQtaW1hZ2U6IHJlcGVhdGluZy1saW5lYXItZ3JhZGllbnQoXHJcbiAgICAgICAgICAgICAgdG8gcmlnaHQsXHJcbiAgICAgICAgICAgICAgdmFyKC0tc2xpZGVyLWRvdHNCYWNrZ3JvdW5kQ29sb3IpLFxyXG4gICAgICAgICAgICAgIHZhcigtLXNsaWRlci1kb3RzQmFja2dyb3VuZENvbG9yKSA0cHggNHB4LFxyXG4gICAgICAgICAgICAgIHRyYW5zcGFyZW50IDJweCxcclxuICAgICAgICAgICAgICAjZTIxNDE0MDBcclxuICAgICAgICAgICAgKTtcclxuICAgICAgICAgICAgaGVpZ2h0OiA0cHg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICAmLm1hdC1zbGlkZXItc2xpZGluZyB7XHJcbiAgICAgICAgICAgIC5tYXQtc2xpZGVyLXRodW1iIHtcclxuICAgICAgICAgICAgICBjdXJzb3I6IGdyYWJiaW5nO1xyXG4gICAgICAgICAgICAgIHRyYW5zZm9ybTogc2NhbGUoMSk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH1cclxuICAgICAgICAgICY6Zm9jdXM6bm90KC5tYXQtc2xpZGVyLXNsaWRpbmcpIHtcclxuICAgICAgICAgICAgLm1hdC1zbGlkZXItdGh1bWIge1xyXG4gICAgICAgICAgICAgIHRyYW5zZm9ybTogc2NhbGUoMC43KTtcclxuICAgICAgICAgICAgICBvdXRsaW5lOiAtd2Via2l0LWZvY3VzLXJpbmctY29sb3IgYXV0byAxcHg7XHJcbiAgICAgICAgICAgICAgb3V0bGluZS1jb2xvcjogdmFyKC0tc2xpZGVyLWZvY3VzQ29sb3IpO1xyXG4gICAgICAgICAgICAgIG91dGxpbmUtb2Zmc2V0OiAzcHg7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgLm1hdC1zbGlkZXItZm9jdXMtcmluZyB7XHJcbiAgICAgICAgICAgICAgd2lkdGg6IDBweDtcclxuICAgICAgICAgICAgICBoZWlnaHQ6IDBweDtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgJi5tYXQtc2xpZGVyLWhhcy10aWNrcyB7XHJcbiAgICAgICAgICAgIC5tYXQtc2xpZGVyLXRpY2tzIHtcclxuICAgICAgICAgICAgICBvcGFjaXR5OiAxICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcblxyXG4gICAgICAgICYubWF0LXNsaWRlci1kaXNhYmxlZCB7XHJcbiAgICAgICAgICAubWF0LXNsaWRlci10aHVtYiB7XHJcbiAgICAgICAgICAgIHRyYW5zZm9ybTogc2NhbGUoMC43KSAhaW1wb3J0YW50O1xyXG4gICAgICAgICAgICBib3JkZXItY29sb3I6IHZhcigtLXNsaWRlci1kaXNhYmxlZFRodW1iQmFja2dyb3VuZENvbG9yKSAhaW1wb3J0YW50O1xyXG4gICAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1zbGlkZXItZGlzYWJsZWRUaHVtYkJhY2tncm91bmRDb2xvcik7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICAubWF0LXNsaWRlci10cmFjay1iYWNrZ3JvdW5kIHtcclxuICAgICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tc2xpZGVyLWRpc2FibGVkdG90YWxMaW5lKSAhaW1wb3J0YW50O1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgLm1hdC1zbGlkZXItdHJhY2stZmlsbCB7XHJcbiAgICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLXNsaWRlci1kaXNhYmxlZFRyYWNrTGluZSkgIWltcG9ydGFudDtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIC5tYXQtc2xpZGVyLXRpY2tzIHtcclxuICAgICAgICAgICAgYmFja2dyb3VuZC1pbWFnZTogcmVwZWF0aW5nLWxpbmVhci1ncmFkaWVudChcclxuICAgICAgICAgICAgICB0byByaWdodCxcclxuICAgICAgICAgICAgICB2YXIoLS1zbGlkZXItZGlzYWJsZWREb3RzQmFja2dyb3VuZENvbG9yKSxcclxuICAgICAgICAgICAgICB2YXIoLS1zbGlkZXItZGlzYWJsZWREb3RzQmFja2dyb3VuZENvbG9yKSA0cHggNHB4LFxyXG4gICAgICAgICAgICAgIHRyYW5zcGFyZW50IDJweCxcclxuICAgICAgICAgICAgICAjZTIxNDE0MDBcclxuICAgICAgICAgICAgKTtcclxuICAgICAgICAgICAgaGVpZ2h0OiA0cHg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgZ2V0TWluTGFiZWxDb250YWluZXJDbGFzcygpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIGZvbnQtc2l6ZTogMTZweDtcclxuICAgICAgZm9udC1mYW1pbHk6IHZhcigtLWZvbnRGYW1pbHkpO1xyXG4gICAgICBtYXJnaW4tcmlnaHQ6IDE1cHg7XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgZ2V0TWF4TGFiZWxDb250YWluZXJDbGFzcyhpbnB1dHM6IGFueSkge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgZm9udC1zaXplOiAxNnB4O1xyXG4gICAgICBmb250LWZhbWlseTogdmFyKC0tZm9udEZhbWlseSk7XHJcbiAgICAgIG1hcmdpbi1sZWZ0OiAke2lucHV0cy5zdGVwID09PSAxID8gXCIxNXB4XCIgOiBcIjIwcHhcIn07XHJcbiAgICBgO1xyXG4gIH1cclxufVxyXG4iXX0=