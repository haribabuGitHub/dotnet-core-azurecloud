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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWRhdGUuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vQGRpYWFzL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy1kYXRlL2R4Yy1kYXRlLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUVULEtBQUssRUFDTCxNQUFNLEVBQ04sWUFBWSxFQUNaLFdBQVcsRUFFWCxTQUFTLEdBRVYsTUFBTSxlQUFlLENBQUM7QUFFdkIsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFFcEMsT0FBTyxLQUFLLGNBQWMsTUFBTSxRQUFRLENBQUM7QUFDekMsT0FBTyxFQUFFLFdBQVcsRUFBRSxNQUFNLDhCQUE4QixDQUFDO0FBRTNELE9BQU8sRUFBRSxpQkFBaUIsRUFBRSxNQUFNLHdCQUF3QixDQUFDOztJQUNyRCxNQUFNLEdBQUcsY0FBYztBQUU3QjtJQWlFRSwwQkFBb0IsS0FBZTtRQUFmLFVBQUssR0FBTCxLQUFLLENBQVU7UUFyRDFCLFdBQU0sR0FBVyxZQUFZLENBQUM7UUFFOUIsVUFBSyxHQUFXLE9BQU8sQ0FBQztRQVdoQixrQkFBYSxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBQzNELFdBQU0sR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUdyQyxZQUFPLEdBQVksSUFBSSxDQUFDO1FBQ3pCLFdBQU0sR0FBWSxLQUFLLENBQUM7UUFDeEIsZUFBVSxHQUFZLEtBQUssQ0FBQztRQUUzRCxrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLEtBQUssRUFBRSxJQUFJO1lBQ1gsTUFBTSxFQUFFLFlBQVk7WUFDcEIsS0FBSyxFQUFFLElBQUk7WUFDWCxLQUFLLEVBQUUsT0FBTztZQUNkLE9BQU8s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LEtBQUs7MEJBQ0wsS0FBSztnQ0FDTCxLQUFLO3lCQUNMLEtBQUs7dUJBQ0wsS0FBSztnQ0FFTCxNQUFNO3lCQUNOLE1BQU07NEJBRU4sV0FBVyxTQUFDLE9BQU87MEJBQ25CLFdBQVcsU0FBQyxpQkFBaUI7eUJBQzdCLFdBQVcsU0FBQyxnQkFBZ0I7NkJBQzVCLFdBQVcsU0FBQyxnQkFBZ0I7OEJBeUI1QixTQUFTLFNBQUMsaUJBQWlCLEVBQUUsRUFBQyxNQUFNLEVBQUUsS0FBSyxFQUFDOytCQUM1QyxTQUFTLFNBQUMsYUFBYSxFQUFFLEVBQUMsTUFBTSxFQUFFLEtBQUssRUFBQzs7SUF3TTNDLHVCQUFDO0NBQUEsQUFqUUQsSUFpUUM7U0F4UFksZ0JBQWdCOzs7SUFFM0IsaUNBQW9COztJQUNwQixrQ0FBdUM7O0lBQ3ZDLGlDQUF1Qjs7SUFDdkIsaUNBQWlDOztJQUNqQyxtQ0FBeUI7O0lBQ3pCLGdDQUFzQjs7SUFDdEIsb0NBQTJCOztJQUMzQixvQ0FBMkI7O0lBQzNCLHlDQUErQjs7SUFDL0IsbUNBQTBCOztJQUMxQix5Q0FBZ0M7O0lBQ2hDLGtDQUFxQjs7SUFDckIsZ0NBQXNCOztJQUV0Qix5Q0FBNEU7O0lBQzVFLGtDQUFxRTs7SUFFckUscUNBQWdDOztJQUNoQyxtQ0FBd0Q7O0lBQ3hELGtDQUF1RDs7SUFDdkQsc0NBQTJEOztJQUUzRCx5Q0FjRzs7SUFFSCx5Q0FBc0I7O0lBQ3RCLHFDQUFrQjs7SUFDbEIsMkNBQXdCOztJQUN4QiwwQ0FBb0I7O0lBRXBCLGdEQUEwQjs7SUFFMUIsdUNBQThFOztJQUM5RSx3Q0FBNkU7Ozs7O0lBRTdFLGtDQUFtRDs7Ozs7SUFFbkQsMENBQXdDOzs7OztJQUN4Qyw2Q0FBMkM7Ozs7O0lBQzNDLDRDQUEwQzs7Ozs7SUFFOUIsaUNBQXVCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgT25DaGFuZ2VzLFxyXG4gIElucHV0LFxyXG4gIE91dHB1dCxcclxuICBFdmVudEVtaXR0ZXIsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgT25Jbml0LFxyXG4gIFZpZXdDaGlsZCxcclxuICBTaW1wbGVDaGFuZ2VzLFxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcblxyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tIFwicnhqc1wiO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gXCIuLi91dGlsc1wiO1xyXG5cclxuaW1wb3J0ICogYXMgbW9tZW50SW1wb3J0ZWQgZnJvbSBcIm1vbWVudFwiO1xyXG5pbXBvcnQgeyBNYXRDYWxlbmRhciB9IGZyb20gJ0Bhbmd1bGFyL21hdGVyaWFsL2RhdGVwaWNrZXInO1xyXG5pbXBvcnQgeyBNb21lbnQgfSBmcm9tICdtb21lbnQnO1xyXG5pbXBvcnQgeyBNZGVQb3BvdmVyVHJpZ2dlciB9IGZyb20gJ0BtYXRlcmlhbC1leHRlbmRlZC9tZGUnO1xyXG5jb25zdCBtb21lbnQgPSBtb21lbnRJbXBvcnRlZDtcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1kYXRlXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtZGF0ZS5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW1xyXG4gICAgXCIuL2R4Yy1saWdodC1kYXRlLnNjc3NcIixcclxuICAgIFwiLi9keGMtZGFyay1kYXRlLnNjc3NcIlxyXG4gIF0sXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHNdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNEYXRlQ29tcG9uZW50IGltcGxlbWVudHMgT25DaGFuZ2VzLCBPbkluaXQge1xyXG5cclxuICBASW5wdXQoKSB2YWx1ZTogYW55O1xyXG4gIEBJbnB1dCgpIGZvcm1hdDogc3RyaW5nID0gJ2RkLU1NLXl5eXknO1xyXG4gIEBJbnB1dCgpIGxhYmVsOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgdGhlbWU6IHN0cmluZyA9ICdsaWdodCc7XHJcbiAgQElucHV0KCkgaWNvblNyYzogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIG5hbWU6IHN0cmluZztcclxuICBASW5wdXQoKSBkaXNhYmxlZDogYm9vbGVhbjtcclxuICBASW5wdXQoKSByZXF1aXJlZDogYm9vbGVhbjtcclxuICBASW5wdXQoKSBhc3Npc3RpdmVUZXh0OiBzdHJpbmc7XHJcbiAgQElucHV0KCkgaW52YWxpZDogYm9vbGVhbjtcclxuICBASW5wdXQoKSBkaXNhYmxlUmlwcGxlOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIG1hcmdpbjogYW55O1xyXG4gIEBJbnB1dCgpIHNpemU6IHN0cmluZztcclxuXHJcbiAgQE91dHB1dCgpIHB1YmxpYyBvbklucHV0Q2hhbmdlOiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBwdWJsaWMgb25CbHVyOiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICBASG9zdEJpbmRpbmcoXCJjbGFzc1wiKSBjbGFzc05hbWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuZHhjLWxpZ2h0XCIpIGlzTGlnaHQ6IGJvb2xlYW4gPSB0cnVlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmR4Yy1kYXJrXCIpIGlzRGFyazogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmRpc2FibGVkXCIpIGlzRGlzYWJsZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICB2YWx1ZTogbnVsbCxcclxuICAgIGZvcm1hdDogXCJkZC1NTS15eXl5XCIsXHJcbiAgICBsYWJlbDogbnVsbCxcclxuICAgIHRoZW1lOiBcImxpZ2h0XCIsXHJcbiAgICBpY29uU3JjOiBudWxsLFxyXG4gICAgbmFtZTogbnVsbCxcclxuICAgIGRpc2FibGVkOiBmYWxzZSxcclxuICAgIHJlcXVpcmVkOiBmYWxzZSxcclxuICAgIGFzc2lzdGl2ZVRleHQ6IG51bGwsXHJcbiAgICBpbnZhbGlkOiBmYWxzZSxcclxuICAgIGRpc2FibGVSaXBwbGU6IGZhbHNlLFxyXG4gICAgbWFyZ2luOiBudWxsLFxyXG4gICAgc2l6ZTogXCJtZWRpdW1cIlxyXG4gIH0pO1xyXG5cclxuICByZW5kZXJlZFZhbHVlOiBzdHJpbmc7XHJcbiAgZGF0ZVZhbHVlOiBNb21lbnQ7XHJcbiAgY2FsZW5kYXJJY29uU3JjOiBzdHJpbmc7XHJcbiAgcG9wT3Zlck9mZnNldFg6IGFueTtcclxuXHJcbiAgY2FsZW5kYXJEeW5hbWljU3R5bGU6IGFueTtcclxuXHJcbiAgQFZpZXdDaGlsZChNZGVQb3BvdmVyVHJpZ2dlciwge3N0YXRpYzogZmFsc2V9KSBfZHhjVHJpZ2dlcjogTWRlUG9wb3ZlclRyaWdnZXI7XHJcbiAgQFZpZXdDaGlsZCgnZHhjQ2FsZW5kYXInLCB7c3RhdGljOiBmYWxzZX0pIF9keGNDYWxlbmRhcjogTWF0Q2FsZW5kYXI8TW9tZW50PjtcclxuXHJcbiAgcHJpdmF0ZSBfc2l6ZXMgPSBbJ21lZGl1bScsICdsYXJnZScsICdmaWxsUGFyZW50J107XHJcblxyXG4gIHByaXZhdGUgX2lzT3BlbkNsaWNrZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBwcml2YXRlIF9pc0NhbGVuZGFyT3BlbmVkOiBib29sZWFuID0gZmFsc2U7XHJcbiAgcHJpdmF0ZSBfaXNTZWxlY3RpbmdEYXRlOiBib29sZWFuID0gZmFsc2U7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzKSB7fVxyXG5cclxuICBwcml2YXRlIGNhbGN1bGF0ZUNvbXBvbmVudFZhbHVlcygpOiB2b2lkIHtcclxuICAgIHRoaXMuc2l6ZSA9IHRoaXMuc2l6ZSA/IHRoaXMuX3NpemVzLmZpbmQoaXRlbSA9PiBpdGVtPT09dGhpcy5zaXplKSA6ICdtZWRpdW0nO1xyXG4gICAgdGhpcy5wb3BPdmVyT2Zmc2V0WCA9IHRoaXMuc2l6ZT09PSdmaWxsUGFyZW50JyA/IG51bGwgOiAnMTMwJztcclxuXHJcbiAgICB0aGlzLmlzRGlzYWJsZWQgPSB0aGlzLmRpc2FibGVkO1xyXG4gICAgdGhpcy5mb3JtYXQgPSB0aGlzLmZvcm1hdCA/IHRoaXMuZm9ybWF0IDogdGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkuZm9ybWF0O1xyXG5cclxuICAgIHRoaXMucmVuZGVyZWRWYWx1ZSA9IHRoaXMudmFsdWU7XHJcbiAgICB0aGlzLmRhdGVWYWx1ZSA9IHRoaXMuZ2V0TW9tZW50VmFsdWUodGhpcy5yZW5kZXJlZFZhbHVlLCB0aGlzLmZvcm1hdCk7XHJcbiAgICB0aGlzLmNhbGVuZGFySWNvblNyYyA9ICB0aGlzLnRoZW1lID09PSAnbGlnaHQnID8gXCIuLi8uLi9hc3NldHMvY2FsZW5kYXIuc3ZnXCIgOiBcIi4uLy4uL2Fzc2V0cy9jYWxlbmRhcl9kYXJrLnN2Z1wiO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nT25Jbml0KCk6IHZvaWQge1xyXG4gICAgdGhpcy5jYWxjdWxhdGVDb21wb25lbnRWYWx1ZXMoKTtcclxuXHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gICAgdGhpcy5jYWxlbmRhckR5bmFtaWNTdHlsZSA9IGAke3RoaXMuZ2V0Q2FsZW5kYXJDb250ZW50U3R5bGUoKX1gO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGlmICh0aGlzLnRoZW1lID09PSBcImRhcmtcIikge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSBmYWxzZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSBmYWxzZTtcclxuICAgIH1cclxuXHJcbiAgICB0aGlzLmNhbGN1bGF0ZUNvbXBvbmVudFZhbHVlcygpO1xyXG5cclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG5cclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgICB0aGlzLmNhbGVuZGFyRHluYW1pY1N0eWxlID0gYCR7dGhpcy5nZXRDYWxlbmRhckNvbnRlbnRTdHlsZSgpfWA7XHJcbiAgfVxyXG5cclxuICBvbklucHV0Q2hhbmdlSGFuZGxlcih2YWx1ZTogc3RyaW5nKXtcclxuICAgIGlmICh0aGlzLl9pc0NhbGVuZGFyT3BlbmVkKSB0aGlzLmNsb3NlQ2FsZW5kYXIoKTtcclxuICAgIGxldCBfZGF0ZVZhbHVlID0gdGhpcy5nZXRNb21lbnRWYWx1ZSh2YWx1ZSwgdGhpcy5mb3JtYXQpO1xyXG4gICAgbGV0IF9kYXRlUmV0dXJuID0ge1xyXG4gICAgICBzdHJpbmdWYWx1ZTogdmFsdWUsXHJcbiAgICAgIGRhdGVWYWx1ZTogX2RhdGVWYWx1ZS5pc1ZhbGlkKCkgPyBfZGF0ZVZhbHVlLnRvRGF0ZSgpIDogbnVsbFxyXG4gICAgfVxyXG4gICAgdGhpcy5vbklucHV0Q2hhbmdlLmVtaXQoX2RhdGVSZXR1cm4pO1xyXG5cclxuICAgIGlmICghdGhpcy52YWx1ZSkge1xyXG4gICAgICB0aGlzLnJlbmRlcmVkVmFsdWUgPSB2YWx1ZTtcclxuICAgICAgdGhpcy5kYXRlVmFsdWUgPSBfZGF0ZVZhbHVlO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgb25TZWxlY3RlZENoYW5nZUhhbmRsZXIodmFsdWU6IE1vbWVudCkge1xyXG4gICAgbGV0IF9zdHJpbmdWYWx1ZSA9IHRoaXMuZ2V0RGF0ZVN0cmluZ1ZhbHVlKHZhbHVlLCB0aGlzLmZvcm1hdCk7XHJcbiAgICBsZXQgX2RhdGVSZXR1cm4gPSB7XHJcbiAgICAgIHN0cmluZ1ZhbHVlOiBfc3RyaW5nVmFsdWUsXHJcbiAgICAgIGRhdGVWYWx1ZTogdmFsdWUuaXNWYWxpZCgpID8gdmFsdWUudG9EYXRlKCkgOiBudWxsXHJcbiAgICB9XHJcbiAgICB0aGlzLm9uSW5wdXRDaGFuZ2UuZW1pdChfZGF0ZVJldHVybik7XHJcbiAgICBpZiAoIXRoaXMudmFsdWUpIHtcclxuICAgICAgdGhpcy5kYXRlVmFsdWUgPSB2YWx1ZTtcclxuICAgICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gX3N0cmluZ1ZhbHVlO1xyXG4gICAgfVxyXG4gICAgdGhpcy5jbG9zZUNhbGVuZGFyKCk7XHJcbiAgfVxyXG5cclxuICBvbkJsdXJIYW5kbGVyKHZhbHVlOiBzdHJpbmcpe1xyXG4gICAgdGhpcy5vbkJsdXIuZW1pdCh2YWx1ZSk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25DbGlja091dHNpZGVIYW5kbGVyKCkge1xyXG4gICAgaWYgKHRoaXMuX2lzQ2FsZW5kYXJPcGVuZWQpIHtcclxuICAgICAgICBpZiAoIXRoaXMuX2lzT3BlbkNsaWNrZWQgJiYgIXRoaXMuX2lzU2VsZWN0aW5nRGF0ZSkge1xyXG4gICAgICAgIHRoaXMuY2xvc2VDYWxlbmRhcigpO1xyXG4gICAgICB9IGVsc2Uge1xyXG4gICAgICAgIHRoaXMuX2lzT3BlbkNsaWNrZWQ9ZmFsc2U7XHJcbiAgICAgICAgdGhpcy5faXNTZWxlY3RpbmdEYXRlPWZhbHNlO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb3BlbkNhbGVuZGFyKGV2ZW50OiBhbnkpIHtcclxuICAgIHRoaXMuX2R4Y0NhbGVuZGFyLmFjdGl2ZURhdGUgPSB0aGlzLmRhdGVWYWx1ZS5pc1ZhbGlkKCkgPyB0aGlzLmRhdGVWYWx1ZSA6IG1vbWVudCgpO1xyXG4gICAgdGhpcy5fZHhjQ2FsZW5kYXIuY3VycmVudFZpZXc9J21vbnRoJztcclxuICAgIHRoaXMuX2R4Y1RyaWdnZXIub3BlblBvcG92ZXIoKTtcclxuICAgIHRoaXMucmVzZXRDYWxlbmRhclN0YXRlKHRydWUpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIGNsb3NlQ2FsZW5kYXIoKSB7XHJcbiAgICB0aGlzLl9keGNUcmlnZ2VyLmNsb3NlUG9wb3ZlcigpO1xyXG4gICAgdGhpcy5yZXNldENhbGVuZGFyU3RhdGUoKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvblNlbGVjdGluZ0RhdGVIYW5kbGVyKCkge1xyXG4gICAgdGhpcy5faXNTZWxlY3RpbmdEYXRlPXRydWU7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIHJlc2V0Q2FsZW5kYXJTdGF0ZSh2YWx1ZTogYm9vbGVhbiA9IGZhbHNlKSB7XHJcbiAgICB0aGlzLl9pc09wZW5DbGlja2VkPXRoaXMuX2lzQ2FsZW5kYXJPcGVuZWQ9dGhpcy5faXNTZWxlY3RpbmdEYXRlPXZhbHVlO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBnZXRNb21lbnRWYWx1ZSh2YWx1ZTpzdHJpbmcsIGZvcm1hdDpzdHJpbmcpe1xyXG4gICAgcmV0dXJuIG1vbWVudCh2YWx1ZSwgZm9ybWF0LnRvVXBwZXJDYXNlKCksIHRydWUpO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBnZXREYXRlU3RyaW5nVmFsdWUodmFsdWU6TW9tZW50LCBmb3JtYXQ6c3RyaW5nKXtcclxuICAgIHJldHVybiB2YWx1ZS5mb3JtYXQoZm9ybWF0LnRvVXBwZXJDYXNlKCkpO1xyXG4gIH1cclxuXHJcbiAgZ2V0Q2FsZW5kYXJDb250ZW50U3R5bGUgKCkge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgd2lkdGg6IDI5N3B4O1xyXG4gICAgICBiYWNrZ3JvdW5kOiB3aGl0ZTtcclxuXHJcbiAgICAgIC5tYXQtY2FsZW5kYXIge1xyXG4gICAgICAgIHdpZHRoOiAxMDAlO1xyXG4gICAgICB9XHJcbiAgICAgIC5tYXQtY2FsZW5kYXItY29udGVudCB7XHJcbiAgICAgICAgaGVpZ2h0OiA4OCU7XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1jYWxlbmRhci10YWJsZSB7XHJcbiAgICAgICAgaGVpZ2h0OiAxMDAlO1xyXG4gICAgICB9XHJcbiAgICAgIC5tYXQtY2FsZW5kYXItaGVhZGVyIHtcclxuICAgICAgICBjb2xvcjogYmxhY2s7XHJcbiAgICAgICAgcGFkZGluZzogMHB4O1xyXG4gICAgICAgIG1hcmdpbi1ib3R0b206IDVweDtcclxuICAgICAgICAubWF0LWNhbGVuZGFyLWNvbnRyb2xzIHtcclxuICAgICAgICAgIG1hcmdpbjogMHB4O1xyXG4gICAgICAgIH1cclxuICAgICAgICAubWF0LWNhbGVuZGFyLWFycm93IHtcclxuICAgICAgICAgIG1hcmdpbi1sZWZ0OiA4cHg7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIC5tYXQtY2FsZW5kYXItdGFibGUtaGVhZGVyIHRoIHtcclxuICAgICAgICBmb250LXNpemU6IDEycHg7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIC5tYXQtY2FsZW5kYXItcGVyaW9kLWJ1dHRvbiB7XHJcbiAgICAgICAgZm9udC1zaXplOiAxNnB4O1xyXG4gICAgICB9XHJcbiAgICAgIC5tYXQtY2FsZW5kYXItYm9keS1zZWxlY3RlZCB7XHJcbiAgICAgICAgYm9yZGVyLWNvbG9yOiB2YXIoLS1ibGFjaywgYmxhY2spO1xyXG4gICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLWJsYWNrLCBibGFjayk7XHJcbiAgICAgICAgY29sb3I6IHZhcigtLXllbGxvdywgeWVsbG93KTtcclxuICAgICAgICAmOmhvdmVyIHtcclxuICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLWJsYWNrLCBibGFjaylcclxuICAgICAgICB9XHJcbiAgICAgICAgJi5tYXQtY2FsZW5kYXItYm9keS10b2RheSB7XHJcbiAgICAgICAgICBib3JkZXI6IG5vbmU7XHJcbiAgICAgICAgICBib3gtc2hhZG93OiBub25lO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICBtYXQtbW9udGgtdmlldyAubWF0LWNhbGVuZGFyLWJvZHktY2VsbC1jb250ZW50IHtcclxuICAgICAgICB3aWR0aDogMjhweDtcclxuICAgICAgICBoZWlnaHQ6IDI4cHg7XHJcbiAgICAgIH1cclxuICAgICAgdGQ6bm90KC5tYXQtY2FsZW5kYXItYm9keS1kaXNhYmxlZCkgLm1hdC1jYWxlbmRhci1ib2R5LWNlbGwtY29udGVudCB7XHJcbiAgICAgICAgJjpub3QoLm1hdC1jYWxlbmRhci1ib2R5LXNlbGVjdGVkKTpob3ZlciB7XHJcbiAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1saWdodEdyZXksICNEOUQ5RDkpICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIG1hdC1tdWx0aS15ZWFyLXZpZXcgLm1hdC1jYWxlbmRhci1ib2R5LWNlbGwtY29udGVudCxcclxuICAgICAgICBtYXQteWVhci12aWV3IC5tYXQtY2FsZW5kYXItYm9keS1jZWxsLWNvbnRlbnQge1xyXG4gICAgICAgICAgd2lkdGg6IDU1cHg7XHJcbiAgICAgICAgICBoZWlnaHQ6IDMzcHg7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIC5tYXQtY2FsZW5kYXItcGVyaW9kLWJ1dHRvbiB7XHJcbiAgICAgICAgICBwYWRkaW5nOiAwcHg7XHJcbiAgICAgICAgICBoZWlnaHQ6IDM0cHg7XHJcbiAgICAgICAgICB3aWR0aDogOTRweDtcclxuICAgICAgICAgICY6aG92ZXIge1xyXG4gICAgICAgICAgICBiYWNrZ3JvdW5kOiAjMDAwMDAwMTI7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgYDtcclxuICB9XHJcbiAgZ2V0RHluYW1pY1N0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgJi5kaXNhYmxlZCB7XHJcbiAgICAgICAgY3Vyc29yOiBub3QtYWxsb3dlZDtcclxuICAgICAgfVxyXG4gICAgICAuZGlzYWJsZWQge1xyXG4gICAgICAgIGN1cnNvcjogbm90LWFsbG93ZWQ7XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG59XHJcbiJdfQ==