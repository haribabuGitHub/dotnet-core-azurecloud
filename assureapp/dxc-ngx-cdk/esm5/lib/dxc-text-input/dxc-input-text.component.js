/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-text-input/dxc-input-text.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Component, HostBinding, Input, Output, EventEmitter, ChangeDetectionStrategy, ViewChild } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import { ElementRef, ChangeDetectorRef } from "@angular/core";
import { FormControl, FormBuilder } from "@angular/forms";
var DxcTextInputComponent = /** @class */ (function () {
    function DxcTextInputComponent(fb, utils, ref) {
        this.fb = fb;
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
        this.formControl = null;
        this.matcher = new InvalidStateMatcher();
    }
    /**
     * @return {?}
     */
    DxcTextInputComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.renderedValue = this.value;
        this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        this.bindAutocompleteOptions();
        this.autocompleteFunction("");
        this.formControl = new FormControl({ value: this.value, disabled: this.disabled });
        // this.form = this.fb.group({
        //   formControl: new FormControl({ value: '', disabled: this.disabled })
        // });
    };
    /**
     * @private
     * @return {?}
     */
    DxcTextInputComponent.prototype.bindAutocompleteOptions = /**
     * @private
     * @return {?}
     */
    function () {
        if (this.autocompleteOptions && Array.isArray(this.autocompleteOptions)) {
            this.options = this.autocompleteOptions;
        }
    };
    /**
     * @return {?}
     */
    DxcTextInputComponent.prototype.ngAfterViewChecked = /**
     * @return {?}
     */
    function () {
        if (this._valueChangeTrack) {
            this._valueChangeTrack = false;
            this.setCursorSelection(this.singleInput);
        }
    };
    /**
     * @param {?} changes
     * @return {?}
     */
    DxcTextInputComponent.prototype.ngOnChanges = /**
     * @param {?} changes
     * @return {?}
     */
    function (changes) {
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
        if (this.formControl !== null) {
            if (this.disabled) {
                this.formControl.disable();
            }
            else {
                this.formControl.enable();
            }
        }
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
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    DxcTextInputComponent.prototype.onChanged = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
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
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    DxcTextInputComponent.prototype.onClickOption = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.onChange.emit($event);
        if (this.value === undefined || this.value === null) {
            this.renderedValue = $event;
        }
        else {
            this.singleInput.nativeElement.value = this.renderedValue;
        }
    };
    /**
     * @param {?} value
     * @return {?}
     */
    DxcTextInputComponent.prototype.autocompleteFunction = /**
     * @param {?} value
     * @return {?}
     */
    function (value) {
        var _this = this;
        if (value &&
            value !== undefined &&
            this.autocompleteOptions &&
            Array.isArray(this.autocompleteOptions)) {
            /** @type {?} */
            var inputValue_1 = value.toLowerCase();
            this.options = this.autocompleteOptions.filter((/**
             * @param {?} option
             * @return {?}
             */
            function (option) {
                return option.toLowerCase().includes(inputValue_1);
            }));
        }
        else if (this.autocompleteOptions &&
            typeof this.autocompleteOptions === "function") {
            this.loading.next(true);
            this.autocompleteOptions(value).subscribe((/**
             * @param {?} autocompleteOptionsList
             * @return {?}
             */
            function (autocompleteOptionsList) {
                _this.options = autocompleteOptionsList;
                _this.ref.markForCheck();
                _this.loading.next(false);
            }), (/**
             * @param {?} err
             * @return {?}
             */
            function (err) { return (_this.options = ["Error"]); }));
        }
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
    DxcTextInputComponent.prototype.onClickHandle = /**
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
    DxcTextInputComponent.prototype.onBlurHandle = /**
     * Executed when input lost the focus
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.onBlur.emit(this.renderedValue);
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    DxcTextInputComponent.prototype.onClickSuffixHandler = /**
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
    DxcTextInputComponent.prototype.onClickPrefixHandler = /**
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
    DxcTextInputComponent.prototype.setCursorSelection = /**
     * @private
     * @param {?} input
     * @return {?}
     */
    function (input) {
        if (!this.clicked && input && this.type !== 'number') {
            input.nativeElement.selectionStart = this.selectionStart;
            input.nativeElement.selectionEnd = this.selectionEnd;
        }
    };
    /**
     * @param {?} inputs
     * @return {?}
     */
    DxcTextInputComponent.prototype.calculateWidth = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        if (inputs.size === "fillParent") {
            return this.utils.calculateWidth(this.sizes, inputs);
        }
        return css(templateObject_1 || (templateObject_1 = tslib_1.__makeTemplateObject(["\n      width: ", ";\n    "], ["\n      width: ", ";\n    "])), this.sizes[inputs.size]);
    };
    /**
     * @param {?} inputs
     * @return {?}
     */
    DxcTextInputComponent.prototype.getDynamicStyle = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        return css(templateObject_2 || (templateObject_2 = tslib_1.__makeTemplateObject(["\n      min-height: 34px;\n      max-height: 74px;\n      ", "\n      ", "\n      display: inline-flex;\n\n      .prefixElement {\n        margin-right: 12px;\n      }\n      .suffixElement {\n        margin-left: 8px;\n        margin-right: 8px;\n      }\n\n      &.disabled {\n        cursor: not-allowed;\n      }\n      .mat-form-field {\n        line-height: unset;\n        width: 100%;\n        max-height: 74px;\n        input {\n          min-height: 22px;\n          text-overflow: ellipsis;\n        }\n        img {\n          width: 20px;\n          height: 20px;\n        }\n        &.disabled {\n          pointer-events: none;\n        }\n      }\n\n      .mat-form-field {\n        &.mat-form-field-should-float {\n          .mat-form-field-infix {\n            padding-bottom: 7px;\n          }\n          mat-label {\n            font-size: 15px;\n          }\n        }\n\n        .mat-form-field-label-wrapper {\n          display: flex;\n          .mat-form-field-label {\n            flex-direction: row-reverse;\n            justify-content: flex-end;\n            display: flex;\n          }\n        }\n        .mat-form-field-subscript-wrapper {\n          margin-top: 6px;\n        }\n\n        .mat-form-field-infix {\n          padding-top: 6px;\n        }\n      }\n\n      .mat-form-field-flex {\n        align-items: center;\n        .mat-form-field-infix {\n          border-top: unset;\n        }\n      }\n    "], ["\n      min-height: 34px;\n      max-height: 74px;\n      ", "\n      ", "\n      display: inline-flex;\n\n      .prefixElement {\n        margin-right: 12px;\n      }\n      .suffixElement {\n        margin-left: 8px;\n        margin-right: 8px;\n      }\n\n      &.disabled {\n        cursor: not-allowed;\n      }\n      .mat-form-field {\n        line-height: unset;\n        width: 100%;\n        max-height: 74px;\n        input {\n          min-height: 22px;\n          text-overflow: ellipsis;\n        }\n        img {\n          width: 20px;\n          height: 20px;\n        }\n        &.disabled {\n          pointer-events: none;\n        }\n      }\n\n      .mat-form-field {\n        &.mat-form-field-should-float {\n          .mat-form-field-infix {\n            padding-bottom: 7px;\n          }\n          mat-label {\n            font-size: 15px;\n          }\n        }\n\n        .mat-form-field-label-wrapper {\n          display: flex;\n          .mat-form-field-label {\n            flex-direction: row-reverse;\n            justify-content: flex-end;\n            display: flex;\n          }\n        }\n        .mat-form-field-subscript-wrapper {\n          margin-top: 6px;\n        }\n\n        .mat-form-field-infix {\n          padding-top: 6px;\n        }\n      }\n\n      .mat-form-field-flex {\n        align-items: center;\n        .mat-form-field-infix {\n          border-top: unset;\n        }\n      }\n    "])), this.calculateWidth(inputs), this.utils.getMargins(inputs.margin));
    };
    /**
     * @return {?}
     */
    DxcTextInputComponent.prototype.getAutoCompleteStyle = /**
     * @return {?}
     */
    function () {
        return css(templateObject_3 || (templateObject_3 = tslib_1.__makeTemplateObject(["\n      &::-webkit-scrollbar {\n        width: 3px;\n      }\n      &::-webkit-scrollbar-track {\n        background-color: var(--lightGrey, #d9d9d9);\n        border-radius: 3px;\n      }\n      &::-webkit-scrollbar-thumb {\n        background-color: var(--darkGrey, #666666);\n        border-radius: 3px;\n      }\n    "], ["\n      &::-webkit-scrollbar {\n        width: 3px;\n      }\n      &::-webkit-scrollbar-track {\n        background-color: var(--lightGrey, #d9d9d9);\n        border-radius: 3px;\n      }\n      &::-webkit-scrollbar-thumb {\n        background-color: var(--darkGrey, #666666);\n        border-radius: 3px;\n      }\n    "])));
    };
    DxcTextInputComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-input-text",
                    template: "\r\n<!-- <mat-form-field class=\"example-form-field\">\r\n  <input matInput type=\"text\"\r\n  [disabled]=\"disabled\" [formControl]=\"formControl\">\r\n</mat-form-field> -->\r\n<mat-form-field [class.invalid]=\"invalid\" [class.disabled]=\"disabled\" appearance=\"standard\"><span matPrefix\r\n    (click)=\"onClickPrefixHandler($event)\" class=\"prefixElement\" *ngIf=\"prefix && !prefixIconSrc\">\r\n    {{ prefix }}</span><img matPrefix (click)=\"onClickPrefixHandler($event)\" class=\"prefixElement\" *ngIf=\"prefixIconSrc\"\r\n    src=\"{{ prefixIconSrc }}\" />\r\n  <mat-label *ngIf=\"label\">{{ label }}</mat-label><input matInput #dxcSingleInput [value]=\"renderedValue\"\r\n    (input)=\"onChanged($event)\" (blur)=\"onBlurHandle($event)\" (click)=\"onClickHandle($event)\" [required]=\"required\"\r\n    [name]=\"name\" [type]=\"type\" [errorStateMatcher]=\"matcher\" [placeholder]=\"placeholder\" [disabled]=\"disabled\" [formControl]=\"formControl\"\r\n    [attr.aria-label]=\"label\" [attr.aria-labelledby]=\"arialabelledby\" [attr.minLength]=\"minLength\" [attr.min]=\"min\"\r\n    [matTooltip]=\"toolTip\" [matTooltipPosition]=\"toolTipPosition\" [attr.max]=\"max\" [attr.maxLength]=\"maxLength\" /><span\r\n    matSuffix (click)=\"onClickSuffixHandler($event)\" class=\"suffixElement\" *ngIf=\"suffix &&\r\n    !suffixIconSrc\">{{ suffix }}</span><img matSuffix (click)=\"onClickSuffixHandler($event)\" class=\"suffixElement\"\r\n    *ngIf=\"suffixIconSrc\" src=\"{{ suffixIconSrc }}\" />\r\n  <mat-hint *ngIf=\"assistiveText\">{{ assistiveText }}</mat-hint>\r\n</mat-form-field>\r\n<mat-autocomplete [class]=\"dxcAutocompleteMenu\" #auto=\"matAutocomplete\">\r\n  <ng-container *ngIf=\"!loading.getValue()\">\r\n    <mat-option (click)=\"onClickOption(option)\" *ngFor=\"let option of options\" [value]=\"option\">{{ option }}\r\n    </mat-option>\r\n  </ng-container>\r\n  <ng-container *ngIf=\"loading.getValue()\">\r\n    <mat-option disabled=true>Searching... </mat-option>\r\n  </ng-container>\r\n</mat-autocomplete>\r\n",
                    changeDetection: ChangeDetectionStrategy.OnPush,
                    providers: [CssUtils],
                    styles: [":host.dxc-light .mat-form-field.disabled{pointer-events:none}:host.dxc-light .mat-form-field.disabled ::ng-deep .mat-hint{color:var(--lightGrey,#d9d9d9)}:host.dxc-light .mat-form-field.disabled ::ng-deep .mat-form-field-underline{background-color:var(--lightGrey,#d9d9d9)}:host.dxc-light .mat-form-field.disabled ::ng-deep .mat-form-field-empty mat-label{color:var(--lightGrey,#d9d9d9)}:host.dxc-light .mat-form-field.disabled ::ng-deep.mat-focused .mat-form-field-empty mat-label{color:var(--lightGrey,#d9d9d9)}:host.dxc-light .mat-form-field.disabled ::ng-deep .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--lightGrey,#d9d9d9)}:host.dxc-light ::ng-deep .mat-form-field-underline{background-color:var(--black,#000)}:host.dxc-light ::ng-deep label.mat-form-field-label:not(.mat-form-field-empty){color:var(--black,#000)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-hint{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-underline{background-color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-empty mat-label{color:var(--darkGrey,#666)}:host.dxc-light ::ng-deep .mat-form-field-invalid.mat-focused .mat-form-field-empty mat-label{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--darkRed,#d0011b)}", ":host.dxc-dark .mat-hint,:host.dxc-dark mat-form-field,:host.dxc-dark mat-label{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark input{caret-color:var(--white,#fff)}:host.dxc-dark ::ng-deep .mat-form-field-underline{background-color:var(--white,#fff)}:host.dxc-dark ::ng-deep .mat-focused .mat-form-field-empty mat-label{color:var(--white,#fff)}:host.dxc-dark ::ng-deep label.mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--white,#fff)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-hint{color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-ripple,:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-underline{background-color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-empty mat-label{color:var(--white,#fff)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid.mat-focused .mat-form-field-empty mat-label{color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--lightRed,#ff6161)}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid) ::ng-deep .mat-form-field-prefix span,:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid) ::ng-deep .mat-form-field-suffix span{color:var(--yellow,#ffed00)}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid) ::ng-deep .mat-form-field-ripple{background-color:var(--white,#fff)}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid) ::ng-deep .mat-form-field-underline{background-color:var(--white,#fff)}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled{pointer-events:none}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled ::ng-deep .mat-form-field-label-wrapper label mat-label,:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled ::ng-deep .mat-hint,:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled ::ng-deep input{color:var(--darkGrey,#666)}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled ::ng-deep .mat-form-field-ripple,:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled ::ng-deep .mat-form-field-underline{background-color:var(--darkGrey,#666)}:host.dxc-dark ::ng-deep .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--lightRed,#ff6161)}"]
                }] }
    ];
    /** @nocollapse */
    DxcTextInputComponent.ctorParameters = function () { return [
        { type: FormBuilder },
        { type: CssUtils },
        { type: ChangeDetectorRef }
    ]; };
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
    return DxcTextInputComponent;
}());
export { DxcTextInputComponent };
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
    /** @type {?} */
    DxcTextInputComponent.prototype.form;
    /**
     * @type {?}
     * @private
     */
    DxcTextInputComponent.prototype.fb;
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
var templateObject_1, templateObject_2, templateObject_3;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWlucHV0LXRleHQuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXRleHQtaW5wdXQvZHhjLWlucHV0LXRleHQuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUNBLE9BQU8sRUFDTCxTQUFTLEVBRVQsV0FBVyxFQUNYLEtBQUssRUFDTCxNQUFNLEVBQ04sWUFBWSxFQUVaLHVCQUF1QixFQUN2QixTQUFTLEVBQ1YsTUFBTSxlQUFlLENBQUM7QUFFdkIsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFDcEMsT0FBTyxFQUNMLFVBQVUsRUFHVixpQkFBaUIsRUFDbEIsTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLFdBQVcsRUFBYSxXQUFXLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUVyRTtJQTBGRSwrQkFBb0IsRUFBZSxFQUFVLEtBQWUsRUFBVSxHQUFzQjtRQUF4RSxPQUFFLEdBQUYsRUFBRSxDQUFhO1FBQVUsVUFBSyxHQUFMLEtBQUssQ0FBVTtRQUFVLFFBQUcsR0FBSCxHQUFHLENBQW1CO1FBN0U1RCxZQUFPLEdBQVksSUFBSSxDQUFDO1FBQ3pCLFdBQU0sR0FBWSxLQUFLLENBQUM7UUFDeEIsZUFBVSxHQUFZLEtBQUssQ0FBQztRQU1sRCxTQUFJLEdBQUcsTUFBTSxDQUFDO1FBQ1AsVUFBSyxHQUFXLE9BQU8sQ0FBQztRQUN4QixhQUFRLEdBQVksS0FBSyxDQUFDO1FBQzFCLGFBQVEsR0FBWSxLQUFLLENBQUM7UUFDMUIsWUFBTyxHQUFZLEtBQUssQ0FBQztRQWNoQixZQUFPLEdBQUcsRUFBRSxDQUFDO1FBQ0wsb0JBQWUsR0FBRyxPQUFPLENBQUM7UUFHMUMsa0JBQWEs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QUN0Qyw4Q0FBc0M7O0lBQ3RDLHFDQUF1Qjs7SUFDdkIsc0NBQXdDOztJQUN4Qyx5Q0FBMEM7O0lBQzFDLHlDQUEwQzs7SUFDMUMsd0NBQXlDOztJQUV6QyxzQ0FBOEI7O0lBQzlCLDhDQUFzQzs7SUFDdEMscUNBQTZCOztJQUM3QixzQ0FBOEI7O0lBQzlCLDRDQUFvQzs7SUFDcEMsb0RBQXlDOztJQUN6QyxvQ0FBNEI7O0lBQzVCLDBDQUFrQzs7SUFDbEMsMENBQWtDOztJQUNsQyxvQ0FBNEI7O0lBQzVCLHVDQUE0Qjs7SUFDNUIscUNBQTZCOztJQUM3Qix3Q0FBc0M7O0lBQ3RDLGdEQUEyRDs7SUFDM0QsK0NBQWdDOztJQUVoQyw4Q0FBNEU7O0lBQzVFLDhDQUE0RTs7SUFDNUUseUNBQTZFOztJQUM3RSx1Q0FBcUU7O0lBRXJFLHdDQUFxQzs7SUFDckMsOENBQW1COzs7OztJQUNuQixrREFBbUM7O0lBQ25DLHdDQUFhOztJQUViLG9EQUFrRDs7SUFFbEQsNENBQXdFOztJQUV4RSwrQ0FBMkI7O0lBQzNCLDZDQUF5Qjs7SUFDekIsd0NBQXlCOztJQUV6QixzQ0FLRTs7SUFFRiw4Q0FnQkc7O0lBRUgsNENBQTBCOztJQUMxQix3Q0FBMkM7O0lBQzNDLHFDQUF1Qjs7Ozs7SUFFWCxtQ0FBdUI7Ozs7O0lBQUUsc0NBQXVCOzs7OztJQUFFLG9DQUE4Qjs7Ozs7QUErTzlGOzs7O0lBQUE7SUFTQSxDQUFDOzs7O0lBUEMsMENBQVk7OztJQUFaO1FBQ0UsT0FBTyxJQUFJLENBQUMsT0FBTyxDQUFDO0lBQ3RCLENBQUM7Ozs7O0lBRU0sd0NBQVU7Ozs7SUFBakIsVUFBa0IsT0FBZ0I7UUFDaEMsSUFBSSxDQUFDLE9BQU8sR0FBRyxPQUFPLENBQUM7SUFDekIsQ0FBQztJQUNILDBCQUFDO0FBQUQsQ0FBQyxBQVRELElBU0M7Ozs7OztJQVJDLHNDQUF5QiIsInNvdXJjZXNDb250ZW50IjpbIlxyXG5pbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBPbkNoYW5nZXMsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgSW5wdXQsXHJcbiAgT3V0cHV0LFxyXG4gIEV2ZW50RW1pdHRlcixcclxuICBTaW1wbGVDaGFuZ2VzLFxyXG4gIENoYW5nZURldGVjdGlvblN0cmF0ZWd5LFxyXG4gIFZpZXdDaGlsZFxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IEVycm9yU3RhdGVNYXRjaGVyIH0gZnJvbSBcIkBhbmd1bGFyL21hdGVyaWFsXCI7XHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gXCJyeGpzXCI7XHJcbmltcG9ydCB7IENzc1V0aWxzIH0gZnJvbSBcIi4uL3V0aWxzXCI7XHJcbmltcG9ydCB7XHJcbiAgRWxlbWVudFJlZixcclxuICBPbkluaXQsXHJcbiAgQWZ0ZXJWaWV3Q2hlY2tlZCxcclxuICBDaGFuZ2VEZXRlY3RvclJlZlxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IEZvcm1Db250cm9sLCBGb3JtR3JvdXAsIEZvcm1CdWlsZGVyIH0gZnJvbSBcIkBhbmd1bGFyL2Zvcm1zXCI7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtaW5wdXQtdGV4dFwiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLWlucHV0LXRleHQuY29tcG9uZW50Lmh0bWxcIixcclxuICBzdHlsZVVybHM6IFtcclxuICAgIFwiLi9keGMtbGlnaHQtaW5wdXQuc2Nzc1wiLFxyXG4gICAgXCIuL2R4Yy1kYXJrLWlucHV0LnNjc3NcIlxyXG4gIF0sXHJcbiAgY2hhbmdlRGV0ZWN0aW9uOiBDaGFuZ2VEZXRlY3Rpb25TdHJhdGVneS5PblB1c2gsXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHNdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNUZXh0SW5wdXRDb21wb25lbnRcclxuICBpbXBsZW1lbnRzIE9uSW5pdCwgT25DaGFuZ2VzLCBBZnRlclZpZXdDaGVja2VkIHtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzc1wiKSBjbGFzc05hbWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuZHhjLWxpZ2h0XCIpIGlzTGlnaHQ6IGJvb2xlYW4gPSB0cnVlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmR4Yy1kYXJrXCIpIGlzRGFyazogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmRpc2FibGVkXCIpIGlzRGlzYWJsZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuXHJcbiAgQElucHV0KCkgcHVibGljIHByZWZpeDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBzdWZmaXg6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgcHJlZml4SWNvblNyYzogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBzdWZmaXhJY29uU3JjOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgdHlwZSA9ICd0ZXh0JztcclxuICBASW5wdXQoKSBwdWJsaWMgdGhlbWU6IHN0cmluZyA9IFwibGlnaHRcIjtcclxuICBASW5wdXQoKSBwdWJsaWMgZGlzYWJsZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBASW5wdXQoKSBwdWJsaWMgcmVxdWlyZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBASW5wdXQoKSBwdWJsaWMgaW52YWxpZDogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICBASW5wdXQoKSBwdWJsaWMgbGFiZWw6IFN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgYXNzaXN0aXZlVGV4dDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBuYW1lOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIHZhbHVlOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIHBsYWNlaG9sZGVyOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIGF1dG9jb21wbGV0ZU9wdGlvbnM6IGFueTtcclxuICBASW5wdXQoKSBwdWJsaWMgbWF4OiBudW1iZXI7XHJcbiAgQElucHV0KCkgcHVibGljIG1heExlbmd0aDogbnVtYmVyO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBtaW5MZW5ndGg6IG51bWJlcjtcclxuICBASW5wdXQoKSBwdWJsaWMgbWluOiBudW1iZXI7XHJcbiAgQElucHV0KCkgcHVibGljIG1hcmdpbjogYW55O1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBzaXplOiBzdHJpbmc7XHJcbiAgQElucHV0KCd0b29sdGlwJykgcHVibGljIHRvb2xUaXAgPSAnJztcclxuICBASW5wdXQoJ3Rvb2x0aXBwb3NpdGlvbicpIHB1YmxpYyB0b29sVGlwUG9zaXRpb24gPSAnYmVsb3cnO1xyXG4gIEBJbnB1dCgpIGFyaWFsYWJlbGxlZGJ5OiBzdHJpbmc7XHJcblxyXG4gIEBPdXRwdXQoKSBwdWJsaWMgb25DbGlja1N1ZmZpeDogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgcHVibGljIG9uQ2xpY2tQcmVmaXg6IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIHB1YmxpYyBvbkNoYW5nZTogRXZlbnRFbWl0dGVyPHN0cmluZz4gPSBuZXcgRXZlbnRFbWl0dGVyPHN0cmluZz4oKTtcclxuICBAT3V0cHV0KCkgcHVibGljIG9uQmx1cjogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgbG9hZGluZyA9IG5ldyBCZWhhdmlvclN1YmplY3QoZmFsc2UpO1xyXG4gIHJlbmRlcmVkVmFsdWUgPSBcIlwiO1xyXG4gIHByaXZhdGUgX3ZhbHVlQ2hhbmdlVHJhY2s6IGJvb2xlYW47XHJcbiAgb3B0aW9ucyA9IFtdO1xyXG5cclxuICBkeGNBdXRvY29tcGxldGVNZW51ID0gdGhpcy5nZXRBdXRvQ29tcGxldGVTdHlsZSgpO1xyXG5cclxuICBAVmlld0NoaWxkKFwiZHhjU2luZ2xlSW5wdXRcIiwgeyBzdGF0aWM6IGZhbHNlIH0pIHNpbmdsZUlucHV0OiBFbGVtZW50UmVmO1xyXG5cclxuICBzZWxlY3Rpb25TdGFydDogbnVtYmVyID0gMDtcclxuICBzZWxlY3Rpb25FbmQ6IG51bWJlciA9IDA7XHJcbiAgY2xpY2tlZDogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICBzaXplcyA9IHtcclxuICAgIHNtYWxsOiBcIjQycHhcIixcclxuICAgIG1lZGl1bTogXCIyNDBweFwiLFxyXG4gICAgbGFyZ2U6IFwiNDgwcHhcIixcclxuICAgIGZpbGxQYXJlbnQ6IFwiMTAwJVwiXHJcbiAgfTtcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICBwcmVmaXg6IG51bGwsXHJcbiAgICBzdWZmaXg6IG51bGwsXHJcbiAgICBwcmVmaXhJY29uU3JjOiBudWxsLFxyXG4gICAgc3VmZml4SWNvblNyYzogbnVsbCxcclxuICAgIHRoZW1lOiBcImxpZ2h0XCIsXHJcbiAgICBkaXNhYmxlZDogZmFsc2UsXHJcbiAgICByZXF1aXJlZDogZmFsc2UsXHJcbiAgICBpbnZhbGlkOiBmYWxzZSxcclxuICAgIGxhYmVsOiBudWxsLFxyXG4gICAgYXNzaXN0aXZlVGV4dDogbnVsbCxcclxuICAgIHBsYWNlaG9sZGVyOiBudWxsLFxyXG4gICAgbmFtZTogbnVsbCxcclxuICAgIHZhbHVlOiBudWxsLFxyXG4gICAgbWFyZ2luOiBudWxsLFxyXG4gICAgc2l6ZTogXCJtZWRpdW1cIlxyXG4gIH0pO1xyXG5cclxuICBwdWJsaWMgZm9ybUNvbnRyb2wgPSBudWxsO1xyXG4gIHB1YmxpYyBtYXRjaGVyID0gbmV3IEludmFsaWRTdGF0ZU1hdGNoZXIoKTtcclxuICBwdWJsaWMgZm9ybTogRm9ybUdyb3VwO1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGZiOiBGb3JtQnVpbGRlciwgcHJpdmF0ZSB1dGlsczogQ3NzVXRpbHMsIHByaXZhdGUgcmVmOiBDaGFuZ2VEZXRlY3RvclJlZikgeyB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gdGhpcy52YWx1ZTtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgICB0aGlzLmJpbmRBdXRvY29tcGxldGVPcHRpb25zKCk7XHJcbiAgICB0aGlzLmF1dG9jb21wbGV0ZUZ1bmN0aW9uKFwiXCIpO1xyXG4gICAgdGhpcy5mb3JtQ29udHJvbCA9IG5ldyBGb3JtQ29udHJvbCh7IHZhbHVlOiB0aGlzLnZhbHVlLCBkaXNhYmxlZDogdGhpcy5kaXNhYmxlZCB9KTtcclxuICAgIC8vIHRoaXMuZm9ybSA9IHRoaXMuZmIuZ3JvdXAoe1xyXG4gICAgLy8gICBmb3JtQ29udHJvbDogbmV3IEZvcm1Db250cm9sKHsgdmFsdWU6ICcnLCBkaXNhYmxlZDogdGhpcy5kaXNhYmxlZCB9KVxyXG4gICAgLy8gfSk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGJpbmRBdXRvY29tcGxldGVPcHRpb25zKCkge1xyXG4gICAgaWYgKHRoaXMuYXV0b2NvbXBsZXRlT3B0aW9ucyAmJiBBcnJheS5pc0FycmF5KHRoaXMuYXV0b2NvbXBsZXRlT3B0aW9ucykpIHtcclxuICAgICAgdGhpcy5vcHRpb25zID0gdGhpcy5hdXRvY29tcGxldGVPcHRpb25zO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgbmdBZnRlclZpZXdDaGVja2VkKCk6IHZvaWQge1xyXG4gICAgaWYgKHRoaXMuX3ZhbHVlQ2hhbmdlVHJhY2spIHtcclxuICAgICAgdGhpcy5fdmFsdWVDaGFuZ2VUcmFjayA9IGZhbHNlO1xyXG4gICAgICB0aGlzLnNldEN1cnNvclNlbGVjdGlvbih0aGlzLnNpbmdsZUlucHV0KTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKTogdm9pZCB7XHJcbiAgICBpZiAodGhpcy50aGVtZSA9PT0gXCJkYXJrXCIpIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gZmFsc2U7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gdHJ1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IHRydWU7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgICB0aGlzLmlzRGlzYWJsZWQgPSB0aGlzLmRpc2FibGVkO1xyXG5cclxuICAgIHRoaXMucmVuZGVyZWRWYWx1ZSA9IHRoaXMudmFsdWU7XHJcbiAgICB0aGlzLmxhYmVsID0gdGhpcy5sYWJlbCB8fCBcIlwiO1xyXG4gICAgdGhpcy5tYXRjaGVyLnNldEludmFsaWQodGhpcy5pbnZhbGlkKTtcclxuICAgIGlmICh0aGlzLmZvcm1Db250cm9sICE9PSBudWxsKSB7XHJcbiAgICAgIGlmICh0aGlzLmRpc2FibGVkKSB7XHJcbiAgICAgICAgdGhpcy5mb3JtQ29udHJvbC5kaXNhYmxlKCk7XHJcbiAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgdGhpcy5mb3JtQ29udHJvbC5lbmFibGUoKTtcclxuICAgICAgfVxyXG4gICAgfVxyXG5cclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG5cclxuICAgIHRoaXMuZGVmYXVsdElucHV0cy5uZXh0KHsgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIC4uLmlucHV0cyB9KTtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgICB0aGlzLl92YWx1ZUNoYW5nZVRyYWNrID0gdHJ1ZTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkNoYW5nZWQoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMuY2xpY2tlZCA9IGZhbHNlO1xyXG4gICAgaWYgKHRoaXMudHlwZSAhPT0gJ251bWJlcicpIHtcclxuICAgICAgdGhpcy5zZWxlY3Rpb25TdGFydCA9ICRldmVudC50YXJnZXQuc2VsZWN0aW9uU3RhcnQ7XHJcbiAgICAgIHRoaXMuc2VsZWN0aW9uRW5kID0gJGV2ZW50LnRhcmdldC5zZWxlY3Rpb25FbmQ7XHJcbiAgICB9XHJcblxyXG4gICAgdGhpcy5vbkNoYW5nZS5lbWl0KCRldmVudC50YXJnZXQudmFsdWUpO1xyXG4gICAgdGhpcy5hdXRvY29tcGxldGVGdW5jdGlvbigkZXZlbnQudGFyZ2V0LnZhbHVlKTtcclxuICAgIGlmICh0aGlzLnZhbHVlID09PSB1bmRlZmluZWQgfHwgdGhpcy52YWx1ZSA9PT0gbnVsbCkge1xyXG4gICAgICB0aGlzLnJlbmRlcmVkVmFsdWUgPSAkZXZlbnQudGFyZ2V0LnZhbHVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgJGV2ZW50LnRhcmdldC52YWx1ZSA9IHRoaXMucmVuZGVyZWRWYWx1ZTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkNsaWNrT3B0aW9uKCRldmVudDogYW55KSB7XHJcbiAgICB0aGlzLm9uQ2hhbmdlLmVtaXQoJGV2ZW50KTtcclxuICAgIGlmICh0aGlzLnZhbHVlID09PSB1bmRlZmluZWQgfHwgdGhpcy52YWx1ZSA9PT0gbnVsbCkge1xyXG4gICAgICB0aGlzLnJlbmRlcmVkVmFsdWUgPSAkZXZlbnQ7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLnNpbmdsZUlucHV0Lm5hdGl2ZUVsZW1lbnQudmFsdWUgPSB0aGlzLnJlbmRlcmVkVmFsdWU7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBhdXRvY29tcGxldGVGdW5jdGlvbih2YWx1ZSkge1xyXG4gICAgaWYgKFxyXG4gICAgICB2YWx1ZSAmJlxyXG4gICAgICB2YWx1ZSAhPT0gdW5kZWZpbmVkICYmXHJcbiAgICAgIHRoaXMuYXV0b2NvbXBsZXRlT3B0aW9ucyAmJlxyXG4gICAgICBBcnJheS5pc0FycmF5KHRoaXMuYXV0b2NvbXBsZXRlT3B0aW9ucylcclxuICAgICkge1xyXG4gICAgICBjb25zdCBpbnB1dFZhbHVlID0gdmFsdWUudG9Mb3dlckNhc2UoKTtcclxuICAgICAgdGhpcy5vcHRpb25zID0gdGhpcy5hdXRvY29tcGxldGVPcHRpb25zLmZpbHRlcihvcHRpb24gPT5cclxuICAgICAgICBvcHRpb24udG9Mb3dlckNhc2UoKS5pbmNsdWRlcyhpbnB1dFZhbHVlKVxyXG4gICAgICApO1xyXG4gICAgfSBlbHNlIGlmIChcclxuICAgICAgdGhpcy5hdXRvY29tcGxldGVPcHRpb25zICYmXHJcbiAgICAgIHR5cGVvZiB0aGlzLmF1dG9jb21wbGV0ZU9wdGlvbnMgPT09IFwiZnVuY3Rpb25cIlxyXG4gICAgKSB7XHJcbiAgICAgIHRoaXMubG9hZGluZy5uZXh0KHRydWUpO1xyXG4gICAgICB0aGlzLmF1dG9jb21wbGV0ZU9wdGlvbnModmFsdWUpLnN1YnNjcmliZShcclxuICAgICAgICBhdXRvY29tcGxldGVPcHRpb25zTGlzdCA9PiB7XHJcbiAgICAgICAgICB0aGlzLm9wdGlvbnMgPSBhdXRvY29tcGxldGVPcHRpb25zTGlzdDtcclxuICAgICAgICAgIHRoaXMucmVmLm1hcmtGb3JDaGVjaygpO1xyXG4gICAgICAgICAgdGhpcy5sb2FkaW5nLm5leHQoZmFsc2UpO1xyXG4gICAgICAgIH0sXHJcbiAgICAgICAgZXJyID0+ICh0aGlzLm9wdGlvbnMgPSBbXCJFcnJvclwiXSlcclxuICAgICAgKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIC8qKlxyXG4gICAqIGludGVybmFsIGNsaWNrIGV2ZW50IGhhbmRsZXJcclxuICAgKlxyXG4gICAqIEBwYXJhbSAkZXZlbnRcclxuICAgKi9cclxuICBwdWJsaWMgb25DbGlja0hhbmRsZSgkZXZlbnQpOiB2b2lkIHtcclxuICAgIHRoaXMuY2xpY2tlZCA9IHRydWU7XHJcbiAgfVxyXG5cclxuICAvKipcclxuICAgKkV4ZWN1dGVkIHdoZW4gaW5wdXQgbG9zdCB0aGUgZm9jdXNcclxuICAgKi9cclxuICBwdWJsaWMgb25CbHVySGFuZGxlKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQmx1ci5lbWl0KHRoaXMucmVuZGVyZWRWYWx1ZSk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25DbGlja1N1ZmZpeEhhbmRsZXIoJGV2ZW50KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2xpY2tTdWZmaXguZW1pdCgkZXZlbnQpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uQ2xpY2tQcmVmaXhIYW5kbGVyKCRldmVudCk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNsaWNrUHJlZml4LmVtaXQoJGV2ZW50KTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgc2V0Q3Vyc29yU2VsZWN0aW9uKGlucHV0OiBFbGVtZW50UmVmKSB7XHJcbiAgICBpZiAoIXRoaXMuY2xpY2tlZCAmJiBpbnB1dCAmJiB0aGlzLnR5cGUgIT09ICdudW1iZXInKSB7XHJcbiAgICAgIGlucHV0Lm5hdGl2ZUVsZW1lbnQuc2VsZWN0aW9uU3RhcnQgPSB0aGlzLnNlbGVjdGlvblN0YXJ0O1xyXG4gICAgICBpbnB1dC5uYXRpdmVFbGVtZW50LnNlbGVjdGlvbkVuZCA9IHRoaXMuc2VsZWN0aW9uRW5kO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgY2FsY3VsYXRlV2lkdGgoaW5wdXRzKSB7XHJcbiAgICBpZiAoaW5wdXRzLnNpemUgPT09IFwiZmlsbFBhcmVudFwiKSB7XHJcbiAgICAgIHJldHVybiB0aGlzLnV0aWxzLmNhbGN1bGF0ZVdpZHRoKHRoaXMuc2l6ZXMsIGlucHV0cyk7XHJcbiAgICB9XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICB3aWR0aDogJHt0aGlzLnNpemVzW2lucHV0cy5zaXplXX07XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgZ2V0RHluYW1pY1N0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgbWluLWhlaWdodDogMzRweDtcclxuICAgICAgbWF4LWhlaWdodDogNzRweDtcclxuICAgICAgJHt0aGlzLmNhbGN1bGF0ZVdpZHRoKGlucHV0cyl9XHJcbiAgICAgICR7dGhpcy51dGlscy5nZXRNYXJnaW5zKGlucHV0cy5tYXJnaW4pfVxyXG4gICAgICBkaXNwbGF5OiBpbmxpbmUtZmxleDtcclxuXHJcbiAgICAgIC5wcmVmaXhFbGVtZW50IHtcclxuICAgICAgICBtYXJnaW4tcmlnaHQ6IDEycHg7XHJcbiAgICAgIH1cclxuICAgICAgLnN1ZmZpeEVsZW1lbnQge1xyXG4gICAgICAgIG1hcmdpbi1sZWZ0OiA4cHg7XHJcbiAgICAgICAgbWFyZ2luLXJpZ2h0OiA4cHg7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgICYuZGlzYWJsZWQge1xyXG4gICAgICAgIGN1cnNvcjogbm90LWFsbG93ZWQ7XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1mb3JtLWZpZWxkIHtcclxuICAgICAgICBsaW5lLWhlaWdodDogdW5zZXQ7XHJcbiAgICAgICAgd2lkdGg6IDEwMCU7XHJcbiAgICAgICAgbWF4LWhlaWdodDogNzRweDtcclxuICAgICAgICBpbnB1dCB7XHJcbiAgICAgICAgICBtaW4taGVpZ2h0OiAyMnB4O1xyXG4gICAgICAgICAgdGV4dC1vdmVyZmxvdzogZWxsaXBzaXM7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGltZyB7XHJcbiAgICAgICAgICB3aWR0aDogMjBweDtcclxuICAgICAgICAgIGhlaWdodDogMjBweDtcclxuICAgICAgICB9XHJcbiAgICAgICAgJi5kaXNhYmxlZCB7XHJcbiAgICAgICAgICBwb2ludGVyLWV2ZW50czogbm9uZTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIC5tYXQtZm9ybS1maWVsZCB7XHJcbiAgICAgICAgJi5tYXQtZm9ybS1maWVsZC1zaG91bGQtZmxvYXQge1xyXG4gICAgICAgICAgLm1hdC1mb3JtLWZpZWxkLWluZml4IHtcclxuICAgICAgICAgICAgcGFkZGluZy1ib3R0b206IDdweDtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIG1hdC1sYWJlbCB7XHJcbiAgICAgICAgICAgIGZvbnQtc2l6ZTogMTVweDtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcblxyXG4gICAgICAgIC5tYXQtZm9ybS1maWVsZC1sYWJlbC13cmFwcGVyIHtcclxuICAgICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgICAubWF0LWZvcm0tZmllbGQtbGFiZWwge1xyXG4gICAgICAgICAgICBmbGV4LWRpcmVjdGlvbjogcm93LXJldmVyc2U7XHJcbiAgICAgICAgICAgIGp1c3RpZnktY29udGVudDogZmxleC1lbmQ7XHJcbiAgICAgICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICAgIC5tYXQtZm9ybS1maWVsZC1zdWJzY3JpcHQtd3JhcHBlciB7XHJcbiAgICAgICAgICBtYXJnaW4tdG9wOiA2cHg7XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICAubWF0LWZvcm0tZmllbGQtaW5maXgge1xyXG4gICAgICAgICAgcGFkZGluZy10b3A6IDZweDtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIC5tYXQtZm9ybS1maWVsZC1mbGV4IHtcclxuICAgICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG4gICAgICAgIC5tYXQtZm9ybS1maWVsZC1pbmZpeCB7XHJcbiAgICAgICAgICBib3JkZXItdG9wOiB1bnNldDtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBnZXRBdXRvQ29tcGxldGVTdHlsZSgpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgICY6Oi13ZWJraXQtc2Nyb2xsYmFyIHtcclxuICAgICAgICB3aWR0aDogM3B4O1xyXG4gICAgICB9XHJcbiAgICAgICY6Oi13ZWJraXQtc2Nyb2xsYmFyLXRyYWNrIHtcclxuICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1saWdodEdyZXksICNkOWQ5ZDkpO1xyXG4gICAgICAgIGJvcmRlci1yYWRpdXM6IDNweDtcclxuICAgICAgfVxyXG4gICAgICAmOjotd2Via2l0LXNjcm9sbGJhci10aHVtYiB7XHJcbiAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tZGFya0dyZXksICM2NjY2NjYpO1xyXG4gICAgICAgIGJvcmRlci1yYWRpdXM6IDNweDtcclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcbn1cclxuXHJcbi8qKiBFcnJvciB3aGVuIGludmFsaWQgY29udHJvbCBpcyBkaXJ0eSwgdG91Y2hlZCwgb3Igc3VibWl0dGVkLiAqL1xyXG5jbGFzcyBJbnZhbGlkU3RhdGVNYXRjaGVyIGltcGxlbWVudHMgRXJyb3JTdGF0ZU1hdGNoZXIge1xyXG4gIHByaXZhdGUgaW52YWxpZDogYm9vbGVhbjtcclxuICBpc0Vycm9yU3RhdGUoKTogYm9vbGVhbiB7XHJcbiAgICByZXR1cm4gdGhpcy5pbnZhbGlkO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIHNldEludmFsaWQoaW52YWxpZDogYm9vbGVhbik6IHZvaWQge1xyXG4gICAgdGhpcy5pbnZhbGlkID0gaW52YWxpZDtcclxuICB9XHJcbn1cclxuIl19