import { Component, HostBinding, Input, Output, EventEmitter, forwardRef } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { FormControl } from "@angular/forms";
import { CssUtils } from "../utils";
import { coerceNumberProperty, coerceBooleanProperty } from "@angular/cdk/coercion";
import { NG_VALUE_ACCESSOR } from '@angular/forms';
export class DxcTextareaComponent {
    constructor(utils) {
        this.utils = utils;
        this.isDisabled = false;
        this.isInvalid = false;
        this.isRequired = false;
        this.autosizeMaxRows = 5;
        this.autosizeMinRows = 2;
        this.textareaAutosize = true;
        this._disabled = false;
        this._required = false;
        this._invalid = false;
        this.onChange = new EventEmitter();
        this.onBlur = new EventEmitter();
        this.renderedValue = "";
        this.type = 'textarea';
        this.clicked = false;
        this.sizes = {
            small: "42px",
            medium: "240px",
            large: "480px",
            fillParent: "100%",
        };
        this.defaultInputs = new BehaviorSubject({
            value: null,
            label: null,
            assistiveText: null,
            name: null,
            numRows: 4,
            placeholder: null,
            disabled: false,
            required: false,
            invalid: false,
            margin: null,
            size: "medium",
            tabIndexValue: 0
        });
        this.formControl = new FormControl();
        this.onTouched = () => { };
        this.onChangeRegister = (val) => { };
        this.numRows = 4;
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
    get invalid() {
        return this._invalid;
    }
    set invalid(value) {
        this._invalid = coerceBooleanProperty(value);
    }
    get numRows() {
        return this._numRows;
    }
    set numRows(value) {
        this._numRows = coerceNumberProperty(value);
    }
    get tabIndexValue() {
        return this._tabIndexValue;
    }
    set tabIndexValue(value) {
        this._tabIndexValue = coerceNumberProperty(value);
    }
    ngOnInit() {
        this.renderedValue = this.value || "";
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        this.onChangeRegister(this.renderedValue);
    }
    ngAfterViewChecked() {
        if (this._valueChangeTrack) {
            this._valueChangeTrack = false;
        }
    }
    writeValue(val) {
        this.renderedValue = val || "";
    }
    registerOnChange(fn) {
        this.onChangeRegister = fn;
    }
    registerOnTouched(fn) {
        this.onTouched = fn;
    }
    setDisabledState(boolv) {
        this.disabled = boolv;
    }
    ngOnChanges(changes) {
        this.isDisabled = this.disabled;
        this.isInvalid = this.invalid;
        this.isRequired = this.required;
        this.renderedValue = this.value || "";
        this.label = this.label || "";
        this.onChangeRegister(this.renderedValue);
        const inputs = Object.keys(changes).reduce((result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }, {});
        this.defaultInputs.next(Object.assign(Object.assign({}, this.defaultInputs.getValue()), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        this._valueChangeTrack = true;
    }
    onChanged($event) {
        this.clicked = false;
        this.onChange.emit($event.target.value);
        if (this.value === undefined || this.value === null) {
            this.renderedValue = $event.target.value;
        }
        else {
            $event.target.value = this.renderedValue;
        }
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
        this.onBlur.emit(this.renderedValue);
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
      height: auto;
      ${this.calculateWidth(inputs)}
      ${this.utils.getMargins(inputs.margin)}
      display: inline-flex;
      font-family: var(--fontFamily);
      &::-webkit-scrollbar {
        width: 3px;
      }
      &::-webkit-scrollbar-track {
        background-color: var(--textarea-scrollBarTrackColor);
        border-radius: 3px;
      }
      &::-webkit-scrollbar-thumb {
        background-color: var(--textarea-scrollBarThumbColor);
        border-radius: 3px;
      }
      &.disabled {
        cursor: default;
      }
      .mat-form-field {
        font-family: var(--fontFamily);
        line-height: unset;
        width: 100%;
        textarea {
          min-height: 22px;
          text-overflow: ellipsis;
          color: var(--textarea-fontColor);
        }
        &.disabled {
          pointer-events: none;
          textarea {
            color: var(--textarea-disabledFontColor);
          }
          .mat-hint {
            color: var(--textarea-disabledFontColor);
          }
          .mat-form-field-underline {
            background-color: var(--textarea-disabledFontColor);
          }
          .mat-form-field-empty mat-label {
            color: var(--textarea-disabledFontColor);
          }
          &.mat-focused .mat-form-field-empty mat-label {
            color: var(--textarea-disabledFontColor);
          }
          .mat-form-field-label:not(.mat-form-field-empty) mat-label {
            color: var(--textarea-disabledFontColor);
          }
          .mat-form-field-wrapper {
            .mat-form-field-flex {
              .mat-form-field-infix input {
                color: var(--textarea-disabledFontColor);
              }
            }
          }
        }
      }
      .mat-hint {
        color: var(--textarea-fontColor);
      }
      .mat-form-field.mat-focused .mat-form-field-label{
        color: var(--inputText-focusColor) !important;
      }
      .mat-form-field.mat-focused .mat-form-field-ripple{
        background-color: var(--inputText-focusColor);
      }
      .mat-form-field-underline {
        background-color: var(--textarea-fontColor);
      }
      label.mat-form-field-label {
        color: var(--textarea-fontColor);
      }
      input::placeholder {
        color: var(--textarea-placeholderColor);
      }
      &.required {
        .mat-hint {
          color: var(--textarea-fontColor);
        }
        .mat-form-field-underline {
          background-color: var(--textarea-fontColor);
        }
        label.mat-form-field-label {
          color: var(--textarea-fontColor);
        }
        input::placeholder {
          color: var(--textarea-placeholderColor);
        }
        .mat-form-field-ripple{
          background-color: var(--textarea-fontColor);
        }
        .mat-input-element{
          caret-color: var(--textarea-fontColor);
        }
        .mat-form-field-required-marker{
          color: var(--textarea-error) !important;
        }
      }
      &.invalid {
        .mat-hint {
          color: var(--textarea-error);
        }
        .mat-form-field-underline {
          .mat-form-field-ripple {
            background-color: var(--textarea-error);
          }
        }
        .mat-form-field-empty mat-label {
          color: var(--textarea-fontColor);
        }
        &.mat-focused .mat-form-field-empty mat-label {
          color: var(--textarea-error);
        }
        .mat-form-field-label:not(.mat-form-field-empty) mat-label {
          color: var(--textarea-error);
        }
        .mat-label{
          color: var(--textarea-error) !important;
        }
        .mat-form-field {
          &.mat-form-field-should-float {
            mat-label {
              color: var(--textarea-error);
            }
          }
        }
        label.mat-form-field-label {
          color: var(--textarea-error);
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
            span {
              color: var(--textarea-fontColor);
            }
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
DxcTextareaComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-textarea",
                template: "<mat-form-field\r\n  [class.invalid]=\"invalid\"\r\n  [class.disabled]=\"disabled\"\r\n  [class.required]=\"required\"\r\n  appearance=\"standard\"\r\n>\r\n  <mat-label *ngIf=\"label\">{{ label }}</mat-label>\r\n  <textarea\r\n    matInput\r\n    [value]=\"renderedValue\"\r\n    (input)=\"onChanged($event)\"\r\n    (blur)=\"onBlurHandle($event)\"\r\n    (click)=\"onClickHandle($event)\"\r\n    [required]=\"required\"\r\n    [name]=\"name\"\r\n    [rows]=\"numRows\"\r\n    [type]=\"type\"\r\n    [placeholder]=\"placeholder\"\r\n    [attr.aria-label]=\"label\"\r\n    [attr.aria-labelledby]=\"arialabelledby\"\r\n    [attr.aria-disabled]=\"disabled\"\r\n    [tabIndex]=\"disabled ? -1 : tabIndexValue\"\r\n    [matAutosizeMaxRows]=\"autosizeMaxRows\" \r\n    [attr.maxlength]=\"maxLength\"\r\n    [matAutosizeMinRows]=\"autosizeMinRows\" \r\n    [matTextareaAutosize]=\"textareaAutosize\"\r\n    matTextareaAutosize\r\n  >\r\n  </textarea>\r\n  <mat-hint *ngIf=\"assistiveText\">{{ assistiveText }}</mat-hint>\r\n</mat-form-field>\r\n",
                providers: [CssUtils, {
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef(() => DxcTextareaComponent),
                        multi: true
                    }]
            },] }
];
DxcTextareaComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcTextareaComponent.propDecorators = {
    className: [{ type: HostBinding, args: ["class",] }],
    isDisabled: [{ type: HostBinding, args: ["class.disabled",] }],
    isInvalid: [{ type: HostBinding, args: ["class.invalid",] }],
    isRequired: [{ type: HostBinding, args: ["class.required",] }],
    value: [{ type: Input }],
    autosizeMaxRows: [{ type: Input }],
    autosizeMinRows: [{ type: Input }],
    textareaAutosize: [{ type: Input }],
    maxLength: [{ type: Input }],
    arialabelledby: [{ type: Input }],
    label: [{ type: Input }],
    assistiveText: [{ type: Input }],
    name: [{ type: Input }],
    placeholder: [{ type: Input }],
    disabled: [{ type: Input }],
    required: [{ type: Input }],
    invalid: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    numRows: [{ type: Input }],
    tabIndexValue: [{ type: Input }],
    onChange: [{ type: Output }],
    onBlur: [{ type: Output }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRleHRhcmVhLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJDOi9Qcm9qZWN0L0Fzc3VyZUNsYWltc0Rldi9Bc3N1cmVDbGFpbXNEZXYvbmd4LWFzc3VyZWFwcC9oYWxzdGFjay1hbmd1bGFyLW1hc3Rlci9wcm9qZWN0cy9keGMtbmd4LWNkay9zcmMvIiwic291cmNlcyI6WyJsaWIvZHhjLXRleHRhcmVhL2R4Yy10ZXh0YXJlYS5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUNMLFNBQVMsRUFFVCxXQUFXLEVBQ1gsS0FBSyxFQUNMLE1BQU0sRUFDTixZQUFZLEVBS1osVUFBVSxFQUNYLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUN2QyxPQUFPLEVBQUUsV0FBVyxFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDN0MsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUNwQyxPQUFPLEVBQUUsb0JBQW9CLEVBQUUscUJBQXFCLEVBQUUsTUFBTSx1QkFBdUIsQ0FBQztBQUNwRixPQUFPLEVBQXdCLGlCQUFpQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFXekUsTUFBTSxPQUFPLG9CQUFvQjtJQWdHL0IsWUFBb0IsS0FBZTtRQUFmLFVBQUssR0FBTCxLQUFLLENBQVU7UUE3RkosZUFBVSxHQUFZLEtBQUssQ0FBQztRQUM3QixjQUFTLEdBQVksS0FBSyxDQUFDO1FBQzFCLGVBQVUsR0FBWSxLQUFLLENBQUM7UUFHM0Msb0JBQWUsR0FBRyxDQUFDLENBQUM7UUFDcEIsb0JBQWUsR0FBRyxDQUFDLENBQUM7UUFDcEIscUJBQWdCLEdBQUcsSUFBSSxDQUFDO1FBZWhDLGNBQVMsR0FBRyxLQUFLLENBQUM7UUFRbEIsY0FBUyxHQUFHLEtBQUssQ0FBQztRQVFsQixhQUFRLEdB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ImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIE9uSW5pdCxcclxuICBIb3N0QmluZGluZyxcclxuICBJbnB1dCxcclxuICBPdXRwdXQsXHJcbiAgRXZlbnRFbWl0dGVyLFxyXG4gIENoYW5nZURldGVjdGlvblN0cmF0ZWd5LFxyXG4gIFNpbXBsZUNoYW5nZXMsXHJcbiAgT25DaGFuZ2VzLFxyXG4gIEFmdGVyVmlld0NoZWNrZWQsXHJcbiAgZm9yd2FyZFJlZlxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gXCJyeGpzXCI7XHJcbmltcG9ydCB7IEZvcm1Db250cm9sIH0gZnJvbSBcIkBhbmd1bGFyL2Zvcm1zXCI7XHJcbmltcG9ydCB7IENzc1V0aWxzIH0gZnJvbSBcIi4uL3V0aWxzXCI7XHJcbmltcG9ydCB7IGNvZXJjZU51bWJlclByb3BlcnR5LCBjb2VyY2VCb29sZWFuUHJvcGVydHkgfSBmcm9tIFwiQGFuZ3VsYXIvY2RrL2NvZXJjaW9uXCI7XHJcbmltcG9ydCB7IENvbnRyb2xWYWx1ZUFjY2Vzc29yLCBOR19WQUxVRV9BQ0NFU1NPUiB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy10ZXh0YXJlYVwiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLXRleHRhcmVhLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHMsIHtcclxuICAgIHByb3ZpZGU6IE5HX1ZBTFVFX0FDQ0VTU09SLFxyXG4gICAgdXNlRXhpc3Rpbmc6IGZvcndhcmRSZWYoKCkgPT4gRHhjVGV4dGFyZWFDb21wb25lbnQpLFxyXG4gICAgbXVsdGk6IHRydWVcclxuICB9XSxcclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y1RleHRhcmVhQ29tcG9uZW50XHJcbmltcGxlbWVudHMgT25Jbml0LCBPbkNoYW5nZXMsIEFmdGVyVmlld0NoZWNrZWQsIENvbnRyb2xWYWx1ZUFjY2Vzc29yIHtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzc1wiKSBjbGFzc05hbWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuZGlzYWJsZWRcIikgaXNEaXNhYmxlZDogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmludmFsaWRcIikgaXNJbnZhbGlkOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MucmVxdWlyZWRcIikgaXNSZXF1aXJlZDogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICBASW5wdXQoKSBwdWJsaWMgdmFsdWU6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgYXV0b3NpemVNYXhSb3dzID0gNTtcclxuICBASW5wdXQoKSBwdWJsaWMgYXV0b3NpemVNaW5Sb3dzID0gMjtcclxuICBASW5wdXQoKSBwdWJsaWMgdGV4dGFyZWFBdXRvc2l6ZSA9IHRydWU7XHJcblxyXG4gIEBJbnB1dCgpIHB1YmxpYyBtYXhMZW5ndGg6IG51bWJlcjtcclxuICBASW5wdXQoKSBwdWJsaWMgYXJpYWxhYmVsbGVkYnk6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgbGFiZWw6IFN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgYXNzaXN0aXZlVGV4dDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBuYW1lOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIHBsYWNlaG9sZGVyOiBzdHJpbmc7XHJcbiAgQElucHV0KClcclxuICBnZXQgZGlzYWJsZWQoKTogYm9vbGVhbiB7XHJcbiAgICByZXR1cm4gdGhpcy5fZGlzYWJsZWQ7XHJcbiAgfVxyXG4gIHNldCBkaXNhYmxlZCh2YWx1ZTogYm9vbGVhbikge1xyXG4gICAgdGhpcy5fZGlzYWJsZWQgPSBjb2VyY2VCb29sZWFuUHJvcGVydHkodmFsdWUpO1xyXG4gIH1cclxuICBwcml2YXRlIF9kaXNhYmxlZCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHJlcXVpcmVkKCk6IGJvb2xlYW4ge1xyXG4gICAgcmV0dXJuIHRoaXMuX3JlcXVpcmVkO1xyXG4gIH1cclxuICBzZXQgcmVxdWlyZWQodmFsdWU6IGJvb2xlYW4pIHtcclxuICAgIHRoaXMuX3JlcXVpcmVkID0gY29lcmNlQm9vbGVhblByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfcmVxdWlyZWQgPSBmYWxzZTtcclxuICBASW5wdXQoKVxyXG4gIGdldCBpbnZhbGlkKCk6IGJvb2xlYW4ge1xyXG4gICAgcmV0dXJuIHRoaXMuX2ludmFsaWQ7XHJcbiAgfVxyXG4gIHNldCBpbnZhbGlkKHZhbHVlOiBib29sZWFuKSB7XHJcbiAgICB0aGlzLl9pbnZhbGlkID0gY29lcmNlQm9vbGVhblByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfaW52YWxpZCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBtYXJnaW46IGFueTtcclxuICBASW5wdXQoKSBwdWJsaWMgc2l6ZTogc3RyaW5nO1xyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCBudW1Sb3dzKCk6IG51bWJlciB7XHJcbiAgICByZXR1cm4gdGhpcy5fbnVtUm93cztcclxuICB9XHJcbiAgc2V0IG51bVJvd3ModmFsdWU6IG51bWJlcikge1xyXG4gICAgdGhpcy5fbnVtUm93cyA9IGNvZXJjZU51bWJlclByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfbnVtUm93cztcclxuICBASW5wdXQoKVxyXG4gIGdldCB0YWJJbmRleFZhbHVlKCk6IG51bWJlciB7XHJcbiAgICByZXR1cm4gdGhpcy5fdGFiSW5kZXhWYWx1ZTtcclxuICB9XHJcbiAgc2V0IHRhYkluZGV4VmFsdWUodmFsdWU6IG51bWJlcikge1xyXG4gICAgdGhpcy5fdGFiSW5kZXhWYWx1ZSA9IGNvZXJjZU51bWJlclByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfdGFiSW5kZXhWYWx1ZTtcclxuXHJcbiAgQE91dHB1dCgpIHB1YmxpYyBvbkNoYW5nZTogRXZlbnRFbWl0dGVyPHN0cmluZz4gPSBuZXcgRXZlbnRFbWl0dGVyPHN0cmluZz4oKTtcclxuICBAT3V0cHV0KCkgcHVibGljIG9uQmx1cjogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgcmVuZGVyZWRWYWx1ZSA9IFwiXCI7XHJcbiAgcHJpdmF0ZSBfdmFsdWVDaGFuZ2VUcmFjazogYm9vbGVhbjtcclxuICBvcHRpb25zO1xyXG4gIHR5cGU6IHN0cmluZyA9ICd0ZXh0YXJlYSc7XHJcblxyXG4gIGNsaWNrZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuXHJcbiAgc2l6ZXMgPSB7XHJcbiAgICBzbWFsbDogXCI0MnB4XCIsXHJcbiAgICBtZWRpdW06IFwiMjQwcHhcIixcclxuICAgIGxhcmdlOiBcIjQ4MHB4XCIsXHJcbiAgICBmaWxsUGFyZW50OiBcIjEwMCVcIixcclxuICB9O1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIHZhbHVlOiBudWxsLFxyXG4gICAgbGFiZWw6IG51bGwsXHJcbiAgICBhc3Npc3RpdmVUZXh0OiBudWxsLFxyXG4gICAgbmFtZTogbnVsbCxcclxuICAgIG51bVJvd3M6IDQsXHJcbiAgICBwbGFjZWhvbGRlcjogbnVsbCxcclxuICAgIGRpc2FibGVkOiBmYWxzZSxcclxuICAgIHJlcXVpcmVkOiBmYWxzZSxcclxuICAgIGludmFsaWQ6IGZhbHNlLFxyXG4gICAgbWFyZ2luOiBudWxsLFxyXG4gICAgc2l6ZTogXCJtZWRpdW1cIixcclxuICAgIHRhYkluZGV4VmFsdWU6IDBcclxuICB9KTtcclxuXHJcbiAgcHVibGljIGZvcm1Db250cm9sID0gbmV3IEZvcm1Db250cm9sKCk7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzKSB7XHJcbiAgICB0aGlzLm51bVJvd3MgPSA0O1xyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLnJlbmRlcmVkVmFsdWUgPSB0aGlzLnZhbHVlIHx8IFwiXCI7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHRoaXMucmVuZGVyZWRWYWx1ZSk7XHJcbiAgfVxyXG5cclxuICBuZ0FmdGVyVmlld0NoZWNrZWQoKTogdm9pZCB7XHJcbiAgICBpZiAodGhpcy5fdmFsdWVDaGFuZ2VUcmFjaykge1xyXG4gICAgICB0aGlzLl92YWx1ZUNoYW5nZVRyYWNrID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25Ub3VjaGVkOiAoKSA9PiB2b2lkID0gKCkgPT4geyB9O1xyXG4gIHB1YmxpYyBvbkNoYW5nZVJlZ2lzdGVyID0gKHZhbCkgPT4geyB9O1xyXG5cclxuICB3cml0ZVZhbHVlKHZhbDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLnJlbmRlcmVkVmFsdWUgPSB2YWwgfHwgXCJcIjtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25DaGFuZ2UoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyID0gZm47XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uVG91Y2hlZChmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uVG91Y2hlZCA9IGZuO1xyXG4gIH1cclxuXHJcbiAgc2V0RGlzYWJsZWRTdGF0ZShib29sdjogYm9vbGVhbik6IHZvaWQge1xyXG4gICAgdGhpcy5kaXNhYmxlZCA9IGJvb2x2O1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIHRoaXMuaXNEaXNhYmxlZCA9IHRoaXMuZGlzYWJsZWQ7XHJcbiAgICB0aGlzLmlzSW52YWxpZCA9IHRoaXMuaW52YWxpZDtcclxuICAgIHRoaXMuaXNSZXF1aXJlZCA9IHRoaXMucmVxdWlyZWQ7XHJcblxyXG4gICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gdGhpcy52YWx1ZSB8fCBcIlwiO1xyXG4gICAgdGhpcy5sYWJlbCA9IHRoaXMubGFiZWwgfHwgXCJcIjtcclxuICAgIHRoaXMub25DaGFuZ2VSZWdpc3Rlcih0aGlzLnJlbmRlcmVkVmFsdWUpO1xyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcblxyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICAgIHRoaXMuX3ZhbHVlQ2hhbmdlVHJhY2sgPSB0cnVlO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uQ2hhbmdlZCgkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5jbGlja2VkID0gZmFsc2U7XHJcbiAgICB0aGlzLm9uQ2hhbmdlLmVtaXQoJGV2ZW50LnRhcmdldC52YWx1ZSk7XHJcbiAgICBpZiAodGhpcy52YWx1ZSA9PT0gdW5kZWZpbmVkIHx8IHRoaXMudmFsdWUgPT09IG51bGwpIHtcclxuICAgICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gJGV2ZW50LnRhcmdldC52YWx1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgICRldmVudC50YXJnZXQudmFsdWUgPSB0aGlzLnJlbmRlcmVkVmFsdWU7XHJcbiAgICB9XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIodGhpcy5yZW5kZXJlZFZhbHVlKTtcclxuICB9XHJcblxyXG4gIC8qKlxyXG4gICAqIGludGVybmFsIGNsaWNrIGV2ZW50IGhhbmRsZXJcclxuICAgKlxyXG4gICAqIEBwYXJhbSAkZXZlbnRcclxuICAgKi9cclxuICBwdWJsaWMgb25DbGlja0hhbmRsZSgkZXZlbnQpOiB2b2lkIHtcclxuICAgIHRoaXMuY2xpY2tlZCA9IHRydWU7XHJcbiAgfVxyXG5cclxuICAvKipcclxuICAgKkV4ZWN1dGVkIHdoZW4gaW5wdXQgbG9zdCB0aGUgZm9jdXNcclxuICAgKi9cclxuICBwdWJsaWMgb25CbHVySGFuZGxlKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQmx1ci5lbWl0KHRoaXMucmVuZGVyZWRWYWx1ZSk7XHJcbiAgfVxyXG5cclxuICBjYWxjdWxhdGVXaWR0aChpbnB1dHMpIHtcclxuICAgIGlmIChpbnB1dHMuc2l6ZSA9PT0gXCJmaWxsUGFyZW50XCIpIHtcclxuICAgICAgcmV0dXJuIHRoaXMudXRpbHMuY2FsY3VsYXRlV2lkdGgodGhpcy5zaXplcywgaW5wdXRzKTtcclxuICAgIH1cclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIHdpZHRoOiAke3RoaXMuc2l6ZXNbaW5wdXRzLnNpemVdfTtcclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBoZWlnaHQ6IGF1dG87XHJcbiAgICAgICR7dGhpcy5jYWxjdWxhdGVXaWR0aChpbnB1dHMpfVxyXG4gICAgICAke3RoaXMudXRpbHMuZ2V0TWFyZ2lucyhpbnB1dHMubWFyZ2luKX1cclxuICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICAgIGZvbnQtZmFtaWx5OiB2YXIoLS1mb250RmFtaWx5KTtcclxuICAgICAgJjo6LXdlYmtpdC1zY3JvbGxiYXIge1xyXG4gICAgICAgIHdpZHRoOiAzcHg7XHJcbiAgICAgIH1cclxuICAgICAgJjo6LXdlYmtpdC1zY3JvbGxiYXItdHJhY2sge1xyXG4gICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLXRleHRhcmVhLXNjcm9sbEJhclRyYWNrQ29sb3IpO1xyXG4gICAgICAgIGJvcmRlci1yYWRpdXM6IDNweDtcclxuICAgICAgfVxyXG4gICAgICAmOjotd2Via2l0LXNjcm9sbGJhci10aHVtYiB7XHJcbiAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tdGV4dGFyZWEtc2Nyb2xsQmFyVGh1bWJDb2xvcik7XHJcbiAgICAgICAgYm9yZGVyLXJhZGl1czogM3B4O1xyXG4gICAgICB9XHJcbiAgICAgICYuZGlzYWJsZWQge1xyXG4gICAgICAgIGN1cnNvcjogZGVmYXVsdDtcclxuICAgICAgfVxyXG4gICAgICAubWF0LWZvcm0tZmllbGQge1xyXG4gICAgICAgIGZvbnQtZmFtaWx5OiB2YXIoLS1mb250RmFtaWx5KTtcclxuICAgICAgICBsaW5lLWhlaWdodDogdW5zZXQ7XHJcbiAgICAgICAgd2lkdGg6IDEwMCU7XHJcbiAgICAgICAgdGV4dGFyZWEge1xyXG4gICAgICAgICAgbWluLWhlaWdodDogMjJweDtcclxuICAgICAgICAgIHRleHQtb3ZlcmZsb3c6IGVsbGlwc2lzO1xyXG4gICAgICAgICAgY29sb3I6IHZhcigtLXRleHRhcmVhLWZvbnRDb2xvcik7XHJcbiAgICAgICAgfVxyXG4gICAgICAgICYuZGlzYWJsZWQge1xyXG4gICAgICAgICAgcG9pbnRlci1ldmVudHM6IG5vbmU7XHJcbiAgICAgICAgICB0ZXh0YXJlYSB7XHJcbiAgICAgICAgICAgIGNvbG9yOiB2YXIoLS10ZXh0YXJlYS1kaXNhYmxlZEZvbnRDb2xvcik7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICAubWF0LWhpbnQge1xyXG4gICAgICAgICAgICBjb2xvcjogdmFyKC0tdGV4dGFyZWEtZGlzYWJsZWRGb250Q29sb3IpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgLm1hdC1mb3JtLWZpZWxkLXVuZGVybGluZSB7XHJcbiAgICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLXRleHRhcmVhLWRpc2FibGVkRm9udENvbG9yKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIC5tYXQtZm9ybS1maWVsZC1lbXB0eSBtYXQtbGFiZWwge1xyXG4gICAgICAgICAgICBjb2xvcjogdmFyKC0tdGV4dGFyZWEtZGlzYWJsZWRGb250Q29sb3IpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgJi5tYXQtZm9jdXNlZCAubWF0LWZvcm0tZmllbGQtZW1wdHkgbWF0LWxhYmVsIHtcclxuICAgICAgICAgICAgY29sb3I6IHZhcigtLXRleHRhcmVhLWRpc2FibGVkRm9udENvbG9yKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIC5tYXQtZm9ybS1maWVsZC1sYWJlbDpub3QoLm1hdC1mb3JtLWZpZWxkLWVtcHR5KSBtYXQtbGFiZWwge1xyXG4gICAgICAgICAgICBjb2xvcjogdmFyKC0tdGV4dGFyZWEtZGlzYWJsZWRGb250Q29sb3IpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgLm1hdC1mb3JtLWZpZWxkLXdyYXBwZXIge1xyXG4gICAgICAgICAgICAubWF0LWZvcm0tZmllbGQtZmxleCB7XHJcbiAgICAgICAgICAgICAgLm1hdC1mb3JtLWZpZWxkLWluZml4IGlucHV0IHtcclxuICAgICAgICAgICAgICAgIGNvbG9yOiB2YXIoLS10ZXh0YXJlYS1kaXNhYmxlZEZvbnRDb2xvcik7XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIC5tYXQtaGludCB7XHJcbiAgICAgICAgY29sb3I6IHZhcigtLXRleHRhcmVhLWZvbnRDb2xvcik7XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1mb3JtLWZpZWxkLm1hdC1mb2N1c2VkIC5tYXQtZm9ybS1maWVsZC1sYWJlbHtcclxuICAgICAgICBjb2xvcjogdmFyKC0taW5wdXRUZXh0LWZvY3VzQ29sb3IpICFpbXBvcnRhbnQ7XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1mb3JtLWZpZWxkLm1hdC1mb2N1c2VkIC5tYXQtZm9ybS1maWVsZC1yaXBwbGV7XHJcbiAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0taW5wdXRUZXh0LWZvY3VzQ29sb3IpO1xyXG4gICAgICB9XHJcbiAgICAgIC5tYXQtZm9ybS1maWVsZC11bmRlcmxpbmUge1xyXG4gICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLXRleHRhcmVhLWZvbnRDb2xvcik7XHJcbiAgICAgIH1cclxuICAgICAgbGFiZWwubWF0LWZvcm0tZmllbGQtbGFiZWwge1xyXG4gICAgICAgIGNvbG9yOiB2YXIoLS10ZXh0YXJlYS1mb250Q29sb3IpO1xyXG4gICAgICB9XHJcbiAgICAgIGlucHV0OjpwbGFjZWhvbGRlciB7XHJcbiAgICAgICAgY29sb3I6IHZhcigtLXRleHRhcmVhLXBsYWNlaG9sZGVyQ29sb3IpO1xyXG4gICAgICB9XHJcbiAgICAgICYucmVxdWlyZWQge1xyXG4gICAgICAgIC5tYXQtaGludCB7XHJcbiAgICAgICAgICBjb2xvcjogdmFyKC0tdGV4dGFyZWEtZm9udENvbG9yKTtcclxuICAgICAgICB9XHJcbiAgICAgICAgLm1hdC1mb3JtLWZpZWxkLXVuZGVybGluZSB7XHJcbiAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS10ZXh0YXJlYS1mb250Q29sb3IpO1xyXG4gICAgICAgIH1cclxuICAgICAgICBsYWJlbC5tYXQtZm9ybS1maWVsZC1sYWJlbCB7XHJcbiAgICAgICAgICBjb2xvcjogdmFyKC0tdGV4dGFyZWEtZm9udENvbG9yKTtcclxuICAgICAgICB9XHJcbiAgICAgICAgaW5wdXQ6OnBsYWNlaG9sZGVyIHtcclxuICAgICAgICAgIGNvbG9yOiB2YXIoLS10ZXh0YXJlYS1wbGFjZWhvbGRlckNvbG9yKTtcclxuICAgICAgICB9XHJcbiAgICAgICAgLm1hdC1mb3JtLWZpZWxkLXJpcHBsZXtcclxuICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLXRleHRhcmVhLWZvbnRDb2xvcik7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIC5tYXQtaW5wdXQtZWxlbWVudHtcclxuICAgICAgICAgIGNhcmV0LWNvbG9yOiB2YXIoLS10ZXh0YXJlYS1mb250Q29sb3IpO1xyXG4gICAgICAgIH1cclxuICAgICAgICAubWF0LWZvcm0tZmllbGQtcmVxdWlyZWQtbWFya2Vye1xyXG4gICAgICAgICAgY29sb3I6IHZhcigtLXRleHRhcmVhLWVycm9yKSAhaW1wb3J0YW50O1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICAmLmludmFsaWQge1xyXG4gICAgICAgIC5tYXQtaGludCB7XHJcbiAgICAgICAgICBjb2xvcjogdmFyKC0tdGV4dGFyZWEtZXJyb3IpO1xyXG4gICAgICAgIH1cclxuICAgICAgICAubWF0LWZvcm0tZmllbGQtdW5kZXJsaW5lIHtcclxuICAgICAgICAgIC5tYXQtZm9ybS1maWVsZC1yaXBwbGUge1xyXG4gICAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS10ZXh0YXJlYS1lcnJvcik7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICAgIC5tYXQtZm9ybS1maWVsZC1lbXB0eSBtYXQtbGFiZWwge1xyXG4gICAgICAgICAgY29sb3I6IHZhcigtLXRleHRhcmVhLWZvbnRDb2xvcik7XHJcbiAgICAgICAgfVxyXG4gICAgICAgICYubWF0LWZvY3VzZWQgLm1hdC1mb3JtLWZpZWxkLWVtcHR5IG1hdC1sYWJlbCB7XHJcbiAgICAgICAgICBjb2xvcjogdmFyKC0tdGV4dGFyZWEtZXJyb3IpO1xyXG4gICAgICAgIH1cclxuICAgICAgICAubWF0LWZvcm0tZmllbGQtbGFiZWw6bm90KC5tYXQtZm9ybS1maWVsZC1lbXB0eSkgbWF0LWxhYmVsIHtcclxuICAgICAgICAgIGNvbG9yOiB2YXIoLS10ZXh0YXJlYS1lcnJvcik7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIC5tYXQtbGFiZWx7XHJcbiAgICAgICAgICBjb2xvcjogdmFyKC0tdGV4dGFyZWEtZXJyb3IpICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIC5tYXQtZm9ybS1maWVsZCB7XHJcbiAgICAgICAgICAmLm1hdC1mb3JtLWZpZWxkLXNob3VsZC1mbG9hdCB7XHJcbiAgICAgICAgICAgIG1hdC1sYWJlbCB7XHJcbiAgICAgICAgICAgICAgY29sb3I6IHZhcigtLXRleHRhcmVhLWVycm9yKTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgICBsYWJlbC5tYXQtZm9ybS1maWVsZC1sYWJlbCB7XHJcbiAgICAgICAgICBjb2xvcjogdmFyKC0tdGV4dGFyZWEtZXJyb3IpO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICAubWF0LWZvcm0tZmllbGQge1xyXG4gICAgICAgICYubWF0LWZvcm0tZmllbGQtc2hvdWxkLWZsb2F0IHtcclxuICAgICAgICAgIC5tYXQtZm9ybS1maWVsZC1pbmZpeCB7XHJcbiAgICAgICAgICAgIHBhZGRpbmctYm90dG9tOiA3cHg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBtYXQtbGFiZWwge1xyXG4gICAgICAgICAgICBmb250LXNpemU6IDE1cHg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICAgIC5tYXQtZm9ybS1maWVsZC1sYWJlbC13cmFwcGVyIHtcclxuICAgICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgICAubWF0LWZvcm0tZmllbGQtbGFiZWwge1xyXG4gICAgICAgICAgICBmbGV4LWRpcmVjdGlvbjogcm93LXJldmVyc2U7XHJcbiAgICAgICAgICAgIGp1c3RpZnktY29udGVudDogZmxleC1lbmQ7XHJcbiAgICAgICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgICAgIHNwYW4ge1xyXG4gICAgICAgICAgICAgIGNvbG9yOiB2YXIoLS10ZXh0YXJlYS1mb250Q29sb3IpO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICAgIC5tYXQtZm9ybS1maWVsZC1zdWJzY3JpcHQtd3JhcHBlciB7XHJcbiAgICAgICAgICBtYXJnaW4tdG9wOiA2cHg7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIC5tYXQtZm9ybS1maWVsZC1pbmZpeCB7XHJcbiAgICAgICAgICBwYWRkaW5nLXRvcDogNnB4O1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICAubWF0LWZvcm0tZmllbGQtZmxleCB7XHJcbiAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgICAubWF0LWZvcm0tZmllbGQtaW5maXgge1xyXG4gICAgICAgICAgYm9yZGVyLXRvcDogdW5zZXQ7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxufVxyXG4iXX0=