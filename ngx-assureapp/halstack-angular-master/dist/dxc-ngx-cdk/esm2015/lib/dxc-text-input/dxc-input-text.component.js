import { Component, HostBinding, Input, Output, EventEmitter, ChangeDetectionStrategy, ViewChild, ContentChildren, QueryList, forwardRef } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import { coerceBooleanProperty, coerceNumberProperty, } from "@angular/cdk/coercion";
import { ElementRef, ChangeDetectorRef, } from "@angular/core";
import { DxcInputPrefixIconComponent } from "./dxc-input-prefix-icon/dxc-input-prefix-icon.component";
import { DxcInputSuffixIconComponent } from "./dxc-input-suffix-icon/dxc-input-suffix-icon.component";
import { InputTextService } from './services/inputText.service';
import { NG_VALUE_ACCESSOR } from '@angular/forms';
export class DxcTextInputComponent {
    constructor(utils, ref, service) {
        this.utils = utils;
        this.ref = ref;
        this.service = service;
        this.isDisabled = false;
        this._disabled = false;
        this._required = false;
        this._invalid = false;
        this.onClickSuffix = new EventEmitter();
        this.onClickPrefix = new EventEmitter();
        this.onChange = new EventEmitter();
        this.onBlur = new EventEmitter();
        this.onKeyPress = new EventEmitter();
        this.prefixPointer = false;
        this.suffixPointer = false;
        this.loading = new BehaviorSubject(false);
        this.isError = new BehaviorSubject(false);
        this.renderedValue = "";
        this.dxcAutocompleteMenu = this.getAutoCompleteStyle();
        this.selectionStart = 0;
        this.selectionEnd = 0;
        this.clicked = false;
        this.sizes = {
            small: "42px",
            medium: "240px",
            large: "480px",
            fillParent: "100%",
        };
        this.defaultInputs = new BehaviorSubject({
            prefix: null,
            suffix: null,
            prefixIconSrc: null,
            suffixIconSrc: null,
            disabled: false,
            required: false,
            invalid: false,
            label: null,
            assistiveText: null,
            placeholder: null,
            name: null,
            value: null,
            margin: null,
            size: "medium",
            isMasked: false,
            tabIndexValue: 0,
        });
        this.onTouched = () => { };
        this.onChangeRegister = (val) => { };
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
    get isMasked() {
        return this._isMasked;
    }
    set isMasked(value) {
        this._isMasked = coerceBooleanProperty(value);
    }
    get tabIndexValue() {
        return this._tabIndexValue;
    }
    set tabIndexValue(value) {
        this._tabIndexValue = coerceNumberProperty(value);
    }
    onInputKeyPress($event) {
        this.onKeyPress.emit($event);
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
    ngOnInit() {
        this.renderedValue = this.value || "";
        this.onChangeRegister(this.renderedValue);
        this.bindAutocompleteOptions();
        this.autocompleteFunction("");
    }
    bindAutocompleteOptions() {
        if (this.autocompleteOptions && Array.isArray(this.autocompleteOptions)) {
            this.options = this.autocompleteOptions;
        }
    }
    ngAfterViewChecked() {
        if (this._valueChangeTrack) {
            this._valueChangeTrack = false;
            this.setCursorSelection(this.singleInput);
        }
        if (this.dxcInputPrefixIcon && this.dxcInputPrefixIcon.length !== 0) {
            this.prefixIconSrc = "";
        }
        if (this.dxcInputSuffixIcon && this.dxcInputSuffixIcon.length !== 0) {
            this.suffixIconSrc = "";
        }
        this.ref.detectChanges();
    }
    ngOnChanges(changes) {
        if (this.isMasked) {
            this.type = "password";
        }
        else {
            this.type = "text";
        }
        this.isDisabled = this.disabled;
        this.renderedValue = this.value || "";
        this.onChangeRegister(this.renderedValue);
        this.label = this.label || "";
        this.service.setIsDisabled(this.disabled);
        if (this.onClickSuffix.observers !== undefined &&
            this.onClickSuffix.observers.length !== 0) {
            this.suffixPointer = true;
        }
        if (this.onClickPrefix.observers !== undefined &&
            this.onClickPrefix.observers.length !== 0) {
            this.prefixPointer = true;
        }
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
        this.selectionStart = $event.target.selectionStart;
        this.selectionEnd = $event.target.selectionEnd;
        this.onChange.emit($event.target.value);
        this.autocompleteFunction($event.target.value);
        if (this.value === undefined || this.value === null) {
            this.renderedValue = $event.target.value;
            this.onChangeRegister(this.renderedValue);
        }
        else {
            $event.target.value = this.renderedValue;
        }
    }
    onClickOption($event) {
        this.onChange.emit($event);
        if (this.value === undefined || this.value === null) {
            this.renderedValue = $event;
            this.onChangeRegister(this.renderedValue);
        }
        else {
            this.singleInput.nativeElement.value = this.renderedValue;
        }
    }
    autocompleteFunction(value) {
        if (value !== undefined &&
            this.autocompleteOptions &&
            Array.isArray(this.autocompleteOptions)) {
            const inputValue = value.toLowerCase();
            this.options = this.autocompleteOptions.filter((option) => option.toLowerCase().includes(inputValue));
        }
        else if (this.autocompleteOptions &&
            typeof this.autocompleteOptions === "function") {
            this.loading.next(true);
            this.isError.next(false);
            this.autocompleteOptions(value).subscribe((autocompleteOptionsList) => {
                this.options = autocompleteOptionsList;
                this.ref.markForCheck();
                this.loading.next(false);
            }, (err) => {
                this.isError.next(true);
                this.loading.next(false);
                this.ref.markForCheck();
            });
        }
        else if (this.autocompleteOptions) {
            this.isError.next(true);
            this.loading.next(false);
            this.ref.markForCheck();
        }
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
    onClickSuffixHandler($event) {
        this.onClickSuffix.emit($event);
    }
    onClickPrefixHandler($event) {
        this.onClickPrefix.emit($event);
    }
    setCursorSelection(input) {
        if (!this.clicked && input) {
            input.nativeElement.selectionStart = this.selectionStart;
            input.nativeElement.selectionEnd = this.selectionEnd;
        }
    }
    calculateWidth(inputs) {
        if (inputs.size === "fillParent") {
            return this.utils.calculateWidth(this.sizes, inputs);
        }
        return css `
      width: ${this.sizes[inputs.size]};
    `;
    }
    getStyleOnClickPrefixIcon() {
        if (this.prefixPointer) {
            return css `
        &:focus {
          outline: -webkit-focus-ring-color auto 1px;
          outline-color: var(--inputText-focusColor);
        }
        cursor: pointer;
      `;
        }
        else {
            return css `
        &:focus {
          outline: none;
        }
        cursor: default;
      `;
        }
    }
    getStyleOnClickSuffixIcon() {
        if (this.suffixPointer) {
            return css `
        &:focus {
          outline: -webkit-focus-ring-color auto 1px;
          outline-color: var(--inputText-focusColor);
        }
        cursor: pointer;
      `;
        }
        else {
            return css `
        &:focus {
          outline: none;
        }
        cursor: default;
      `;
        }
    }
    getDynamicStyle(inputs) {
        return css `
      min-height: 34px;
      max-height: 74px;
      ${this.calculateWidth(inputs)}
      ${this.utils.getMargins(inputs.margin)}
      display: inline-flex;
      font-family: var(--fontFamily);
      dxc-input-prefix-icon,
      dxc-input-suffix-icon {
        display: flex;
        cursor: default;
        &:focus {
          outline: none;
        }
        .containerIcon {
          &:focus {
            outline: none;
          }
        }
      }
      dxc-input-prefix-icon {
        margin-right: 12px;
      }
      dxc-input-suffix-icon {
        margin-left: 8px;
        margin-right: 8px;
      }
      .onClickIconElement {
        cursor: pointer !important;
        .containerIcon {
          &:focus {
            outline: -webkit-focus-ring-color auto 1px !important;
            outline-color: var(--inputText-focusColor) !important;
          }
        }
      }
      .prefixElement {
        margin-right: 12px;
        ${this.getStyleOnClickPrefixIcon()}
      }
      .suffixElement {
        margin-left: 8px;
        margin-right: 8px;
        ${this.getStyleOnClickSuffixIcon()}
      }
      &.disabled {
        cursor: not-allowed;
        dxc-input-prefix-icon,
        dxc-input-suffix-icon {
          .containerIcon {
            fill: var(--inputText-disabledFontColor);
          }
        }
        .prefixElement,
        .suffixElement {
          fill: var(--inputText-disabledFontColor);
          color: var(--inputText-disabledFontColor);
        }
      }
      .mat-form-field.mat-focused .mat-form-field-label {
        color: var(--inputText-focusColor) !important;
      }
      .mat-form-field.mat-focused .mat-form-field-ripple {
        background-color: ${this.invalid
            ? "var(--inputText-error) !important"
            : "var(--inputText-focusColor) !important"};
      }
      .mat-form-field {
        font-family: var(--fontFamily);
        line-height: unset;
        width: 100%;
        max-height: 74px;
        input {
          min-height: 22px;
          text-overflow: ellipsis;
          color: var(--inputText-fontColor);
        }
        img,
        svg {
          width: 20px;
          height: 20px;
        }
        &.disabled {
          pointer-events: none;
          .mat-hint {
            color: var(--inputText-disabledFontColor);
          }
          .mat-form-field-underline {
            background-color: var(--inputText-disabledFontColor) !important;
          }
          .mat-form-field-empty mat-label {
            color: var(--inputText-disabledFontColor);
          }
          &.mat-focused .mat-form-field-empty mat-label {
            color: var(--inputText-disabledFontColor);
          }
          .mat-form-field-label:not(.mat-form-field-empty) mat-label {
            color: var(--inputText-disabledFontColor);
          }
          .mat-form-field-wrapper {
            .mat-form-field-flex {
              .mat-form-field-infix input {
                color: var(--inputText-disabledFontColor);
              }
            }
          }
        }
      }

      label.mat-form-field-label {
        color: var(--inputText-fontColor);
      }
      input::placeholder {
        color: var(--inputText-placeholderColor);
      }
      ${this.invalid
            ? this.getInvalidStyle()
            : css `
            .mat-hint {
              color: var(--inputText-fontColor);
            }
            .mat-form-field-underline {
              background-color: var(--inputText-fontColor) !important;
              .mat-form-field-ripple {
                background-color: var(--inputText-fontColor) !important;
              }
            }
          `}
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
              color: var(--inputText-error);
            }
          }
        }
        .mat-form-field-subscript-wrapper {
          margin-top: 6px;
        }
        .mat-form-field-infix {
          padding-top: 6px;
          display: flex;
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
    getInvalidStyle() {
        return css `
      .mat-hint {
        color: var(--inputText-error);
      }
      .mat-form-field-ripple {
        background-color: var(--inputText-error) !important;
      }
      .mat-form-field-underline {
        background-color: var(--inputText-fontColor) !important;
        &:focus {
          outline: -webkit-focus-ring-color auto 1px;
          outline-color: var(--inputText-error);
        }
      }
      .mat-form-field.mat-form-field-should-float mat-label {
        color: var(--inputText-error) !important;
      }
      &.mat-focused .mat-form-field-empty mat-label {
        color: var(--inputText-error);
      }
      .mat-form-field-label:not(.mat-form-field-empty) mat-label {
        color: var(--inputText-error);
      }
    `;
    }
    getAutoCompleteStyle() {
        return css `
      &::-webkit-scrollbar {
        width: 3px;
      }
      &::-webkit-scrollbar-track {
        background-color: var(--inputText-scrollBarTrackColor);
        opacity: 0.34;
        border-radius: 3px;
      }
      &::-webkit-scrollbar-thumb {
        background-color: var(--inputText-scrollBarThumbColor);
        border-radius: 3px;
      }
      .mat-option {
        color: var(--inputText-hoverOptionColor);
      }
      .mat-option.mat-selected:not(:hover):not(.mat-option-disabled) {
        background-color: var(
          --inputText-selectedOptionBackgroundColor
        ) !important;
        color: var(--inputText-hoverOptionColor);
      }
      .mat-option:hover:not(.mat-option-disabled),
      .mat-option:focus:not(.mat-option-disabled) {
        background-color: var(--inputText-selectedOptionBackgroundColor);
        color: var(--inputText-hoverOptionColor);
      }
      .errorOption {
        .mat-option-text {
          display: flex;
          align-items: center;
          justify-content: space-between;
        }
      }
    `;
    }
}
DxcTextInputComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-input-text",
                template: "<mat-form-field\r\n  [class.invalid]=\"invalid\"\r\n  [class.disabled]=\"disabled\"\r\n  appearance=\"standard\"\r\n>\r\n  <span\r\n    matPrefix\r\n    (click)=\"onClickPrefixHandler($event)\"\r\n    class=\"prefixElement\"\r\n    *ngIf=\"prefix && !prefixIconSrc\"\r\n    id=\"prefixElement\"\r\n    [tabIndex]=\"prefixPointer ? tabIndexValue : -1\"\r\n  >\r\n    {{ prefix }}</span\r\n  >\r\n  <img\r\n    matPrefix\r\n    (click)=\"onClickPrefixHandler($event)\"\r\n    class=\"prefixElement\"\r\n    *ngIf=\"prefixIconSrc\"\r\n    src=\"{{ prefixIconSrc }}\"\r\n    id=\"prefixElement\"\r\n    [tabIndex]=\"prefixPointer ? tabIndexValue : -1\"\r\n  />\r\n  <ng-content select=\"dxc-input-prefix-icon\"></ng-content>\r\n  <mat-label *ngIf=\"label\">{{ label }}</mat-label>\r\n  <input\r\n    matInput\r\n    #dxcSingleInput\r\n    [value]=\"renderedValue\"\r\n    (input)=\"onChanged($event)\"\r\n    (blur)=\"onBlurHandle($event)\"\r\n    (click)=\"onClickHandle($event)\"\r\n    (keypress)=\"onInputKeyPress($event)\"\r\n    [required]=\"required\"\r\n    [name]=\"name\"\r\n    [type]=\"type\"\r\n    [placeholder]=\"placeholder\"\r\n    [matAutocomplete]=\"auto\"\r\n    [attr.aria-label]=\"label\"\r\n    [attr.aria-disabled]=\"disabled\"\r\n    [tabIndex]=\"disabled ? -1 : tabIndexValue\"\r\n  />\r\n  <span\r\n    matSuffix\r\n    (click)=\"onClickSuffixHandler($event)\"\r\n    class=\"suffixElement\"\r\n    *ngIf=\"suffix && !suffixIconSrc\"\r\n    [tabIndex]=\"suffixPointer ? tabIndexValue : -1\"\r\n    >{{ suffix }}</span\r\n  >\r\n  <img\r\n    matSuffix\r\n    (click)=\"onClickSuffixHandler($event)\"\r\n    class=\"suffixElement\"\r\n    *ngIf=\"suffixIconSrc\"\r\n    src=\"{{ suffixIconSrc }}\"\r\n    [tabIndex]=\"suffixPointer ? tabIndexValue : -1\"\r\n  />\r\n  <ng-content select=\"dxc-input-suffix-icon\"></ng-content>\r\n  <mat-hint *ngIf=\"assistiveText\">{{ assistiveText }}</mat-hint>\r\n</mat-form-field>\r\n\r\n<mat-autocomplete [class]=\"dxcAutocompleteMenu\" #auto=\"matAutocomplete\">\r\n  <ng-container *ngIf=\"!loading.getValue() && options && options.length > 0\">\r\n    <mat-option\r\n      (click)=\"onClickOption(option)\"\r\n      *ngFor=\"let option of options\"\r\n      [value]=\"option\"\r\n      >{{ option }}\r\n    </mat-option>\r\n  </ng-container>\r\n  <ng-container *ngIf=\"loading.getValue()\">\r\n    <mat-option disabled=\"true\">Searching...</mat-option>\r\n  </ng-container>\r\n  <ng-container *ngIf=\"!loading.getValue() && isError.getValue()\">\r\n    <mat-option class=\"errorOption\" disabled=\"true\"\r\n      >Error fetching data\r\n      <svg xmlns=\"http://www.w3.org/2000/svg\" height=\"24\" width=\"24\">\r\n        <rect\r\n          id=\"backgroundrect\"\r\n          width=\"100%\"\r\n          height=\"100%\"\r\n          x=\"0\"\r\n          y=\"0\"\r\n          fill=\"none\"\r\n          stroke=\"none\"\r\n        />\r\n        <g class=\"currentLayer\">\r\n          <title>Layer 1</title>\r\n          <path\r\n            d=\"M0 0h24v24H0V0z\"\r\n            fill=\"transparent\"\r\n            id=\"svg_1\"\r\n            class=\"\"\r\n            stroke=\"transparent\"\r\n            stroke-opacity=\"1\"\r\n            fill-opacity=\"1\"\r\n          />\r\n          <path\r\n            d=\"M11 15h2v2h-2zm0-8h2v6h-2zm.99-5C6.47 2 2 6.48 2 12s4.47 10 9.99 10C17.52 22 22 17.52 22 12S17.52 2 11.99 2zM12 20c-4.42 0-8-3.58-8-8s3.58-8 8-8 8 3.58 8 8-3.58 8-8 8z\"\r\n            id=\"svg_2\"\r\n            class=\"selected\"\r\n            stroke=\"#eb1a1a\"\r\n            stroke-opacity=\"1\"\r\n            fill=\"#FF6161\"\r\n            fill-opacity=\"1\"\r\n          />\r\n        </g>\r\n      </svg>\r\n    </mat-option>\r\n  </ng-container>\r\n  <ng-container\r\n    *ngIf=\"\r\n      !loading.getValue() &&\r\n      !isError.getValue() &&\r\n      options &&\r\n      options.length === 0\r\n    \"\r\n  >\r\n    <mat-option class=\"errorOption\" disabled=\"true\"\r\n      >No matches found.</mat-option\r\n    >\r\n  </ng-container>\r\n</mat-autocomplete>\r\n",
                changeDetection: ChangeDetectionStrategy.OnPush,
                providers: [CssUtils, InputTextService, {
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef(() => DxcTextInputComponent),
                        multi: true
                    }]
            },] }
];
DxcTextInputComponent.ctorParameters = () => [
    { type: CssUtils },
    { type: ChangeDetectorRef },
    { type: InputTextService }
];
DxcTextInputComponent.propDecorators = {
    className: [{ type: HostBinding, args: ["class",] }],
    isDisabled: [{ type: HostBinding, args: ["class.disabled",] }],
    prefix: [{ type: Input }],
    suffix: [{ type: Input }],
    prefixIconSrc: [{ type: Input }],
    suffixIconSrc: [{ type: Input }],
    disabled: [{ type: Input }],
    required: [{ type: Input }],
    invalid: [{ type: Input }],
    isMasked: [{ type: Input }],
    label: [{ type: Input }],
    assistiveText: [{ type: Input }],
    name: [{ type: Input }],
    value: [{ type: Input }],
    placeholder: [{ type: Input }],
    autocompleteOptions: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    tabIndexValue: [{ type: Input }],
    onClickSuffix: [{ type: Output }],
    onClickPrefix: [{ type: Output }],
    onChange: [{ type: Output }],
    onBlur: [{ type: Output }],
    onKeyPress: [{ type: Output }],
    singleInput: [{ type: ViewChild, args: ["dxcSingleInput", { static: false },] }],
    dxcInputPrefixIcon: [{ type: ContentChildren, args: [DxcInputPrefixIconComponent,] }],
    dxcInputSuffixIcon: [{ type: ContentChildren, args: [DxcInputSuffixIconComponent,] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWlucHV0LXRleHQuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6IkM6L1Byb2plY3QvQXNzdXJlQ2xhaW1zRGV2L0Fzc3VyZUNsYWltc0Rldi9uZ3gtYXNzdXJlYXBwL2hhbHN0YWNrLWFuZ3VsYXItbWFzdGVyL3Byb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy8iLCJzb3VyY2VzIjpbImxpYi9keGMtdGV4dC1pbnB1dC9keGMtaW5wdXQtdGV4dC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUNMLFNBQVMsRUFFVCxXQUFXLEVBQ1gsS0FBSyxFQUNMLE1BQU0sRUFDTixZQUFZLEVBRVosdUJBQXVCLEVBQ3ZCLFNBQVMsRUFDVCxlQUFlLEVBQ2YsU0FBUyxFQUNULFVBQVUsRUFDWCxNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQzlCLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUNwQyxPQUFPLEVBQ0wscUJBQXFCLEVBQ3JCLG9CQUFvQixHQUNyQixNQUFNLHVCQUF1QixDQUFDO0FBQy9CLE9BQU8sRUFDTCxVQUFVLEVBR1YsaUJBQWlCLEdBQ2xCLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSwyQkFBMkIsRUFBRSxNQUFNLHlEQUF5RCxDQUFDO0FBQ3RHLE9BQU8sRUFBRSwyQkFBMkIsRUFBRSxNQUFNLHlEQUF5RCxDQUFDO0FBQ3RHLE9BQU8sRUFBRSxnQkFBZ0IsRUFBRSxNQUFNLDhCQUE4QixDQUFDO0FBQ2hFLE9BQU8sRUFBd0IsaUJBQWlCLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQVl6RSxNQUFNLE9BQU8scUJBQXFCO0lBa0hoQyxZQUFvQixLQUFlLEVBQVUsR0FBc0IsRUFBVSxPQUF5QjtRQUFsRixVQUFLLEdBQUwsS0FBSyxDQUFVO1FBQVUsUUFBRyxHQUFILEdBQUcsQ0FBbUI7UUFBVSxZQUFPLEdBQVAsT0FBTyxDQUFrQjtRQS9HdkUsZUFBVSxHQUFZLEtBQUssQ0FBQztRQWFuRCxjQUFTLEdBQUcsS0FBSyxDQUFDO1FBUWxCLGNBQVMsR0FBRyxLQUFLLENBQUM7UUFRbEIsYUFBUSxHQUFHLEtBQUssQ0FBQztRQTJCUixrQkFBYSxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBQzNELGtCQUFhLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7UUFDM0QsYUFBUSxHQUF5QixJQUFJLFlBQVksRUFBVSxDQUFDO1FBQzVELFdBQU0sR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUNwRCxlQUFVLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7UUFFekUsa0JBQWEsR0FBRyxLQUFLLENBQUM7UUFDdEIsa0JBQWEsR0FBRyxLQUFLLENBQUM7UUFFdEIsWUFBTyxHQUFHLElBQUksZUFBZSxDQUFDLEtBQUssQ0FBQyxDQUFDO1FBQ3JDLFlBQU8sR0FBRyxJQUFJLGVBQWUsQ0FBQyxLQUFLLENBQUMsQ0FBQztRQUNyQyxrQkFBYSxHQUFHLEVBQUUsQ0FBQztRQUluQix3QkFBbUIsR0FBRyxJQUFJLENBQUMsb0JBQW9CLEVBQUUsQ0FBQztRQVVsRCxtQkFBYyxHQUFXLENBQUMsQ0FBQztRQUMzQixpQkFBWSxHQUFXLENBQUMsQ0FBQztRQUN6QixZQUFPLEdBQVksS0FBSyxDQUFDO1FBRXpCLFVBQUssR0FBRztZQUNOLEtBQUssRUFBRSxNQUFNO1lBQ2IsTUFBTSxFQUFFLE9BQU87WUFDZixLQUFLLEVBQUUsT0FBTztZQUNkLFVBQVUsRUFBRSxNQUFNO1NBQ25CLENBQUM7UUFFRixrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLE1BQU0sRUFBRSxJQUFJO1lBQ1osTUFBTSxFQUFFLElBQUk7WUFDWixhQUFhLEVBQUUsSUFBSTtZQUNuQixhQUFhLEVBQUUsSUFBSTtZQUNuQixRQUFRLEVBQUUsS0FBSztZQUNmLFFBQVEsRUFBRSxLQUFLO1lBQ2YsT0FBTyxFQUFFLEtBQUs7WUFDZCxLQUFLLEVBQUUsSUFBSTtZQUNYLGFBQWEsRUFBRSxJQUFJO1lBQ25CLFdBQVcsRUFBRSxJQUFJO1lBQ2pCLElBQUksRUFBRSxJQUFJO1lBQ1YsS0FBSyxFQUFFLElBQUk7WUFDWCxNQUFNLEVBQUUsSUFBSTtZQUNaLElBQUksRUFBRSxRQUFRO1lBQ2QsUUFBUSxFQUFFLEtBQUs7WUFDZixhQUFhLEVBQUUsQ0FBQztTQUNqQixDQUFDLENBQUM7UUFJSSxjQUFTLEdBQWUsR0FBRyxFQUFFLEdBQUcsQ0FBQyxDQUFDO1FBQ2xDLHFCQUFnQixHQUFHLENBQUMsR0FBRyxFQUFFLEVBQUUsR0FBRyxDQUFDLENBQUM7SUFIbUUsQ0FBQztJQXpHM0csSUFDSSxRQUFRO1FBQ1YsT0FBTyxJQUFJLENBQUMsU0FBUyxDQUFDO0lBQ3hCLENBQUM7SUFDRCxJQUFJLFFBQVEsQ0FBQyxLQUFjO1FBQ3pCLElBQUksQ0FBQyxTQUFTLEdBQUcscUJBQXFCLENBQUMsS0FBSyxDQUFDLENBQUM7SUFDaEQsQ0FBQztJQUVELElBQ0ksUUFBUTtRQUNWLE9BQU8sSUFBSSxDQUFDLFNBQVMsQ0FBQztJQUN4QixDQUFDO0lBQ0QsSUFBSSxRQUFRLENBQUMsS0FBYztRQUN6QixJQUFJLENBQUMsU0FBUyxHQUFHLHFCQUFxQixDQUFDLEtBQUssQ0FBQyxDQUFDO0lBQ2hELENBQUM7SUFFRCxJQUNJLE9BQU87UUFDVCxPQUFPLElBQUksQ0FBQyxRQUFRLENBQUM7SUFDdkIsQ0FBQztJQUNELElBQUksT0FBTyxDQUFDLEtBQWM7UUFDeEIsSUFBSSxDQUFDLFFBQVEsR0FBRyxxQkFBcUIsQ0FBQyxLQUFLLENBQUMsQ0FBQztJQUMvQyxDQUFDO0lBRUQsSUFDSSxRQUFRO1FBQ1YsT0FBTyxJQUFJLENBQUMsU0FBUyxDQUFDO0lBQ3hCLENBQUM7SUFDRCxJQUFJLFFBQVEsQ0FBQyxLQUFjO1FBQ3pCLElBQUksQ0FBQyxTQUFTLEdBQUcscUJBQXFCLENBQUMsS0FBSyxDQUFDLENBQUM7SUFDaEQsQ0FBQztJQVdELElBQ0ksYUFBYTtRQUNmLE9BQU8sSUFBSSxDQUFDLGNBQWMsQ0FBQztJQUM3QixDQUFDO0lBQ0QsSUFBSSxhQUFhLENBQUMsS0FBYTtRQUM3QixJQUFJLENBQUMsY0FBYyxHQUFHLG9CQUFvQixDQUFDLEtBQUssQ0FBQyxDQUFDO0lBQ3BELENBQUM7SUErREQsZUFBZSxDQUFDLE1BQU07UUFDcEIsSUFBSSxDQUFDLFVBQVUsQ0FBQyxJQUFJLENBQUMsTUFBTSxDQUFDLENBQUM7SUFDL0IsQ0FBQztJQUdELFVBQVUsQ0FBQyxHQUFRO1FBQ2pCLElBQUksQ0FBQyxhQUFhLEdBQUcsR0FBRyxJQUFJLEVBQUUsQ0FBQztJQUNqQyxDQUFDO0lBRUQsZ0JBQWdCLENBQUMsRUFBTztRQUN0QixJQUFJLENBQUMsZ0JBQWdCLEdBQUcsRUFBRSxDQUFDO0lBQzdCLENBQUM7SUFFRCxpQkFBaUIsQ0FBQyxFQUFPO1FBQ3ZCLElBQUksQ0FBQyxTQUFTLEdBQUcsRUFBRSxDQUFDO0lBQ3RCLENBQUM7SUFFRCxnQkFBZ0IsQ0FBQyxLQUFjO1FBQzdCLElBQUksQ0FBQyxRQUFRLEdBQUcsS0FBSyxDQUFDO0lBQ3hCLENBQUM7SUFFRCxRQUFRO1FBQ04sSUFBSSxDQUFDLGFBQWEsR0FBRyxJQUFJLENBQUMsS0FBSyxJQUFJLEVBQUUsQ0FBQztRQUN0QyxJQUFJLENBQUMsZ0JBQWdCLENBQUMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxDQUFDO1FBQzFDLElBQUksQ0FBQyx1QkFBdUIsRUFBRSxDQUFDO1FBQy9CLElBQUksQ0FBQyxvQkFBb0IsQ0FBQyxFQUFFLENBQUMsQ0FBQztJQUNoQyxDQUFDO0lBRU8sdUJBQXVCO1FBQzdCLElBQUksSUFBSSxDQUFDLG1CQUFtQixJQUFJLEtBQUssQ0FBQyxPQUFPLENBQUMsSUFBSSxDQUFDLG1CQUFtQixDQUFDLEVBQUU7WUFDdkUsSUFBSSxDQUFDLE9BQU8sR0FBRyxJQUFJLENBQUMsbUJBQW1CLENBQUM7U0FDekM7SUFDSCxDQUFDO0lBRUQsa0JBQWtCO1FBQ2hCLElBQUksSUFBSSxDQUFDLGlCQUFpQixFQUFFO1lBQzFCLElBQUksQ0FBQyxpQkFBaUIsR0FBRyxLQUFLLENBQUM7WUFDL0IsSUFBSSxDQUFDLGtCQUFrQixDQUFDLElBQUksQ0FBQyxXQUFXLENBQUMsQ0FBQztTQUMzQztRQUVELElBQUksSUFBSSxDQUFDLGtCQUFrQixJQUFJLElBQUksQ0FBQyxrQkFBa0IsQ0FBQyxNQUFNLEtBQUssQ0FBQyxFQUFFO1lBQ25FLElBQUksQ0FBQyxhQUFhLEdBQUcsRUFBRSxDQUFDO1NBQ3pCO1FBRUQsSUFBSSxJQUFJLENBQUMsa0JBQWtCLElBQUksSUFBSSxDQUFDLGtCQUFrQixDQUFDLE1BQU0sS0FBSyxDQUFDLEVBQUU7WUFDbkUsSUFBSSxDQUFDLGFBQWEsR0FBRyxFQUFFLENBQUM7U0FDekI7UUFFRCxJQUFJLENBQUMsR0FBRyxDQUFDLGFBQWEsRUFBRSxDQUFDO0lBQzNCLENBQUM7SUFFTSxXQUFXLENBQUMsT0FBc0I7UUFDdkMsSUFBSSxJQUFJLENBQUMsUUFBUSxFQUFFO1lBQ2pCLElBQUksQ0FBQyxJQUFJLEdBQUcsVUFBVSxDQUFDO1NBQ3hCO2FBQU07WUFDTCxJQUFJLENBQUMsSUFBSSxHQUFHLE1BQU0sQ0FBQztTQUNwQjtRQUNELElBQUksQ0FBQyxVQUFVLEdBQUcsSUFBSSxDQUFDLFFBQVEsQ0FBQztRQUVoQyxJQUFJLENBQUMsYUFBYSxHQUFHLElBQUksQ0FBQyxLQUFLLElBQUksRUFBRSxDQUFDO1FBQ3RDLElBQUksQ0FBQyxnQkFBZ0IsQ0FBQyxJQUFJLENBQUMsYUFBYSxDQUFDLENBQUM7UUFDMUMsSUFBSSxDQUFDLEtBQUssR0FBRyxJQUFJLENBQUMsS0FBSyxJQUFJLEVBQUUsQ0FBQztRQUU5QixJQUFJLENBQUMsT0FBTyxDQUFDLGFBQWEsQ0FBQyxJQUFJLENBQUMsUUFBUSxDQUFDLENBQUM7UUFFMUMsSUFDRSxJQUFJLENBQUMsYUFBYSxDQUFDLFNBQVMsS0FBSyxTQUFTO1lBQzFDLElBQUksQ0FBQyxhQUFhLENBQUMsU0FBUyxDQUFDLE1BQU0sS0FBSyxDQUFDLEVBQ3pDO1lBQ0EsSUFBSSxDQUFDLGFBQWEsR0FBRyxJQUFJLENBQUM7U0FDM0I7UUFFRCxJQUNFLElBQUksQ0FBQyxhQUFhLENBQUMsU0FBUyxLQUFLLFNBQVM7WUFDMUMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxTQUFTLENBQUMsTUFBTSxLQUFLLENBQUMsRUFDekM7WUFDQSxJQUFJLENBQUMsYUFBYSxHQUFHLElBQUksQ0FBQztTQUMzQjtRQUVELE1BQU0sTUFBTSxHQUFHLE1BQU0sQ0FBQyxJQUFJLENBQUMsT0FBTyxDQUFDLENBQUMsTUFBTSxDQUFDLENBQUMsTUFBTSxFQUFFLElBQUksRUFBRSxFQUFFO1lBQzFELE1BQU0sQ0FBQyxJQUFJLENBQUMsR0FBRyxPQUFPLENBQUMsSUFBSSxDQUFDLENBQUMsWUFBWSxDQUFDO1lBQzFDLE9BQU8sTUFBTSxDQUFDO1FBQ2hCLENBQUMsRUFBRSxFQUFFLENBQUMsQ0FBQztRQUVQLElBQUksQ0FBQyxhQUFhLENBQUMsSUFBSSxpQ0FBTSxJQUFJLENBQUMsYUFBYSxDQUFDLFFBQVEsRUFBRSxHQUFLLE1BQU0sRUFBRyxDQUFDO1FBQ3pFLElBQUksQ0FBQyxTQUFTLEdBQUcsR0FBRyxJQUFJLENBQUMsZUFBZSxDQUFDLElBQUksQ0FBQyxhQUFhLENBQUMsUUFBUSxFQUFFLENBQUMsRUFBRSxDQUFDO1FBQzFFLElBQUksQ0FBQyxpQkFBaUIsR0FBRyxJQUFJLENBQUM7SUFDaEMsQ0FBQztJQUVNLFNBQVMsQ0FBQyxNQUFXO1FBQzFCLElBQUksQ0FBQyxPQUFPLEdBQUcsS0FBSyxDQUFDO1FBQ3JCLElBQUksQ0FBQyxjQUFjLEdBQUcsTUFBTSxDQUFDLE1BQU0sQ0FBQyxjQUFjLENBQUM7UUFDbkQsSUFBSSxDQUFDLFlBQVksR0FBRyxNQUFNLENBQUMsTUFBTSxDQUFDLFlBQVksQ0FBQztRQUMvQyxJQUFJLENBQUMsUUFBUSxDQUFDLElBQUksQ0FBQyxNQUFNLENBQUMsTUFBTSxDQUFDLEtBQUssQ0FBQyxDQUFDO1FBQ3hDLElBQUksQ0FBQyxvQkFBb0IsQ0FBQyxNQUFNLENBQUMsTUFBTSxDQUFDLEtBQUssQ0FBQyxDQUFDO1FBQy9DLElBQUksSUFBSSxDQUFDLEtBQUssS0FBSyxTQUFTLElBQUksSUFBSSxDQUFDLEtBQUssS0FBSyxJQUFJLEVBQUU7WUFDbkQsSUFBSSxDQUFDLGFBQWEsR0FBRyxNQUFNLENBQUMsTUFBTSxDQUFDLEtBQUssQ0FBQztZQUN6QyxJQUFJLENBQUMsZ0JBQWdCLENBQUMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxDQUFDO1NBQzNDO2FBQU07WUFDTCxNQUFNLENBQUMsTUFBTSxDQUFDLEtBQUssR0FBRyxJQUFJLENBQUMsYUFBYSxDQUFDO1NBQzFDO0lBQ0gsQ0FBQztJQUVNLGFBQWEsQ0FBQyxNQUFXO1FBQzlCLElBQUksQ0FBQyxRQUFRLENBQUMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxDQUFDO1FBQzNCLElBQUksSUFBSSxDQUFDLEtBQUssS0FBSyxTQUFTLElBQUksSUFBSSxDQUFDLEtBQUssS0FBSyxJQUFJLEVBQUU7WUFDbkQsSUFBSSxDQUFDLGFBQWEsR0FBRyxNQUFNLENBQUM7WUFDNUIsSUFBSSxDQUFDLGdCQUFnQixDQUFDLElBQUksQ0FBQyxhQUFhLENBQUMsQ0FBQztTQUMzQzthQUFNO1lBQ0wsSUFBSSxDQUFDLFdBQVcsQ0FBQyxhQUFhLENBQUMsS0FBSyxHQUFHLElBQUksQ0FBQyxhQUFhLENBQUM7U0FDM0Q7SUFDSCxDQUFDO0lBRUQsb0JBQW9CLENBQUMsS0FBSztRQUN4QixJQUNFLEtBQUssS0FBSyxTQUFTO1lBQ25CLElBQUksQ0FBQyxtQkFBbUI7WUFDeEIsS0FBSyxDQUFDLE9BQU8sQ0FBQyxJQUFJLENBQUMsbUJBQW1CLENBQUMsRUFDdkM7WUFDQSxNQUFNLFVBQVUsR0FBRyxLQUFLLENBQUMsV0FBVyxFQUFFLENBQUM7WUFDdkMsSUFBSSxDQUFDLE9BQU8sR0FBRyxJQUFJLENBQUMsbUJBQW1CLENBQUMsTUFBTSxDQUFDLENBQUMsTUFBTSxFQUFFLEVBQUUsQ0FDeEQsTUFBTSxDQUFDLFdBQVcsRUFBRSxDQUFDLFFBQVEsQ0FBQyxVQUFVLENBQUMsQ0FDMUMsQ0FBQztTQUNIO2FBQU0sSUFDTCxJQUFJLENBQUMsbUJBQW1CO1lBQ3hCLE9BQU8sSUFBSSxDQUFDLG1CQUFtQixLQUFLLFVBQVUsRUFDOUM7WUFDQSxJQUFJLENBQUMsT0FBTyxDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsQ0FBQztZQUN4QixJQUFJLENBQUMsT0FBTyxDQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsQ0FBQztZQUN6QixJQUFJLENBQUMsbUJBQW1CLENBQUMsS0FBSyxDQUFDLENBQUMsU0FBUyxDQUN2QyxDQUFDLHVCQUF1QixFQUFFLEVBQUU7Z0JBQzFCLElBQUksQ0FBQyxPQUFPLEdBQUcsdUJBQXVCLENBQUM7Z0JBQ3ZDLElBQUksQ0FBQyxHQUFHLENBQUMsWUFBWSxFQUFFLENBQUM7Z0JBQ3hCLElBQUksQ0FBQyxPQUFPLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxDQUFDO1lBQzNCLENBQUMsRUFDRCxDQUFDLEdBQUcsRUFBRSxFQUFFO2dCQUNOLElBQUksQ0FBQyxPQUFPLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBQyxDQUFDO2dCQUN4QixJQUFJLENBQUMsT0FBTyxDQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsQ0FBQztnQkFDekIsSUFBSSxDQUFDLEdBQUcsQ0FBQyxZQUFZLEVBQUUsQ0FBQztZQUMxQixDQUFDLENBQ0YsQ0FBQztTQUNIO2FBQU0sSUFBSSxJQUFJLENBQUMsbUJBQW1CLEVBQUU7WUFDbkMsSUFBSSxDQUFDLE9BQU8sQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLENBQUM7WUFDeEIsSUFBSSxDQUFDLE9BQU8sQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLENBQUM7WUFDekIsSUFBSSxDQUFDLEdBQUcsQ0FBQyxZQUFZLEVBQUUsQ0FBQztTQUN6QjtJQUNILENBQUM7SUFFRDs7OztPQUlHO0lBQ0ksYUFBYSxDQUFDLE1BQU07UUFDekIsSUFBSSxDQUFDLE9BQU8sR0FBRyxJQUFJLENBQUM7SUFDdEIsQ0FBQztJQUVEOztPQUVHO0lBQ0ksWUFBWSxDQUFDLE1BQVc7UUFDN0IsSUFBSSxDQUFDLE1BQU0sQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxDQUFDO0lBQ3ZDLENBQUM7SUFFTSxvQkFBb0IsQ0FBQyxNQUFXO1FBQ3JDLElBQUksQ0FBQyxhQUFhLENBQUMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxDQUFDO0lBQ2xDLENBQUM7SUFFTSxvQkFBb0IsQ0FBQyxNQUFXO1FBQ3JDLElBQUksQ0FBQyxhQUFhLENBQUMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxDQUFDO0lBQ2xDLENBQUM7SUFFTyxrQkFBa0IsQ0FBQyxLQUFpQjtRQUMxQyxJQUFJLENBQUMsSUFBSSxDQUFDLE9BQU8sSUFBSSxLQUFLLEVBQUU7WUFDMUIsS0FBSyxDQUFDLGFBQWEsQ0FBQyxjQUFjLEdBQUcsSUFBSSxDQUFDLGNBQWMsQ0FBQztZQUN6RCxLQUFLLENBQUMsYUFBYSxDQUFDLFlBQVksR0FBRyxJQUFJLENBQUMsWUFBWSxDQUFDO1NBQ3REO0lBQ0gsQ0FBQztJQUVELGNBQWMsQ0FBQyxNQUFNO1FBQ25CLElBQUksTUFBTSxDQUFDLElBQUksS0FBSyxZQUFZLEVBQUU7WUFDaEMsT0FBTyxJQUFJLENBQUMsS0FBSyxDQUFDLGNBQWMsQ0FBQyxJQUFJLENBQUMsS0FBSyxFQUFFLE1BQU0sQ0FBQyxDQUFDO1NBQ3REO1FBQ0QsT0FBTyxHQUFHLENBQUE7ZUFDQyxJQUFJLENBQUMsS0FBSyxDQUFDLE1BQU0sQ0FBQyxJQUFJLENBQUM7S0FDakMsQ0FBQztJQUNKLENBQUM7SUFFRCx5QkFBeUI7UUFDdkIsSUFBSSxJQUFJLENBQUMsYUFBYSxFQUFFO1lBQ3RCLE9BQU8sR0FBRyxDQUFBOzs7Ozs7T0FNVCxDQUFDO1NBQ0g7YUFBTTtZQUNMLE9BQU8sR0FBRyxDQUFBOzs7OztPQUtULENBQUM7U0FDSDtJQUNILENBQUM7SUFFRCx5QkFBeUI7UUFDdkIsSUFBSSxJQUFJLENBQUMsYUFBYSxFQUFFO1lBQ3RCLE9BQU8sR0FBRyxDQUFBOzs7Ozs7T0FNVCxDQUFDO1NBQ0g7YUFBTTtZQUNMLE9BQU8sR0FBRyxDQUFBOzs7OztPQUtULENBQUM7U0FDSDtJQUNILENBQUM7SUFFRCxlQUFlLENBQUMsTUFBTTtRQUNwQixPQUFPLEdBQUcsQ0FBQTs7O1FBR04sSUFBSSxDQUFDLGNBQWMsQ0FBQyxNQUFNLENBQUM7UUFDM0IsSUFBSSxDQUFDLEtBQUssQ0FBQyxVQUFVLENBQUMsTUFBTSxDQUFDLE1BQU0sQ0FBQzs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7OztVQWtDbEMsSUFBSSxDQUFDLHlCQUF5QixFQUFFOzs7OztVQUtoQyxJQUFJLENBQUMseUJBQXlCLEVBQUU7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7OzRCQW9CZCxJQUFJLENBQUMsT0FBTztZQUNoQyxDQUFDLENBQUMsbUNBQW1DO1lBQ3JDLENBQUMsQ0FBQyx3Q0FBd0M7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7O1FBa0QxQyxJQUFJLENBQUMsT0FBTztZQUNaLENBQUMsQ0FBQyxJQUFJLENBQUMsZUFBZSxFQUFFO1lBQ3hCLENBQUMsQ0FBQyxHQUFHLENBQUE7Ozs7Ozs7Ozs7V0FVRjs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7S0FtQ04sQ0FBQztJQUNKLENBQUM7SUFFRCxlQUFlO1FBQ2IsT0FBTyxHQUFHLENBQUE7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7O0tBdUJULENBQUM7SUFDSixDQUFDO0lBRUQsb0JBQW9CO1FBQ2xCLE9BQU8sR0FBRyxDQUFBOzs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7O0tBa0NULENBQUM7SUFDSixDQUFDOzs7WUF4a0JGLFNBQVMsU0FBQztnQkFDVCxRQUFRLEVBQUUsZ0JBQWdCO2dCQUMxQix1K0hBQThDO2dCQUM5QyxlQUFlLEVBQUUsdUJBQXVCLENBQUMsTUFBTTtnQkFDL0MsU0FBUyxFQUFFLENBQUMsUUFBUSxFQUFFLGdCQUFnQixFQUFFO3dCQUN0QyxPQUFPLEVBQUUsaUJBQWlCO3dCQUMxQixXQUFXLEVBQUUsVUFBVSxDQUFDLEdBQUcsRUFBRSxDQUFDLHFCQUFxQixDQUFDO3dCQUNwRCxLQUFLLEVBQUUsSUFBSTtxQkFDWixDQUFDO2FBQ0g7OztZQXpCUSxRQUFRO1lBU2YsaUJBQWlCO1lBSVYsZ0JBQWdCOzs7d0JBZXRCLFdBQVcsU0FBQyxPQUFPO3lCQUNuQixXQUFXLFNBQUMsZ0JBQWdCO3FCQUU1QixLQUFLO3FCQUNMLEtBQUs7NEJBQ0wsS0FBSzs0QkFDTCxLQUFLO3VCQUNMLEtBQUs7dUJBUUwsS0FBSztzQkFRTCxLQUFLO3VCQVFMLEtBQUs7b0JBUUwsS0FBSzs0QkFDTCxLQUFLO21CQUNMLEtBQUs7b0JBQ0wsS0FBSzswQkFDTCxLQUFLO2tDQUNMLEtBQUs7cUJBRUwsS0FBSzttQkFDTCxLQUFLOzRCQUNMLEtBQUs7NEJBU0wsTUFBTTs0QkFDTixNQUFNO3VCQUNOLE1BQU07cUJBQ04sTUFBTTt5QkFDTixNQUFNOzBCQWFOLFNBQVMsU0FBQyxnQkFBZ0IsRUFBRSxFQUFFLE1BQU0sRUFBRSxLQUFLLEVBQUU7aUNBRTdDLGVBQWUsU0FBQywyQkFBMkI7aUNBRzNDLGVBQWUsU0FBQywyQkFBMkIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBPbkNoYW5nZXMsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgSW5wdXQsXHJcbiAgT3V0cHV0LFxyXG4gIEV2ZW50RW1pdHRlcixcclxuICBTaW1wbGVDaGFuZ2VzLFxyXG4gIENoYW5nZURldGVjdGlvblN0cmF0ZWd5LFxyXG4gIFZpZXdDaGlsZCxcclxuICBDb250ZW50Q2hpbGRyZW4sXHJcbiAgUXVlcnlMaXN0LFxyXG4gIGZvcndhcmRSZWZcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tIFwicnhqc1wiO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gXCIuLi91dGlsc1wiO1xyXG5pbXBvcnQge1xyXG4gIGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSxcclxuICBjb2VyY2VOdW1iZXJQcm9wZXJ0eSxcclxufSBmcm9tIFwiQGFuZ3VsYXIvY2RrL2NvZXJjaW9uXCI7XHJcbmltcG9ydCB7XHJcbiAgRWxlbWVudFJlZixcclxuICBPbkluaXQsXHJcbiAgQWZ0ZXJWaWV3Q2hlY2tlZCxcclxuICBDaGFuZ2VEZXRlY3RvclJlZixcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBEeGNJbnB1dFByZWZpeEljb25Db21wb25lbnQgfSBmcm9tIFwiLi9keGMtaW5wdXQtcHJlZml4LWljb24vZHhjLWlucHV0LXByZWZpeC1pY29uLmNvbXBvbmVudFwiO1xyXG5pbXBvcnQgeyBEeGNJbnB1dFN1ZmZpeEljb25Db21wb25lbnQgfSBmcm9tIFwiLi9keGMtaW5wdXQtc3VmZml4LWljb24vZHhjLWlucHV0LXN1ZmZpeC1pY29uLmNvbXBvbmVudFwiO1xyXG5pbXBvcnQgeyBJbnB1dFRleHRTZXJ2aWNlIH0gZnJvbSAnLi9zZXJ2aWNlcy9pbnB1dFRleHQuc2VydmljZSc7XHJcbmltcG9ydCB7IENvbnRyb2xWYWx1ZUFjY2Vzc29yLCBOR19WQUxVRV9BQ0NFU1NPUiB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1pbnB1dC10ZXh0XCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtaW5wdXQtdGV4dC5jb21wb25lbnQuaHRtbFwiLFxyXG4gIGNoYW5nZURldGVjdGlvbjogQ2hhbmdlRGV0ZWN0aW9uU3RyYXRlZ3kuT25QdXNoLFxyXG4gIHByb3ZpZGVyczogW0Nzc1V0aWxzLCBJbnB1dFRleHRTZXJ2aWNlLCB7XHJcbiAgICBwcm92aWRlOiBOR19WQUxVRV9BQ0NFU1NPUixcclxuICAgIHVzZUV4aXN0aW5nOiBmb3J3YXJkUmVmKCgpID0+IER4Y1RleHRJbnB1dENvbXBvbmVudCksXHJcbiAgICBtdWx0aTogdHJ1ZVxyXG4gIH1dLFxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjVGV4dElucHV0Q29tcG9uZW50XHJcbiAgaW1wbGVtZW50cyBPbkluaXQsIE9uQ2hhbmdlcywgQWZ0ZXJWaWV3Q2hlY2tlZCwgQ29udHJvbFZhbHVlQWNjZXNzb3Ige1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5kaXNhYmxlZFwiKSBpc0Rpc2FibGVkOiBib29sZWFuID0gZmFsc2U7XHJcblxyXG4gIEBJbnB1dCgpIHB1YmxpYyBwcmVmaXg6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgc3VmZml4OiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIHByZWZpeEljb25TcmM6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgc3VmZml4SWNvblNyYzogc3RyaW5nO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IGRpc2FibGVkKCk6IGJvb2xlYW4ge1xyXG4gICAgcmV0dXJuIHRoaXMuX2Rpc2FibGVkO1xyXG4gIH1cclxuICBzZXQgZGlzYWJsZWQodmFsdWU6IGJvb2xlYW4pIHtcclxuICAgIHRoaXMuX2Rpc2FibGVkID0gY29lcmNlQm9vbGVhblByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfZGlzYWJsZWQgPSBmYWxzZTtcclxuICBASW5wdXQoKVxyXG4gIGdldCByZXF1aXJlZCgpOiBib29sZWFuIHtcclxuICAgIHJldHVybiB0aGlzLl9yZXF1aXJlZDtcclxuICB9XHJcbiAgc2V0IHJlcXVpcmVkKHZhbHVlOiBib29sZWFuKSB7XHJcbiAgICB0aGlzLl9yZXF1aXJlZCA9IGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX3JlcXVpcmVkID0gZmFsc2U7XHJcbiAgQElucHV0KClcclxuICBnZXQgaW52YWxpZCgpOiBib29sZWFuIHtcclxuICAgIHJldHVybiB0aGlzLl9pbnZhbGlkO1xyXG4gIH1cclxuICBzZXQgaW52YWxpZCh2YWx1ZTogYm9vbGVhbikge1xyXG4gICAgdGhpcy5faW52YWxpZCA9IGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX2ludmFsaWQgPSBmYWxzZTtcclxuICBASW5wdXQoKVxyXG4gIGdldCBpc01hc2tlZCgpOiBib29sZWFuIHtcclxuICAgIHJldHVybiB0aGlzLl9pc01hc2tlZDtcclxuICB9XHJcbiAgc2V0IGlzTWFza2VkKHZhbHVlOiBib29sZWFuKSB7XHJcbiAgICB0aGlzLl9pc01hc2tlZCA9IGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX2lzTWFza2VkO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBsYWJlbDogU3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBhc3Npc3RpdmVUZXh0OiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIG5hbWU6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgdmFsdWU6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgcGxhY2Vob2xkZXI6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgYXV0b2NvbXBsZXRlT3B0aW9uczogYW55O1xyXG5cclxuICBASW5wdXQoKSBwdWJsaWMgbWFyZ2luOiBhbnk7XHJcbiAgQElucHV0KCkgcHVibGljIHNpemU6IHN0cmluZztcclxuICBASW5wdXQoKVxyXG4gIGdldCB0YWJJbmRleFZhbHVlKCk6IG51bWJlciB7XHJcbiAgICByZXR1cm4gdGhpcy5fdGFiSW5kZXhWYWx1ZTtcclxuICB9XHJcbiAgc2V0IHRhYkluZGV4VmFsdWUodmFsdWU6IG51bWJlcikge1xyXG4gICAgdGhpcy5fdGFiSW5kZXhWYWx1ZSA9IGNvZXJjZU51bWJlclByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfdGFiSW5kZXhWYWx1ZTtcclxuXHJcbiAgQE91dHB1dCgpIHB1YmxpYyBvbkNsaWNrU3VmZml4OiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBwdWJsaWMgb25DbGlja1ByZWZpeDogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgcHVibGljIG9uQ2hhbmdlOiBFdmVudEVtaXR0ZXI8c3RyaW5nPiA9IG5ldyBFdmVudEVtaXR0ZXI8c3RyaW5nPigpO1xyXG4gIEBPdXRwdXQoKSBwdWJsaWMgb25CbHVyOiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBwdWJsaWMgb25LZXlQcmVzczogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgcHJlZml4UG9pbnRlciA9IGZhbHNlO1xyXG4gIHN1ZmZpeFBvaW50ZXIgPSBmYWxzZTtcclxuXHJcbiAgbG9hZGluZyA9IG5ldyBCZWhhdmlvclN1YmplY3QoZmFsc2UpO1xyXG4gIGlzRXJyb3IgPSBuZXcgQmVoYXZpb3JTdWJqZWN0KGZhbHNlKTtcclxuICByZW5kZXJlZFZhbHVlID0gXCJcIjtcclxuICBwcml2YXRlIF92YWx1ZUNoYW5nZVRyYWNrOiBib29sZWFuO1xyXG4gIG9wdGlvbnM7XHJcbiAgdHlwZTogc3RyaW5nO1xyXG4gIGR4Y0F1dG9jb21wbGV0ZU1lbnUgPSB0aGlzLmdldEF1dG9Db21wbGV0ZVN0eWxlKCk7XHJcblxyXG4gIEBWaWV3Q2hpbGQoXCJkeGNTaW5nbGVJbnB1dFwiLCB7IHN0YXRpYzogZmFsc2UgfSkgc2luZ2xlSW5wdXQ6IEVsZW1lbnRSZWY7XHJcblxyXG4gIEBDb250ZW50Q2hpbGRyZW4oRHhjSW5wdXRQcmVmaXhJY29uQ29tcG9uZW50KVxyXG4gIGR4Y0lucHV0UHJlZml4SWNvbjogUXVlcnlMaXN0PER4Y0lucHV0UHJlZml4SWNvbkNvbXBvbmVudD47XHJcblxyXG4gIEBDb250ZW50Q2hpbGRyZW4oRHhjSW5wdXRTdWZmaXhJY29uQ29tcG9uZW50KVxyXG4gIGR4Y0lucHV0U3VmZml4SWNvbjogUXVlcnlMaXN0PER4Y0lucHV0U3VmZml4SWNvbkNvbXBvbmVudD47XHJcblxyXG4gIHNlbGVjdGlvblN0YXJ0OiBudW1iZXIgPSAwO1xyXG4gIHNlbGVjdGlvbkVuZDogbnVtYmVyID0gMDtcclxuICBjbGlja2VkOiBib29sZWFuID0gZmFsc2U7XHJcblxyXG4gIHNpemVzID0ge1xyXG4gICAgc21hbGw6IFwiNDJweFwiLFxyXG4gICAgbWVkaXVtOiBcIjI0MHB4XCIsXHJcbiAgICBsYXJnZTogXCI0ODBweFwiLFxyXG4gICAgZmlsbFBhcmVudDogXCIxMDAlXCIsXHJcbiAgfTtcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICBwcmVmaXg6IG51bGwsXHJcbiAgICBzdWZmaXg6IG51bGwsXHJcbiAgICBwcmVmaXhJY29uU3JjOiBudWxsLFxyXG4gICAgc3VmZml4SWNvblNyYzogbnVsbCxcclxuICAgIGRpc2FibGVkOiBmYWxzZSxcclxuICAgIHJlcXVpcmVkOiBmYWxzZSxcclxuICAgIGludmFsaWQ6IGZhbHNlLFxyXG4gICAgbGFiZWw6IG51bGwsXHJcbiAgICBhc3Npc3RpdmVUZXh0OiBudWxsLFxyXG4gICAgcGxhY2Vob2xkZXI6IG51bGwsXHJcbiAgICBuYW1lOiBudWxsLFxyXG4gICAgdmFsdWU6IG51bGwsXHJcbiAgICBtYXJnaW46IG51bGwsXHJcbiAgICBzaXplOiBcIm1lZGl1bVwiLFxyXG4gICAgaXNNYXNrZWQ6IGZhbHNlLFxyXG4gICAgdGFiSW5kZXhWYWx1ZTogMCxcclxuICB9KTtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSB1dGlsczogQ3NzVXRpbHMsIHByaXZhdGUgcmVmOiBDaGFuZ2VEZXRlY3RvclJlZiwgcHJpdmF0ZSBzZXJ2aWNlOiBJbnB1dFRleHRTZXJ2aWNlKSB7IH1cclxuXHJcbiAgcHVibGljIG9uVG91Y2hlZDogKCkgPT4gdm9pZCA9ICgpID0+IHsgfTtcclxuICBwdWJsaWMgb25DaGFuZ2VSZWdpc3RlciA9ICh2YWwpID0+IHsgfTtcclxuXHJcbiAgb25JbnB1dEtleVByZXNzKCRldmVudCk6dm9pZCB7XHJcbiAgICB0aGlzLm9uS2V5UHJlc3MuZW1pdCgkZXZlbnQpO1xyXG4gIH1cclxuXHJcblxyXG4gIHdyaXRlVmFsdWUodmFsOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMucmVuZGVyZWRWYWx1ZSA9IHZhbCB8fCBcIlwiO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPbkNoYW5nZShmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIgPSBmbjtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25Ub3VjaGVkKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25Ub3VjaGVkID0gZm47XHJcbiAgfVxyXG5cclxuICBzZXREaXNhYmxlZFN0YXRlKGJvb2x2OiBib29sZWFuKTogdm9pZCB7XHJcbiAgICB0aGlzLmRpc2FibGVkID0gYm9vbHY7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMucmVuZGVyZWRWYWx1ZSA9IHRoaXMudmFsdWUgfHwgXCJcIjtcclxuICAgIHRoaXMub25DaGFuZ2VSZWdpc3Rlcih0aGlzLnJlbmRlcmVkVmFsdWUpO1xyXG4gICAgdGhpcy5iaW5kQXV0b2NvbXBsZXRlT3B0aW9ucygpO1xyXG4gICAgdGhpcy5hdXRvY29tcGxldGVGdW5jdGlvbihcIlwiKTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgYmluZEF1dG9jb21wbGV0ZU9wdGlvbnMoKSB7XHJcbiAgICBpZiAodGhpcy5hdXRvY29tcGxldGVPcHRpb25zICYmIEFycmF5LmlzQXJyYXkodGhpcy5hdXRvY29tcGxldGVPcHRpb25zKSkge1xyXG4gICAgICB0aGlzLm9wdGlvbnMgPSB0aGlzLmF1dG9jb21wbGV0ZU9wdGlvbnM7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBuZ0FmdGVyVmlld0NoZWNrZWQoKTogdm9pZCB7XHJcbiAgICBpZiAodGhpcy5fdmFsdWVDaGFuZ2VUcmFjaykge1xyXG4gICAgICB0aGlzLl92YWx1ZUNoYW5nZVRyYWNrID0gZmFsc2U7XHJcbiAgICAgIHRoaXMuc2V0Q3Vyc29yU2VsZWN0aW9uKHRoaXMuc2luZ2xlSW5wdXQpO1xyXG4gICAgfVxyXG5cclxuICAgIGlmICh0aGlzLmR4Y0lucHV0UHJlZml4SWNvbiAmJiB0aGlzLmR4Y0lucHV0UHJlZml4SWNvbi5sZW5ndGggIT09IDApIHtcclxuICAgICAgdGhpcy5wcmVmaXhJY29uU3JjID0gXCJcIjtcclxuICAgIH1cclxuXHJcbiAgICBpZiAodGhpcy5keGNJbnB1dFN1ZmZpeEljb24gJiYgdGhpcy5keGNJbnB1dFN1ZmZpeEljb24ubGVuZ3RoICE9PSAwKSB7XHJcbiAgICAgIHRoaXMuc3VmZml4SWNvblNyYyA9IFwiXCI7XHJcbiAgICB9XHJcblxyXG4gICAgdGhpcy5yZWYuZGV0ZWN0Q2hhbmdlcygpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGlmICh0aGlzLmlzTWFza2VkKSB7XHJcbiAgICAgIHRoaXMudHlwZSA9IFwicGFzc3dvcmRcIjtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMudHlwZSA9IFwidGV4dFwiO1xyXG4gICAgfVxyXG4gICAgdGhpcy5pc0Rpc2FibGVkID0gdGhpcy5kaXNhYmxlZDtcclxuXHJcbiAgICB0aGlzLnJlbmRlcmVkVmFsdWUgPSB0aGlzLnZhbHVlIHx8IFwiXCI7XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIodGhpcy5yZW5kZXJlZFZhbHVlKTtcclxuICAgIHRoaXMubGFiZWwgPSB0aGlzLmxhYmVsIHx8IFwiXCI7XHJcblxyXG4gICAgdGhpcy5zZXJ2aWNlLnNldElzRGlzYWJsZWQodGhpcy5kaXNhYmxlZCk7XHJcblxyXG4gICAgaWYgKFxyXG4gICAgICB0aGlzLm9uQ2xpY2tTdWZmaXgub2JzZXJ2ZXJzICE9PSB1bmRlZmluZWQgJiZcclxuICAgICAgdGhpcy5vbkNsaWNrU3VmZml4Lm9ic2VydmVycy5sZW5ndGggIT09IDBcclxuICAgICkge1xyXG4gICAgICB0aGlzLnN1ZmZpeFBvaW50ZXIgPSB0cnVlO1xyXG4gICAgfVxyXG5cclxuICAgIGlmIChcclxuICAgICAgdGhpcy5vbkNsaWNrUHJlZml4Lm9ic2VydmVycyAhPT0gdW5kZWZpbmVkICYmXHJcbiAgICAgIHRoaXMub25DbGlja1ByZWZpeC5vYnNlcnZlcnMubGVuZ3RoICE9PSAwXHJcbiAgICApIHtcclxuICAgICAgdGhpcy5wcmVmaXhQb2ludGVyID0gdHJ1ZTtcclxuICAgIH1cclxuXHJcbiAgICBjb25zdCBpbnB1dHMgPSBPYmplY3Qua2V5cyhjaGFuZ2VzKS5yZWR1Y2UoKHJlc3VsdCwgaXRlbSkgPT4ge1xyXG4gICAgICByZXN1bHRbaXRlbV0gPSBjaGFuZ2VzW2l0ZW1dLmN1cnJlbnRWYWx1ZTtcclxuICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgIH0sIHt9KTtcclxuXHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gICAgdGhpcy5fdmFsdWVDaGFuZ2VUcmFjayA9IHRydWU7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25DaGFuZ2VkKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLmNsaWNrZWQgPSBmYWxzZTtcclxuICAgIHRoaXMuc2VsZWN0aW9uU3RhcnQgPSAkZXZlbnQudGFyZ2V0LnNlbGVjdGlvblN0YXJ0O1xyXG4gICAgdGhpcy5zZWxlY3Rpb25FbmQgPSAkZXZlbnQudGFyZ2V0LnNlbGVjdGlvbkVuZDtcclxuICAgIHRoaXMub25DaGFuZ2UuZW1pdCgkZXZlbnQudGFyZ2V0LnZhbHVlKTtcclxuICAgIHRoaXMuYXV0b2NvbXBsZXRlRnVuY3Rpb24oJGV2ZW50LnRhcmdldC52YWx1ZSk7XHJcbiAgICBpZiAodGhpcy52YWx1ZSA9PT0gdW5kZWZpbmVkIHx8IHRoaXMudmFsdWUgPT09IG51bGwpIHtcclxuICAgICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gJGV2ZW50LnRhcmdldC52YWx1ZTtcclxuICAgICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHRoaXMucmVuZGVyZWRWYWx1ZSk7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICAkZXZlbnQudGFyZ2V0LnZhbHVlID0gdGhpcy5yZW5kZXJlZFZhbHVlO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uQ2xpY2tPcHRpb24oJGV2ZW50OiBhbnkpIHtcclxuICAgIHRoaXMub25DaGFuZ2UuZW1pdCgkZXZlbnQpO1xyXG4gICAgaWYgKHRoaXMudmFsdWUgPT09IHVuZGVmaW5lZCB8fCB0aGlzLnZhbHVlID09PSBudWxsKSB7XHJcbiAgICAgIHRoaXMucmVuZGVyZWRWYWx1ZSA9ICRldmVudDtcclxuICAgICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHRoaXMucmVuZGVyZWRWYWx1ZSk7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLnNpbmdsZUlucHV0Lm5hdGl2ZUVsZW1lbnQudmFsdWUgPSB0aGlzLnJlbmRlcmVkVmFsdWU7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBhdXRvY29tcGxldGVGdW5jdGlvbih2YWx1ZSkge1xyXG4gICAgaWYgKFxyXG4gICAgICB2YWx1ZSAhPT0gdW5kZWZpbmVkICYmXHJcbiAgICAgIHRoaXMuYXV0b2NvbXBsZXRlT3B0aW9ucyAmJlxyXG4gICAgICBBcnJheS5pc0FycmF5KHRoaXMuYXV0b2NvbXBsZXRlT3B0aW9ucylcclxuICAgICkge1xyXG4gICAgICBjb25zdCBpbnB1dFZhbHVlID0gdmFsdWUudG9Mb3dlckNhc2UoKTtcclxuICAgICAgdGhpcy5vcHRpb25zID0gdGhpcy5hdXRvY29tcGxldGVPcHRpb25zLmZpbHRlcigob3B0aW9uKSA9PlxyXG4gICAgICAgIG9wdGlvbi50b0xvd2VyQ2FzZSgpLmluY2x1ZGVzKGlucHV0VmFsdWUpXHJcbiAgICAgICk7XHJcbiAgICB9IGVsc2UgaWYgKFxyXG4gICAgICB0aGlzLmF1dG9jb21wbGV0ZU9wdGlvbnMgJiZcclxuICAgICAgdHlwZW9mIHRoaXMuYXV0b2NvbXBsZXRlT3B0aW9ucyA9PT0gXCJmdW5jdGlvblwiXHJcbiAgICApIHtcclxuICAgICAgdGhpcy5sb2FkaW5nLm5leHQodHJ1ZSk7XHJcbiAgICAgIHRoaXMuaXNFcnJvci5uZXh0KGZhbHNlKTtcclxuICAgICAgdGhpcy5hdXRvY29tcGxldGVPcHRpb25zKHZhbHVlKS5zdWJzY3JpYmUoXHJcbiAgICAgICAgKGF1dG9jb21wbGV0ZU9wdGlvbnNMaXN0KSA9PiB7XHJcbiAgICAgICAgICB0aGlzLm9wdGlvbnMgPSBhdXRvY29tcGxldGVPcHRpb25zTGlzdDtcclxuICAgICAgICAgIHRoaXMucmVmLm1hcmtGb3JDaGVjaygpO1xyXG4gICAgICAgICAgdGhpcy5sb2FkaW5nLm5leHQoZmFsc2UpO1xyXG4gICAgICAgIH0sXHJcbiAgICAgICAgKGVycikgPT4ge1xyXG4gICAgICAgICAgdGhpcy5pc0Vycm9yLm5leHQodHJ1ZSk7XHJcbiAgICAgICAgICB0aGlzLmxvYWRpbmcubmV4dChmYWxzZSk7XHJcbiAgICAgICAgICB0aGlzLnJlZi5tYXJrRm9yQ2hlY2soKTtcclxuICAgICAgICB9XHJcbiAgICAgICk7XHJcbiAgICB9IGVsc2UgaWYgKHRoaXMuYXV0b2NvbXBsZXRlT3B0aW9ucykge1xyXG4gICAgICB0aGlzLmlzRXJyb3IubmV4dCh0cnVlKTtcclxuICAgICAgdGhpcy5sb2FkaW5nLm5leHQoZmFsc2UpO1xyXG4gICAgICB0aGlzLnJlZi5tYXJrRm9yQ2hlY2soKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIC8qKlxyXG4gICAqIGludGVybmFsIGNsaWNrIGV2ZW50IGhhbmRsZXJcclxuICAgKlxyXG4gICAqIEBwYXJhbSAkZXZlbnRcclxuICAgKi9cclxuICBwdWJsaWMgb25DbGlja0hhbmRsZSgkZXZlbnQpOiB2b2lkIHtcclxuICAgIHRoaXMuY2xpY2tlZCA9IHRydWU7XHJcbiAgfVxyXG5cclxuICAvKipcclxuICAgKkV4ZWN1dGVkIHdoZW4gaW5wdXQgbG9zdCB0aGUgZm9jdXNcclxuICAgKi9cclxuICBwdWJsaWMgb25CbHVySGFuZGxlKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQmx1ci5lbWl0KHRoaXMucmVuZGVyZWRWYWx1ZSk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25DbGlja1N1ZmZpeEhhbmRsZXIoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25DbGlja1N1ZmZpeC5lbWl0KCRldmVudCk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25DbGlja1ByZWZpeEhhbmRsZXIoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25DbGlja1ByZWZpeC5lbWl0KCRldmVudCk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIHNldEN1cnNvclNlbGVjdGlvbihpbnB1dDogRWxlbWVudFJlZikge1xyXG4gICAgaWYgKCF0aGlzLmNsaWNrZWQgJiYgaW5wdXQpIHtcclxuICAgICAgaW5wdXQubmF0aXZlRWxlbWVudC5zZWxlY3Rpb25TdGFydCA9IHRoaXMuc2VsZWN0aW9uU3RhcnQ7XHJcbiAgICAgIGlucHV0Lm5hdGl2ZUVsZW1lbnQuc2VsZWN0aW9uRW5kID0gdGhpcy5zZWxlY3Rpb25FbmQ7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBjYWxjdWxhdGVXaWR0aChpbnB1dHMpIHtcclxuICAgIGlmIChpbnB1dHMuc2l6ZSA9PT0gXCJmaWxsUGFyZW50XCIpIHtcclxuICAgICAgcmV0dXJuIHRoaXMudXRpbHMuY2FsY3VsYXRlV2lkdGgodGhpcy5zaXplcywgaW5wdXRzKTtcclxuICAgIH1cclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIHdpZHRoOiAke3RoaXMuc2l6ZXNbaW5wdXRzLnNpemVdfTtcclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBnZXRTdHlsZU9uQ2xpY2tQcmVmaXhJY29uKCkge1xyXG4gICAgaWYgKHRoaXMucHJlZml4UG9pbnRlcikge1xyXG4gICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgICY6Zm9jdXMge1xyXG4gICAgICAgICAgb3V0bGluZTogLXdlYmtpdC1mb2N1cy1yaW5nLWNvbG9yIGF1dG8gMXB4O1xyXG4gICAgICAgICAgb3V0bGluZS1jb2xvcjogdmFyKC0taW5wdXRUZXh0LWZvY3VzQ29sb3IpO1xyXG4gICAgICAgIH1cclxuICAgICAgICBjdXJzb3I6IHBvaW50ZXI7XHJcbiAgICAgIGA7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgICY6Zm9jdXMge1xyXG4gICAgICAgICAgb3V0bGluZTogbm9uZTtcclxuICAgICAgICB9XHJcbiAgICAgICAgY3Vyc29yOiBkZWZhdWx0O1xyXG4gICAgICBgO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZ2V0U3R5bGVPbkNsaWNrU3VmZml4SWNvbigpIHtcclxuICAgIGlmICh0aGlzLnN1ZmZpeFBvaW50ZXIpIHtcclxuICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICAmOmZvY3VzIHtcclxuICAgICAgICAgIG91dGxpbmU6IC13ZWJraXQtZm9jdXMtcmluZy1jb2xvciBhdXRvIDFweDtcclxuICAgICAgICAgIG91dGxpbmUtY29sb3I6IHZhcigtLWlucHV0VGV4dC1mb2N1c0NvbG9yKTtcclxuICAgICAgICB9XHJcbiAgICAgICAgY3Vyc29yOiBwb2ludGVyO1xyXG4gICAgICBgO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICAmOmZvY3VzIHtcclxuICAgICAgICAgIG91dGxpbmU6IG5vbmU7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGN1cnNvcjogZGVmYXVsdDtcclxuICAgICAgYDtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGdldER5bmFtaWNTdHlsZShpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIG1pbi1oZWlnaHQ6IDM0cHg7XHJcbiAgICAgIG1heC1oZWlnaHQ6IDc0cHg7XHJcbiAgICAgICR7dGhpcy5jYWxjdWxhdGVXaWR0aChpbnB1dHMpfVxyXG4gICAgICAke3RoaXMudXRpbHMuZ2V0TWFyZ2lucyhpbnB1dHMubWFyZ2luKX1cclxuICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICAgIGZvbnQtZmFtaWx5OiB2YXIoLS1mb250RmFtaWx5KTtcclxuICAgICAgZHhjLWlucHV0LXByZWZpeC1pY29uLFxyXG4gICAgICBkeGMtaW5wdXQtc3VmZml4LWljb24ge1xyXG4gICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgY3Vyc29yOiBkZWZhdWx0O1xyXG4gICAgICAgICY6Zm9jdXMge1xyXG4gICAgICAgICAgb3V0bGluZTogbm9uZTtcclxuICAgICAgICB9XHJcbiAgICAgICAgLmNvbnRhaW5lckljb24ge1xyXG4gICAgICAgICAgJjpmb2N1cyB7XHJcbiAgICAgICAgICAgIG91dGxpbmU6IG5vbmU7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIGR4Yy1pbnB1dC1wcmVmaXgtaWNvbiB7XHJcbiAgICAgICAgbWFyZ2luLXJpZ2h0OiAxMnB4O1xyXG4gICAgICB9XHJcbiAgICAgIGR4Yy1pbnB1dC1zdWZmaXgtaWNvbiB7XHJcbiAgICAgICAgbWFyZ2luLWxlZnQ6IDhweDtcclxuICAgICAgICBtYXJnaW4tcmlnaHQ6IDhweDtcclxuICAgICAgfVxyXG4gICAgICAub25DbGlja0ljb25FbGVtZW50IHtcclxuICAgICAgICBjdXJzb3I6IHBvaW50ZXIgIWltcG9ydGFudDtcclxuICAgICAgICAuY29udGFpbmVySWNvbiB7XHJcbiAgICAgICAgICAmOmZvY3VzIHtcclxuICAgICAgICAgICAgb3V0bGluZTogLXdlYmtpdC1mb2N1cy1yaW5nLWNvbG9yIGF1dG8gMXB4ICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgICAgIG91dGxpbmUtY29sb3I6IHZhcigtLWlucHV0VGV4dC1mb2N1c0NvbG9yKSAhaW1wb3J0YW50O1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICAucHJlZml4RWxlbWVudCB7XHJcbiAgICAgICAgbWFyZ2luLXJpZ2h0OiAxMnB4O1xyXG4gICAgICAgICR7dGhpcy5nZXRTdHlsZU9uQ2xpY2tQcmVmaXhJY29uKCl9XHJcbiAgICAgIH1cclxuICAgICAgLnN1ZmZpeEVsZW1lbnQge1xyXG4gICAgICAgIG1hcmdpbi1sZWZ0OiA4cHg7XHJcbiAgICAgICAgbWFyZ2luLXJpZ2h0OiA4cHg7XHJcbiAgICAgICAgJHt0aGlzLmdldFN0eWxlT25DbGlja1N1ZmZpeEljb24oKX1cclxuICAgICAgfVxyXG4gICAgICAmLmRpc2FibGVkIHtcclxuICAgICAgICBjdXJzb3I6IG5vdC1hbGxvd2VkO1xyXG4gICAgICAgIGR4Yy1pbnB1dC1wcmVmaXgtaWNvbixcclxuICAgICAgICBkeGMtaW5wdXQtc3VmZml4LWljb24ge1xyXG4gICAgICAgICAgLmNvbnRhaW5lckljb24ge1xyXG4gICAgICAgICAgICBmaWxsOiB2YXIoLS1pbnB1dFRleHQtZGlzYWJsZWRGb250Q29sb3IpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgICAucHJlZml4RWxlbWVudCxcclxuICAgICAgICAuc3VmZml4RWxlbWVudCB7XHJcbiAgICAgICAgICBmaWxsOiB2YXIoLS1pbnB1dFRleHQtZGlzYWJsZWRGb250Q29sb3IpO1xyXG4gICAgICAgICAgY29sb3I6IHZhcigtLWlucHV0VGV4dC1kaXNhYmxlZEZvbnRDb2xvcik7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIC5tYXQtZm9ybS1maWVsZC5tYXQtZm9jdXNlZCAubWF0LWZvcm0tZmllbGQtbGFiZWwge1xyXG4gICAgICAgIGNvbG9yOiB2YXIoLS1pbnB1dFRleHQtZm9jdXNDb2xvcikgIWltcG9ydGFudDtcclxuICAgICAgfVxyXG4gICAgICAubWF0LWZvcm0tZmllbGQubWF0LWZvY3VzZWQgLm1hdC1mb3JtLWZpZWxkLXJpcHBsZSB7XHJcbiAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogJHt0aGlzLmludmFsaWRcclxuICAgICAgICA/IFwidmFyKC0taW5wdXRUZXh0LWVycm9yKSAhaW1wb3J0YW50XCJcclxuICAgICAgICA6IFwidmFyKC0taW5wdXRUZXh0LWZvY3VzQ29sb3IpICFpbXBvcnRhbnRcIn07XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1mb3JtLWZpZWxkIHtcclxuICAgICAgICBmb250LWZhbWlseTogdmFyKC0tZm9udEZhbWlseSk7XHJcbiAgICAgICAgbGluZS1oZWlnaHQ6IHVuc2V0O1xyXG4gICAgICAgIHdpZHRoOiAxMDAlO1xyXG4gICAgICAgIG1heC1oZWlnaHQ6IDc0cHg7XHJcbiAgICAgICAgaW5wdXQge1xyXG4gICAgICAgICAgbWluLWhlaWdodDogMjJweDtcclxuICAgICAgICAgIHRleHQtb3ZlcmZsb3c6IGVsbGlwc2lzO1xyXG4gICAgICAgICAgY29sb3I6IHZhcigtLWlucHV0VGV4dC1mb250Q29sb3IpO1xyXG4gICAgICAgIH1cclxuICAgICAgICBpbWcsXHJcbiAgICAgICAgc3ZnIHtcclxuICAgICAgICAgIHdpZHRoOiAyMHB4O1xyXG4gICAgICAgICAgaGVpZ2h0OiAyMHB4O1xyXG4gICAgICAgIH1cclxuICAgICAgICAmLmRpc2FibGVkIHtcclxuICAgICAgICAgIHBvaW50ZXItZXZlbnRzOiBub25lO1xyXG4gICAgICAgICAgLm1hdC1oaW50IHtcclxuICAgICAgICAgICAgY29sb3I6IHZhcigtLWlucHV0VGV4dC1kaXNhYmxlZEZvbnRDb2xvcik7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICAubWF0LWZvcm0tZmllbGQtdW5kZXJsaW5lIHtcclxuICAgICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0taW5wdXRUZXh0LWRpc2FibGVkRm9udENvbG9yKSAhaW1wb3J0YW50O1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgLm1hdC1mb3JtLWZpZWxkLWVtcHR5IG1hdC1sYWJlbCB7XHJcbiAgICAgICAgICAgIGNvbG9yOiB2YXIoLS1pbnB1dFRleHQtZGlzYWJsZWRGb250Q29sb3IpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgJi5tYXQtZm9jdXNlZCAubWF0LWZvcm0tZmllbGQtZW1wdHkgbWF0LWxhYmVsIHtcclxuICAgICAgICAgICAgY29sb3I6IHZhcigtLWlucHV0VGV4dC1kaXNhYmxlZEZvbnRDb2xvcik7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICAubWF0LWZvcm0tZmllbGQtbGFiZWw6bm90KC5tYXQtZm9ybS1maWVsZC1lbXB0eSkgbWF0LWxhYmVsIHtcclxuICAgICAgICAgICAgY29sb3I6IHZhcigtLWlucHV0VGV4dC1kaXNhYmxlZEZvbnRDb2xvcik7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICAubWF0LWZvcm0tZmllbGQtd3JhcHBlciB7XHJcbiAgICAgICAgICAgIC5tYXQtZm9ybS1maWVsZC1mbGV4IHtcclxuICAgICAgICAgICAgICAubWF0LWZvcm0tZmllbGQtaW5maXggaW5wdXQge1xyXG4gICAgICAgICAgICAgICAgY29sb3I6IHZhcigtLWlucHV0VGV4dC1kaXNhYmxlZEZvbnRDb2xvcik7XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcblxyXG4gICAgICBsYWJlbC5tYXQtZm9ybS1maWVsZC1sYWJlbCB7XHJcbiAgICAgICAgY29sb3I6IHZhcigtLWlucHV0VGV4dC1mb250Q29sb3IpO1xyXG4gICAgICB9XHJcbiAgICAgIGlucHV0OjpwbGFjZWhvbGRlciB7XHJcbiAgICAgICAgY29sb3I6IHZhcigtLWlucHV0VGV4dC1wbGFjZWhvbGRlckNvbG9yKTtcclxuICAgICAgfVxyXG4gICAgICAke3RoaXMuaW52YWxpZFxyXG4gICAgICAgID8gdGhpcy5nZXRJbnZhbGlkU3R5bGUoKVxyXG4gICAgICAgIDogY3NzYFxyXG4gICAgICAgICAgICAubWF0LWhpbnQge1xyXG4gICAgICAgICAgICAgIGNvbG9yOiB2YXIoLS1pbnB1dFRleHQtZm9udENvbG9yKTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICAubWF0LWZvcm0tZmllbGQtdW5kZXJsaW5lIHtcclxuICAgICAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1pbnB1dFRleHQtZm9udENvbG9yKSAhaW1wb3J0YW50O1xyXG4gICAgICAgICAgICAgIC5tYXQtZm9ybS1maWVsZC1yaXBwbGUge1xyXG4gICAgICAgICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0taW5wdXRUZXh0LWZvbnRDb2xvcikgIWltcG9ydGFudDtcclxuICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIGB9XHJcbiAgICAgIC5tYXQtZm9ybS1maWVsZCB7XHJcbiAgICAgICAgJi5tYXQtZm9ybS1maWVsZC1zaG91bGQtZmxvYXQge1xyXG4gICAgICAgICAgLm1hdC1mb3JtLWZpZWxkLWluZml4IHtcclxuICAgICAgICAgICAgcGFkZGluZy1ib3R0b206IDdweDtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIG1hdC1sYWJlbCB7XHJcbiAgICAgICAgICAgIGZvbnQtc2l6ZTogMTVweDtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgICAgLm1hdC1mb3JtLWZpZWxkLWxhYmVsLXdyYXBwZXIge1xyXG4gICAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICAgIC5tYXQtZm9ybS1maWVsZC1sYWJlbCB7XHJcbiAgICAgICAgICAgIGZsZXgtZGlyZWN0aW9uOiByb3ctcmV2ZXJzZTtcclxuICAgICAgICAgICAganVzdGlmeS1jb250ZW50OiBmbGV4LWVuZDtcclxuICAgICAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICAgICAgc3BhbiB7XHJcbiAgICAgICAgICAgICAgY29sb3I6IHZhcigtLWlucHV0VGV4dC1lcnJvcik7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgICAgLm1hdC1mb3JtLWZpZWxkLXN1YnNjcmlwdC13cmFwcGVyIHtcclxuICAgICAgICAgIG1hcmdpbi10b3A6IDZweDtcclxuICAgICAgICB9XHJcbiAgICAgICAgLm1hdC1mb3JtLWZpZWxkLWluZml4IHtcclxuICAgICAgICAgIHBhZGRpbmctdG9wOiA2cHg7XHJcbiAgICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICAubWF0LWZvcm0tZmllbGQtZmxleCB7XHJcbiAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgICAubWF0LWZvcm0tZmllbGQtaW5maXgge1xyXG4gICAgICAgICAgYm9yZGVyLXRvcDogdW5zZXQ7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgZ2V0SW52YWxpZFN0eWxlKCkge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgLm1hdC1oaW50IHtcclxuICAgICAgICBjb2xvcjogdmFyKC0taW5wdXRUZXh0LWVycm9yKTtcclxuICAgICAgfVxyXG4gICAgICAubWF0LWZvcm0tZmllbGQtcmlwcGxlIHtcclxuICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1pbnB1dFRleHQtZXJyb3IpICFpbXBvcnRhbnQ7XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1mb3JtLWZpZWxkLXVuZGVybGluZSB7XHJcbiAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0taW5wdXRUZXh0LWZvbnRDb2xvcikgIWltcG9ydGFudDtcclxuICAgICAgICAmOmZvY3VzIHtcclxuICAgICAgICAgIG91dGxpbmU6IC13ZWJraXQtZm9jdXMtcmluZy1jb2xvciBhdXRvIDFweDtcclxuICAgICAgICAgIG91dGxpbmUtY29sb3I6IHZhcigtLWlucHV0VGV4dC1lcnJvcik7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIC5tYXQtZm9ybS1maWVsZC5tYXQtZm9ybS1maWVsZC1zaG91bGQtZmxvYXQgbWF0LWxhYmVsIHtcclxuICAgICAgICBjb2xvcjogdmFyKC0taW5wdXRUZXh0LWVycm9yKSAhaW1wb3J0YW50O1xyXG4gICAgICB9XHJcbiAgICAgICYubWF0LWZvY3VzZWQgLm1hdC1mb3JtLWZpZWxkLWVtcHR5IG1hdC1sYWJlbCB7XHJcbiAgICAgICAgY29sb3I6IHZhcigtLWlucHV0VGV4dC1lcnJvcik7XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1mb3JtLWZpZWxkLWxhYmVsOm5vdCgubWF0LWZvcm0tZmllbGQtZW1wdHkpIG1hdC1sYWJlbCB7XHJcbiAgICAgICAgY29sb3I6IHZhcigtLWlucHV0VGV4dC1lcnJvcik7XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBnZXRBdXRvQ29tcGxldGVTdHlsZSgpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgICY6Oi13ZWJraXQtc2Nyb2xsYmFyIHtcclxuICAgICAgICB3aWR0aDogM3B4O1xyXG4gICAgICB9XHJcbiAgICAgICY6Oi13ZWJraXQtc2Nyb2xsYmFyLXRyYWNrIHtcclxuICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1pbnB1dFRleHQtc2Nyb2xsQmFyVHJhY2tDb2xvcik7XHJcbiAgICAgICAgb3BhY2l0eTogMC4zNDtcclxuICAgICAgICBib3JkZXItcmFkaXVzOiAzcHg7XHJcbiAgICAgIH1cclxuICAgICAgJjo6LXdlYmtpdC1zY3JvbGxiYXItdGh1bWIge1xyXG4gICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLWlucHV0VGV4dC1zY3JvbGxCYXJUaHVtYkNvbG9yKTtcclxuICAgICAgICBib3JkZXItcmFkaXVzOiAzcHg7XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1vcHRpb24ge1xyXG4gICAgICAgIGNvbG9yOiB2YXIoLS1pbnB1dFRleHQtaG92ZXJPcHRpb25Db2xvcik7XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1vcHRpb24ubWF0LXNlbGVjdGVkOm5vdCg6aG92ZXIpOm5vdCgubWF0LW9wdGlvbi1kaXNhYmxlZCkge1xyXG4gICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcihcclxuICAgICAgICAgIC0taW5wdXRUZXh0LXNlbGVjdGVkT3B0aW9uQmFja2dyb3VuZENvbG9yXHJcbiAgICAgICAgKSAhaW1wb3J0YW50O1xyXG4gICAgICAgIGNvbG9yOiB2YXIoLS1pbnB1dFRleHQtaG92ZXJPcHRpb25Db2xvcik7XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1vcHRpb246aG92ZXI6bm90KC5tYXQtb3B0aW9uLWRpc2FibGVkKSxcclxuICAgICAgLm1hdC1vcHRpb246Zm9jdXM6bm90KC5tYXQtb3B0aW9uLWRpc2FibGVkKSB7XHJcbiAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0taW5wdXRUZXh0LXNlbGVjdGVkT3B0aW9uQmFja2dyb3VuZENvbG9yKTtcclxuICAgICAgICBjb2xvcjogdmFyKC0taW5wdXRUZXh0LWhvdmVyT3B0aW9uQ29sb3IpO1xyXG4gICAgICB9XHJcbiAgICAgIC5lcnJvck9wdGlvbiB7XHJcbiAgICAgICAgLm1hdC1vcHRpb24tdGV4dCB7XHJcbiAgICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgICAgIGp1c3RpZnktY29udGVudDogc3BhY2UtYmV0d2VlbjtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG59XHJcbiJdfQ==