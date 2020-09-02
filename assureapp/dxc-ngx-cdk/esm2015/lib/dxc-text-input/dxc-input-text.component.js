/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-text-input/dxc-input-text.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, HostBinding, Input, Output, EventEmitter, ChangeDetectionStrategy, ViewChild } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import { ElementRef, ChangeDetectorRef } from "@angular/core";
import { FormControl } from "@angular/forms";
export class DxcTextInputComponent {
    /**
     * @param {?} utils
     * @param {?} ref
     */
    constructor(utils, ref) {
        this.utils = utils;
        this.ref = ref;
        this.isLight = true;
        this.isDark = false;
        this.isDisabled = false;
        this.type = 'text';
        this.theme = "light";
        this.disabled = false;
        this.required = false;
        this.invalid = false;
        this.toolTip = '';
        this.toolTipPosition = 'below';
        this.onClickSuffix = new EventEmitter();
        this.onClickPrefix = new EventEmitter();
        this.onChange = new EventEmitter();
        this.onBlur = new EventEmitter();
        this.loading = new BehaviorSubject(false);
        this.renderedValue = "";
        this.options = [];
        this.dxcAutocompleteMenu = this.getAutoCompleteStyle();
        this.selectionStart = 0;
        this.selectionEnd = 0;
        this.clicked = false;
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
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.renderedValue = this.value;
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        this.bindAutocompleteOptions();
        this.autocompleteFunction("");
    }
    /**
     * @private
     * @return {?}
     */
    bindAutocompleteOptions() {
        if (this.autocompleteOptions && Array.isArray(this.autocompleteOptions)) {
            this.options = this.autocompleteOptions;
        }
    }
    /**
     * @return {?}
     */
    ngAfterViewChecked() {
        if (this._valueChangeTrack) {
            this._valueChangeTrack = false;
            this.setCursorSelection(this.singleInput);
        }
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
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
        this.label = this.label || "";
        this.matcher.setInvalid(this.invalid);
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
        this._valueChangeTrack = true;
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onChanged($event) {
        this.clicked = false;
        if (this.type !== 'number') {
            this.selectionStart = $event.target.selectionStart;
            this.selectionEnd = $event.target.selectionEnd;
        }
        this.onChange.emit($event.target.value);
        this.autocompleteFunction($event.target.value);
        if (this.value === undefined || this.value === null) {
            this.renderedValue = $event.target.value;
        }
        else {
            $event.target.value = this.renderedValue;
        }
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onClickOption($event) {
        this.onChange.emit($event);
        if (this.value === undefined || this.value === null) {
            this.renderedValue = $event;
        }
        else {
            this.singleInput.nativeElement.value = this.renderedValue;
        }
    }
    /**
     * @param {?} value
     * @return {?}
     */
    autocompleteFunction(value) {
        if (value &&
            value !== undefined &&
            this.autocompleteOptions &&
            Array.isArray(this.autocompleteOptions)) {
            /** @type {?} */
            const inputValue = value.toLowerCase();
            this.options = this.autocompleteOptions.filter((/**
             * @param {?} option
             * @return {?}
             */
            option => option.toLowerCase().includes(inputValue)));
        }
        else if (this.autocompleteOptions &&
            typeof this.autocompleteOptions === "function") {
            this.loading.next(true);
            this.autocompleteOptions(value).subscribe((/**
             * @param {?} autocompleteOptionsList
             * @return {?}
             */
            autocompleteOptionsList => {
                this.options = autocompleteOptionsList;
                this.ref.markForCheck();
                this.loading.next(false);
            }), (/**
             * @param {?} err
             * @return {?}
             */
            err => (this.options = ["Error"])));
        }
    }
    /**
     * internal click event handler
     *
     * @param {?} $event
     * @return {?}
     */
    onClickHandle($event) {
        this.clicked = true;
    }
    /**
     * Executed when input lost the focus
     * @param {?} $event
     * @return {?}
     */
    onBlurHandle($event) {
        this.onBlur.emit(this.renderedValue);
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onClickSuffixHandler($event) {
        this.onClickSuffix.emit($event);
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onClickPrefixHandler($event) {
        this.onClickPrefix.emit($event);
    }
    /**
     * @private
     * @param {?} input
     * @return {?}
     */
    setCursorSelection(input) {
        if (!this.clicked && input && this.type !== 'number') {
            input.nativeElement.selectionStart = this.selectionStart;
            input.nativeElement.selectionEnd = this.selectionEnd;
        }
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
    /**
     * @return {?}
     */
    getAutoCompleteStyle() {
        return css `
      &::-webkit-scrollbar {
        width: 3px;
      }
      &::-webkit-scrollbar-track {
        background-color: var(--lightGrey, #d9d9d9);
        border-radius: 3px;
      }
      &::-webkit-scrollbar-thumb {
        background-color: var(--darkGrey, #666666);
        border-radius: 3px;
      }
    `;
    }
}
DxcTextInputComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-input-text",
                template: "<mat-form-field [class.invalid]=\"invalid\" [class.disabled]=\"disabled\" appearance=\"standard\">\r\n  <span matPrefix (click)=\"onClickPrefixHandler($event)\" class=\"prefixElement\" *ngIf=\"prefix && !prefixIconSrc\">\r\n    {{ prefix }}</span>\r\n  <img matPrefix (click)=\"onClickPrefixHandler($event)\" class=\"prefixElement\" *ngIf=\"prefixIconSrc\"\r\n    src=\"{{ prefixIconSrc }}\" />\r\n  <mat-label *ngIf=\"label\">{{ label }}</mat-label>\r\n  <input matInput #dxcSingleInput [value]=\"renderedValue\" (input)=\"onChanged($event)\" (blur)=\"onBlurHandle($event)\"\r\n    (click)=\"onClickHandle($event)\" [required]=\"required\" [name]=\"name\" [type]=\"type\" [errorStateMatcher]=\"matcher\"\r\n    [placeholder]=\"placeholder\" [formControl]=\"formControl\" [attr.aria-label]=\"label\"\r\n    [attr.aria-labelledby]=\"arialabelledby\" [attr.minLength]=\"minLength\" [attr.min]=\"min\" [matTooltip]=\"toolTip\"\r\n    [matTooltipPosition]=\"toolTipPosition\" [attr.max]=\"max\" [attr.maxLength]=\"maxLength\" />\r\n  <span matSuffix (click)=\"onClickSuffixHandler($event)\" class=\"suffixElement\"\r\n    *ngIf=\"suffix && !suffixIconSrc\">{{ suffix }}</span>\r\n  <img matSuffix (click)=\"onClickSuffixHandler($event)\" class=\"suffixElement\" *ngIf=\"suffixIconSrc\"\r\n    src=\"{{ suffixIconSrc }}\" />\r\n  <mat-hint *ngIf=\"assistiveText\">{{ assistiveText }}</mat-hint>\r\n</mat-form-field>\r\n\r\n<mat-autocomplete [class]=\"dxcAutocompleteMenu\" #auto=\"matAutocomplete\">\r\n  <ng-container *ngIf=\"!loading.getValue()\">\r\n    <mat-option (click)=\"onClickOption(option)\" *ngFor=\"let option of options\" [value]=\"option\">{{ option }}\r\n    </mat-option>\r\n  </ng-container>\r\n  <ng-container *ngIf=\"loading.getValue()\">\r\n    <mat-option disabled=true>Searching... </mat-option>\r\n  </ng-container>\r\n</mat-autocomplete>\r\n",
                changeDetection: ChangeDetectionStrategy.OnPush,
                providers: [CssUtils],
                styles: [":host.dxc-light .mat-form-field.disabled{pointer-events:none}:host.dxc-light .mat-form-field.disabled ::ng-deep .mat-hint{color:var(--lightGrey,#d9d9d9)}:host.dxc-light .mat-form-field.disabled ::ng-deep .mat-form-field-underline{background-color:var(--lightGrey,#d9d9d9)}:host.dxc-light .mat-form-field.disabled ::ng-deep .mat-form-field-empty mat-label{color:var(--lightGrey,#d9d9d9)}:host.dxc-light .mat-form-field.disabled ::ng-deep.mat-focused .mat-form-field-empty mat-label{color:var(--lightGrey,#d9d9d9)}:host.dxc-light .mat-form-field.disabled ::ng-deep .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--lightGrey,#d9d9d9)}:host.dxc-light ::ng-deep .mat-form-field-underline{background-color:var(--black,#000)}:host.dxc-light ::ng-deep label.mat-form-field-label:not(.mat-form-field-empty){color:var(--black,#000)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-hint{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-underline{background-color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-empty mat-label{color:var(--darkGrey,#666)}:host.dxc-light ::ng-deep .mat-form-field-invalid.mat-focused .mat-form-field-empty mat-label{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--darkRed,#d0011b)}", ":host.dxc-dark .mat-hint,:host.dxc-dark mat-form-field,:host.dxc-dark mat-label{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark input{caret-color:var(--white,#fff)}:host.dxc-dark ::ng-deep .mat-form-field-underline{background-color:var(--white,#fff)}:host.dxc-dark ::ng-deep .mat-focused .mat-form-field-empty mat-label{color:var(--white,#fff)}:host.dxc-dark ::ng-deep label.mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--white,#fff)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-hint{color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-ripple,:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-underline{background-color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-empty mat-label{color:var(--white,#fff)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid.mat-focused .mat-form-field-empty mat-label{color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--lightRed,#ff6161)}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid) ::ng-deep .mat-form-field-prefix span,:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid) ::ng-deep .mat-form-field-suffix span{color:var(--yellow,#ffed00)}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid) ::ng-deep .mat-form-field-ripple{background-color:var(--white,#fff)}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid) ::ng-deep .mat-form-field-underline{background-color:var(--white,#fff)}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled{pointer-events:none}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled ::ng-deep .mat-form-field-label-wrapper label mat-label,:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled ::ng-deep .mat-hint,:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled ::ng-deep input{color:var(--darkGrey,#666)}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled ::ng-deep .mat-form-field-ripple,:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled ::ng-deep .mat-form-field-underline{background-color:var(--darkGrey,#666)}:host.dxc-dark ::ng-deep .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--lightRed,#ff6161)}"]
            }] }
];
/** @nocollapse */
DxcTextInputComponent.ctorParameters = () => [
    { type: CssUtils },
    { type: ChangeDetectorRef }
];
DxcTextInputComponent.propDecorators = {
    className: [{ type: HostBinding, args: ["class",] }],
    isLight: [{ type: HostBinding, args: ["class.dxc-light",] }],
    isDark: [{ type: HostBinding, args: ["class.dxc-dark",] }],
    isDisabled: [{ type: HostBinding, args: ["class.disabled",] }],
    prefix: [{ type: Input }],
    suffix: [{ type: Input }],
    prefixIconSrc: [{ type: Input }],
    suffixIconSrc: [{ type: Input }],
    type: [{ type: Input }],
    theme: [{ type: Input }],
    disabled: [{ type: Input }],
    required: [{ type: Input }],
    invalid: [{ type: Input }],
    label: [{ type: Input }],
    assistiveText: [{ type: Input }],
    name: [{ type: Input }],
    value: [{ type: Input }],
    placeholder: [{ type: Input }],
    autocompleteOptions: [{ type: Input }],
    max: [{ type: Input }],
    maxLength: [{ type: Input }],
    minLength: [{ type: Input }],
    min: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    toolTip: [{ type: Input, args: ['tooltip',] }],
    toolTipPosition: [{ type: Input, args: ['tooltipposition',] }],
    arialabelledby: [{ type: Input }],
    onClickSuffix: [{ type: Output }],
    onClickPrefix: [{ type: Output }],
    onChange: [{ type: Output }],
    onBlur: [{ type: Output }],
    singleInput: [{ type: ViewChild, args: ["dxcSingleInput", { static: false },] }]
};
if (false) {
    /** @type {?} */
    DxcTextInputComponent.prototype.className;
    /** @type {?} */
    DxcTextInputComponent.prototype.isLight;
    /** @type {?} */
    DxcTextInputComponent.prototype.isDark;
    /** @type {?} */
    DxcTextInputComponent.prototype.isDisabled;
    /** @type {?} */
    DxcTextInputComponent.prototype.prefix;
    /** @type {?} */
    DxcTextInputComponent.prototype.suffix;
    /** @type {?} */
    DxcTextInputComponent.prototype.prefixIconSrc;
    /** @type {?} */
    DxcTextInputComponent.prototype.suffixIconSrc;
    /** @type {?} */
    DxcTextInputComponent.prototype.type;
    /** @type {?} */
    DxcTextInputComponent.prototype.theme;
    /** @type {?} */
    DxcTextInputComponent.prototype.disabled;
    /** @type {?} */
    DxcTextInputComponent.prototype.required;
    /** @type {?} */
    DxcTextInputComponent.prototype.invalid;
    /** @type {?} */
    DxcTextInputComponent.prototype.label;
    /** @type {?} */
    DxcTextInputComponent.prototype.assistiveText;
    /** @type {?} */
    DxcTextInputComponent.prototype.name;
    /** @type {?} */
    DxcTextInputComponent.prototype.value;
    /** @type {?} */
    DxcTextInputComponent.prototype.placeholder;
    /** @type {?} */
    DxcTextInputComponent.prototype.autocompleteOptions;
    /** @type {?} */
    DxcTextInputComponent.prototype.max;
    /** @type {?} */
    DxcTextInputComponent.prototype.maxLength;
    /** @type {?} */
    DxcTextInputComponent.prototype.minLength;
    /** @type {?} */
    DxcTextInputComponent.prototype.min;
    /** @type {?} */
    DxcTextInputComponent.prototype.margin;
    /** @type {?} */
    DxcTextInputComponent.prototype.size;
    /** @type {?} */
    DxcTextInputComponent.prototype.toolTip;
    /** @type {?} */
    DxcTextInputComponent.prototype.toolTipPosition;
    /** @type {?} */
    DxcTextInputComponent.prototype.arialabelledby;
    /** @type {?} */
    DxcTextInputComponent.prototype.onClickSuffix;
    /** @type {?} */
    DxcTextInputComponent.prototype.onClickPrefix;
    /** @type {?} */
    DxcTextInputComponent.prototype.onChange;
    /** @type {?} */
    DxcTextInputComponent.prototype.onBlur;
    /** @type {?} */
    DxcTextInputComponent.prototype.loading;
    /** @type {?} */
    DxcTextInputComponent.prototype.renderedValue;
    /**
     * @type {?}
     * @private
     */
    DxcTextInputComponent.prototype._valueChangeTrack;
    /** @type {?} */
    DxcTextInputComponent.prototype.options;
    /** @type {?} */
    DxcTextInputComponent.prototype.dxcAutocompleteMenu;
    /** @type {?} */
    DxcTextInputComponent.prototype.singleInput;
    /** @type {?} */
    DxcTextInputComponent.prototype.selectionStart;
    /** @type {?} */
    DxcTextInputComponent.prototype.selectionEnd;
    /** @type {?} */
    DxcTextInputComponent.prototype.clicked;
    /** @type {?} */
    DxcTextInputComponent.prototype.sizes;
    /** @type {?} */
    DxcTextInputComponent.prototype.defaultInputs;
    /** @type {?} */
    DxcTextInputComponent.prototype.formControl;
    /** @type {?} */
    DxcTextInputComponent.prototype.matcher;
    /**
     * @type {?}
     * @private
     */
    DxcTextInputComponent.prototype.utils;
    /**
     * @type {?}
     * @private
     */
    DxcTextInputComponent.prototype.ref;
}
/**
 * Error when invalid control is dirty, touched, or submitted.
 */
class InvalidStateMatcher {
    /**
     * @return {?}
     */
    isErrorState() {
        return this.invalid;
    }
    /**
     * @param {?} invalid
     * @return {?}
     */
    setInvalid(invalid) {
        this.invalid = invalid;
    }
}
if (false) {
    /**
     * @type {?}
     * @private
     */
    InvalidStateMatcher.prototype.invalid;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWlucHV0LXRleHQuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXRleHQtaW5wdXQvZHhjLWlucHV0LXRleHQuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUNMLFNBQVMsRUFFVCxXQUFXLEVBQ1gsS0FBSyxFQUNMLE1BQU0sRUFDTixZQUFZLEVBRVosdUJBQXVCLEVBQ3ZCLFNBQVMsRUFDVixNQUFNLGVBQWUsQ0FBQztBQUV2QixPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQzlCLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUNwQyxPQUFPLEVBQ0wsVUFBVSxFQUdWLGlCQUFpQixFQUNsQixNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsV0FBVyxFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFZN0MsTUFBTSxPQUFPLHFCQUFxQjs7Ozs7SUErRWhDLFlBQW9CLEtBQWUsRUFBVSxHQUFzQjtRQUEvQyxVQUFLLEdBQUwsS0FBSyxDQUFVO1FBQVUsUUFBRyxHQUFILEdBQUcsQ0FBbUI7UUE1RW5DLFlBQU8sR0FBWSxJQUFJLENBQUM7UUFDekIsV0FBTSxHQUFZLEtBQUssQ0FBQztRQUN4QixlQUFVLEdBQVksS0FBSyxDQUFDO1FBTWxELFNBQUksR0FBRyxNQUFNLENBQUM7UUFDUCxVQUFLLEdBQVcsT0FBTyxDQUFDO1FBQ3hCLGFBQVEsR0FBWSxLQUFLLENBQUM7UUFDMUIsYUFBUSxHQUFZLEtBQUssQ0FBQztRQUMxQixZQUFPLEdBQVksS0FBSyxDQUFDO1FBY2hCLFlBQU8sR0FBRyxFQUFFLENBQUM7UUFDTCxvQkFBZSxHQUFHLE9BQU8sQ0FBQztRQUcxQyxrQkFBYSxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFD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QThCOzs7OztBQW9PckUsTUFBTSxtQkFBbUI7Ozs7SUFFdkIsWUFBWTtRQUNWLE9BQU8sSUFBSSxDQUFDLE9BQU8sQ0FBQztJQUN0QixDQUFDOzs7OztJQUVNLFVBQVUsQ0FBQyxPQUFnQjtRQUNoQyxJQUFJLENBQUMsT0FBTyxHQUFHLE9BQU8sQ0FBQztJQUN6QixDQUFDO0NBQ0Y7Ozs7OztJQVJDLHNDQUF5QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIE9uQ2hhbmdlcyxcclxuICBIb3N0QmluZGluZyxcclxuICBJbnB1dCxcclxuICBPdXRwdXQsXHJcbiAgRXZlbnRFbWl0dGVyLFxyXG4gIFNpbXBsZUNoYW5nZXMsXHJcbiAgQ2hhbmdlRGV0ZWN0aW9uU3RyYXRlZ3ksXHJcbiAgVmlld0NoaWxkXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgRXJyb3JTdGF0ZU1hdGNoZXIgfSBmcm9tIFwiQGFuZ3VsYXIvbWF0ZXJpYWxcIjtcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tIFwiLi4vdXRpbHNcIjtcclxuaW1wb3J0IHtcclxuICBFbGVtZW50UmVmLFxyXG4gIE9uSW5pdCxcclxuICBBZnRlclZpZXdDaGVja2VkLFxyXG4gIENoYW5nZURldGVjdG9yUmVmXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgRm9ybUNvbnRyb2wgfSBmcm9tIFwiQGFuZ3VsYXIvZm9ybXNcIjtcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1pbnB1dC10ZXh0XCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtaW5wdXQtdGV4dC5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW1xyXG4gICAgXCIuL2R4Yy1saWdodC1pbnB1dC5zY3NzXCIsXHJcbiAgICBcIi4vZHhjLWRhcmstaW5wdXQuc2Nzc1wiXHJcbiAgXSxcclxuICBjaGFuZ2VEZXRlY3Rpb246IENoYW5nZURldGVjdGlvblN0cmF0ZWd5Lk9uUHVzaCxcclxuICBwcm92aWRlcnM6IFtDc3NVdGlsc11cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y1RleHRJbnB1dENvbXBvbmVudFxyXG4gIGltcGxlbWVudHMgT25Jbml0LCBPbkNoYW5nZXMsIEFmdGVyVmlld0NoZWNrZWQge1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5keGMtbGlnaHRcIikgaXNMaWdodDogYm9vbGVhbiA9IHRydWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuZHhjLWRhcmtcIikgaXNEYXJrOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuZGlzYWJsZWRcIikgaXNEaXNhYmxlZDogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICBASW5wdXQoKSBwdWJsaWMgcHJlZml4OiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIHN1ZmZpeDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBwcmVmaXhJY29uU3JjOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIHN1ZmZpeEljb25TcmM6IHN0cmluZztcclxuICBASW5wdXQoKSB0eXBlID0gJ3RleHQnO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyB0aGVtZTogc3RyaW5nID0gXCJsaWdodFwiO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBkaXNhYmxlZDogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyByZXF1aXJlZDogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBpbnZhbGlkOiBib29sZWFuID0gZmFsc2U7XHJcblxyXG4gIEBJbnB1dCgpIHB1YmxpYyBsYWJlbDogU3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBhc3Npc3RpdmVUZXh0OiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIG5hbWU6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgdmFsdWU6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgcGxhY2Vob2xkZXI6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgYXV0b2NvbXBsZXRlT3B0aW9uczogYW55O1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBtYXg6IG51bWJlcjtcclxuICBASW5wdXQoKSBwdWJsaWMgbWF4TGVuZ3RoOiBudW1iZXI7XHJcbiAgQElucHV0KCkgcHVibGljIG1pbkxlbmd0aDogbnVtYmVyO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBtaW46IG51bWJlcjtcclxuICBASW5wdXQoKSBwdWJsaWMgbWFyZ2luOiBhbnk7XHJcbiAgQElucHV0KCkgcHVibGljIHNpemU6IHN0cmluZztcclxuICBASW5wdXQoJ3Rvb2x0aXAnKSBwdWJsaWMgdG9vbFRpcCA9ICcnO1xyXG4gIEBJbnB1dCgndG9vbHRpcHBvc2l0aW9uJykgcHVibGljIHRvb2xUaXBQb3NpdGlvbiA9ICdiZWxvdyc7XHJcbiAgQElucHV0KCkgYXJpYWxhYmVsbGVkYnk6IHN0cmluZztcclxuXHJcbiAgQE91dHB1dCgpIHB1YmxpYyBvbkNsaWNrU3VmZml4OiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBwdWJsaWMgb25DbGlja1ByZWZpeDogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgcHVibGljIG9uQ2hhbmdlOiBFdmVudEVtaXR0ZXI8c3RyaW5nPiA9IG5ldyBFdmVudEVtaXR0ZXI8c3RyaW5nPigpO1xyXG4gIEBPdXRwdXQoKSBwdWJsaWMgb25CbHVyOiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICBsb2FkaW5nID0gbmV3IEJlaGF2aW9yU3ViamVjdChmYWxzZSk7XHJcbiAgcmVuZGVyZWRWYWx1ZSA9IFwiXCI7XHJcbiAgcHJpdmF0ZSBfdmFsdWVDaGFuZ2VUcmFjazogYm9vbGVhbjtcclxuICBvcHRpb25zID0gW107XHJcblxyXG4gIGR4Y0F1dG9jb21wbGV0ZU1lbnUgPSB0aGlzLmdldEF1dG9Db21wbGV0ZVN0eWxlKCk7XHJcblxyXG4gIEBWaWV3Q2hpbGQoXCJkeGNTaW5nbGVJbnB1dFwiLCB7IHN0YXRpYzogZmFsc2UgfSkgc2luZ2xlSW5wdXQ6IEVsZW1lbnRSZWY7XHJcblxyXG4gIHNlbGVjdGlvblN0YXJ0OiBudW1iZXIgPSAwO1xyXG4gIHNlbGVjdGlvbkVuZDogbnVtYmVyID0gMDtcclxuICBjbGlja2VkOiBib29sZWFuID0gZmFsc2U7XHJcblxyXG4gIHNpemVzID0ge1xyXG4gICAgc21hbGw6IFwiNDJweFwiLFxyXG4gICAgbWVkaXVtOiBcIjI0MHB4XCIsXHJcbiAgICBsYXJnZTogXCI0ODBweFwiLFxyXG4gICAgZmlsbFBhcmVudDogXCIxMDAlXCJcclxuICB9O1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIHByZWZpeDogbnVsbCxcclxuICAgIHN1ZmZpeDogbnVsbCxcclxuICAgIHByZWZpeEljb25TcmM6IG51bGwsXHJcbiAgICBzdWZmaXhJY29uU3JjOiBudWxsLFxyXG4gICAgdGhlbWU6IFwibGlnaHRcIixcclxuICAgIGRpc2FibGVkOiBmYWxzZSxcclxuICAgIHJlcXVpcmVkOiBmYWxzZSxcclxuICAgIGludmFsaWQ6IGZhbHNlLFxyXG4gICAgbGFiZWw6IG51bGwsXHJcbiAgICBhc3Npc3RpdmVUZXh0OiBudWxsLFxyXG4gICAgcGxhY2Vob2xkZXI6IG51bGwsXHJcbiAgICBuYW1lOiBudWxsLFxyXG4gICAgdmFsdWU6IG51bGwsXHJcbiAgICBtYXJnaW46IG51bGwsXHJcbiAgICBzaXplOiBcIm1lZGl1bVwiXHJcbiAgfSk7XHJcblxyXG4gIHB1YmxpYyBmb3JtQ29udHJvbCA9IG5ldyBGb3JtQ29udHJvbCgpO1xyXG4gIHB1YmxpYyBtYXRjaGVyID0gbmV3IEludmFsaWRTdGF0ZU1hdGNoZXIoKTtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSB1dGlsczogQ3NzVXRpbHMsIHByaXZhdGUgcmVmOiBDaGFuZ2VEZXRlY3RvclJlZikgeyB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gdGhpcy52YWx1ZTtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgICB0aGlzLmJpbmRBdXRvY29tcGxldGVPcHRpb25zKCk7XHJcbiAgICB0aGlzLmF1dG9jb21wbGV0ZUZ1bmN0aW9uKFwiXCIpO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBiaW5kQXV0b2NvbXBsZXRlT3B0aW9ucygpIHtcclxuICAgIGlmICh0aGlzLmF1dG9jb21wbGV0ZU9wdGlvbnMgJiYgQXJyYXkuaXNBcnJheSh0aGlzLmF1dG9jb21wbGV0ZU9wdGlvbnMpKSB7XHJcbiAgICAgIHRoaXMub3B0aW9ucyA9IHRoaXMuYXV0b2NvbXBsZXRlT3B0aW9ucztcclxuICAgIH1cclxuICB9XHJcblxyXG4gIG5nQWZ0ZXJWaWV3Q2hlY2tlZCgpOiB2b2lkIHtcclxuICAgIGlmICh0aGlzLl92YWx1ZUNoYW5nZVRyYWNrKSB7XHJcbiAgICAgIHRoaXMuX3ZhbHVlQ2hhbmdlVHJhY2sgPSBmYWxzZTtcclxuICAgICAgdGhpcy5zZXRDdXJzb3JTZWxlY3Rpb24odGhpcy5zaW5nbGVJbnB1dCk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgaWYgKHRoaXMudGhlbWUgPT09IFwiZGFya1wiKSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IGZhbHNlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IHRydWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSB0cnVlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IGZhbHNlO1xyXG4gICAgfVxyXG4gICAgdGhpcy5pc0Rpc2FibGVkID0gdGhpcy5kaXNhYmxlZDtcclxuXHJcbiAgICB0aGlzLnJlbmRlcmVkVmFsdWUgPSB0aGlzLnZhbHVlO1xyXG4gICAgdGhpcy5sYWJlbCA9IHRoaXMubGFiZWwgfHwgXCJcIjtcclxuICAgIHRoaXMubWF0Y2hlci5zZXRJbnZhbGlkKHRoaXMuaW52YWxpZCk7XHJcblxyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcblxyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICAgIHRoaXMuX3ZhbHVlQ2hhbmdlVHJhY2sgPSB0cnVlO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uQ2hhbmdlZCgkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5jbGlja2VkID0gZmFsc2U7XHJcbiAgICBpZiAodGhpcy50eXBlICE9PSAnbnVtYmVyJykge1xyXG4gICAgICB0aGlzLnNlbGVjdGlvblN0YXJ0ID0gJGV2ZW50LnRhcmdldC5zZWxlY3Rpb25TdGFydDtcclxuICAgICAgdGhpcy5zZWxlY3Rpb25FbmQgPSAkZXZlbnQudGFyZ2V0LnNlbGVjdGlvbkVuZDtcclxuICAgIH1cclxuXHJcbiAgICB0aGlzLm9uQ2hhbmdlLmVtaXQoJGV2ZW50LnRhcmdldC52YWx1ZSk7XHJcbiAgICB0aGlzLmF1dG9jb21wbGV0ZUZ1bmN0aW9uKCRldmVudC50YXJnZXQudmFsdWUpO1xyXG4gICAgaWYgKHRoaXMudmFsdWUgPT09IHVuZGVmaW5lZCB8fCB0aGlzLnZhbHVlID09PSBudWxsKSB7XHJcbiAgICAgIHRoaXMucmVuZGVyZWRWYWx1ZSA9ICRldmVudC50YXJnZXQudmFsdWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICAkZXZlbnQudGFyZ2V0LnZhbHVlID0gdGhpcy5yZW5kZXJlZFZhbHVlO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uQ2xpY2tPcHRpb24oJGV2ZW50OiBhbnkpIHtcclxuICAgIHRoaXMub25DaGFuZ2UuZW1pdCgkZXZlbnQpO1xyXG4gICAgaWYgKHRoaXMudmFsdWUgPT09IHVuZGVmaW5lZCB8fCB0aGlzLnZhbHVlID09PSBudWxsKSB7XHJcbiAgICAgIHRoaXMucmVuZGVyZWRWYWx1ZSA9ICRldmVudDtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuc2luZ2xlSW5wdXQubmF0aXZlRWxlbWVudC52YWx1ZSA9IHRoaXMucmVuZGVyZWRWYWx1ZTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGF1dG9jb21wbGV0ZUZ1bmN0aW9uKHZhbHVlKSB7XHJcbiAgICBpZiAoXHJcbiAgICAgIHZhbHVlICYmXHJcbiAgICAgIHZhbHVlICE9PSB1bmRlZmluZWQgJiZcclxuICAgICAgdGhpcy5hdXRvY29tcGxldGVPcHRpb25zICYmXHJcbiAgICAgIEFycmF5LmlzQXJyYXkodGhpcy5hdXRvY29tcGxldGVPcHRpb25zKVxyXG4gICAgKSB7XHJcbiAgICAgIGNvbnN0IGlucHV0VmFsdWUgPSB2YWx1ZS50b0xvd2VyQ2FzZSgpO1xyXG4gICAgICB0aGlzLm9wdGlvbnMgPSB0aGlzLmF1dG9jb21wbGV0ZU9wdGlvbnMuZmlsdGVyKG9wdGlvbiA9PlxyXG4gICAgICAgIG9wdGlvbi50b0xvd2VyQ2FzZSgpLmluY2x1ZGVzKGlucHV0VmFsdWUpXHJcbiAgICAgICk7XHJcbiAgICB9IGVsc2UgaWYgKFxyXG4gICAgICB0aGlzLmF1dG9jb21wbGV0ZU9wdGlvbnMgJiZcclxuICAgICAgdHlwZW9mIHRoaXMuYXV0b2NvbXBsZXRlT3B0aW9ucyA9PT0gXCJmdW5jdGlvblwiXHJcbiAgICApIHtcclxuICAgICAgdGhpcy5sb2FkaW5nLm5leHQodHJ1ZSk7XHJcbiAgICAgIHRoaXMuYXV0b2NvbXBsZXRlT3B0aW9ucyh2YWx1ZSkuc3Vic2NyaWJlKFxyXG4gICAgICAgIGF1dG9jb21wbGV0ZU9wdGlvbnNMaXN0ID0+IHtcclxuICAgICAgICAgIHRoaXMub3B0aW9ucyA9IGF1dG9jb21wbGV0ZU9wdGlvbnNMaXN0O1xyXG4gICAgICAgICAgdGhpcy5yZWYubWFya0ZvckNoZWNrKCk7XHJcbiAgICAgICAgICB0aGlzLmxvYWRpbmcubmV4dChmYWxzZSk7XHJcbiAgICAgICAgfSxcclxuICAgICAgICBlcnIgPT4gKHRoaXMub3B0aW9ucyA9IFtcIkVycm9yXCJdKVxyXG4gICAgICApO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgLyoqXHJcbiAgICogaW50ZXJuYWwgY2xpY2sgZXZlbnQgaGFuZGxlclxyXG4gICAqXHJcbiAgICogQHBhcmFtICRldmVudFxyXG4gICAqL1xyXG4gIHB1YmxpYyBvbkNsaWNrSGFuZGxlKCRldmVudCk6IHZvaWQge1xyXG4gICAgdGhpcy5jbGlja2VkID0gdHJ1ZTtcclxuICB9XHJcblxyXG4gIC8qKlxyXG4gICAqRXhlY3V0ZWQgd2hlbiBpbnB1dCBsb3N0IHRoZSBmb2N1c1xyXG4gICAqL1xyXG4gIHB1YmxpYyBvbkJsdXJIYW5kbGUoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25CbHVyLmVtaXQodGhpcy5yZW5kZXJlZFZhbHVlKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkNsaWNrU3VmZml4SGFuZGxlcigkZXZlbnQpOiB2b2lkIHtcclxuICAgIHRoaXMub25DbGlja1N1ZmZpeC5lbWl0KCRldmVudCk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25DbGlja1ByZWZpeEhhbmRsZXIoJGV2ZW50KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2xpY2tQcmVmaXguZW1pdCgkZXZlbnQpO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBzZXRDdXJzb3JTZWxlY3Rpb24oaW5wdXQ6IEVsZW1lbnRSZWYpIHtcclxuICAgIGlmICghdGhpcy5jbGlja2VkICYmIGlucHV0ICYmIHRoaXMudHlwZSAhPT0gJ251bWJlcicpIHtcclxuICAgICAgaW5wdXQubmF0aXZlRWxlbWVudC5zZWxlY3Rpb25TdGFydCA9IHRoaXMuc2VsZWN0aW9uU3RhcnQ7XHJcbiAgICAgIGlucHV0Lm5hdGl2ZUVsZW1lbnQuc2VsZWN0aW9uRW5kID0gdGhpcy5zZWxlY3Rpb25FbmQ7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBjYWxjdWxhdGVXaWR0aChpbnB1dHMpIHtcclxuICAgIGlmIChpbnB1dHMuc2l6ZSA9PT0gXCJmaWxsUGFyZW50XCIpIHtcclxuICAgICAgcmV0dXJuIHRoaXMudXRpbHMuY2FsY3VsYXRlV2lkdGgodGhpcy5zaXplcywgaW5wdXRzKTtcclxuICAgIH1cclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIHdpZHRoOiAke3RoaXMuc2l6ZXNbaW5wdXRzLnNpemVdfTtcclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBtaW4taGVpZ2h0OiAzNHB4O1xyXG4gICAgICBtYXgtaGVpZ2h0OiA3NHB4O1xyXG4gICAgICAke3RoaXMuY2FsY3VsYXRlV2lkdGgoaW5wdXRzKX1cclxuICAgICAgJHt0aGlzLnV0aWxzLmdldE1hcmdpbnMoaW5wdXRzLm1hcmdpbil9XHJcbiAgICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG5cclxuICAgICAgLnByZWZpeEVsZW1lbnQge1xyXG4gICAgICAgIG1hcmdpbi1yaWdodDogMTJweDtcclxuICAgICAgfVxyXG4gICAgICAuc3VmZml4RWxlbWVudCB7XHJcbiAgICAgICAgbWFyZ2luLWxlZnQ6IDhweDtcclxuICAgICAgICBtYXJnaW4tcmlnaHQ6IDhweDtcclxuICAgICAgfVxyXG5cclxuICAgICAgJi5kaXNhYmxlZCB7XHJcbiAgICAgICAgY3Vyc29yOiBub3QtYWxsb3dlZDtcclxuICAgICAgfVxyXG4gICAgICAubWF0LWZvcm0tZmllbGQge1xyXG4gICAgICAgIGxpbmUtaGVpZ2h0OiB1bnNldDtcclxuICAgICAgICB3aWR0aDogMTAwJTtcclxuICAgICAgICBtYXgtaGVpZ2h0OiA3NHB4O1xyXG4gICAgICAgIGlucHV0IHtcclxuICAgICAgICAgIG1pbi1oZWlnaHQ6IDIycHg7XHJcbiAgICAgICAgICB0ZXh0LW92ZXJmbG93OiBlbGxpcHNpcztcclxuICAgICAgICB9XHJcbiAgICAgICAgaW1nIHtcclxuICAgICAgICAgIHdpZHRoOiAyMHB4O1xyXG4gICAgICAgICAgaGVpZ2h0OiAyMHB4O1xyXG4gICAgICAgIH1cclxuICAgICAgICAmLmRpc2FibGVkIHtcclxuICAgICAgICAgIHBvaW50ZXItZXZlbnRzOiBub25lO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG5cclxuICAgICAgLm1hdC1mb3JtLWZpZWxkIHtcclxuICAgICAgICAmLm1hdC1mb3JtLWZpZWxkLXNob3VsZC1mbG9hdCB7XHJcbiAgICAgICAgICAubWF0LWZvcm0tZmllbGQtaW5maXgge1xyXG4gICAgICAgICAgICBwYWRkaW5nLWJvdHRvbTogN3B4O1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgbWF0LWxhYmVsIHtcclxuICAgICAgICAgICAgZm9udC1zaXplOiAxNXB4O1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgLm1hdC1mb3JtLWZpZWxkLWxhYmVsLXdyYXBwZXIge1xyXG4gICAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICAgIC5tYXQtZm9ybS1maWVsZC1sYWJlbCB7XHJcbiAgICAgICAgICAgIGZsZXgtZGlyZWN0aW9uOiByb3ctcmV2ZXJzZTtcclxuICAgICAgICAgICAganVzdGlmeS1jb250ZW50OiBmbGV4LWVuZDtcclxuICAgICAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgICAgLm1hdC1mb3JtLWZpZWxkLXN1YnNjcmlwdC13cmFwcGVyIHtcclxuICAgICAgICAgIG1hcmdpbi10b3A6IDZweDtcclxuICAgICAgICB9XHJcblxyXG4gICAgICAgIC5tYXQtZm9ybS1maWVsZC1pbmZpeCB7XHJcbiAgICAgICAgICBwYWRkaW5nLXRvcDogNnB4O1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG5cclxuICAgICAgLm1hdC1mb3JtLWZpZWxkLWZsZXgge1xyXG4gICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgICAgLm1hdC1mb3JtLWZpZWxkLWluZml4IHtcclxuICAgICAgICAgIGJvcmRlci10b3A6IHVuc2V0O1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIGdldEF1dG9Db21wbGV0ZVN0eWxlKCkge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgJjo6LXdlYmtpdC1zY3JvbGxiYXIge1xyXG4gICAgICAgIHdpZHRoOiAzcHg7XHJcbiAgICAgIH1cclxuICAgICAgJjo6LXdlYmtpdC1zY3JvbGxiYXItdHJhY2sge1xyXG4gICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLWxpZ2h0R3JleSwgI2Q5ZDlkOSk7XHJcbiAgICAgICAgYm9yZGVyLXJhZGl1czogM3B4O1xyXG4gICAgICB9XHJcbiAgICAgICY6Oi13ZWJraXQtc2Nyb2xsYmFyLXRodW1iIHtcclxuICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1kYXJrR3JleSwgIzY2NjY2Nik7XHJcbiAgICAgICAgYm9yZGVyLXJhZGl1czogM3B4O1xyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxufVxyXG5cclxuLyoqIEVycm9yIHdoZW4gaW52YWxpZCBjb250cm9sIGlzIGRpcnR5LCB0b3VjaGVkLCBvciBzdWJtaXR0ZWQuICovXHJcbmNsYXNzIEludmFsaWRTdGF0ZU1hdGNoZXIgaW1wbGVtZW50cyBFcnJvclN0YXRlTWF0Y2hlciB7XHJcbiAgcHJpdmF0ZSBpbnZhbGlkOiBib29sZWFuO1xyXG4gIGlzRXJyb3JTdGF0ZSgpOiBib29sZWFuIHtcclxuICAgIHJldHVybiB0aGlzLmludmFsaWQ7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgc2V0SW52YWxpZChpbnZhbGlkOiBib29sZWFuKTogdm9pZCB7XHJcbiAgICB0aGlzLmludmFsaWQgPSBpbnZhbGlkO1xyXG4gIH1cclxufVxyXG4iXX0=