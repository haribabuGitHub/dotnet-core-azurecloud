/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/number/number.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Component, HostBinding, Input, Output, EventEmitter, ViewChild, forwardRef } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../../scss/utils";
import { ElementRef } from '@angular/core';
import { FormControl, NG_VALUE_ACCESSOR } from '@angular/forms';
import { css } from "emotion";
var NumberComponent = /** @class */ (function () {
    function NumberComponent(utils) {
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
        this.type = 'number';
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
        this.onTouched = (/**
         * @return {?}
         */
        function () { });
        this.onChangeRegister = (/**
         * @param {?} val
         * @return {?}
         */
        function (val) { });
    }
    /**
     * @return {?}
     */
    NumberComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.renderedValue = formatNumber(this.minValue, this.maxValue, this.allowDecimal, this.decimalPlace, this.value || '');
        this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
    };
    /**
     * @return {?}
     */
    NumberComponent.prototype.ngAfterViewChecked = /**
     * @return {?}
     */
    function () {
        if (this._valueChangeTrack) {
            this._valueChangeTrack = false;
            this.multiline ? this.setCursorSelection(this.multiInput) : this.setCursorSelection(this.singleInput);
        }
    };
    /**
     * @param {?} val
     * @return {?}
     */
    NumberComponent.prototype.writeValue = /**
     * @param {?} val
     * @return {?}
     */
    function (val) {
        this.value = formatNumber(this.minValue, this.maxValue, this.allowDecimal, this.decimalPlace, val);
        this.renderedValue = this.value;
    };
    /**
     * @param {?} fn
     * @return {?}
     */
    NumberComponent.prototype.registerOnChange = /**
     * @param {?} fn
     * @return {?}
     */
    function (fn) {
        this.onChangeRegister = fn;
    };
    /**
     * @param {?} fn
     * @return {?}
     */
    NumberComponent.prototype.registerOnTouched = /**
     * @param {?} fn
     * @return {?}
     */
    function (fn) {
        this.onTouched = fn;
    };
    /**
     * @param {?} changes
     * @return {?}
     */
    NumberComponent.prototype.ngOnChanges = /**
     * @param {?} changes
     * @return {?}
     */
    function (changes) {
        // if (this.theme === "dark") {
        //   this.isLight = false;
        //   this.isDark = true;
        // } else {
        //   this.isLight = true;
        //   this.isDark = false;
        // }
        // this.isDisabled = this.disabled;
        this.renderedValue = formatNumber(this.minValue, this.maxValue, this.allowDecimal, this.decimalPlace, this.value || '');
        this.label = this.label || '';
        this.matcher.setInvalid(this.invalid);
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
        this._valueChangeTrack = true;
        this.onChangeRegister(this.renderedValue);
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    NumberComponent.prototype.onChanged = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.clicked = false;
        $event.target.value = formatNumber(this.minValue, this.maxValue, this.allowDecimal, this.decimalPlace, $event.target.value);
        this.onChange.emit($event.target.value);
        this.renderedValue = $event.target.value;
        this.onChangeRegister(this.renderedValue);
    };
    /**
     * internal click event handler
     *
     * @param $event
     */
    /**
     * internal click event handler
     *
     * @param {?} $event
     * @return {?}
     */
    NumberComponent.prototype.onClickHandle = /**
     * internal click event handler
     *
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.clicked = true;
    };
    /**
     *Executed when input lost the focus
     */
    /**
     * Executed when input lost the focus
     * @param {?} $event
     * @return {?}
     */
    NumberComponent.prototype.onBlurHandle = /**
     * Executed when input lost the focus
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.renderedValue = formatNumber(this.minValue, this.maxValue, this.allowDecimal, this.decimalPlace, this.renderedValue);
        this.onBlur.emit(this.renderedValue);
        this.onChangeRegister(this.renderedValue);
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    NumberComponent.prototype.onClickSuffixHandler = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.onClickSuffix.emit($event);
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    NumberComponent.prototype.onClickPrefixHandler = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.onClickPrefix.emit($event);
    };
    /**
     * @private
     * @param {?} input
     * @return {?}
     */
    NumberComponent.prototype.setCursorSelection = /**
     * @private
     * @param {?} input
     * @return {?}
     */
    function (input) {
        if (!this.clicked && input) {
            // input.nativeElement.selectionStart = this.selectionStart;
            // input.nativeElement.selectionEnd = this.selectionEnd;
        }
    };
    /**
     * @param {?} inputs
     * @return {?}
     */
    NumberComponent.prototype.calculateWidth = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        if (inputs.size === "fillParent") {
            return this.utils.calculateWidth(this.sizes, inputs);
        }
        // return css`
        //   width: ${this.sizes[inputs.size]};
        // `;
    };
    /**
     * @param {?} inputs
     * @return {?}
     */
    NumberComponent.prototype.getDynamicStyle = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        return css(templateObject_1 || (templateObject_1 = tslib_1.__makeTemplateObject(["\n      min-height: 34px;\n      max-height: 74px;\n      ", "\n      ", "\n      display: inline-flex;\n\n      .prefixElement {\n        margin-right: 12px;\n      }\n      .suffixElement {\n        margin-left: 8px;\n        margin-right: 8px;\n      }\n\n      textarea {\n        min-height: 76px;\n        max-height: 100px;\n        ", "\n        max-width: 726px;\n        &::-webkit-scrollbar {\n          width: 3px;\n        }\n        &::-webkit-scrollbar-track {\n          background-color: var(--lightGrey, #D9D9D9);\n          border-radius: 3px;\n        }\n        &::-webkit-scrollbar-thumb {\n          background-color: var(--darkGrey, #666666);\n          border-radius: 3px;\n        }\n      }\n\n      &.disabled {\n        cursor: not-allowed;\n      }\n      .mat-form-field {\n        line-height: unset;\n        width: 100%;\n        max-height: 74px;\n        input {\n          min-height: 22px;\n          text-overflow: ellipsis;\n        }\n        img {\n          width: 20px;\n          height: 20px;\n        }\n        &.disabled {\n          pointer-events: none;\n        }\n      }\n\n      .mat-form-field {\n        &.mat-form-field-should-float {\n          .mat-form-field-infix {\n            padding-bottom: 7px;\n          }\n          mat-label {\n            font-size: 15px;\n          }\n        }\n\n        .mat-form-field-label-wrapper {\n          display: flex;\n          .mat-form-field-label {\n            flex-direction: row-reverse;\n            justify-content: flex-end;\n            display: flex;\n          }\n        }\n        .mat-form-field-subscript-wrapper {\n          margin-top: 6px;\n        }\n\n        .mat-form-field-infix {\n          padding-top: 6px;\n        }\n      }\n\n      .mat-form-field-flex {\n        align-items: center;\n        .mat-form-field-infix {\n          border-top: unset;\n        }\n      }\n    "], ["\n      min-height: 34px;\n      max-height: 74px;\n      ", "\n      ", "\n      display: inline-flex;\n\n      .prefixElement {\n        margin-right: 12px;\n      }\n      .suffixElement {\n        margin-left: 8px;\n        margin-right: 8px;\n      }\n\n      textarea {\n        min-height: 76px;\n        max-height: 100px;\n        ", "\n        max-width: 726px;\n        &::-webkit-scrollbar {\n          width: 3px;\n        }\n        &::-webkit-scrollbar-track {\n          background-color: var(--lightGrey, #D9D9D9);\n          border-radius: 3px;\n        }\n        &::-webkit-scrollbar-thumb {\n          background-color: var(--darkGrey, #666666);\n          border-radius: 3px;\n        }\n      }\n\n      &.disabled {\n        cursor: not-allowed;\n      }\n      .mat-form-field {\n        line-height: unset;\n        width: 100%;\n        max-height: 74px;\n        input {\n          min-height: 22px;\n          text-overflow: ellipsis;\n        }\n        img {\n          width: 20px;\n          height: 20px;\n        }\n        &.disabled {\n          pointer-events: none;\n        }\n      }\n\n      .mat-form-field {\n        &.mat-form-field-should-float {\n          .mat-form-field-infix {\n            padding-bottom: 7px;\n          }\n          mat-label {\n            font-size: 15px;\n          }\n        }\n\n        .mat-form-field-label-wrapper {\n          display: flex;\n          .mat-form-field-label {\n            flex-direction: row-reverse;\n            justify-content: flex-end;\n            display: flex;\n          }\n        }\n        .mat-form-field-subscript-wrapper {\n          margin-top: 6px;\n        }\n\n        .mat-form-field-infix {\n          padding-top: 6px;\n        }\n      }\n\n      .mat-form-field-flex {\n        align-items: center;\n        .mat-form-field-infix {\n          border-top: unset;\n        }\n      }\n    "])), this.calculateWidth(inputs), this.utils.getMargins(inputs.margin), this.utils.calculateMinWidth(this.sizes, inputs.margin));
    };
    NumberComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-claims-number',
                    template: "\r\n<mat-form-field [class.disabled]=\"disabled\" appearance=\"standard\">\r\n  <span\r\n    matPrefix\r\n    (click)=\"onClickPrefixHandler($event)\"\r\n    class=\"prefixElement\"\r\n    *ngIf=\"prefix && !prefixIconSrc\">\r\n    {{ prefix }}</span\r\n  >\r\n  <img\r\n    matPrefix\r\n    (click)=\"onClickPrefixHandler($event)\"\r\n    class=\"prefixElement\"\r\n    *ngIf=\"prefixIconSrc\"\r\n    src=\"{{ prefixIconSrc }}\"\r\n  />\r\n  <mat-label *ngIf=\"label\">{{ label }}</mat-label>\r\n  <input\r\n    *ngIf=\"!multiline\"\r\n    matInput\r\n    #dxcSingleInput\r\n    [value]=\"renderedValue\"\r\n    (input)=\"onChanged($event)\"\r\n    (blur)=\"onBlurHandle($event)\"\r\n    (click)=\"onClickHandle($event)\"\r\n    [required]=\"required\"\r\n    [name]=\"name\"\r\n    [type]=\"type\"\r\n    [errorStateMatcher]=\"matcher\"\r\n    [placeholder]=\"placeholder\"\r\n    />\r\n  <span\r\n    matSuffix\r\n    (click)=\"onClickSuffixHandler($event)\"\r\n    class=\"suffixElement\"\r\n    *ngIf=\"suffix && !suffixIconSrc\"\r\n    >{{ suffix }}</span\r\n  >\r\n  <img\r\n    matSuffix\r\n    (click)=\"onClickSuffixHandler($event)\"\r\n    class=\"suffixElement\"\r\n    *ngIf=\"suffixIconSrc\"\r\n    src=\"{{ suffixIconSrc }}\"\r\n  />\r\n  <mat-hint *ngIf=\"assistiveText\">{{ assistiveText }}</mat-hint>\r\n</mat-form-field>\r\n",
                    providers: [CssUtils, {
                            provide: NG_VALUE_ACCESSOR,
                            useExisting: forwardRef((/**
                             * @return {?}
                             */
                            function () { return NumberComponent; })),
                            multi: true
                        }],
                    styles: [""]
                }] }
    ];
    /** @nocollapse */
    NumberComponent.ctorParameters = function () { return [
        { type: CssUtils }
    ]; };
    NumberComponent.propDecorators = {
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
    return NumberComponent;
}());
export { NumberComponent };
if (false) {
    /** @type {?} */
    NumberComponent.prototype.className;
    /** @type {?} */
    NumberComponent.prototype.prefix;
    /** @type {?} */
    NumberComponent.prototype.suffix;
    /** @type {?} */
    NumberComponent.prototype.prefixIconSrc;
    /** @type {?} */
    NumberComponent.prototype.suffixIconSrc;
    /** @type {?} */
    NumberComponent.prototype.theme;
    /** @type {?} */
    NumberComponent.prototype.disabled;
    /** @type {?} */
    NumberComponent.prototype.required;
    /** @type {?} */
    NumberComponent.prototype.multiline;
    /** @type {?} */
    NumberComponent.prototype.invalid;
    /** @type {?} */
    NumberComponent.prototype.label;
    /** @type {?} */
    NumberComponent.prototype.assistiveText;
    /** @type {?} */
    NumberComponent.prototype.name;
    /** @type {?} */
    NumberComponent.prototype.value;
    /** @type {?} */
    NumberComponent.prototype.placeholder;
    /** @type {?} */
    NumberComponent.prototype.allowVisibility;
    /** @type {?} */
    NumberComponent.prototype.margin;
    /** @type {?} */
    NumberComponent.prototype.size;
    /** @type {?} */
    NumberComponent.prototype.minValue;
    /** @type {?} */
    NumberComponent.prototype.maxValue;
    /** @type {?} */
    NumberComponent.prototype.decimalPlace;
    /** @type {?} */
    NumberComponent.prototype.allowDecimal;
    /** @type {?} */
    NumberComponent.prototype.onClickSuffix;
    /** @type {?} */
    NumberComponent.prototype.onClickPrefix;
    /** @type {?} */
    NumberComponent.prototype.onChange;
    /** @type {?} */
    NumberComponent.prototype.onBlur;
    /** @type {?} */
    NumberComponent.prototype.renderedValue;
    /**
     * @type {?}
     * @private
     */
    NumberComponent.prototype._valueChangeTrack;
    /** @type {?} */
    NumberComponent.prototype.singleInput;
    /** @type {?} */
    NumberComponent.prototype.multiInput;
    /** @type {?} */
    NumberComponent.prototype.selectionStart;
    /** @type {?} */
    NumberComponent.prototype.selectionEnd;
    /** @type {?} */
    NumberComponent.prototype.clicked;
    /** @type {?} */
    NumberComponent.prototype.type;
    /** @type {?} */
    NumberComponent.prototype.sizes;
    /** @type {?} */
    NumberComponent.prototype.defaultInputs;
    /** @type {?} */
    NumberComponent.prototype.formControl;
    /** @type {?} */
    NumberComponent.prototype.matcher;
    /** @type {?} */
    NumberComponent.prototype.onTouched;
    /** @type {?} */
    NumberComponent.prototype.onChangeRegister;
    /**
     * @type {?}
     * @private
     */
    NumberComponent.prototype.utils;
}
/**
 * Error when invalid control is dirty, touched, or submitted.
 */
