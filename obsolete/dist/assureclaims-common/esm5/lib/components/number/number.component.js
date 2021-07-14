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
                    selector: 'assureclaims-common-number',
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibnVtYmVyLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9udW1iZXIvbnVtYmVyLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUVULFdBQVcsRUFDWCxLQUFLLEVBQ0wsTUFBTSxFQUNOLFlBQVksRUFHWixTQUFTLEVBQ1QsVUFBVSxFQUNYLE1BQU0sZUFBZSxDQUFDO0FBRXZCLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLGtCQUFrQixDQUFDO0FBQzVDLE9BQU8sRUFBRSxVQUFVLEVBQTRCLE1BQU0sZUFBZSxDQUFDO0FBQ3JFLE9BQU8sRUFBRSxXQUFXLEVBQUUsaUJBQWlCLEVBQXdCLE1BQU0sZ0JBQWdCLENBQUM7QUFDdEYsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUU5QjtJQW1GRSx5QkFBb0IsS0FBZTtRQUFmLFVBQUssR0FBTCxLQUFLLENBQVU7UUFoRW5CLFVBQUssR0FBVyxPQUFPLENBQUM7UUFDeEIsYUFBUSxHQUFZLEtBQUssQ0FBQztRQUMxQixhQUFRLEdBQVksS0FBSyxDQUFDO1FBQzFCLGNBQVMsR0FBWSxLQUFLLENBQUM7UUFDM0IsWUFBTyxHQUFZLEtBQUssQ0FBQztRQU96QixvQkFBZSxHQUFHLEtBQUssQ0FBQztRQUcvQixhQUFRLEdBQUcsQ0FBQyxDQUFDO1FBQ2IsYUFBUSxHQUFHLENBQUMsQ0FBQyxDQUFDO1FBQ2QsaUJBQVksR0FBRyxDQUFDLENBQUM7UUFDakIsaUJBQVksR0FBRyxLQUFLLENBQUM7UUFFYixrQkFBYSxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBQzNELGtCQUFhLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7UUFDM0QsYUFBUSxHQUF5QixJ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RUFBRTs7Z0JBQ3BCLGlCQUFpQixHQUFHLGdCQUFnQixDQUFDLFFBQVEsRUFBRTtZQUNyRCxnQkFBZ0IsR0FBRyxVQUFVLENBQUMsaUJBQWlCLENBQUMsT0FBTyxDQUFDLHNCQUFzQixFQUFFLElBQUksQ0FBQyxDQUFDLENBQUM7U0FDeEY7UUFFRCxJQUFJLGdCQUFnQixLQUFLLEVBQUU7WUFDekIsZ0JBQWdCLEdBQUcsQ0FBQyxDQUFDO1FBRXZCLE9BQU8sZ0JBQWdCLENBQUM7S0FDekI7U0FDSTtRQUNILE9BQU8sQ0FBQyxDQUFDO0tBQ1Y7QUFDSCxDQUFDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgT25DaGFuZ2VzLFxyXG4gIEhvc3RCaW5kaW5nLFxyXG4gIElucHV0LFxyXG4gIE91dHB1dCxcclxuICBFdmVudEVtaXR0ZXIsXHJcbiAgU2ltcGxlQ2hhbmdlcyxcclxuICBDaGFuZ2VEZXRlY3Rpb25TdHJhdGVneSxcclxuICBWaWV3Q2hpbGQsXHJcbiAgZm9yd2FyZFJlZlxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IEVycm9yU3RhdGVNYXRjaGVyIH0gZnJvbSBcIkBhbmd1bGFyL21hdGVyaWFsXCI7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gXCJyeGpzXCI7XHJcbmltcG9ydCB7IENzc1V0aWxzIH0gZnJvbSBcIi4uLy4uL3Njc3MvdXRpbHNcIjtcclxuaW1wb3J0IHsgRWxlbWVudFJlZiwgT25Jbml0LCBBZnRlclZpZXdDaGVja2VkIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IEZvcm1Db250cm9sLCBOR19WQUxVRV9BQ0NFU1NPUiwgQ29udHJvbFZhbHVlQWNjZXNzb3IgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2Fzc3VyZWNsYWltcy1jb21tb24tbnVtYmVyJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vbnVtYmVyLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9udW1iZXIuY29tcG9uZW50LnNjc3MnXSxcclxuICBwcm92aWRlcnM6IFtDc3NVdGlscywge1xyXG4gICAgcHJvdmlkZTogTkdfVkFMVUVfQUNDRVNTT1IsXHJcbiAgICB1c2VFeGlzdGluZzogZm9yd2FyZFJlZigoKSA9PiBOdW1iZXJDb21wb25lbnQpLFxyXG4gICAgbXVsdGk6IHRydWVcclxuICB9XVxyXG59KVxyXG5leHBvcnQgY2xhc3MgTnVtYmVyQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0LCBDb250cm9sVmFsdWVBY2Nlc3NvciB7XHJcblxyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuXHJcbiAgQElucHV0KCkgcHVibGljIHByZWZpeDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBzdWZmaXg6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgcHJlZml4SWNvblNyYzogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBzdWZmaXhJY29uU3JjOiBzdHJpbmc7XHJcblxyXG4gIEBJbnB1dCgpIHB1YmxpYyB0aGVtZTogc3RyaW5nID0gXCJsaWdodFwiO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBkaXNhYmxlZDogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyByZXF1aXJlZDogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBtdWx0aWxpbmU6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBASW5wdXQoKSBwdWJsaWMgaW52YWxpZDogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICBASW5wdXQoKSBwdWJsaWMgbGFiZWw6IFN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgYXNzaXN0aXZlVGV4dDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBuYW1lOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIHZhbHVlOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIHBsYWNlaG9sZGVyOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIGFsbG93VmlzaWJpbGl0eSA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBtYXJnaW46IGFueTtcclxuICBASW5wdXQoKSBwdWJsaWMgc2l6ZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIG1pblZhbHVlID0gMDtcclxuICBASW5wdXQoKSBtYXhWYWx1ZSA9IC0xO1xyXG4gIEBJbnB1dCgpIGRlY2ltYWxQbGFjZSA9IDA7XHJcbiAgQElucHV0KCkgYWxsb3dEZWNpbWFsID0gZmFsc2U7XHJcblxyXG4gIEBPdXRwdXQoKSBwdWJsaWMgb25DbGlja1N1ZmZpeDogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgcHVibGljIG9uQ2xpY2tQcmVmaXg6IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIHB1YmxpYyBvbkNoYW5nZTogRXZlbnRFbWl0dGVyPHN0cmluZz4gPSBuZXcgRXZlbnRFbWl0dGVyPHN0cmluZz4oKTtcclxuICBAT3V0cHV0KCkgcHVibGljIG9uQmx1cjogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgcmVuZGVyZWRWYWx1ZSA9ICcnO1xyXG4gIHByaXZhdGUgX3ZhbHVlQ2hhbmdlVHJhY2s6IGJvb2xlYW47XHJcblxyXG4gIEBWaWV3Q2hpbGQoJ2R4Y1NpbmdsZUlucHV0JywgeyBzdGF0aWM6IGZhbHNlIH0pIHNpbmdsZUlucHV0OiBFbGVtZW50UmVmO1xyXG4gIEBWaWV3Q2hpbGQoJ2R4Y011bHRpSW5wdXQnLCB7IHN0YXRpYzogZmFsc2UgfSkgbXVsdGlJbnB1dDogRWxlbWVudFJlZjtcclxuXHJcbiAgc2VsZWN0aW9uU3RhcnQ6IG51bWJlciA9IDA7XHJcbiAgc2VsZWN0aW9uRW5kOiBudW1iZXIgPSAwO1xyXG4gIGNsaWNrZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuICB0eXBlID0gJ251bWJlcic7XHJcblxyXG4gIHNpemVzID0ge1xyXG4gICAgc21hbGw6IFwiNDJweFwiLFxyXG4gICAgbWVkaXVtOiBcIjI0MHB4XCIsXHJcbiAgICBsYXJnZTogXCI0ODBweFwiLFxyXG4gICAgZmlsbFBhcmVudDogXCIxMDAlXCJcclxuICB9O1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIHByZWZpeDogbnVsbCxcclxuICAgIHN1ZmZpeDogbnVsbCxcclxuICAgIHByZWZpeEljb25TcmM6IG51bGwsXHJcbiAgICBzdWZmaXhJY29uU3JjOiBudWxsLFxyXG4gICAgdGhlbWU6IFwibGlnaHRcIixcclxuICAgIGRpc2FibGVkOiBmYWxzZSxcclxuICAgIHJlcXVpcmVkOiBmYWxzZSxcclxuICAgIG11bHRpbGluZTogZmFsc2UsXHJcbiAgICBpbnZhbGlkOiBmYWxzZSxcclxuICAgIGxhYmVsOiBudWxsLFxyXG4gICAgYXNzaXN0aXZlVGV4dDogbnVsbCxcclxuICAgIHBsYWNlaG9sZGVyOiBudWxsLFxyXG4gICAgbmFtZTogbnVsbCxcclxuICAgIHZhbHVlOiBudWxsLFxyXG4gICAgbWFyZ2luOiBudWxsLFxyXG4gICAgc2l6ZTogXCJtZWRpdW1cIlxyXG4gIH0pO1xyXG5cclxuICBwdWJsaWMgZm9ybUNvbnRyb2wgPSBuZXcgRm9ybUNvbnRyb2woKTtcclxuICBwdWJsaWMgbWF0Y2hlciA9IG5ldyBJbnZhbGlkU3RhdGVNYXRjaGVyKCk7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzKSB7XHJcbiAgfVxyXG4gIHB1YmxpYyBvblRvdWNoZWQ6ICgpID0+IHZvaWQgPSAoKSA9PiB7IH07XHJcbiAgcHVibGljIG9uQ2hhbmdlUmVnaXN0ZXIgPSAodmFsKSA9PiB7IH07XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gZm9ybWF0TnVtYmVyKHRoaXMubWluVmFsdWUsIHRoaXMubWF4VmFsdWUsIHRoaXMuYWxsb3dEZWNpbWFsLCB0aGlzLmRlY2ltYWxQbGFjZSwgdGhpcy52YWx1ZSB8fCAnJylcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuICBuZ0FmdGVyVmlld0NoZWNrZWQoKTogdm9pZCB7XHJcbiAgICBpZiAodGhpcy5fdmFsdWVDaGFuZ2VUcmFjaykge1xyXG4gICAgICB0aGlzLl92YWx1ZUNoYW5nZVRyYWNrID0gZmFsc2U7XHJcbiAgICAgIHRoaXMubXVsdGlsaW5lID8gdGhpcy5zZXRDdXJzb3JTZWxlY3Rpb24odGhpcy5tdWx0aUlucHV0KSA6IHRoaXMuc2V0Q3Vyc29yU2VsZWN0aW9uKHRoaXMuc2luZ2xlSW5wdXQpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcblxyXG4gIHdyaXRlVmFsdWUodmFsOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMudmFsdWUgPSBmb3JtYXROdW1iZXIodGhpcy5taW5WYWx1ZSwgdGhpcy5tYXhWYWx1ZSwgdGhpcy5hbGxvd0RlY2ltYWwsIHRoaXMuZGVjaW1hbFBsYWNlLCB2YWwpO1xyXG4gICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gdGhpcy52YWx1ZTtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25DaGFuZ2UoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyID0gZm47XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uVG91Y2hlZChmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uVG91Y2hlZCA9IGZuO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIC8vIGlmICh0aGlzLnRoZW1lID09PSBcImRhcmtcIikge1xyXG4gICAgLy8gICB0aGlzLmlzTGlnaHQgPSBmYWxzZTtcclxuICAgIC8vICAgdGhpcy5pc0RhcmsgPSB0cnVlO1xyXG4gICAgLy8gfSBlbHNlIHtcclxuICAgIC8vICAgdGhpcy5pc0xpZ2h0ID0gdHJ1ZTtcclxuICAgIC8vICAgdGhpcy5pc0RhcmsgPSBmYWxzZTtcclxuICAgIC8vIH1cclxuICAgIC8vIHRoaXMuaXNEaXNhYmxlZCA9IHRoaXMuZGlzYWJsZWQ7XHJcblxyXG4gICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gZm9ybWF0TnVtYmVyKHRoaXMubWluVmFsdWUsIHRoaXMubWF4VmFsdWUsIHRoaXMuYWxsb3dEZWNpbWFsLCB0aGlzLmRlY2ltYWxQbGFjZSwgdGhpcy52YWx1ZSB8fCAnJylcclxuICAgIHRoaXMubGFiZWwgPSB0aGlzLmxhYmVsIHx8ICcnO1xyXG4gICAgdGhpcy5tYXRjaGVyLnNldEludmFsaWQodGhpcy5pbnZhbGlkKTtcclxuXHJcbiAgICBjb25zdCBpbnB1dHMgPSBPYmplY3Qua2V5cyhjaGFuZ2VzKS5yZWR1Y2UoKHJlc3VsdCwgaXRlbSkgPT4ge1xyXG4gICAgICByZXN1bHRbaXRlbV0gPSBjaGFuZ2VzW2l0ZW1dLmN1cnJlbnRWYWx1ZTtcclxuICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgIH0sIHt9KTtcclxuXHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gICAgdGhpcy5fdmFsdWVDaGFuZ2VUcmFjayA9IHRydWU7XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIodGhpcy5yZW5kZXJlZFZhbHVlKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkNoYW5nZWQoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMuY2xpY2tlZCA9IGZhbHNlO1xyXG5cclxuICAgICRldmVudC50YXJnZXQudmFsdWUgPSBmb3JtYXROdW1iZXIodGhpcy5taW5WYWx1ZSwgdGhpcy5tYXhWYWx1ZSwgdGhpcy5hbGxvd0RlY2ltYWwsIHRoaXMuZGVjaW1hbFBsYWNlLCAkZXZlbnQudGFyZ2V0LnZhbHVlKVxyXG5cclxuICAgIHRoaXMub25DaGFuZ2UuZW1pdCgkZXZlbnQudGFyZ2V0LnZhbHVlKTtcclxuXHJcbiAgICB0aGlzLnJlbmRlcmVkVmFsdWUgPSAkZXZlbnQudGFyZ2V0LnZhbHVlO1xyXG4gICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHRoaXMucmVuZGVyZWRWYWx1ZSk7XHJcblxyXG4gIH1cclxuXHJcbiAgLyoqXHJcbiAgICogaW50ZXJuYWwgY2xpY2sgZXZlbnQgaGFuZGxlclxyXG4gICAqXHJcbiAgICogQHBhcmFtICRldmVudFxyXG4gICAqL1xyXG4gIHB1YmxpYyBvbkNsaWNrSGFuZGxlKCRldmVudCk6IHZvaWQge1xyXG4gICAgdGhpcy5jbGlja2VkID0gdHJ1ZTtcclxuICB9XHJcblxyXG4gIC8qKlxyXG4gICAqRXhlY3V0ZWQgd2hlbiBpbnB1dCBsb3N0IHRoZSBmb2N1c1xyXG4gICAqL1xyXG4gIHB1YmxpYyBvbkJsdXJIYW5kbGUoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMucmVuZGVyZWRWYWx1ZSA9IGZvcm1hdE51bWJlcih0aGlzLm1pblZhbHVlLCB0aGlzLm1heFZhbHVlLCB0aGlzLmFsbG93RGVjaW1hbCwgdGhpcy5kZWNpbWFsUGxhY2UsIHRoaXMucmVuZGVyZWRWYWx1ZSk7XHJcblxyXG4gICAgdGhpcy5vbkJsdXIuZW1pdCh0aGlzLnJlbmRlcmVkVmFsdWUpO1xyXG4gICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHRoaXMucmVuZGVyZWRWYWx1ZSk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25DbGlja1N1ZmZpeEhhbmRsZXIoJGV2ZW50KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2xpY2tTdWZmaXguZW1pdCgkZXZlbnQpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uQ2xpY2tQcmVmaXhIYW5kbGVyKCRldmVudCk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNsaWNrUHJlZml4LmVtaXQoJGV2ZW50KTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgc2V0Q3Vyc29yU2VsZWN0aW9uKGlucHV0OiBFbGVtZW50UmVmKSB7XHJcbiAgICBpZiAoIXRoaXMuY2xpY2tlZCAmJiBpbnB1dCkge1xyXG4gICAgICAvLyBpbnB1dC5uYXRpdmVFbGVtZW50LnNlbGVjdGlvblN0YXJ0ID0gdGhpcy5zZWxlY3Rpb25TdGFydDtcclxuICAgICAgLy8gaW5wdXQubmF0aXZlRWxlbWVudC5zZWxlY3Rpb25FbmQgPSB0aGlzLnNlbGVjdGlvbkVuZDtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGNhbGN1bGF0ZVdpZHRoKGlucHV0cykge1xyXG4gICAgaWYgKGlucHV0cy5zaXplID09PSBcImZpbGxQYXJlbnRcIikge1xyXG4gICAgICByZXR1cm4gdGhpcy51dGlscy5jYWxjdWxhdGVXaWR0aCh0aGlzLnNpemVzLCBpbnB1dHMpO1xyXG4gICAgfVxyXG4gICAgLy8gcmV0dXJuIGNzc2BcclxuICAgIC8vICAgd2lkdGg6ICR7dGhpcy5zaXplc1tpbnB1dHMuc2l6ZV19O1xyXG4gICAgLy8gYDtcclxuICB9XHJcblxyXG4gIGdldER5bmFtaWNTdHlsZShpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIG1pbi1oZWlnaHQ6IDM0cHg7XHJcbiAgICAgIG1heC1oZWlnaHQ6IDc0cHg7XHJcbiAgICAgICR7dGhpcy5jYWxjdWxhdGVXaWR0aChpbnB1dHMpfVxyXG4gICAgICAke3RoaXMudXRpbHMuZ2V0TWFyZ2lucyhpbnB1dHMubWFyZ2luKX1cclxuICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcblxyXG4gICAgICAucHJlZml4RWxlbWVudCB7XHJcbiAgICAgICAgbWFyZ2luLXJpZ2h0OiAxMnB4O1xyXG4gICAgICB9XHJcbiAgICAgIC5zdWZmaXhFbGVtZW50IHtcclxuICAgICAgICBtYXJnaW4tbGVmdDogOHB4O1xyXG4gICAgICAgIG1hcmdpbi1yaWdodDogOHB4O1xyXG4gICAgICB9XHJcblxyXG4gICAgICB0ZXh0YXJlYSB7XHJcbiAgICAgICAgbWluLWhlaWdodDogNzZweDtcclxuICAgICAgICBtYXgtaGVpZ2h0OiAxMDBweDtcclxuICAgICAgICAke3RoaXMudXRpbHMuY2FsY3VsYXRlTWluV2lkdGgodGhpcy5zaXplcywgaW5wdXRzLm1hcmdpbil9XHJcbiAgICAgICAgbWF4LXdpZHRoOiA3MjZweDtcclxuICAgICAgICAmOjotd2Via2l0LXNjcm9sbGJhciB7XHJcbiAgICAgICAgICB3aWR0aDogM3B4O1xyXG4gICAgICAgIH1cclxuICAgICAgICAmOjotd2Via2l0LXNjcm9sbGJhci10cmFjayB7XHJcbiAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1saWdodEdyZXksICNEOUQ5RDkpO1xyXG4gICAgICAgICAgYm9yZGVyLXJhZGl1czogM3B4O1xyXG4gICAgICAgIH1cclxuICAgICAgICAmOjotd2Via2l0LXNjcm9sbGJhci10aHVtYiB7XHJcbiAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1kYXJrR3JleSwgIzY2NjY2Nik7XHJcbiAgICAgICAgICBib3JkZXItcmFkaXVzOiAzcHg7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcblxyXG4gICAgICAmLmRpc2FibGVkIHtcclxuICAgICAgICBjdXJzb3I6IG5vdC1hbGxvd2VkO1xyXG4gICAgICB9XHJcbiAgICAgIC5tYXQtZm9ybS1maWVsZCB7XHJcbiAgICAgICAgbGluZS1oZWlnaHQ6IHVuc2V0O1xyXG4gICAgICAgIHdpZHRoOiAxMDAlO1xyXG4gICAgICAgIG1heC1oZWlnaHQ6IDc0cHg7XHJcbiAgICAgICAgaW5wdXQge1xyXG4gICAgICAgICAgbWluLWhlaWdodDogMjJweDtcclxuICAgICAgICAgIHRleHQtb3ZlcmZsb3c6IGVsbGlwc2lzO1xyXG4gICAgICAgIH1cclxuICAgICAgICBpbWcge1xyXG4gICAgICAgICAgd2lkdGg6IDIwcHg7XHJcbiAgICAgICAgICBoZWlnaHQ6IDIwcHg7XHJcbiAgICAgICAgfVxyXG4gICAgICAgICYuZGlzYWJsZWQge1xyXG4gICAgICAgICAgcG9pbnRlci1ldmVudHM6IG5vbmU7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcblxyXG4gICAgICAubWF0LWZvcm0tZmllbGQge1xyXG4gICAgICAgICYubWF0LWZvcm0tZmllbGQtc2hvdWxkLWZsb2F0IHtcclxuICAgICAgICAgIC5tYXQtZm9ybS1maWVsZC1pbmZpeCB7XHJcbiAgICAgICAgICAgIHBhZGRpbmctYm90dG9tOiA3cHg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBtYXQtbGFiZWwge1xyXG4gICAgICAgICAgICBmb250LXNpemU6IDE1cHg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICAubWF0LWZvcm0tZmllbGQtbGFiZWwtd3JhcHBlciB7XHJcbiAgICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgICAgLm1hdC1mb3JtLWZpZWxkLWxhYmVsIHtcclxuICAgICAgICAgICAgZmxleC1kaXJlY3Rpb246IHJvdy1yZXZlcnNlO1xyXG4gICAgICAgICAgICBqdXN0aWZ5LWNvbnRlbnQ6IGZsZXgtZW5kO1xyXG4gICAgICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgICAubWF0LWZvcm0tZmllbGQtc3Vic2NyaXB0LXdyYXBwZXIge1xyXG4gICAgICAgICAgbWFyZ2luLXRvcDogNnB4O1xyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgLm1hdC1mb3JtLWZpZWxkLWluZml4IHtcclxuICAgICAgICAgIHBhZGRpbmctdG9wOiA2cHg7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcblxyXG4gICAgICAubWF0LWZvcm0tZmllbGQtZmxleCB7XHJcbiAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgICAubWF0LWZvcm0tZmllbGQtaW5maXgge1xyXG4gICAgICAgICAgYm9yZGVyLXRvcDogdW5zZXQ7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxufVxyXG5cclxuLyoqIEVycm9yIHdoZW4gaW52YWxpZCBjb250cm9sIGlzIGRpcnR5LCB0b3VjaGVkLCBvciBzdWJtaXR0ZWQuICovXHJcbmNsYXNzIEludmFsaWRTdGF0ZU1hdGNoZXIgaW1wbGVtZW50cyBFcnJvclN0YXRlTWF0Y2hlciB7XHJcbiAgcHJpdmF0ZSBpbnZhbGlkOiBib29sZWFuO1xyXG4gIGlzRXJyb3JTdGF0ZSgpOiBib29sZWFuIHtcclxuICAgIHJldHVybiB0aGlzLmludmFsaWQ7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgc2V0SW52YWxpZChpbnZhbGlkOiBib29sZWFuKTogdm9pZCB7XHJcbiAgICB0aGlzLmludmFsaWQgPSBpbnZhbGlkO1xyXG4gIH1cclxuXHJcbn1cclxuXHJcblxyXG5mdW5jdGlvbiBmb3JtYXROdW1iZXIobWluVmFsdWUsIG1heFZhbHVlLCBhbGxvd2RlY2ltYWx2YWx1ZSwgZGVjaW1hbFBsYWNlLCB2YWx1ZSkge1xyXG4gIGxldCB0cmFuc2Zvcm1lZElucHV0O1xyXG4gIGlmICh2YWx1ZSkge1xyXG4gICAgaWYgKGFsbG93ZGVjaW1hbHZhbHVlKSB7XHJcbiAgICAgIGNvbnN0IHZhbFN0cmluZyA9IHZhbHVlLnRvU3RyaW5nKCk7XHJcbiAgICAgIHRyYW5zZm9ybWVkSW5wdXQgPSBwYXJzZUZsb2F0KHZhbFN0cmluZy5yZXBsYWNlKC9bXjAtOVxcLl0vZywgJycpKTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIGNvbnN0IHZhbFN0cmluZyA9IHZhbHVlLnRvU3RyaW5nKCk7XHJcbiAgICAgIHRyYW5zZm9ybWVkSW5wdXQgPSBwYXJzZUZsb2F0KHZhbFN0cmluZy5yZXBsYWNlKC9bXjAtOV0vZywgJycpKTtcclxuICAgIH1cclxuXHJcblxyXG4gICAgaWYgKG1heFZhbHVlICYmIG1heFZhbHVlICE9PSAtMSkge1xyXG4gICAgICBpZiAocGFyc2VGbG9hdCh0cmFuc2Zvcm1lZElucHV0KSA+IHBhcnNlRmxvYXQobWF4VmFsdWUpKSB7XHJcbiAgICAgICAgdHJhbnNmb3JtZWRJbnB1dCA9IDA7XHJcbiAgICAgIH1cclxuICAgIH1cclxuXHJcblxyXG4gICAgaWYgKHRyYW5zZm9ybWVkSW5wdXQgIT09IDApIHtcclxuICAgICAgY29uc3QgdHJhbnNmb3JtZWRJbnB1dFYgPSB0cmFuc2Zvcm1lZElucHV0LnRvU3RyaW5nKCk7XHJcbiAgICAgIHRyYW5zZm9ybWVkSW5wdXQgPSBwYXJzZUZsb2F0KHRyYW5zZm9ybWVkSW5wdXRWLnJlcGxhY2UoL1xcYig/OjAqKDBcXC5cXGQrKXwwKykvZywgJyQxJykpO1xyXG4gICAgfVxyXG5cclxuICAgIGlmICh0cmFuc2Zvcm1lZElucHV0ID09PSAnJylcclxuICAgICAgdHJhbnNmb3JtZWRJbnB1dCA9IDA7XHJcblxyXG4gICAgcmV0dXJuIHRyYW5zZm9ybWVkSW5wdXQ7XHJcbiAgfVxyXG4gIGVsc2Uge1xyXG4gICAgcmV0dXJuIDA7XHJcbiAgfVxyXG59XHJcbiJdfQ==