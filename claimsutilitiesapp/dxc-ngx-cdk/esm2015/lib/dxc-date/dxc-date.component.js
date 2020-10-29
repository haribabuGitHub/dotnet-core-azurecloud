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
        // this.calendarIconSrc =  this.theme === 'light' ? "../../assets/calendar.svg" : "../../assets/calendar_dark.svg";
        this.calendarIconSrc = this.theme === 'light' ? "assets/calendar.svg" : "../../assets/calendar_dark.svg";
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWRhdGUuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLWRhdGUvZHhjLWRhdGUuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUNMLFNBQVMsRUFFVCxLQUFLLEVBQ0wsTUFBTSxFQUNOLFlBQVksRUFDWixXQUFXLEVBRVgsU0FBUyxHQUVWLE1BQU0sZUFBZSxDQUFDO0FBRXZCLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUN2QyxPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sVUFBVSxDQUFDO0FBRXBDLE9BQU8sS0FBSyxjQUFjLE1BQU0sUUFBUSxDQUFDO0FBQ3pDLE9BQU8sRUFBRSxXQUFXLEVBQUUsTUFBTSw4QkFBOEIsQ0FBQztBQUUzRCxPQUFPLEVBQUUsaUJBQWlCLEVBQUUsTUFBTSx3QkFBd0IsQ0FBQzs7TUFDckQsTUFBTSxHQUFHLGNBQWM7QUFXN0IsTUFBTSxPQUFPLGdCQUFnQjs7OztJQXdEM0IsWUFBb0IsS0FBZTtRQUFmLFVBQUssR0FBTCxLQUFLLENBQVU7UUFyRDFCLFdBQU0sR0FBVyxZQUFZLENBQUM7UUFFOUIsVUFBSyxHQUFXLE9BQU8sQ0FBQztRQVdoQixrQkFBYSxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBQzNELFdBQU0sR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUdyQyxZQUFPLEdBQVksSUFBSSxDQUFDO1FBQ3pCLFdBQU0sR0FBWSxLQUFLLENBQUM7UUFDeEIsZUFBVSxHQUFZLEtBQUssQ0FBQztRQUUzRCxrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLEtBQUssRUFBRSxJQUFJO1lBQ1gsTUFBTSxFQUFFLFlBQVk7WUFDcEIsS0FBSyxFQUFFLElBQUk7WUFDWCxLQUFLLEVBQUUsT0FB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LE1BQU07d0JBRU4sV0FBVyxTQUFDLE9BQU87c0JBQ25CLFdBQVcsU0FBQyxpQkFBaUI7cUJBQzdCLFdBQVcsU0FBQyxnQkFBZ0I7eUJBQzVCLFdBQVcsU0FBQyxnQkFBZ0I7MEJBeUI1QixTQUFTLFNBQUMsaUJBQWlCLEVBQUUsRUFBQyxNQUFNLEVBQUUsS0FBSyxFQUFDOzJCQUM1QyxTQUFTLFNBQUMsYUFBYSxFQUFFLEVBQUMsTUFBTSxFQUFFLEtBQUssRUFBQzs7OztJQTlDekMsaUNBQW9COztJQUNwQixrQ0FBdUM7O0lBQ3ZDLGlDQUF1Qjs7SUFDdkIsaUNBQWlDOztJQUNqQyxtQ0FBeUI7O0lBQ3pCLGdDQUFzQjs7SUFDdEIsb0NBQTJCOztJQUMzQixvQ0FBMkI7O0lBQzNCLHlDQUErQjs7SUFDL0IsbUNBQTBCOztJQUMxQix5Q0FBZ0M7O0lBQ2hDLGtDQUFxQjs7SUFDckIsZ0NBQXNCOztJQUV0Qix5Q0FBNEU7O0lBQzVFLGtDQUFxRTs7SUFFckUscUNBQWdDOztJQUNoQyxtQ0FBd0Q7O0lBQ3hELGtDQUF1RDs7SUFDdkQsc0NBQTJEOztJQUUzRCx5Q0FjRzs7SUFFSCx5Q0FBc0I7O0lBQ3RCLHFDQUFrQjs7SUFDbEIsMkNBQXdCOztJQUN4QiwwQ0FBb0I7O0lBRXBCLGdEQUEwQjs7SUFFMUIsdUNBQThFOztJQUM5RSx3Q0FBNkU7Ozs7O0lBRTdFLGtDQUFtRDs7Ozs7SUFFbkQsMENBQXdDOzs7OztJQUN4Qyw2Q0FBMkM7Ozs7O0lBQzNDLDRDQUEwQzs7Ozs7SUFFOUIsaUNBQXVCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgT25DaGFuZ2VzLFxyXG4gIElucHV0LFxyXG4gIE91dHB1dCxcclxuICBFdmVudEVtaXR0ZXIsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgT25Jbml0LFxyXG4gIFZpZXdDaGlsZCxcclxuICBTaW1wbGVDaGFuZ2VzLFxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcblxyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tIFwicnhqc1wiO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gXCIuLi91dGlsc1wiO1xyXG5cclxuaW1wb3J0ICogYXMgbW9tZW50SW1wb3J0ZWQgZnJvbSBcIm1vbWVudFwiO1xyXG5pbXBvcnQgeyBNYXRDYWxlbmRhciB9IGZyb20gJ0Bhbmd1bGFyL21hdGVyaWFsL2RhdGVwaWNrZXInO1xyXG5pbXBvcnQgeyBNb21lbnQgfSBmcm9tICdtb21lbnQnO1xyXG5pbXBvcnQgeyBNZGVQb3BvdmVyVHJpZ2dlciB9IGZyb20gJ0BtYXRlcmlhbC1leHRlbmRlZC9tZGUnO1xyXG5jb25zdCBtb21lbnQgPSBtb21lbnRJbXBvcnRlZDtcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1kYXRlXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtZGF0ZS5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW1xyXG4gICAgXCIuL2R4Yy1saWdodC1kYXRlLnNjc3NcIixcclxuICAgIFwiLi9keGMtZGFyay1kYXRlLnNjc3NcIlxyXG4gIF0sXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHNdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNEYXRlQ29tcG9uZW50IGltcGxlbWVudHMgT25DaGFuZ2VzLCBPbkluaXQge1xyXG5cclxuICBASW5wdXQoKSB2YWx1ZTogYW55O1xyXG4gIEBJbnB1dCgpIGZvcm1hdDogc3RyaW5nID0gJ2RkLU1NLXl5eXknO1xyXG4gIEBJbnB1dCgpIGxhYmVsOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgdGhlbWU6IHN0cmluZyA9ICdsaWdodCc7XHJcbiAgQElucHV0KCkgaWNvblNyYzogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIG5hbWU6IHN0cmluZztcclxuICBASW5wdXQoKSBkaXNhYmxlZDogYm9vbGVhbjtcclxuICBASW5wdXQoKSByZXF1aXJlZDogYm9vbGVhbjtcclxuICBASW5wdXQoKSBhc3Npc3RpdmVUZXh0OiBzdHJpbmc7XHJcbiAgQElucHV0KCkgaW52YWxpZDogYm9vbGVhbjtcclxuICBASW5wdXQoKSBkaXNhYmxlUmlwcGxlOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIG1hcmdpbjogYW55O1xyXG4gIEBJbnB1dCgpIHNpemU6IHN0cmluZztcclxuXHJcbiAgQE91dHB1dCgpIHB1YmxpYyBvbklucHV0Q2hhbmdlOiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBwdWJsaWMgb25CbHVyOiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICBASG9zdEJpbmRpbmcoXCJjbGFzc1wiKSBjbGFzc05hbWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuZHhjLWxpZ2h0XCIpIGlzTGlnaHQ6IGJvb2xlYW4gPSB0cnVlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmR4Yy1kYXJrXCIpIGlzRGFyazogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmRpc2FibGVkXCIpIGlzRGlzYWJsZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICB2YWx1ZTogbnVsbCxcclxuICAgIGZvcm1hdDogXCJkZC1NTS15eXl5XCIsXHJcbiAgICBsYWJlbDogbnVsbCxcclxuICAgIHRoZW1lOiBcImxpZ2h0XCIsXHJcbiAgICBpY29uU3JjOiBudWxsLFxyXG4gICAgbmFtZTogbnVsbCxcclxuICAgIGRpc2FibGVkOiBmYWxzZSxcclxuICAgIHJlcXVpcmVkOiBmYWxzZSxcclxuICAgIGFzc2lzdGl2ZVRleHQ6IG51bGwsXHJcbiAgICBpbnZhbGlkOiBmYWxzZSxcclxuICAgIGRpc2FibGVSaXBwbGU6IGZhbHNlLFxyXG4gICAgbWFyZ2luOiBudWxsLFxyXG4gICAgc2l6ZTogXCJtZWRpdW1cIlxyXG4gIH0pO1xyXG5cclxuICByZW5kZXJlZFZhbHVlOiBzdHJpbmc7XHJcbiAgZGF0ZVZhbHVlOiBNb21lbnQ7XHJcbiAgY2FsZW5kYXJJY29uU3JjOiBzdHJpbmc7XHJcbiAgcG9wT3Zlck9mZnNldFg6IGFueTtcclxuXHJcbiAgY2FsZW5kYXJEeW5hbWljU3R5bGU6IGFueTtcclxuXHJcbiAgQFZpZXdDaGlsZChNZGVQb3BvdmVyVHJpZ2dlciwge3N0YXRpYzogZmFsc2V9KSBfZHhjVHJpZ2dlcjogTWRlUG9wb3ZlclRyaWdnZXI7XHJcbiAgQFZpZXdDaGlsZCgnZHhjQ2FsZW5kYXInLCB7c3RhdGljOiBmYWxzZX0pIF9keGNDYWxlbmRhcjogTWF0Q2FsZW5kYXI8TW9tZW50PjtcclxuXHJcbiAgcHJpdmF0ZSBfc2l6ZXMgPSBbJ21lZGl1bScsICdsYXJnZScsICdmaWxsUGFyZW50J107XHJcblxyXG4gIHByaXZhdGUgX2lzT3BlbkNsaWNrZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBwcml2YXRlIF9pc0NhbGVuZGFyT3BlbmVkOiBib29sZWFuID0gZmFsc2U7XHJcbiAgcHJpdmF0ZSBfaXNTZWxlY3RpbmdEYXRlOiBib29sZWFuID0gZmFsc2U7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzKSB7fVxyXG5cclxuICBwcml2YXRlIGNhbGN1bGF0ZUNvbXBvbmVudFZhbHVlcygpOiB2b2lkIHtcclxuICAgIHRoaXMuc2l6ZSA9IHRoaXMuc2l6ZSA/IHRoaXMuX3NpemVzLmZpbmQoaXRlbSA9PiBpdGVtPT09dGhpcy5zaXplKSA6ICdtZWRpdW0nO1xyXG4gICAgdGhpcy5wb3BPdmVyT2Zmc2V0WCA9IHRoaXMuc2l6ZT09PSdmaWxsUGFyZW50JyA/IG51bGwgOiAnMTMwJztcclxuXHJcbiAgICB0aGlzLmlzRGlzYWJsZWQgPSB0aGlzLmRpc2FibGVkO1xyXG4gICAgdGhpcy5mb3JtYXQgPSB0aGlzLmZvcm1hdCA/IHRoaXMuZm9ybWF0IDogdGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkuZm9ybWF0O1xyXG5cclxuICAgIHRoaXMucmVuZGVyZWRWYWx1ZSA9IHRoaXMudmFsdWU7XHJcbiAgICB0aGlzLmRhdGVWYWx1ZSA9IHRoaXMuZ2V0TW9tZW50VmFsdWUodGhpcy5yZW5kZXJlZFZhbHVlLCB0aGlzLmZvcm1hdCk7XHJcbiAgICAvLyB0aGlzLmNhbGVuZGFySWNvblNyYyA9ICB0aGlzLnRoZW1lID09PSAnbGlnaHQnID8gXCIuLi8uLi9hc3NldHMvY2FsZW5kYXIuc3ZnXCIgOiBcIi4uLy4uL2Fzc2V0cy9jYWxlbmRhcl9kYXJrLnN2Z1wiO1xyXG4gICAgdGhpcy5jYWxlbmRhckljb25TcmMgPSB0aGlzLnRoZW1lID09PSAnbGlnaHQnID8gXCJhc3NldHMvY2FsZW5kYXIuc3ZnXCIgOiBcIi4uLy4uL2Fzc2V0cy9jYWxlbmRhcl9kYXJrLnN2Z1wiO1xyXG5cclxuXHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkluaXQoKTogdm9pZCB7XHJcbiAgICB0aGlzLmNhbGN1bGF0ZUNvbXBvbmVudFZhbHVlcygpO1xyXG5cclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgICB0aGlzLmNhbGVuZGFyRHluYW1pY1N0eWxlID0gYCR7dGhpcy5nZXRDYWxlbmRhckNvbnRlbnRTdHlsZSgpfWA7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgaWYgKHRoaXMudGhlbWUgPT09IFwiZGFya1wiKSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IGZhbHNlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IHRydWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSB0cnVlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IGZhbHNlO1xyXG4gICAgfVxyXG5cclxuICAgIHRoaXMuY2FsY3VsYXRlQ29tcG9uZW50VmFsdWVzKCk7XHJcblxyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcblxyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICAgIHRoaXMuY2FsZW5kYXJEeW5hbWljU3R5bGUgPSBgJHt0aGlzLmdldENhbGVuZGFyQ29udGVudFN0eWxlKCl9YDtcclxuICB9XHJcblxyXG4gIG9uSW5wdXRDaGFuZ2VIYW5kbGVyKHZhbHVlOiBzdHJpbmcpe1xyXG4gICAgaWYgKHRoaXMuX2lzQ2FsZW5kYXJPcGVuZWQpIHRoaXMuY2xvc2VDYWxlbmRhcigpO1xyXG4gICAgbGV0IF9kYXRlVmFsdWUgPSB0aGlzLmdldE1vbWVudFZhbHVlKHZhbHVlLCB0aGlzLmZvcm1hdCk7XHJcbiAgICBsZXQgX2RhdGVSZXR1cm4gPSB7XHJcbiAgICAgIHN0cmluZ1ZhbHVlOiB2YWx1ZSxcclxuICAgICAgZGF0ZVZhbHVlOiBfZGF0ZVZhbHVlLmlzVmFsaWQoKSA/IF9kYXRlVmFsdWUudG9EYXRlKCkgOiBudWxsXHJcbiAgICB9XHJcbiAgICB0aGlzLm9uSW5wdXRDaGFuZ2UuZW1pdChfZGF0ZVJldHVybik7XHJcblxyXG4gICAgaWYgKCF0aGlzLnZhbHVlKSB7XHJcbiAgICAgIHRoaXMucmVuZGVyZWRWYWx1ZSA9IHZhbHVlO1xyXG4gICAgICB0aGlzLmRhdGVWYWx1ZSA9IF9kYXRlVmFsdWU7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBvblNlbGVjdGVkQ2hhbmdlSGFuZGxlcih2YWx1ZTogTW9tZW50KSB7XHJcbiAgICBsZXQgX3N0cmluZ1ZhbHVlID0gdGhpcy5nZXREYXRlU3RyaW5nVmFsdWUodmFsdWUsIHRoaXMuZm9ybWF0KTtcclxuICAgIGxldCBfZGF0ZVJldHVybiA9IHtcclxuICAgICAgc3RyaW5nVmFsdWU6IF9zdHJpbmdWYWx1ZSxcclxuICAgICAgZGF0ZVZhbHVlOiB2YWx1ZS5pc1ZhbGlkKCkgPyB2YWx1ZS50b0RhdGUoKSA6IG51bGxcclxuICAgIH1cclxuICAgIHRoaXMub25JbnB1dENoYW5nZS5lbWl0KF9kYXRlUmV0dXJuKTtcclxuICAgIGlmICghdGhpcy52YWx1ZSkge1xyXG4gICAgICB0aGlzLmRhdGVWYWx1ZSA9IHZhbHVlO1xyXG4gICAgICB0aGlzLnJlbmRlcmVkVmFsdWUgPSBfc3RyaW5nVmFsdWU7XHJcbiAgICB9XHJcbiAgICB0aGlzLmNsb3NlQ2FsZW5kYXIoKTtcclxuICB9XHJcblxyXG4gIG9uQmx1ckhhbmRsZXIodmFsdWU6IHN0cmluZyl7XHJcbiAgICB0aGlzLm9uQmx1ci5lbWl0KHZhbHVlKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkNsaWNrT3V0c2lkZUhhbmRsZXIoKSB7XHJcbiAgICBpZiAodGhpcy5faXNDYWxlbmRhck9wZW5lZCkge1xyXG4gICAgICAgIGlmICghdGhpcy5faXNPcGVuQ2xpY2tlZCAmJiAhdGhpcy5faXNTZWxlY3RpbmdEYXRlKSB7XHJcbiAgICAgICAgdGhpcy5jbG9zZUNhbGVuZGFyKCk7XHJcbiAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgdGhpcy5faXNPcGVuQ2xpY2tlZD1mYWxzZTtcclxuICAgICAgICB0aGlzLl9pc1NlbGVjdGluZ0RhdGU9ZmFsc2U7XHJcbiAgICAgIH1cclxuICAgIH1cclxuICB9XHJcblxyXG4gIHB1YmxpYyBvcGVuQ2FsZW5kYXIoZXZlbnQ6IGFueSkge1xyXG4gICAgdGhpcy5fZHhjQ2FsZW5kYXIuYWN0aXZlRGF0ZSA9IHRoaXMuZGF0ZVZhbHVlLmlzVmFsaWQoKSA/IHRoaXMuZGF0ZVZhbHVlIDogbW9tZW50KCk7XHJcbiAgICB0aGlzLl9keGNDYWxlbmRhci5jdXJyZW50Vmlldz0nbW9udGgnO1xyXG4gICAgdGhpcy5fZHhjVHJpZ2dlci5vcGVuUG9wb3ZlcigpO1xyXG4gICAgdGhpcy5yZXNldENhbGVuZGFyU3RhdGUodHJ1ZSk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgY2xvc2VDYWxlbmRhcigpIHtcclxuICAgIHRoaXMuX2R4Y1RyaWdnZXIuY2xvc2VQb3BvdmVyKCk7XHJcbiAgICB0aGlzLnJlc2V0Q2FsZW5kYXJTdGF0ZSgpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uU2VsZWN0aW5nRGF0ZUhhbmRsZXIoKSB7XHJcbiAgICB0aGlzLl9pc1NlbGVjdGluZ0RhdGU9dHJ1ZTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgcmVzZXRDYWxlbmRhclN0YXRlKHZhbHVlOiBib29sZWFuID0gZmFsc2UpIHtcclxuICAgIHRoaXMuX2lzT3BlbkNsaWNrZWQ9dGhpcy5faXNDYWxlbmRhck9wZW5lZD10aGlzLl9pc1NlbGVjdGluZ0RhdGU9dmFsdWU7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGdldE1vbWVudFZhbHVlKHZhbHVlOnN0cmluZywgZm9ybWF0OnN0cmluZyl7XHJcbiAgICByZXR1cm4gbW9tZW50KHZhbHVlLCBmb3JtYXQudG9VcHBlckNhc2UoKSwgdHJ1ZSk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGdldERhdGVTdHJpbmdWYWx1ZSh2YWx1ZTpNb21lbnQsIGZvcm1hdDpzdHJpbmcpe1xyXG4gICAgcmV0dXJuIHZhbHVlLmZvcm1hdChmb3JtYXQudG9VcHBlckNhc2UoKSk7XHJcbiAgfVxyXG5cclxuICBnZXRDYWxlbmRhckNvbnRlbnRTdHlsZSAoKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICB3aWR0aDogMjk3cHg7XHJcbiAgICAgIGJhY2tncm91bmQ6IHdoaXRlO1xyXG5cclxuICAgICAgLm1hdC1jYWxlbmRhciB7XHJcbiAgICAgICAgd2lkdGg6IDEwMCU7XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1jYWxlbmRhci1jb250ZW50IHtcclxuICAgICAgICBoZWlnaHQ6IDg4JTtcclxuICAgICAgfVxyXG4gICAgICAubWF0LWNhbGVuZGFyLXRhYmxlIHtcclxuICAgICAgICBoZWlnaHQ6IDEwMCU7XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1jYWxlbmRhci1oZWFkZXIge1xyXG4gICAgICAgIGNvbG9yOiBibGFjaztcclxuICAgICAgICBwYWRkaW5nOiAwcHg7XHJcbiAgICAgICAgbWFyZ2luLWJvdHRvbTogNXB4O1xyXG4gICAgICAgIC5tYXQtY2FsZW5kYXItY29udHJvbHMge1xyXG4gICAgICAgICAgbWFyZ2luOiAwcHg7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIC5tYXQtY2FsZW5kYXItYXJyb3cge1xyXG4gICAgICAgICAgbWFyZ2luLWxlZnQ6IDhweDtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1jYWxlbmRhci10YWJsZS1oZWFkZXIgdGgge1xyXG4gICAgICAgIGZvbnQtc2l6ZTogMTJweDtcclxuICAgICAgfVxyXG5cclxuICAgICAgLm1hdC1jYWxlbmRhci1wZXJpb2QtYnV0dG9uIHtcclxuICAgICAgICBmb250LXNpemU6IDE2cHg7XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1jYWxlbmRhci1ib2R5LXNlbGVjdGVkIHtcclxuICAgICAgICBib3JkZXItY29sb3I6IHZhcigtLWJsYWNrLCBibGFjayk7XHJcbiAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tYmxhY2ssIGJsYWNrKTtcclxuICAgICAgICBjb2xvcjogdmFyKC0teWVsbG93LCB5ZWxsb3cpO1xyXG4gICAgICAgICY6aG92ZXIge1xyXG4gICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tYmxhY2ssIGJsYWNrKVxyXG4gICAgICAgIH1cclxuICAgICAgICAmLm1hdC1jYWxlbmRhci1ib2R5LXRvZGF5IHtcclxuICAgICAgICAgIGJvcmRlcjogbm9uZTtcclxuICAgICAgICAgIGJveC1zaGFkb3c6IG5vbmU7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIG1hdC1tb250aC12aWV3IC5tYXQtY2FsZW5kYXItYm9keS1jZWxsLWNvbnRlbnQge1xyXG4gICAgICAgIHdpZHRoOiAyOHB4O1xyXG4gICAgICAgIGhlaWdodDogMjhweDtcclxuICAgICAgfVxyXG4gICAgICB0ZDpub3QoLm1hdC1jYWxlbmRhci1ib2R5LWRpc2FibGVkKSAubWF0LWNhbGVuZGFyLWJvZHktY2VsbC1jb250ZW50IHtcclxuICAgICAgICAmOm5vdCgubWF0LWNhbGVuZGFyLWJvZHktc2VsZWN0ZWQpOmhvdmVyIHtcclxuICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLWxpZ2h0R3JleSwgI0Q5RDlEOSkgIWltcG9ydGFudDtcclxuICAgICAgICB9XHJcbiAgICAgICAgbWF0LW11bHRpLXllYXItdmlldyAubWF0LWNhbGVuZGFyLWJvZHktY2VsbC1jb250ZW50LFxyXG4gICAgICAgIG1hdC15ZWFyLXZpZXcgLm1hdC1jYWxlbmRhci1ib2R5LWNlbGwtY29udGVudCB7XHJcbiAgICAgICAgICB3aWR0aDogNTVweDtcclxuICAgICAgICAgIGhlaWdodDogMzNweDtcclxuICAgICAgICB9XHJcbiAgICAgICAgLm1hdC1jYWxlbmRhci1wZXJpb2QtYnV0dG9uIHtcclxuICAgICAgICAgIHBhZGRpbmc6IDBweDtcclxuICAgICAgICAgIGhlaWdodDogMzRweDtcclxuICAgICAgICAgIHdpZHRoOiA5NHB4O1xyXG4gICAgICAgICAgJjpob3ZlciB7XHJcbiAgICAgICAgICAgIGJhY2tncm91bmQ6ICMwMDAwMDAxMjtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICBgO1xyXG4gIH1cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICAmLmRpc2FibGVkIHtcclxuICAgICAgICBjdXJzb3I6IG5vdC1hbGxvd2VkO1xyXG4gICAgICB9XHJcbiAgICAgIC5kaXNhYmxlZCB7XHJcbiAgICAgICAgY3Vyc29yOiBub3QtYWxsb3dlZDtcclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcbn1cclxuIl19