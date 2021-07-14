import { Component, HostBinding, Input, Output, EventEmitter, ViewChild, forwardRef } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../scss/utils";
import { ElementRef } from '@angular/core';
import { FormControl, NG_VALUE_ACCESSOR } from '@angular/forms';
import { css } from "emotion";
export class DxcNumberComponent {
    constructor(utils) {
        this.utils = utils;
        this.theme = "light";
        this.disabled = false;
        this.required = false;
        this.multiline = false;
        this.invalid = false;
        this.allowVisibility = false;
        this.minValue = 0;
        this.maxValue = -1;
        this.decimalPlace = 0;
        this.allowDecimal = false;
        this.onClickSuffix = new EventEmitter();
        this.onClickPrefix = new EventEmitter();
        this.onChange = new EventEmitter();
        this.onBlur = new EventEmitter();
        this.renderedValue = '';
        this.selectionStart = 0;
        this.selectionEnd = 0;
        this.clicked = false;
        this.type = 'text';
        this.sizes = {
            small: "42px",
            medium: "240px",
            large: "480px",
            fillParent: "100%"
        };
        this.defaultInputs = new BehaviorSubject({
            prefix: null,
            suffix: null,
            prefixIconSrc: null,
            suffixIconSrc: null,
            theme: "light",
            disabled: false,
            required: false,
            multiline: false,
            invalid: false,
            label: null,
            assistiveText: null,
            placeholder: null,
            name: null,
            value: null,
            margin: null,
            size: "medium"
        });
        this.formControl = new FormControl();
        this.matcher = new InvalidStateMatcher();
        this.onTouched = () => { };
        this.onChangeRegister = (val) => { };
    }
    ngOnInit() {
        this.renderedValue = formatNumber(this.minValue, this.maxValue, this.allowDecimal, this.decimalPlace, this.value || '');
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    ngAfterViewChecked() {
        if (this._valueChangeTrack) {
            this._valueChangeTrack = false;
            this.multiline ? this.setCursorSelection(this.multiInput) : this.setCursorSelection(this.singleInput);
        }
    }
    writeValue(val) {
        this.value = formatNumber(this.minValue, this.maxValue, this.allowDecimal, this.decimalPlace, val);
        this.renderedValue = this.value;
    }
    registerOnChange(fn) {
        this.onChangeRegister = fn;
    }
    registerOnTouched(fn) {
        this.onTouched = fn;
    }
    setDisabledState(value) {
        this.defaultInputs.next(Object.assign(Object.assign({}, this.defaultInputs.getValue()), { disabled: value }));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        this._valueChangeTrack = true;
        this.disabled = value;
    }
    ngOnChanges(changes) {
        this.renderedValue = formatNumber(this.minValue, this.maxValue, this.allowDecimal, this.decimalPlace, this.value || '');
        this.label = this.label || '';
        this.matcher.setInvalid(this.invalid);
        const inputs = Object.keys(changes).reduce((result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }, {});
        this.defaultInputs.next(Object.assign(Object.assign({}, this.defaultInputs.getValue()), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        this._valueChangeTrack = true;
        this.onChangeRegister(this.renderedValue);
    }
    onChanged($event) {
        this.clicked = false;
        this.renderedValue = $event.target.value;
        //$event.target.value = formatNumber(this.minValue, this.maxValue, this.allowDecimal, this.decimalPlace, $event.target.value)
        this.onChange.emit($event.target.value);
        this.renderedValue = $event.target.value;
        this.onChangeRegister(this.renderedValue);
    }
    /**
     * internal click event handler
     *
     * @param $event
     */
    onClickHandle($event) {
        this.clicked = true;
    }
    /**
     *Executed when input lost the focus
     */
    onBlurHandle($event) {
        this.renderedValue = this.allowDecimal ? parseFloat(this.renderedValue).toString() : parseInt(this.renderedValue).toString();
        //formatNumber(this.minValue, this.maxValue, this.allowDecimal, this.decimalPlace, this.renderedValue);
        this.onBlur.emit(this.renderedValue);
        this.onChangeRegister(this.renderedValue);
    }
    onClickSuffixHandler($event) {
        this.onClickSuffix.emit($event);
    }
    onClickPrefixHandler($event) {
        this.onClickPrefix.emit($event);
    }
    setCursorSelection(input) {
        if (!this.clicked && input) {
            // input.nativeElement.selectionStart = this.selectionStart;
            // input.nativeElement.selectionEnd = this.selectionEnd;
        }
    }
    calculateWidth(inputs) {
        if (inputs.size === "fillParent") {
            return this.utils.calculateWidth(this.sizes, inputs);
        }
        // return css`
        //   width: ${this.sizes[inputs.size]};
        // `;
    }
    getDynamicStyle(inputs) {
        return css `
      min-height: 34px;
      max-height: 74px;
      ${this.calculateWidth(inputs)}
      ${this.utils.getMargins(inputs.margin)}
      display: inline-flex;

      .prefixElement {
        margin-right: 12px;
      }
      .suffixElement {
        margin-left: 8px;
        margin-right: 8px;
      }

      textarea {
        min-height: 76px;
        max-height: 100px;
        ${this.utils.calculateMinWidth(this.sizes, inputs.margin)}
        max-width: 726px;
        &::-webkit-scrollbar {
          width: 3px;
        }
        &::-webkit-scrollbar-track {
          background-color: var(--lightGrey, #D9D9D9);
          border-radius: 3px;
        }
        &::-webkit-scrollbar-thumb {
          background-color: var(--darkGrey, #666666);
          border-radius: 3px;
        }
      }

      &.disabled {
        cursor: not-allowed;
      }
      .mat-form-field {
        line-height: unset;
        width: 100%;
        max-height: 74px;
        input {
          min-height: 22px;
          text-overflow: ellipsis;
        }
        img {
          width: 20px;
          height: 20px;
        }
        &.disabled {
          pointer-events: none;
        }
      }

      .mat-form-field {
        &.mat-form-field-should-float {
          .mat-form-field-infix {
            padding-bottom: 7px;
          }
          mat-label {
            font-size: 15px;
          }
        }

        .mat-form-field-label-wrapper {
          display: flex;
          .mat-form-field-label {
            flex-direction: row-reverse;
            justify-content: flex-end;
            display: flex;
          }
        }
        .mat-form-field-subscript-wrapper {
          margin-top: 6px;
        }

        .mat-form-field-infix {
          padding-top: 6px;
        }
      }

      .mat-form-field-flex {
        align-items: center;
        .mat-form-field-infix {
          border-top: unset;
        }
      }
    `;
    }
}
DxcNumberComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-number',
                template: "\r\n<mat-form-field [class.disabled]=\"disabled\" appearance=\"standard\">\r\n  <span\r\n    matPrefix\r\n    (click)=\"onClickPrefixHandler($event)\"\r\n    class=\"prefixElement\"\r\n    *ngIf=\"prefix && !prefixIconSrc\">\r\n    {{ prefix }}</span\r\n  >\r\n  <img\r\n    matPrefix\r\n    (click)=\"onClickPrefixHandler($event)\"\r\n    class=\"prefixElement\"\r\n    *ngIf=\"prefixIconSrc\"\r\n    src=\"{{ prefixIconSrc }}\"\r\n  />\r\n  <mat-label *ngIf=\"label\">{{ label }}</mat-label>\r\n  <input\r\n    *ngIf=\"!multiline\"\r\n    matInput\r\n    #dxcSingleInput\r\n    [value]=\"renderedValue\"\r\n    (input)=\"onChanged($event)\"\r\n    (blur)=\"onBlurHandle($event)\"\r\n    (click)=\"onClickHandle($event)\"\r\n    [required]=\"required\"\r\n    [name]=\"name\"\r\n    [type]=\"type\"\r\n    [errorStateMatcher]=\"matcher\"\r\n    [placeholder]=\"placeholder\"\r\n    [attr.allowDecimal]=\"allowDecimal\"\r\n    numbersOnly\r\n    />\r\n  <span\r\n    matSuffix\r\n    (click)=\"onClickSuffixHandler($event)\"\r\n    class=\"suffixElement\"\r\n    *ngIf=\"suffix && !suffixIconSrc\"\r\n    >{{ suffix }}</span\r\n  >\r\n  <img\r\n    matSuffix\r\n    (click)=\"onClickSuffixHandler($event)\"\r\n    class=\"suffixElement\"\r\n    *ngIf=\"suffixIconSrc\"\r\n    src=\"{{ suffixIconSrc }}\"\r\n  />\r\n  <mat-hint *ngIf=\"assistiveText\">{{ assistiveText }}</mat-hint>\r\n</mat-form-field>\r\n",
                providers: [CssUtils, {
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef(() => DxcNumberComponent),
                        multi: true
                    }],
                styles: [""]
            },] }
];
DxcNumberComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcNumberComponent.propDecorators = {
    className: [{ type: HostBinding, args: ["class",] }],
    prefix: [{ type: Input }],
    suffix: [{ type: Input }],
    prefixIconSrc: [{ type: Input }],
    suffixIconSrc: [{ type: Input }],
    theme: [{ type: Input }],
    disabled: [{ type: Input }],
    required: [{ type: Input }],
    multiline: [{ type: Input }],
    invalid: [{ type: Input }],
    label: [{ type: Input }],
    assistiveText: [{ type: Input }],
    name: [{ type: Input }],
    value: [{ type: Input }],
    placeholder: [{ type: Input }],
    allowVisibility: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    minValue: [{ type: Input }],
    maxValue: [{ type: Input }],
    decimalPlace: [{ type: Input }],
    allowDecimal: [{ type: Input }],
    onClickSuffix: [{ type: Output }],
    onClickPrefix: [{ type: Output }],
    onChange: [{ type: Output }],
    onBlur: [{ type: Output }],
    singleInput: [{ type: ViewChild, args: ['dxcSingleInput', { static: false },] }],
    multiInput: [{ type: ViewChild, args: ['dxcMultiInput', { static: false },] }]
};
/** Error when invalid control is dirty, touched, or submitted. */
class InvalidStateMatcher {
    isErrorState() {
        return this.invalid;
    }
    setInvalid(invalid) {
        this.invalid = invalid;
    }
}
function formatNumber(minValue, maxValue, allowdecimalvalue, decimalPlace, value) {
    let transformedInput;
    if (value) {
        if (allowdecimalvalue) {
            const valString = value.toString();
            transformedInput = parseFloat(valString.replace(/[^0-9\.]/g, ''));
        }
        else {
            const valString = value.toString();
            transformedInput = parseFloat(valString.replace(/[^0-9]/g, ''));
        }
        if (isNaN(transformedInput)) {
            transformedInput = 0;
        }
        if (maxValue && maxValue !== -1) {
            if (parseFloat(transformedInput) > parseFloat(maxValue)) {
                transformedInput = 0;
            }
        }
        if (transformedInput !== 0) {
            const transformedInputV = transformedInput.toString();
            transformedInput = parseFloat(transformedInputV.replace(/\b(?:0*(0\.\d+)|0+)/g, '$1'));
        }
        if (transformedInput === '')
            transformedInput = 0;
        return transformedInput;
    }
    else {
        return 0;
    }
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLW51bWJlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290IjoiQzovUHJvamVjdC9Bc3N1cmVDbGFpbXNEZXYvQXNzdXJlQ2xhaW1zRGV2L25neC1hc3N1cmVhcHAvaGFsc3RhY2stYW5ndWxhci1tYXN0ZXIvcHJvamVjdHMvZHhjLW5neC1jZGsvc3JjLyIsInNvdXJjZXMiOlsibGliL2R4Yy1udW1iZXIvZHhjLW51bWJlci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUNMLFNBQVMsRUFFVCxXQUFXLEVBQ1gsS0FBSyxFQUNMLE1BQU0sRUFDTixZQUFZLEVBR1osU0FBUyxFQUNULFVBQVUsRUFDWCxNQUFNLGVBQWUsQ0FBQztBQUV2QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDekMsT0FBTyxFQUFFLFVBQVUsRUFBNEIsTUFBTSxlQUFlLENBQUM7QUFDckUsT0FBTyxFQUFFLFdBQVcsRUFBRSxpQkFBaUIsRUFBd0IsTUFBTSxnQkFBZ0IsQ0FBQztBQUN0RixPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBWTlCLE1BQU0sT0FBTyxrQkFBa0I7SUF5RTdCLFlBQW9CLEtBQWU7UUFBZixVQUFLLEdBQUwsS0FBSyxDQUFVO1FBaEVuQixVQUFLLEdBQVcsT0FBTyxDQUFDO1FBQ3hCLGFBQVEsR0FBWSxLQUFLLENBQUM7UUFDMUIsYUFBUSxHQUFZLEtBQUssQ0FBQztRQUMxQixjQUFTLEdBQVksS0FBSyxDQUFDO1FBQzNCLFlBQU8sR0FBWSxLQUFLLENBQUM7UUFPekIsb0JBQWUsR0FBRyxLQUFLLENBQUM7UUFHL0IsYUFBUSxHQUFHLENBQUMsQ0FBQztRQUNiLGFBQVEsR0FBRyxDQUFDLENBQUMsQ0FBQztRQUNkLGlCQUFZLEdBQUcsQ0FBQyxDQUFDO1FBQ2pCLGlCQUFZLEdBQUcsS0FBSyxDQUFDO1FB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QUMsV0FBVyxFQUFFLEVBQUUsQ0FBQyxDQUFDLENBQUM7U0FDbkU7YUFBTTtZQUNMLE1BQU0sU0FBUyxHQUFHLEtBQUssQ0FBQyxRQUFRLEVBQUUsQ0FBQztZQUNuQyxnQkFBZ0IsR0FBRyxVQUFVLENBQUMsU0FBUyxDQUFDLE9BQU8sQ0FBQyxTQUFTLEVBQUUsRUFBRSxDQUFDLENBQUMsQ0FBQztTQUNqRTtRQUNELElBQUcsS0FBSyxDQUFDLGdCQUFnQixDQUFDLEVBQzFCO1lBQ0UsZ0JBQWdCLEdBQUcsQ0FBQyxDQUFDO1NBQ3RCO1FBRUQsSUFBSSxRQUFRLElBQUksUUFBUSxLQUFLLENBQUMsQ0FBQyxFQUFFO1lBQy9CLElBQUksVUFBVSxDQUFDLGdCQUFnQixDQUFDLEdBQUcsVUFBVSxDQUFDLFFBQVEsQ0FBQyxFQUFFO2dCQUN2RCxnQkFBZ0IsR0FBRyxDQUFDLENBQUM7YUFDdEI7U0FDRjtRQUdELElBQUksZ0JBQWdCLEtBQUssQ0FBQyxFQUFFO1lBQzFCLE1BQU0saUJBQWlCLEdBQUcsZ0JBQWdCLENBQUMsUUFBUSxFQUFFLENBQUM7WUFDdEQsZ0JBQWdCLEdBQUcsVUFBVSxDQUFDLGlCQUFpQixDQUFDLE9BQU8sQ0FBQyxzQkFBc0IsRUFBRSxJQUFJLENBQUMsQ0FBQyxDQUFDO1NBQ3hGO1FBRUQsSUFBSSxnQkFBZ0IsS0FBSyxFQUFFO1lBQ3pCLGdCQUFnQixHQUFHLENBQUMsQ0FBQztRQUV2QixPQUFPLGdCQUFnQixDQUFDO0tBQ3pCO1NBQ0k7UUFDSCxPQUFPLENBQUMsQ0FBQztLQUNWO0FBQ0gsQ0FBQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIE9uQ2hhbmdlcyxcclxuICBIb3N0QmluZGluZyxcclxuICBJbnB1dCxcclxuICBPdXRwdXQsXHJcbiAgRXZlbnRFbWl0dGVyLFxyXG4gIFNpbXBsZUNoYW5nZXMsXHJcbiAgQ2hhbmdlRGV0ZWN0aW9uU3RyYXRlZ3ksXHJcbiAgVmlld0NoaWxkLFxyXG4gIGZvcndhcmRSZWZcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBFcnJvclN0YXRlTWF0Y2hlciB9IGZyb20gXCJAYW5ndWxhci9tYXRlcmlhbC9jb3JlXCI7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gXCJyeGpzXCI7XHJcbmltcG9ydCB7IENzc1V0aWxzIH0gZnJvbSBcIi4uL3Njc3MvdXRpbHNcIjtcclxuaW1wb3J0IHsgRWxlbWVudFJlZiwgT25Jbml0LCBBZnRlclZpZXdDaGVja2VkIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IEZvcm1Db250cm9sLCBOR19WQUxVRV9BQ0NFU1NPUiwgQ29udHJvbFZhbHVlQWNjZXNzb3IgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1udW1iZXInLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9keGMtbnVtYmVyLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9keGMtbnVtYmVyLmNvbXBvbmVudC5zY3NzJ10sXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHMsIHtcclxuICAgIHByb3ZpZGU6IE5HX1ZBTFVFX0FDQ0VTU09SLFxyXG4gICAgdXNlRXhpc3Rpbmc6IGZvcndhcmRSZWYoKCkgPT4gRHhjTnVtYmVyQ29tcG9uZW50KSxcclxuICAgIG11bHRpOiB0cnVlXHJcbiAgfV1cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y051bWJlckNvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCwgQ29udHJvbFZhbHVlQWNjZXNzb3Ige1xyXG5cclxuICBASG9zdEJpbmRpbmcoXCJjbGFzc1wiKSBjbGFzc05hbWU7XHJcblxyXG4gIEBJbnB1dCgpIHB1YmxpYyBwcmVmaXg6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgc3VmZml4OiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIHByZWZpeEljb25TcmM6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgc3VmZml4SWNvblNyYzogc3RyaW5nO1xyXG5cclxuICBASW5wdXQoKSBwdWJsaWMgdGhlbWU6IHN0cmluZyA9IFwibGlnaHRcIjtcclxuICBASW5wdXQoKSBwdWJsaWMgZGlzYWJsZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBASW5wdXQoKSBwdWJsaWMgcmVxdWlyZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBASW5wdXQoKSBwdWJsaWMgbXVsdGlsaW5lOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQElucHV0KCkgcHVibGljIGludmFsaWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuXHJcbiAgQElucHV0KCkgcHVibGljIGxhYmVsOiBTdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIGFzc2lzdGl2ZVRleHQ6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgbmFtZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyB2YWx1ZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBwbGFjZWhvbGRlcjogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBhbGxvd1Zpc2liaWxpdHkgPSBmYWxzZTtcclxuICBASW5wdXQoKSBwdWJsaWMgbWFyZ2luOiBhbnk7XHJcbiAgQElucHV0KCkgcHVibGljIHNpemU6IHN0cmluZztcclxuICBASW5wdXQoKSBtaW5WYWx1ZSA9IDA7XHJcbiAgQElucHV0KCkgbWF4VmFsdWUgPSAtMTtcclxuICBASW5wdXQoKSBkZWNpbWFsUGxhY2UgPSAwO1xyXG4gIEBJbnB1dCgpIGFsbG93RGVjaW1hbCA9IGZhbHNlO1xyXG5cclxuICBAT3V0cHV0KCkgcHVibGljIG9uQ2xpY2tTdWZmaXg6IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIHB1YmxpYyBvbkNsaWNrUHJlZml4OiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBwdWJsaWMgb25DaGFuZ2U6IEV2ZW50RW1pdHRlcjxzdHJpbmc+ID0gbmV3IEV2ZW50RW1pdHRlcjxzdHJpbmc+KCk7XHJcbiAgQE91dHB1dCgpIHB1YmxpYyBvbkJsdXI6IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcblxyXG4gIHJlbmRlcmVkVmFsdWUgPSAnJztcclxuICBwcml2YXRlIF92YWx1ZUNoYW5nZVRyYWNrOiBib29sZWFuO1xyXG5cclxuICBAVmlld0NoaWxkKCdkeGNTaW5nbGVJbnB1dCcsIHsgc3RhdGljOiBmYWxzZSB9KSBzaW5nbGVJbnB1dDogRWxlbWVudFJlZjtcclxuICBAVmlld0NoaWxkKCdkeGNNdWx0aUlucHV0JywgeyBzdGF0aWM6IGZhbHNlIH0pIG11bHRpSW5wdXQ6IEVsZW1lbnRSZWY7XHJcblxyXG4gIHNlbGVjdGlvblN0YXJ0OiBudW1iZXIgPSAwO1xyXG4gIHNlbGVjdGlvbkVuZDogbnVtYmVyID0gMDtcclxuICBjbGlja2VkOiBib29sZWFuID0gZmFsc2U7XHJcbiAgdHlwZSA9ICd0ZXh0JztcclxuXHJcbiAgc2l6ZXMgPSB7XHJcbiAgICBzbWFsbDogXCI0MnB4XCIsXHJcbiAgICBtZWRpdW06IFwiMjQwcHhcIixcclxuICAgIGxhcmdlOiBcIjQ4MHB4XCIsXHJcbiAgICBmaWxsUGFyZW50OiBcIjEwMCVcIlxyXG4gIH07XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgcHJlZml4OiBudWxsLFxyXG4gICAgc3VmZml4OiBudWxsLFxyXG4gICAgcHJlZml4SWNvblNyYzogbnVsbCxcclxuICAgIHN1ZmZpeEljb25TcmM6IG51bGwsXHJcbiAgICB0aGVtZTogXCJsaWdodFwiLFxyXG4gICAgZGlzYWJsZWQ6IGZhbHNlLFxyXG4gICAgcmVxdWlyZWQ6IGZhbHNlLFxyXG4gICAgbXVsdGlsaW5lOiBmYWxzZSxcclxuICAgIGludmFsaWQ6IGZhbHNlLFxyXG4gICAgbGFiZWw6IG51bGwsXHJcbiAgICBhc3Npc3RpdmVUZXh0OiBudWxsLFxyXG4gICAgcGxhY2Vob2xkZXI6IG51bGwsXHJcbiAgICBuYW1lOiBudWxsLFxyXG4gICAgdmFsdWU6IG51bGwsXHJcbiAgICBtYXJnaW46IG51bGwsXHJcbiAgICBzaXplOiBcIm1lZGl1bVwiXHJcbiAgfSk7XHJcblxyXG4gIHB1YmxpYyBmb3JtQ29udHJvbCA9IG5ldyBGb3JtQ29udHJvbCgpO1xyXG4gIHB1YmxpYyBtYXRjaGVyID0gbmV3IEludmFsaWRTdGF0ZU1hdGNoZXIoKTtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSB1dGlsczogQ3NzVXRpbHMpIHtcclxuICB9XHJcbiAgcHVibGljIG9uVG91Y2hlZDogKCkgPT4gdm9pZCA9ICgpID0+IHsgfTtcclxuICBwdWJsaWMgb25DaGFuZ2VSZWdpc3RlciA9ICh2YWwpID0+IHsgfTtcclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLnJlbmRlcmVkVmFsdWUgPSBmb3JtYXROdW1iZXIodGhpcy5taW5WYWx1ZSwgdGhpcy5tYXhWYWx1ZSwgdGhpcy5hbGxvd0RlY2ltYWwsIHRoaXMuZGVjaW1hbFBsYWNlLCB0aGlzLnZhbHVlIHx8ICcnKVxyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIG5nQWZ0ZXJWaWV3Q2hlY2tlZCgpOiB2b2lkIHtcclxuICAgIGlmICh0aGlzLl92YWx1ZUNoYW5nZVRyYWNrKSB7XHJcbiAgICAgIHRoaXMuX3ZhbHVlQ2hhbmdlVHJhY2sgPSBmYWxzZTtcclxuICAgICAgdGhpcy5tdWx0aWxpbmUgPyB0aGlzLnNldEN1cnNvclNlbGVjdGlvbih0aGlzLm11bHRpSW5wdXQpIDogdGhpcy5zZXRDdXJzb3JTZWxlY3Rpb24odGhpcy5zaW5nbGVJbnB1dCk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuXHJcbiAgd3JpdGVWYWx1ZSh2YWw6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy52YWx1ZSA9IGZvcm1hdE51bWJlcih0aGlzLm1pblZhbHVlLCB0aGlzLm1heFZhbHVlLCB0aGlzLmFsbG93RGVjaW1hbCwgdGhpcy5kZWNpbWFsUGxhY2UsIHZhbCk7XHJcbiAgICB0aGlzLnJlbmRlcmVkVmFsdWUgPSB0aGlzLnZhbHVlO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPbkNoYW5nZShmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIgPSBmbjtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25Ub3VjaGVkKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25Ub3VjaGVkID0gZm47XHJcbiAgfVxyXG4gIFxyXG4gIHNldERpc2FibGVkU3RhdGUodmFsdWUpOiB2b2lkIHtcclxuICAgIHRoaXMuZGVmYXVsdElucHV0cy5uZXh0KHsgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIC4uLntkaXNhYmxlZDogdmFsdWV9IH0pO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICAgIHRoaXMuX3ZhbHVlQ2hhbmdlVHJhY2sgPSB0cnVlO1xyXG4gICAgdGhpcy5kaXNhYmxlZCA9IHZhbHVlO1xyXG4gIH1cclxuICBcclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gZm9ybWF0TnVtYmVyKHRoaXMubWluVmFsdWUsIHRoaXMubWF4VmFsdWUsIHRoaXMuYWxsb3dEZWNpbWFsLCB0aGlzLmRlY2ltYWxQbGFjZSwgdGhpcy52YWx1ZSB8fCAnJylcclxuICAgIHRoaXMubGFiZWwgPSB0aGlzLmxhYmVsIHx8ICcnO1xyXG4gICAgdGhpcy5tYXRjaGVyLnNldEludmFsaWQodGhpcy5pbnZhbGlkKTtcclxuXHJcbiAgICBjb25zdCBpbnB1dHMgPSBPYmplY3Qua2V5cyhjaGFuZ2VzKS5yZWR1Y2UoKHJlc3VsdCwgaXRlbSkgPT4ge1xyXG4gICAgICByZXN1bHRbaXRlbV0gPSBjaGFuZ2VzW2l0ZW1dLmN1cnJlbnRWYWx1ZTtcclxuICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgIH0sIHt9KTtcclxuXHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gICAgdGhpcy5fdmFsdWVDaGFuZ2VUcmFjayA9IHRydWU7XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIodGhpcy5yZW5kZXJlZFZhbHVlKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkNoYW5nZWQoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMuY2xpY2tlZCA9IGZhbHNlO1xyXG4gICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gJGV2ZW50LnRhcmdldC52YWx1ZTtcclxuICAgIC8vJGV2ZW50LnRhcmdldC52YWx1ZSA9IGZvcm1hdE51bWJlcih0aGlzLm1pblZhbHVlLCB0aGlzLm1heFZhbHVlLCB0aGlzLmFsbG93RGVjaW1hbCwgdGhpcy5kZWNpbWFsUGxhY2UsICRldmVudC50YXJnZXQudmFsdWUpXHJcbiAgICB0aGlzLm9uQ2hhbmdlLmVtaXQoJGV2ZW50LnRhcmdldC52YWx1ZSk7XHJcbiAgICB0aGlzLnJlbmRlcmVkVmFsdWUgPSAkZXZlbnQudGFyZ2V0LnZhbHVlO1xyXG4gICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHRoaXMucmVuZGVyZWRWYWx1ZSk7XHJcbiAgfVxyXG5cclxuICAvKipcclxuICAgKiBpbnRlcm5hbCBjbGljayBldmVudCBoYW5kbGVyXHJcbiAgICpcclxuICAgKiBAcGFyYW0gJGV2ZW50XHJcbiAgICovXHJcbiAgcHVibGljIG9uQ2xpY2tIYW5kbGUoJGV2ZW50KTogdm9pZCB7XHJcbiAgICB0aGlzLmNsaWNrZWQgPSB0cnVlO1xyXG4gIH1cclxuXHJcbiAgLyoqXHJcbiAgICpFeGVjdXRlZCB3aGVuIGlucHV0IGxvc3QgdGhlIGZvY3VzXHJcbiAgICovXHJcbiAgcHVibGljIG9uQmx1ckhhbmRsZSgkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gdGhpcy5hbGxvd0RlY2ltYWwgPyBwYXJzZUZsb2F0KHRoaXMucmVuZGVyZWRWYWx1ZSkudG9TdHJpbmcoKSA6IHBhcnNlSW50KHRoaXMucmVuZGVyZWRWYWx1ZSkudG9TdHJpbmcoKTtcclxuICAgIC8vZm9ybWF0TnVtYmVyKHRoaXMubWluVmFsdWUsIHRoaXMubWF4VmFsdWUsIHRoaXMuYWxsb3dEZWNpbWFsLCB0aGlzLmRlY2ltYWxQbGFjZSwgdGhpcy5yZW5kZXJlZFZhbHVlKTtcclxuICAgIHRoaXMub25CbHVyLmVtaXQodGhpcy5yZW5kZXJlZFZhbHVlKTtcclxuICAgIHRoaXMub25DaGFuZ2VSZWdpc3Rlcih0aGlzLnJlbmRlcmVkVmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uQ2xpY2tTdWZmaXhIYW5kbGVyKCRldmVudCk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNsaWNrU3VmZml4LmVtaXQoJGV2ZW50KTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkNsaWNrUHJlZml4SGFuZGxlcigkZXZlbnQpOiB2b2lkIHtcclxuICAgIHRoaXMub25DbGlja1ByZWZpeC5lbWl0KCRldmVudCk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIHNldEN1cnNvclNlbGVjdGlvbihpbnB1dDogRWxlbWVudFJlZikge1xyXG4gICAgaWYgKCF0aGlzLmNsaWNrZWQgJiYgaW5wdXQpIHtcclxuICAgICAgLy8gaW5wdXQubmF0aXZlRWxlbWVudC5zZWxlY3Rpb25TdGFydCA9IHRoaXMuc2VsZWN0aW9uU3RhcnQ7XHJcbiAgICAgIC8vIGlucHV0Lm5hdGl2ZUVsZW1lbnQuc2VsZWN0aW9uRW5kID0gdGhpcy5zZWxlY3Rpb25FbmQ7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBjYWxjdWxhdGVXaWR0aChpbnB1dHMpIHtcclxuICAgIGlmIChpbnB1dHMuc2l6ZSA9PT0gXCJmaWxsUGFyZW50XCIpIHtcclxuICAgICAgcmV0dXJuIHRoaXMudXRpbHMuY2FsY3VsYXRlV2lkdGgodGhpcy5zaXplcywgaW5wdXRzKTtcclxuICAgIH1cclxuICAgIC8vIHJldHVybiBjc3NgXHJcbiAgICAvLyAgIHdpZHRoOiAke3RoaXMuc2l6ZXNbaW5wdXRzLnNpemVdfTtcclxuICAgIC8vIGA7XHJcbiAgfVxyXG5cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBtaW4taGVpZ2h0OiAzNHB4O1xyXG4gICAgICBtYXgtaGVpZ2h0OiA3NHB4O1xyXG4gICAgICAke3RoaXMuY2FsY3VsYXRlV2lkdGgoaW5wdXRzKX1cclxuICAgICAgJHt0aGlzLnV0aWxzLmdldE1hcmdpbnMoaW5wdXRzLm1hcmdpbil9XHJcbiAgICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG5cclxuICAgICAgLnByZWZpeEVsZW1lbnQge1xyXG4gICAgICAgIG1hcmdpbi1yaWdodDogMTJweDtcclxuICAgICAgfVxyXG4gICAgICAuc3VmZml4RWxlbWVudCB7XHJcbiAgICAgICAgbWFyZ2luLWxlZnQ6IDhweDtcclxuICAgICAgICBtYXJnaW4tcmlnaHQ6IDhweDtcclxuICAgICAgfVxyXG5cclxuICAgICAgdGV4dGFyZWEge1xyXG4gICAgICAgIG1pbi1oZWlnaHQ6IDc2cHg7XHJcbiAgICAgICAgbWF4LWhlaWdodDogMTAwcHg7XHJcbiAgICAgICAgJHt0aGlzLnV0aWxzLmNhbGN1bGF0ZU1pbldpZHRoKHRoaXMuc2l6ZXMsIGlucHV0cy5tYXJnaW4pfVxyXG4gICAgICAgIG1heC13aWR0aDogNzI2cHg7XHJcbiAgICAgICAgJjo6LXdlYmtpdC1zY3JvbGxiYXIge1xyXG4gICAgICAgICAgd2lkdGg6IDNweDtcclxuICAgICAgICB9XHJcbiAgICAgICAgJjo6LXdlYmtpdC1zY3JvbGxiYXItdHJhY2sge1xyXG4gICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tbGlnaHRHcmV5LCAjRDlEOUQ5KTtcclxuICAgICAgICAgIGJvcmRlci1yYWRpdXM6IDNweDtcclxuICAgICAgICB9XHJcbiAgICAgICAgJjo6LXdlYmtpdC1zY3JvbGxiYXItdGh1bWIge1xyXG4gICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tZGFya0dyZXksICM2NjY2NjYpO1xyXG4gICAgICAgICAgYm9yZGVyLXJhZGl1czogM3B4O1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG5cclxuICAgICAgJi5kaXNhYmxlZCB7XHJcbiAgICAgICAgY3Vyc29yOiBub3QtYWxsb3dlZDtcclxuICAgICAgfVxyXG4gICAgICAubWF0LWZvcm0tZmllbGQge1xyXG4gICAgICAgIGxpbmUtaGVpZ2h0OiB1bnNldDtcclxuICAgICAgICB3aWR0aDogMTAwJTtcclxuICAgICAgICBtYXgtaGVpZ2h0OiA3NHB4O1xyXG4gICAgICAgIGlucHV0IHtcclxuICAgICAgICAgIG1pbi1oZWlnaHQ6IDIycHg7XHJcbiAgICAgICAgICB0ZXh0LW92ZXJmbG93OiBlbGxpcHNpcztcclxuICAgICAgICB9XHJcbiAgICAgICAgaW1nIHtcclxuICAgICAgICAgIHdpZHRoOiAyMHB4O1xyXG4gICAgICAgICAgaGVpZ2h0OiAyMHB4O1xyXG4gICAgICAgIH1cclxuICAgICAgICAmLmRpc2FibGVkIHtcclxuICAgICAgICAgIHBvaW50ZXItZXZlbnRzOiBub25lO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG5cclxuICAgICAgLm1hdC1mb3JtLWZpZWxkIHtcclxuICAgICAgICAmLm1hdC1mb3JtLWZpZWxkLXNob3VsZC1mbG9hdCB7XHJcbiAgICAgICAgICAubWF0LWZvcm0tZmllbGQtaW5maXgge1xyXG4gICAgICAgICAgICBwYWRkaW5nLWJvdHRvbTogN3B4O1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgbWF0LWxhYmVsIHtcclxuICAgICAgICAgICAgZm9udC1zaXplOiAxNXB4O1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgLm1hdC1mb3JtLWZpZWxkLWxhYmVsLXdyYXBwZXIge1xyXG4gICAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICAgIC5tYXQtZm9ybS1maWVsZC1sYWJlbCB7XHJcbiAgICAgICAgICAgIGZsZXgtZGlyZWN0aW9uOiByb3ctcmV2ZXJzZTtcclxuICAgICAgICAgICAganVzdGlmeS1jb250ZW50OiBmbGV4LWVuZDtcclxuICAgICAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgICAgLm1hdC1mb3JtLWZpZWxkLXN1YnNjcmlwdC13cmFwcGVyIHtcclxuICAgICAgICAgIG1hcmdpbi10b3A6IDZweDtcclxuICAgICAgICB9XHJcblxyXG4gICAgICAgIC5tYXQtZm9ybS1maWVsZC1pbmZpeCB7XHJcbiAgICAgICAgICBwYWRkaW5nLXRvcDogNnB4O1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG5cclxuICAgICAgLm1hdC1mb3JtLWZpZWxkLWZsZXgge1xyXG4gICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgICAgLm1hdC1mb3JtLWZpZWxkLWluZml4IHtcclxuICAgICAgICAgIGJvcmRlci10b3A6IHVuc2V0O1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcbn1cclxuXHJcbi8qKiBFcnJvciB3aGVuIGludmFsaWQgY29udHJvbCBpcyBkaXJ0eSwgdG91Y2hlZCwgb3Igc3VibWl0dGVkLiAqL1xyXG5jbGFzcyBJbnZhbGlkU3RhdGVNYXRjaGVyIGltcGxlbWVudHMgRXJyb3JTdGF0ZU1hdGNoZXIge1xyXG4gIHByaXZhdGUgaW52YWxpZDogYm9vbGVhbjtcclxuICBpc0Vycm9yU3RhdGUoKTogYm9vbGVhbiB7XHJcbiAgICByZXR1cm4gdGhpcy5pbnZhbGlkO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIHNldEludmFsaWQoaW52YWxpZDogYm9vbGVhbik6IHZvaWQge1xyXG4gICAgdGhpcy5pbnZhbGlkID0gaW52YWxpZDtcclxuICB9XHJcblxyXG59XHJcblxyXG5cclxuZnVuY3Rpb24gZm9ybWF0TnVtYmVyKG1pblZhbHVlLCBtYXhWYWx1ZSwgYWxsb3dkZWNpbWFsdmFsdWUsIGRlY2ltYWxQbGFjZSwgdmFsdWUpIHtcclxuICBsZXQgdHJhbnNmb3JtZWRJbnB1dDtcclxuICBpZiAodmFsdWUpIHtcclxuICAgIGlmIChhbGxvd2RlY2ltYWx2YWx1ZSkge1xyXG4gICAgICBjb25zdCB2YWxTdHJpbmcgPSB2YWx1ZS50b1N0cmluZygpO1xyXG4gICAgICB0cmFuc2Zvcm1lZElucHV0ID0gcGFyc2VGbG9hdCh2YWxTdHJpbmcucmVwbGFjZSgvW14wLTlcXC5dL2csICcnKSk7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICBjb25zdCB2YWxTdHJpbmcgPSB2YWx1ZS50b1N0cmluZygpO1xyXG4gICAgICB0cmFuc2Zvcm1lZElucHV0ID0gcGFyc2VGbG9hdCh2YWxTdHJpbmcucmVwbGFjZSgvW14wLTldL2csICcnKSk7XHJcbiAgICB9XHJcbiAgICBpZihpc05hTih0cmFuc2Zvcm1lZElucHV0KSlcclxuICAgIHtcclxuICAgICAgdHJhbnNmb3JtZWRJbnB1dCA9IDA7XHJcbiAgICB9XHJcblxyXG4gICAgaWYgKG1heFZhbHVlICYmIG1heFZhbHVlICE9PSAtMSkge1xyXG4gICAgICBpZiAocGFyc2VGbG9hdCh0cmFuc2Zvcm1lZElucHV0KSA+IHBhcnNlRmxvYXQobWF4VmFsdWUpKSB7XHJcbiAgICAgICAgdHJhbnNmb3JtZWRJbnB1dCA9IDA7XHJcbiAgICAgIH1cclxuICAgIH1cclxuXHJcblxyXG4gICAgaWYgKHRyYW5zZm9ybWVkSW5wdXQgIT09IDApIHtcclxuICAgICAgY29uc3QgdHJhbnNmb3JtZWRJbnB1dFYgPSB0cmFuc2Zvcm1lZElucHV0LnRvU3RyaW5nKCk7XHJcbiAgICAgIHRyYW5zZm9ybWVkSW5wdXQgPSBwYXJzZUZsb2F0KHRyYW5zZm9ybWVkSW5wdXRWLnJlcGxhY2UoL1xcYig/OjAqKDBcXC5cXGQrKXwwKykvZywgJyQxJykpO1xyXG4gICAgfVxyXG5cclxuICAgIGlmICh0cmFuc2Zvcm1lZElucHV0ID09PSAnJylcclxuICAgICAgdHJhbnNmb3JtZWRJbnB1dCA9IDA7XHJcblxyXG4gICAgcmV0dXJuIHRyYW5zZm9ybWVkSW5wdXQ7XHJcbiAgfVxyXG4gIGVsc2Uge1xyXG4gICAgcmV0dXJuIDA7XHJcbiAgfVxyXG59XHJcbiJdfQ==