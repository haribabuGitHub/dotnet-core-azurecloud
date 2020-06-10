/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-date/dxc-date.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, Output, EventEmitter, HostBinding, ViewChild } from "@angular/core";
import { DatePipe } from '@angular/common';
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import { MatDatepicker } from "@angular/material";
import { FormControl } from "@angular/forms";
import * as momentImported from "moment";
/** @type {?} */
const moment = momentImported;
/** @enum {number} */
const Formats = {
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
export class DxcDateComponent {
    /**
     * @param {?} utils
     * @param {?} datePipe
     */
    constructor(utils, datePipe) {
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
    ngOnInit() {
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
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
        () => {
            this.picker._datepickerInput["_dateFormats"].display.dateInput = this.format.toUpperCase();
        }));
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
        this.isDisabled = this.disabled;
        this.format =
            this.format != null
                ? this.format.toUpperCase()
                : this.defaultInputs.getValue().format;
        this.showValue = this.getTransformedValue();
        this.maskObject = { format: this.format, showMask: this.showMask };
        this.matcher.setInvalid(this.invalid);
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
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    valueChanged($event) {
        /** @type {?} */
        let _dateValue = moment($event, this.format, true);
        if (_dateValue.isValid()) {
            this.value = $event;
            this.showValue = this.datePipe.transform(this.value, this.dateFormat());
            this.onChange.emit({ stringValue: this.value, dateValue: this.showValue });
        }
        else {
            this.onChange.emit({ stringValue: this.value, dateValue: this.showValue });
        }
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    dateInput($event) {
        this.onInputChange.emit($event.targetElement.value);
    }
    /**
     * @return {?}
     */
    dateFormat() {
        return this.format.toLowerCase().replace(/m/g, "M");
    }
    /**
     * Check the user format and throw an error if it is not compatible
     * @private
     * @return {?}
     */
    checkFormat() {
        /** @type {?} */
        const isFormatCorrect = Object.values(Formats).includes(this.format);
        if (!isFormatCorrect) {
            throw new Error("Invalid Date format");
        }
    }
    /**
     * @private
     * @return {?}
     */
    getTransformedValue() {
        /** @type {?} */
        const value = this.datePipe.transform(this.value, this.dateFormat());
        return value !== undefined && value !== null ?
            new Date(value) : undefined;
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
      .mat-icon-button {
        width: 33px;
        height: 33px;
        .mat-button-ripple {
          width: 33px;
          height: 33px;
        }
      }
      .mat-form-field-suffix {
        margin-right: 8px;
      }

      .mat-form-field {
        ${this.utils.getMargins(inputs.margin)}
        ${this.utils.calculateWidth(this.sizes, inputs)}
        line-height: unset;
        &.form-field-should-float {
          label {
            color: black;
          }
        }
      }

      img {
        width: 20px;
        height: 20px;
      }

      .mat-form-field-wrapper {
      }
      .mat-datepicker-toggle-default-icon {
        width: 20px !important;
        height: 20px;
      }
      .mat-form-field-infix {
      }
      .mat-form-field-infix .mat-form-field-label-wrapper {
        display: flex;
        .mat-form-field-label {
          flex-direction: row-reverse;
          justify-content: flex-end;
          display: flex !important;
        }
      }

      .dxc-date-date-panel {
        padding: 20px;
        height: 314px;
        width: 256px;

        .mat-calendar-content {
          height: 88%;
        }
        .mat-calendar-table {
          height: 100%;
        }
        .mat-calendar-header {
          color: black;
          padding: 0px;
          .mat-calendar-controls {
            margin: 0px;
          }
          .mat-calendar-arrow {
            margin-left: 8px;
          }
        }
        div.mat-calendar-body-selected {
          border-color: var(--black);
          background: var(--black);
          color: var(--yellow);
        }
        mat-month-view .mat-calendar-body-cell-content {
          width: 28px;
          height: 28px;
        }
        td:not(.mat-calendar-body-disabled) .mat-calendar-body-cell-content {
          &:hover {
            background-color: var(--lightGrey) !important;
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
      }
    `;
    }
}
DxcDateComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-date",
                template: " <mat-form-field theme [class.disabled]=\"disabled\"> \r\n  <mat-label *ngIf=\"label && (showValue === null  || showValue === undefined)\">{{ label }}</mat-label>\r\n  <input\r\n    matInput\r\n    [min]=\"min\"\r\n    [max]=\"max\"\r\n    [matDatepicker]=\"picker\"\r\n    [required]=\"required\"\r\n    [dxcMask]=\"maskObject\"\r\n    [formControl]=\"formControl\"\r\n    [errorStateMatcher]=\"matcher\"\r\n    (dateInput)=\"dateInput($event)\"\r\n    (dateChange)=\"valueChanged($event)\"\r\n    placeholder={{format}}\r\n    [(ngModel)] = \"showValue\"\r\n    (change)=\"valueChanged($event)\"\r\n  /> \r\n  <mat-datepicker-toggle matSuffix [for]=\"picker\">\r\n    <img *ngIf=\"iconSrc\" matDatepickerToggleIcon src=\"{{ iconSrc }}\" />\r\n  </mat-datepicker-toggle>\r\n  <mat-datepicker [panelClass]=\"'dxc-date-date-panel'\" #picker></mat-datepicker>\r\n  <mat-hint *ngIf=\"assistiveText\">{{ assistiveText }}</mat-hint>\r\n</mat-form-field>\r\n",
                providers: [CssUtils, DatePipe],
                styles: [":host.dxc-light ::ng-deep .mat-form-field-infix .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--darkRed)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-hint{color:var(--darkRed)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-empty mat-label{color:var(--darkGrey)}:host.dxc-light ::ng-deep .mat-form-field-invalid.mat-focused .mat-form-field-empty mat-label{color:var(--darkRed)}:host.dxc-light ::ng-deep .mat-form-field-invalid .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--darkRed)}:host.dxc-light ::ng-deep label.mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--black)}:host.dxc-light ::ng-deep .mat-icon-button:hover .mat-button-ripple{background-color:var(--darkGrey);opacity:.25}:host.dxc-light .mat-form-field.disabled{opacity:.3;pointer-events:none}", ":host.dxc-dark .mat-hint,:host.dxc-dark mat-form-field:not(.mat-form-field-invalid),:host.dxc-dark mat-label{color:var(--lightGrey)}:host.dxc-dark input{caret-color:var(--white);color:var(--white)}:host.dxc-dark input::-webkit-input-placeholder{color:var(--lightGrey)}:host.dxc-dark input::-moz-placeholder{color:var(--lightGrey)}:host.dxc-dark input:-ms-input-placeholder{color:var(--lightGrey)}:host.dxc-dark input::-ms-input-placeholder{color:var(--lightGrey)}:host.dxc-dark input::placeholder{color:var(--lightGrey)}:host.dxc-dark .mat-focused .mat-form-field-empty mat-label{color:var(--white)}:host.dxc-dark label.mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--white)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-prefix span,:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-suffix span{color:var(--yellow)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-ripple{background-color:var(--white)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-underline{background-color:var(--white)}:host.dxc-dark .mat-form-field.disabled{pointer-events:none}:host.dxc-dark .mat-form-field.disabled .mat-form-field-suffix{opacity:.3}:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-form-field-label-wrapper label mat-label,:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-hint,:host.dxc-dark .mat-form-field.disabled ::ng-deep input{color:var(--darkGrey)}:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-form-field-ripple,:host.dxc-dark .mat-form-field.disabled ::ng-deep .mat-form-field-underline{background-color:var(--darkGrey)}:host.dxc-dark ::ng-deep .mat-form-field-infix .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--lightRed)}:host.dxc-dark ::ng-deep .mat-focused .mat-form-field-empty mat-label{color:var(--white)}:host.dxc-dark ::ng-deep label.mat-form-field-label.mat-form-field-empty{color:var(--lightGrey)}:host.dxc-dark ::ng-deep label.mat-form-field-label:not(.mat-form-field-empty){color:var(--white)}:host.dxc-dark ::ng-deep .mat-icon-button:hover .mat-button-ripple{background-color:var(--white);opacity:.25}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-ripple{background-color:var(--lightRed)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-hint{color:var(--lightRed)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-empty mat-label{color:var(--lightGrey)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid.mat-focused .mat-form-field-empty mat-label{color:var(--lightRed)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-label:not(.mat-form-field-empty) mat-label{color:var(--lightRed)}:host.dxc-dark ::ng-deep .mat-form-field.mat-form-field-invalid .mat-form-field-underline{background-color:var(--lightRed)}"]
            }] }
];
/** @nocollapse */
DxcDateComponent.ctorParameters = () => [
    { type: CssUtils },
    { type: DatePipe }
];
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
class InvalidStateMatcher {
    constructor() {
        this.invalid = false;
    }
    /**
     * @return {?}
     */
    isErrorState() {
        return this.invalid;
    }
    /**
     * @param {?} invalid
     * @return {?}
     */
    setInvalid(invalid) {
        this.invalid = invalid;
    }
}
if (false) {
    /**
     * @type {?}
     * @private
     */
    InvalidStateMatcher.prototype.invalid;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWRhdGUuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vQGRpYWFzL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy1kYXRlL2R4Yy1kYXRlLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBRVQsS0FBSyxFQUNMLE1BQU0sRUFDTixZQUFZLEVBQ1osV0FBVyxFQUVYLFNBQVMsRUFFVixNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0saUJBQWlCLENBQUM7QUFDM0MsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFFcEMsT0FBTyxFQUFxQixhQUFhLEVBQUUsTUFBTSxtQkFBbUIsQ0FBQztBQUVyRSxPQUFPLEVBQUUsV0FBVyxFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDN0MsT0FBTyxLQUFLLGNBQWMsTUFBTSxRQUFRLENBQUM7O01BRW5DLE1BQU0sR0FBRyxjQUFjOztBQUU3QixNQUFZLE9BQU87SUFDakIsWUFBWSxHQUFBO0lBQ1osWUFBWSxHQUFBO0lBQ1osWUFBWSxHQUFBO0lBQ1osWUFBWSxHQUFBO0lBQ1osWUFBWSxHQUFBO0lBQ1osWUFBWSxHQUFBO0lBQ1osWUFBWSxHQUFBO0lBQ1osWUFBWSxHQUFBO0lBQ1osWUFBWSxHQUFBO0VBQ2I7O2dCQVRDLFlBQVksS0FBWixZQUFZO2dCQUNaLFlBQVksS0FBWixZQUFZO2dCQUNaLFlBQVksS0FBWixZQUFZO2dCQUNaLFlBQVksS0FBWixZQUFZO2dCQUNaLFlBQVksS0FBWixZQUFZO2dCQUNaLFlBQVksS0FBWixZQUFZO2dCQUNaLFlBQVksS0FBWixZQUFZO2dCQUNaLFlBQVksS0FBWixZQUFZO2dCQUNaLFlBQVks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bkRyQywrQkFBa0I7O0lBQ2xCLCtCQUFrQjs7SUFDbEIsaUNBQW9COztJQUNwQixpQ0FBdUI7O0lBQ3ZCLG1DQUEwQjs7SUFDMUIseUNBQWdDOztJQUNoQyxvQ0FBMkI7O0lBQzNCLG9DQUEyQjs7SUFDM0IseUNBQStCOztJQUMvQixtQ0FBeUI7O0lBQ3pCLGdDQUFzQjs7SUFDdEIsOEJBQW9COztJQUNwQixrQ0FBd0I7O0lBQ3hCLG9DQUEyQjs7SUFDM0IsaUNBQXVCOztJQUN2QixrQ0FBcUI7O0lBQ3JCLGdDQUFzQjs7SUFFdEIsb0NBQXVFOztJQUN2RSx5Q0FBNEU7O0lBRTVFLHFDQUFnQzs7SUFDaEMsbUNBQXdEOztJQUN4RCxrQ0FBdUQ7O0lBQ3ZELHNDQUEyRDs7SUFFM0QseUNBa0JHOztJQUVILHNDQUFzQjs7SUFDdEIsbUNBQTJDOztJQUMzQyx1Q0FBdUM7O0lBQ3ZDLHFDQUFlOztJQUVmLGtDQUFrRTs7SUFFbEUsaUNBSUU7Ozs7O0lBRVUsaUNBQXVCOzs7OztJQUFFLG9DQUEwQjs7Ozs7QUEyTGpFLE1BQU0sbUJBQW1CO0lBQXpCO1FBQ1UsWUFBTyxHQUFHLEtBQUssQ0FBQztJQVExQixDQUFDOzs7O0lBUEMsWUFBWTtRQUNWLE9BQU8sSUFBSSxDQUFDLE9BQU8sQ0FBQztJQUN0QixDQUFDOzs7OztJQUVNLFVBQVUsQ0FBQyxPQUFnQjtRQUNoQyxJQUFJLENBQUMsT0FBTyxHQUFHLE9BQU8sQ0FBQztJQUN6QixDQUFDO0NBQ0Y7Ozs7OztJQVJDLHNDQUF3QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIE9uQ2hhbmdlcyxcclxuICBJbnB1dCxcclxuICBPdXRwdXQsXHJcbiAgRXZlbnRFbWl0dGVyLFxyXG4gIEhvc3RCaW5kaW5nLFxyXG4gIE9uSW5pdCxcclxuICBWaWV3Q2hpbGQsXHJcbiAgU2ltcGxlQ2hhbmdlc1xyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IERhdGVQaXBlIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uJztcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tIFwiLi4vdXRpbHNcIjtcclxuXHJcbmltcG9ydCB7IEVycm9yU3RhdGVNYXRjaGVyLCBNYXREYXRlcGlja2VyIH0gZnJvbSBcIkBhbmd1bGFyL21hdGVyaWFsXCI7XHJcblxyXG5pbXBvcnQgeyBGb3JtQ29udHJvbCB9IGZyb20gXCJAYW5ndWxhci9mb3Jtc1wiO1xyXG5pbXBvcnQgKiBhcyBtb21lbnRJbXBvcnRlZCBmcm9tIFwibW9tZW50XCI7XHJcblxyXG5jb25zdCBtb21lbnQgPSBtb21lbnRJbXBvcnRlZDtcclxuXHJcbmV4cG9ydCBlbnVtIEZvcm1hdHMge1xyXG4gIFwiTU0vREQvWVlZWVwiLFxyXG4gIFwiREQvTU0vWVlZWVwiLFxyXG4gIFwiWVlZWS9NTS9ERFwiLFxyXG4gIFwiWVlZWS1NTS1ERFwiLFxyXG4gIFwiREQtTU0tWVlZWVwiLFxyXG4gIFwiTU0tREQtWVlZWVwiLFxyXG4gIFwiREQuTU0uWVlZWVwiLFxyXG4gIFwiTU0uREQuWVlZWVwiLFxyXG4gIFwiWVlZWS5NTS5ERFwiXHJcbn1cclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1kYXRlXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtZGF0ZS5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW1xyXG4gICAgXCIuL2R4Yy1saWdodC1kYXRlLnNjc3NcIixcclxuICAgIFwiLi9keGMtZGFyay1kYXRlLnNjc3NcIlxyXG4gIF0sXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHMsIERhdGVQaXBlXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjRGF0ZUNvbXBvbmVudCBpbXBsZW1lbnRzIE9uQ2hhbmdlcywgT25Jbml0IHtcclxuICBASW5wdXQoKSBtaW46IGFueTtcclxuICBASW5wdXQoKSBtYXg6IGFueTtcclxuICBASW5wdXQoKSB2YWx1ZTogYW55O1xyXG4gIEBJbnB1dCgpIHRoZW1lOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgaW52YWxpZDogYm9vbGVhbjtcclxuICBASW5wdXQoKSBkaXNhYmxlUmlwcGxlOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVkOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIHJlcXVpcmVkOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIGFzc2lzdGl2ZVRleHQ6IHN0cmluZztcclxuICBASW5wdXQoKSBpY29uU3JjOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgbmFtZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGlkOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgZm9ybWF0OiBzdHJpbmc7XHJcbiAgQElucHV0KCkgc2hvd01hc2s6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgbGFiZWw6IHN0cmluZztcclxuICBASW5wdXQoKSBtYXJnaW46IGFueTtcclxuICBASW5wdXQoKSBzaXplOiBzdHJpbmc7XHJcblxyXG4gIEBPdXRwdXQoKSBwdWJsaWMgb25DaGFuZ2U6IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIHB1YmxpYyBvbklucHV0Q2hhbmdlOiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICBASG9zdEJpbmRpbmcoXCJjbGFzc1wiKSBjbGFzc05hbWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuZHhjLWxpZ2h0XCIpIGlzTGlnaHQ6IGJvb2xlYW4gPSB0cnVlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmR4Yy1kYXJrXCIpIGlzRGFyazogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmRpc2FibGVkXCIpIGlzRGlzYWJsZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICBtaW46IG51bGwsXHJcbiAgICBtYXg6IG51bGwsXHJcbiAgICB2YWx1ZTogbnVsbCxcclxuICAgIHRoZW1lOiBcImxpZ2h0XCIsXHJcbiAgICBpbnZhbGlkOiBmYWxzZSxcclxuICAgIGRpc2FibGVkOiBmYWxzZSxcclxuICAgIGRpc2FibGVSaXBwbGU6IGZhbHNlLFxyXG4gICAgcmVxdWlyZWQ6IGZhbHNlLFxyXG4gICAgYXNzaXN0aXZlVGV4dDogbnVsbCxcclxuICAgIGljb25TcmM6IG51bGwsXHJcbiAgICBuYW1lOiBudWxsLFxyXG4gICAgaWQ6IG51bGwsXHJcbiAgICBmb3JtYXQ6IFwiREQvTU0vWVlZWVwiLFxyXG4gICAgc2hvd01hc2s6IHRydWUsXHJcbiAgICBsYWJlbDogbnVsbCxcclxuICAgIG1hcmdpbjogbnVsbCxcclxuICAgIHNpemU6IFwibWVkaXVtXCJcclxuICB9KTtcclxuXHJcbiAgcHVibGljIG1hc2tPYmplY3Q6IHt9O1xyXG4gIHB1YmxpYyBtYXRjaGVyID0gbmV3IEludmFsaWRTdGF0ZU1hdGNoZXIoKTtcclxuICBwdWJsaWMgZm9ybUNvbnRyb2wgPSBuZXcgRm9ybUNvbnRyb2woKTtcclxuICBzaG93VmFsdWU6IGFueTtcclxuXHJcbiAgQFZpZXdDaGlsZChcInBpY2tlclwiLCB7IHN0YXRpYzogdHJ1ZSB9KSBwaWNrZXI6IE1hdERhdGVwaWNrZXI8YW55PjtcclxuXHJcbiAgc2l6ZXMgPSB7XHJcbiAgICBtZWRpdW06IFwiMjQwcHhcIixcclxuICAgIGxhcmdlOiBcIjQ4MHB4XCIsXHJcbiAgICBmaWxsUGFyZW50OiBcIjEwMCVcIlxyXG4gIH07XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzLCBwcml2YXRlIGRhdGVQaXBlOiBEYXRlUGlwZSkge31cclxuXHJcbiAgcHVibGljIG5nT25Jbml0KCk6IHZvaWQge1xyXG5cclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgICB0aGlzLmZvcm1hdCA9XHJcbiAgICAgIHRoaXMuZm9ybWF0ICE9IG51bGxcclxuICAgICAgICA/IHRoaXMuZm9ybWF0LnRvVXBwZXJDYXNlKClcclxuICAgICAgICA6IHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLmZvcm1hdDtcclxuICAgIHRoaXMuY2hlY2tGb3JtYXQoKTtcclxuICAgIHRoaXMuc2hvd1ZhbHVlID0gdGhpcy5nZXRUcmFuc2Zvcm1lZFZhbHVlKCk7XHJcbiAgICB0aGlzLm1hc2tPYmplY3QgPSB7IGZvcm1hdDogdGhpcy5mb3JtYXQsIHNob3dNYXNrOiB0aGlzLnNob3dNYXNrIH07XHJcbiAgICB0aGlzLm1hdGNoZXIuc2V0SW52YWxpZCh0aGlzLmludmFsaWQpO1xyXG5cclxuICAgIHRoaXMucGlja2VyLm9wZW5lZFN0cmVhbS5zdWJzY3JpYmUoKCkgPT4ge1xyXG4gICAgICB0aGlzLnBpY2tlci5fZGF0ZXBpY2tlcklucHV0W1xyXG4gICAgICAgIFwiX2RhdGVGb3JtYXRzXCJcclxuICAgICAgXS5kaXNwbGF5LmRhdGVJbnB1dCA9IHRoaXMuZm9ybWF0LnRvVXBwZXJDYXNlKCk7XHJcbiAgICB9KTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKTogdm9pZCB7XHJcbiAgICBpZiAodGhpcy50aGVtZSA9PT0gXCJkYXJrXCIpIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gZmFsc2U7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gdHJ1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IHRydWU7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgICB0aGlzLmlzRGlzYWJsZWQgPSB0aGlzLmRpc2FibGVkO1xyXG4gICAgdGhpcy5mb3JtYXQgPVxyXG4gICAgICB0aGlzLmZvcm1hdCAhPSBudWxsXHJcbiAgICAgICAgPyB0aGlzLmZvcm1hdC50b1VwcGVyQ2FzZSgpXHJcbiAgICAgICAgOiB0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKS5mb3JtYXQ7XHJcblxyXG4gICAgdGhpcy5zaG93VmFsdWUgPSB0aGlzLmdldFRyYW5zZm9ybWVkVmFsdWUoKTtcclxuICAgIHRoaXMubWFza09iamVjdCA9IHsgZm9ybWF0OiB0aGlzLmZvcm1hdCwgc2hvd01hc2s6IHRoaXMuc2hvd01hc2sgfTtcclxuICAgIHRoaXMubWF0Y2hlci5zZXRJbnZhbGlkKHRoaXMuaW52YWxpZCk7XHJcbiAgICBjb25zdCBpbnB1dHMgPSBPYmplY3Qua2V5cyhjaGFuZ2VzKS5yZWR1Y2UoKHJlc3VsdCwgaXRlbSkgPT4ge1xyXG4gICAgICByZXN1bHRbaXRlbV0gPSBjaGFuZ2VzW2l0ZW1dLmN1cnJlbnRWYWx1ZTtcclxuICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgIH0sIHt9KTtcclxuICAgIHRoaXMuZGVmYXVsdElucHV0cy5uZXh0KHsgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIC4uLmlucHV0cyB9KTtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgdmFsdWVDaGFuZ2VkKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICBsZXQgX2RhdGVWYWx1ZSA9IG1vbWVudCgkZXZlbnQsIHRoaXMuZm9ybWF0LCB0cnVlKTtcclxuICAgIGlmIChfZGF0ZVZhbHVlLmlzVmFsaWQoKSkge1xyXG4gICAgICB0aGlzLnZhbHVlID0gJGV2ZW50OyAgXHJcbiAgICAgIHRoaXMuc2hvd1ZhbHVlID0gdGhpcy5kYXRlUGlwZS50cmFuc2Zvcm0odGhpcy52YWx1ZSwgdGhpcy5kYXRlRm9ybWF0KCkpO1xyXG4gICAgICB0aGlzLm9uQ2hhbmdlLmVtaXQoe3N0cmluZ1ZhbHVlOiB0aGlzLnZhbHVlLCBkYXRlVmFsdWU6IHRoaXMuc2hvd1ZhbHVlfSk7XHJcbiAgICB9ZWxzZXtcclxuICAgICAgdGhpcy5vbkNoYW5nZS5lbWl0KHtzdHJpbmdWYWx1ZTogdGhpcy52YWx1ZSwgZGF0ZVZhbHVlOiB0aGlzLnNob3dWYWx1ZX0pO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcHVibGljIGRhdGVJbnB1dCgkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vbklucHV0Q2hhbmdlLmVtaXQoJGV2ZW50LnRhcmdldEVsZW1lbnQudmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIGRhdGVGb3JtYXQoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5mb3JtYXQudG9Mb3dlckNhc2UoKS5yZXBsYWNlKC9tL2csIFwiTVwiKTtcclxuICB9XHJcblxyXG4gIC8qKlxyXG4gICAqIENoZWNrIHRoZSB1c2VyIGZvcm1hdCBhbmQgdGhyb3cgYW4gZXJyb3IgaWYgaXQgaXMgbm90IGNvbXBhdGlibGVcclxuICAgKi9cclxuICBwcml2YXRlIGNoZWNrRm9ybWF0KCk6IHZvaWQge1xyXG4gICAgY29uc3QgaXNGb3JtYXRDb3JyZWN0ID0gT2JqZWN0LnZhbHVlcyhGb3JtYXRzKS5pbmNsdWRlcyh0aGlzLmZvcm1hdCk7XHJcbiAgICBpZiAoIWlzRm9ybWF0Q29ycmVjdCkge1xyXG4gICAgICB0aHJvdyBuZXcgRXJyb3IoXCJJbnZhbGlkIERhdGUgZm9ybWF0XCIpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBnZXRUcmFuc2Zvcm1lZFZhbHVlKCl7XHJcbiAgICBjb25zdCB2YWx1ZSA9IHRoaXMuZGF0ZVBpcGUudHJhbnNmb3JtKHRoaXMudmFsdWUsIHRoaXMuZGF0ZUZvcm1hdCgpKTtcclxuICAgIHJldHVybiB2YWx1ZSAhPT0gdW5kZWZpbmVkICYmIHZhbHVlIT09IG51bGwgPyBcclxuICAgIG5ldyBEYXRlKHZhbHVlKSA6IHVuZGVmaW5lZDtcclxuICB9XHJcblxyXG4gIGdldER5bmFtaWNTdHlsZShpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgICYuZGlzYWJsZWQge1xyXG4gICAgICAgIGN1cnNvcjogbm90LWFsbG93ZWQ7XHJcbiAgICAgIH1cclxuICAgICAgLmRpc2FibGVkIHtcclxuICAgICAgICBjdXJzb3I6IG5vdC1hbGxvd2VkO1xyXG4gICAgICB9XHJcbiAgICAgIC5tYXQtaWNvbi1idXR0b24ge1xyXG4gICAgICAgIHdpZHRoOiAzM3B4O1xyXG4gICAgICAgIGhlaWdodDogMzNweDtcclxuICAgICAgICAubWF0LWJ1dHRvbi1yaXBwbGUge1xyXG4gICAgICAgICAgd2lkdGg6IDMzcHg7XHJcbiAgICAgICAgICBoZWlnaHQ6IDMzcHg7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIC5tYXQtZm9ybS1maWVsZC1zdWZmaXgge1xyXG4gICAgICAgIG1hcmdpbi1yaWdodDogOHB4O1xyXG4gICAgICB9XHJcblxyXG4gICAgICAubWF0LWZvcm0tZmllbGQge1xyXG4gICAgICAgICR7dGhpcy51dGlscy5nZXRNYXJnaW5zKGlucHV0cy5tYXJnaW4pfVxyXG4gICAgICAgICR7dGhpcy51dGlscy5jYWxjdWxhdGVXaWR0aCh0aGlzLnNpemVzLCBpbnB1dHMpfVxyXG4gICAgICAgIGxpbmUtaGVpZ2h0OiB1bnNldDtcclxuICAgICAgICAmLmZvcm0tZmllbGQtc2hvdWxkLWZsb2F0IHtcclxuICAgICAgICAgIGxhYmVsIHtcclxuICAgICAgICAgICAgY29sb3I6IGJsYWNrO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG5cclxuICAgICAgaW1nIHtcclxuICAgICAgICB3aWR0aDogMjBweDtcclxuICAgICAgICBoZWlnaHQ6IDIwcHg7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIC5tYXQtZm9ybS1maWVsZC13cmFwcGVyIHtcclxuICAgICAgfVxyXG4gICAgICAubWF0LWRhdGVwaWNrZXItdG9nZ2xlLWRlZmF1bHQtaWNvbiB7XHJcbiAgICAgICAgd2lkdGg6IDIwcHggIWltcG9ydGFudDtcclxuICAgICAgICBoZWlnaHQ6IDIwcHg7XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1mb3JtLWZpZWxkLWluZml4IHtcclxuICAgICAgfVxyXG4gICAgICAubWF0LWZvcm0tZmllbGQtaW5maXggLm1hdC1mb3JtLWZpZWxkLWxhYmVsLXdyYXBwZXIge1xyXG4gICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgLm1hdC1mb3JtLWZpZWxkLWxhYmVsIHtcclxuICAgICAgICAgIGZsZXgtZGlyZWN0aW9uOiByb3ctcmV2ZXJzZTtcclxuICAgICAgICAgIGp1c3RpZnktY29udGVudDogZmxleC1lbmQ7XHJcbiAgICAgICAgICBkaXNwbGF5OiBmbGV4ICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcblxyXG4gICAgICAuZHhjLWRhdGUtZGF0ZS1wYW5lbCB7XHJcbiAgICAgICAgcGFkZGluZzogMjBweDtcclxuICAgICAgICBoZWlnaHQ6IDMxNHB4O1xyXG4gICAgICAgIHdpZHRoOiAyNTZweDtcclxuXHJcbiAgICAgICAgLm1hdC1jYWxlbmRhci1jb250ZW50IHtcclxuICAgICAgICAgIGhlaWdodDogODglO1xyXG4gICAgICAgIH1cclxuICAgICAgICAubWF0LWNhbGVuZGFyLXRhYmxlIHtcclxuICAgICAgICAgIGhlaWdodDogMTAwJTtcclxuICAgICAgICB9XHJcbiAgICAgICAgLm1hdC1jYWxlbmRhci1oZWFkZXIge1xyXG4gICAgICAgICAgY29sb3I6IGJsYWNrO1xyXG4gICAgICAgICAgcGFkZGluZzogMHB4O1xyXG4gICAgICAgICAgLm1hdC1jYWxlbmRhci1jb250cm9scyB7XHJcbiAgICAgICAgICAgIG1hcmdpbjogMHB4O1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgLm1hdC1jYWxlbmRhci1hcnJvdyB7XHJcbiAgICAgICAgICAgIG1hcmdpbi1sZWZ0OiA4cHg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGRpdi5tYXQtY2FsZW5kYXItYm9keS1zZWxlY3RlZCB7XHJcbiAgICAgICAgICBib3JkZXItY29sb3I6IHZhcigtLWJsYWNrKTtcclxuICAgICAgICAgIGJhY2tncm91bmQ6IHZhcigtLWJsYWNrKTtcclxuICAgICAgICAgIGNvbG9yOiB2YXIoLS15ZWxsb3cpO1xyXG4gICAgICAgIH1cclxuICAgICAgICBtYXQtbW9udGgtdmlldyAubWF0LWNhbGVuZGFyLWJvZHktY2VsbC1jb250ZW50IHtcclxuICAgICAgICAgIHdpZHRoOiAyOHB4O1xyXG4gICAgICAgICAgaGVpZ2h0OiAyOHB4O1xyXG4gICAgICAgIH1cclxuICAgICAgICB0ZDpub3QoLm1hdC1jYWxlbmRhci1ib2R5LWRpc2FibGVkKSAubWF0LWNhbGVuZGFyLWJvZHktY2VsbC1jb250ZW50IHtcclxuICAgICAgICAgICY6aG92ZXIge1xyXG4gICAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1saWdodEdyZXkpICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBtYXQtbXVsdGkteWVhci12aWV3IC5tYXQtY2FsZW5kYXItYm9keS1jZWxsLWNvbnRlbnQsXHJcbiAgICAgICAgICBtYXQteWVhci12aWV3IC5tYXQtY2FsZW5kYXItYm9keS1jZWxsLWNvbnRlbnQge1xyXG4gICAgICAgICAgICB3aWR0aDogNTVweDtcclxuICAgICAgICAgICAgaGVpZ2h0OiAzM3B4O1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgLm1hdC1jYWxlbmRhci1wZXJpb2QtYnV0dG9uIHtcclxuICAgICAgICAgICAgcGFkZGluZzogMHB4O1xyXG4gICAgICAgICAgICBoZWlnaHQ6IDM0cHg7XHJcbiAgICAgICAgICAgIHdpZHRoOiA5NHB4O1xyXG4gICAgICAgICAgICAmOmhvdmVyIHtcclxuICAgICAgICAgICAgICBiYWNrZ3JvdW5kOiAjMDAwMDAwMTI7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG59XHJcbi8qKiBFcnJvciB3aGVuIGludmFsaWQgY29udHJvbCBpcyBkaXJ0eSwgdG91Y2hlZCwgb3Igc3VibWl0dGVkLiAqL1xyXG5jbGFzcyBJbnZhbGlkU3RhdGVNYXRjaGVyIGltcGxlbWVudHMgRXJyb3JTdGF0ZU1hdGNoZXIge1xyXG4gIHByaXZhdGUgaW52YWxpZCA9IGZhbHNlO1xyXG4gIGlzRXJyb3JTdGF0ZSgpOiBib29sZWFuIHtcclxuICAgIHJldHVybiB0aGlzLmludmFsaWQ7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgc2V0SW52YWxpZChpbnZhbGlkOiBib29sZWFuKTogdm9pZCB7XHJcbiAgICB0aGlzLmludmFsaWQgPSBpbnZhbGlkO1xyXG4gIH1cclxufVxyXG4iXX0=