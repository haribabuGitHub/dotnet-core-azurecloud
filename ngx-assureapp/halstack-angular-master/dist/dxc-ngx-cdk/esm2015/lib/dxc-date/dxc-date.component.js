import { Component, Input, Output, EventEmitter, HostBinding, ViewChild, forwardRef } from "@angular/core";
import { NG_VALUE_ACCESSOR } from '@angular/forms';
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import * as momentImported from "moment";
import { MatCalendar } from "@angular/material/datepicker";
import { MdePopoverTrigger } from "@material-extended/mde";
import { HostListener } from "@angular/core";
import { coerceBooleanProperty, coerceNumberProperty } from '@angular/cdk/coercion';
import { DatePipe } from '@angular/common';
import { DateHelper } from '../helpers/date/date-helper';
import { ConfigurationsetupService } from './../services/startup/configurationsetup.service';
import { MessageService } from './../services/toaster/message.service';
const moment = momentImported;
export class DxcDateComponent {
    constructor(config, messageService, helper, datePipe) {
        this.config = config;
        this.messageService = messageService;
        this.helper = helper;
        this.datePipe = datePipe;
        this.format = "dd-MM-yyyy";
        this.customOutput = false;
        this.onChange = new EventEmitter();
        this.onBlur = new EventEmitter();
        this.isDisabled = false;
        this.defaultInputs = new BehaviorSubject({
            value: null,
            format: "dd-MM-yyyy",
            label: null,
            iconSrc: null,
            name: null,
            disabled: false,
            required: false,
            assistiveText: null,
            invalid: false,
            margin: null,
            size: "medium",
            tabIndexValue: 0
        });
        this.userDate = '';
        this.date = '';
        this._sizes = ["medium", "large", "fillParent"];
        this._isOpenClicked = false;
        this._isCalendarOpened = false;
        this._isSelectingDate = false;
        this.onTouched = () => { };
        this.onChangeRegister = (val) => { };
        this.formAtDateStrtoObj = (dateStr, format) => {
            if (dateStr) {
                if (dateStr.toString().length == 10) {
                    return moment(dateStr, format.toUpperCase()).toDate();
                }
            }
        };
    }
    get value() {
        return this.userDate;
    }
    set value(val) {
        if (val && val != '') {
            let date = (this.customOutput == true) ? this.helper.dateLostFocus(val, this.format) : val;
            this.renderedValue = date;
            this.date = date;
            if (date == '') {
                this.userDate = '';
                date = null;
            }
            let ustDate = '';
            if (date != null && date != '') {
                ustDate = (this.customOutput == true) ? this.helper.convertDateToUserFormat(moment(date, this.format.toUpperCase()).toDate()) : date;
            }
            this.userDate = ustDate;
            this.onChangeRegister(this.value);
        }
        else {
            this.userDate = val;
            this.renderedValue = val;
            this.date = val;
            this.onChangeRegister(this.value);
        }
        this.calculateComponentValues();
    }
    get disabled() {
        return this._disabled;
    }
    set disabled(value) {
        this._disabled = coerceBooleanProperty(value);
    }
    get required() {
        return this._required;
    }
    set required(value) {
        this._required = coerceBooleanProperty(value);
    }
    get invalid() {
        return this._invalid;
    }
    set invalid(value) {
        this._invalid = coerceBooleanProperty(value);
    }
    get tabIndexValue() {
        return this._tabIndexValue;
    }
    set tabIndexValue(value) {
        this._tabIndexValue = coerceNumberProperty(value);
    }
    calculateComponentValues() {
        this.size = this.size
            ? this._sizes.find((item) => item === this.size)
            : "medium";
        this.popOverOffsetX = this.size === "fillParent" ? null : "130";
        this.isDisabled = this.disabled;
        this.format = this.format
            ? this.format
            : this.defaultInputs.getValue().format;
        this.renderedValue = this.date;
        this.dateValue = this.getMomentValue(this.renderedValue, this.format);
    }
    ngOnInit() {
        this.calculateComponentValues();
        this.className = `${this.getDynamicStyle()}`;
        this.calendarDynamicStyle = `${this.getCalendarContentStyle()}`;
    }
    ngOnChanges(changes) {
        this.calculateComponentValues();
        const inputs = Object.keys(changes).reduce((result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }, {});
        this.defaultInputs.next(Object.assign(Object.assign({}, this.defaultInputs.getValue()), inputs));
        this.className = `${this.getDynamicStyle()}`;
        this.calendarDynamicStyle = `${this.getCalendarContentStyle()}`;
    }
    onInputChangeHandler(value) {
        if (this._isCalendarOpened)
            this.closeCalendar();
        let _dateValue = this.getMomentValue(value, this.format);
        let _dateReturn = {
            stringValue: value,
            dateValue: _dateValue.isValid() ? _dateValue.toDate() : null,
        };
        if (!this.customOutput) {
            this.onChange.emit(_dateReturn);
        }
        if (!this.value || !this.customOutput) {
            this.value = value;
            this.dateValue = _dateValue;
            if (this.customOutput) {
                this.onChange.emit(this.value);
            }
        }
        if (this.customOutput == true) {
            if (_dateReturn.dateValue instanceof Date) {
                this.value = this.datePipe.transform(_dateReturn.dateValue, this.format);
            }
            else if (_dateReturn.stringValue.length > 10) {
                this.value = _dateReturn.stringValue.substring(0, 10);
            }
            else if (_dateReturn.stringValue.length == 0) {
                this.value = '';
            }
            else {
                this.value = _dateReturn.stringValue;
                return false;
            }
        }
    }
    onSelectedChangeHandler(value) {
        let _stringValue = this.getDateStringValue(value, this.format);
        let _dateReturn = {
            stringValue: _stringValue,
            dateValue: value.isValid() ? value.toDate() : null,
        };
        if (!this.customOutput) {
            this.onChange.emit(_dateReturn);
        }
        if (!this.value || this.customOutput) {
            this.dateValue = value;
            this.value = _stringValue;
            if (this.customOutput) {
                this.onChange.emit(this.value);
            }
        }
        this.closeCalendar();
    }
    onBlurHandler(value) {
        if (this.customOutput == true) {
            if (value != '' && value != null) {
                this.value = value;
            }
            else {
                this.value = '';
            }
            this.onChangeRegister(this.value);
        }
        this.onBlur.emit(value);
    }
    onKeyPress($event) {
        var keyCode = $event.keyCode || $event.charCode;
        var value = String.fromCharCode(keyCode);
        if (!$event.ctrlKey && !value.match(/^[0-9\/]+$/) && keyCode != 9 && keyCode != 37 &&
            keyCode != 39 && keyCode != 8 && keyCode != 46 && keyCode != 35 && keyCode != 36) {
            $event.preventDefault();
        }
    }
    onClickOutsideHandler(event) {
        var _a;
        if (event.target.offsetParent && ((_a = event.target.offsetParent) === null || _a === void 0 ? void 0 : _a.getAttribute("class"))) {
            if (!event.target.offsetParent
                .getAttribute("class")
                .includes("mde-popover-panel") &&
                !event.target.offsetParent
                    .getAttribute("class")
                    .includes("mat-calendar-period") &&
                !event.target.offsetParent
                    .getAttribute("class")
                    .includes("mat-calendar-table")) {
                this.checkOpenCalendar();
            }
        }
        else {
            this.checkOpenCalendar();
        }
    }
    checkOpenCalendar() {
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
    openCalendar() {
        this._dxcCalendar.activeDate = this.dateValue.isValid()
            ? this.dateValue
            : moment();
        this._dxcCalendar.currentView = "month";
        this._dxcTrigger.openPopover();
        this.resetCalendarState(true);
    }
    closeCalendar() {
        this._dxcTrigger.closePopover();
        this.resetCalendarState();
    }
    onSelectingDateHandler() {
        this._isSelectingDate = true;
    }
    writeValue(val) {
        if (val && val != '') {
            this.value = this.helper.convertDateToControlFormat(val, this.format);
        }
        else {
            this.value = null;
        }
    }
    registerOnChange(fn) {
        this.onChangeRegister = fn;
    }
    registerOnTouched(fn) {
        this.onTouched = fn;
    }
    setDisabledState(value) {
        this.disabled = value;
    }
    resetCalendarState(value = false) {
        this._isOpenClicked = this._isCalendarOpened = this._isSelectingDate = value;
    }
    getMomentValue(value, format) {
        return moment(value, format.toUpperCase(), true);
    }
    getDateStringValue(value, format) {
        return value.format(format.toUpperCase());
    }
    getCalendarContentStyle() {
        return css `
      width: 297px;
      background: var(--date-pickerBackgroundColor);

      .mat-calendar {
        font-family: var(--fontFamily);
        width: 100%;
      }
      .mat-calendar-content {
        height: 88%;
      }
      .mat-calendar-table {
        height: 100%;
      }
      .mat-calendar-header {
        color: var(--date-color);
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
      .mat-calendar-body-today:not(.mat-calendar-body-selected) {
        border-color: var(--date-pickerActualDate);
      }
      .mat-calendar-body-selected {
        border-color: var(--date-pickerSelectedDateBackgroundColor);
        background-color: var(--date-pickerSelectedDateBackgroundColor);
        color: var(--date-pickerSelectedDateColor) !important;
        &.mat-calendar-body-today {
          border: none;
          box-shadow: none;
        }
      }
      mat-month-view .mat-calendar-body-cell-content {
        width: 28px;
        height: 28px;
        color: var(--date-pickerFontColor);
      }

      td:not(.mat-calendar-body-disabled) .mat-calendar-body-cell-content {
        &:not(.mat-calendar-body-selected):hover {
          background-color: var(
            --date-pickerHoverDateBackgroundColor
          ) !important;
          color: var(--date-pickerHoverDateFontColor) !important;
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
    getDynamicStyle() {
        return css `
      &.disabled {
        cursor: not-allowed !important;
      }
      .disabled {
        cursor: not-allowed !important;
      }
      .mat-form-field {
        .mat-form-field-wrapper {
          .mat-form-field-underline {
            &:focus {
              outline: -webkit-focus-ring-color auto 1px;
              outline-color: var(--date-focusColor);
            }
          }
        }
      }
      &:not(.disabled) {
        dxc-input-suffix-icon {
          cursor: pointer !important;
          &:focus {
            outline: -webkit-focus-ring-color auto 1px;
            outline-color: var(--date-focusColor);
          }
        }
      }
    `;
    }
}
DxcDateComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-date",
                template: "<dxc-input-text\r\n  disableRipple\r\n  [label]=\"label\"\r\n  [required]=\"required\"\r\n  [value]=\"renderedValue\"\r\n  [invalid]=\"invalid\"\r\n  [assistiveText]=\"assistiveText\"\r\n  (onChange)=\"onInputChangeHandler($event)\"\r\n  (onBlur)=\"onBlurHandler($event)\"\r\n  (onKeyPress)=\"onKeyPress($event)\"\r\n  [margin]=\"margin\"\r\n  [size]=\"size\"\r\n  [placeholder]=\"format\"\r\n  [mdePopoverTriggerFor]=\"dxcPopover\"\r\n  mdePopoverTriggerOn=\"none\"\r\n  [mdePopoverOffsetX]=\"popOverOffsetX\"\r\n  [mdePopoverPositionX]=\"'before'\"\r\n  [disabled]=\"disabled\"\r\n  [tabIndexValue]=\"disabled ? -1 : tabIndexValue\"\r\n>\r\n  <dxc-input-suffix-icon (onClickSuffix)=\"openCalendar()\" [tabIndexValue]=\"disabled ? -1 : tabIndexValue\">\r\n    <svg\r\n      role=\"calendarIcon\"\r\n      xmlns=\"http://www.w3.org/2000/svg\"\r\n      height=\"24\"\r\n      viewBox=\"0 0 24 24\"\r\n      width=\"24\"\r\n    >\r\n      <path\r\n        d=\"M17 12h-5v5h5v-5zM16 1v2H8V1H6v2H5c-1.11 0-1.99.9-1.99 2L3 19c0 1.1.89 2 2 2h14c1.1 0 2-.9 2-2V5c0-1.1-.9-2-2-2h-1V1h-2zm3 18H5V8h14v11z\"\r\n      />\r\n      <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n    </svg>\r\n  </dxc-input-suffix-icon>\r\n</dxc-input-text>\r\n\r\n<mde-popover\r\n  #dxcPopover=\"mdePopover\"\r\n  [mdePopoverOverlapTrigger]=\"false\"\r\n  [mdePopoverCloseOnClick]=\"false\"\r\n  [mdePopoverArrowWidth]=\"0\"\r\n>\r\n  <div [class]=\"calendarDynamicStyle\">\r\n    <dxc-box theme size=\"fillParent\" padding=\"xsmall\">\r\n      <mat-calendar\r\n        #dxcCalendar\r\n        [selected]=\"dateValue\"\r\n        (selectedChange)=\"onSelectedChangeHandler($event)\"\r\n        (yearSelected)=\"onSelectingDateHandler()\"\r\n        (monthSelected)=\"onSelectingDateHandler()\"\r\n      >\r\n      </mat-calendar>\r\n    </dxc-box>\r\n  </div>\r\n</mde-popover>\r\n",
                providers: [{
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef(() => DxcDateComponent),
                        multi: true
                    }, CssUtils]
            },] }
];
DxcDateComponent.ctorParameters = () => [
    { type: ConfigurationsetupService },
    { type: MessageService },
    { type: DateHelper },
    { type: DatePipe }
];
DxcDateComponent.propDecorators = {
    value: [{ type: Input }],
    format: [{ type: Input }],
    customOutput: [{ type: Input }],
    label: [{ type: Input }],
    iconSrc: [{ type: Input }],
    name: [{ type: Input }],
    disabled: [{ type: Input }],
    required: [{ type: Input }],
    assistiveText: [{ type: Input }],
    invalid: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    tabIndexValue: [{ type: Input }],
    onChange: [{ type: Output }],
    onBlur: [{ type: Output }],
    className: [{ type: HostBinding, args: ["class",] }],
    isDisabled: [{ type: HostBinding, args: ["class.disabled",] }],
    defaultInputs: [{ type: HostListener, args: ["document:click", ["$event"],] }],
    _dxcTrigger: [{ type: ViewChild, args: [MdePopoverTrigger, { static: false },] }],
    _dxcCalendar: [{ type: ViewChild, args: ["dxcCalendar", { static: false },] }],
    onClickOutsideHandler: [{ type: HostListener, args: ["document:click", ["$event"],] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWRhdGUuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6IkM6L1Byb2plY3QvQXNzdXJlQ2xhaW1zRGV2L0Fzc3VyZUNsYWltc0Rldi9uZ3gtYXNzdXJlYXBwL2hhbHN0YWNrLWFuZ3VsYXItbWFzdGVyL3Byb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy8iLCJzb3VyY2VzIjpbImxpYi9keGMtZGF0ZS9keGMtZGF0ZS5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUNMLFNBQVMsRUFFVCxLQUFLLEVBQ0wsTUFBTSxFQUNOLFlBQVksRUFDWixXQUFXLEVBRVgsU0FBUyxFQUVULFVBQVUsRUFDWCxNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQXdCLGlCQUFpQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDekUsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFDcEMsT0FBTyxLQUFLLGNBQWMsTUFBTSxRQUFRLENBQUM7QUFDekMsT0FBTyxFQUFFLFdBQVcsRUFBRSxNQUFNLDhCQUE4QixDQUFDO0FBRTNELE9BQU8sRUFBRSxpQkFBaUIsRUFBRSxNQUFNLHdCQUF3QixDQUFDO0FBQzNELE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDN0MsT0FBTyxFQUFFLHFCQUFxQixFQUFFLG9CQUFvQixFQUFFLE1BQU0sdUJBQXVCLENBQUM7QUFDcEYsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLGlCQUFpQixDQUFDO0FBQzNDLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSw2QkFBNkIsQ0FBQztBQUN6RCxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSxrREFBa0QsQ0FBQztBQUM3RixPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0sdUNBQXVDLENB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QUNMLEtBQUs7bUJBQ0wsS0FBSzt1QkFDTCxLQUFLO3VCQVFMLEtBQUs7NEJBUUwsS0FBSztzQkFDTCxLQUFLO3FCQVFMLEtBQUs7bUJBQ0wsS0FBSzs0QkFDTCxLQUFLO3VCQVNMLE1BQU07cUJBQ04sTUFBTTt3QkFFTixXQUFXLFNBQUMsT0FBTzt5QkFDbkIsV0FBVyxTQUFDLGdCQUFnQjs0QkFFNUIsWUFBWSxTQUFDLGdCQUFnQixFQUFFLENBQUMsUUFBUSxDQUFDOzBCQXVCekMsU0FBUyxTQUFDLGlCQUFpQixFQUFFLEVBQUUsTUFBTSxFQUFFLEtBQUssRUFBRTsyQkFFOUMsU0FBUyxTQUFDLGFBQWEsRUFBRSxFQUFFLE1BQU0sRUFBRSxLQUFLLEVBQUU7b0NBMkgxQyxZQUFZLFNBQUMsZ0JBQWdCLEVBQUUsQ0FBQyxRQUFRLENBQUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBPbkNoYW5nZXMsXHJcbiAgSW5wdXQsXHJcbiAgT3V0cHV0LFxyXG4gIEV2ZW50RW1pdHRlcixcclxuICBIb3N0QmluZGluZyxcclxuICBPbkluaXQsXHJcbiAgVmlld0NoaWxkLFxyXG4gIFNpbXBsZUNoYW5nZXMsXHJcbiAgZm9yd2FyZFJlZlxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IENvbnRyb2xWYWx1ZUFjY2Vzc29yLCBOR19WQUxVRV9BQ0NFU1NPUiB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tIFwiLi4vdXRpbHNcIjtcclxuaW1wb3J0ICogYXMgbW9tZW50SW1wb3J0ZWQgZnJvbSBcIm1vbWVudFwiO1xyXG5pbXBvcnQgeyBNYXRDYWxlbmRhciB9IGZyb20gXCJAYW5ndWxhci9tYXRlcmlhbC9kYXRlcGlja2VyXCI7XHJcbmltcG9ydCB7IE1vbWVudCB9IGZyb20gXCJtb21lbnRcIjtcclxuaW1wb3J0IHsgTWRlUG9wb3ZlclRyaWdnZXIgfSBmcm9tIFwiQG1hdGVyaWFsLWV4dGVuZGVkL21kZVwiO1xyXG5pbXBvcnQgeyBIb3N0TGlzdGVuZXIgfSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBjb2VyY2VCb29sZWFuUHJvcGVydHksIGNvZXJjZU51bWJlclByb3BlcnR5IH0gZnJvbSAnQGFuZ3VsYXIvY2RrL2NvZXJjaW9uJztcclxuaW1wb3J0IHsgRGF0ZVBpcGUgfSBmcm9tICdAYW5ndWxhci9jb21tb24nO1xyXG5pbXBvcnQgeyBEYXRlSGVscGVyIH0gZnJvbSAnLi4vaGVscGVycy9kYXRlL2RhdGUtaGVscGVyJztcclxuaW1wb3J0IHsgQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSB9IGZyb20gJy4vLi4vc2VydmljZXMvc3RhcnR1cC9jb25maWd1cmF0aW9uc2V0dXAuc2VydmljZSc7XHJcbmltcG9ydCB7IE1lc3NhZ2VTZXJ2aWNlIH0gZnJvbSAnLi8uLi9zZXJ2aWNlcy90b2FzdGVyL21lc3NhZ2Uuc2VydmljZSc7XHJcbmNvbnN0IG1vbWVudCA9IG1vbWVudEltcG9ydGVkO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLWRhdGVcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy1kYXRlLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgcHJvdmlkZXJzOiBbe1xyXG4gICAgcHJvdmlkZTogTkdfVkFMVUVfQUNDRVNTT1IsXHJcbiAgICB1c2VFeGlzdGluZzogZm9yd2FyZFJlZigoKSA9PiBEeGNEYXRlQ29tcG9uZW50KSxcclxuICAgIG11bHRpOiB0cnVlXHJcbiAgfSwgQ3NzVXRpbHNdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNEYXRlQ29tcG9uZW50IGltcGxlbWVudHMgT25DaGFuZ2VzLCBPbkluaXQsIENvbnRyb2xWYWx1ZUFjY2Vzc29yIHtcclxuICBASW5wdXQoKVxyXG4gIGdldCB2YWx1ZSgpIHtcclxuICAgIHJldHVybiB0aGlzLnVzZXJEYXRlO1xyXG4gIH1cclxuICBzZXQgdmFsdWUodmFsOiBzdHJpbmcpIHtcclxuICAgIGlmICh2YWwgJiYgdmFsICE9ICcnKSB7XHJcbiAgICAgIGxldCBkYXRlID0gKHRoaXMuY3VzdG9tT3V0cHV0ID09IHRydWUpID8gdGhpcy5oZWxwZXIuZGF0ZUxvc3RGb2N1cyh2YWwsIHRoaXMuZm9ybWF0KSA6IHZhbDtcclxuICAgICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gZGF0ZTtcclxuICAgICAgdGhpcy5kYXRlID0gZGF0ZTtcclxuICAgICAgaWYgKGRhdGUgPT0gJycpIHtcclxuICAgICAgICB0aGlzLnVzZXJEYXRlID0gJyc7XHJcbiAgICAgICAgZGF0ZSA9IG51bGw7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIGxldCB1c3REYXRlID0gJyc7XHJcbiAgICAgIGlmIChkYXRlICE9IG51bGwgJiYgZGF0ZSAhPSAnJykge1xyXG4gICAgICAgIHVzdERhdGUgPSAodGhpcy5jdXN0b21PdXRwdXQgPT0gdHJ1ZSkgPyB0aGlzLmhlbHBlci5jb252ZXJ0RGF0ZVRvVXNlckZvcm1hdChtb21lbnQoZGF0ZSwgdGhpcy5mb3JtYXQudG9VcHBlckNhc2UoKSkudG9EYXRlKCkpIDogZGF0ZTtcclxuICAgICAgfVxyXG4gICAgICB0aGlzLnVzZXJEYXRlID0gdXN0RGF0ZTtcclxuICAgICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHRoaXMudmFsdWUpO1xyXG4gICAgfVxyXG4gICAgZWxzZSB7XHJcbiAgICAgIHRoaXMudXNlckRhdGUgPSB2YWw7XHJcbiAgICAgIHRoaXMucmVuZGVyZWRWYWx1ZSA9IHZhbDtcclxuICAgICAgdGhpcy5kYXRlID0gdmFsO1xyXG4gICAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIodGhpcy52YWx1ZSk7XHJcbiAgICB9XHJcbiAgICB0aGlzLmNhbGN1bGF0ZUNvbXBvbmVudFZhbHVlcygpO1xyXG4gIH1cclxuICBASW5wdXQoKSBmb3JtYXQ6IHN0cmluZyA9IFwiZGQtTU0teXl5eVwiO1xyXG4gIEBJbnB1dCgpIGN1c3RvbU91dHB1dCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIGxhYmVsOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgaWNvblNyYzogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIG5hbWU6IHN0cmluZztcclxuICBASW5wdXQoKVxyXG4gIGdldCBkaXNhYmxlZCgpOiBib29sZWFuIHtcclxuICAgIHJldHVybiB0aGlzLl9kaXNhYmxlZDtcclxuICB9XHJcbiAgc2V0IGRpc2FibGVkKHZhbHVlOiBib29sZWFuKSB7XHJcbiAgICB0aGlzLl9kaXNhYmxlZCA9IGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX2Rpc2FibGVkO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHJlcXVpcmVkKCk6IGJvb2xlYW4ge1xyXG4gICAgcmV0dXJuIHRoaXMuX3JlcXVpcmVkO1xyXG4gIH1cclxuICBzZXQgcmVxdWlyZWQodmFsdWU6IGJvb2xlYW4pIHtcclxuICAgIHRoaXMuX3JlcXVpcmVkID0gY29lcmNlQm9vbGVhblByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfcmVxdWlyZWQ7XHJcbiAgQElucHV0KCkgYXNzaXN0aXZlVGV4dDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IGludmFsaWQoKTogYm9vbGVhbiB7XHJcbiAgICByZXR1cm4gdGhpcy5faW52YWxpZDtcclxuICB9XHJcbiAgc2V0IGludmFsaWQodmFsdWU6IGJvb2xlYW4pIHtcclxuICAgIHRoaXMuX2ludmFsaWQgPSBjb2VyY2VCb29sZWFuUHJvcGVydHkodmFsdWUpO1xyXG4gIH1cclxuICBwcml2YXRlIF9pbnZhbGlkO1xyXG4gIEBJbnB1dCgpIG1hcmdpbjogYW55O1xyXG4gIEBJbnB1dCgpIHNpemU6IHN0cmluZztcclxuICBASW5wdXQoKVxyXG4gIGdldCB0YWJJbmRleFZhbHVlKCk6IG51bWJlciB7XHJcbiAgICByZXR1cm4gdGhpcy5fdGFiSW5kZXhWYWx1ZTtcclxuICB9XHJcbiAgc2V0IHRhYkluZGV4VmFsdWUodmFsdWU6IG51bWJlcikge1xyXG4gICAgdGhpcy5fdGFiSW5kZXhWYWx1ZSA9IGNvZXJjZU51bWJlclByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfdGFiSW5kZXhWYWx1ZTtcclxuXHJcbiAgQE91dHB1dCgpIHB1YmxpYyBvbkNoYW5nZTogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgcHVibGljIG9uQmx1cjogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgY2xhc3NOYW1lO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmRpc2FibGVkXCIpIGlzRGlzYWJsZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuXHJcbiAgQEhvc3RMaXN0ZW5lcihcImRvY3VtZW50OmNsaWNrXCIsIFtcIiRldmVudFwiXSlcclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIHZhbHVlOiBudWxsLFxyXG4gICAgZm9ybWF0OiBcImRkLU1NLXl5eXlcIixcclxuICAgIGxhYmVsOiBudWxsLFxyXG4gICAgaWNvblNyYzogbnVsbCxcclxuICAgIG5hbWU6IG51bGwsXHJcbiAgICBkaXNhYmxlZDogZmFsc2UsXHJcbiAgICByZXF1aXJlZDogZmFsc2UsXHJcbiAgICBhc3Npc3RpdmVUZXh0OiBudWxsLFxyXG4gICAgaW52YWxpZDogZmFsc2UsXHJcbiAgICBtYXJnaW46IG51bGwsXHJcbiAgICBzaXplOiBcIm1lZGl1bVwiLFxyXG4gICAgdGFiSW5kZXhWYWx1ZTogMFxyXG4gIH0pO1xyXG5cclxuICByZW5kZXJlZFZhbHVlOiBzdHJpbmc7XHJcbiAgZGF0ZVZhbHVlOiBNb21lbnQ7XHJcbiAgcG9wT3Zlck9mZnNldFg6IGFueTtcclxuICB1c2VyRGF0ZTogc3RyaW5nID0gJyc7XHJcbiAgZGF0ZTogc3RyaW5nID0gJyc7XHJcbiAgY2FsZW5kYXJEeW5hbWljU3R5bGU6IGFueTtcclxuXHJcbiAgQFZpZXdDaGlsZChNZGVQb3BvdmVyVHJpZ2dlciwgeyBzdGF0aWM6IGZhbHNlIH0pXHJcbiAgX2R4Y1RyaWdnZXI6IE1kZVBvcG92ZXJUcmlnZ2VyO1xyXG4gIEBWaWV3Q2hpbGQoXCJkeGNDYWxlbmRhclwiLCB7IHN0YXRpYzogZmFsc2UgfSlcclxuICBfZHhjQ2FsZW5kYXI6IE1hdENhbGVuZGFyPE1vbWVudD47XHJcblxyXG4gIHByaXZhdGUgX3NpemVzID0gW1wibWVkaXVtXCIsIFwibGFyZ2VcIiwgXCJmaWxsUGFyZW50XCJdO1xyXG5cclxuICBwcml2YXRlIF9pc09wZW5DbGlja2VkOiBib29sZWFuID0gZmFsc2U7XHJcbiAgcHJpdmF0ZSBfaXNDYWxlbmRhck9wZW5lZDogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIHByaXZhdGUgX2lzU2VsZWN0aW5nRGF0ZTogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGNvbmZpZzogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSwgcHJpdmF0ZSBtZXNzYWdlU2VydmljZTogTWVzc2FnZVNlcnZpY2UsIHByaXZhdGUgaGVscGVyOiBEYXRlSGVscGVyLCBwcml2YXRlIGRhdGVQaXBlOiBEYXRlUGlwZSkgeyB9XHJcblxyXG4gIHByaXZhdGUgY2FsY3VsYXRlQ29tcG9uZW50VmFsdWVzKCk6IHZvaWQge1xyXG4gICAgdGhpcy5zaXplID0gdGhpcy5zaXplXHJcbiAgICAgID8gdGhpcy5fc2l6ZXMuZmluZCgoaXRlbSkgPT4gaXRlbSA9PT0gdGhpcy5zaXplKVxyXG4gICAgICA6IFwibWVkaXVtXCI7XHJcbiAgICB0aGlzLnBvcE92ZXJPZmZzZXRYID0gdGhpcy5zaXplID09PSBcImZpbGxQYXJlbnRcIiA/IG51bGwgOiBcIjEzMFwiO1xyXG5cclxuICAgIHRoaXMuaXNEaXNhYmxlZCA9IHRoaXMuZGlzYWJsZWQ7XHJcbiAgICB0aGlzLmZvcm1hdCA9IHRoaXMuZm9ybWF0XHJcbiAgICAgID8gdGhpcy5mb3JtYXRcclxuICAgICAgOiB0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKS5mb3JtYXQ7XHJcblxyXG4gICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gdGhpcy5kYXRlO1xyXG4gICAgdGhpcy5kYXRlVmFsdWUgPSB0aGlzLmdldE1vbWVudFZhbHVlKHRoaXMucmVuZGVyZWRWYWx1ZSwgdGhpcy5mb3JtYXQpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nT25Jbml0KCk6IHZvaWQge1xyXG4gICAgdGhpcy5jYWxjdWxhdGVDb21wb25lbnRWYWx1ZXMoKTtcclxuXHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKCl9YDtcclxuICAgIHRoaXMuY2FsZW5kYXJEeW5hbWljU3R5bGUgPSBgJHt0aGlzLmdldENhbGVuZGFyQ29udGVudFN0eWxlKCl9YDtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKTogdm9pZCB7XHJcbiAgICB0aGlzLmNhbGN1bGF0ZUNvbXBvbmVudFZhbHVlcygpO1xyXG5cclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG5cclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUoKX1gO1xyXG4gICAgdGhpcy5jYWxlbmRhckR5bmFtaWNTdHlsZSA9IGAke3RoaXMuZ2V0Q2FsZW5kYXJDb250ZW50U3R5bGUoKX1gO1xyXG4gIH1cclxuXHJcbiAgb25JbnB1dENoYW5nZUhhbmRsZXIodmFsdWU6IHN0cmluZykge1xyXG4gICAgaWYgKHRoaXMuX2lzQ2FsZW5kYXJPcGVuZWQpIHRoaXMuY2xvc2VDYWxlbmRhcigpO1xyXG4gICAgbGV0IF9kYXRlVmFsdWUgPSB0aGlzLmdldE1vbWVudFZhbHVlKHZhbHVlLCB0aGlzLmZvcm1hdCk7XHJcbiAgICBsZXQgX2RhdGVSZXR1cm4gPSB7XHJcbiAgICAgIHN0cmluZ1ZhbHVlOiB2YWx1ZSxcclxuICAgICAgZGF0ZVZhbHVlOiBfZGF0ZVZhbHVlLmlzVmFsaWQoKSA/IF9kYXRlVmFsdWUudG9EYXRlKCkgOiBudWxsLFxyXG4gICAgfTtcclxuICAgIGlmICghdGhpcy5jdXN0b21PdXRwdXQpIHtcclxuICAgICAgdGhpcy5vbkNoYW5nZS5lbWl0KF9kYXRlUmV0dXJuKTtcclxuICAgIH1cclxuICAgIGlmICghdGhpcy52YWx1ZSB8fCAhdGhpcy5jdXN0b21PdXRwdXQpIHtcclxuICAgICAgdGhpcy52YWx1ZSA9IHZhbHVlO1xyXG4gICAgICB0aGlzLmRhdGVWYWx1ZSA9IF9kYXRlVmFsdWU7XHJcbiAgICAgIGlmICh0aGlzLmN1c3RvbU91dHB1dCkge1xyXG4gICAgICAgIHRoaXMub25DaGFuZ2UuZW1pdCh0aGlzLnZhbHVlKTtcclxuICAgICAgfVxyXG4gICAgfVxyXG5cclxuICAgIGlmICh0aGlzLmN1c3RvbU91dHB1dCA9PSB0cnVlKSB7XHJcbiAgICAgIGlmIChfZGF0ZVJldHVybi5kYXRlVmFsdWUgaW5zdGFuY2VvZiBEYXRlKSB7XHJcbiAgICAgICAgdGhpcy52YWx1ZSA9IHRoaXMuZGF0ZVBpcGUudHJhbnNmb3JtKF9kYXRlUmV0dXJuLmRhdGVWYWx1ZSwgdGhpcy5mb3JtYXQpO1xyXG4gICAgICB9XHJcblxyXG4gICAgICBlbHNlIGlmIChfZGF0ZVJldHVybi5zdHJpbmdWYWx1ZS5sZW5ndGggPiAxMCkge1xyXG4gICAgICAgIHRoaXMudmFsdWUgPSBfZGF0ZVJldHVybi5zdHJpbmdWYWx1ZS5zdWJzdHJpbmcoMCwgMTApO1xyXG4gICAgICB9XHJcbiAgICAgIGVsc2UgaWYgKF9kYXRlUmV0dXJuLnN0cmluZ1ZhbHVlLmxlbmd0aCA9PSAwKSB7XHJcbiAgICAgICAgdGhpcy52YWx1ZSA9ICcnO1xyXG4gICAgICB9XHJcbiAgICAgIGVsc2Uge1xyXG4gICAgICAgIHRoaXMudmFsdWUgPSBfZGF0ZVJldHVybi5zdHJpbmdWYWx1ZTtcclxuICAgICAgICByZXR1cm4gZmFsc2U7XHJcbiAgICAgIH1cclxuICAgIH1cclxuICB9XHJcblxyXG4gIG9uU2VsZWN0ZWRDaGFuZ2VIYW5kbGVyKHZhbHVlOiBNb21lbnQpIHtcclxuICAgIGxldCBfc3RyaW5nVmFsdWUgPSB0aGlzLmdldERhdGVTdHJpbmdWYWx1ZSh2YWx1ZSwgdGhpcy5mb3JtYXQpO1xyXG4gICAgbGV0IF9kYXRlUmV0dXJuID0ge1xyXG4gICAgICBzdHJpbmdWYWx1ZTogX3N0cmluZ1ZhbHVlLFxyXG4gICAgICBkYXRlVmFsdWU6IHZhbHVlLmlzVmFsaWQoKSA/IHZhbHVlLnRvRGF0ZSgpIDogbnVsbCxcclxuICAgIH07XHJcbiAgICBpZiAoIXRoaXMuY3VzdG9tT3V0cHV0KSB7XHJcbiAgICAgIHRoaXMub25DaGFuZ2UuZW1pdChfZGF0ZVJldHVybik7XHJcbiAgICB9XHJcbiAgICBpZiAoIXRoaXMudmFsdWUgfHwgdGhpcy5jdXN0b21PdXRwdXQpIHtcclxuICAgICAgdGhpcy5kYXRlVmFsdWUgPSB2YWx1ZTtcclxuICAgICAgdGhpcy52YWx1ZSA9IF9zdHJpbmdWYWx1ZTtcclxuICAgICAgaWYgKHRoaXMuY3VzdG9tT3V0cHV0KSB7XHJcbiAgICAgICAgdGhpcy5vbkNoYW5nZS5lbWl0KHRoaXMudmFsdWUpO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgICB0aGlzLmNsb3NlQ2FsZW5kYXIoKTtcclxuICB9XHJcblxyXG4gIG9uQmx1ckhhbmRsZXIodmFsdWU6IHN0cmluZykge1xyXG4gICAgaWYgKHRoaXMuY3VzdG9tT3V0cHV0ID09IHRydWUpIHtcclxuICAgICAgaWYgKHZhbHVlICE9ICcnICYmIHZhbHVlICE9IG51bGwpIHtcclxuICAgICAgICB0aGlzLnZhbHVlID0gdmFsdWU7XHJcbiAgICAgIH1cclxuICAgICAgZWxzZSB7XHJcbiAgICAgICAgdGhpcy52YWx1ZSA9ICcnO1xyXG4gICAgICB9XHJcbiAgICAgIHRoaXMub25DaGFuZ2VSZWdpc3Rlcih0aGlzLnZhbHVlKTtcclxuICAgIH1cclxuICAgIHRoaXMub25CbHVyLmVtaXQodmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgb25LZXlQcmVzcygkZXZlbnQpIHtcclxuICAgIHZhciBrZXlDb2RlID0gJGV2ZW50LmtleUNvZGUgfHwgJGV2ZW50LmNoYXJDb2RlO1xyXG4gICAgdmFyIHZhbHVlID0gU3RyaW5nLmZyb21DaGFyQ29kZShrZXlDb2RlKTtcclxuICAgIGlmICghJGV2ZW50LmN0cmxLZXkgJiYgIXZhbHVlLm1hdGNoKC9eWzAtOVxcL10rJC8pICYmIGtleUNvZGUgIT0gOSAmJiBrZXlDb2RlICE9IDM3ICYmXHJcbiAgICAgIGtleUNvZGUgIT0gMzkgJiYga2V5Q29kZSAhPSA4ICYmIGtleUNvZGUgIT0gNDYgJiYga2V5Q29kZSAhPSAzNSAmJiBrZXlDb2RlICE9IDM2KSB7XHJcbiAgICAgICRldmVudC5wcmV2ZW50RGVmYXVsdCgpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgQEhvc3RMaXN0ZW5lcihcImRvY3VtZW50OmNsaWNrXCIsIFtcIiRldmVudFwiXSlcclxuICBwdWJsaWMgb25DbGlja091dHNpZGVIYW5kbGVyKGV2ZW50KSB7XHJcbiAgICBpZiAoXHJcbiAgICAgIGV2ZW50LnRhcmdldC5vZmZzZXRQYXJlbnQgJiZcclxuICAgICAgZXZlbnQudGFyZ2V0Lm9mZnNldFBhcmVudD8uZ2V0QXR0cmlidXRlKFwiY2xhc3NcIilcclxuICAgICkge1xyXG4gICAgICBpZiAoXHJcbiAgICAgICAgIWV2ZW50LnRhcmdldC5vZmZzZXRQYXJlbnRcclxuICAgICAgICAgIC5nZXRBdHRyaWJ1dGUoXCJjbGFzc1wiKVxyXG4gICAgICAgICAgLmluY2x1ZGVzKFwibWRlLXBvcG92ZXItcGFuZWxcIikgJiZcclxuICAgICAgICAhZXZlbnQudGFyZ2V0Lm9mZnNldFBhcmVudFxyXG4gICAgICAgICAgLmdldEF0dHJpYnV0ZShcImNsYXNzXCIpXHJcbiAgICAgICAgICAuaW5jbHVkZXMoXCJtYXQtY2FsZW5kYXItcGVyaW9kXCIpICYmXHJcbiAgICAgICAgIWV2ZW50LnRhcmdldC5vZmZzZXRQYXJlbnRcclxuICAgICAgICAgIC5nZXRBdHRyaWJ1dGUoXCJjbGFzc1wiKVxyXG4gICAgICAgICAgLmluY2x1ZGVzKFwibWF0LWNhbGVuZGFyLXRhYmxlXCIpXHJcbiAgICAgICkge1xyXG4gICAgICAgIHRoaXMuY2hlY2tPcGVuQ2FsZW5kYXIoKTtcclxuICAgICAgfVxyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5jaGVja09wZW5DYWxlbmRhcigpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBjaGVja09wZW5DYWxlbmRhcigpIHtcclxuICAgIGlmICh0aGlzLl9pc0NhbGVuZGFyT3BlbmVkKSB7XHJcbiAgICAgIGlmICghdGhpcy5faXNPcGVuQ2xpY2tlZCAmJiAhdGhpcy5faXNTZWxlY3RpbmdEYXRlKSB7XHJcbiAgICAgICAgdGhpcy5jbG9zZUNhbGVuZGFyKCk7XHJcbiAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgdGhpcy5faXNPcGVuQ2xpY2tlZCA9IGZhbHNlO1xyXG4gICAgICAgIHRoaXMuX2lzU2VsZWN0aW5nRGF0ZSA9IGZhbHNlO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb3BlbkNhbGVuZGFyKCkge1xyXG4gICAgdGhpcy5fZHhjQ2FsZW5kYXIuYWN0aXZlRGF0ZSA9IHRoaXMuZGF0ZVZhbHVlLmlzVmFsaWQoKVxyXG4gICAgICA/IHRoaXMuZGF0ZVZhbHVlXHJcbiAgICAgIDogbW9tZW50KCk7XHJcbiAgICB0aGlzLl9keGNDYWxlbmRhci5jdXJyZW50VmlldyA9IFwibW9udGhcIjtcclxuICAgIHRoaXMuX2R4Y1RyaWdnZXIub3BlblBvcG92ZXIoKTtcclxuICAgIHRoaXMucmVzZXRDYWxlbmRhclN0YXRlKHRydWUpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIGNsb3NlQ2FsZW5kYXIoKSB7XHJcbiAgICB0aGlzLl9keGNUcmlnZ2VyLmNsb3NlUG9wb3ZlcigpO1xyXG4gICAgdGhpcy5yZXNldENhbGVuZGFyU3RhdGUoKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvblNlbGVjdGluZ0RhdGVIYW5kbGVyKCkge1xyXG4gICAgdGhpcy5faXNTZWxlY3RpbmdEYXRlID0gdHJ1ZTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvblRvdWNoZWQ6ICgpID0+IHZvaWQgPSAoKSA9PiB7IH07XHJcbiAgb25DaGFuZ2VSZWdpc3RlciA9ICh2YWwpID0+IHsgfTtcclxuXHJcbiAgd3JpdGVWYWx1ZSh2YWw6IGFueSk6IHZvaWQge1xyXG4gICAgaWYgKHZhbCAmJiB2YWwgIT0gJycpIHtcclxuICAgICAgdGhpcy52YWx1ZSA9IHRoaXMuaGVscGVyLmNvbnZlcnREYXRlVG9Db250cm9sRm9ybWF0KHZhbCwgdGhpcy5mb3JtYXQpO1xyXG4gICAgfVxyXG4gICAgZWxzZSB7XHJcbiAgICAgIHRoaXMudmFsdWUgPSBudWxsO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPbkNoYW5nZShmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIgPSBmbjtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25Ub3VjaGVkKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25Ub3VjaGVkID0gZm47XHJcbiAgfVxyXG5cclxuICBzZXREaXNhYmxlZFN0YXRlKHZhbHVlKTogdm9pZCB7XHJcbiAgICB0aGlzLmRpc2FibGVkID0gdmFsdWU7XHJcbiAgfVxyXG5cclxuICBmb3JtQXREYXRlU3RydG9PYmogPSAoZGF0ZVN0cjogc3RyaW5nLCBmb3JtYXQ6IHN0cmluZykgPT4ge1xyXG4gICAgaWYgKGRhdGVTdHIpIHtcclxuICAgICAgaWYgKGRhdGVTdHIudG9TdHJpbmcoKS5sZW5ndGggPT0gMTApIHtcclxuICAgICAgICByZXR1cm4gbW9tZW50KGRhdGVTdHIsIGZvcm1hdC50b1VwcGVyQ2FzZSgpKS50b0RhdGUoKTtcclxuICAgICAgfVxyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSByZXNldENhbGVuZGFyU3RhdGUodmFsdWU6IGJvb2xlYW4gPSBmYWxzZSkge1xyXG4gICAgdGhpcy5faXNPcGVuQ2xpY2tlZCA9IHRoaXMuX2lzQ2FsZW5kYXJPcGVuZWQgPSB0aGlzLl9pc1NlbGVjdGluZ0RhdGUgPSB2YWx1ZTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgZ2V0TW9tZW50VmFsdWUodmFsdWU6IHN0cmluZywgZm9ybWF0OiBzdHJpbmcpIHtcclxuICAgIHJldHVybiBtb21lbnQodmFsdWUsIGZvcm1hdC50b1VwcGVyQ2FzZSgpLCB0cnVlKTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgZ2V0RGF0ZVN0cmluZ1ZhbHVlKHZhbHVlOiBNb21lbnQsIGZvcm1hdDogc3RyaW5nKSB7XHJcbiAgICByZXR1cm4gdmFsdWUuZm9ybWF0KGZvcm1hdC50b1VwcGVyQ2FzZSgpKTtcclxuICB9XHJcblxyXG4gIGdldENhbGVuZGFyQ29udGVudFN0eWxlKCkge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgd2lkdGg6IDI5N3B4O1xyXG4gICAgICBiYWNrZ3JvdW5kOiB2YXIoLS1kYXRlLXBpY2tlckJhY2tncm91bmRDb2xvcik7XHJcblxyXG4gICAgICAubWF0LWNhbGVuZGFyIHtcclxuICAgICAgICBmb250LWZhbWlseTogdmFyKC0tZm9udEZhbWlseSk7XHJcbiAgICAgICAgd2lkdGg6IDEwMCU7XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1jYWxlbmRhci1jb250ZW50IHtcclxuICAgICAgICBoZWlnaHQ6IDg4JTtcclxuICAgICAgfVxyXG4gICAgICAubWF0LWNhbGVuZGFyLXRhYmxlIHtcclxuICAgICAgICBoZWlnaHQ6IDEwMCU7XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1jYWxlbmRhci1oZWFkZXIge1xyXG4gICAgICAgIGNvbG9yOiB2YXIoLS1kYXRlLWNvbG9yKTtcclxuICAgICAgICBwYWRkaW5nOiAwcHg7XHJcbiAgICAgICAgbWFyZ2luLWJvdHRvbTogNXB4O1xyXG4gICAgICAgIC5tYXQtY2FsZW5kYXItY29udHJvbHMge1xyXG4gICAgICAgICAgbWFyZ2luOiAwcHg7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIC5tYXQtY2FsZW5kYXItYXJyb3cge1xyXG4gICAgICAgICAgbWFyZ2luLWxlZnQ6IDhweDtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1jYWxlbmRhci10YWJsZS1oZWFkZXIgdGgge1xyXG4gICAgICAgIGZvbnQtc2l6ZTogMTJweDtcclxuICAgICAgfVxyXG5cclxuICAgICAgLm1hdC1jYWxlbmRhci1wZXJpb2QtYnV0dG9uIHtcclxuICAgICAgICBmb250LXNpemU6IDE2cHg7XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1jYWxlbmRhci1ib2R5LXRvZGF5Om5vdCgubWF0LWNhbGVuZGFyLWJvZHktc2VsZWN0ZWQpIHtcclxuICAgICAgICBib3JkZXItY29sb3I6IHZhcigtLWRhdGUtcGlja2VyQWN0dWFsRGF0ZSk7XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1jYWxlbmRhci1ib2R5LXNlbGVjdGVkIHtcclxuICAgICAgICBib3JkZXItY29sb3I6IHZhcigtLWRhdGUtcGlja2VyU2VsZWN0ZWREYXRlQmFja2dyb3VuZENvbG9yKTtcclxuICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1kYXRlLXBpY2tlclNlbGVjdGVkRGF0ZUJhY2tncm91bmRDb2xvcik7XHJcbiAgICAgICAgY29sb3I6IHZhcigtLWRhdGUtcGlja2VyU2VsZWN0ZWREYXRlQ29sb3IpICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgJi5tYXQtY2FsZW5kYXItYm9keS10b2RheSB7XHJcbiAgICAgICAgICBib3JkZXI6IG5vbmU7XHJcbiAgICAgICAgICBib3gtc2hhZG93OiBub25lO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICBtYXQtbW9udGgtdmlldyAubWF0LWNhbGVuZGFyLWJvZHktY2VsbC1jb250ZW50IHtcclxuICAgICAgICB3aWR0aDogMjhweDtcclxuICAgICAgICBoZWlnaHQ6IDI4cHg7XHJcbiAgICAgICAgY29sb3I6IHZhcigtLWRhdGUtcGlja2VyRm9udENvbG9yKTtcclxuICAgICAgfVxyXG5cclxuICAgICAgdGQ6bm90KC5tYXQtY2FsZW5kYXItYm9keS1kaXNhYmxlZCkgLm1hdC1jYWxlbmRhci1ib2R5LWNlbGwtY29udGVudCB7XHJcbiAgICAgICAgJjpub3QoLm1hdC1jYWxlbmRhci1ib2R5LXNlbGVjdGVkKTpob3ZlciB7XHJcbiAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoXHJcbiAgICAgICAgICAgIC0tZGF0ZS1waWNrZXJIb3ZlckRhdGVCYWNrZ3JvdW5kQ29sb3JcclxuICAgICAgICAgICkgIWltcG9ydGFudDtcclxuICAgICAgICAgIGNvbG9yOiB2YXIoLS1kYXRlLXBpY2tlckhvdmVyRGF0ZUZvbnRDb2xvcikgIWltcG9ydGFudDtcclxuICAgICAgICB9XHJcbiAgICAgICAgbWF0LW11bHRpLXllYXItdmlldyAubWF0LWNhbGVuZGFyLWJvZHktY2VsbC1jb250ZW50LFxyXG4gICAgICAgIG1hdC15ZWFyLXZpZXcgLm1hdC1jYWxlbmRhci1ib2R5LWNlbGwtY29udGVudCB7XHJcbiAgICAgICAgICB3aWR0aDogNTVweDtcclxuICAgICAgICAgIGhlaWdodDogMzNweDtcclxuICAgICAgICB9XHJcbiAgICAgICAgLm1hdC1jYWxlbmRhci1wZXJpb2QtYnV0dG9uIHtcclxuICAgICAgICAgIHBhZGRpbmc6IDBweDtcclxuICAgICAgICAgIGhlaWdodDogMzRweDtcclxuICAgICAgICAgIHdpZHRoOiA5NHB4O1xyXG4gICAgICAgICAgJjpob3ZlciB7XHJcbiAgICAgICAgICAgIGJhY2tncm91bmQ6ICMwMDAwMDAxMjtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG4gIGdldER5bmFtaWNTdHlsZSgpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgICYuZGlzYWJsZWQge1xyXG4gICAgICAgIGN1cnNvcjogbm90LWFsbG93ZWQgIWltcG9ydGFudDtcclxuICAgICAgfVxyXG4gICAgICAuZGlzYWJsZWQge1xyXG4gICAgICAgIGN1cnNvcjogbm90LWFsbG93ZWQgIWltcG9ydGFudDtcclxuICAgICAgfVxyXG4gICAgICAubWF0LWZvcm0tZmllbGQge1xyXG4gICAgICAgIC5tYXQtZm9ybS1maWVsZC13cmFwcGVyIHtcclxuICAgICAgICAgIC5tYXQtZm9ybS1maWVsZC11bmRlcmxpbmUge1xyXG4gICAgICAgICAgICAmOmZvY3VzIHtcclxuICAgICAgICAgICAgICBvdXRsaW5lOiAtd2Via2l0LWZvY3VzLXJpbmctY29sb3IgYXV0byAxcHg7XHJcbiAgICAgICAgICAgICAgb3V0bGluZS1jb2xvcjogdmFyKC0tZGF0ZS1mb2N1c0NvbG9yKTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICAmOm5vdCguZGlzYWJsZWQpIHtcclxuICAgICAgICBkeGMtaW5wdXQtc3VmZml4LWljb24ge1xyXG4gICAgICAgICAgY3Vyc29yOiBwb2ludGVyICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgICAmOmZvY3VzIHtcclxuICAgICAgICAgICAgb3V0bGluZTogLXdlYmtpdC1mb2N1cy1yaW5nLWNvbG9yIGF1dG8gMXB4O1xyXG4gICAgICAgICAgICBvdXRsaW5lLWNvbG9yOiB2YXIoLS1kYXRlLWZvY3VzQ29sb3IpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcbn1cclxuIl19