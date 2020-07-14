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
import { FormControl } from "@angular/forms";
var DxcTextInputComponent = /** @class */ (function () {
    function DxcTextInputComponent(utils, ref) {
        this.utils = utils;
        this.ref = ref;
        this.isLight = true;
        this.isDark = false;
        this.isDisabled = false;
        this.theme = "light";
        this.disabled = false;
        this.required = false;
        this.invalid = false;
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
    DxcTextInputComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.renderedValue = this.value || "";
        this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        this.bindAutocompleteOptions();
        this.autocompleteFunction("");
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
        this.renderedValue = this.value || "";
        this.label = this.label || "";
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
        this.selectionStart = $event.target.selectionStart;
        this.selectionEnd = $event.target.selectionEnd;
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
        if (!this.clicked && input) {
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
                    template: "<mat-form-field\r\n  [class.invalid]=\"invalid\"\r\n  [class.disabled]=\"disabled\"\r\n  appearance=\"standard\"\r\n>\r\n  <span\r\n    matPrefix\r\n    (click)=\"onClickPrefixHandler($event)\"\r\n    class=\"prefixElement\"\r\n    *ngIf=\"prefix && !prefixIconSrc\"\r\n  >\r\n    {{ prefix }}</span\r\n  >\r\n  <img\r\n    matPrefix\r\n    (click)=\"onClickPrefixHandler($event)\"\r\n    class=\"prefixElement\"\r\n    *ngIf=\"prefixIconSrc\"\r\n    src=\"{{ prefixIconSrc }}\"\r\n  />\r\n  <mat-label *ngIf=\"label\">{{ label }}</mat-label>\r\n  <input\r\n    matInput\r\n    #dxcSingleInput\r\n    [value]=\"renderedValue\"\r\n    (input)=\"onChanged($event)\"\r\n    (blur)=\"onBlurHandle($event)\"\r\n    (click)=\"onClickHandle($event)\"\r\n    [required]=\"required\"\r\n    [name]=\"name\"\r\n    [type]=\"'text'\"\r\n    [errorStateMatcher]=\"matcher\"\r\n    [placeholder]=\"placeholder\"\r\n    [matAutocomplete]=\"auto\"\r\n    [formControl]=\"formControl\"\r\n    [attr.aria-label]=\"label\"\r\n  />\r\n  <span\r\n    matSuffix\r\n    (click)=\"onClickSuffixHandler($event)\"\r\n    class=\"suffixElement\"\r\n    *ngIf=\"suffix && !suffixIconSrc\"\r\n    >{{ suffix }}</span\r\n  >\r\n  <img\r\n    matSuffix\r\n    (click)=\"onClickSuffixHandler($event)\"\r\n    class=\"suffixElement\"\r\n    *ngIf=\"suffixIconSrc\"\r\n    src=\"{{ suffixIconSrc }}\"\r\n  />\r\n  <mat-hint *ngIf=\"assistiveText\">{{ assistiveText }}</mat-hint>\r\n</mat-form-field>\r\n\r\n<mat-autocomplete [class]=\"dxcAutocompleteMenu\" #auto=\"matAutocomplete\">\r\n  <ng-container *ngIf=\"!loading.getValue()\">\r\n    <mat-option\r\n      (click)=\"onClickOption(option)\"\r\n      *ngFor=\"let option of options\"\r\n      [value]=\"option\"\r\n      >{{ option }}\r\n    </mat-option>\r\n  </ng-container>\r\n  <ng-container *ngIf=\"loading.getValue()\">\r\n    <mat-option disabled=true>Searching... </mat-option>\r\n  </ng-container>\r\n</mat-autocomplete>\r\n",
                    changeDetection: ChangeDetectionStrategy.OnPush,
                    providers: [CssUtils],
                    styles: [":host.dxc-light .mat-form-field.disabled{pointer-events:none}:host.dxc-light .mat-form-field.disabled ::ng-deep .mat-hint{color:var(--lightGrey,#d9d9d9)}:host.dxc-light .mat-form-field.disabled ::ng-deep .mat-form-field-underline{background-color:var(--lightGrey,#d9d9d9)}:host.dxc-light .mat-form-field.disabled ::ng-deep .mat-form-field-empty mat-label{color:var(--lightGrey,#d9d9d9)}:host.dxc-light .mat-form-field.disabled ::ng-deep.mat-focused .mat-form-field-empty mat-label{color:var(--lightGrey,#d9d9d9)}:host.dxc-light .mat-form-field.disabled ::ng-deep .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--lightGrey,#d9d9d9)}:host.dxc-light ::ng-deep .mat-form-field-underline{background-color:var(--black,#000)}:host.dxc-light ::ng-deep label.mat-form-field-label:not(.mat-form-field-empty){color:var(--black,#000)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-hint{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-underline{background-color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-empty mat-label{color:var(--darkGrey,#666)}:host.dxc-light ::ng-deep .mat-form-field-invalid.mat-focused .mat-form-field-empty mat-label{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--darkRed,#d0011b)}", ":host.dxc-dark .mat-hint,:host.dxc-dark mat-form-field,:host.dxc-dark mat-label{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark input{caret-color:var(--white,#fff)}:host.dxc-dark ::ng-deep .mat-form-field-underline{background-color:var(--white,#fff)}:host.dxc-dark ::ng-deep .mat-focused .mat-form-field-empty mat-label{color:var(--white,#fff)}:host.dxc-dark ::ng-deep label.mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--white,#fff)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-hint{color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-ripple,:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-underline{background-color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-empty mat-label{color:var(--white,#fff)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid.mat-focused .mat-form-field-empty mat-label{color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--lightRed,#ff6161)}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid) ::ng-deep .mat-form-field-prefix span,:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid) ::ng-deep .mat-form-field-suffix span{color:var(--yellow,#ffed00)}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid) ::ng-deep .mat-form-field-ripple{background-color:var(--white,#fff)}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid) ::ng-deep .mat-form-field-underline{background-color:var(--white,#fff)}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled{pointer-events:none}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled ::ng-deep .mat-form-field-label-wrapper label mat-label,:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled ::ng-deep .mat-hint,:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled ::ng-deep input{color:var(--darkGrey,#666)}:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled ::ng-deep .mat-form-field-ripple,:host.dxc-dark .mat-form-field:not(.mat-form-field-invalid).disabled ::ng-deep .mat-form-field-underline{background-color:var(--darkGrey,#666)}:host.dxc-dark ::ng-deep .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--lightRed,#ff6161)}"]
                }] }
    ];
    /** @nocollapse */
    DxcTextInputComponent.ctorParameters = function () { return [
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
        margin: [{ type: Input }],
        size: [{ type: Input }],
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
    DxcTextInputComponent.prototype.margin;
    /** @type {?} */
    DxcTextInputComponent.prototype.size;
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWlucHV0LXRleHQuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vQGRpYWFzL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy10ZXh0LWlucHV0L2R4Yy1pbnB1dC10ZXh0LmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUVULFdBQVcsRUFDWCxLQUFLLEVBQ0wsTUFBTSxFQUNOLFlBQVksRUFFWix1QkFBdUIsRUFDdkIsU0FBUyxFQUNWLE1BQU0sZUFBZSxDQUFDO0FBRXZCLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUN2QyxPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sVUFBVSxDQUFDO0FBQ3BDLE9BQU8sRUFDTCxVQUFVLEVBR1YsaUJBQWlCLEVBQ2xCLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxXQUFXLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUU3QztJQW1GRSwrQkFBb0IsS0FBZSxFQUFVLEdBQXNCO1FBQS9DLFVBQUssR0FBTCxLQUFLLENBQVU7UUFBVSxRQUFHLEdBQUgsR0FBRyxDQUFtQjtRQXRFbkMsWUFBTyxHQUFZLElBQUksQ0FBQztRQUN6QixXQUFNLEdBQVksS0FBSyxDQUFDO1FBQ3hCLGVBQVUsR0FBWSxLQUFLLENBQUM7UUFPM0MsVUFBSyxHQUFXLE9BQU8sQ0FBQztRQUN4QixhQUFRLEdBQVksS0FBSyxDQUFDO1FBQzFCLGFBQVEsR0FBWSxLQUFLLENBQUM7UUFDMUIsWUFBTyxHQUFZLEtBQUssQ0FBQztRQVl4QixrQkFBYSxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBQzNELGtCQUFhLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7UUFDM0QsYUFBUSxHQUF5QixJQUFJLFlBQVksRUFBVSxDQUFDO1FBQzVELFdBQU0sR0FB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QUN6QixDQUFDO0lBQ0gsMEJBQUM7QUFBRCxDQUFDLEFBVEQsSUFTQzs7Ozs7O0lBUkMsc0NBQXlCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgT25DaGFuZ2VzLFxyXG4gIEhvc3RCaW5kaW5nLFxyXG4gIElucHV0LFxyXG4gIE91dHB1dCxcclxuICBFdmVudEVtaXR0ZXIsXHJcbiAgU2ltcGxlQ2hhbmdlcyxcclxuICBDaGFuZ2VEZXRlY3Rpb25TdHJhdGVneSxcclxuICBWaWV3Q2hpbGRcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBFcnJvclN0YXRlTWF0Y2hlciB9IGZyb20gXCJAYW5ndWxhci9tYXRlcmlhbFwiO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tIFwicnhqc1wiO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gXCIuLi91dGlsc1wiO1xyXG5pbXBvcnQge1xyXG4gIEVsZW1lbnRSZWYsXHJcbiAgT25Jbml0LFxyXG4gIEFmdGVyVmlld0NoZWNrZWQsXHJcbiAgQ2hhbmdlRGV0ZWN0b3JSZWZcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBGb3JtQ29udHJvbCB9IGZyb20gXCJAYW5ndWxhci9mb3Jtc1wiO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLWlucHV0LXRleHRcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy1pbnB1dC10ZXh0LmNvbXBvbmVudC5odG1sXCIsXHJcbiAgc3R5bGVVcmxzOiBbXHJcbiAgICBcIi4vZHhjLWxpZ2h0LWlucHV0LnNjc3NcIixcclxuICAgIFwiLi9keGMtZGFyay1pbnB1dC5zY3NzXCJcclxuICBdLFxyXG4gIGNoYW5nZURldGVjdGlvbjogQ2hhbmdlRGV0ZWN0aW9uU3RyYXRlZ3kuT25QdXNoLFxyXG4gIHByb3ZpZGVyczogW0Nzc1V0aWxzXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjVGV4dElucHV0Q29tcG9uZW50XHJcbiAgaW1wbGVtZW50cyBPbkluaXQsIE9uQ2hhbmdlcywgQWZ0ZXJWaWV3Q2hlY2tlZCB7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgY2xhc3NOYW1lO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmR4Yy1saWdodFwiKSBpc0xpZ2h0OiBib29sZWFuID0gdHJ1ZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5keGMtZGFya1wiKSBpc0Rhcms6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5kaXNhYmxlZFwiKSBpc0Rpc2FibGVkOiBib29sZWFuID0gZmFsc2U7XHJcblxyXG4gIEBJbnB1dCgpIHB1YmxpYyBwcmVmaXg6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgc3VmZml4OiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIHByZWZpeEljb25TcmM6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgc3VmZml4SWNvblNyYzogc3RyaW5nO1xyXG5cclxuICBASW5wdXQoKSBwdWJsaWMgdGhlbWU6IHN0cmluZyA9IFwibGlnaHRcIjtcclxuICBASW5wdXQoKSBwdWJsaWMgZGlzYWJsZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBASW5wdXQoKSBwdWJsaWMgcmVxdWlyZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBASW5wdXQoKSBwdWJsaWMgaW52YWxpZDogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICBASW5wdXQoKSBwdWJsaWMgbGFiZWw6IFN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgYXNzaXN0aXZlVGV4dDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBuYW1lOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIHZhbHVlOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIHBsYWNlaG9sZGVyOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIGF1dG9jb21wbGV0ZU9wdGlvbnM6IGFueTtcclxuXHJcbiAgQElucHV0KCkgcHVibGljIG1hcmdpbjogYW55O1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBzaXplOiBzdHJpbmc7XHJcblxyXG4gIEBPdXRwdXQoKSBwdWJsaWMgb25DbGlja1N1ZmZpeDogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgcHVibGljIG9uQ2xpY2tQcmVmaXg6IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIHB1YmxpYyBvbkNoYW5nZTogRXZlbnRFbWl0dGVyPHN0cmluZz4gPSBuZXcgRXZlbnRFbWl0dGVyPHN0cmluZz4oKTtcclxuICBAT3V0cHV0KCkgcHVibGljIG9uQmx1cjogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgbG9hZGluZyA9IG5ldyBCZWhhdmlvclN1YmplY3QoZmFsc2UpO1xyXG4gIHJlbmRlcmVkVmFsdWUgPSBcIlwiO1xyXG4gIHByaXZhdGUgX3ZhbHVlQ2hhbmdlVHJhY2s6IGJvb2xlYW47XHJcbiAgb3B0aW9ucyA9IFtdO1xyXG5cclxuICBkeGNBdXRvY29tcGxldGVNZW51ID0gdGhpcy5nZXRBdXRvQ29tcGxldGVTdHlsZSgpO1xyXG5cclxuICBAVmlld0NoaWxkKFwiZHhjU2luZ2xlSW5wdXRcIiwgeyBzdGF0aWM6IGZhbHNlIH0pIHNpbmdsZUlucHV0OiBFbGVtZW50UmVmO1xyXG5cclxuICBzZWxlY3Rpb25TdGFydDogbnVtYmVyID0gMDtcclxuICBzZWxlY3Rpb25FbmQ6IG51bWJlciA9IDA7XHJcbiAgY2xpY2tlZDogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICBzaXplcyA9IHtcclxuICAgIHNtYWxsOiBcIjQycHhcIixcclxuICAgIG1lZGl1bTogXCIyNDBweFwiLFxyXG4gICAgbGFyZ2U6IFwiNDgwcHhcIixcclxuICAgIGZpbGxQYXJlbnQ6IFwiMTAwJVwiXHJcbiAgfTtcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICBwcmVmaXg6IG51bGwsXHJcbiAgICBzdWZmaXg6IG51bGwsXHJcbiAgICBwcmVmaXhJY29uU3JjOiBudWxsLFxyXG4gICAgc3VmZml4SWNvblNyYzogbnVsbCxcclxuICAgIHRoZW1lOiBcImxpZ2h0XCIsXHJcbiAgICBkaXNhYmxlZDogZmFsc2UsXHJcbiAgICByZXF1aXJlZDogZmFsc2UsXHJcbiAgICBpbnZhbGlkOiBmYWxzZSxcclxuICAgIGxhYmVsOiBudWxsLFxyXG4gICAgYXNzaXN0aXZlVGV4dDogbnVsbCxcclxuICAgIHBsYWNlaG9sZGVyOiBudWxsLFxyXG4gICAgbmFtZTogbnVsbCxcclxuICAgIHZhbHVlOiBudWxsLFxyXG4gICAgbWFyZ2luOiBudWxsLFxyXG4gICAgc2l6ZTogXCJtZWRpdW1cIlxyXG4gIH0pO1xyXG5cclxuICBwdWJsaWMgZm9ybUNvbnRyb2wgPSBuZXcgRm9ybUNvbnRyb2woKTtcclxuICBwdWJsaWMgbWF0Y2hlciA9IG5ldyBJbnZhbGlkU3RhdGVNYXRjaGVyKCk7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzLCBwcml2YXRlIHJlZjogQ2hhbmdlRGV0ZWN0b3JSZWYpIHt9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gdGhpcy52YWx1ZSB8fCBcIlwiO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICAgIHRoaXMuYmluZEF1dG9jb21wbGV0ZU9wdGlvbnMoKTtcclxuICAgIHRoaXMuYXV0b2NvbXBsZXRlRnVuY3Rpb24oXCJcIik7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGJpbmRBdXRvY29tcGxldGVPcHRpb25zKCkge1xyXG4gICAgaWYgKHRoaXMuYXV0b2NvbXBsZXRlT3B0aW9ucyAmJiBBcnJheS5pc0FycmF5KHRoaXMuYXV0b2NvbXBsZXRlT3B0aW9ucykpIHtcclxuICAgICAgdGhpcy5vcHRpb25zID0gdGhpcy5hdXRvY29tcGxldGVPcHRpb25zO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgbmdBZnRlclZpZXdDaGVja2VkKCk6IHZvaWQge1xyXG4gICAgaWYgKHRoaXMuX3ZhbHVlQ2hhbmdlVHJhY2spIHtcclxuICAgICAgdGhpcy5fdmFsdWVDaGFuZ2VUcmFjayA9IGZhbHNlO1xyXG4gICAgICB0aGlzLnNldEN1cnNvclNlbGVjdGlvbih0aGlzLnNpbmdsZUlucHV0KTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKTogdm9pZCB7XHJcbiAgICBpZiAodGhpcy50aGVtZSA9PT0gXCJkYXJrXCIpIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gZmFsc2U7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gdHJ1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IHRydWU7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgICB0aGlzLmlzRGlzYWJsZWQgPSB0aGlzLmRpc2FibGVkO1xyXG5cclxuICAgIHRoaXMucmVuZGVyZWRWYWx1ZSA9IHRoaXMudmFsdWUgfHwgXCJcIjtcclxuICAgIHRoaXMubGFiZWwgPSB0aGlzLmxhYmVsIHx8IFwiXCI7XHJcbiAgICB0aGlzLm1hdGNoZXIuc2V0SW52YWxpZCh0aGlzLmludmFsaWQpO1xyXG5cclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG5cclxuICAgIHRoaXMuZGVmYXVsdElucHV0cy5uZXh0KHsgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIC4uLmlucHV0cyB9KTtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgICB0aGlzLl92YWx1ZUNoYW5nZVRyYWNrID0gdHJ1ZTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkNoYW5nZWQoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMuY2xpY2tlZCA9IGZhbHNlO1xyXG4gICAgdGhpcy5zZWxlY3Rpb25TdGFydCA9ICRldmVudC50YXJnZXQuc2VsZWN0aW9uU3RhcnQ7XHJcbiAgICB0aGlzLnNlbGVjdGlvbkVuZCA9ICRldmVudC50YXJnZXQuc2VsZWN0aW9uRW5kO1xyXG4gICAgdGhpcy5vbkNoYW5nZS5lbWl0KCRldmVudC50YXJnZXQudmFsdWUpO1xyXG4gICAgdGhpcy5hdXRvY29tcGxldGVGdW5jdGlvbigkZXZlbnQudGFyZ2V0LnZhbHVlKTtcclxuICAgIGlmICh0aGlzLnZhbHVlID09PSB1bmRlZmluZWQgfHwgdGhpcy52YWx1ZSA9PT0gbnVsbCkge1xyXG4gICAgICB0aGlzLnJlbmRlcmVkVmFsdWUgPSAkZXZlbnQudGFyZ2V0LnZhbHVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgJGV2ZW50LnRhcmdldC52YWx1ZSA9IHRoaXMucmVuZGVyZWRWYWx1ZTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkNsaWNrT3B0aW9uKCRldmVudDogYW55KSB7XHJcbiAgICB0aGlzLm9uQ2hhbmdlLmVtaXQoJGV2ZW50KTtcclxuICAgIGlmICh0aGlzLnZhbHVlID09PSB1bmRlZmluZWQgfHwgdGhpcy52YWx1ZSA9PT0gbnVsbCkge1xyXG4gICAgICB0aGlzLnJlbmRlcmVkVmFsdWUgPSAkZXZlbnQ7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLnNpbmdsZUlucHV0Lm5hdGl2ZUVsZW1lbnQudmFsdWUgPSB0aGlzLnJlbmRlcmVkVmFsdWU7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBhdXRvY29tcGxldGVGdW5jdGlvbih2YWx1ZSkge1xyXG4gICAgaWYgKFxyXG4gICAgICB2YWx1ZSAmJlxyXG4gICAgICB2YWx1ZSAhPT0gdW5kZWZpbmVkICYmXHJcbiAgICAgIHRoaXMuYXV0b2NvbXBsZXRlT3B0aW9ucyAmJlxyXG4gICAgICBBcnJheS5pc0FycmF5KHRoaXMuYXV0b2NvbXBsZXRlT3B0aW9ucylcclxuICAgICkge1xyXG4gICAgICBjb25zdCBpbnB1dFZhbHVlID0gdmFsdWUudG9Mb3dlckNhc2UoKTtcclxuICAgICAgdGhpcy5vcHRpb25zID0gdGhpcy5hdXRvY29tcGxldGVPcHRpb25zLmZpbHRlcihvcHRpb24gPT5cclxuICAgICAgICBvcHRpb24udG9Mb3dlckNhc2UoKS5pbmNsdWRlcyhpbnB1dFZhbHVlKVxyXG4gICAgICApO1xyXG4gICAgfSBlbHNlIGlmIChcclxuICAgICAgdGhpcy5hdXRvY29tcGxldGVPcHRpb25zICYmXHJcbiAgICAgIHR5cGVvZiB0aGlzLmF1dG9jb21wbGV0ZU9wdGlvbnMgPT09IFwiZnVuY3Rpb25cIlxyXG4gICAgKSB7XHJcbiAgICAgIHRoaXMubG9hZGluZy5uZXh0KHRydWUpO1xyXG4gICAgICB0aGlzLmF1dG9jb21wbGV0ZU9wdGlvbnModmFsdWUpLnN1YnNjcmliZShcclxuICAgICAgICBhdXRvY29tcGxldGVPcHRpb25zTGlzdCA9PiB7XHJcbiAgICAgICAgICB0aGlzLm9wdGlvbnMgPSBhdXRvY29tcGxldGVPcHRpb25zTGlzdDtcclxuICAgICAgICAgIHRoaXMucmVmLm1hcmtGb3JDaGVjaygpO1xyXG4gICAgICAgICAgdGhpcy5sb2FkaW5nLm5leHQoZmFsc2UpO1xyXG4gICAgICAgIH0sXHJcbiAgICAgICAgZXJyID0+ICh0aGlzLm9wdGlvbnMgPSBbXCJFcnJvclwiXSlcclxuICAgICAgKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIC8qKlxyXG4gICAqIGludGVybmFsIGNsaWNrIGV2ZW50IGhhbmRsZXJcclxuICAgKlxyXG4gICAqIEBwYXJhbSAkZXZlbnRcclxuICAgKi9cclxuICBwdWJsaWMgb25DbGlja0hhbmRsZSgkZXZlbnQpOiB2b2lkIHtcclxuICAgIHRoaXMuY2xpY2tlZCA9IHRydWU7XHJcbiAgfVxyXG5cclxuICAvKipcclxuICAgKkV4ZWN1dGVkIHdoZW4gaW5wdXQgbG9zdCB0aGUgZm9jdXNcclxuICAgKi9cclxuICBwdWJsaWMgb25CbHVySGFuZGxlKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQmx1ci5lbWl0KHRoaXMucmVuZGVyZWRWYWx1ZSk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25DbGlja1N1ZmZpeEhhbmRsZXIoJGV2ZW50KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2xpY2tTdWZmaXguZW1pdCgkZXZlbnQpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uQ2xpY2tQcmVmaXhIYW5kbGVyKCRldmVudCk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNsaWNrUHJlZml4LmVtaXQoJGV2ZW50KTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgc2V0Q3Vyc29yU2VsZWN0aW9uKGlucHV0OiBFbGVtZW50UmVmKSB7XHJcbiAgICBpZiAoIXRoaXMuY2xpY2tlZCAmJiBpbnB1dCkge1xyXG4gICAgICBpbnB1dC5uYXRpdmVFbGVtZW50LnNlbGVjdGlvblN0YXJ0ID0gdGhpcy5zZWxlY3Rpb25TdGFydDtcclxuICAgICAgaW5wdXQubmF0aXZlRWxlbWVudC5zZWxlY3Rpb25FbmQgPSB0aGlzLnNlbGVjdGlvbkVuZDtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGNhbGN1bGF0ZVdpZHRoKGlucHV0cykge1xyXG4gICAgaWYgKGlucHV0cy5zaXplID09PSBcImZpbGxQYXJlbnRcIikge1xyXG4gICAgICByZXR1cm4gdGhpcy51dGlscy5jYWxjdWxhdGVXaWR0aCh0aGlzLnNpemVzLCBpbnB1dHMpO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgd2lkdGg6ICR7dGhpcy5zaXplc1tpbnB1dHMuc2l6ZV19O1xyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIGdldER5bmFtaWNTdHlsZShpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIG1pbi1oZWlnaHQ6IDM0cHg7XHJcbiAgICAgIG1heC1oZWlnaHQ6IDc0cHg7XHJcbiAgICAgICR7dGhpcy5jYWxjdWxhdGVXaWR0aChpbnB1dHMpfVxyXG4gICAgICAke3RoaXMudXRpbHMuZ2V0TWFyZ2lucyhpbnB1dHMubWFyZ2luKX1cclxuICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcblxyXG4gICAgICAucHJlZml4RWxlbWVudCB7XHJcbiAgICAgICAgbWFyZ2luLXJpZ2h0OiAxMnB4O1xyXG4gICAgICB9XHJcbiAgICAgIC5zdWZmaXhFbGVtZW50IHtcclxuICAgICAgICBtYXJnaW4tbGVmdDogOHB4O1xyXG4gICAgICAgIG1hcmdpbi1yaWdodDogOHB4O1xyXG4gICAgICB9XHJcblxyXG4gICAgICAmLmRpc2FibGVkIHtcclxuICAgICAgICBjdXJzb3I6IG5vdC1hbGxvd2VkO1xyXG4gICAgICB9XHJcbiAgICAgIC5tYXQtZm9ybS1maWVsZCB7XHJcbiAgICAgICAgbGluZS1oZWlnaHQ6IHVuc2V0O1xyXG4gICAgICAgIHdpZHRoOiAxMDAlO1xyXG4gICAgICAgIG1heC1oZWlnaHQ6IDc0cHg7XHJcbiAgICAgICAgaW5wdXQge1xyXG4gICAgICAgICAgbWluLWhlaWdodDogMjJweDtcclxuICAgICAgICAgIHRleHQtb3ZlcmZsb3c6IGVsbGlwc2lzO1xyXG4gICAgICAgIH1cclxuICAgICAgICBpbWcge1xyXG4gICAgICAgICAgd2lkdGg6IDIwcHg7XHJcbiAgICAgICAgICBoZWlnaHQ6IDIwcHg7XHJcbiAgICAgICAgfVxyXG4gICAgICAgICYuZGlzYWJsZWQge1xyXG4gICAgICAgICAgcG9pbnRlci1ldmVudHM6IG5vbmU7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcblxyXG4gICAgICAubWF0LWZvcm0tZmllbGQge1xyXG4gICAgICAgICYubWF0LWZvcm0tZmllbGQtc2hvdWxkLWZsb2F0IHtcclxuICAgICAgICAgIC5tYXQtZm9ybS1maWVsZC1pbmZpeCB7XHJcbiAgICAgICAgICAgIHBhZGRpbmctYm90dG9tOiA3cHg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBtYXQtbGFiZWwge1xyXG4gICAgICAgICAgICBmb250LXNpemU6IDE1cHg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICAubWF0LWZvcm0tZmllbGQtbGFiZWwtd3JhcHBlciB7XHJcbiAgICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgICAgLm1hdC1mb3JtLWZpZWxkLWxhYmVsIHtcclxuICAgICAgICAgICAgZmxleC1kaXJlY3Rpb246IHJvdy1yZXZlcnNlO1xyXG4gICAgICAgICAgICBqdXN0aWZ5LWNvbnRlbnQ6IGZsZXgtZW5kO1xyXG4gICAgICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgICAubWF0LWZvcm0tZmllbGQtc3Vic2NyaXB0LXdyYXBwZXIge1xyXG4gICAgICAgICAgbWFyZ2luLXRvcDogNnB4O1xyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgLm1hdC1mb3JtLWZpZWxkLWluZml4IHtcclxuICAgICAgICAgIHBhZGRpbmctdG9wOiA2cHg7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcblxyXG4gICAgICAubWF0LWZvcm0tZmllbGQtZmxleCB7XHJcbiAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgICAubWF0LWZvcm0tZmllbGQtaW5maXgge1xyXG4gICAgICAgICAgYm9yZGVyLXRvcDogdW5zZXQ7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgZ2V0QXV0b0NvbXBsZXRlU3R5bGUoKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICAmOjotd2Via2l0LXNjcm9sbGJhciB7XHJcbiAgICAgICAgd2lkdGg6IDNweDtcclxuICAgICAgfVxyXG4gICAgICAmOjotd2Via2l0LXNjcm9sbGJhci10cmFjayB7XHJcbiAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tbGlnaHRHcmV5LCAjZDlkOWQ5KTtcclxuICAgICAgICBib3JkZXItcmFkaXVzOiAzcHg7XHJcbiAgICAgIH1cclxuICAgICAgJjo6LXdlYmtpdC1zY3JvbGxiYXItdGh1bWIge1xyXG4gICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLWRhcmtHcmV5LCAjNjY2NjY2KTtcclxuICAgICAgICBib3JkZXItcmFkaXVzOiAzcHg7XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG59XHJcblxyXG4vKiogRXJyb3Igd2hlbiBpbnZhbGlkIGNvbnRyb2wgaXMgZGlydHksIHRvdWNoZWQsIG9yIHN1Ym1pdHRlZC4gKi9cclxuY2xhc3MgSW52YWxpZFN0YXRlTWF0Y2hlciBpbXBsZW1lbnRzIEVycm9yU3RhdGVNYXRjaGVyIHtcclxuICBwcml2YXRlIGludmFsaWQ6IGJvb2xlYW47XHJcbiAgaXNFcnJvclN0YXRlKCk6IGJvb2xlYW4ge1xyXG4gICAgcmV0dXJuIHRoaXMuaW52YWxpZDtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBzZXRJbnZhbGlkKGludmFsaWQ6IGJvb2xlYW4pOiB2b2lkIHtcclxuICAgIHRoaXMuaW52YWxpZCA9IGludmFsaWQ7XHJcbiAgfVxyXG59XHJcbiJdfQ==