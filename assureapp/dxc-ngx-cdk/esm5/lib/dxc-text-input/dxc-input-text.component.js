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
        this.type = 'text';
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
                    template: "<mat-form-field\r\n  [class.invalid]=\"invalid\"\r\n  [class.disabled]=\"disabled\"\r\n  appearance=\"standard\"\r\n>\r\n  <span\r\n    matPrefix\r\n    (click)=\"onClickPrefixHandler($event)\"\r\n    class=\"prefixElement\"\r\n    *ngIf=\"prefix && !prefixIconSrc\"\r\n  >\r\n    {{ prefix }}</span\r\n  >\r\n  <img\r\n    matPrefix\r\n    (click)=\"onClickPrefixHandler($event)\"\r\n    class=\"prefixElement\"\r\n    *ngIf=\"prefixIconSrc\"\r\n    src=\"{{ prefixIconSrc }}\"\r\n  />\r\n  <mat-label *ngIf=\"label\">{{ label }}</mat-label>\r\n  <input\r\n    matInput\r\n    #dxcSingleInput\r\n    [value]=\"renderedValue\"\r\n    (input)=\"onChanged($event)\"\r\n    (blur)=\"onBlurHandle($event)\"\r\n    (click)=\"onClickHandle($event)\"\r\n    [required]=\"required\"\r\n    [name]=\"name\"\r\n    [type]=\"type\"\r\n    [errorStateMatcher]=\"matcher\"\r\n    [placeholder]=\"placeholder\"\r\n    [formControl]=\"formControl\"\r\n    [attr.aria-label]=\"label\"\r\n\r\n  />\r\n  <span\r\n    matSuffix\r\n    (click)=\"onClickSuffixHandler($event)\"\r\n    class=\"suffixElement\"\r\n    *ngIf=\"suffix && !suffixIconSrc\"\r\n    >{{ suffix }}</span\r\n  >\r\n  <img\r\n    matSuffix\r\n    (click)=\"onClickSuffixHandler($event)\"\r\n    class=\"suffixElement\"\r\n    *ngIf=\"suffixIconSrc\"\r\n    src=\"{{ suffixIconSrc }}\"\r\n  />\r\n  <mat-hint *ngIf=\"assistiveText\">{{ assistiveText }}</mat-hint>\r\n</mat-form-field>\r\n\r\n<mat-autocomplete [class]=\"dxcAutocompleteMenu\" #auto=\"matAutocomplete\">\r\n  <ng-container *ngIf=\"!loading.getValue()\">\r\n    <mat-option\r\n      (click)=\"onClickOption(option)\"\r\n      *ngFor=\"let option of options\"\r\n      [value]=\"option\"\r\n      >{{ option }}\r\n    </mat-option>\r\n  </ng-container>\r\n  <ng-container *ngIf=\"loading.getValue()\">\r\n    <mat-option disabled=true>Searching... </mat-option>\r\n  </ng-container>\r\n</mat-autocomplete>\r\n",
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
        margin: [{ type: Input }],
        size: [{ type: Input }],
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
    DxcTextInputComponent.prototype.margin;
    /** @type {?} */
    DxcTextInputComponent.prototype.size;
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWlucHV0LXRleHQuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXRleHQtaW5wdXQvZHhjLWlucHV0LXRleHQuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBRVQsV0FBVyxFQUNYLEtBQUssRUFDTCxNQUFNLEVBQ04sWUFBWSxFQUVaLHVCQUF1QixFQUN2QixTQUFTLEVBQ1YsTUFBTSxlQUFlLENBQUM7QUFFdkIsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFDcEMsT0FBTyxFQUNMLFVBQVUsRUFHVixpQkFBaUIsRUFDbEIsTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLFdBQVcsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBRTdDO0lBb0ZFLCtCQUFvQixLQUFlLEVBQVUsR0FBc0I7UUFBL0MsVUFBSyxHQUFMLEtBQUssQ0FBVTtRQUFVLFFBQUcsR0FBSCxHQUFHLENBQW1CO1FBdkVuQyxZQUFPLEdBQVksSUFBSSxDQUFDO1FBQ3pCLFdBQU0sR0FBWSxLQUFLLENBQUM7UUFDeEIsZUFBVSxHQUFZLEtBQUssQ0FBQztRQU1sRCxTQUFJLEdBQUcsTUFBTSxDQUFDO1FBQ1AsVUFBSyxHQUFXLE9BQU8sQ0FBQztRQUN4QixhQUFRLEdBQVksS0FBSyxDQUFDO1FBQzFCLGFBQVEsR0FBWSxLQUFLLENBQUM7UUFDMUIsWUFBTyxHQUFZLEtBQUssQ0FBQztRQWF4QixrQkFBYSxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBQzNELGtCQUFhLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7UUFDM0QsYUFBUSxHQUF5QixJQUFJLFlBQVksRUFBVSxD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QVNBLENBQUM7Ozs7SUFQQywwQ0FBWTs7O0lBQVo7UUFDRSxPQUFPLElBQUksQ0FBQyxPQUFPLENBQUM7SUFDdEIsQ0FBQzs7Ozs7SUFFTSx3Q0FBVTs7OztJQUFqQixVQUFrQixPQUFnQjtRQUNoQyxJQUFJLENBQUMsT0FBTyxHQUFHLE9BQU8sQ0FBQztJQUN6QixDQUFDO0lBQ0gsMEJBQUM7QUFBRCxDQUFDLEFBVEQsSUFTQzs7Ozs7O0lBUkMsc0NBQXlCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgT25DaGFuZ2VzLFxyXG4gIEhvc3RCaW5kaW5nLFxyXG4gIElucHV0LFxyXG4gIE91dHB1dCxcclxuICBFdmVudEVtaXR0ZXIsXHJcbiAgU2ltcGxlQ2hhbmdlcyxcclxuICBDaGFuZ2VEZXRlY3Rpb25TdHJhdGVneSxcclxuICBWaWV3Q2hpbGRcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBFcnJvclN0YXRlTWF0Y2hlciB9IGZyb20gXCJAYW5ndWxhci9tYXRlcmlhbFwiO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tIFwicnhqc1wiO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gXCIuLi91dGlsc1wiO1xyXG5pbXBvcnQge1xyXG4gIEVsZW1lbnRSZWYsXHJcbiAgT25Jbml0LFxyXG4gIEFmdGVyVmlld0NoZWNrZWQsXHJcbiAgQ2hhbmdlRGV0ZWN0b3JSZWZcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBGb3JtQ29udHJvbCB9IGZyb20gXCJAYW5ndWxhci9mb3Jtc1wiO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLWlucHV0LXRleHRcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy1pbnB1dC10ZXh0LmNvbXBvbmVudC5odG1sXCIsXHJcbiAgc3R5bGVVcmxzOiBbXHJcbiAgICBcIi4vZHhjLWxpZ2h0LWlucHV0LnNjc3NcIixcclxuICAgIFwiLi9keGMtZGFyay1pbnB1dC5zY3NzXCJcclxuICBdLFxyXG4gIGNoYW5nZURldGVjdGlvbjogQ2hhbmdlRGV0ZWN0aW9uU3RyYXRlZ3kuT25QdXNoLFxyXG4gIHByb3ZpZGVyczogW0Nzc1V0aWxzXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjVGV4dElucHV0Q29tcG9uZW50XHJcbiAgaW1wbGVtZW50cyBPbkluaXQsIE9uQ2hhbmdlcywgQWZ0ZXJWaWV3Q2hlY2tlZCB7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgY2xhc3NOYW1lO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmR4Yy1saWdodFwiKSBpc0xpZ2h0OiBib29sZWFuID0gdHJ1ZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5keGMtZGFya1wiKSBpc0Rhcms6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5kaXNhYmxlZFwiKSBpc0Rpc2FibGVkOiBib29sZWFuID0gZmFsc2U7XHJcblxyXG4gIEBJbnB1dCgpIHB1YmxpYyBwcmVmaXg6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgc3VmZml4OiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIHByZWZpeEljb25TcmM6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgc3VmZml4SWNvblNyYzogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHR5cGUgPSAndGV4dCc7XHJcbiAgQElucHV0KCkgcHVibGljIHRoZW1lOiBzdHJpbmcgPSBcImxpZ2h0XCI7XHJcbiAgQElucHV0KCkgcHVibGljIGRpc2FibGVkOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQElucHV0KCkgcHVibGljIHJlcXVpcmVkOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQElucHV0KCkgcHVibGljIGludmFsaWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuXHJcbiAgQElucHV0KCkgcHVibGljIGxhYmVsOiBTdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIGFzc2lzdGl2ZVRleHQ6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgbmFtZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyB2YWx1ZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBwbGFjZWhvbGRlcjogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBhdXRvY29tcGxldGVPcHRpb25zOiBhbnk7XHJcblxyXG4gIEBJbnB1dCgpIHB1YmxpYyBtYXJnaW46IGFueTtcclxuICBASW5wdXQoKSBwdWJsaWMgc2l6ZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGFyaWFsYWJlbGxlZGJ5OiBzdHJpbmc7XHJcblxyXG4gIEBPdXRwdXQoKSBwdWJsaWMgb25DbGlja1N1ZmZpeDogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgcHVibGljIG9uQ2xpY2tQcmVmaXg6IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIHB1YmxpYyBvbkNoYW5nZTogRXZlbnRFbWl0dGVyPHN0cmluZz4gPSBuZXcgRXZlbnRFbWl0dGVyPHN0cmluZz4oKTtcclxuICBAT3V0cHV0KCkgcHVibGljIG9uQmx1cjogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgbG9hZGluZyA9IG5ldyBCZWhhdmlvclN1YmplY3QoZmFsc2UpO1xyXG4gIHJlbmRlcmVkVmFsdWUgPSBcIlwiO1xyXG4gIHByaXZhdGUgX3ZhbHVlQ2hhbmdlVHJhY2s6IGJvb2xlYW47XHJcbiAgb3B0aW9ucyA9IFtdO1xyXG5cclxuICBkeGNBdXRvY29tcGxldGVNZW51ID0gdGhpcy5nZXRBdXRvQ29tcGxldGVTdHlsZSgpO1xyXG5cclxuICBAVmlld0NoaWxkKFwiZHhjU2luZ2xlSW5wdXRcIiwgeyBzdGF0aWM6IGZhbHNlIH0pIHNpbmdsZUlucHV0OiBFbGVtZW50UmVmO1xyXG5cclxuICBzZWxlY3Rpb25TdGFydDogbnVtYmVyID0gMDtcclxuICBzZWxlY3Rpb25FbmQ6IG51bWJlciA9IDA7XHJcbiAgY2xpY2tlZDogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICBzaXplcyA9IHtcclxuICAgIHNtYWxsOiBcIjQycHhcIixcclxuICAgIG1lZGl1bTogXCIyNDBweFwiLFxyXG4gICAgbGFyZ2U6IFwiNDgwcHhcIixcclxuICAgIGZpbGxQYXJlbnQ6IFwiMTAwJVwiXHJcbiAgfTtcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICBwcmVmaXg6IG51bGwsXHJcbiAgICBzdWZmaXg6IG51bGwsXHJcbiAgICBwcmVmaXhJY29uU3JjOiBudWxsLFxyXG4gICAgc3VmZml4SWNvblNyYzogbnVsbCxcclxuICAgIHRoZW1lOiBcImxpZ2h0XCIsXHJcbiAgICBkaXNhYmxlZDogZmFsc2UsXHJcbiAgICByZXF1aXJlZDogZmFsc2UsXHJcbiAgICBpbnZhbGlkOiBmYWxzZSxcclxuICAgIGxhYmVsOiBudWxsLFxyXG4gICAgYXNzaXN0aXZlVGV4dDogbnVsbCxcclxuICAgIHBsYWNlaG9sZGVyOiBudWxsLFxyXG4gICAgbmFtZTogbnVsbCxcclxuICAgIHZhbHVlOiBudWxsLFxyXG4gICAgbWFyZ2luOiBudWxsLFxyXG4gICAgc2l6ZTogXCJtZWRpdW1cIlxyXG4gIH0pO1xyXG5cclxuICBwdWJsaWMgZm9ybUNvbnRyb2wgPSBuZXcgRm9ybUNvbnRyb2woKTtcclxuICBwdWJsaWMgbWF0Y2hlciA9IG5ldyBJbnZhbGlkU3RhdGVNYXRjaGVyKCk7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzLCBwcml2YXRlIHJlZjogQ2hhbmdlRGV0ZWN0b3JSZWYpIHsgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMucmVuZGVyZWRWYWx1ZSA9IHRoaXMudmFsdWUgfHwgXCJcIjtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgICB0aGlzLmJpbmRBdXRvY29tcGxldGVPcHRpb25zKCk7XHJcbiAgICB0aGlzLmF1dG9jb21wbGV0ZUZ1bmN0aW9uKFwiXCIpO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBiaW5kQXV0b2NvbXBsZXRlT3B0aW9ucygpIHtcclxuICAgIGlmICh0aGlzLmF1dG9jb21wbGV0ZU9wdGlvbnMgJiYgQXJyYXkuaXNBcnJheSh0aGlzLmF1dG9jb21wbGV0ZU9wdGlvbnMpKSB7XHJcbiAgICAgIHRoaXMub3B0aW9ucyA9IHRoaXMuYXV0b2NvbXBsZXRlT3B0aW9ucztcclxuICAgIH1cclxuICB9XHJcblxyXG4gIG5nQWZ0ZXJWaWV3Q2hlY2tlZCgpOiB2b2lkIHtcclxuICAgIGlmICh0aGlzLl92YWx1ZUNoYW5nZVRyYWNrKSB7XHJcbiAgICAgIHRoaXMuX3ZhbHVlQ2hhbmdlVHJhY2sgPSBmYWxzZTtcclxuICAgICAgdGhpcy5zZXRDdXJzb3JTZWxlY3Rpb24odGhpcy5zaW5nbGVJbnB1dCk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgaWYgKHRoaXMudGhlbWUgPT09IFwiZGFya1wiKSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IGZhbHNlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IHRydWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSB0cnVlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IGZhbHNlO1xyXG4gICAgfVxyXG4gICAgdGhpcy5pc0Rpc2FibGVkID0gdGhpcy5kaXNhYmxlZDtcclxuXHJcbiAgICB0aGlzLnJlbmRlcmVkVmFsdWUgPSB0aGlzLnZhbHVlIHx8IFwiXCI7XHJcbiAgICB0aGlzLmxhYmVsID0gdGhpcy5sYWJlbCB8fCBcIlwiO1xyXG4gICAgdGhpcy5tYXRjaGVyLnNldEludmFsaWQodGhpcy5pbnZhbGlkKTtcclxuXHJcbiAgICBjb25zdCBpbnB1dHMgPSBPYmplY3Qua2V5cyhjaGFuZ2VzKS5yZWR1Y2UoKHJlc3VsdCwgaXRlbSkgPT4ge1xyXG4gICAgICByZXN1bHRbaXRlbV0gPSBjaGFuZ2VzW2l0ZW1dLmN1cnJlbnRWYWx1ZTtcclxuICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgIH0sIHt9KTtcclxuXHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gICAgdGhpcy5fdmFsdWVDaGFuZ2VUcmFjayA9IHRydWU7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25DaGFuZ2VkKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLmNsaWNrZWQgPSBmYWxzZTtcclxuICAgIGlmICh0aGlzLnR5cGUgIT09ICdudW1iZXInKSB7XHJcbiAgICAgIHRoaXMuc2VsZWN0aW9uU3RhcnQgPSAkZXZlbnQudGFyZ2V0LnNlbGVjdGlvblN0YXJ0O1xyXG4gICAgICB0aGlzLnNlbGVjdGlvbkVuZCA9ICRldmVudC50YXJnZXQuc2VsZWN0aW9uRW5kO1xyXG4gICAgfVxyXG5cclxuICAgIHRoaXMub25DaGFuZ2UuZW1pdCgkZXZlbnQudGFyZ2V0LnZhbHVlKTtcclxuICAgIHRoaXMuYXV0b2NvbXBsZXRlRnVuY3Rpb24oJGV2ZW50LnRhcmdldC52YWx1ZSk7XHJcbiAgICBpZiAodGhpcy52YWx1ZSA9PT0gdW5kZWZpbmVkIHx8IHRoaXMudmFsdWUgPT09IG51bGwpIHtcclxuICAgICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gJGV2ZW50LnRhcmdldC52YWx1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgICRldmVudC50YXJnZXQudmFsdWUgPSB0aGlzLnJlbmRlcmVkVmFsdWU7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25DbGlja09wdGlvbigkZXZlbnQ6IGFueSkge1xyXG4gICAgdGhpcy5vbkNoYW5nZS5lbWl0KCRldmVudCk7XHJcbiAgICBpZiAodGhpcy52YWx1ZSA9PT0gdW5kZWZpbmVkIHx8IHRoaXMudmFsdWUgPT09IG51bGwpIHtcclxuICAgICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gJGV2ZW50O1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5zaW5nbGVJbnB1dC5uYXRpdmVFbGVtZW50LnZhbHVlID0gdGhpcy5yZW5kZXJlZFZhbHVlO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgYXV0b2NvbXBsZXRlRnVuY3Rpb24odmFsdWUpIHtcclxuICAgIGlmIChcclxuICAgICAgdmFsdWUgJiZcclxuICAgICAgdmFsdWUgIT09IHVuZGVmaW5lZCAmJlxyXG4gICAgICB0aGlzLmF1dG9jb21wbGV0ZU9wdGlvbnMgJiZcclxuICAgICAgQXJyYXkuaXNBcnJheSh0aGlzLmF1dG9jb21wbGV0ZU9wdGlvbnMpXHJcbiAgICApIHtcclxuICAgICAgY29uc3QgaW5wdXRWYWx1ZSA9IHZhbHVlLnRvTG93ZXJDYXNlKCk7XHJcbiAgICAgIHRoaXMub3B0aW9ucyA9IHRoaXMuYXV0b2NvbXBsZXRlT3B0aW9ucy5maWx0ZXIob3B0aW9uID0+XHJcbiAgICAgICAgb3B0aW9uLnRvTG93ZXJDYXNlKCkuaW5jbHVkZXMoaW5wdXRWYWx1ZSlcclxuICAgICAgKTtcclxuICAgIH0gZWxzZSBpZiAoXHJcbiAgICAgIHRoaXMuYXV0b2NvbXBsZXRlT3B0aW9ucyAmJlxyXG4gICAgICB0eXBlb2YgdGhpcy5hdXRvY29tcGxldGVPcHRpb25zID09PSBcImZ1bmN0aW9uXCJcclxuICAgICkge1xyXG4gICAgICB0aGlzLmxvYWRpbmcubmV4dCh0cnVlKTtcclxuICAgICAgdGhpcy5hdXRvY29tcGxldGVPcHRpb25zKHZhbHVlKS5zdWJzY3JpYmUoXHJcbiAgICAgICAgYXV0b2NvbXBsZXRlT3B0aW9uc0xpc3QgPT4ge1xyXG4gICAgICAgICAgdGhpcy5vcHRpb25zID0gYXV0b2NvbXBsZXRlT3B0aW9uc0xpc3Q7XHJcbiAgICAgICAgICB0aGlzLnJlZi5tYXJrRm9yQ2hlY2soKTtcclxuICAgICAgICAgIHRoaXMubG9hZGluZy5uZXh0KGZhbHNlKTtcclxuICAgICAgICB9LFxyXG4gICAgICAgIGVyciA9PiAodGhpcy5vcHRpb25zID0gW1wiRXJyb3JcIl0pXHJcbiAgICAgICk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICAvKipcclxuICAgKiBpbnRlcm5hbCBjbGljayBldmVudCBoYW5kbGVyXHJcbiAgICpcclxuICAgKiBAcGFyYW0gJGV2ZW50XHJcbiAgICovXHJcbiAgcHVibGljIG9uQ2xpY2tIYW5kbGUoJGV2ZW50KTogdm9pZCB7XHJcbiAgICB0aGlzLmNsaWNrZWQgPSB0cnVlO1xyXG4gIH1cclxuXHJcbiAgLyoqXHJcbiAgICpFeGVjdXRlZCB3aGVuIGlucHV0IGxvc3QgdGhlIGZvY3VzXHJcbiAgICovXHJcbiAgcHVibGljIG9uQmx1ckhhbmRsZSgkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkJsdXIuZW1pdCh0aGlzLnJlbmRlcmVkVmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uQ2xpY2tTdWZmaXhIYW5kbGVyKCRldmVudCk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNsaWNrU3VmZml4LmVtaXQoJGV2ZW50KTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkNsaWNrUHJlZml4SGFuZGxlcigkZXZlbnQpOiB2b2lkIHtcclxuICAgIHRoaXMub25DbGlja1ByZWZpeC5lbWl0KCRldmVudCk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIHNldEN1cnNvclNlbGVjdGlvbihpbnB1dDogRWxlbWVudFJlZikge1xyXG4gICAgaWYgKCF0aGlzLmNsaWNrZWQgJiYgaW5wdXQgJiYgdGhpcy50eXBlICE9PSAnbnVtYmVyJykge1xyXG4gICAgICBpbnB1dC5uYXRpdmVFbGVtZW50LnNlbGVjdGlvblN0YXJ0ID0gdGhpcy5zZWxlY3Rpb25TdGFydDtcclxuICAgICAgaW5wdXQubmF0aXZlRWxlbWVudC5zZWxlY3Rpb25FbmQgPSB0aGlzLnNlbGVjdGlvbkVuZDtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGNhbGN1bGF0ZVdpZHRoKGlucHV0cykge1xyXG4gICAgaWYgKGlucHV0cy5zaXplID09PSBcImZpbGxQYXJlbnRcIikge1xyXG4gICAgICByZXR1cm4gdGhpcy51dGlscy5jYWxjdWxhdGVXaWR0aCh0aGlzLnNpemVzLCBpbnB1dHMpO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgd2lkdGg6ICR7dGhpcy5zaXplc1tpbnB1dHMuc2l6ZV19O1xyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIGdldER5bmFtaWNTdHlsZShpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIG1pbi1oZWlnaHQ6IDM0cHg7XHJcbiAgICAgIG1heC1oZWlnaHQ6IDc0cHg7XHJcbiAgICAgICR7dGhpcy5jYWxjdWxhdGVXaWR0aChpbnB1dHMpfVxyXG4gICAgICAke3RoaXMudXRpbHMuZ2V0TWFyZ2lucyhpbnB1dHMubWFyZ2luKX1cclxuICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcblxyXG4gICAgICAucHJlZml4RWxlbWVudCB7XHJcbiAgICAgICAgbWFyZ2luLXJpZ2h0OiAxMnB4O1xyXG4gICAgICB9XHJcbiAgICAgIC5zdWZmaXhFbGVtZW50IHtcclxuICAgICAgICBtYXJnaW4tbGVmdDogOHB4O1xyXG4gICAgICAgIG1hcmdpbi1yaWdodDogOHB4O1xyXG4gICAgICB9XHJcblxyXG4gICAgICAmLmRpc2FibGVkIHtcclxuICAgICAgICBjdXJzb3I6IG5vdC1hbGxvd2VkO1xyXG4gICAgICB9XHJcbiAgICAgIC5tYXQtZm9ybS1maWVsZCB7XHJcbiAgICAgICAgbGluZS1oZWlnaHQ6IHVuc2V0O1xyXG4gICAgICAgIHdpZHRoOiAxMDAlO1xyXG4gICAgICAgIG1heC1oZWlnaHQ6IDc0cHg7XHJcbiAgICAgICAgaW5wdXQge1xyXG4gICAgICAgICAgbWluLWhlaWdodDogMjJweDtcclxuICAgICAgICAgIHRleHQtb3ZlcmZsb3c6IGVsbGlwc2lzO1xyXG4gICAgICAgIH1cclxuICAgICAgICBpbWcge1xyXG4gICAgICAgICAgd2lkdGg6IDIwcHg7XHJcbiAgICAgICAgICBoZWlnaHQ6IDIwcHg7XHJcbiAgICAgICAgfVxyXG4gICAgICAgICYuZGlzYWJsZWQge1xyXG4gICAgICAgICAgcG9pbnRlci1ldmVudHM6IG5vbmU7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcblxyXG4gICAgICAubWF0LWZvcm0tZmllbGQge1xyXG4gICAgICAgICYubWF0LWZvcm0tZmllbGQtc2hvdWxkLWZsb2F0IHtcclxuICAgICAgICAgIC5tYXQtZm9ybS1maWVsZC1pbmZpeCB7XHJcbiAgICAgICAgICAgIHBhZGRpbmctYm90dG9tOiA3cHg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBtYXQtbGFiZWwge1xyXG4gICAgICAgICAgICBmb250LXNpemU6IDE1cHg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICAubWF0LWZvcm0tZmllbGQtbGFiZWwtd3JhcHBlciB7XHJcbiAgICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgICAgLm1hdC1mb3JtLWZpZWxkLWxhYmVsIHtcclxuICAgICAgICAgICAgZmxleC1kaXJlY3Rpb246IHJvdy1yZXZlcnNlO1xyXG4gICAgICAgICAgICBqdXN0aWZ5LWNvbnRlbnQ6IGZsZXgtZW5kO1xyXG4gICAgICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgICAubWF0LWZvcm0tZmllbGQtc3Vic2NyaXB0LXdyYXBwZXIge1xyXG4gICAgICAgICAgbWFyZ2luLXRvcDogNnB4O1xyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgLm1hdC1mb3JtLWZpZWxkLWluZml4IHtcclxuICAgICAgICAgIHBhZGRpbmctdG9wOiA2cHg7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcblxyXG4gICAgICAubWF0LWZvcm0tZmllbGQtZmxleCB7XHJcbiAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgICAubWF0LWZvcm0tZmllbGQtaW5maXgge1xyXG4gICAgICAgICAgYm9yZGVyLXRvcDogdW5zZXQ7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgZ2V0QXV0b0NvbXBsZXRlU3R5bGUoKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICAmOjotd2Via2l0LXNjcm9sbGJhciB7XHJcbiAgICAgICAgd2lkdGg6IDNweDtcclxuICAgICAgfVxyXG4gICAgICAmOjotd2Via2l0LXNjcm9sbGJhci10cmFjayB7XHJcbiAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tbGlnaHRHcmV5LCAjZDlkOWQ5KTtcclxuICAgICAgICBib3JkZXItcmFkaXVzOiAzcHg7XHJcbiAgICAgIH1cclxuICAgICAgJjo6LXdlYmtpdC1zY3JvbGxiYXItdGh1bWIge1xyXG4gICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLWRhcmtHcmV5LCAjNjY2NjY2KTtcclxuICAgICAgICBib3JkZXItcmFkaXVzOiAzcHg7XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG59XHJcblxyXG4vKiogRXJyb3Igd2hlbiBpbnZhbGlkIGNvbnRyb2wgaXMgZGlydHksIHRvdWNoZWQsIG9yIHN1Ym1pdHRlZC4gKi9cclxuY2xhc3MgSW52YWxpZFN0YXRlTWF0Y2hlciBpbXBsZW1lbnRzIEVycm9yU3RhdGVNYXRjaGVyIHtcclxuICBwcml2YXRlIGludmFsaWQ6IGJvb2xlYW47XHJcbiAgaXNFcnJvclN0YXRlKCk6IGJvb2xlYW4ge1xyXG4gICAgcmV0dXJuIHRoaXMuaW52YWxpZDtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBzZXRJbnZhbGlkKGludmFsaWQ6IGJvb2xlYW4pOiB2b2lkIHtcclxuICAgIHRoaXMuaW52YWxpZCA9IGludmFsaWQ7XHJcbiAgfVxyXG59XHJcbiJdfQ==