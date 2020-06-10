/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-date/dxc-date.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Component, Input, Output, EventEmitter, HostBinding, ViewChild } from "@angular/core";
import { DatePipe } from '@angular/common';
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import { MatDatepicker } from "@angular/material";
import { FormControl } from "@angular/forms";
import * as momentImported from "moment";
/** @type {?} */
var moment = momentImported;
/** @enum {number} */
var Formats = {
    "MM/DD/YYYY": 0,
    "DD/MM/YYYY": 1,
    "YYYY/MM/DD": 2,
    "YYYY-MM-DD": 3,
    "DD-MM-YYYY": 4,
    "MM-DD-YYYY": 5,
    "DD.MM.YYYY": 6,
    "MM.DD.YYYY": 7,
    "YYYY.MM.DD": 8,
};
export { Formats };
Formats[Formats["MM/DD/YYYY"]] = "MM/DD/YYYY";
Formats[Formats["DD/MM/YYYY"]] = "DD/MM/YYYY";
Formats[Formats["YYYY/MM/DD"]] = "YYYY/MM/DD";
Formats[Formats["YYYY-MM-DD"]] = "YYYY-MM-DD";
Formats[Formats["DD-MM-YYYY"]] = "DD-MM-YYYY";
Formats[Formats["MM-DD-YYYY"]] = "MM-DD-YYYY";
Formats[Formats["DD.MM.YYYY"]] = "DD.MM.YYYY";
Formats[Formats["MM.DD.YYYY"]] = "MM.DD.YYYY";
Formats[Formats["YYYY.MM.DD"]] = "YYYY.MM.DD";
var DxcDateComponent = /** @class */ (function () {
    function DxcDateComponent(utils, datePipe) {
        this.utils = utils;
        this.datePipe = datePipe;
        this.onChange = new EventEmitter();
        this.onInputChange = new EventEmitter();
        this.isLight = true;
        this.isDark = false;
        this.isDisabled = false;
        this.defaultInputs = new BehaviorSubject({
            min: null,
            max: null,
            value: null,
            theme: "light",
            invalid: false,
            disabled: false,
            disableRipple: false,
            required: false,
            assistiveText: null,
            iconSrc: null,
            name: null,
            id: null,
            format: "DD/MM/YYYY",
            showMask: true,
            label: null,
            margin: null,
            size: "medium"
        });
        this.matcher = new InvalidStateMatcher();
        this.formControl = new FormControl();
        this.sizes = {
            medium: "240px",
            large: "480px",
            fillParent: "100%"
        };
    }
    /**
     * @return {?}
     */
    DxcDateComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        var _this = this;
        this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        this.format =
            this.format != null
                ? this.format.toUpperCase()
                : this.defaultInputs.getValue().format;
        this.checkFormat();
        this.showValue = this.getTransformedValue();
        this.maskObject = { format: this.format, showMask: this.showMask };
        this.matcher.setInvalid(this.invalid);
        this.picker.openedStream.subscribe((/**
         * @return {?}
         */
        function () {
            _this.picker._datepickerInput["_dateFormats"].display.dateInput = _this.format.toUpperCase();
        }));
    };
    /**
     * @param {?} changes
     * @return {?}
     */
    DxcDateComponent.prototype.ngOnChanges = /**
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
        this.format =
            this.format != null
                ? this.format.toUpperCase()
                : this.defaultInputs.getValue().format;
        this.showValue = this.getTransformedValue();
        this.maskObject = { format: this.format, showMask: this.showMask };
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
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    DxcDateComponent.prototype.valueChanged = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        /** @type {?} */
        var _dateValue = moment($event, this.format, true);
        if (_dateValue.isValid()) {
            this.value = $event;
            this.showValue = this.datePipe.transform(this.value, this.dateFormat());
            this.onChange.emit({ stringValue: this.value, dateValue: this.showValue });
        }
        else {
            this.onChange.emit({ stringValue: this.value, dateValue: this.showValue });
        }
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    DxcDateComponent.prototype.dateInput = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.onInputChange.emit($event.targetElement.value);
    };
    /**
     * @return {?}
     */
    DxcDateComponent.prototype.dateFormat = /**
     * @return {?}
     */
    function () {
        return this.format.toLowerCase().replace(/m/g, "M");
    };
    /**
     * Check the user format and throw an error if it is not compatible
     */
    /**
     * Check the user format and throw an error if it is not compatible
     * @private
     * @return {?}
     */
    DxcDateComponent.prototype.checkFormat = /**
     * Check the user format and throw an error if it is not compatible
     * @private
     * @return {?}
     */
    function () {
        /** @type {?} */
        var isFormatCorrect = Object.values(Formats).includes(this.format);
        if (!isFormatCorrect) {
            throw new Error("Invalid Date format");
        }
    };
    /**
     * @private
     * @return {?}
     */
    DxcDateComponent.prototype.getTransformedValue = /**
     * @private
     * @return {?}
     */
    function () {
        /** @type {?} */
        var value = this.datePipe.transform(this.value, this.dateFormat());
        return value !== undefined && value !== null ?
            new Date(value) : undefined;
    };
    /**
     * @param {?} inputs
     * @return {?}
     */
    DxcDateComponent.prototype.getDynamicStyle = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        return css(templateObject_1 || (templateObject_1 = tslib_1.__makeTemplateObject(["\n      &.disabled {\n        cursor: not-allowed;\n      }\n      .disabled {\n        cursor: not-allowed;\n      }\n      .mat-icon-button {\n        width: 33px;\n        height: 33px;\n        .mat-button-ripple {\n          width: 33px;\n          height: 33px;\n        }\n      }\n      .mat-form-field-suffix {\n        margin-right: 8px;\n      }\n\n      .mat-form-field {\n        ", "\n        ", "\n        line-height: unset;\n        &.form-field-should-float {\n          label {\n            color: black;\n          }\n        }\n      }\n\n      img {\n        width: 20px;\n        height: 20px;\n      }\n\n      .mat-form-field-wrapper {\n      }\n      .mat-datepicker-toggle-default-icon {\n        width: 20px !important;\n        height: 20px;\n      }\n      .mat-form-field-infix {\n      }\n      .mat-form-field-infix .mat-form-field-label-wrapper {\n        display: flex;\n        .mat-form-field-label {\n          flex-direction: row-reverse;\n          justify-content: flex-end;\n          display: flex !important;\n        }\n      }\n\n      .dxc-date-date-panel {\n        padding: 20px;\n        height: 314px;\n        width: 256px;\n\n        .mat-calendar-content {\n          height: 88%;\n        }\n        .mat-calendar-table {\n          height: 100%;\n        }\n        .mat-calendar-header {\n          color: black;\n          padding: 0px;\n          .mat-calendar-controls {\n            margin: 0px;\n          }\n          .mat-calendar-arrow {\n            margin-left: 8px;\n          }\n        }\n        div.mat-calendar-body-selected {\n          border-color: var(--black);\n          background: var(--black);\n          color: var(--yellow);\n        }\n        mat-month-view .mat-calendar-body-cell-content {\n          width: 28px;\n          height: 28px;\n        }\n        td:not(.mat-calendar-body-disabled) .mat-calendar-body-cell-content {\n          &:hover {\n            background-color: var(--lightGrey) !important;\n          }\n          mat-multi-year-view .mat-calendar-body-cell-content,\n          mat-year-view .mat-calendar-body-cell-content {\n            width: 55px;\n            height: 33px;\n          }\n          .mat-calendar-period-button {\n            padding: 0px;\n            height: 34px;\n            width: 94px;\n            &:hover {\n              background: #00000012;\n            }\n          }\n        }\n      }\n    "], ["\n      &.disabled {\n        cursor: not-allowed;\n      }\n      .disabled {\n        cursor: not-allowed;\n      }\n      .mat-icon-button {\n        width: 33px;\n        height: 33px;\n        .mat-button-ripple {\n          width: 33px;\n          height: 33px;\n        }\n      }\n      .mat-form-field-suffix {\n        margin-right: 8px;\n      }\n\n      .mat-form-field {\n        ", "\n        ", "\n        line-height: unset;\n        &.form-field-should-float {\n          label {\n            color: black;\n          }\n        }\n      }\n\n      img {\n        width: 20px;\n        height: 20px;\n      }\n\n      .mat-form-field-wrapper {\n      }\n      .mat-datepicker-toggle-default-icon {\n        width: 20px !important;\n        height: 20px;\n      }\n      .mat-form-field-infix {\n      }\n      .mat-form-field-infix .mat-form-field-label-wrapper {\n        display: flex;\n        .mat-form-field-label {\n          flex-direction: row-reverse;\n          justify-content: flex-end;\n          display: flex !important;\n        }\n      }\n\n      .dxc-date-date-panel {\n        padding: 20px;\n        height: 314px;\n        width: 256px;\n\n        .mat-calendar-content {\n          height: 88%;\n        }\n        .mat-calendar-table {\n          height: 100%;\n        }\n        .mat-calendar-header {\n          color: black;\n          padding: 0px;\n          .mat-calendar-controls {\n            margin: 0px;\n          }\n          .mat-calendar-arrow {\n            margin-left: 8px;\n          }\n        }\n        div.mat-calendar-body-selected {\n          border-color: var(--black);\n          background: var(--black);\n          color: var(--yellow);\n        }\n        mat-month-view .mat-calendar-body-cell-content {\n          width: 28px;\n          height: 28px;\n        }\n        td:not(.mat-calendar-body-disabled) .mat-calendar-body-cell-content {\n          &:hover {\n            background-color: var(--lightGrey) !important;\n          }\n          mat-multi-year-view .mat-calendar-body-cell-content,\n          mat-year-view .mat-calendar-body-cell-content {\n            width: 55px;\n            height: 33px;\n          }\n          .mat-calendar-period-button {\n            padding: 0px;\n            height: 34px;\n            width: 94px;\n            &:hover {\n              background: #00000012;\n            }\n          }\n        }\n      }\n    "])), this.utils.getMargins(inputs.margin), this.utils.calculateWidth(this.sizes, inputs));
    };
    DxcDateComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-date",
                    template: " <mat-form-field theme [class.disabled]=\"disabled\"> \r\n  <mat-label *ngIf=\"label && (showValue === null  || showValue === undefined)\">{{ label }}</mat-label>\r\n  <input\r\n    matInput\r\n    [min]=\"min\"\r\n    [max]=\"max\"\r\n    [matDatepicker]=\"picker\"\r\n    [required]=\"required\"\r\n    [dxcMask]=\"maskObject\"\r\n    [formControl]=\"formControl\"\r\n    [errorStateMatcher]=\"matcher\"\r\n    (dateInput)=\"dateInput($event)\"\r\n    (dateChange)=\"valueChanged($event)\"\r\n    placeholder={{format}}\r\n    [(ngModel)] = \"showValue\"\r\n    (change)=\"valueChanged($event)\"\r\n  /> \r\n  <mat-datepicker-toggle matSuffix [for]=\"picker\">\r\n    <img *ngIf=\"iconSrc\" matDatepickerToggleIcon src=\"{{ iconSrc }}\" />\r\n  </mat-datepicker-toggle>\r\n  <mat-datepicker [panelClass]=\"'dxc-date-date-panel'\" #picker></mat-datepicker>\r\n  <mat-hint *ngIf=\"assistiveText\">{{ assistiveText }}</mat-hint>\r\n</mat-form-field>\r\n",
                    providers: [CssUtils, DatePipe],
                    styles: [":host.dxc-light ::ng-deep .mat-form-field-infix .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--darkRed)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-hint{color:var(--darkRed)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-empty mat-label{color:var(--darkGrey)}:host.dxc-light ::ng-deep .mat-form-field-invalid.mat-focused .mat-form-field-empty mat-label{color:var(--darkRed)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--darkRed)}:host.dxc-light ::ng-deep label.mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--black)}:host.dxc-light ::ng-deep .mat-icon-button:hover .mat-button-ripple{background-color:var(--darkGrey);opacity:.25}:host.dxc-light .mat-form-field.disabled{opacity:.3;pointer-events:none}", ":host.dxc-dark .mat-hint,:host.dxc-dark mat-form-field:not(.mat-form-field-invalid),:host.dxc-dark mat-label{color:var(--lightGrey)}:host.dxc-dark input{caret-color:var(--white);color:var(--white)}:host.dxc-dark input::-webkit-input-placeholder{color:var(--lightGrey)}:host.dxc-dark input::-moz-placeholder{color:var(--lightGrey)}:host.dxc-dark input:-ms-input-placeholder{color:var(--lightGrey)}:host.dxc-dark input::-ms-input-placeholder{color:var(--lightGrey)}:host.dxc-dark input::placeholder{color:var(--lightGrey)}:host.dxc-dark .mat-focused .mat-form-field-empty mat-label{color:var(--white)}:host.dxc-dark label.mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--white)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-prefix span,:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-suffix span{color:var(--yellow)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-ripple{background-color:var(--white)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-underline{background-color:var(--white)}:host.dxc-dark .mat-form-field.disabled{pointer-events:none}:host.dxc-dark .mat-form-field.disabled .mat-form-field-suffix{opacity:.3}:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-form-field-label-wrapper label mat-label,:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-hint,:host.dxc-dark .mat-form-field.disabled ::ng-deep input{color:var(--darkGrey)}:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-form-field-ripple,:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-form-field-underline{background-color:var(--darkGrey)}:host.dxc-dark ::ng-deep .mat-form-field-infix .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--lightRed)}:host.dxc-dark ::ng-deep .mat-focused .mat-form-field-empty mat-label{color:var(--white)}:host.dxc-dark ::ng-deep label.mat-form-field-label.mat-form-field-empty{color:var(--lightGrey)}:host.dxc-dark ::ng-deep label.mat-form-field-label:not(.mat-form-field-empty){color:var(--white)}:host.dxc-dark ::ng-deep .mat-icon-button:hover .mat-button-ripple{background-color:var(--white);opacity:.25}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-ripple{background-color:var(--lightRed)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-hint{color:var(--lightRed)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-empty mat-label{color:var(--lightGrey)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid.mat-focused .mat-form-field-empty mat-label{color:var(--lightRed)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--lightRed)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-underline{background-color:var(--lightRed)}"]
                }] }
    ];
    /** @nocollapse */
    DxcDateComponent.ctorParameters = function () { return [
        { type: CssUtils },
        { type: DatePipe }
    ]; };
    DxcDateComponent.propDecorators = {
        min: [{ type: Input }],
        max: [{ type: Input }],
        value: [{ type: Input }],
        theme: [{ type: Input }],
        invalid: [{ type: Input }],
        disableRipple: [{ type: Input }],
        disabled: [{ type: Input }],
        required: [{ type: Input }],
        assistiveText: [{ type: Input }],
        iconSrc: [{ type: Input }],
        name: [{ type: Input }],
        id: [{ type: Input }],
        format: [{ type: Input }],
        showMask: [{ type: Input }],
        label: [{ type: Input }],
        margin: [{ type: Input }],
        size: [{ type: Input }],
        onChange: [{ type: Output }],
        onInputChange: [{ type: Output }],
        className: [{ type: HostBinding, args: ["class",] }],
        isLight: [{ type: HostBinding, args: ["class.dxc-light",] }],
        isDark: [{ type: HostBinding, args: ["class.dxc-dark",] }],
        isDisabled: [{ type: HostBinding, args: ["class.disabled",] }],
        picker: [{ type: ViewChild, args: ["picker", { static: true },] }]
    };
    return DxcDateComponent;
}());
export { DxcDateComponent };
if (false) {
    /** @type {?} */
    DxcDateComponent.prototype.min;
    /** @type {?} */
    DxcDateComponent.prototype.max;
    /** @type {?} */
    DxcDateComponent.prototype.value;
    /** @type {?} */
    DxcDateComponent.prototype.theme;
    /** @type {?} */
    DxcDateComponent.prototype.invalid;
    /** @type {?} */
    DxcDateComponent.prototype.disableRipple;
    /** @type {?} */
    DxcDateComponent.prototype.disabled;
    /** @type {?} */
    DxcDateComponent.prototype.required;
    /** @type {?} */
    DxcDateComponent.prototype.assistiveText;
    /** @type {?} */
    DxcDateComponent.prototype.iconSrc;
    /** @type {?} */
    DxcDateComponent.prototype.name;
    /** @type {?} */
    DxcDateComponent.prototype.id;
    /** @type {?} */
    DxcDateComponent.prototype.format;
    /** @type {?} */
    DxcDateComponent.prototype.showMask;
    /** @type {?} */
    DxcDateComponent.prototype.label;
    /** @type {?} */
    DxcDateComponent.prototype.margin;
    /** @type {?} */
    DxcDateComponent.prototype.size;
    /** @type {?} */
    DxcDateComponent.prototype.onChange;
    /** @type {?} */
    DxcDateComponent.prototype.onInputChange;
    /** @type {?} */
    DxcDateComponent.prototype.className;
    /** @type {?} */
    DxcDateComponent.prototype.isLight;
    /** @type {?} */
    DxcDateComponent.prototype.isDark;
    /** @type {?} */
    DxcDateComponent.prototype.isDisabled;
    /** @type {?} */
    DxcDateComponent.prototype.defaultInputs;
    /** @type {?} */
    DxcDateComponent.prototype.maskObject;
    /** @type {?} */
    DxcDateComponent.prototype.matcher;
    /** @type {?} */
    DxcDateComponent.prototype.formControl;
    /** @type {?} */
    DxcDateComponent.prototype.showValue;
    /** @type {?} */
    DxcDateComponent.prototype.picker;
    /** @type {?} */
    DxcDateComponent.prototype.sizes;
    /**
     * @type {?}
     * @private
     */
    DxcDateComponent.prototype.utils;
    /**
     * @type {?}
     * @private
     */
    DxcDateComponent.prototype.datePipe;
}
/**
 * Error when invalid control is dirty, touched, or submitted.
 */
