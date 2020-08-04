/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-date/dxc-date.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Component, Input, Output, EventEmitter, HostBinding, ViewChild, } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import * as momentImported from "moment";
import { MatCalendar } from '@angular/material/datepicker';
import { MdePopoverTrigger } from '@material-extended/mde';
/** @type {?} */
var moment = momentImported;
var DxcDateComponent = /** @class */ (function () {
    function DxcDateComponent(utils) {
        this.utils = utils;
        this.format = 'dd-MM-yyyy';
        this.theme = 'light';
        this.onInputChange = new EventEmitter();
        this.onBlur = new EventEmitter();
        this.isLight = true;
        this.isDark = false;
        this.isDisabled = false;
        this.defaultInputs = new BehaviorSubject({
            value: null,
            format: "dd-MM-yyyy",
            label: null,
            theme: "light",
            iconSrc: null,
            name: null,
            disabled: false,
            required: false,
            assistiveText: null,
            invalid: false,
            disableRipple: false,
            margin: null,
            size: "medium"
        });
        this._sizes = ['medium', 'large', 'fillParent'];
        this._isOpenClicked = false;
        this._isCalendarOpened = false;
        this._isSelectingDate = false;
    }
    /**
     * @private
     * @return {?}
     */
    DxcDateComponent.prototype.calculateComponentValues = /**
     * @private
     * @return {?}
     */
    function () {
        var _this = this;
        this.size = this.size ? this._sizes.find((/**
         * @param {?} item
         * @return {?}
         */
        function (item) { return item === _this.size; })) : 'medium';
        this.popOverOffsetX = this.size === 'fillParent' ? null : '130';
        this.isDisabled = this.disabled;
        this.format = this.format ? this.format : this.defaultInputs.getValue().format;
        this.renderedValue = this.value;
        this.dateValue = this.getMomentValue(this.renderedValue, this.format);
        this.calendarIconSrc = this.theme === 'light' ? "../../assets/calendar.svg" : "../../assets/calendar_dark.svg";
    };
    /**
     * @return {?}
     */
    DxcDateComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.calculateComponentValues();
        this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        this.calendarDynamicStyle = "" + this.getCalendarContentStyle();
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
        this.calculateComponentValues();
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
        this.calendarDynamicStyle = "" + this.getCalendarContentStyle();
    };
    /**
     * @param {?} value
     * @return {?}
     */
    DxcDateComponent.prototype.onInputChangeHandler = /**
     * @param {?} value
     * @return {?}
     */
    function (value) {
        if (this._isCalendarOpened)
            this.closeCalendar();
        /** @type {?} */
        var _dateValue = this.getMomentValue(value, this.format);
        /** @type {?} */
        var _dateReturn = {
            stringValue: value,
            dateValue: _dateValue.isValid() ? _dateValue.toDate() : null
        };
        this.onInputChange.emit(_dateReturn);
        if (!this.value) {
            this.renderedValue = value;
            this.dateValue = _dateValue;
        }
    };
    /**
     * @param {?} value
     * @return {?}
     */
    DxcDateComponent.prototype.onSelectedChangeHandler = /**
     * @param {?} value
     * @return {?}
     */
    function (value) {
        /** @type {?} */
        var _stringValue = this.getDateStringValue(value, this.format);
        /** @type {?} */
        var _dateReturn = {
            stringValue: _stringValue,
            dateValue: value.isValid() ? value.toDate() : null
        };
        this.onInputChange.emit(_dateReturn);
        if (!this.value) {
            this.dateValue = value;
            this.renderedValue = _stringValue;
        }
        this.closeCalendar();
    };
    /**
     * @param {?} value
     * @return {?}
     */
    DxcDateComponent.prototype.onBlurHandler = /**
     * @param {?} value
     * @return {?}
     */
    function (value) {
        this.onBlur.emit(value);
    };
    /**
     * @return {?}
     */
    DxcDateComponent.prototype.onClickOutsideHandler = /**
     * @return {?}
     */
    function () {
        if (this._isCalendarOpened) {
            if (!this._isOpenClicked && !this._isSelectingDate) {
                this.closeCalendar();
            }
            else {
                this._isOpenClicked = false;
                this._isSelectingDate = false;
            }
        }
    };
    /**
     * @param {?} event
     * @return {?}
     */
    DxcDateComponent.prototype.openCalendar = /**
     * @param {?} event
     * @return {?}
     */
    function (event) {
        this._dxcCalendar.activeDate = this.dateValue.isValid() ? this.dateValue : moment();
        this._dxcCalendar.currentView = 'month';
        this._dxcTrigger.openPopover();
        this.resetCalendarState(true);
    };
    /**
     * @return {?}
     */
    DxcDateComponent.prototype.closeCalendar = /**
     * @return {?}
     */
    function () {
        this._dxcTrigger.closePopover();
        this.resetCalendarState();
    };
    /**
     * @return {?}
     */
    DxcDateComponent.prototype.onSelectingDateHandler = /**
     * @return {?}
     */
    function () {
        this._isSelectingDate = true;
    };
    /**
     * @private
     * @param {?=} value
     * @return {?}
     */
    DxcDateComponent.prototype.resetCalendarState = /**
     * @private
     * @param {?=} value
     * @return {?}
     */
    function (value) {
        if (value === void 0) { value = false; }
        this._isOpenClicked = this._isCalendarOpened = this._isSelectingDate = value;
    };
    /**
     * @private
     * @param {?} value
     * @param {?} format
     * @return {?}
     */
    DxcDateComponent.prototype.getMomentValue = /**
     * @private
     * @param {?} value
     * @param {?} format
     * @return {?}
     */
    function (value, format) {
        return moment(value, format.toUpperCase(), true);
    };
    /**
     * @private
     * @param {?} value
     * @param {?} format
     * @return {?}
     */
    DxcDateComponent.prototype.getDateStringValue = /**
     * @private
     * @param {?} value
     * @param {?} format
     * @return {?}
     */
    function (value, format) {
        return value.format(format.toUpperCase());
    };
    /**
     * @return {?}
     */
    DxcDateComponent.prototype.getCalendarContentStyle = /**
     * @return {?}
     */
    function () {
        return css(templateObject_1 || (templateObject_1 = tslib_1.__makeTemplateObject(["\n      width: 297px;\n      background: white;\n\n      .mat-calendar {\n        width: 100%;\n      }\n      .mat-calendar-content {\n        height: 88%;\n      }\n      .mat-calendar-table {\n        height: 100%;\n      }\n      .mat-calendar-header {\n        color: black;\n        padding: 0px;\n        margin-bottom: 5px;\n        .mat-calendar-controls {\n          margin: 0px;\n        }\n        .mat-calendar-arrow {\n          margin-left: 8px;\n        }\n      }\n      .mat-calendar-table-header th {\n        font-size: 12px;\n      }\n\n      .mat-calendar-period-button {\n        font-size: 16px;\n      }\n      .mat-calendar-body-selected {\n        border-color: var(--black, black);\n        background-color: var(--black, black);\n        color: var(--yellow, yellow);\n        &:hover {\n          background-color: var(--black, black)\n        }\n        &.mat-calendar-body-today {\n          border: none;\n          box-shadow: none;\n        }\n      }\n      mat-month-view .mat-calendar-body-cell-content {\n        width: 28px;\n        height: 28px;\n      }\n      td:not(.mat-calendar-body-disabled) .mat-calendar-body-cell-content {\n        &:not(.mat-calendar-body-selected):hover {\n          background-color: var(--lightGrey, #D9D9D9) !important;\n        }\n        mat-multi-year-view .mat-calendar-body-cell-content,\n        mat-year-view .mat-calendar-body-cell-content {\n          width: 55px;\n          height: 33px;\n        }\n        .mat-calendar-period-button {\n          padding: 0px;\n          height: 34px;\n          width: 94px;\n          &:hover {\n            background: #00000012;\n          }\n        }\n      }\n     "], ["\n      width: 297px;\n      background: white;\n\n      .mat-calendar {\n        width: 100%;\n      }\n      .mat-calendar-content {\n        height: 88%;\n      }\n      .mat-calendar-table {\n        height: 100%;\n      }\n      .mat-calendar-header {\n        color: black;\n        padding: 0px;\n        margin-bottom: 5px;\n        .mat-calendar-controls {\n          margin: 0px;\n        }\n        .mat-calendar-arrow {\n          margin-left: 8px;\n        }\n      }\n      .mat-calendar-table-header th {\n        font-size: 12px;\n      }\n\n      .mat-calendar-period-button {\n        font-size: 16px;\n      }\n      .mat-calendar-body-selected {\n        border-color: var(--black, black);\n        background-color: var(--black, black);\n        color: var(--yellow, yellow);\n        &:hover {\n          background-color: var(--black, black)\n        }\n        &.mat-calendar-body-today {\n          border: none;\n          box-shadow: none;\n        }\n      }\n      mat-month-view .mat-calendar-body-cell-content {\n        width: 28px;\n        height: 28px;\n      }\n      td:not(.mat-calendar-body-disabled) .mat-calendar-body-cell-content {\n        &:not(.mat-calendar-body-selected):hover {\n          background-color: var(--lightGrey, #D9D9D9) !important;\n        }\n        mat-multi-year-view .mat-calendar-body-cell-content,\n        mat-year-view .mat-calendar-body-cell-content {\n          width: 55px;\n          height: 33px;\n        }\n        .mat-calendar-period-button {\n          padding: 0px;\n          height: 34px;\n          width: 94px;\n          &:hover {\n            background: #00000012;\n          }\n        }\n      }\n     "])));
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
        return css(templateObject_2 || (templateObject_2 = tslib_1.__makeTemplateObject(["\n      &.disabled {\n        cursor: not-allowed;\n      }\n      .disabled {\n        cursor: not-allowed;\n      }\n    "], ["\n      &.disabled {\n        cursor: not-allowed;\n      }\n      .disabled {\n        cursor: not-allowed;\n      }\n    "])));
    };
    DxcDateComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-date",
                    template: "  <dxc-input-text\r\n    [label]=\"label\"\r\n    [required]=\"required\"\r\n    [value]=\"renderedValue\"\r\n    [invalid]=\"invalid\"\r\n    [assistiveText]=\"assistiveText\"\r\n    [suffixIconSrc]=\"calendarIconSrc\"\r\n    (onChange)=\"onInputChangeHandler($event)\"\r\n    (onBlur)=\"onBlurHandler($event)\"\r\n    (onClickSuffix)=\"openCalendar($event)\"\r\n    [margin]=\"margin\"\r\n    [size]=\"size\"\r\n    [placeholder]=\"format\"\r\n    [mdePopoverTriggerFor]=\"dxcPopover\"\r\n    mdePopoverTriggerOn=\"none\"\r\n    [mdePopoverOffsetX]=\"popOverOffsetX\"\r\n    [mdePopoverPositionX]=\"'before'\"\r\n  ></dxc-input-text>\r\n\r\n  <mde-popover #dxcPopover=\"mdePopover\" [mdePopoverOverlapTrigger]=\"false\"\r\n    [mdePopoverCloseOnClick]=\"false\" [mdePopoverArrowWidth]=\"0\" >\r\n    <div [class]=\"calendarDynamicStyle\">\r\n      <dxc-box theme size=\"fillParent\" padding=\"xsmall\" >\r\n        <mat-calendar #dxcCalendar\r\n          [selected]=\"dateValue\"\r\n          (selectedChange)=\"onSelectedChangeHandler($event)\"\r\n          (yearSelected)=\"onSelectingDateHandler()\"\r\n          (monthSelected)=\"onSelectingDateHandler()\"\r\n          (clickOutside)=\"onClickOutsideHandler()\"\r\n          >\r\n        </mat-calendar>\r\n      </dxc-box>\r\n    </div>\r\n  </mde-popover>\r\n",
                    providers: [CssUtils],
                    styles: [":host.dxc-light ::ng-deep .mat-form-field-infix .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-hint{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-empty mat-label{color:var(--darkGrey,#666)}:host.dxc-light ::ng-deep .mat-form-field-invalid.mat-focused .mat-form-field-empty mat-label{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep label.mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--black,#000)}:host.dxc-light ::ng-deep .mat-icon-button:hover .mat-button-ripple{background-color:var(--darkGrey,#666);opacity:.25}:host.dxc-light .mat-form-field.disabled{opacity:.3;pointer-events:none}", ":host.dxc-dark .mat-hint,:host.dxc-dark mat-form-field:not(.mat-form-field-invalid),:host.dxc-dark mat-label{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark input{caret-color:var(--white,#fff);color:var(--white,#fff)}:host.dxc-dark input::-webkit-input-placeholder{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark input::-moz-placeholder{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark input:-ms-input-placeholder{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark input::-ms-input-placeholder{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark input::placeholder{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark .mat-focused .mat-form-field-empty mat-label{color:var(--white,#fff)}:host.dxc-dark label.mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--white,#fff)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-prefix span,:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-suffix span{color:var(--yellow,#ffed00)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-ripple{background-color:var(--white,#fff)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-underline{background-color:var(--white,#fff)}:host.dxc-dark .mat-form-field.disabled{pointer-events:none}:host.dxc-dark .mat-form-field.disabled .mat-form-field-suffix{opacity:.3}:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-form-field-label-wrapper label mat-label,:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-hint,:host.dxc-dark .mat-form-field.disabled ::ng-deep input{color:var(--darkGrey,#666)}:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-form-field-ripple,:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-form-field-underline{background-color:var(--darkGrey,#666)}:host.dxc-dark ::ng-deep .mat-form-field-infix .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-focused .mat-form-field-empty mat-label{color:var(--white,#fff)}:host.dxc-dark ::ng-deep label.mat-form-field-label.mat-form-field-empty{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark ::ng-deep label.mat-form-field-label:not(.mat-form-field-empty){color:var(--white,#fff)}:host.dxc-dark ::ng-deep .mat-icon-button:hover .mat-button-ripple{background-color:var(--white,#fff);opacity:.25}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-ripple{background-color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-hint{color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-empty mat-label{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid.mat-focused .mat-form-field-empty mat-label{color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-underline{background-color:var(--lightRed,#ff6161)}"]
                }] }
    ];
    /** @nocollapse */
    DxcDateComponent.ctorParameters = function () { return [
        { type: CssUtils }
    ]; };
    DxcDateComponent.propDecorators = {
        value: [{ type: Input }],
        format: [{ type: Input }],
        label: [{ type: Input }],
        theme: [{ type: Input }],
        iconSrc: [{ type: Input }],
        name: [{ type: Input }],
        disabled: [{ type: Input }],
        required: [{ type: Input }],
        assistiveText: [{ type: Input }],
        invalid: [{ type: Input }],
        disableRipple: [{ type: Input }],
        margin: [{ type: Input }],
        size: [{ type: Input }],
        onInputChange: [{ type: Output }],
        onBlur: [{ type: Output }],
        className: [{ type: HostBinding, args: ["class",] }],
        isLight: [{ type: HostBinding, args: ["class.dxc-light",] }],
        isDark: [{ type: HostBinding, args: ["class.dxc-dark",] }],
        isDisabled: [{ type: HostBinding, args: ["class.disabled",] }],
        _dxcTrigger: [{ type: ViewChild, args: [MdePopoverTrigger, { static: false },] }],
        _dxcCalendar: [{ type: ViewChild, args: ['dxcCalendar', { static: false },] }]
    };
    return DxcDateComponent;
}());
export { DxcDateComponent };
if (false) {
    /** @type {?} */
    DxcDateComponent.prototype.value;
    /** @type {?} */
    DxcDateComponent.prototype.format;
    /** @type {?} */
    DxcDateComponent.prototype.label;
    /** @type {?} */
    DxcDateComponent.prototype.theme;
    /** @type {?} */
    DxcDateComponent.prototype.iconSrc;
    /** @type {?} */
    DxcDateComponent.prototype.name;
    /** @type {?} */
    DxcDateComponent.prototype.disabled;
    /** @type {?} */
    DxcDateComponent.prototype.required;
    /** @type {?} */
    DxcDateComponent.prototype.assistiveText;
    /** @type {?} */
    DxcDateComponent.prototype.invalid;
    /** @type {?} */
    DxcDateComponent.prototype.disableRipple;
    /** @type {?} */
    DxcDateComponent.prototype.margin;
    /** @type {?} */
    DxcDateComponent.prototype.size;
    /** @type {?} */
    DxcDateComponent.prototype.onInputChange;
    /** @type {?} */
    DxcDateComponent.prototype.onBlur;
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
    DxcDateComponent.prototype.renderedValue;
    /** @type {?} */
    DxcDateComponent.prototype.dateValue;
    /** @type {?} */
    DxcDateComponent.prototype.calendarIconSrc;
    /** @type {?} */
    DxcDateComponent.prototype.popOverOffsetX;
    /** @type {?} */
    DxcDateComponent.prototype.calendarDynamicStyle;
    /** @type {?} */
    DxcDateComponent.prototype._dxcTrigger;
    /** @type {?} */
    DxcDateComponent.prototype._dxcCalendar;
    /**
     * @type {?}
     * @private
     */
    DxcDateComponent.prototype._sizes;
    /**
     * @type {?}
     * @private
     */
    DxcDateComponent.prototype._isOpenClicked;
    /**
     * @type {?}
     * @private
     */
    DxcDateComponent.prototype._isCalendarOpened;
    /**
     * @type {?}
     * @private
     */
    DxcDateComponent.prototype._isSelectingDate;
    /**
     * @type {?}
     * @private
     */
    DxcDateComponent.prototype.utils;
}
var templateObject_1, templateObject_2;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWRhdGUuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLWRhdGUvZHhjLWRhdGUuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBRVQsS0FBSyxFQUNMLE1BQU0sRUFDTixZQUFZLEVBQ1osV0FBVyxFQUVYLFNBQVMsR0FFVixNQUFNLGVBQWUsQ0FBQztBQUV2QixPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQzlCLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUVwQyxPQUFPLEtBQUssY0FBYyxNQUFNLFFBQVEsQ0FBQztBQUN6QyxPQUFPLEVBQUUsV0FBVyxFQUFFLE1BQU0sOEJBQThCLENBQUM7QUFFM0QsT0FBTyxFQUFFLGlCQUFpQixFQUFFLE1BQU0sd0JBQXdCLENBQUM7O0lBQ3JELE1BQU0sR0FBRyxjQUFjO0FBRTdCO0lBaUVFLDBCQUFvQixLQUFlO1FBQWYsVUFBSyxHQUFMLEtBQUssQ0FBVTtRQXJEMUIsV0FBTSxHQUFXLFlBQVksQ0FBQztRQUU5QixVQUFLLEdBQVcsT0FBTyxDQUFDO1FBV2hCLGtCQUFhLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7UUFDM0QsV0FBTSxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBR3JDLFlBQU8sR0FBWSxJQUFJLENBQUM7UUFDekIsV0FBTSxHQUFZLEtBQUssQ0FBQztRQUN4QixlQUFVLEdBQVksS0FBSyxDQUFDO1FBRTNELGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsS0FBSyxFQUFFLElBQUk7WUFDWCxNQUFNLEVBQUUsWUFBWTtZQUNwQixLQUFLLEVBQUUsSUFBSTtZQUNYLEtBQUssRUFBRSxPQUFPO1lBQ2QsT0FBTyxFQUFFLElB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QkFDTCxLQUFLO2dDQUNMLEtBQUs7eUJBQ0wsS0FBSzt1QkFDTCxLQUFLO2dDQUVMLE1BQU07eUJBQ04sTUFBTTs0QkFFTixXQUFXLFNBQUMsT0FBTzswQkFDbkIsV0FBVyxTQUFDLGlCQUFpQjt5QkFDN0IsV0FBVyxTQUFDLGdCQUFnQjs2QkFDNUIsV0FBVyxTQUFDLGdCQUFnQjs4QkF5QjVCLFNBQVMsU0FBQyxpQkFBaUIsRUFBRSxFQUFDLE1BQU0sRUFBRSxLQUFLLEVBQUM7K0JBQzVDLFNBQVMsU0FBQyxhQUFhLEVBQUUsRUFBQyxNQUFNLEVBQUUsS0FBSyxFQUFDOztJQXdNM0MsdUJBQUM7Q0FBQSxBQWpRRCxJQWlRQztTQXhQWSxnQkFBZ0I7OztJQUUzQixpQ0FBb0I7O0lBQ3BCLGtDQUF1Qzs7SUFDdkMsaUNBQXVCOztJQUN2QixpQ0FBaUM7O0lBQ2pDLG1DQUF5Qjs7SUFDekIsZ0NBQXNCOztJQUN0QixvQ0FBMkI7O0lBQzNCLG9DQUEyQjs7SUFDM0IseUNBQStCOztJQUMvQixtQ0FBMEI7O0lBQzFCLHlDQUFnQzs7SUFDaEMsa0NBQXFCOztJQUNyQixnQ0FBc0I7O0lBRXRCLHlDQUE0RTs7SUFDNUUsa0NBQXFFOztJQUVyRSxxQ0FBZ0M7O0lBQ2hDLG1DQUF3RDs7SUFDeEQsa0NBQXVEOztJQUN2RCxzQ0FBMkQ7O0lBRTNELHlDQWNHOztJQUVILHlDQUFzQjs7SUFDdEIscUNBQWtCOztJQUNsQiwyQ0FBd0I7O0lBQ3hCLDBDQUFvQjs7SUFFcEIsZ0RBQTBCOztJQUUxQix1Q0FBOEU7O0lBQzlFLHdDQUE2RTs7Ozs7SUFFN0Usa0NBQW1EOzs7OztJQUVuRCwwQ0FBd0M7Ozs7O0lBQ3hDLDZDQUEyQzs7Ozs7SUFDM0MsNENBQTBDOzs7OztJQUU5QixpQ0FBdUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBPbkNoYW5nZXMsXHJcbiAgSW5wdXQsXHJcbiAgT3V0cHV0LFxyXG4gIEV2ZW50RW1pdHRlcixcclxuICBIb3N0QmluZGluZyxcclxuICBPbkluaXQsXHJcbiAgVmlld0NoaWxkLFxyXG4gIFNpbXBsZUNoYW5nZXMsXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuXHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gXCJyeGpzXCI7XHJcbmltcG9ydCB7IENzc1V0aWxzIH0gZnJvbSBcIi4uL3V0aWxzXCI7XHJcblxyXG5pbXBvcnQgKiBhcyBtb21lbnRJbXBvcnRlZCBmcm9tIFwibW9tZW50XCI7XHJcbmltcG9ydCB7IE1hdENhbGVuZGFyIH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwvZGF0ZXBpY2tlcic7XHJcbmltcG9ydCB7IE1vbWVudCB9IGZyb20gJ21vbWVudCc7XHJcbmltcG9ydCB7IE1kZVBvcG92ZXJUcmlnZ2VyIH0gZnJvbSAnQG1hdGVyaWFsLWV4dGVuZGVkL21kZSc7XHJcbmNvbnN0IG1vbWVudCA9IG1vbWVudEltcG9ydGVkO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLWRhdGVcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy1kYXRlLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgc3R5bGVVcmxzOiBbXHJcbiAgICBcIi4vZHhjLWxpZ2h0LWRhdGUuc2Nzc1wiLFxyXG4gICAgXCIuL2R4Yy1kYXJrLWRhdGUuc2Nzc1wiXHJcbiAgXSxcclxuICBwcm92aWRlcnM6IFtDc3NVdGlsc11cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y0RhdGVDb21wb25lbnQgaW1wbGVtZW50cyBPbkNoYW5nZXMsIE9uSW5pdCB7XHJcblxyXG4gIEBJbnB1dCgpIHZhbHVlOiBhbnk7XHJcbiAgQElucHV0KCkgZm9ybWF0OiBzdHJpbmcgPSAnZGQtTU0teXl5eSc7XHJcbiAgQElucHV0KCkgbGFiZWw6IHN0cmluZztcclxuICBASW5wdXQoKSB0aGVtZTogc3RyaW5nID0gJ2xpZ2h0JztcclxuICBASW5wdXQoKSBpY29uU3JjOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgbmFtZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVkOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIHJlcXVpcmVkOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIGFzc2lzdGl2ZVRleHQ6IHN0cmluZztcclxuICBASW5wdXQoKSBpbnZhbGlkOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVSaXBwbGU6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgbWFyZ2luOiBhbnk7XHJcbiAgQElucHV0KCkgc2l6ZTogc3RyaW5nO1xyXG5cclxuICBAT3V0cHV0KCkgcHVibGljIG9uSW5wdXRDaGFuZ2U6IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIHB1YmxpYyBvbkJsdXI6IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcblxyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5keGMtbGlnaHRcIikgaXNMaWdodDogYm9vbGVhbiA9IHRydWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuZHhjLWRhcmtcIikgaXNEYXJrOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuZGlzYWJsZWRcIikgaXNEaXNhYmxlZDogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIHZhbHVlOiBudWxsLFxyXG4gICAgZm9ybWF0OiBcImRkLU1NLXl5eXlcIixcclxuICAgIGxhYmVsOiBudWxsLFxyXG4gICAgdGhlbWU6IFwibGlnaHRcIixcclxuICAgIGljb25TcmM6IG51bGwsXHJcbiAgICBuYW1lOiBudWxsLFxyXG4gICAgZGlzYWJsZWQ6IGZhbHNlLFxyXG4gICAgcmVxdWlyZWQ6IGZhbHNlLFxyXG4gICAgYXNzaXN0aXZlVGV4dDogbnVsbCxcclxuICAgIGludmFsaWQ6IGZhbHNlLFxyXG4gICAgZGlzYWJsZVJpcHBsZTogZmFsc2UsXHJcbiAgICBtYXJnaW46IG51bGwsXHJcbiAgICBzaXplOiBcIm1lZGl1bVwiXHJcbiAgfSk7XHJcblxyXG4gIHJlbmRlcmVkVmFsdWU6IHN0cmluZztcclxuICBkYXRlVmFsdWU6IE1vbWVudDtcclxuICBjYWxlbmRhckljb25TcmM6IHN0cmluZztcclxuICBwb3BPdmVyT2Zmc2V0WDogYW55O1xyXG5cclxuICBjYWxlbmRhckR5bmFtaWNTdHlsZTogYW55O1xyXG5cclxuICBAVmlld0NoaWxkKE1kZVBvcG92ZXJUcmlnZ2VyLCB7c3RhdGljOiBmYWxzZX0pIF9keGNUcmlnZ2VyOiBNZGVQb3BvdmVyVHJpZ2dlcjtcclxuICBAVmlld0NoaWxkKCdkeGNDYWxlbmRhcicsIHtzdGF0aWM6IGZhbHNlfSkgX2R4Y0NhbGVuZGFyOiBNYXRDYWxlbmRhcjxNb21lbnQ+O1xyXG5cclxuICBwcml2YXRlIF9zaXplcyA9IFsnbWVkaXVtJywgJ2xhcmdlJywgJ2ZpbGxQYXJlbnQnXTtcclxuXHJcbiAgcHJpdmF0ZSBfaXNPcGVuQ2xpY2tlZDogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIHByaXZhdGUgX2lzQ2FsZW5kYXJPcGVuZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBwcml2YXRlIF9pc1NlbGVjdGluZ0RhdGU6IGJvb2xlYW4gPSBmYWxzZTtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSB1dGlsczogQ3NzVXRpbHMpIHt9XHJcblxyXG4gIHByaXZhdGUgY2FsY3VsYXRlQ29tcG9uZW50VmFsdWVzKCk6IHZvaWQge1xyXG4gICAgdGhpcy5zaXplID0gdGhpcy5zaXplID8gdGhpcy5fc2l6ZXMuZmluZChpdGVtID0+IGl0ZW09PT10aGlzLnNpemUpIDogJ21lZGl1bSc7XHJcbiAgICB0aGlzLnBvcE92ZXJPZmZzZXRYID0gdGhpcy5zaXplPT09J2ZpbGxQYXJlbnQnID8gbnVsbCA6ICcxMzAnO1xyXG5cclxuICAgIHRoaXMuaXNEaXNhYmxlZCA9IHRoaXMuZGlzYWJsZWQ7XHJcbiAgICB0aGlzLmZvcm1hdCA9IHRoaXMuZm9ybWF0ID8gdGhpcy5mb3JtYXQgOiB0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKS5mb3JtYXQ7XHJcblxyXG4gICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gdGhpcy52YWx1ZTtcclxuICAgIHRoaXMuZGF0ZVZhbHVlID0gdGhpcy5nZXRNb21lbnRWYWx1ZSh0aGlzLnJlbmRlcmVkVmFsdWUsIHRoaXMuZm9ybWF0KTtcclxuICAgIHRoaXMuY2FsZW5kYXJJY29uU3JjID0gIHRoaXMudGhlbWUgPT09ICdsaWdodCcgPyBcIi4uLy4uL2Fzc2V0cy9jYWxlbmRhci5zdmdcIiA6IFwiLi4vLi4vYXNzZXRzL2NhbGVuZGFyX2Rhcmsuc3ZnXCI7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkluaXQoKTogdm9pZCB7XHJcbiAgICB0aGlzLmNhbGN1bGF0ZUNvbXBvbmVudFZhbHVlcygpO1xyXG5cclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgICB0aGlzLmNhbGVuZGFyRHluYW1pY1N0eWxlID0gYCR7dGhpcy5nZXRDYWxlbmRhckNvbnRlbnRTdHlsZSgpfWA7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgaWYgKHRoaXMudGhlbWUgPT09IFwiZGFya1wiKSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IGZhbHNlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IHRydWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSB0cnVlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IGZhbHNlO1xyXG4gICAgfVxyXG5cclxuICAgIHRoaXMuY2FsY3VsYXRlQ29tcG9uZW50VmFsdWVzKCk7XHJcblxyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcblxyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICAgIHRoaXMuY2FsZW5kYXJEeW5hbWljU3R5bGUgPSBgJHt0aGlzLmdldENhbGVuZGFyQ29udGVudFN0eWxlKCl9YDtcclxuICB9XHJcblxyXG4gIG9uSW5wdXRDaGFuZ2VIYW5kbGVyKHZhbHVlOiBzdHJpbmcpe1xyXG4gICAgaWYgKHRoaXMuX2lzQ2FsZW5kYXJPcGVuZWQpIHRoaXMuY2xvc2VDYWxlbmRhcigpO1xyXG4gICAgbGV0IF9kYXRlVmFsdWUgPSB0aGlzLmdldE1vbWVudFZhbHVlKHZhbHVlLCB0aGlzLmZvcm1hdCk7XHJcbiAgICBsZXQgX2RhdGVSZXR1cm4gPSB7XHJcbiAgICAgIHN0cmluZ1ZhbHVlOiB2YWx1ZSxcclxuICAgICAgZGF0ZVZhbHVlOiBfZGF0ZVZhbHVlLmlzVmFsaWQoKSA/IF9kYXRlVmFsdWUudG9EYXRlKCkgOiBudWxsXHJcbiAgICB9XHJcbiAgICB0aGlzLm9uSW5wdXRDaGFuZ2UuZW1pdChfZGF0ZVJldHVybik7XHJcblxyXG4gICAgaWYgKCF0aGlzLnZhbHVlKSB7XHJcbiAgICAgIHRoaXMucmVuZGVyZWRWYWx1ZSA9IHZhbHVlO1xyXG4gICAgICB0aGlzLmRhdGVWYWx1ZSA9IF9kYXRlVmFsdWU7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBvblNlbGVjdGVkQ2hhbmdlSGFuZGxlcih2YWx1ZTogTW9tZW50KSB7XHJcbiAgICBsZXQgX3N0cmluZ1ZhbHVlID0gdGhpcy5nZXREYXRlU3RyaW5nVmFsdWUodmFsdWUsIHRoaXMuZm9ybWF0KTtcclxuICAgIGxldCBfZGF0ZVJldHVybiA9IHtcclxuICAgICAgc3RyaW5nVmFsdWU6IF9zdHJpbmdWYWx1ZSxcclxuICAgICAgZGF0ZVZhbHVlOiB2YWx1ZS5pc1ZhbGlkKCkgPyB2YWx1ZS50b0RhdGUoKSA6IG51bGxcclxuICAgIH1cclxuICAgIHRoaXMub25JbnB1dENoYW5nZS5lbWl0KF9kYXRlUmV0dXJuKTtcclxuICAgIGlmICghdGhpcy52YWx1ZSkge1xyXG4gICAgICB0aGlzLmRhdGVWYWx1ZSA9IHZhbHVlO1xyXG4gICAgICB0aGlzLnJlbmRlcmVkVmFsdWUgPSBfc3RyaW5nVmFsdWU7XHJcbiAgICB9XHJcbiAgICB0aGlzLmNsb3NlQ2FsZW5kYXIoKTtcclxuICB9XHJcblxyXG4gIG9uQmx1ckhhbmRsZXIodmFsdWU6IHN0cmluZyl7XHJcbiAgICB0aGlzLm9uQmx1ci5lbWl0KHZhbHVlKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkNsaWNrT3V0c2lkZUhhbmRsZXIoKSB7XHJcbiAgICBpZiAodGhpcy5faXNDYWxlbmRhck9wZW5lZCkge1xyXG4gICAgICAgIGlmICghdGhpcy5faXNPcGVuQ2xpY2tlZCAmJiAhdGhpcy5faXNTZWxlY3RpbmdEYXRlKSB7XHJcbiAgICAgICAgdGhpcy5jbG9zZUNhbGVuZGFyKCk7XHJcbiAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgdGhpcy5faXNPcGVuQ2xpY2tlZD1mYWxzZTtcclxuICAgICAgICB0aGlzLl9pc1NlbGVjdGluZ0RhdGU9ZmFsc2U7XHJcbiAgICAgIH1cclxuICAgIH1cclxuICB9XHJcblxyXG4gIHB1YmxpYyBvcGVuQ2FsZW5kYXIoZXZlbnQ6IGFueSkge1xyXG4gICAgdGhpcy5fZHhjQ2FsZW5kYXIuYWN0aXZlRGF0ZSA9IHRoaXMuZGF0ZVZhbHVlLmlzVmFsaWQoKSA/IHRoaXMuZGF0ZVZhbHVlIDogbW9tZW50KCk7XHJcbiAgICB0aGlzLl9keGNDYWxlbmRhci5jdXJyZW50Vmlldz0nbW9udGgnO1xyXG4gICAgdGhpcy5fZHhjVHJpZ2dlci5vcGVuUG9wb3ZlcigpO1xyXG4gICAgdGhpcy5yZXNldENhbGVuZGFyU3RhdGUodHJ1ZSk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgY2xvc2VDYWxlbmRhcigpIHtcclxuICAgIHRoaXMuX2R4Y1RyaWdnZXIuY2xvc2VQb3BvdmVyKCk7XHJcbiAgICB0aGlzLnJlc2V0Q2FsZW5kYXJTdGF0ZSgpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uU2VsZWN0aW5nRGF0ZUhhbmRsZXIoKSB7XHJcbiAgICB0aGlzLl9pc1NlbGVjdGluZ0RhdGU9dHJ1ZTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgcmVzZXRDYWxlbmRhclN0YXRlKHZhbHVlOiBib29sZWFuID0gZmFsc2UpIHtcclxuICAgIHRoaXMuX2lzT3BlbkNsaWNrZWQ9dGhpcy5faXNDYWxlbmRhck9wZW5lZD10aGlzLl9pc1NlbGVjdGluZ0RhdGU9dmFsdWU7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGdldE1vbWVudFZhbHVlKHZhbHVlOnN0cmluZywgZm9ybWF0OnN0cmluZyl7XHJcbiAgICByZXR1cm4gbW9tZW50KHZhbHVlLCBmb3JtYXQudG9VcHBlckNhc2UoKSwgdHJ1ZSk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGdldERhdGVTdHJpbmdWYWx1ZSh2YWx1ZTpNb21lbnQsIGZvcm1hdDpzdHJpbmcpe1xyXG4gICAgcmV0dXJuIHZhbHVlLmZvcm1hdChmb3JtYXQudG9VcHBlckNhc2UoKSk7XHJcbiAgfVxyXG5cclxuICBnZXRDYWxlbmRhckNvbnRlbnRTdHlsZSAoKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICB3aWR0aDogMjk3cHg7XHJcbiAgICAgIGJhY2tncm91bmQ6IHdoaXRlO1xyXG5cclxuICAgICAgLm1hdC1jYWxlbmRhciB7XHJcbiAgICAgICAgd2lkdGg6IDEwMCU7XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1jYWxlbmRhci1jb250ZW50IHtcclxuICAgICAgICBoZWlnaHQ6IDg4JTtcclxuICAgICAgfVxyXG4gICAgICAubWF0LWNhbGVuZGFyLXRhYmxlIHtcclxuICAgICAgICBoZWlnaHQ6IDEwMCU7XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1jYWxlbmRhci1oZWFkZXIge1xyXG4gICAgICAgIGNvbG9yOiBibGFjaztcclxuICAgICAgICBwYWRkaW5nOiAwcHg7XHJcbiAgICAgICAgbWFyZ2luLWJvdHRvbTogNXB4O1xyXG4gICAgICAgIC5tYXQtY2FsZW5kYXItY29udHJvbHMge1xyXG4gICAgICAgICAgbWFyZ2luOiAwcHg7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIC5tYXQtY2FsZW5kYXItYXJyb3cge1xyXG4gICAgICAgICAgbWFyZ2luLWxlZnQ6IDhweDtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1jYWxlbmRhci10YWJsZS1oZWFkZXIgdGgge1xyXG4gICAgICAgIGZvbnQtc2l6ZTogMTJweDtcclxuICAgICAgfVxyXG5cclxuICAgICAgLm1hdC1jYWxlbmRhci1wZXJpb2QtYnV0dG9uIHtcclxuICAgICAgICBmb250LXNpemU6IDE2cHg7XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1jYWxlbmRhci1ib2R5LXNlbGVjdGVkIHtcclxuICAgICAgICBib3JkZXItY29sb3I6IHZhcigtLWJsYWNrLCBibGFjayk7XHJcbiAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tYmxhY2ssIGJsYWNrKTtcclxuICAgICAgICBjb2xvcjogdmFyKC0teWVsbG93LCB5ZWxsb3cpO1xyXG4gICAgICAgICY6aG92ZXIge1xyXG4gICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tYmxhY2ssIGJsYWNrKVxyXG4gICAgICAgIH1cclxuICAgICAgICAmLm1hdC1jYWxlbmRhci1ib2R5LXRvZGF5IHtcclxuICAgICAgICAgIGJvcmRlcjogbm9uZTtcclxuICAgICAgICAgIGJveC1zaGFkb3c6IG5vbmU7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIG1hdC1tb250aC12aWV3IC5tYXQtY2FsZW5kYXItYm9keS1jZWxsLWNvbnRlbnQge1xyXG4gICAgICAgIHdpZHRoOiAyOHB4O1xyXG4gICAgICAgIGhlaWdodDogMjhweDtcclxuICAgICAgfVxyXG4gICAgICB0ZDpub3QoLm1hdC1jYWxlbmRhci1ib2R5LWRpc2FibGVkKSAubWF0LWNhbGVuZGFyLWJvZHktY2VsbC1jb250ZW50IHtcclxuICAgICAgICAmOm5vdCgubWF0LWNhbGVuZGFyLWJvZHktc2VsZWN0ZWQpOmhvdmVyIHtcclxuICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLWxpZ2h0R3JleSwgI0Q5RDlEOSkgIWltcG9ydGFudDtcclxuICAgICAgICB9XHJcbiAgICAgICAgbWF0LW11bHRpLXllYXItdmlldyAubWF0LWNhbGVuZGFyLWJvZHktY2VsbC1jb250ZW50LFxyXG4gICAgICAgIG1hdC15ZWFyLXZpZXcgLm1hdC1jYWxlbmRhci1ib2R5LWNlbGwtY29udGVudCB7XHJcbiAgICAgICAgICB3aWR0aDogNTVweDtcclxuICAgICAgICAgIGhlaWdodDogMzNweDtcclxuICAgICAgICB9XHJcbiAgICAgICAgLm1hdC1jYWxlbmRhci1wZXJpb2QtYnV0dG9uIHtcclxuICAgICAgICAgIHBhZGRpbmc6IDBweDtcclxuICAgICAgICAgIGhlaWdodDogMzRweDtcclxuICAgICAgICAgIHdpZHRoOiA5NHB4O1xyXG4gICAgICAgICAgJjpob3ZlciB7XHJcbiAgICAgICAgICAgIGJhY2tncm91bmQ6ICMwMDAwMDAxMjtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICBgO1xyXG4gIH1cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICAmLmRpc2FibGVkIHtcclxuICAgICAgICBjdXJzb3I6IG5vdC1hbGxvd2VkO1xyXG4gICAgICB9XHJcbiAgICAgIC5kaXNhYmxlZCB7XHJcbiAgICAgICAgY3Vyc29yOiBub3QtYWxsb3dlZDtcclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcbn1cclxuIl19