/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-date/dxc-date.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, Output, EventEmitter, HostBinding, ViewChild, } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import * as momentImported from "moment";
import { MatCalendar } from '@angular/material/datepicker';
import { MdePopoverTrigger } from '@material-extended/mde';
/** @type {?} */
const moment = momentImported;
export class DxcDateComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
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
    calculateComponentValues() {
        this.size = this.size ? this._sizes.find((/**
         * @param {?} item
         * @return {?}
         */
        item => item === this.size)) : 'medium';
        this.popOverOffsetX = this.size === 'fillParent' ? null : '130';
        this.isDisabled = this.disabled;
        this.format = this.format ? this.format : this.defaultInputs.getValue().format;
        this.renderedValue = this.value;
        this.dateValue = this.getMomentValue(this.renderedValue, this.format);
        this.calendarIconSrc = this.theme === 'light' ? "../../assets/calendar.svg" : "../../assets/calendar_dark.svg";
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.calculateComponentValues();
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        this.calendarDynamicStyle = `${this.getCalendarContentStyle()}`;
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
        this.calculateComponentValues();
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
        this.calendarDynamicStyle = `${this.getCalendarContentStyle()}`;
    }
    /**
     * @param {?} value
     * @return {?}
     */
    onInputChangeHandler(value) {
        if (this._isCalendarOpened)
            this.closeCalendar();
        /** @type {?} */
        let _dateValue = this.getMomentValue(value, this.format);
        /** @type {?} */
        let _dateReturn = {
            stringValue: value,
            dateValue: _dateValue.isValid() ? _dateValue.toDate() : null
        };
        this.onInputChange.emit(_dateReturn);
        if (!this.value) {
            this.renderedValue = value;
            this.dateValue = _dateValue;
        }
    }
    /**
     * @param {?} value
     * @return {?}
     */
    onSelectedChangeHandler(value) {
        /** @type {?} */
        let _stringValue = this.getDateStringValue(value, this.format);
        /** @type {?} */
        let _dateReturn = {
            stringValue: _stringValue,
            dateValue: value.isValid() ? value.toDate() : null
        };
        this.onInputChange.emit(_dateReturn);
        if (!this.value) {
            this.dateValue = value;
            this.renderedValue = _stringValue;
        }
        this.closeCalendar();
    }
    /**
     * @param {?} value
     * @return {?}
     */
    onBlurHandler(value) {
        this.onBlur.emit(value);
    }
    /**
     * @return {?}
     */
    onClickOutsideHandler() {
        if (this._isCalendarOpened) {
            if (!this._isOpenClicked && !this._isSelectingDate) {
                this.closeCalendar();
            }
            else {
                this._isOpenClicked = false;
                this._isSelectingDate = false;
            }
        }
    }
    /**
     * @param {?} event
     * @return {?}
     */
    openCalendar(event) {
        this._dxcCalendar.activeDate = this.dateValue.isValid() ? this.dateValue : moment();
        this._dxcCalendar.currentView = 'month';
        this._dxcTrigger.openPopover();
        this.resetCalendarState(true);
    }
    /**
     * @return {?}
     */
    closeCalendar() {
        this._dxcTrigger.closePopover();
        this.resetCalendarState();
    }
    /**
     * @return {?}
     */
    onSelectingDateHandler() {
        this._isSelectingDate = true;
    }
    /**
     * @private
     * @param {?=} value
     * @return {?}
     */
    resetCalendarState(value = false) {
        this._isOpenClicked = this._isCalendarOpened = this._isSelectingDate = value;
    }
    /**
     * @private
     * @param {?} value
     * @param {?} format
     * @return {?}
     */
    getMomentValue(value, format) {
        return moment(value, format.toUpperCase(), true);
    }
    /**
     * @private
     * @param {?} value
     * @param {?} format
     * @return {?}
     */
    getDateStringValue(value, format) {
        return value.format(format.toUpperCase());
    }
    /**
     * @return {?}
     */
    getCalendarContentStyle() {
        return css `
      width: 297px;
      background: white;

      .mat-calendar {
        width: 100%;
      }
      .mat-calendar-content {
        height: 88%;
      }
      .mat-calendar-table {
        height: 100%;
      }
      .mat-calendar-header {
        color: black;
        padding: 0px;
        margin-bottom: 5px;
        .mat-calendar-controls {
          margin: 0px;
        }
        .mat-calendar-arrow {
          margin-left: 8px;
        }
      }
      .mat-calendar-table-header th {
        font-size: 12px;
      }

      .mat-calendar-period-button {
        font-size: 16px;
      }
      .mat-calendar-body-selected {
        border-color: var(--black, black);
        background-color: var(--black, black);
        color: var(--yellow, yellow);
        &:hover {
          background-color: var(--black, black)
        }
        &.mat-calendar-body-today {
          border: none;
          box-shadow: none;
        }
      }
      mat-month-view .mat-calendar-body-cell-content {
        width: 28px;
        height: 28px;
      }
      td:not(.mat-calendar-body-disabled) .mat-calendar-body-cell-content {
        &:not(.mat-calendar-body-selected):hover {
          background-color: var(--lightGrey, #D9D9D9) !important;
        }
        mat-multi-year-view .mat-calendar-body-cell-content,
        mat-year-view .mat-calendar-body-cell-content {
          width: 55px;
          height: 33px;
        }
        .mat-calendar-period-button {
          padding: 0px;
          height: 34px;
          width: 94px;
          &:hover {
            background: #00000012;
          }
        }
      }
     `;
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      &.disabled {
        cursor: not-allowed;
      }
      .disabled {
        cursor: not-allowed;
      }
    `;
    }
}
DxcDateComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-date",
                template: "  <dxc-input-text\r\n    [label]=\"label\"\r\n    [required]=\"required\"\r\n    [value]=\"renderedValue\"\r\n    [invalid]=\"invalid\"\r\n    [assistiveText]=\"assistiveText\"\r\n    [suffixIconSrc]=\"calendarIconSrc\"\r\n    (onChange)=\"onInputChangeHandler($event)\"\r\n    (onBlur)=\"onBlurHandler($event)\"\r\n    (onClickSuffix)=\"openCalendar($event)\"\r\n    [margin]=\"margin\"\r\n    [size]=\"size\"\r\n    [placeholder]=\"format\"\r\n    [mdePopoverTriggerFor]=\"dxcPopover\"\r\n    mdePopoverTriggerOn=\"none\"\r\n    [mdePopoverOffsetX]=\"popOverOffsetX\"\r\n    [mdePopoverPositionX]=\"'before'\"\r\n  ></dxc-input-text>\r\n\r\n  <mde-popover #dxcPopover=\"mdePopover\" [mdePopoverOverlapTrigger]=\"false\"\r\n    [mdePopoverCloseOnClick]=\"false\" [mdePopoverArrowWidth]=\"0\" >\r\n    <div [class]=\"calendarDynamicStyle\">\r\n      <dxc-box theme size=\"fillParent\" padding=\"xsmall\" >\r\n        <mat-calendar #dxcCalendar\r\n          [selected]=\"dateValue\"\r\n          (selectedChange)=\"onSelectedChangeHandler($event)\"\r\n          (yearSelected)=\"onSelectingDateHandler()\"\r\n          (monthSelected)=\"onSelectingDateHandler()\"\r\n          (clickOutside)=\"onClickOutsideHandler()\"\r\n          >\r\n        </mat-calendar>\r\n      </dxc-box>\r\n    </div>\r\n  </mde-popover>\r\n",
                providers: [CssUtils],
                styles: [":host.dxc-light ::ng-deep .mat-form-field-infix .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-hint{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-empty mat-label{color:var(--darkGrey,#666)}:host.dxc-light ::ng-deep .mat-form-field-invalid.mat-focused .mat-form-field-empty mat-label{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep label.mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--black,#000)}:host.dxc-light ::ng-deep .mat-icon-button:hover .mat-button-ripple{background-color:var(--darkGrey,#666);opacity:.25}:host.dxc-light .mat-form-field.disabled{opacity:.3;pointer-events:none}", ":host.dxc-dark .mat-hint,:host.dxc-dark mat-form-field:not(.mat-form-field-invalid),:host.dxc-dark mat-label{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark input{caret-color:var(--white,#fff);color:var(--white,#fff)}:host.dxc-dark input::-webkit-input-placeholder{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark input::-moz-placeholder{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark input:-ms-input-placeholder{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark input::-ms-input-placeholder{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark input::placeholder{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark .mat-focused .mat-form-field-empty mat-label{color:var(--white,#fff)}:host.dxc-dark label.mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--white,#fff)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-prefix span,:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-suffix span{color:var(--yellow,#ffed00)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-ripple{background-color:var(--white,#fff)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-underline{background-color:var(--white,#fff)}:host.dxc-dark .mat-form-field.disabled{pointer-events:none}:host.dxc-dark .mat-form-field.disabled .mat-form-field-suffix{opacity:.3}:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-form-field-label-wrapper label mat-label,:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-hint,:host.dxc-dark .mat-form-field.disabled ::ng-deep input{color:var(--darkGrey,#666)}:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-form-field-ripple,:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-form-field-underline{background-color:var(--darkGrey,#666)}:host.dxc-dark ::ng-deep .mat-form-field-infix .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-focused .mat-form-field-empty mat-label{color:var(--white,#fff)}:host.dxc-dark ::ng-deep label.mat-form-field-label.mat-form-field-empty{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark ::ng-deep label.mat-form-field-label:not(.mat-form-field-empty){color:var(--white,#fff)}:host.dxc-dark ::ng-deep .mat-icon-button:hover .mat-button-ripple{background-color:var(--white,#fff);opacity:.25}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-ripple{background-color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-hint{color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-empty mat-label{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid.mat-focused .mat-form-field-empty mat-label{color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-underline{background-color:var(--lightRed,#ff6161)}"]
            }] }
];
/** @nocollapse */
DxcDateComponent.ctorParameters = () => [
    { type: CssUtils }
];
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWRhdGUuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLWRhdGUvZHhjLWRhdGUuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUNMLFNBQVMsRUFFVCxLQUFLLEVBQ0wsTUFBTSxFQUNOLFlBQVksRUFDWixXQUFXLEVBRVgsU0FBUyxHQUVWLE1BQU0sZUFBZSxDQUFDO0FBRXZCLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUN2QyxPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sVUFBVSxDQUFDO0FBRXBDLE9BQU8sS0FBSyxjQUFjLE1BQU0sUUFBUSxDQUFDO0FBQ3pDLE9BQU8sRUFBRSxXQUFXLEVBQUUsTUFBTSw4QkFBOEIsQ0FBQztBQUUzRCxPQUFPLEVBQUUsaUJBQWlCLEVBQUUsTUFBTSx3QkFBd0IsQ0FBQzs7TUFDckQsTUFBTSxHQUFHLGNBQWM7QUFXN0IsTUFBTSxPQUFPLGdCQUFnQjs7OztJQXdEM0IsWUFBb0IsS0FBZTtRQUFmLFVBQUssR0FBTCxLQUFLLENBQVU7UUFyRDFCLFdBQU0sR0FBVyxZQUFZLENBQUM7UUFFOUIsVUFBSyxHQUFXLE9BQU8sQ0FBQztRQVdoQixrQkFBYSxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBQzNELFdBQU0sR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUdyQyxZQUFPLEdBQVksSUFBSSxDQUFDO1FBQ3pCLFdBQU0sR0FBWSxLQUFLLENBQUM7UUFDeEIsZUFBVSxHQUFZLEtBQUssQ0FBQztRQUUzRCxrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLEtBQUssRUFBRSxJQUFJO1lBQ1gsTUFBTSxFQUFFLFlBQVk7WUFDcEIsS0FBSyxFQUFFLElBQUk7WUFDWCxLQUFLLEVBQUUsT0FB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QUFXLFNBQUMsT0FBTztzQkFDbkIsV0FBVyxTQUFDLGlCQUFpQjtxQkFDN0IsV0FBVyxTQUFDLGdCQUFnQjt5QkFDNUIsV0FBVyxTQUFDLGdCQUFnQjswQkF5QjVCLFNBQVMsU0FBQyxpQkFBaUIsRUFBRSxFQUFDLE1BQU0sRUFBRSxLQUFLLEVBQUM7MkJBQzVDLFNBQVMsU0FBQyxhQUFhLEVBQUUsRUFBQyxNQUFNLEVBQUUsS0FBSyxFQUFDOzs7O0lBOUN6QyxpQ0FBb0I7O0lBQ3BCLGtDQUF1Qzs7SUFDdkMsaUNBQXVCOztJQUN2QixpQ0FBaUM7O0lBQ2pDLG1DQUF5Qjs7SUFDekIsZ0NBQXNCOztJQUN0QixvQ0FBMkI7O0lBQzNCLG9DQUEyQjs7SUFDM0IseUNBQStCOztJQUMvQixtQ0FBMEI7O0lBQzFCLHlDQUFnQzs7SUFDaEMsa0NBQXFCOztJQUNyQixnQ0FBc0I7O0lBRXRCLHlDQUE0RTs7SUFDNUUsa0NBQXFFOztJQUVyRSxxQ0FBZ0M7O0lBQ2hDLG1DQUF3RDs7SUFDeEQsa0NBQXVEOztJQUN2RCxzQ0FBMkQ7O0lBRTNELHlDQWNHOztJQUVILHlDQUFzQjs7SUFDdEIscUNBQWtCOztJQUNsQiwyQ0FBd0I7O0lBQ3hCLDBDQUFvQjs7SUFFcEIsZ0RBQTBCOztJQUUxQix1Q0FBOEU7O0lBQzlFLHdDQUE2RTs7Ozs7SUFFN0Usa0NBQW1EOzs7OztJQUVuRCwwQ0FBd0M7Ozs7O0lBQ3hDLDZDQUEyQzs7Ozs7SUFDM0MsNENBQTBDOzs7OztJQUU5QixpQ0FBdUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBPbkNoYW5nZXMsXHJcbiAgSW5wdXQsXHJcbiAgT3V0cHV0LFxyXG4gIEV2ZW50RW1pdHRlcixcclxuICBIb3N0QmluZGluZyxcclxuICBPbkluaXQsXHJcbiAgVmlld0NoaWxkLFxyXG4gIFNpbXBsZUNoYW5nZXMsXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuXHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gXCJyeGpzXCI7XHJcbmltcG9ydCB7IENzc1V0aWxzIH0gZnJvbSBcIi4uL3V0aWxzXCI7XHJcblxyXG5pbXBvcnQgKiBhcyBtb21lbnRJbXBvcnRlZCBmcm9tIFwibW9tZW50XCI7XHJcbmltcG9ydCB7IE1hdENhbGVuZGFyIH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwvZGF0ZXBpY2tlcic7XHJcbmltcG9ydCB7IE1vbWVudCB9IGZyb20gJ21vbWVudCc7XHJcbmltcG9ydCB7IE1kZVBvcG92ZXJUcmlnZ2VyIH0gZnJvbSAnQG1hdGVyaWFsLWV4dGVuZGVkL21kZSc7XHJcbmNvbnN0IG1vbWVudCA9IG1vbWVudEltcG9ydGVkO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLWRhdGVcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy1kYXRlLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgc3R5bGVVcmxzOiBbXHJcbiAgICBcIi4vZHhjLWxpZ2h0LWRhdGUuc2Nzc1wiLFxyXG4gICAgXCIuL2R4Yy1kYXJrLWRhdGUuc2Nzc1wiXHJcbiAgXSxcclxuICBwcm92aWRlcnM6IFtDc3NVdGlsc11cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y0RhdGVDb21wb25lbnQgaW1wbGVtZW50cyBPbkNoYW5nZXMsIE9uSW5pdCB7XHJcblxyXG4gIEBJbnB1dCgpIHZhbHVlOiBhbnk7XHJcbiAgQElucHV0KCkgZm9ybWF0OiBzdHJpbmcgPSAnZGQtTU0teXl5eSc7XHJcbiAgQElucHV0KCkgbGFiZWw6IHN0cmluZztcclxuICBASW5wdXQoKSB0aGVtZTogc3RyaW5nID0gJ2xpZ2h0JztcclxuICBASW5wdXQoKSBpY29uU3JjOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgbmFtZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVkOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIHJlcXVpcmVkOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIGFzc2lzdGl2ZVRleHQ6IHN0cmluZztcclxuICBASW5wdXQoKSBpbnZhbGlkOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVSaXBwbGU6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgbWFyZ2luOiBhbnk7XHJcbiAgQElucHV0KCkgc2l6ZTogc3RyaW5nO1xyXG5cclxuICBAT3V0cHV0KCkgcHVibGljIG9uSW5wdXRDaGFuZ2U6IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIHB1YmxpYyBvbkJsdXI6IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcblxyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5keGMtbGlnaHRcIikgaXNMaWdodDogYm9vbGVhbiA9IHRydWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuZHhjLWRhcmtcIikgaXNEYXJrOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuZGlzYWJsZWRcIikgaXNEaXNhYmxlZDogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIHZhbHVlOiBudWxsLFxyXG4gICAgZm9ybWF0OiBcImRkLU1NLXl5eXlcIixcclxuICAgIGxhYmVsOiBudWxsLFxyXG4gICAgdGhlbWU6IFwibGlnaHRcIixcclxuICAgIGljb25TcmM6IG51bGwsXHJcbiAgICBuYW1lOiBudWxsLFxyXG4gICAgZGlzYWJsZWQ6IGZhbHNlLFxyXG4gICAgcmVxdWlyZWQ6IGZhbHNlLFxyXG4gICAgYXNzaXN0aXZlVGV4dDogbnVsbCxcclxuICAgIGludmFsaWQ6IGZhbHNlLFxyXG4gICAgZGlzYWJsZVJpcHBsZTogZmFsc2UsXHJcbiAgICBtYXJnaW46IG51bGwsXHJcbiAgICBzaXplOiBcIm1lZGl1bVwiXHJcbiAgfSk7XHJcblxyXG4gIHJlbmRlcmVkVmFsdWU6IHN0cmluZztcclxuICBkYXRlVmFsdWU6IE1vbWVudDtcclxuICBjYWxlbmRhckljb25TcmM6IHN0cmluZztcclxuICBwb3BPdmVyT2Zmc2V0WDogYW55O1xyXG5cclxuICBjYWxlbmRhckR5bmFtaWNTdHlsZTogYW55O1xyXG5cclxuICBAVmlld0NoaWxkKE1kZVBvcG92ZXJUcmlnZ2VyLCB7c3RhdGljOiBmYWxzZX0pIF9keGNUcmlnZ2VyOiBNZGVQb3BvdmVyVHJpZ2dlcjtcclxuICBAVmlld0NoaWxkKCdkeGNDYWxlbmRhcicsIHtzdGF0aWM6IGZhbHNlfSkgX2R4Y0NhbGVuZGFyOiBNYXRDYWxlbmRhcjxNb21lbnQ+O1xyXG5cclxuICBwcml2YXRlIF9zaXplcyA9IFsnbWVkaXVtJywgJ2xhcmdlJywgJ2ZpbGxQYXJlbnQnXTtcclxuXHJcbiAgcHJpdmF0ZSBfaXNPcGVuQ2xpY2tlZDogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIHByaXZhdGUgX2lzQ2FsZW5kYXJPcGVuZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBwcml2YXRlIF9pc1NlbGVjdGluZ0RhdGU6IGJvb2xlYW4gPSBmYWxzZTtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSB1dGlsczogQ3NzVXRpbHMpIHt9XHJcblxyXG4gIHByaXZhdGUgY2FsY3VsYXRlQ29tcG9uZW50VmFsdWVzKCk6IHZvaWQge1xyXG4gICAgdGhpcy5zaXplID0gdGhpcy5zaXplID8gdGhpcy5fc2l6ZXMuZmluZChpdGVtID0+IGl0ZW09PT10aGlzLnNpemUpIDogJ21lZGl1bSc7XHJcbiAgICB0aGlzLnBvcE92ZXJPZmZzZXRYID0gdGhpcy5zaXplPT09J2ZpbGxQYXJlbnQnID8gbnVsbCA6ICcxMzAnO1xyXG5cclxuICAgIHRoaXMuaXNEaXNhYmxlZCA9IHRoaXMuZGlzYWJsZWQ7XHJcbiAgICB0aGlzLmZvcm1hdCA9IHRoaXMuZm9ybWF0ID8gdGhpcy5mb3JtYXQgOiB0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKS5mb3JtYXQ7XHJcblxyXG4gICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gdGhpcy52YWx1ZTtcclxuICAgIHRoaXMuZGF0ZVZhbHVlID0gdGhpcy5nZXRNb21lbnRWYWx1ZSh0aGlzLnJlbmRlcmVkVmFsdWUsIHRoaXMuZm9ybWF0KTtcclxuICAgIHRoaXMuY2FsZW5kYXJJY29uU3JjID0gIHRoaXMudGhlbWUgPT09ICdsaWdodCcgPyBcIi4uLy4uL2Fzc2V0cy9jYWxlbmRhci5zdmdcIiA6IFwiLi4vLi4vYXNzZXRzL2NhbGVuZGFyX2Rhcmsuc3ZnXCI7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkluaXQoKTogdm9pZCB7XHJcbiAgICB0aGlzLmNhbGN1bGF0ZUNvbXBvbmVudFZhbHVlcygpO1xyXG5cclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgICB0aGlzLmNhbGVuZGFyRHluYW1pY1N0eWxlID0gYCR7dGhpcy5nZXRDYWxlbmRhckNvbnRlbnRTdHlsZSgpfWA7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgaWYgKHRoaXMudGhlbWUgPT09IFwiZGFya1wiKSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IGZhbHNlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IHRydWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSB0cnVlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IGZhbHNlO1xyXG4gICAgfVxyXG5cclxuICAgIHRoaXMuY2FsY3VsYXRlQ29tcG9uZW50VmFsdWVzKCk7XHJcblxyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcblxyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICAgIHRoaXMuY2FsZW5kYXJEeW5hbWljU3R5bGUgPSBgJHt0aGlzLmdldENhbGVuZGFyQ29udGVudFN0eWxlKCl9YDtcclxuICB9XHJcblxyXG4gIG9uSW5wdXRDaGFuZ2VIYW5kbGVyKHZhbHVlOiBzdHJpbmcpe1xyXG4gICAgaWYgKHRoaXMuX2lzQ2FsZW5kYXJPcGVuZWQpIHRoaXMuY2xvc2VDYWxlbmRhcigpO1xyXG4gICAgbGV0IF9kYXRlVmFsdWUgPSB0aGlzLmdldE1vbWVudFZhbHVlKHZhbHVlLCB0aGlzLmZvcm1hdCk7XHJcbiAgICBsZXQgX2RhdGVSZXR1cm4gPSB7XHJcbiAgICAgIHN0cmluZ1ZhbHVlOiB2YWx1ZSxcclxuICAgICAgZGF0ZVZhbHVlOiBfZGF0ZVZhbHVlLmlzVmFsaWQoKSA/IF9kYXRlVmFsdWUudG9EYXRlKCkgOiBudWxsXHJcbiAgICB9XHJcbiAgICB0aGlzLm9uSW5wdXRDaGFuZ2UuZW1pdChfZGF0ZVJldHVybik7XHJcblxyXG4gICAgaWYgKCF0aGlzLnZhbHVlKSB7XHJcbiAgICAgIHRoaXMucmVuZGVyZWRWYWx1ZSA9IHZhbHVlO1xyXG4gICAgICB0aGlzLmRhdGVWYWx1ZSA9IF9kYXRlVmFsdWU7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBvblNlbGVjdGVkQ2hhbmdlSGFuZGxlcih2YWx1ZTogTW9tZW50KSB7XHJcbiAgICBsZXQgX3N0cmluZ1ZhbHVlID0gdGhpcy5nZXREYXRlU3RyaW5nVmFsdWUodmFsdWUsIHRoaXMuZm9ybWF0KTtcclxuICAgIGxldCBfZGF0ZVJldHVybiA9IHtcclxuICAgICAgc3RyaW5nVmFsdWU6IF9zdHJpbmdWYWx1ZSxcclxuICAgICAgZGF0ZVZhbHVlOiB2YWx1ZS5pc1ZhbGlkKCkgPyB2YWx1ZS50b0RhdGUoKSA6IG51bGxcclxuICAgIH1cclxuICAgIHRoaXMub25JbnB1dENoYW5nZS5lbWl0KF9kYXRlUmV0dXJuKTtcclxuICAgIGlmICghdGhpcy52YWx1ZSkge1xyXG4gICAgICB0aGlzLmRhdGVWYWx1ZSA9IHZhbHVlO1xyXG4gICAgICB0aGlzLnJlbmRlcmVkVmFsdWUgPSBfc3RyaW5nVmFsdWU7XHJcbiAgICB9XHJcbiAgICB0aGlzLmNsb3NlQ2FsZW5kYXIoKTtcclxuICB9XHJcblxyXG4gIG9uQmx1ckhhbmRsZXIodmFsdWU6IHN0cmluZyl7XHJcbiAgICB0aGlzLm9uQmx1ci5lbWl0KHZhbHVlKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkNsaWNrT3V0c2lkZUhhbmRsZXIoKSB7XHJcbiAgICBpZiAodGhpcy5faXNDYWxlbmRhck9wZW5lZCkge1xyXG4gICAgICAgIGlmICghdGhpcy5faXNPcGVuQ2xpY2tlZCAmJiAhdGhpcy5faXNTZWxlY3RpbmdEYXRlKSB7XHJcbiAgICAgICAgdGhpcy5jbG9zZUNhbGVuZGFyKCk7XHJcbiAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgdGhpcy5faXNPcGVuQ2xpY2tlZD1mYWxzZTtcclxuICAgICAgICB0aGlzLl9pc1NlbGVjdGluZ0RhdGU9ZmFsc2U7XHJcbiAgICAgIH1cclxuICAgIH1cclxuICB9XHJcblxyXG4gIHB1YmxpYyBvcGVuQ2FsZW5kYXIoZXZlbnQ6IGFueSkge1xyXG4gICAgdGhpcy5fZHhjQ2FsZW5kYXIuYWN0aXZlRGF0ZSA9IHRoaXMuZGF0ZVZhbHVlLmlzVmFsaWQoKSA/IHRoaXMuZGF0ZVZhbHVlIDogbW9tZW50KCk7XHJcbiAgICB0aGlzLl9keGNDYWxlbmRhci5jdXJyZW50Vmlldz0nbW9udGgnO1xyXG4gICAgdGhpcy5fZHhjVHJpZ2dlci5vcGVuUG9wb3ZlcigpO1xyXG4gICAgdGhpcy5yZXNldENhbGVuZGFyU3RhdGUodHJ1ZSk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgY2xvc2VDYWxlbmRhcigpIHtcclxuICAgIHRoaXMuX2R4Y1RyaWdnZXIuY2xvc2VQb3BvdmVyKCk7XHJcbiAgICB0aGlzLnJlc2V0Q2FsZW5kYXJTdGF0ZSgpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uU2VsZWN0aW5nRGF0ZUhhbmRsZXIoKSB7XHJcbiAgICB0aGlzLl9pc1NlbGVjdGluZ0RhdGU9dHJ1ZTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgcmVzZXRDYWxlbmRhclN0YXRlKHZhbHVlOiBib29sZWFuID0gZmFsc2UpIHtcclxuICAgIHRoaXMuX2lzT3BlbkNsaWNrZWQ9dGhpcy5faXNDYWxlbmRhck9wZW5lZD10aGlzLl9pc1NlbGVjdGluZ0RhdGU9dmFsdWU7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGdldE1vbWVudFZhbHVlKHZhbHVlOnN0cmluZywgZm9ybWF0OnN0cmluZyl7XHJcbiAgICByZXR1cm4gbW9tZW50KHZhbHVlLCBmb3JtYXQudG9VcHBlckNhc2UoKSwgdHJ1ZSk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGdldERhdGVTdHJpbmdWYWx1ZSh2YWx1ZTpNb21lbnQsIGZvcm1hdDpzdHJpbmcpe1xyXG4gICAgcmV0dXJuIHZhbHVlLmZvcm1hdChmb3JtYXQudG9VcHBlckNhc2UoKSk7XHJcbiAgfVxyXG5cclxuICBnZXRDYWxlbmRhckNvbnRlbnRTdHlsZSAoKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICB3aWR0aDogMjk3cHg7XHJcbiAgICAgIGJhY2tncm91bmQ6IHdoaXRlO1xyXG5cclxuICAgICAgLm1hdC1jYWxlbmRhciB7XHJcbiAgICAgICAgd2lkdGg6IDEwMCU7XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1jYWxlbmRhci1jb250ZW50IHtcclxuICAgICAgICBoZWlnaHQ6IDg4JTtcclxuICAgICAgfVxyXG4gICAgICAubWF0LWNhbGVuZGFyLXRhYmxlIHtcclxuICAgICAgICBoZWlnaHQ6IDEwMCU7XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1jYWxlbmRhci1oZWFkZXIge1xyXG4gICAgICAgIGNvbG9yOiBibGFjaztcclxuICAgICAgICBwYWRkaW5nOiAwcHg7XHJcbiAgICAgICAgbWFyZ2luLWJvdHRvbTogNXB4O1xyXG4gICAgICAgIC5tYXQtY2FsZW5kYXItY29udHJvbHMge1xyXG4gICAgICAgICAgbWFyZ2luOiAwcHg7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIC5tYXQtY2FsZW5kYXItYXJyb3cge1xyXG4gICAgICAgICAgbWFyZ2luLWxlZnQ6IDhweDtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1jYWxlbmRhci10YWJsZS1oZWFkZXIgdGgge1xyXG4gICAgICAgIGZvbnQtc2l6ZTogMTJweDtcclxuICAgICAgfVxyXG5cclxuICAgICAgLm1hdC1jYWxlbmRhci1wZXJpb2QtYnV0dG9uIHtcclxuICAgICAgICBmb250LXNpemU6IDE2cHg7XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1jYWxlbmRhci1ib2R5LXNlbGVjdGVkIHtcclxuICAgICAgICBib3JkZXItY29sb3I6IHZhcigtLWJsYWNrLCBibGFjayk7XHJcbiAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tYmxhY2ssIGJsYWNrKTtcclxuICAgICAgICBjb2xvcjogdmFyKC0teWVsbG93LCB5ZWxsb3cpO1xyXG4gICAgICAgICY6aG92ZXIge1xyXG4gICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tYmxhY2ssIGJsYWNrKVxyXG4gICAgICAgIH1cclxuICAgICAgICAmLm1hdC1jYWxlbmRhci1ib2R5LXRvZGF5IHtcclxuICAgICAgICAgIGJvcmRlcjogbm9uZTtcclxuICAgICAgICAgIGJveC1zaGFkb3c6IG5vbmU7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIG1hdC1tb250aC12aWV3IC5tYXQtY2FsZW5kYXItYm9keS1jZWxsLWNvbnRlbnQge1xyXG4gICAgICAgIHdpZHRoOiAyOHB4O1xyXG4gICAgICAgIGhlaWdodDogMjhweDtcclxuICAgICAgfVxyXG4gICAgICB0ZDpub3QoLm1hdC1jYWxlbmRhci1ib2R5LWRpc2FibGVkKSAubWF0LWNhbGVuZGFyLWJvZHktY2VsbC1jb250ZW50IHtcclxuICAgICAgICAmOm5vdCgubWF0LWNhbGVuZGFyLWJvZHktc2VsZWN0ZWQpOmhvdmVyIHtcclxuICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLWxpZ2h0R3JleSwgI0Q5RDlEOSkgIWltcG9ydGFudDtcclxuICAgICAgICB9XHJcbiAgICAgICAgbWF0LW11bHRpLXllYXItdmlldyAubWF0LWNhbGVuZGFyLWJvZHktY2VsbC1jb250ZW50LFxyXG4gICAgICAgIG1hdC15ZWFyLXZpZXcgLm1hdC1jYWxlbmRhci1ib2R5LWNlbGwtY29udGVudCB7XHJcbiAgICAgICAgICB3aWR0aDogNTVweDtcclxuICAgICAgICAgIGhlaWdodDogMzNweDtcclxuICAgICAgICB9XHJcbiAgICAgICAgLm1hdC1jYWxlbmRhci1wZXJpb2QtYnV0dG9uIHtcclxuICAgICAgICAgIHBhZGRpbmc6IDBweDtcclxuICAgICAgICAgIGhlaWdodDogMzRweDtcclxuICAgICAgICAgIHdpZHRoOiA5NHB4O1xyXG4gICAgICAgICAgJjpob3ZlciB7XHJcbiAgICAgICAgICAgIGJhY2tncm91bmQ6ICMwMDAwMDAxMjtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICBgO1xyXG4gIH1cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICAmLmRpc2FibGVkIHtcclxuICAgICAgICBjdXJzb3I6IG5vdC1hbGxvd2VkO1xyXG4gICAgICB9XHJcbiAgICAgIC5kaXNhYmxlZCB7XHJcbiAgICAgICAgY3Vyc29yOiBub3QtYWxsb3dlZDtcclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcbn1cclxuIl19