var /**
 * Error when invalid control is dirty, touched, or submitted.
 */
InvalidStateMatcher = /** @class */ (function () {
    function InvalidStateMatcher() {
        this.invalid = false;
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
var templateObject_1;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWRhdGUuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vQGRpYWFzL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy1kYXRlL2R4Yy1kYXRlLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUVULEtBQUssRUFDTCxNQUFNLEVBQ04sWUFBWSxFQUNaLFdBQVcsRUFFWCxTQUFTLEVBRVYsTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLGlCQUFpQixDQUFDO0FBQzNDLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUN2QyxPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sVUFBVSxDQUFDO0FBRXBDLE9BQU8sRUFBcUIsYUFBYSxFQUFFLE1BQU0sbUJBQW1CLENBQUM7QUFFckUsT0FBTyxFQUFFLFdBQVcsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQzdDLE9BQU8sS0FBSyxjQUFjLE1BQU0sUUFBUSxDQUFDOztJQUVuQyxNQUFNLEdBQUcsY0FBYzs7QUFFN0IsSUFBWSxPQUFPO0lBQ2pCLFlBQVksR0FBQTtJQUNaLFlBQVksR0FBQTtJQUNaLFlBQVksR0FBQTtJQUNaLFlBQVksR0FBQTtJQUNaLFlBQVksR0FBQTtJQUNaLFlBQVksR0FBQTtJQUNaLFlBQVksR0FBQTtJQUNaLFlBQVksR0FBQTtJQUNaLFlBQVksR0FBQTtFQUNiOztnQkFUQyxZQUFZLEtBQVosWUFBWTtnQkFDWixZQUFZLEtBQVosWUFBWTtnQkFDWixZQUFZLEtBQVosWUFBWTtnQkFDWixZQUFZLEtBQVosWUFBWTtnQkFDWixZQUFZLEtBQVosWUFBWTtnQkFDWixZQUFZLEtBQVosWUFBWTtnQkFDWixZQUFZLEtBQVosWUFBWTtnQkFDWixZQUFZLEtBQVosWUFBWTtnQkFDWixZQUFZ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QSxBQTlQRCxJQThQQztTQXJQWSxnQkFBZ0I7OztJQUMzQiwrQkFBa0I7O0lBQ2xCLCtCQUFrQjs7SUFDbEIsaUNBQW9COztJQUNwQixpQ0FBdUI7O0lBQ3ZCLG1DQUEwQjs7SUFDMUIseUNBQWdDOztJQUNoQyxvQ0FBMkI7O0lBQzNCLG9DQUEyQjs7SUFDM0IseUNBQStCOztJQUMvQixtQ0FBeUI7O0lBQ3pCLGdDQUFzQjs7SUFDdEIsOEJBQW9COztJQUNwQixrQ0FBd0I7O0lBQ3hCLG9DQUEyQjs7SUFDM0IsaUNBQXVCOztJQUN2QixrQ0FBcUI7O0lBQ3JCLGdDQUFzQjs7SUFFdEIsb0NBQXVFOztJQUN2RSx5Q0FBNEU7O0lBRTVFLHFDQUFnQzs7SUFDaEMsbUNBQXdEOztJQUN4RCxrQ0FBdUQ7O0lBQ3ZELHNDQUEyRDs7SUFFM0QseUNBa0JHOztJQUVILHNDQUFzQjs7SUFDdEIsbUNBQTJDOztJQUMzQyx1Q0FBdUM7O0lBQ3ZDLHFDQUFlOztJQUVmLGtDQUFrRTs7SUFFbEUsaUNBSUU7Ozs7O0lBRVUsaUNBQXVCOzs7OztJQUFFLG9DQUEwQjs7Ozs7QUEyTGpFOzs7O0lBQUE7UUFDVSxZQUFPLEdBQUcsS0FBSyxDQUFDO0lBUTFCLENBQUM7Ozs7SUFQQywwQ0FBWTs7O0lBQVo7UUFDRSxPQUFPLElBQUksQ0FBQyxPQUFPLENBQUM7SUFDdEIsQ0FBQzs7Ozs7SUFFTSx3Q0FBVTs7OztJQUFqQixVQUFrQixPQUFnQjtRQUNoQyxJQUFJLENBQUMsT0FBTyxHQUFHLE9BQU8sQ0FBQztJQUN6QixDQUFDO0lBQ0gsMEJBQUM7QUFBRCxDQUFDLEFBVEQsSUFTQzs7Ozs7O0lBUkMsc0NBQXdCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgT25DaGFuZ2VzLFxyXG4gIElucHV0LFxyXG4gIE91dHB1dCxcclxuICBFdmVudEVtaXR0ZXIsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgT25Jbml0LFxyXG4gIFZpZXdDaGlsZCxcclxuICBTaW1wbGVDaGFuZ2VzXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgRGF0ZVBpcGUgfSBmcm9tICdAYW5ndWxhci9jb21tb24nO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tIFwicnhqc1wiO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gXCIuLi91dGlsc1wiO1xyXG5cclxuaW1wb3J0IHsgRXJyb3JTdGF0ZU1hdGNoZXIsIE1hdERhdGVwaWNrZXIgfSBmcm9tIFwiQGFuZ3VsYXIvbWF0ZXJpYWxcIjtcclxuXHJcbmltcG9ydCB7IEZvcm1Db250cm9sIH0gZnJvbSBcIkBhbmd1bGFyL2Zvcm1zXCI7XHJcbmltcG9ydCAqIGFzIG1vbWVudEltcG9ydGVkIGZyb20gXCJtb21lbnRcIjtcclxuXHJcbmNvbnN0IG1vbWVudCA9IG1vbWVudEltcG9ydGVkO1xyXG5cclxuZXhwb3J0IGVudW0gRm9ybWF0cyB7XHJcbiAgXCJNTS9ERC9ZWVlZXCIsXHJcbiAgXCJERC9NTS9ZWVlZXCIsXHJcbiAgXCJZWVlZL01NL0REXCIsXHJcbiAgXCJZWVlZLU1NLUREXCIsXHJcbiAgXCJERC1NTS1ZWVlZXCIsXHJcbiAgXCJNTS1ERC1ZWVlZXCIsXHJcbiAgXCJERC5NTS5ZWVlZXCIsXHJcbiAgXCJNTS5ERC5ZWVlZXCIsXHJcbiAgXCJZWVlZLk1NLkREXCJcclxufVxyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLWRhdGVcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy1kYXRlLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgc3R5bGVVcmxzOiBbXHJcbiAgICBcIi4vZHhjLWxpZ2h0LWRhdGUuc2Nzc1wiLFxyXG4gICAgXCIuL2R4Yy1kYXJrLWRhdGUuc2Nzc1wiXHJcbiAgXSxcclxuICBwcm92aWRlcnM6IFtDc3NVdGlscywgRGF0ZVBpcGVdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNEYXRlQ29tcG9uZW50IGltcGxlbWVudHMgT25DaGFuZ2VzLCBPbkluaXQge1xyXG4gIEBJbnB1dCgpIG1pbjogYW55O1xyXG4gIEBJbnB1dCgpIG1heDogYW55O1xyXG4gIEBJbnB1dCgpIHZhbHVlOiBhbnk7XHJcbiAgQElucHV0KCkgdGhlbWU6IHN0cmluZztcclxuICBASW5wdXQoKSBpbnZhbGlkOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVSaXBwbGU6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgZGlzYWJsZWQ6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgcmVxdWlyZWQ6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgYXNzaXN0aXZlVGV4dDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGljb25TcmM6IHN0cmluZztcclxuICBASW5wdXQoKSBuYW1lOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgaWQ6IHN0cmluZztcclxuICBASW5wdXQoKSBmb3JtYXQ6IHN0cmluZztcclxuICBASW5wdXQoKSBzaG93TWFzazogYm9vbGVhbjtcclxuICBASW5wdXQoKSBsYWJlbDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIG1hcmdpbjogYW55O1xyXG4gIEBJbnB1dCgpIHNpemU6IHN0cmluZztcclxuXHJcbiAgQE91dHB1dCgpIHB1YmxpYyBvbkNoYW5nZTogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgcHVibGljIG9uSW5wdXRDaGFuZ2U6IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcblxyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5keGMtbGlnaHRcIikgaXNMaWdodDogYm9vbGVhbiA9IHRydWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuZHhjLWRhcmtcIikgaXNEYXJrOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuZGlzYWJsZWRcIikgaXNEaXNhYmxlZDogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIG1pbjogbnVsbCxcclxuICAgIG1heDogbnVsbCxcclxuICAgIHZhbHVlOiBudWxsLFxyXG4gICAgdGhlbWU6IFwibGlnaHRcIixcclxuICAgIGludmFsaWQ6IGZhbHNlLFxyXG4gICAgZGlzYWJsZWQ6IGZhbHNlLFxyXG4gICAgZGlzYWJsZVJpcHBsZTogZmFsc2UsXHJcbiAgICByZXF1aXJlZDogZmFsc2UsXHJcbiAgICBhc3Npc3RpdmVUZXh0OiBudWxsLFxyXG4gICAgaWNvblNyYzogbnVsbCxcclxuICAgIG5hbWU6IG51bGwsXHJcbiAgICBpZDogbnVsbCxcclxuICAgIGZvcm1hdDogXCJERC9NTS9ZWVlZXCIsXHJcbiAgICBzaG93TWFzazogdHJ1ZSxcclxuICAgIGxhYmVsOiBudWxsLFxyXG4gICAgbWFyZ2luOiBudWxsLFxyXG4gICAgc2l6ZTogXCJtZWRpdW1cIlxyXG4gIH0pO1xyXG5cclxuICBwdWJsaWMgbWFza09iamVjdDoge307XHJcbiAgcHVibGljIG1hdGNoZXIgPSBuZXcgSW52YWxpZFN0YXRlTWF0Y2hlcigpO1xyXG4gIHB1YmxpYyBmb3JtQ29udHJvbCA9IG5ldyBGb3JtQ29udHJvbCgpO1xyXG4gIHNob3dWYWx1ZTogYW55O1xyXG5cclxuICBAVmlld0NoaWxkKFwicGlja2VyXCIsIHsgc3RhdGljOiB0cnVlIH0pIHBpY2tlcjogTWF0RGF0ZXBpY2tlcjxhbnk+O1xyXG5cclxuICBzaXplcyA9IHtcclxuICAgIG1lZGl1bTogXCIyNDBweFwiLFxyXG4gICAgbGFyZ2U6IFwiNDgwcHhcIixcclxuICAgIGZpbGxQYXJlbnQ6IFwiMTAwJVwiXHJcbiAgfTtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSB1dGlsczogQ3NzVXRpbHMsIHByaXZhdGUgZGF0ZVBpcGU6IERhdGVQaXBlKSB7fVxyXG5cclxuICBwdWJsaWMgbmdPbkluaXQoKTogdm9pZCB7XHJcblxyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICAgIHRoaXMuZm9ybWF0ID1cclxuICAgICAgdGhpcy5mb3JtYXQgIT0gbnVsbFxyXG4gICAgICAgID8gdGhpcy5mb3JtYXQudG9VcHBlckNhc2UoKVxyXG4gICAgICAgIDogdGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkuZm9ybWF0O1xyXG4gICAgdGhpcy5jaGVja0Zvcm1hdCgpO1xyXG4gICAgdGhpcy5zaG93VmFsdWUgPSB0aGlzLmdldFRyYW5zZm9ybWVkVmFsdWUoKTtcclxuICAgIHRoaXMubWFza09iamVjdCA9IHsgZm9ybWF0OiB0aGlzLmZvcm1hdCwgc2hvd01hc2s6IHRoaXMuc2hvd01hc2sgfTtcclxuICAgIHRoaXMubWF0Y2hlci5zZXRJbnZhbGlkKHRoaXMuaW52YWxpZCk7XHJcblxyXG4gICAgdGhpcy5waWNrZXIub3BlbmVkU3RyZWFtLnN1YnNjcmliZSgoKSA9PiB7XHJcbiAgICAgIHRoaXMucGlja2VyLl9kYXRlcGlja2VySW5wdXRbXHJcbiAgICAgICAgXCJfZGF0ZUZvcm1hdHNcIlxyXG4gICAgICBdLmRpc3BsYXkuZGF0ZUlucHV0ID0gdGhpcy5mb3JtYXQudG9VcHBlckNhc2UoKTtcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGlmICh0aGlzLnRoZW1lID09PSBcImRhcmtcIikge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSBmYWxzZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSBmYWxzZTtcclxuICAgIH1cclxuICAgIHRoaXMuaXNEaXNhYmxlZCA9IHRoaXMuZGlzYWJsZWQ7XHJcbiAgICB0aGlzLmZvcm1hdCA9XHJcbiAgICAgIHRoaXMuZm9ybWF0ICE9IG51bGxcclxuICAgICAgICA/IHRoaXMuZm9ybWF0LnRvVXBwZXJDYXNlKClcclxuICAgICAgICA6IHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLmZvcm1hdDtcclxuXHJcbiAgICB0aGlzLnNob3dWYWx1ZSA9IHRoaXMuZ2V0VHJhbnNmb3JtZWRWYWx1ZSgpO1xyXG4gICAgdGhpcy5tYXNrT2JqZWN0ID0geyBmb3JtYXQ6IHRoaXMuZm9ybWF0LCBzaG93TWFzazogdGhpcy5zaG93TWFzayB9O1xyXG4gICAgdGhpcy5tYXRjaGVyLnNldEludmFsaWQodGhpcy5pbnZhbGlkKTtcclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIHB1YmxpYyB2YWx1ZUNoYW5nZWQoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIGxldCBfZGF0ZVZhbHVlID0gbW9tZW50KCRldmVudCwgdGhpcy5mb3JtYXQsIHRydWUpO1xyXG4gICAgaWYgKF9kYXRlVmFsdWUuaXNWYWxpZCgpKSB7XHJcbiAgICAgIHRoaXMudmFsdWUgPSAkZXZlbnQ7ICBcclxuICAgICAgdGhpcy5zaG93VmFsdWUgPSB0aGlzLmRhdGVQaXBlLnRyYW5zZm9ybSh0aGlzLnZhbHVlLCB0aGlzLmRhdGVGb3JtYXQoKSk7XHJcbiAgICAgIHRoaXMub25DaGFuZ2UuZW1pdCh7c3RyaW5nVmFsdWU6IHRoaXMudmFsdWUsIGRhdGVWYWx1ZTogdGhpcy5zaG93VmFsdWV9KTtcclxuICAgIH1lbHNle1xyXG4gICAgICB0aGlzLm9uQ2hhbmdlLmVtaXQoe3N0cmluZ1ZhbHVlOiB0aGlzLnZhbHVlLCBkYXRlVmFsdWU6IHRoaXMuc2hvd1ZhbHVlfSk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgZGF0ZUlucHV0KCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uSW5wdXRDaGFuZ2UuZW1pdCgkZXZlbnQudGFyZ2V0RWxlbWVudC52YWx1ZSk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgZGF0ZUZvcm1hdCgpIHtcclxuICAgIHJldHVybiB0aGlzLmZvcm1hdC50b0xvd2VyQ2FzZSgpLnJlcGxhY2UoL20vZywgXCJNXCIpO1xyXG4gIH1cclxuXHJcbiAgLyoqXHJcbiAgICogQ2hlY2sgdGhlIHVzZXIgZm9ybWF0IGFuZCB0aHJvdyBhbiBlcnJvciBpZiBpdCBpcyBub3QgY29tcGF0aWJsZVxyXG4gICAqL1xyXG4gIHByaXZhdGUgY2hlY2tGb3JtYXQoKTogdm9pZCB7XHJcbiAgICBjb25zdCBpc0Zvcm1hdENvcnJlY3QgPSBPYmplY3QudmFsdWVzKEZvcm1hdHMpLmluY2x1ZGVzKHRoaXMuZm9ybWF0KTtcclxuICAgIGlmICghaXNGb3JtYXRDb3JyZWN0KSB7XHJcbiAgICAgIHRocm93IG5ldyBFcnJvcihcIkludmFsaWQgRGF0ZSBmb3JtYXRcIik7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGdldFRyYW5zZm9ybWVkVmFsdWUoKXtcclxuICAgIGNvbnN0IHZhbHVlID0gdGhpcy5kYXRlUGlwZS50cmFuc2Zvcm0odGhpcy52YWx1ZSwgdGhpcy5kYXRlRm9ybWF0KCkpO1xyXG4gICAgcmV0dXJuIHZhbHVlICE9PSB1bmRlZmluZWQgJiYgdmFsdWUhPT0gbnVsbCA/IFxyXG4gICAgbmV3IERhdGUodmFsdWUpIDogdW5kZWZpbmVkO1xyXG4gIH1cclxuXHJcbiAgZ2V0RHluYW1pY1N0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgJi5kaXNhYmxlZCB7XHJcbiAgICAgICAgY3Vyc29yOiBub3QtYWxsb3dlZDtcclxuICAgICAgfVxyXG4gICAgICAuZGlzYWJsZWQge1xyXG4gICAgICAgIGN1cnNvcjogbm90LWFsbG93ZWQ7XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1pY29uLWJ1dHRvbiB7XHJcbiAgICAgICAgd2lkdGg6IDMzcHg7XHJcbiAgICAgICAgaGVpZ2h0OiAzM3B4O1xyXG4gICAgICAgIC5tYXQtYnV0dG9uLXJpcHBsZSB7XHJcbiAgICAgICAgICB3aWR0aDogMzNweDtcclxuICAgICAgICAgIGhlaWdodDogMzNweDtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1mb3JtLWZpZWxkLXN1ZmZpeCB7XHJcbiAgICAgICAgbWFyZ2luLXJpZ2h0OiA4cHg7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIC5tYXQtZm9ybS1maWVsZCB7XHJcbiAgICAgICAgJHt0aGlzLnV0aWxzLmdldE1hcmdpbnMoaW5wdXRzLm1hcmdpbil9XHJcbiAgICAgICAgJHt0aGlzLnV0aWxzLmNhbGN1bGF0ZVdpZHRoKHRoaXMuc2l6ZXMsIGlucHV0cyl9XHJcbiAgICAgICAgbGluZS1oZWlnaHQ6IHVuc2V0O1xyXG4gICAgICAgICYuZm9ybS1maWVsZC1zaG91bGQtZmxvYXQge1xyXG4gICAgICAgICAgbGFiZWwge1xyXG4gICAgICAgICAgICBjb2xvcjogYmxhY2s7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcblxyXG4gICAgICBpbWcge1xyXG4gICAgICAgIHdpZHRoOiAyMHB4O1xyXG4gICAgICAgIGhlaWdodDogMjBweDtcclxuICAgICAgfVxyXG5cclxuICAgICAgLm1hdC1mb3JtLWZpZWxkLXdyYXBwZXIge1xyXG4gICAgICB9XHJcbiAgICAgIC5tYXQtZGF0ZXBpY2tlci10b2dnbGUtZGVmYXVsdC1pY29uIHtcclxuICAgICAgICB3aWR0aDogMjBweCAhaW1wb3J0YW50O1xyXG4gICAgICAgIGhlaWdodDogMjBweDtcclxuICAgICAgfVxyXG4gICAgICAubWF0LWZvcm0tZmllbGQtaW5maXgge1xyXG4gICAgICB9XHJcbiAgICAgIC5tYXQtZm9ybS1maWVsZC1pbmZpeCAubWF0LWZvcm0tZmllbGQtbGFiZWwtd3JhcHBlciB7XHJcbiAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICAubWF0LWZvcm0tZmllbGQtbGFiZWwge1xyXG4gICAgICAgICAgZmxleC1kaXJlY3Rpb246IHJvdy1yZXZlcnNlO1xyXG4gICAgICAgICAganVzdGlmeS1jb250ZW50OiBmbGV4LWVuZDtcclxuICAgICAgICAgIGRpc3BsYXk6IGZsZXggIWltcG9ydGFudDtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIC5keGMtZGF0ZS1kYXRlLXBhbmVsIHtcclxuICAgICAgICBwYWRkaW5nOiAyMHB4O1xyXG4gICAgICAgIGhlaWdodDogMzE0cHg7XHJcbiAgICAgICAgd2lkdGg6IDI1NnB4O1xyXG5cclxuICAgICAgICAubWF0LWNhbGVuZGFyLWNvbnRlbnQge1xyXG4gICAgICAgICAgaGVpZ2h0OiA4OCU7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIC5tYXQtY2FsZW5kYXItdGFibGUge1xyXG4gICAgICAgICAgaGVpZ2h0OiAxMDAlO1xyXG4gICAgICAgIH1cclxuICAgICAgICAubWF0LWNhbGVuZGFyLWhlYWRlciB7XHJcbiAgICAgICAgICBjb2xvcjogYmxhY2s7XHJcbiAgICAgICAgICBwYWRkaW5nOiAwcHg7XHJcbiAgICAgICAgICAubWF0LWNhbGVuZGFyLWNvbnRyb2xzIHtcclxuICAgICAgICAgICAgbWFyZ2luOiAwcHg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICAubWF0LWNhbGVuZGFyLWFycm93IHtcclxuICAgICAgICAgICAgbWFyZ2luLWxlZnQ6IDhweDtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgICAgZGl2Lm1hdC1jYWxlbmRhci1ib2R5LXNlbGVjdGVkIHtcclxuICAgICAgICAgIGJvcmRlci1jb2xvcjogdmFyKC0tYmxhY2spO1xyXG4gICAgICAgICAgYmFja2dyb3VuZDogdmFyKC0tYmxhY2spO1xyXG4gICAgICAgICAgY29sb3I6IHZhcigtLXllbGxvdyk7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIG1hdC1tb250aC12aWV3IC5tYXQtY2FsZW5kYXItYm9keS1jZWxsLWNvbnRlbnQge1xyXG4gICAgICAgICAgd2lkdGg6IDI4cHg7XHJcbiAgICAgICAgICBoZWlnaHQ6IDI4cHg7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIHRkOm5vdCgubWF0LWNhbGVuZGFyLWJvZHktZGlzYWJsZWQpIC5tYXQtY2FsZW5kYXItYm9keS1jZWxsLWNvbnRlbnQge1xyXG4gICAgICAgICAgJjpob3ZlciB7XHJcbiAgICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLWxpZ2h0R3JleSkgIWltcG9ydGFudDtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIG1hdC1tdWx0aS15ZWFyLXZpZXcgLm1hdC1jYWxlbmRhci1ib2R5LWNlbGwtY29udGVudCxcclxuICAgICAgICAgIG1hdC15ZWFyLXZpZXcgLm1hdC1jYWxlbmRhci1ib2R5LWNlbGwtY29udGVudCB7XHJcbiAgICAgICAgICAgIHdpZHRoOiA1NXB4O1xyXG4gICAgICAgICAgICBoZWlnaHQ6IDMzcHg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICAubWF0LWNhbGVuZGFyLXBlcmlvZC1idXR0b24ge1xyXG4gICAgICAgICAgICBwYWRkaW5nOiAwcHg7XHJcbiAgICAgICAgICAgIGhlaWdodDogMzRweDtcclxuICAgICAgICAgICAgd2lkdGg6IDk0cHg7XHJcbiAgICAgICAgICAgICY6aG92ZXIge1xyXG4gICAgICAgICAgICAgIGJhY2tncm91bmQ6ICMwMDAwMDAxMjtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcbn1cclxuLyoqIEVycm9yIHdoZW4gaW52YWxpZCBjb250cm9sIGlzIGRpcnR5LCB0b3VjaGVkLCBvciBzdWJtaXR0ZWQuICovXHJcbmNsYXNzIEludmFsaWRTdGF0ZU1hdGNoZXIgaW1wbGVtZW50cyBFcnJvclN0YXRlTWF0Y2hlciB7XHJcbiAgcHJpdmF0ZSBpbnZhbGlkID0gZmFsc2U7XHJcbiAgaXNFcnJvclN0YXRlKCk6IGJvb2xlYW4ge1xyXG4gICAgcmV0dXJuIHRoaXMuaW52YWxpZDtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBzZXRJbnZhbGlkKGludmFsaWQ6IGJvb2xlYW4pOiB2b2lkIHtcclxuICAgIHRoaXMuaW52YWxpZCA9IGludmFsaWQ7XHJcbiAgfVxyXG59XHJcbiJdfQ==