var /**
 * Error when invalid control is dirty, touched, or submitted.
 */
InvalidStateMatcher = /** @class */ (function () {
    function InvalidStateMatcher() {
    }
    /**
     * @return {?}
     */
    InvalidStateMatcher.prototype.isErrorState = /**
     * @return {?}
     */
    function () {
        return this.invalid;
    };
    /**
     * @param {?} invalid
     * @return {?}
     */
    InvalidStateMatcher.prototype.setInvalid = /**
     * @param {?} invalid
     * @return {?}
     */
    function (invalid) {
        this.invalid = invalid;
    };
    return InvalidStateMatcher;
}());
if (false) {
    /**
     * @type {?}
     * @private
     */
    InvalidStateMatcher.prototype.invalid;
}
/**
 * @param {?} minValue
 * @param {?} maxValue
 * @param {?} allowdecimalvalue
 * @param {?} decimalPlace
 * @param {?} value
 * @return {?}
 */
function formatNumber(minValue, maxValue, allowdecimalvalue, decimalPlace, value) {
    /** @type {?} */
    var transformedInput;
    if (value) {
        if (allowdecimalvalue) {
            /** @type {?} */
            var valString = value.toString();
            transformedInput = parseFloat(valString.replace(/[^0-9\.]/g, ''));
        }
        else {
            /** @type {?} */
            var valString = value.toString();
            transformedInput = parseFloat(valString.replace(/[^0-9]/g, ''));
        }
        if (maxValue && maxValue !== -1) {
            if (parseFloat(transformedInput) > parseFloat(maxValue)) {
                transformedInput = 0;
            }
        }
        if (transformedInput !== 0) {
            /** @type {?} */
            var transformedInputV = transformedInput.toString();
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
var templateObject_1;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibnVtYmVyLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvbnVtYmVyL251bWJlci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7O0FBQUEsT0FBTyxFQUNMLFNBQVMsRUFFVCxXQUFXLEVBQ1gsS0FBSyxFQUNMLE1BQU0sRUFDTixZQUFZLEVBR1osU0FBUyxFQUNULFVBQVUsRUFDWCxNQUFNLGVBQWUsQ0FBQztBQUV2QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxrQkFBa0IsQ0FBQztBQUM1QyxPQUFPLEVBQUUsVUFBVSxFQUE0QixNQUFNLGVBQWUsQ0FBQztBQUNyRSxPQUFPLEVBQUUsV0FBVyxFQUFFLGlCQUFpQixFQUF3QixNQUFNLGdCQUFnQixDQUFDO0FBQ3RGLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFFOUI7SUFtRkUseUJBQW9CLEtBQWU7UUFBZixVQUFLLEdBQUwsS0FBSyxDQUFVO1FBaEVuQixVQUFLLEdBQVcsT0FBTyxDQUFDO1FBQ3hCLGFBQVEsR0FBWSxLQUFLLENBQUM7UUFDMUIsYUFBUSxHQUFZLEtBQUssQ0FBQztRQUMxQixjQUFTLEdBQVksS0FBSyxDQUFDO1FBQzNCLFlBQU8sR0FBWSxLQUFLLENBQUM7UUFPekIsb0JBQWUsR0FBRyxLQUFLLENBQUM7UUFHL0IsYUFBUSxHQUFHLENBQUMsQ0FBQztRQUNiLGFBQVEsR0FBRyxDQUFDLENBQUMsQ0FBQztRQUNkLGlCQUFZLEdBQUcsQ0FBQyxDQUFDO1FBQ2pCLGlCQUFZLEdBQUcsS0FBSyxDQUFDO1FBRWIsa0JBQWEsR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUMzRCxrQkFBYSxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBQzNELGFBQVEsR0FBeUIsSUFBSSxZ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O2dCQUNwQixpQkFBaUIsR0FBRyxnQkFBZ0IsQ0FBQyxRQUFRLEVBQUU7WUFDckQsZ0JBQWdCLEdBQUcsVUFBVSxDQUFDLGlCQUFpQixDQUFDLE9BQU8sQ0FBQyxzQkFBc0IsRUFBRSxJQUFJLENBQUMsQ0FBQyxDQUFDO1NBQ3hGO1FBRUQsSUFBSSxnQkFBZ0IsS0FBSyxFQUFFO1lBQ3pCLGdCQUFnQixHQUFHLENBQUMsQ0FBQztRQUV2QixPQUFPLGdCQUFnQixDQUFDO0tBQ3pCO1NBQ0k7UUFDSCxPQUFPLENBQUMsQ0FBQztLQUNWO0FBQ0gsQ0FBQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIE9uQ2hhbmdlcyxcclxuICBIb3N0QmluZGluZyxcclxuICBJbnB1dCxcclxuICBPdXRwdXQsXHJcbiAgRXZlbnRFbWl0dGVyLFxyXG4gIFNpbXBsZUNoYW5nZXMsXHJcbiAgQ2hhbmdlRGV0ZWN0aW9uU3RyYXRlZ3ksXHJcbiAgVmlld0NoaWxkLFxyXG4gIGZvcndhcmRSZWZcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBFcnJvclN0YXRlTWF0Y2hlciB9IGZyb20gXCJAYW5ndWxhci9tYXRlcmlhbFwiO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tIFwicnhqc1wiO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gXCIuLi8uLi9zY3NzL3V0aWxzXCI7XHJcbmltcG9ydCB7IEVsZW1lbnRSZWYsIE9uSW5pdCwgQWZ0ZXJWaWV3Q2hlY2tlZCB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBGb3JtQ29udHJvbCwgTkdfVkFMVUVfQUNDRVNTT1IsIENvbnRyb2xWYWx1ZUFjY2Vzc29yIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtY2xhaW1zLW51bWJlcicsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL251bWJlci5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vbnVtYmVyLmNvbXBvbmVudC5zY3NzJ10sXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHMsIHtcclxuICAgIHByb3ZpZGU6IE5HX1ZBTFVFX0FDQ0VTU09SLFxyXG4gICAgdXNlRXhpc3Rpbmc6IGZvcndhcmRSZWYoKCkgPT4gTnVtYmVyQ29tcG9uZW50KSxcclxuICAgIG11bHRpOiB0cnVlXHJcbiAgfV1cclxufSlcclxuZXhwb3J0IGNsYXNzIE51bWJlckNvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCwgQ29udHJvbFZhbHVlQWNjZXNzb3Ige1xyXG5cclxuICBASG9zdEJpbmRpbmcoXCJjbGFzc1wiKSBjbGFzc05hbWU7XHJcblxyXG4gIEBJbnB1dCgpIHB1YmxpYyBwcmVmaXg6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgc3VmZml4OiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIHByZWZpeEljb25TcmM6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgc3VmZml4SWNvblNyYzogc3RyaW5nO1xyXG5cclxuICBASW5wdXQoKSBwdWJsaWMgdGhlbWU6IHN0cmluZyA9IFwibGlnaHRcIjtcclxuICBASW5wdXQoKSBwdWJsaWMgZGlzYWJsZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBASW5wdXQoKSBwdWJsaWMgcmVxdWlyZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBASW5wdXQoKSBwdWJsaWMgbXVsdGlsaW5lOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQElucHV0KCkgcHVibGljIGludmFsaWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuXHJcbiAgQElucHV0KCkgcHVibGljIGxhYmVsOiBTdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIGFzc2lzdGl2ZVRleHQ6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgbmFtZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyB2YWx1ZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBwbGFjZWhvbGRlcjogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBhbGxvd1Zpc2liaWxpdHkgPSBmYWxzZTtcclxuICBASW5wdXQoKSBwdWJsaWMgbWFyZ2luOiBhbnk7XHJcbiAgQElucHV0KCkgcHVibGljIHNpemU6IHN0cmluZztcclxuICBASW5wdXQoKSBtaW5WYWx1ZSA9IDA7XHJcbiAgQElucHV0KCkgbWF4VmFsdWUgPSAtMTtcclxuICBASW5wdXQoKSBkZWNpbWFsUGxhY2UgPSAwO1xyXG4gIEBJbnB1dCgpIGFsbG93RGVjaW1hbCA9IGZhbHNlO1xyXG5cclxuICBAT3V0cHV0KCkgcHVibGljIG9uQ2xpY2tTdWZmaXg6IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIHB1YmxpYyBvbkNsaWNrUHJlZml4OiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBwdWJsaWMgb25DaGFuZ2U6IEV2ZW50RW1pdHRlcjxzdHJpbmc+ID0gbmV3IEV2ZW50RW1pdHRlcjxzdHJpbmc+KCk7XHJcbiAgQE91dHB1dCgpIHB1YmxpYyBvbkJsdXI6IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcblxyXG4gIHJlbmRlcmVkVmFsdWUgPSAnJztcclxuICBwcml2YXRlIF92YWx1ZUNoYW5nZVRyYWNrOiBib29sZWFuO1xyXG5cclxuICBAVmlld0NoaWxkKCdkeGNTaW5nbGVJbnB1dCcsIHsgc3RhdGljOiBmYWxzZSB9KSBzaW5nbGVJbnB1dDogRWxlbWVudFJlZjtcclxuICBAVmlld0NoaWxkKCdkeGNNdWx0aUlucHV0JywgeyBzdGF0aWM6IGZhbHNlIH0pIG11bHRpSW5wdXQ6IEVsZW1lbnRSZWY7XHJcblxyXG4gIHNlbGVjdGlvblN0YXJ0OiBudW1iZXIgPSAwO1xyXG4gIHNlbGVjdGlvbkVuZDogbnVtYmVyID0gMDtcclxuICBjbGlja2VkOiBib29sZWFuID0gZmFsc2U7XHJcbiAgdHlwZSA9ICdudW1iZXInO1xyXG5cclxuICBzaXplcyA9IHtcclxuICAgIHNtYWxsOiBcIjQycHhcIixcclxuICAgIG1lZGl1bTogXCIyNDBweFwiLFxyXG4gICAgbGFyZ2U6IFwiNDgwcHhcIixcclxuICAgIGZpbGxQYXJlbnQ6IFwiMTAwJVwiXHJcbiAgfTtcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICBwcmVmaXg6IG51bGwsXHJcbiAgICBzdWZmaXg6IG51bGwsXHJcbiAgICBwcmVmaXhJY29uU3JjOiBudWxsLFxyXG4gICAgc3VmZml4SWNvblNyYzogbnVsbCxcclxuICAgIHRoZW1lOiBcImxpZ2h0XCIsXHJcbiAgICBkaXNhYmxlZDogZmFsc2UsXHJcbiAgICByZXF1aXJlZDogZmFsc2UsXHJcbiAgICBtdWx0aWxpbmU6IGZhbHNlLFxyXG4gICAgaW52YWxpZDogZmFsc2UsXHJcbiAgICBsYWJlbDogbnVsbCxcclxuICAgIGFzc2lzdGl2ZVRleHQ6IG51bGwsXHJcbiAgICBwbGFjZWhvbGRlcjogbnVsbCxcclxuICAgIG5hbWU6IG51bGwsXHJcbiAgICB2YWx1ZTogbnVsbCxcclxuICAgIG1hcmdpbjogbnVsbCxcclxuICAgIHNpemU6IFwibWVkaXVtXCJcclxuICB9KTtcclxuXHJcbiAgcHVibGljIGZvcm1Db250cm9sID0gbmV3IEZvcm1Db250cm9sKCk7XHJcbiAgcHVibGljIG1hdGNoZXIgPSBuZXcgSW52YWxpZFN0YXRlTWF0Y2hlcigpO1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIHV0aWxzOiBDc3NVdGlscykge1xyXG4gIH1cclxuICBwdWJsaWMgb25Ub3VjaGVkOiAoKSA9PiB2b2lkID0gKCkgPT4geyB9O1xyXG4gIHB1YmxpYyBvbkNoYW5nZVJlZ2lzdGVyID0gKHZhbCkgPT4geyB9O1xyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMucmVuZGVyZWRWYWx1ZSA9IGZvcm1hdE51bWJlcih0aGlzLm1pblZhbHVlLCB0aGlzLm1heFZhbHVlLCB0aGlzLmFsbG93RGVjaW1hbCwgdGhpcy5kZWNpbWFsUGxhY2UsIHRoaXMudmFsdWUgfHwgJycpXHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gIH1cclxuXHJcbiAgbmdBZnRlclZpZXdDaGVja2VkKCk6IHZvaWQge1xyXG4gICAgaWYgKHRoaXMuX3ZhbHVlQ2hhbmdlVHJhY2spIHtcclxuICAgICAgdGhpcy5fdmFsdWVDaGFuZ2VUcmFjayA9IGZhbHNlO1xyXG4gICAgICB0aGlzLm11bHRpbGluZSA/IHRoaXMuc2V0Q3Vyc29yU2VsZWN0aW9uKHRoaXMubXVsdGlJbnB1dCkgOiB0aGlzLnNldEN1cnNvclNlbGVjdGlvbih0aGlzLnNpbmdsZUlucHV0KTtcclxuICAgIH1cclxuICB9XHJcblxyXG5cclxuICB3cml0ZVZhbHVlKHZhbDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLnZhbHVlID0gZm9ybWF0TnVtYmVyKHRoaXMubWluVmFsdWUsIHRoaXMubWF4VmFsdWUsIHRoaXMuYWxsb3dEZWNpbWFsLCB0aGlzLmRlY2ltYWxQbGFjZSwgdmFsKTtcclxuICAgIHRoaXMucmVuZGVyZWRWYWx1ZSA9IHRoaXMudmFsdWU7XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uQ2hhbmdlKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25DaGFuZ2VSZWdpc3RlciA9IGZuO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPblRvdWNoZWQoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vblRvdWNoZWQgPSBmbjtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKTogdm9pZCB7XHJcbiAgICAvLyBpZiAodGhpcy50aGVtZSA9PT0gXCJkYXJrXCIpIHtcclxuICAgIC8vICAgdGhpcy5pc0xpZ2h0ID0gZmFsc2U7XHJcbiAgICAvLyAgIHRoaXMuaXNEYXJrID0gdHJ1ZTtcclxuICAgIC8vIH0gZWxzZSB7XHJcbiAgICAvLyAgIHRoaXMuaXNMaWdodCA9IHRydWU7XHJcbiAgICAvLyAgIHRoaXMuaXNEYXJrID0gZmFsc2U7XHJcbiAgICAvLyB9XHJcbiAgICAvLyB0aGlzLmlzRGlzYWJsZWQgPSB0aGlzLmRpc2FibGVkO1xyXG5cclxuICAgIHRoaXMucmVuZGVyZWRWYWx1ZSA9IGZvcm1hdE51bWJlcih0aGlzLm1pblZhbHVlLCB0aGlzLm1heFZhbHVlLCB0aGlzLmFsbG93RGVjaW1hbCwgdGhpcy5kZWNpbWFsUGxhY2UsIHRoaXMudmFsdWUgfHwgJycpXHJcbiAgICB0aGlzLmxhYmVsID0gdGhpcy5sYWJlbCB8fCAnJztcclxuICAgIHRoaXMubWF0Y2hlci5zZXRJbnZhbGlkKHRoaXMuaW52YWxpZCk7XHJcblxyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcblxyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICAgIHRoaXMuX3ZhbHVlQ2hhbmdlVHJhY2sgPSB0cnVlO1xyXG4gICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHRoaXMucmVuZGVyZWRWYWx1ZSk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25DaGFuZ2VkKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLmNsaWNrZWQgPSBmYWxzZTtcclxuXHJcbiAgICAkZXZlbnQudGFyZ2V0LnZhbHVlID0gZm9ybWF0TnVtYmVyKHRoaXMubWluVmFsdWUsIHRoaXMubWF4VmFsdWUsIHRoaXMuYWxsb3dEZWNpbWFsLCB0aGlzLmRlY2ltYWxQbGFjZSwgJGV2ZW50LnRhcmdldC52YWx1ZSlcclxuXHJcbiAgICB0aGlzLm9uQ2hhbmdlLmVtaXQoJGV2ZW50LnRhcmdldC52YWx1ZSk7XHJcblxyXG4gICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gJGV2ZW50LnRhcmdldC52YWx1ZTtcclxuICAgIHRoaXMub25DaGFuZ2VSZWdpc3Rlcih0aGlzLnJlbmRlcmVkVmFsdWUpO1xyXG5cclxuICB9XHJcblxyXG4gIC8qKlxyXG4gICAqIGludGVybmFsIGNsaWNrIGV2ZW50IGhhbmRsZXJcclxuICAgKlxyXG4gICAqIEBwYXJhbSAkZXZlbnRcclxuICAgKi9cclxuICBwdWJsaWMgb25DbGlja0hhbmRsZSgkZXZlbnQpOiB2b2lkIHtcclxuICAgIHRoaXMuY2xpY2tlZCA9IHRydWU7XHJcbiAgfVxyXG5cclxuICAvKipcclxuICAgKkV4ZWN1dGVkIHdoZW4gaW5wdXQgbG9zdCB0aGUgZm9jdXNcclxuICAgKi9cclxuICBwdWJsaWMgb25CbHVySGFuZGxlKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLnJlbmRlcmVkVmFsdWUgPSBmb3JtYXROdW1iZXIodGhpcy5taW5WYWx1ZSwgdGhpcy5tYXhWYWx1ZSwgdGhpcy5hbGxvd0RlY2ltYWwsIHRoaXMuZGVjaW1hbFBsYWNlLCB0aGlzLnJlbmRlcmVkVmFsdWUpO1xyXG5cclxuICAgIHRoaXMub25CbHVyLmVtaXQodGhpcy5yZW5kZXJlZFZhbHVlKTtcclxuICAgIHRoaXMub25DaGFuZ2VSZWdpc3Rlcih0aGlzLnJlbmRlcmVkVmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uQ2xpY2tTdWZmaXhIYW5kbGVyKCRldmVudCk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNsaWNrU3VmZml4LmVtaXQoJGV2ZW50KTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkNsaWNrUHJlZml4SGFuZGxlcigkZXZlbnQpOiB2b2lkIHtcclxuICAgIHRoaXMub25DbGlja1ByZWZpeC5lbWl0KCRldmVudCk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIHNldEN1cnNvclNlbGVjdGlvbihpbnB1dDogRWxlbWVudFJlZikge1xyXG4gICAgaWYgKCF0aGlzLmNsaWNrZWQgJiYgaW5wdXQpIHtcclxuICAgICAgLy8gaW5wdXQubmF0aXZlRWxlbWVudC5zZWxlY3Rpb25TdGFydCA9IHRoaXMuc2VsZWN0aW9uU3RhcnQ7XHJcbiAgICAgIC8vIGlucHV0Lm5hdGl2ZUVsZW1lbnQuc2VsZWN0aW9uRW5kID0gdGhpcy5zZWxlY3Rpb25FbmQ7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBjYWxjdWxhdGVXaWR0aChpbnB1dHMpIHtcclxuICAgIGlmIChpbnB1dHMuc2l6ZSA9PT0gXCJmaWxsUGFyZW50XCIpIHtcclxuICAgICAgcmV0dXJuIHRoaXMudXRpbHMuY2FsY3VsYXRlV2lkdGgodGhpcy5zaXplcywgaW5wdXRzKTtcclxuICAgIH1cclxuICAgIC8vIHJldHVybiBjc3NgXHJcbiAgICAvLyAgIHdpZHRoOiAke3RoaXMuc2l6ZXNbaW5wdXRzLnNpemVdfTtcclxuICAgIC8vIGA7XHJcbiAgfVxyXG5cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBtaW4taGVpZ2h0OiAzNHB4O1xyXG4gICAgICBtYXgtaGVpZ2h0OiA3NHB4O1xyXG4gICAgICAke3RoaXMuY2FsY3VsYXRlV2lkdGgoaW5wdXRzKX1cclxuICAgICAgJHt0aGlzLnV0aWxzLmdldE1hcmdpbnMoaW5wdXRzLm1hcmdpbil9XHJcbiAgICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG5cclxuICAgICAgLnByZWZpeEVsZW1lbnQge1xyXG4gICAgICAgIG1hcmdpbi1yaWdodDogMTJweDtcclxuICAgICAgfVxyXG4gICAgICAuc3VmZml4RWxlbWVudCB7XHJcbiAgICAgICAgbWFyZ2luLWxlZnQ6IDhweDtcclxuICAgICAgICBtYXJnaW4tcmlnaHQ6IDhweDtcclxuICAgICAgfVxyXG5cclxuICAgICAgdGV4dGFyZWEge1xyXG4gICAgICAgIG1pbi1oZWlnaHQ6IDc2cHg7XHJcbiAgICAgICAgbWF4LWhlaWdodDogMTAwcHg7XHJcbiAgICAgICAgJHt0aGlzLnV0aWxzLmNhbGN1bGF0ZU1pbldpZHRoKHRoaXMuc2l6ZXMsIGlucHV0cy5tYXJnaW4pfVxyXG4gICAgICAgIG1heC13aWR0aDogNzI2cHg7XHJcbiAgICAgICAgJjo6LXdlYmtpdC1zY3JvbGxiYXIge1xyXG4gICAgICAgICAgd2lkdGg6IDNweDtcclxuICAgICAgICB9XHJcbiAgICAgICAgJjo6LXdlYmtpdC1zY3JvbGxiYXItdHJhY2sge1xyXG4gICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tbGlnaHRHcmV5LCAjRDlEOUQ5KTtcclxuICAgICAgICAgIGJvcmRlci1yYWRpdXM6IDNweDtcclxuICAgICAgICB9XHJcbiAgICAgICAgJjo6LXdlYmtpdC1zY3JvbGxiYXItdGh1bWIge1xyXG4gICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tZGFya0dyZXksICM2NjY2NjYpO1xyXG4gICAgICAgICAgYm9yZGVyLXJhZGl1czogM3B4O1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG5cclxuICAgICAgJi5kaXNhYmxlZCB7XHJcbiAgICAgICAgY3Vyc29yOiBub3QtYWxsb3dlZDtcclxuICAgICAgfVxyXG4gICAgICAubWF0LWZvcm0tZmllbGQge1xyXG4gICAgICAgIGxpbmUtaGVpZ2h0OiB1bnNldDtcclxuICAgICAgICB3aWR0aDogMTAwJTtcclxuICAgICAgICBtYXgtaGVpZ2h0OiA3NHB4O1xyXG4gICAgICAgIGlucHV0IHtcclxuICAgICAgICAgIG1pbi1oZWlnaHQ6IDIycHg7XHJcbiAgICAgICAgICB0ZXh0LW92ZXJmbG93OiBlbGxpcHNpcztcclxuICAgICAgICB9XHJcbiAgICAgICAgaW1nIHtcclxuICAgICAgICAgIHdpZHRoOiAyMHB4O1xyXG4gICAgICAgICAgaGVpZ2h0OiAyMHB4O1xyXG4gICAgICAgIH1cclxuICAgICAgICAmLmRpc2FibGVkIHtcclxuICAgICAgICAgIHBvaW50ZXItZXZlbnRzOiBub25lO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG5cclxuICAgICAgLm1hdC1mb3JtLWZpZWxkIHtcclxuICAgICAgICAmLm1hdC1mb3JtLWZpZWxkLXNob3VsZC1mbG9hdCB7XHJcbiAgICAgICAgICAubWF0LWZvcm0tZmllbGQtaW5maXgge1xyXG4gICAgICAgICAgICBwYWRkaW5nLWJvdHRvbTogN3B4O1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgbWF0LWxhYmVsIHtcclxuICAgICAgICAgICAgZm9udC1zaXplOiAxNXB4O1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgLm1hdC1mb3JtLWZpZWxkLWxhYmVsLXdyYXBwZXIge1xyXG4gICAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICAgIC5tYXQtZm9ybS1maWVsZC1sYWJlbCB7XHJcbiAgICAgICAgICAgIGZsZXgtZGlyZWN0aW9uOiByb3ctcmV2ZXJzZTtcclxuICAgICAgICAgICAganVzdGlmeS1jb250ZW50OiBmbGV4LWVuZDtcclxuICAgICAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgICAgLm1hdC1mb3JtLWZpZWxkLXN1YnNjcmlwdC13cmFwcGVyIHtcclxuICAgICAgICAgIG1hcmdpbi10b3A6IDZweDtcclxuICAgICAgICB9XHJcblxyXG4gICAgICAgIC5tYXQtZm9ybS1maWVsZC1pbmZpeCB7XHJcbiAgICAgICAgICBwYWRkaW5nLXRvcDogNnB4O1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG5cclxuICAgICAgLm1hdC1mb3JtLWZpZWxkLWZsZXgge1xyXG4gICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgICAgLm1hdC1mb3JtLWZpZWxkLWluZml4IHtcclxuICAgICAgICAgIGJvcmRlci10b3A6IHVuc2V0O1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcbn1cclxuXHJcbi8qKiBFcnJvciB3aGVuIGludmFsaWQgY29udHJvbCBpcyBkaXJ0eSwgdG91Y2hlZCwgb3Igc3VibWl0dGVkLiAqL1xyXG5jbGFzcyBJbnZhbGlkU3RhdGVNYXRjaGVyIGltcGxlbWVudHMgRXJyb3JTdGF0ZU1hdGNoZXIge1xyXG4gIHByaXZhdGUgaW52YWxpZDogYm9vbGVhbjtcclxuICBpc0Vycm9yU3RhdGUoKTogYm9vbGVhbiB7XHJcbiAgICByZXR1cm4gdGhpcy5pbnZhbGlkO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIHNldEludmFsaWQoaW52YWxpZDogYm9vbGVhbik6IHZvaWQge1xyXG4gICAgdGhpcy5pbnZhbGlkID0gaW52YWxpZDtcclxuICB9XHJcblxyXG59XHJcblxyXG5cclxuZnVuY3Rpb24gZm9ybWF0TnVtYmVyKG1pblZhbHVlLCBtYXhWYWx1ZSwgYWxsb3dkZWNpbWFsdmFsdWUsIGRlY2ltYWxQbGFjZSwgdmFsdWUpIHtcclxuICBsZXQgdHJhbnNmb3JtZWRJbnB1dDtcclxuICBpZiAodmFsdWUpIHtcclxuICAgIGlmIChhbGxvd2RlY2ltYWx2YWx1ZSkge1xyXG4gICAgICBjb25zdCB2YWxTdHJpbmcgPSB2YWx1ZS50b1N0cmluZygpO1xyXG4gICAgICB0cmFuc2Zvcm1lZElucHV0ID0gcGFyc2VGbG9hdCh2YWxTdHJpbmcucmVwbGFjZSgvW14wLTlcXC5dL2csICcnKSk7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICBjb25zdCB2YWxTdHJpbmcgPSB2YWx1ZS50b1N0cmluZygpO1xyXG4gICAgICB0cmFuc2Zvcm1lZElucHV0ID0gcGFyc2VGbG9hdCh2YWxTdHJpbmcucmVwbGFjZSgvW14wLTldL2csICcnKSk7XHJcbiAgICB9XHJcblxyXG5cclxuICAgIGlmIChtYXhWYWx1ZSAmJiBtYXhWYWx1ZSAhPT0gLTEpIHtcclxuICAgICAgaWYgKHBhcnNlRmxvYXQodHJhbnNmb3JtZWRJbnB1dCkgPiBwYXJzZUZsb2F0KG1heFZhbHVlKSkge1xyXG4gICAgICAgIHRyYW5zZm9ybWVkSW5wdXQgPSAwO1xyXG4gICAgICB9XHJcbiAgICB9XHJcblxyXG5cclxuICAgIGlmICh0cmFuc2Zvcm1lZElucHV0ICE9PSAwKSB7XHJcbiAgICAgIGNvbnN0IHRyYW5zZm9ybWVkSW5wdXRWID0gdHJhbnNmb3JtZWRJbnB1dC50b1N0cmluZygpO1xyXG4gICAgICB0cmFuc2Zvcm1lZElucHV0ID0gcGFyc2VGbG9hdCh0cmFuc2Zvcm1lZElucHV0Vi5yZXBsYWNlKC9cXGIoPzowKigwXFwuXFxkKyl8MCspL2csICckMScpKTtcclxuICAgIH1cclxuXHJcbiAgICBpZiAodHJhbnNmb3JtZWRJbnB1dCA9PT0gJycpXHJcbiAgICAgIHRyYW5zZm9ybWVkSW5wdXQgPSAwO1xyXG5cclxuICAgIHJldHVybiB0cmFuc2Zvcm1lZElucHV0O1xyXG4gIH1cclxuICBlbHNlIHtcclxuICAgIHJldHVybiAwO1xyXG4gIH1cclxufVxyXG4iXX0=