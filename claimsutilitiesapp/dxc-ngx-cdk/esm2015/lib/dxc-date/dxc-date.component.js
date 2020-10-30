/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-date/dxc-date.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, Output, EventEmitter, HostBinding, ViewChild, ElementRef, } from "@angular/core";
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
     * @param {?} elem
     */
    constructor(utils, elem) {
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
        setTimeout((/**
         * @return {?}
         */
        () => {
            this._calendarElemRef['_moveFocusOnNextTick'] = true;
        }), 100);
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
                template: "  <dxc-input-text\r\n    [label]=\"label\"\r\n    [required]=\"required\"\r\n    [value]=\"renderedValue\"\r\n    [invalid]=\"invalid\"\r\n    [assistiveText]=\"assistiveText\"\r\n    [suffixIconSrc]=\"calendarIconSrc\"\r\n    (onChange)=\"onInputChangeHandler($event)\"\r\n    (onBlur)=\"onBlurHandler($event)\"\r\n    (onClickSuffix)=\"openCalendar($event)\"\r\n    [margin]=\"margin\"\r\n    [size]=\"size\"\r\n    [placeholder]=\"format\"\r\n    [mdePopoverTriggerFor]=\"dxcPopover\"\r\n    mdePopoverTriggerOn=\"none\"\r\n    [mdePopoverOffsetX]=\"popOverOffsetX\"\r\n    [mdePopoverPositionX]=\"'before'\"\r\n  ></dxc-input-text>\r\n\r\n  <mde-popover #dxcPopover=\"mdePopover\"\r\n  [mdeFocusTrapAutoCaptureEnabled]=\"true\" [mdeFocusTrapEnabled]=\"true\"\r\n  [mdePopoverOverlapTrigger]=\"false\"\r\n    [mdePopoverCloseOnClick]=\"false\" [mdePopoverArrowWidth]=\"0\" >\r\n    <div [class]=\"calendarDynamicStyle\" tabindex=\"0\">\r\n      <dxc-box theme size=\"fillParent\" padding=\"xsmall\" >\r\n        <mat-calendar #dxcCalendar tabindex=\"0\"\r\n          [selected]=\"dateValue\"\r\n          (selectedChange)=\"onSelectedChangeHandler($event)\"\r\n          (yearSelected)=\"onSelectingDateHandler()\"\r\n          (monthSelected)=\"onSelectingDateHandler()\"\r\n          (clickOutside)=\"onClickOutsideHandler()\"\r\n          >\r\n        </mat-calendar>\r\n      </dxc-box>\r\n    </div>\r\n  </mde-popover>\r\n",
                providers: [CssUtils],
                styles: [":host.dxc-light ::ng-deep .mat-form-field-infix .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-hint{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-empty mat-label{color:var(--darkGrey,#666)}:host.dxc-light ::ng-deep .mat-form-field-invalid.mat-focused .mat-form-field-empty mat-label{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--darkRed,#d0011b)}:host.dxc-light ::ng-deep label.mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--black,#000)}:host.dxc-light ::ng-deep .mat-icon-button:hover .mat-button-ripple{background-color:var(--darkGrey,#666);opacity:.25}:host.dxc-light .mat-form-field.disabled{opacity:.3;pointer-events:none}", ":host.dxc-dark .mat-hint,:host.dxc-dark mat-form-field:not(.mat-form-field-invalid),:host.dxc-dark mat-label{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark input{caret-color:var(--white,#fff);color:var(--white,#fff)}:host.dxc-dark input::-webkit-input-placeholder{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark input::-moz-placeholder{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark input:-ms-input-placeholder{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark input::-ms-input-placeholder{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark input::placeholder{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark .mat-focused .mat-form-field-empty mat-label{color:var(--white,#fff)}:host.dxc-dark label.mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--white,#fff)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-prefix span,:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-suffix span{color:var(--yellow,#ffed00)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-ripple{background-color:var(--white,#fff)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-underline{background-color:var(--white,#fff)}:host.dxc-dark .mat-form-field.disabled{pointer-events:none}:host.dxc-dark .mat-form-field.disabled .mat-form-field-suffix{opacity:.3}:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-form-field-label-wrapper label mat-label,:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-hint,:host.dxc-dark .mat-form-field.disabled ::ng-deep input{color:var(--darkGrey,#666)}:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-form-field-ripple,:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-form-field-underline{background-color:var(--darkGrey,#666)}:host.dxc-dark ::ng-deep .mat-form-field-infix .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-focused .mat-form-field-empty mat-label{color:var(--white,#fff)}:host.dxc-dark ::ng-deep label.mat-form-field-label.mat-form-field-empty{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark ::ng-deep label.mat-form-field-label:not(.mat-form-field-empty){color:var(--white,#fff)}:host.dxc-dark ::ng-deep .mat-icon-button:hover .mat-button-ripple{background-color:var(--white,#fff);opacity:.25}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-ripple{background-color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-hint{color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-empty mat-label{color:var(--lightGrey,#d9d9d9)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid.mat-focused .mat-form-field-empty mat-label{color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--lightRed,#ff6161)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-underline{background-color:var(--lightRed,#ff6161)}"]
            }] }
];
/** @nocollapse */
DxcDateComponent.ctorParameters = () => [
    { type: CssUtils },
    { type: ElementRef }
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
    _dxcCalendar: [{ type: ViewChild, args: ['dxcCalendar', { static: false },] }],
    _calendarElemRef: [{ type: ViewChild, args: ['dxcCalendar', { static: false },] }]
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWRhdGUuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLWRhdGUvZHhjLWRhdGUuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUNMLFNBQVMsRUFFVCxLQUFLLEVBQ0wsTUFBTSxFQUNOLFlBQVksRUFDWixXQUFXLEVBRVgsU0FBUyxFQUVULFVBQVUsR0FDWCxNQUFNLGVBQWUsQ0FBQztBQUV2QixPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQzlCLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUVwQyxPQUFPLEtBQUssY0FBYyxNQUFNLFFBQVEsQ0FBQztBQUN6QyxPQUFPLEVBQUUsV0FBVyxFQUFFLE1BQU0sOEJBQThCLENBQUM7QUFFM0QsT0FBTyxFQUFFLGlCQUFpQixFQUFFLE1BQU0sd0JBQXdCLENBQUM7O01BRXJELE1BQU0sR0FBRyxjQUFjO0FBVzdCLE1BQU0sT0FBTyxnQkFBZ0I7Ozs7O0lBMEQzQixZQUFvQixLQUFlLEVBQUUsSUFBZ0I7UUFBakMsVUFBSyxHQUFMLEtBQUssQ0FBVTtRQXZEMUIsV0FBTSxHQUFXLFlBQVksQ0FBQztRQUU5QixVQUFLLEdBQVcsT0FBTyxDQUFDO1FBV2hCLGtCQUFhLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7UUFDM0QsV0FBTSxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBR3JDLFlBQU8sR0FBWSxJQUFJLENBQUM7UUFDekIsV0FBTSxHQUFZLEtBQUssQ0FBQztRQUN4QixlQUFVLEdBQVksS0FBSyxDQUFDO1FBRTNELGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsS0FBSyxFQUFFLElBQUk7WUFDWCxNQUFNLEVBQUUsWUFBWTtZQUNwQixLQUFLLEVBQUUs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ImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIE9uQ2hhbmdlcyxcclxuICBJbnB1dCxcclxuICBPdXRwdXQsXHJcbiAgRXZlbnRFbWl0dGVyLFxyXG4gIEhvc3RCaW5kaW5nLFxyXG4gIE9uSW5pdCxcclxuICBWaWV3Q2hpbGQsXHJcbiAgU2ltcGxlQ2hhbmdlcyxcclxuICBFbGVtZW50UmVmLFxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcblxyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tIFwicnhqc1wiO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gXCIuLi91dGlsc1wiO1xyXG5cclxuaW1wb3J0ICogYXMgbW9tZW50SW1wb3J0ZWQgZnJvbSBcIm1vbWVudFwiO1xyXG5pbXBvcnQgeyBNYXRDYWxlbmRhciB9IGZyb20gJ0Bhbmd1bGFyL21hdGVyaWFsL2RhdGVwaWNrZXInO1xyXG5pbXBvcnQgeyBNb21lbnQgfSBmcm9tICdtb21lbnQnO1xyXG5pbXBvcnQgeyBNZGVQb3BvdmVyVHJpZ2dlciB9IGZyb20gJ0BtYXRlcmlhbC1leHRlbmRlZC9tZGUnO1xyXG5pbXBvcnQgeyB0aW1lb3V0IH0gZnJvbSAncnhqcy9vcGVyYXRvcnMnO1xyXG5jb25zdCBtb21lbnQgPSBtb21lbnRJbXBvcnRlZDtcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1kYXRlXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtZGF0ZS5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW1xyXG4gICAgXCIuL2R4Yy1saWdodC1kYXRlLnNjc3NcIixcclxuICAgIFwiLi9keGMtZGFyay1kYXRlLnNjc3NcIlxyXG4gIF0sXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHNdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNEYXRlQ29tcG9uZW50IGltcGxlbWVudHMgT25DaGFuZ2VzLCBPbkluaXQge1xyXG5cclxuICBASW5wdXQoKSB2YWx1ZTogYW55O1xyXG4gIEBJbnB1dCgpIGZvcm1hdDogc3RyaW5nID0gJ2RkLU1NLXl5eXknO1xyXG4gIEBJbnB1dCgpIGxhYmVsOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgdGhlbWU6IHN0cmluZyA9ICdsaWdodCc7XHJcbiAgQElucHV0KCkgaWNvblNyYzogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIG5hbWU6IHN0cmluZztcclxuICBASW5wdXQoKSBkaXNhYmxlZDogYm9vbGVhbjtcclxuICBASW5wdXQoKSByZXF1aXJlZDogYm9vbGVhbjtcclxuICBASW5wdXQoKSBhc3Npc3RpdmVUZXh0OiBzdHJpbmc7XHJcbiAgQElucHV0KCkgaW52YWxpZDogYm9vbGVhbjtcclxuICBASW5wdXQoKSBkaXNhYmxlUmlwcGxlOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIG1hcmdpbjogYW55O1xyXG4gIEBJbnB1dCgpIHNpemU6IHN0cmluZztcclxuXHJcbiAgQE91dHB1dCgpIHB1YmxpYyBvbklucHV0Q2hhbmdlOiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBwdWJsaWMgb25CbHVyOiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICBASG9zdEJpbmRpbmcoXCJjbGFzc1wiKSBjbGFzc05hbWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuZHhjLWxpZ2h0XCIpIGlzTGlnaHQ6IGJvb2xlYW4gPSB0cnVlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmR4Yy1kYXJrXCIpIGlzRGFyazogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmRpc2FibGVkXCIpIGlzRGlzYWJsZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICB2YWx1ZTogbnVsbCxcclxuICAgIGZvcm1hdDogXCJkZC1NTS15eXl5XCIsXHJcbiAgICBsYWJlbDogbnVsbCxcclxuICAgIHRoZW1lOiBcImxpZ2h0XCIsXHJcbiAgICBpY29uU3JjOiBudWxsLFxyXG4gICAgbmFtZTogbnVsbCxcclxuICAgIGRpc2FibGVkOiBmYWxzZSxcclxuICAgIHJlcXVpcmVkOiBmYWxzZSxcclxuICAgIGFzc2lzdGl2ZVRleHQ6IG51bGwsXHJcbiAgICBpbnZhbGlkOiBmYWxzZSxcclxuICAgIGRpc2FibGVSaXBwbGU6IGZhbHNlLFxyXG4gICAgbWFyZ2luOiBudWxsLFxyXG4gICAgc2l6ZTogXCJtZWRpdW1cIlxyXG4gIH0pO1xyXG5cclxuICByZW5kZXJlZFZhbHVlOiBzdHJpbmc7XHJcbiAgZGF0ZVZhbHVlOiBNb21lbnQ7XHJcbiAgY2FsZW5kYXJJY29uU3JjOiBzdHJpbmc7XHJcbiAgcG9wT3Zlck9mZnNldFg6IGFueTtcclxuXHJcbiAgY2FsZW5kYXJEeW5hbWljU3R5bGU6IGFueTtcclxuXHJcbiAgQFZpZXdDaGlsZChNZGVQb3BvdmVyVHJpZ2dlciwgeyBzdGF0aWM6IGZhbHNlIH0pIF9keGNUcmlnZ2VyOiBNZGVQb3BvdmVyVHJpZ2dlcjtcclxuICBAVmlld0NoaWxkKCdkeGNDYWxlbmRhcicsIHsgc3RhdGljOiBmYWxzZSB9KSBfZHhjQ2FsZW5kYXI6IE1hdENhbGVuZGFyPE1vbWVudD47XHJcbiAgQFZpZXdDaGlsZCgnZHhjQ2FsZW5kYXInLCB7IHN0YXRpYzogZmFsc2UgfSkgX2NhbGVuZGFyRWxlbVJlZjogRWxlbWVudFJlZjtcclxuXHJcblxyXG4gIHByaXZhdGUgX3NpemVzID0gWydtZWRpdW0nLCAnbGFyZ2UnLCAnZmlsbFBhcmVudCddO1xyXG5cclxuICBwcml2YXRlIF9pc09wZW5DbGlja2VkOiBib29sZWFuID0gZmFsc2U7XHJcbiAgcHJpdmF0ZSBfaXNDYWxlbmRhck9wZW5lZDogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIHByaXZhdGUgX2lzU2VsZWN0aW5nRGF0ZTogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIHV0aWxzOiBDc3NVdGlscywgZWxlbTogRWxlbWVudFJlZikgeyB9XHJcblxyXG4gIHByaXZhdGUgY2FsY3VsYXRlQ29tcG9uZW50VmFsdWVzKCk6IHZvaWQge1xyXG4gICAgdGhpcy5zaXplID0gdGhpcy5zaXplID8gdGhpcy5fc2l6ZXMuZmluZChpdGVtID0+IGl0ZW0gPT09IHRoaXMuc2l6ZSkgOiAnbWVkaXVtJztcclxuICAgIHRoaXMucG9wT3Zlck9mZnNldFggPSB0aGlzLnNpemUgPT09ICdmaWxsUGFyZW50JyA/IG51bGwgOiAnMTMwJztcclxuXHJcbiAgICB0aGlzLmlzRGlzYWJsZWQgPSB0aGlzLmRpc2FibGVkO1xyXG4gICAgdGhpcy5mb3JtYXQgPSB0aGlzLmZvcm1hdCA/IHRoaXMuZm9ybWF0IDogdGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkuZm9ybWF0O1xyXG5cclxuICAgIHRoaXMucmVuZGVyZWRWYWx1ZSA9IHRoaXMudmFsdWU7XHJcbiAgICB0aGlzLmRhdGVWYWx1ZSA9IHRoaXMuZ2V0TW9tZW50VmFsdWUodGhpcy5yZW5kZXJlZFZhbHVlLCB0aGlzLmZvcm1hdCk7XHJcbiAgICAvLyB0aGlzLmNhbGVuZGFySWNvblNyYyA9ICB0aGlzLnRoZW1lID09PSAnbGlnaHQnID8gXCIuLi8uLi9hc3NldHMvY2FsZW5kYXIuc3ZnXCIgOiBcIi4uLy4uL2Fzc2V0cy9jYWxlbmRhcl9kYXJrLnN2Z1wiO1xyXG4gICAgdGhpcy5jYWxlbmRhckljb25TcmMgPSB0aGlzLnRoZW1lID09PSAnbGlnaHQnID8gXCJhc3NldHMvY2FsZW5kYXIuc3ZnXCIgOiBcIi4uLy4uL2Fzc2V0cy9jYWxlbmRhcl9kYXJrLnN2Z1wiO1xyXG5cclxuXHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkluaXQoKTogdm9pZCB7XHJcbiAgICB0aGlzLmNhbGN1bGF0ZUNvbXBvbmVudFZhbHVlcygpO1xyXG5cclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgICB0aGlzLmNhbGVuZGFyRHluYW1pY1N0eWxlID0gYCR7dGhpcy5nZXRDYWxlbmRhckNvbnRlbnRTdHlsZSgpfWA7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgaWYgKHRoaXMudGhlbWUgPT09IFwiZGFya1wiKSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IGZhbHNlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IHRydWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSB0cnVlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IGZhbHNlO1xyXG4gICAgfVxyXG5cclxuICAgIHRoaXMuY2FsY3VsYXRlQ29tcG9uZW50VmFsdWVzKCk7XHJcblxyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcblxyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICAgIHRoaXMuY2FsZW5kYXJEeW5hbWljU3R5bGUgPSBgJHt0aGlzLmdldENhbGVuZGFyQ29udGVudFN0eWxlKCl9YDtcclxuICB9XHJcblxyXG4gIG9uSW5wdXRDaGFuZ2VIYW5kbGVyKHZhbHVlOiBzdHJpbmcpIHtcclxuICAgIGlmICh0aGlzLl9pc0NhbGVuZGFyT3BlbmVkKSB0aGlzLmNsb3NlQ2FsZW5kYXIoKTtcclxuICAgIGxldCBfZGF0ZVZhbHVlID0gdGhpcy5nZXRNb21lbnRWYWx1ZSh2YWx1ZSwgdGhpcy5mb3JtYXQpO1xyXG4gICAgbGV0IF9kYXRlUmV0dXJuID0ge1xyXG4gICAgICBzdHJpbmdWYWx1ZTogdmFsdWUsXHJcbiAgICAgIGRhdGVWYWx1ZTogX2RhdGVWYWx1ZS5pc1ZhbGlkKCkgPyBfZGF0ZVZhbHVlLnRvRGF0ZSgpIDogbnVsbFxyXG4gICAgfVxyXG4gICAgdGhpcy5vbklucHV0Q2hhbmdlLmVtaXQoX2RhdGVSZXR1cm4pO1xyXG5cclxuICAgIGlmICghdGhpcy52YWx1ZSkge1xyXG4gICAgICB0aGlzLnJlbmRlcmVkVmFsdWUgPSB2YWx1ZTtcclxuICAgICAgdGhpcy5kYXRlVmFsdWUgPSBfZGF0ZVZhbHVlO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgb25TZWxlY3RlZENoYW5nZUhhbmRsZXIodmFsdWU6IE1vbWVudCkge1xyXG4gICAgbGV0IF9zdHJpbmdWYWx1ZSA9IHRoaXMuZ2V0RGF0ZVN0cmluZ1ZhbHVlKHZhbHVlLCB0aGlzLmZvcm1hdCk7XHJcbiAgICBsZXQgX2RhdGVSZXR1cm4gPSB7XHJcbiAgICAgIHN0cmluZ1ZhbHVlOiBfc3RyaW5nVmFsdWUsXHJcbiAgICAgIGRhdGVWYWx1ZTogdmFsdWUuaXNWYWxpZCgpID8gdmFsdWUudG9EYXRlKCkgOiBudWxsXHJcbiAgICB9XHJcbiAgICB0aGlzLm9uSW5wdXRDaGFuZ2UuZW1pdChfZGF0ZVJldHVybik7XHJcbiAgICBpZiAoIXRoaXMudmFsdWUpIHtcclxuICAgICAgdGhpcy5kYXRlVmFsdWUgPSB2YWx1ZTtcclxuICAgICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gX3N0cmluZ1ZhbHVlO1xyXG4gICAgfVxyXG4gICAgdGhpcy5jbG9zZUNhbGVuZGFyKCk7XHJcbiAgfVxyXG5cclxuICBvbkJsdXJIYW5kbGVyKHZhbHVlOiBzdHJpbmcpIHtcclxuICAgIHRoaXMub25CbHVyLmVtaXQodmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uQ2xpY2tPdXRzaWRlSGFuZGxlcigpIHtcclxuICAgIGlmICh0aGlzLl9pc0NhbGVuZGFyT3BlbmVkKSB7XHJcbiAgICAgIGlmICghdGhpcy5faXNPcGVuQ2xpY2tlZCAmJiAhdGhpcy5faXNTZWxlY3RpbmdEYXRlKSB7XHJcbiAgICAgICAgdGhpcy5jbG9zZUNhbGVuZGFyKCk7XHJcbiAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgdGhpcy5faXNPcGVuQ2xpY2tlZCA9IGZhbHNlO1xyXG4gICAgICAgIHRoaXMuX2lzU2VsZWN0aW5nRGF0ZSA9IGZhbHNlO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb3BlbkNhbGVuZGFyKGV2ZW50OiBhbnkpIHtcclxuICAgIHRoaXMuX2R4Y0NhbGVuZGFyLmFjdGl2ZURhdGUgPSB0aGlzLmRhdGVWYWx1ZS5pc1ZhbGlkKCkgPyB0aGlzLmRhdGVWYWx1ZSA6IG1vbWVudCgpO1xyXG4gICAgdGhpcy5fZHhjQ2FsZW5kYXIuY3VycmVudFZpZXcgPSAnbW9udGgnO1xyXG4gICAgdGhpcy5fZHhjVHJpZ2dlci5vcGVuUG9wb3ZlcigpO1xyXG4gICAgdGhpcy5yZXNldENhbGVuZGFyU3RhdGUodHJ1ZSk7XHJcbiAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgdGhpcy5fY2FsZW5kYXJFbGVtUmVmWydfbW92ZUZvY3VzT25OZXh0VGljayddID0gdHJ1ZTsgXHJcbiAgICB9LCAxMDApO1xyXG5cclxuIFxyXG4gIH1cclxuXHJcbiAgcHVibGljIGNsb3NlQ2FsZW5kYXIoKSB7XHJcbiAgICB0aGlzLl9keGNUcmlnZ2VyLmNsb3NlUG9wb3ZlcigpO1xyXG4gICAgdGhpcy5yZXNldENhbGVuZGFyU3RhdGUoKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvblNlbGVjdGluZ0RhdGVIYW5kbGVyKCkge1xyXG4gICAgdGhpcy5faXNTZWxlY3RpbmdEYXRlID0gdHJ1ZTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgcmVzZXRDYWxlbmRhclN0YXRlKHZhbHVlOiBib29sZWFuID0gZmFsc2UpIHtcclxuICAgIHRoaXMuX2lzT3BlbkNsaWNrZWQgPSB0aGlzLl9pc0NhbGVuZGFyT3BlbmVkID0gdGhpcy5faXNTZWxlY3RpbmdEYXRlID0gdmFsdWU7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGdldE1vbWVudFZhbHVlKHZhbHVlOiBzdHJpbmcsIGZvcm1hdDogc3RyaW5nKSB7XHJcbiAgICByZXR1cm4gbW9tZW50KHZhbHVlLCBmb3JtYXQudG9VcHBlckNhc2UoKSwgdHJ1ZSk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGdldERhdGVTdHJpbmdWYWx1ZSh2YWx1ZTogTW9tZW50LCBmb3JtYXQ6IHN0cmluZykge1xyXG4gICAgcmV0dXJuIHZhbHVlLmZvcm1hdChmb3JtYXQudG9VcHBlckNhc2UoKSk7XHJcbiAgfVxyXG5cclxuICBnZXRDYWxlbmRhckNvbnRlbnRTdHlsZSgpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIHdpZHRoOiAyOTdweDtcclxuICAgICAgYmFja2dyb3VuZDogd2hpdGU7XHJcblxyXG4gICAgICAubWF0LWNhbGVuZGFyIHtcclxuICAgICAgICB3aWR0aDogMTAwJTtcclxuICAgICAgfVxyXG4gICAgICAubWF0LWNhbGVuZGFyLWNvbnRlbnQge1xyXG4gICAgICAgIGhlaWdodDogODglO1xyXG4gICAgICB9XHJcbiAgICAgIC5tYXQtY2FsZW5kYXItdGFibGUge1xyXG4gICAgICAgIGhlaWdodDogMTAwJTtcclxuICAgICAgfVxyXG4gICAgICAubWF0LWNhbGVuZGFyLWhlYWRlciB7XHJcbiAgICAgICAgY29sb3I6IGJsYWNrO1xyXG4gICAgICAgIHBhZGRpbmc6IDBweDtcclxuICAgICAgICBtYXJnaW4tYm90dG9tOiA1cHg7XHJcbiAgICAgICAgLm1hdC1jYWxlbmRhci1jb250cm9scyB7XHJcbiAgICAgICAgICBtYXJnaW46IDBweDtcclxuICAgICAgICB9XHJcbiAgICAgICAgLm1hdC1jYWxlbmRhci1hcnJvdyB7XHJcbiAgICAgICAgICBtYXJnaW4tbGVmdDogOHB4O1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICAubWF0LWNhbGVuZGFyLXRhYmxlLWhlYWRlciB0aCB7XHJcbiAgICAgICAgZm9udC1zaXplOiAxMnB4O1xyXG4gICAgICB9XHJcblxyXG4gICAgICAubWF0LWNhbGVuZGFyLXBlcmlvZC1idXR0b24ge1xyXG4gICAgICAgIGZvbnQtc2l6ZTogMTZweDtcclxuICAgICAgfVxyXG4gICAgICAubWF0LWNhbGVuZGFyLWJvZHktc2VsZWN0ZWQge1xyXG4gICAgICAgIGJvcmRlci1jb2xvcjogdmFyKC0tYmxhY2ssIGJsYWNrKTtcclxuICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1ibGFjaywgYmxhY2spO1xyXG4gICAgICAgIGNvbG9yOiB2YXIoLS15ZWxsb3csIHllbGxvdyk7XHJcbiAgICAgICAgJjpob3ZlciB7XHJcbiAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1ibGFjaywgYmxhY2spXHJcbiAgICAgICAgfVxyXG4gICAgICAgICYubWF0LWNhbGVuZGFyLWJvZHktdG9kYXkge1xyXG4gICAgICAgICAgYm9yZGVyOiBub25lO1xyXG4gICAgICAgICAgYm94LXNoYWRvdzogbm9uZTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgbWF0LW1vbnRoLXZpZXcgLm1hdC1jYWxlbmRhci1ib2R5LWNlbGwtY29udGVudCB7XHJcbiAgICAgICAgd2lkdGg6IDI4cHg7XHJcbiAgICAgICAgaGVpZ2h0OiAyOHB4O1xyXG4gICAgICB9XHJcbiAgICAgIHRkOm5vdCgubWF0LWNhbGVuZGFyLWJvZHktZGlzYWJsZWQpIC5tYXQtY2FsZW5kYXItYm9keS1jZWxsLWNvbnRlbnQge1xyXG4gICAgICAgICY6bm90KC5tYXQtY2FsZW5kYXItYm9keS1zZWxlY3RlZCk6aG92ZXIge1xyXG4gICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tbGlnaHRHcmV5LCAjRDlEOUQ5KSAhaW1wb3J0YW50O1xyXG4gICAgICAgIH1cclxuICAgICAgICBtYXQtbXVsdGkteWVhci12aWV3IC5tYXQtY2FsZW5kYXItYm9keS1jZWxsLWNvbnRlbnQsXHJcbiAgICAgICAgbWF0LXllYXItdmlldyAubWF0LWNhbGVuZGFyLWJvZHktY2VsbC1jb250ZW50IHtcclxuICAgICAgICAgIHdpZHRoOiA1NXB4O1xyXG4gICAgICAgICAgaGVpZ2h0OiAzM3B4O1xyXG4gICAgICAgIH1cclxuICAgICAgICAubWF0LWNhbGVuZGFyLXBlcmlvZC1idXR0b24ge1xyXG4gICAgICAgICAgcGFkZGluZzogMHB4O1xyXG4gICAgICAgICAgaGVpZ2h0OiAzNHB4O1xyXG4gICAgICAgICAgd2lkdGg6IDk0cHg7XHJcbiAgICAgICAgICAmOmhvdmVyIHtcclxuICAgICAgICAgICAgYmFja2dyb3VuZDogIzAwMDAwMDEyO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgIGA7XHJcbiAgfVxyXG4gIGdldER5bmFtaWNTdHlsZShpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgICYuZGlzYWJsZWQge1xyXG4gICAgICAgIGN1cnNvcjogbm90LWFsbG93ZWQ7XHJcbiAgICAgIH1cclxuICAgICAgLmRpc2FibGVkIHtcclxuICAgICAgICBjdXJzb3I6IG5vdC1hbGxvd2VkO1xyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxufVxyXG4iXX0=