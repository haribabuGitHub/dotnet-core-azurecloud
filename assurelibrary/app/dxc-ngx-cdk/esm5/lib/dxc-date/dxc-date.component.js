/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-date/dxc-date.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Component, Input, Output, EventEmitter, HostBinding, ViewChild, ElementRef, } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import * as momentImported from "moment";
import { MatCalendar } from '@angular/material/datepicker';
import { MdePopoverTrigger } from '@material-extended/mde';
/** @type {?} */
var moment = momentImported;
var DxcDateComponent = /** @class */ (function () {
    function DxcDateComponent(utils, elem) {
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
        // this.calendarIconSrc =  this.theme === 'light' ? "../../assets/calendar.svg" : "../../assets/calendar_dark.svg";
        this.calendarIconSrc = this.theme === 'light' ? "assets/calendar.svg" : "../../assets/calendar_dark.svg";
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
        var _this = this;
        this._dxcCalendar.activeDate = this.dateValue.isValid() ? this.dateValue : moment();
        this._dxcCalendar.currentView = 'month';
        this._dxcTrigger.openPopover();
        this.resetCalendarState(true);
        setTimeout((/**
         * @return {?}
         */
        function () {
            _this._calendarElemRef['_moveFocusOnNextTick'] = true;
        }), 100);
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
                    template: "  <dxc-input-text\r\n    [label]=\"label\"\r\n    [required]=\"required\"\r\n    [value]=\"renderedValue\"\r\n    [invalid]=\"invalid\"\r\n    [assistiveText]=\"assistiveText\"\r\n    [suffixIconSrc]=\"calendarIconSrc\"\r\n    (onChange)=\"onInputChangeHandler($event)\"\r\n    (onBlur)=\"onBlurHandler($event)\"\r\n    (onClickSuffix)=\"openCalendar($event)\"\r\n    [margin]=\"margin\"\r\n    [size]=\"size\"\r\n    [placeholder]=\"format\"\r\n    [mdePopoverTriggerFor]=\"dxcPopover\"\r\n    mdePopoverTriggerOn=\"none\"\r\n    [mdePopoverOffsetX]=\"popOverOffsetX\"\r\n    [mdePopoverPositionX]=\"'before'\"\r\n\t[arialabelledby]=\"arialabelledby\"\r\n  ></dxc-input-text>\r\n\r\n  <mde-popover #dxcPopover=\"mdePopover\"\r\n  [mdeFocusTrapAutoCaptureEnabled]=\"true\" [mdeFocusTrapEnabled]=\"true\"\r\n  [mdePopoverOverlapTrigger]=\"false\"\r\n    [mdePopoverCloseOnClick]=\"false\" [mdePopoverArrowWidth]=\"0\" >\r\n    <div [class]=\"calendarDynamicStyle\" tabindex=\"0\">\r\n      <dxc-box theme size=\"fillParent\" padding=\"xsmall\" >\r\n        <mat-calendar #dxcCalendar tabindex=\"0\"\r\n          [selected]=\"dateValue\"\r\n          (selectedChange)=\"onSelectedChangeHandler($event)\"\r\n          (yearSelected)=\"onSelectingDateHandler()\"\r\n          (monthSelected)=\"onSelectingDateHandler()\"\r\n          (clickOutside)=\"onClickOutsideHandler()\"\r\n          >\r\n\t\t  <mat-calendar-header>\r\n\t\t\t  <button>TODAY</button>\r\n\t\t\t</mat-calendar-header>\r\n        </mat-calendar>\r\n      </dxc-box>\r\n    </div>\r\n  </mde-popover>\r\n",
                    providers: [CssUtils],
                    styles: [":host.dxc-light ::ng-deep .mat-form-field-infix .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-hint{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-empty mat-label{color:var(--darkGrey,#666)}:host.dxc-light ::ng-deep .mat-form-field-invalid.mat-focused .mat-form-field-empty mat-label{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep label.mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--black,#000)}:host.dxc-light ::ng-deep .mat-icon-button:hover .mat-button-ripple{background-color:var(--darkGrey,#666);opacity:.25}:host.dxc-light .mat-form-field.disabled{opacity:.3;pointer-events:none}", ":host.dxc-dark .mat-hint,:host.dxc-dark mat-form-field:not(.mat-form-field-invalid),:host.dxc-dark mat-label{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark input{caret-color:var(--white,#fff);color:var(--white,#fff)}:host.dxc-dark input::-webkit-input-placeholder{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark input::-moz-placeholder{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark input:-ms-input-placeholder{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark input::-ms-input-placeholder{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark input::placeholder{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark .mat-focused .mat-form-field-empty mat-label{color:var(--white,#fff)}:host.dxc-dark label.mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--white,#fff)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-prefix span,:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-suffix span{color:var(--yellow,#ffed00)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-ripple{background-color:var(--white,#fff)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-underline{background-color:var(--white,#fff)}:host.dxc-dark .mat-form-field.disabled{pointer-events:none}:host.dxc-dark .mat-form-field.disabled .mat-form-field-suffix{opacity:.3}:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-form-field-label-wrapper label mat-label,:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-hint,:host.dxc-dark .mat-form-field.disabled ::ng-deep input{color:var(--darkGrey,#666)}:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-form-field-ripple,:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-form-field-underline{background-color:var(--darkGrey,#666)}:host.dxc-dark ::ng-deep .mat-form-field-infix .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-focused .mat-form-field-empty mat-label{color:var(--white,#fff)}:host.dxc-dark ::ng-deep label.mat-form-field-label.mat-form-field-empty{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark ::ng-deep label.mat-form-field-label:not(.mat-form-field-empty){color:var(--white,#fff)}:host.dxc-dark ::ng-deep .mat-icon-button:hover .mat-button-ripple{background-color:var(--white,#fff);opacity:.25}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-ripple{background-color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-hint{color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-empty mat-label{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid.mat-focused .mat-form-field-empty mat-label{color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-underline{background-color:var(--lightRed,#ff6161)}"]
                }] }
    ];
    /** @nocollapse */
    DxcDateComponent.ctorParameters = function () { return [
        { type: CssUtils },
        { type: ElementRef }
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
        arialabelledby: [{ type: Input }],
        onInputChange: [{ type: Output }],
        onBlur: [{ type: Output }],
        className: [{ type: HostBinding, args: ["class",] }],
        isLight: [{ type: HostBinding, args: ["class.dxc-light",] }],
        isDark: [{ type: HostBinding, args: ["class.dxc-dark",] }],
        isDisabled: [{ type: HostBinding, args: ["class.disabled",] }],
        _dxcTrigger: [{ type: ViewChild, args: [MdePopoverTrigger, { static: false },] }],
        _dxcCalendar: [{ type: ViewChild, args: ['dxcCalendar', { static: false },] }],
        _calendarElemRef: [{ type: ViewChild, args: ['dxcCalendar', { static: false },] }]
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
    DxcDateComponent.prototype.arialabelledby;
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
    /** @type {?} */
    DxcDateComponent.prototype._calendarElemRef;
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWRhdGUuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLWRhdGUvZHhjLWRhdGUuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBRVQsS0FBSyxFQUNMLE1BQU0sRUFDTixZQUFZLEVBQ1osV0FBVyxFQUVYLFNBQVMsRUFFVCxVQUFVLEdBQ1gsTUFBTSxlQUFlLENBQUM7QUFFdkIsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFFcEMsT0FBTyxLQUFLLGNBQWMsTUFBTSxRQUFRLENBQUM7QUFDekMsT0FBTyxFQUFFLFdBQVcsRUFBRSxNQUFNLDhCQUE4QixDQUFDO0FBRTNELE9BQU8sRUFBRSxpQkFBaUIsRUFBRSxNQUFNLHdCQUF3QixDQUFDOztJQUVyRCxNQUFNLEdBQUcsY0FBYztBQUU3QjtJQW1FRSwwQkFBb0IsS0FBZSxFQUFFLElBQWdCO1FBQWpDLFVBQUssR0FBTCxLQUFLLENBQVU7UUF2RDFCLFdBQU0sR0FBVyxZQUFZLENBQUM7UUFFOUIsVUFBSyxHQUFXLE9BQU8sQ0FBQztRQVdoQixrQkFBYSxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBQzNELFdBQU0sR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUdyQyxZQUFPLEdBQVksSUFBSSxDQUFDO1FBQ3pCLFdBQU0sR0FBWSxLQUFLLENBQUM7UUFDeEIsZUFBVSxHQUFZLEtBQUssQ0FBQztRQUUzRCxrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLEtBQUssRUFBRSxJQUFJO1lBQ1gsTUFBTSxFQUFFLFlBQVk7WUFDcEIsS0FBSyxFQUFFLElBQUk7WUFDWCxLQUFLLEVBQUUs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LHVDQUFnRjs7SUFDaEYsd0NBQStFOztJQUMvRSw0Q0FBMEU7Ozs7O0lBRzFFLGtDQUFtRDs7Ozs7SUFFbkQsMENBQXdDOzs7OztJQUN4Qyw2Q0FBMkM7Ozs7O0lBQzNDLDRDQUEwQzs7Ozs7SUFFOUIsaUNBQXVCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgT25DaGFuZ2VzLFxyXG4gIElucHV0LFxyXG4gIE91dHB1dCxcclxuICBFdmVudEVtaXR0ZXIsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgT25Jbml0LFxyXG4gIFZpZXdDaGlsZCxcclxuICBTaW1wbGVDaGFuZ2VzLFxyXG4gIEVsZW1lbnRSZWYsXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuXHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gXCJyeGpzXCI7XHJcbmltcG9ydCB7IENzc1V0aWxzIH0gZnJvbSBcIi4uL3V0aWxzXCI7XHJcblxyXG5pbXBvcnQgKiBhcyBtb21lbnRJbXBvcnRlZCBmcm9tIFwibW9tZW50XCI7XHJcbmltcG9ydCB7IE1hdENhbGVuZGFyIH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwvZGF0ZXBpY2tlcic7XHJcbmltcG9ydCB7IE1vbWVudCB9IGZyb20gJ21vbWVudCc7XHJcbmltcG9ydCB7IE1kZVBvcG92ZXJUcmlnZ2VyIH0gZnJvbSAnQG1hdGVyaWFsLWV4dGVuZGVkL21kZSc7XHJcbmltcG9ydCB7IHRpbWVvdXQgfSBmcm9tICdyeGpzL29wZXJhdG9ycyc7XHJcbmNvbnN0IG1vbWVudCA9IG1vbWVudEltcG9ydGVkO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLWRhdGVcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy1kYXRlLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgc3R5bGVVcmxzOiBbXHJcbiAgICBcIi4vZHhjLWxpZ2h0LWRhdGUuc2Nzc1wiLFxyXG4gICAgXCIuL2R4Yy1kYXJrLWRhdGUuc2Nzc1wiXHJcbiAgXSxcclxuICBwcm92aWRlcnM6IFtDc3NVdGlsc11cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y0RhdGVDb21wb25lbnQgaW1wbGVtZW50cyBPbkNoYW5nZXMsIE9uSW5pdCB7XHJcblxyXG4gIEBJbnB1dCgpIHZhbHVlOiBhbnk7XHJcbiAgQElucHV0KCkgZm9ybWF0OiBzdHJpbmcgPSAnZGQtTU0teXl5eSc7XHJcbiAgQElucHV0KCkgbGFiZWw6IHN0cmluZztcclxuICBASW5wdXQoKSB0aGVtZTogc3RyaW5nID0gJ2xpZ2h0JztcclxuICBASW5wdXQoKSBpY29uU3JjOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgbmFtZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVkOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIHJlcXVpcmVkOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIGFzc2lzdGl2ZVRleHQ6IHN0cmluZztcclxuICBASW5wdXQoKSBpbnZhbGlkOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVSaXBwbGU6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgbWFyZ2luOiBhbnk7XHJcbiAgQElucHV0KCkgc2l6ZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGFyaWFsYWJlbGxlZGJ5OiBzdHJpbmc7XHJcbiAgQE91dHB1dCgpIHB1YmxpYyBvbklucHV0Q2hhbmdlOiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBwdWJsaWMgb25CbHVyOiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICBASG9zdEJpbmRpbmcoXCJjbGFzc1wiKSBjbGFzc05hbWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuZHhjLWxpZ2h0XCIpIGlzTGlnaHQ6IGJvb2xlYW4gPSB0cnVlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmR4Yy1kYXJrXCIpIGlzRGFyazogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmRpc2FibGVkXCIpIGlzRGlzYWJsZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICB2YWx1ZTogbnVsbCxcclxuICAgIGZvcm1hdDogXCJkZC1NTS15eXl5XCIsXHJcbiAgICBsYWJlbDogbnVsbCxcclxuICAgIHRoZW1lOiBcImxpZ2h0XCIsXHJcbiAgICBpY29uU3JjOiBudWxsLFxyXG4gICAgbmFtZTogbnVsbCxcclxuICAgIGRpc2FibGVkOiBmYWxzZSxcclxuICAgIHJlcXVpcmVkOiBmYWxzZSxcclxuICAgIGFzc2lzdGl2ZVRleHQ6IG51bGwsXHJcbiAgICBpbnZhbGlkOiBmYWxzZSxcclxuICAgIGRpc2FibGVSaXBwbGU6IGZhbHNlLFxyXG4gICAgbWFyZ2luOiBudWxsLFxyXG4gICAgc2l6ZTogXCJtZWRpdW1cIlxyXG4gIH0pO1xyXG5cclxuICByZW5kZXJlZFZhbHVlOiBzdHJpbmc7XHJcbiAgZGF0ZVZhbHVlOiBNb21lbnQ7XHJcbiAgY2FsZW5kYXJJY29uU3JjOiBzdHJpbmc7XHJcbiAgcG9wT3Zlck9mZnNldFg6IGFueTtcclxuXHJcbiAgY2FsZW5kYXJEeW5hbWljU3R5bGU6IGFueTtcclxuXHJcbiAgQFZpZXdDaGlsZChNZGVQb3BvdmVyVHJpZ2dlciwgeyBzdGF0aWM6IGZhbHNlIH0pIF9keGNUcmlnZ2VyOiBNZGVQb3BvdmVyVHJpZ2dlcjtcclxuICBAVmlld0NoaWxkKCdkeGNDYWxlbmRhcicsIHsgc3RhdGljOiBmYWxzZSB9KSBfZHhjQ2FsZW5kYXI6IE1hdENhbGVuZGFyPE1vbWVudD47XHJcbiAgQFZpZXdDaGlsZCgnZHhjQ2FsZW5kYXInLCB7IHN0YXRpYzogZmFsc2UgfSkgX2NhbGVuZGFyRWxlbVJlZjogRWxlbWVudFJlZjtcclxuXHJcblxyXG4gIHByaXZhdGUgX3NpemVzID0gWydtZWRpdW0nLCAnbGFyZ2UnLCAnZmlsbFBhcmVudCddO1xyXG5cclxuICBwcml2YXRlIF9pc09wZW5DbGlja2VkOiBib29sZWFuID0gZmFsc2U7XHJcbiAgcHJpdmF0ZSBfaXNDYWxlbmRhck9wZW5lZDogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIHByaXZhdGUgX2lzU2VsZWN0aW5nRGF0ZTogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIHV0aWxzOiBDc3NVdGlscywgZWxlbTogRWxlbWVudFJlZikgeyB9XHJcblxyXG4gIHByaXZhdGUgY2FsY3VsYXRlQ29tcG9uZW50VmFsdWVzKCk6IHZvaWQge1xyXG4gICAgdGhpcy5zaXplID0gdGhpcy5zaXplID8gdGhpcy5fc2l6ZXMuZmluZChpdGVtID0+IGl0ZW0gPT09IHRoaXMuc2l6ZSkgOiAnbWVkaXVtJztcclxuICAgIHRoaXMucG9wT3Zlck9mZnNldFggPSB0aGlzLnNpemUgPT09ICdmaWxsUGFyZW50JyA/IG51bGwgOiAnMTMwJztcclxuXHJcbiAgICB0aGlzLmlzRGlzYWJsZWQgPSB0aGlzLmRpc2FibGVkO1xyXG4gICAgdGhpcy5mb3JtYXQgPSB0aGlzLmZvcm1hdCA/IHRoaXMuZm9ybWF0IDogdGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkuZm9ybWF0O1xyXG5cclxuICAgIHRoaXMucmVuZGVyZWRWYWx1ZSA9IHRoaXMudmFsdWU7XHJcbiAgICB0aGlzLmRhdGVWYWx1ZSA9IHRoaXMuZ2V0TW9tZW50VmFsdWUodGhpcy5yZW5kZXJlZFZhbHVlLCB0aGlzLmZvcm1hdCk7XHJcbiAgICAvLyB0aGlzLmNhbGVuZGFySWNvblNyYyA9ICB0aGlzLnRoZW1lID09PSAnbGlnaHQnID8gXCIuLi8uLi9hc3NldHMvY2FsZW5kYXIuc3ZnXCIgOiBcIi4uLy4uL2Fzc2V0cy9jYWxlbmRhcl9kYXJrLnN2Z1wiO1xyXG4gICAgdGhpcy5jYWxlbmRhckljb25TcmMgPSB0aGlzLnRoZW1lID09PSAnbGlnaHQnID8gXCJhc3NldHMvY2FsZW5kYXIuc3ZnXCIgOiBcIi4uLy4uL2Fzc2V0cy9jYWxlbmRhcl9kYXJrLnN2Z1wiO1xyXG5cclxuXHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkluaXQoKTogdm9pZCB7XHJcbiAgICB0aGlzLmNhbGN1bGF0ZUNvbXBvbmVudFZhbHVlcygpO1xyXG5cclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgICB0aGlzLmNhbGVuZGFyRHluYW1pY1N0eWxlID0gYCR7dGhpcy5nZXRDYWxlbmRhckNvbnRlbnRTdHlsZSgpfWA7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgaWYgKHRoaXMudGhlbWUgPT09IFwiZGFya1wiKSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IGZhbHNlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IHRydWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSB0cnVlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IGZhbHNlO1xyXG4gICAgfVxyXG5cclxuICAgIHRoaXMuY2FsY3VsYXRlQ29tcG9uZW50VmFsdWVzKCk7XHJcblxyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcblxyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICAgIHRoaXMuY2FsZW5kYXJEeW5hbWljU3R5bGUgPSBgJHt0aGlzLmdldENhbGVuZGFyQ29udGVudFN0eWxlKCl9YDtcclxuICB9XHJcblxyXG4gIG9uSW5wdXRDaGFuZ2VIYW5kbGVyKHZhbHVlOiBzdHJpbmcpIHtcclxuICAgIGlmICh0aGlzLl9pc0NhbGVuZGFyT3BlbmVkKSB0aGlzLmNsb3NlQ2FsZW5kYXIoKTtcclxuICAgIGxldCBfZGF0ZVZhbHVlID0gdGhpcy5nZXRNb21lbnRWYWx1ZSh2YWx1ZSwgdGhpcy5mb3JtYXQpO1xyXG4gICAgbGV0IF9kYXRlUmV0dXJuID0ge1xyXG4gICAgICBzdHJpbmdWYWx1ZTogdmFsdWUsXHJcbiAgICAgIGRhdGVWYWx1ZTogX2RhdGVWYWx1ZS5pc1ZhbGlkKCkgPyBfZGF0ZVZhbHVlLnRvRGF0ZSgpIDogbnVsbFxyXG4gICAgfVxyXG4gICAgdGhpcy5vbklucHV0Q2hhbmdlLmVtaXQoX2RhdGVSZXR1cm4pO1xyXG5cclxuICAgIGlmICghdGhpcy52YWx1ZSkge1xyXG4gICAgICB0aGlzLnJlbmRlcmVkVmFsdWUgPSB2YWx1ZTtcclxuICAgICAgdGhpcy5kYXRlVmFsdWUgPSBfZGF0ZVZhbHVlO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgb25TZWxlY3RlZENoYW5nZUhhbmRsZXIodmFsdWU6IE1vbWVudCkge1xyXG4gICAgbGV0IF9zdHJpbmdWYWx1ZSA9IHRoaXMuZ2V0RGF0ZVN0cmluZ1ZhbHVlKHZhbHVlLCB0aGlzLmZvcm1hdCk7XHJcbiAgICBsZXQgX2RhdGVSZXR1cm4gPSB7XHJcbiAgICAgIHN0cmluZ1ZhbHVlOiBfc3RyaW5nVmFsdWUsXHJcbiAgICAgIGRhdGVWYWx1ZTogdmFsdWUuaXNWYWxpZCgpID8gdmFsdWUudG9EYXRlKCkgOiBudWxsXHJcbiAgICB9XHJcbiAgICB0aGlzLm9uSW5wdXRDaGFuZ2UuZW1pdChfZGF0ZVJldHVybik7XHJcbiAgICBpZiAoIXRoaXMudmFsdWUpIHtcclxuICAgICAgdGhpcy5kYXRlVmFsdWUgPSB2YWx1ZTtcclxuICAgICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gX3N0cmluZ1ZhbHVlO1xyXG4gICAgfVxyXG4gICAgdGhpcy5jbG9zZUNhbGVuZGFyKCk7XHJcbiAgfVxyXG5cclxuICBvbkJsdXJIYW5kbGVyKHZhbHVlOiBzdHJpbmcpIHtcclxuICAgIHRoaXMub25CbHVyLmVtaXQodmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uQ2xpY2tPdXRzaWRlSGFuZGxlcigpIHtcclxuICAgIGlmICh0aGlzLl9pc0NhbGVuZGFyT3BlbmVkKSB7XHJcbiAgICAgIGlmICghdGhpcy5faXNPcGVuQ2xpY2tlZCAmJiAhdGhpcy5faXNTZWxlY3RpbmdEYXRlKSB7XHJcbiAgICAgICAgdGhpcy5jbG9zZUNhbGVuZGFyKCk7XHJcbiAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgdGhpcy5faXNPcGVuQ2xpY2tlZCA9IGZhbHNlO1xyXG4gICAgICAgIHRoaXMuX2lzU2VsZWN0aW5nRGF0ZSA9IGZhbHNlO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb3BlbkNhbGVuZGFyKGV2ZW50OiBhbnkpIHtcclxuICAgIHRoaXMuX2R4Y0NhbGVuZGFyLmFjdGl2ZURhdGUgPSB0aGlzLmRhdGVWYWx1ZS5pc1ZhbGlkKCkgPyB0aGlzLmRhdGVWYWx1ZSA6IG1vbWVudCgpO1xyXG4gICAgdGhpcy5fZHhjQ2FsZW5kYXIuY3VycmVudFZpZXcgPSAnbW9udGgnO1xyXG4gICAgdGhpcy5fZHhjVHJpZ2dlci5vcGVuUG9wb3ZlcigpO1xyXG4gICAgdGhpcy5yZXNldENhbGVuZGFyU3RhdGUodHJ1ZSk7XHJcbiAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgdGhpcy5fY2FsZW5kYXJFbGVtUmVmWydfbW92ZUZvY3VzT25OZXh0VGljayddID0gdHJ1ZTsgXHJcbiAgICB9LCAxMDApO1xyXG5cclxuIFxyXG4gIH1cclxuXHJcbiAgcHVibGljIGNsb3NlQ2FsZW5kYXIoKSB7XHJcbiAgICB0aGlzLl9keGNUcmlnZ2VyLmNsb3NlUG9wb3ZlcigpO1xyXG4gICAgdGhpcy5yZXNldENhbGVuZGFyU3RhdGUoKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvblNlbGVjdGluZ0RhdGVIYW5kbGVyKCkge1xyXG4gICAgdGhpcy5faXNTZWxlY3RpbmdEYXRlID0gdHJ1ZTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgcmVzZXRDYWxlbmRhclN0YXRlKHZhbHVlOiBib29sZWFuID0gZmFsc2UpIHtcclxuICAgIHRoaXMuX2lzT3BlbkNsaWNrZWQgPSB0aGlzLl9pc0NhbGVuZGFyT3BlbmVkID0gdGhpcy5faXNTZWxlY3RpbmdEYXRlID0gdmFsdWU7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGdldE1vbWVudFZhbHVlKHZhbHVlOiBzdHJpbmcsIGZvcm1hdDogc3RyaW5nKSB7XHJcbiAgICByZXR1cm4gbW9tZW50KHZhbHVlLCBmb3JtYXQudG9VcHBlckNhc2UoKSwgdHJ1ZSk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGdldERhdGVTdHJpbmdWYWx1ZSh2YWx1ZTogTW9tZW50LCBmb3JtYXQ6IHN0cmluZykge1xyXG4gICAgcmV0dXJuIHZhbHVlLmZvcm1hdChmb3JtYXQudG9VcHBlckNhc2UoKSk7XHJcbiAgfVxyXG5cclxuICBnZXRDYWxlbmRhckNvbnRlbnRTdHlsZSgpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIHdpZHRoOiAyOTdweDtcclxuICAgICAgYmFja2dyb3VuZDogd2hpdGU7XHJcblxyXG4gICAgICAubWF0LWNhbGVuZGFyIHtcclxuICAgICAgICB3aWR0aDogMTAwJTtcclxuICAgICAgfVxyXG4gICAgICAubWF0LWNhbGVuZGFyLWNvbnRlbnQge1xyXG4gICAgICAgIGhlaWdodDogODglO1xyXG4gICAgICB9XHJcbiAgICAgIC5tYXQtY2FsZW5kYXItdGFibGUge1xyXG4gICAgICAgIGhlaWdodDogMTAwJTtcclxuICAgICAgfVxyXG4gICAgICAubWF0LWNhbGVuZGFyLWhlYWRlciB7XHJcbiAgICAgICAgY29sb3I6IGJsYWNrO1xyXG4gICAgICAgIHBhZGRpbmc6IDBweDtcclxuICAgICAgICBtYXJnaW4tYm90dG9tOiA1cHg7XHJcbiAgICAgICAgLm1hdC1jYWxlbmRhci1jb250cm9scyB7XHJcbiAgICAgICAgICBtYXJnaW46IDBweDtcclxuICAgICAgICB9XHJcbiAgICAgICAgLm1hdC1jYWxlbmRhci1hcnJvdyB7XHJcbiAgICAgICAgICBtYXJnaW4tbGVmdDogOHB4O1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICAubWF0LWNhbGVuZGFyLXRhYmxlLWhlYWRlciB0aCB7XHJcbiAgICAgICAgZm9udC1zaXplOiAxMnB4O1xyXG4gICAgICB9XHJcblxyXG4gICAgICAubWF0LWNhbGVuZGFyLXBlcmlvZC1idXR0b24ge1xyXG4gICAgICAgIGZvbnQtc2l6ZTogMTZweDtcclxuICAgICAgfVxyXG4gICAgICAubWF0LWNhbGVuZGFyLWJvZHktc2VsZWN0ZWQge1xyXG4gICAgICAgIGJvcmRlci1jb2xvcjogdmFyKC0tYmxhY2ssIGJsYWNrKTtcclxuICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1ibGFjaywgYmxhY2spO1xyXG4gICAgICAgIGNvbG9yOiB2YXIoLS15ZWxsb3csIHllbGxvdyk7XHJcbiAgICAgICAgJjpob3ZlciB7XHJcbiAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1ibGFjaywgYmxhY2spXHJcbiAgICAgICAgfVxyXG4gICAgICAgICYubWF0LWNhbGVuZGFyLWJvZHktdG9kYXkge1xyXG4gICAgICAgICAgYm9yZGVyOiBub25lO1xyXG4gICAgICAgICAgYm94LXNoYWRvdzogbm9uZTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgbWF0LW1vbnRoLXZpZXcgLm1hdC1jYWxlbmRhci1ib2R5LWNlbGwtY29udGVudCB7XHJcbiAgICAgICAgd2lkdGg6IDI4cHg7XHJcbiAgICAgICAgaGVpZ2h0OiAyOHB4O1xyXG4gICAgICB9XHJcbiAgICAgIHRkOm5vdCgubWF0LWNhbGVuZGFyLWJvZHktZGlzYWJsZWQpIC5tYXQtY2FsZW5kYXItYm9keS1jZWxsLWNvbnRlbnQge1xyXG4gICAgICAgICY6bm90KC5tYXQtY2FsZW5kYXItYm9keS1zZWxlY3RlZCk6aG92ZXIge1xyXG4gICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tbGlnaHRHcmV5LCAjRDlEOUQ5KSAhaW1wb3J0YW50O1xyXG4gICAgICAgIH1cclxuICAgICAgICBtYXQtbXVsdGkteWVhci12aWV3IC5tYXQtY2FsZW5kYXItYm9keS1jZWxsLWNvbnRlbnQsXHJcbiAgICAgICAgbWF0LXllYXItdmlldyAubWF0LWNhbGVuZGFyLWJvZHktY2VsbC1jb250ZW50IHtcclxuICAgICAgICAgIHdpZHRoOiA1NXB4O1xyXG4gICAgICAgICAgaGVpZ2h0OiAzM3B4O1xyXG4gICAgICAgIH1cclxuICAgICAgICAubWF0LWNhbGVuZGFyLXBlcmlvZC1idXR0b24ge1xyXG4gICAgICAgICAgcGFkZGluZzogMHB4O1xyXG4gICAgICAgICAgaGVpZ2h0OiAzNHB4O1xyXG4gICAgICAgICAgd2lkdGg6IDk0cHg7XHJcbiAgICAgICAgICAmOmhvdmVyIHtcclxuICAgICAgICAgICAgYmFja2dyb3VuZDogIzAwMDAwMDEyO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgIGA7XHJcbiAgfVxyXG4gIGdldER5bmFtaWNTdHlsZShpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgICYuZGlzYWJsZWQge1xyXG4gICAgICAgIGN1cnNvcjogbm90LWFsbG93ZWQ7XHJcbiAgICAgIH1cclxuICAgICAgLmRpc2FibGVkIHtcclxuICAgICAgICBjdXJzb3I6IG5vdC1hbGxvd2VkO1xyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxufVxyXG4iXX0=