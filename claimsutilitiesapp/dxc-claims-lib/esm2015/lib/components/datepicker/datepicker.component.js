/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/datepicker/datepicker.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { ConfigurationsetupService } from './../../services/startup/configurationsetup.service';
import { Component, Input, forwardRef, Output, EventEmitter } from '@angular/core';
import { NG_VALUE_ACCESSOR } from '@angular/forms';
import { BaseComponent } from '../basecomponent';
import { DatePipe } from '@angular/common';
import { MessageService } from './../../services/toaster/message.service';
import { Helper } from './../../helpers/date/helper';
import { LocalStorageService } from 'angular-2-local-storage';
import * as moment_ from 'moment';
/** @type {?} */
const moment = moment_;
export class DatepickerComponent extends BaseComponent {
    /**
     * @param {?} config
     * @param {?} messageService
     * @param {?} datePipe
     * @param {?} _localStorageService
     * @param {?} helper
     */
    constructor(config, messageService, datePipe, _localStorageService, helper) {
        super();
        this.config = config;
        this.messageService = messageService;
        this.datePipe = datePipe;
        this._localStorageService = _localStorageService;
        this.helper = helper;
        this.disabled = false;
        this.view = 'month';
        this.seletiondisabled = false;
        this.startDate = new Date();
        this.label = '';
        this.iconSrc = '';
        this.size = 'fillParent';
        this.name = '';
        this.disableRipple = false;
        this.defaultDateChange = new EventEmitter();
        this.dateOnBlur = new EventEmitter();
        this.userDate = '';
        this.onTouched = (/**
         * @return {?}
         */
        () => { });
        this.onChangeRegister = (/**
         * @param {?} val
         * @return {?}
         */
        (val) => {
        });
        this.formAtDateStrtoObj = (/**
         * @param {?} dateStr
         * @param {?} format
         * @return {?}
         */
        (dateStr, format) => {
            if (dateStr) {
                if (dateStr.toString().length == 10) {
                    return ((/** @type {?} */ (moment(dateStr, format.toUpperCase()))))._d;
                }
            }
        });
        /** @type {?} */
        const currentYear = new Date().getFullYear();
        this.min = new Date(1900, 0, 1);
        this.max = new Date(currentYear + 100, 11, 31);
    }
    /**
     * @return {?}
     */
    get Date() {
        return this.userDate;
    }
    /**
     * @param {?} val
     * @return {?}
     */
    set Date(val) {
        if (val && val != '') {
            this.value = this.helper.dateLostFocus(val, this.userFormat);
            if (this.value == '') {
                this.userDate = '';
                this.value = null;
            }
            /** @type {?} */
            let ustDate = '';
            if (this.value && this.value != null) {
                ustDate = this.helper.convertDateToUserFormat(this.formAtDateStrtoObj(this.value, this.userFormat));
                this.userDate = this.value;
            }
        }
        else {
            this.value = null;
            this.userDate = '';
        }
    }
    /**
     * @return {?}
     */
    get format() {
        return this._format;
    }
    /**
     * @param {?} val
     * @return {?}
     */
    set format(val) {
        this._format = val;
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.userFormat = (this._format && this._format != '') ? this._format : 'MM/dd/yyyy';
        this._format = this.userFormat;
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onKeyPress($event) {
        /** @type {?} */
        var keyCode = $event.keyCode || $event.charCode;
        /** @type {?} */
        var value = String.fromCharCode(keyCode);
        if (!$event.ctrlKey && !value.match(/^[0-9\/]+$/) && keyCode != 9 && keyCode != 37 &&
            keyCode != 39 && keyCode != 8 && keyCode != 46 && keyCode != 35 && keyCode != 36) {
            $event.preventDefault();
        }
    }
    /**
     * @param {?} event
     * @return {?}
     */
    onBlurHandler(event) {
        if (event != '' && event != null) {
            this.Date = event;
        }
        else {
            this.Date = '';
        }
        this.onChangeRegister(this.Date);
    }
    /**
     * @param {?} event
     * @return {?}
     */
    onChange(event) {
        if (event.dateValue instanceof Date) {
            this.Date = this.datePipe.transform(event.dateValue, this.userFormat);
        }
        else if (event.stringValue.length > 10) {
            this.Date = event.stringValue.substring(0, 10);
        }
        else if (event.stringValue.length == 0) {
            this.Date = '';
        }
        else {
            this.value = event.stringValue;
            this.onChangeRegister(this.Date);
            return false;
        }
        this.onChangeRegister(this.Date);
    }
    /**
     * @param {?} val
     * @return {?}
     */
    writeValue(val) {
        if (val && val != '') {
            this.Date = val; ///this.helper.convertDateToControlFormat(val, this.userFormat);
        }
        else {
            this.Date = null;
        }
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnChange(fn) {
        this.onChangeRegister = fn;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnTouched(fn) {
        this.onTouched = fn;
    }
    /**
     * @param {?} value
     * @return {?}
     */
    setDisabledState(value) {
        this.disabled = value;
    }
}
DatepickerComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-datepicker',
                template: "<dxc-date  [format]='_format' [iconSrc]=\"iconSrc\" [name]=\"name\"\r\n[disabled]=\"disabled\" [required]=\"required\" \u00A0[disableRipple]=\"disableRipple\"\r\n(keypress)=\"onKeyPress($event)\" [size]=\"size\" [value]='value'\r\n(onBlur)=\"onBlurHandler($event)\"\r\n(onInputChange)=\"onChange($event)\" [arialabelledby]=\"arialabelledby\">\r\n</dxc-date>\r\n",
                providers: [{
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef((/**
                         * @return {?}
                         */
                        () => DatepickerComponent)),
                        multi: true
                    }, DatePipe, Helper],
                styles: [""]
            }] }
];
/** @nocollapse */
DatepickerComponent.ctorParameters = () => [
    { type: ConfigurationsetupService },
    { type: MessageService },
    { type: DatePipe },
    { type: LocalStorageService },
    { type: Helper }
];
DatepickerComponent.propDecorators = {
    disabled: [{ type: Input }],
    view: [{ type: Input }],
    seletiondisabled: [{ type: Input }],
    startDate: [{ type: Input }],
    min: [{ type: Input }],
    max: [{ type: Input }],
    label: [{ type: Input }],
    iconSrc: [{ type: Input }],
    required: [{ type: Input }],
    size: [{ type: Input }],
    name: [{ type: Input }],
    disableRipple: [{ type: Input }],
    arialabelledby: [{ type: Input }],
    defaultDateChange: [{ type: Output }],
    dateOnBlur: [{ type: Output }],
    Date: [{ type: Input }],
    format: [{ type: Input }]
};
if (false) {
    /** @type {?} */
    DatepickerComponent.prototype.disabled;
    /** @type {?} */
    DatepickerComponent.prototype.view;
    /** @type {?} */
    DatepickerComponent.prototype.seletiondisabled;
    /** @type {?} */
    DatepickerComponent.prototype.startDate;
    /** @type {?} */
    DatepickerComponent.prototype.min;
    /** @type {?} */
    DatepickerComponent.prototype.max;
    /** @type {?} */
    DatepickerComponent.prototype.label;
    /** @type {?} */
    DatepickerComponent.prototype.iconSrc;
    /** @type {?} */
    DatepickerComponent.prototype.required;
    /** @type {?} */
    DatepickerComponent.prototype.size;
    /** @type {?} */
    DatepickerComponent.prototype.name;
    /** @type {?} */
    DatepickerComponent.prototype.disableRipple;
    /** @type {?} */
    DatepickerComponent.prototype.arialabelledby;
    /** @type {?} */
    DatepickerComponent.prototype.defaultDateChange;
    /** @type {?} */
    DatepickerComponent.prototype.dateOnBlur;
    /** @type {?} */
    DatepickerComponent.prototype.userDate;
    /** @type {?} */
    DatepickerComponent.prototype.value;
    /** @type {?} */
    DatepickerComponent.prototype._format;
    /** @type {?} */
    DatepickerComponent.prototype.userFormat;
    /** @type {?} */
    DatepickerComponent.prototype.systemOverrideDate;
    /** @type {?} */
    DatepickerComponent.prototype.userCulture;
    /** @type {?} */
    DatepickerComponent.prototype.userIgnoreSsnChecking;
    /** @type {?} */
    DatepickerComponent.prototype.onTouched;
    /** @type {?} */
    DatepickerComponent.prototype.onChangeRegister;
    /** @type {?} */
    DatepickerComponent.prototype.formAtDateStrtoObj;
    /**
     * @type {?}
     * @private
     */
    DatepickerComponent.prototype.config;
    /**
     * @type {?}
     * @private
     */
    DatepickerComponent.prototype.messageService;
    /**
     * @type {?}
     * @private
     */
    DatepickerComponent.prototype.datePipe;
    /**
     * @type {?}
     * @private
     */
    DatepickerComponent.prototype._localStorageService;
    /**
     * @type {?}
     * @private
     */
    DatepickerComponent.prototype.helper;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZGF0ZXBpY2tlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2RhdGVwaWNrZXIvZGF0ZXBpY2tlci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSxxREFBcUQsQ0FBQztBQUNoRyxPQUFPLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBRSxVQUFVLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUMzRixPQUFPLEVBQXdCLGlCQUFpQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDekUsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLGtCQUFrQixDQUFDO0FBQ2pELE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxpQkFBaUIsQ0FBQztBQUMzQyxPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0sMENBQTBDLENBQUM7QUFDMUUsT0FBTyxFQUFFLE1BQU0sRUFBRSxNQUFNLDZCQUE2QixDQUFDO0FBQ3JELE9BQU8sRUFBRSxtQkFBbUIsRUFBRSxNQUFNLHlCQUF5QixDQUFDO0FBQzlELE9BQU8sS0FBSyxPQUFPLE1BQU0sUUFBUSxDQUFDOztNQUM1QixNQUFNLEdBQUcsT0FBTztBQWN0QixNQUFNLE9BQU8sbUJBQW9CLFNBQVEsYUFBYTs7Ozs7Ozs7SUE4RHBELFlBQW9CLE1BQWlDLEVBQVUsY0FBOEIsRUFBVSxRQUFrQixFQUUvRyxvQkFBeUMsRUFBVSxNQUFjO1FBQ3pFLEtBQUssRUFBRSxDQUFDO1FBSFUsV0FBTSxHQUFOLE1BQU0sQ0FBMkI7UUFBVSxtQkFBYyxHQUFkLGNBQWMsQ0FBZ0I7UUFBVSxhQUFRLEdBQVIsUUFBUSxDQUFVO1FBRS9HLHlCQUFvQixHQUFwQixvQkFBb0IsQ0FBcUI7UUFBVSxXQUFNLEdBQU4sTUFBTSxDQUFRO1FBL0RsRSxhQUFRLEdBQUcsS0FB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RSxDQUFDO3dCQUNWLE9BQU8sRUFBRSxpQkFBaUI7d0JBQzFCLFdBQVcsRUFBRSxVQUFVOzs7d0JBQUMsR0FBRyxFQUFFLENBQUMsbUJBQW1CLEVBQUM7d0JBQ2xELEtBQUssRUFBRSxJQUFJO3FCQUNaLEVBQUUsUUFBUSxFQUFFLE1BQU0sQ0FBQzs7YUFDckI7Ozs7WUFyQlEseUJBQXlCO1lBS3pCLGNBQWM7WUFEZCxRQUFRO1lBR1IsbUJBQW1CO1lBRG5CLE1BQU07Ozt1QkFrQlosS0FBSzttQkFDTCxLQUFLOytCQUNMLEtBQUs7d0JBQ0wsS0FBSztrQkFDTCxLQUFLO2tCQUNMLEtBQUs7b0JBQ0wsS0FBSztzQkFDTCxLQUFLO3VCQUNMLEtBQUs7bUJBQ0wsS0FBSzttQkFDTCxLQUFLOzRCQUNMLEtBQUs7NkJBQ0wsS0FBSztnQ0FDTCxNQUFNO3lCQUNOLE1BQU07bUJBRU4sS0FBSztxQkF3QkwsS0FBSzs7OztJQXhDTix1Q0FBMEI7O0lBQzFCLG1DQUF3Qjs7SUFDeEIsK0NBQWtDOztJQUNsQyx3Q0FBZ0M7O0lBQ2hDLGtDQUFtQjs7SUFDbkIsa0NBQW1COztJQUNuQixvQ0FBb0I7O0lBQ3BCLHNDQUFzQjs7SUFDdEIsdUNBQTJCOztJQUMzQixtQ0FBNkI7O0lBQzdCLG1DQUFtQjs7SUFDbkIsNENBQStCOztJQUMvQiw2Q0FBZ0M7O0lBQ2hDLGdEQUF5RDs7SUFDekQseUNBQWtEOztJQWtDbEQsdUNBQXNCOztJQUN0QixvQ0FBYzs7SUFDZCxzQ0FBZ0I7O0lBQ2hCLHlDQUFtQjs7SUFDbkIsaURBQXlCOztJQUN6QiwwQ0FBb0I7O0lBQ3BCLG9EQUErQjs7SUFFL0Isd0NBQXlDOztJQUN6QywrQ0FFQzs7SUFnQkQsaURBTUM7Ozs7O0lBcEJXLHFDQUF5Qzs7Ozs7SUFBRSw2Q0FBc0M7Ozs7O0lBQUUsdUNBQTBCOzs7OztJQUV2SCxtREFBaUQ7Ozs7O0lBQUUscUNBQXNCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSB9IGZyb20gJy4vLi4vLi4vc2VydmljZXMvc3RhcnR1cC9jb25maWd1cmF0aW9uc2V0dXAuc2VydmljZSc7XHJcbmltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgZm9yd2FyZFJlZiwgT3V0cHV0LCBFdmVudEVtaXR0ZXIgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgQ29udHJvbFZhbHVlQWNjZXNzb3IsIE5HX1ZBTFVFX0FDQ0VTU09SIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBCYXNlQ29tcG9uZW50IH0gZnJvbSAnLi4vYmFzZWNvbXBvbmVudCc7XHJcbmltcG9ydCB7IERhdGVQaXBlIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uJztcclxuaW1wb3J0IHsgTWVzc2FnZVNlcnZpY2UgfSBmcm9tICcuLy4uLy4uL3NlcnZpY2VzL3RvYXN0ZXIvbWVzc2FnZS5zZXJ2aWNlJztcclxuaW1wb3J0IHsgSGVscGVyIH0gZnJvbSAnLi8uLi8uLi9oZWxwZXJzL2RhdGUvaGVscGVyJztcclxuaW1wb3J0IHsgTG9jYWxTdG9yYWdlU2VydmljZSB9IGZyb20gJ2FuZ3VsYXItMi1sb2NhbC1zdG9yYWdlJztcclxuaW1wb3J0ICogYXMgbW9tZW50XyBmcm9tICdtb21lbnQnO1xyXG5jb25zdCBtb21lbnQgPSBtb21lbnRfO1xyXG5cclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLWNsYWltcy1kYXRlcGlja2VyJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vZGF0ZXBpY2tlci5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vZGF0ZXBpY2tlci5jb21wb25lbnQuc2NzcyddLFxyXG4gIHByb3ZpZGVyczogW3tcclxuICAgIHByb3ZpZGU6IE5HX1ZBTFVFX0FDQ0VTU09SLFxyXG4gICAgdXNlRXhpc3Rpbmc6IGZvcndhcmRSZWYoKCkgPT4gRGF0ZXBpY2tlckNvbXBvbmVudCksXHJcbiAgICBtdWx0aTogdHJ1ZVxyXG4gIH0sIERhdGVQaXBlLCBIZWxwZXJdXHJcbn0pXHJcblxyXG5leHBvcnQgY2xhc3MgRGF0ZXBpY2tlckNvbXBvbmVudCBleHRlbmRzIEJhc2VDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQsIENvbnRyb2xWYWx1ZUFjY2Vzc29yIHtcclxuICBASW5wdXQoKSBkaXNhYmxlZCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIHZpZXcgPSAnbW9udGgnO1xyXG4gIEBJbnB1dCgpIHNlbGV0aW9uZGlzYWJsZWQgPSBmYWxzZTtcclxuICBASW5wdXQoKSBzdGFydERhdGUgPSBuZXcgRGF0ZSgpO1xyXG4gIEBJbnB1dCgpIG1pbjogRGF0ZTtcclxuICBASW5wdXQoKSBtYXg6IERhdGU7XHJcbiAgQElucHV0KCkgbGFiZWwgPSAnJztcclxuICBASW5wdXQoKSBpY29uU3JjID0gJyc7XHJcbiAgQElucHV0KCkgcmVxdWlyZWQ6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgc2l6ZSA9ICdmaWxsUGFyZW50JztcclxuICBASW5wdXQoKSBuYW1lID0gJyc7XHJcbiAgQElucHV0KCkgZGlzYWJsZVJpcHBsZSA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIGFyaWFsYWJlbGxlZGJ5OiBzdHJpbmc7XHJcbiAgQE91dHB1dCgpIGRlZmF1bHREYXRlQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxzdHJpbmc+KCk7XHJcbiAgQE91dHB1dCgpIGRhdGVPbkJsdXIgPSBuZXcgRXZlbnRFbWl0dGVyPHN0cmluZz4oKTtcclxuXHJcbiAgQElucHV0KClcclxuICBnZXQgRGF0ZSgpIHtcclxuICAgIHJldHVybiB0aGlzLnVzZXJEYXRlO1xyXG4gIH1cclxuICBzZXQgRGF0ZSh2YWw6IHN0cmluZykge1xyXG4gICAgaWYgKHZhbCAmJiB2YWwgIT0gJycpIHtcclxuICAgICAgdGhpcy52YWx1ZSA9IHRoaXMuaGVscGVyLmRhdGVMb3N0Rm9jdXModmFsLCB0aGlzLnVzZXJGb3JtYXQpO1xyXG4gICAgICBpZiAodGhpcy52YWx1ZSA9PSAnJykge1xyXG4gICAgICAgIHRoaXMudXNlckRhdGUgPSAnJztcclxuICAgICAgICB0aGlzLnZhbHVlID0gbnVsbDtcclxuICAgICAgfVxyXG5cclxuICAgICAgbGV0IHVzdERhdGUgPSAnJztcclxuICAgICAgaWYgKHRoaXMudmFsdWUgJiYgdGhpcy52YWx1ZSAhPSBudWxsKSB7XHJcbiAgICAgICAgdXN0RGF0ZSA9IHRoaXMuaGVscGVyLmNvbnZlcnREYXRlVG9Vc2VyRm9ybWF0KHRoaXMuZm9ybUF0RGF0ZVN0cnRvT2JqKHRoaXMudmFsdWUsIHRoaXMudXNlckZvcm1hdCkpO1xyXG4gICAgICAgIHRoaXMudXNlckRhdGUgPSB0aGlzLnZhbHVlO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgICBlbHNlIHtcclxuICAgICAgdGhpcy52YWx1ZSA9IG51bGw7XHJcbiAgICAgIHRoaXMudXNlckRhdGUgPSAnJztcclxuICAgIH1cclxuICB9XHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IGZvcm1hdCgpIHtcclxuICAgIHJldHVybiB0aGlzLl9mb3JtYXQ7XHJcbiAgfVxyXG4gIHNldCBmb3JtYXQodmFsKSB7XHJcbiAgICB0aGlzLl9mb3JtYXQgPSB2YWw7XHJcbiAgfVxyXG5cclxuICB1c2VyRGF0ZTogc3RyaW5nID0gJyc7XHJcbiAgdmFsdWU6IHN0cmluZztcclxuICBfZm9ybWF0OiBzdHJpbmc7XHJcbiAgdXNlckZvcm1hdDogc3RyaW5nO1xyXG4gIHN5c3RlbU92ZXJyaWRlRGF0ZTogRGF0ZTtcclxuICB1c2VyQ3VsdHVyZTogc3RyaW5nO1xyXG4gIHVzZXJJZ25vcmVTc25DaGVja2luZzogYm9vbGVhbjtcclxuXHJcbiAgcHVibGljIG9uVG91Y2hlZDogKCkgPT4gdm9pZCA9ICgpID0+IHsgfTtcclxuICBvbkNoYW5nZVJlZ2lzdGVyID0gKHZhbCkgPT4ge1xyXG5cclxuICB9XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgY29uZmlnOiBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlLCBwcml2YXRlIG1lc3NhZ2VTZXJ2aWNlOiBNZXNzYWdlU2VydmljZSwgcHJpdmF0ZSBkYXRlUGlwZTogRGF0ZVBpcGUsXHJcblxyXG4gICAgcHJpdmF0ZSBfbG9jYWxTdG9yYWdlU2VydmljZTogTG9jYWxTdG9yYWdlU2VydmljZSwgcHJpdmF0ZSBoZWxwZXI6IEhlbHBlcikge1xyXG4gICAgc3VwZXIoKTtcclxuICAgIGNvbnN0IGN1cnJlbnRZZWFyID0gbmV3IERhdGUoKS5nZXRGdWxsWWVhcigpO1xyXG4gICAgdGhpcy5taW4gPSBuZXcgRGF0ZSgxOTAwLCAwLCAxKTtcclxuICAgIHRoaXMubWF4ID0gbmV3IERhdGUoY3VycmVudFllYXIgKyAxMDAsIDExLCAzMSlcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy51c2VyRm9ybWF0ID0gKHRoaXMuX2Zvcm1hdCAmJiB0aGlzLl9mb3JtYXQgIT0gJycpID8gdGhpcy5fZm9ybWF0IDogJ01NL2RkL3l5eXknO1xyXG4gICAgdGhpcy5fZm9ybWF0ID0gdGhpcy51c2VyRm9ybWF0O1xyXG4gIH1cclxuXHJcbiAgZm9ybUF0RGF0ZVN0cnRvT2JqID0gKGRhdGVTdHI6IHN0cmluZywgZm9ybWF0OiBzdHJpbmcpID0+IHtcclxuICAgIGlmIChkYXRlU3RyKSB7XHJcbiAgICAgIGlmIChkYXRlU3RyLnRvU3RyaW5nKCkubGVuZ3RoID09IDEwKSB7XHJcbiAgICAgICAgcmV0dXJuIChtb21lbnQoZGF0ZVN0ciwgZm9ybWF0LnRvVXBwZXJDYXNlKCkpIGFzIGFueSkuX2Q7XHJcbiAgICAgIH1cclxuICAgIH1cclxuICB9XHJcbiAgb25LZXlQcmVzcygkZXZlbnQpIHtcclxuICAgIHZhciBrZXlDb2RlID0gJGV2ZW50LmtleUNvZGUgfHwgJGV2ZW50LmNoYXJDb2RlO1xyXG4gICAgdmFyIHZhbHVlID0gU3RyaW5nLmZyb21DaGFyQ29kZShrZXlDb2RlKTtcclxuICAgIGlmICghJGV2ZW50LmN0cmxLZXkgJiYgIXZhbHVlLm1hdGNoKC9eWzAtOVxcL10rJC8pICYmIGtleUNvZGUgIT0gOSAmJiBrZXlDb2RlICE9IDM3ICYmXHJcbiAgICAgIGtleUNvZGUgIT0gMzkgJiYga2V5Q29kZSAhPSA4ICYmIGtleUNvZGUgIT0gNDYgJiYga2V5Q29kZSAhPSAzNSAmJiBrZXlDb2RlICE9IDM2KSB7XHJcbiAgICAgICRldmVudC5wcmV2ZW50RGVmYXVsdCgpO1xyXG4gICAgfVxyXG4gIH1cclxuICBvbkJsdXJIYW5kbGVyKGV2ZW50KSB7XHJcbiAgICBpZiAoZXZlbnQgIT0gJycgJiYgZXZlbnQgIT0gbnVsbCkge1xyXG4gICAgICB0aGlzLkRhdGUgPSBldmVudDtcclxuICAgIH1cclxuICAgIGVsc2Uge1xyXG4gICAgICB0aGlzLkRhdGUgPSAnJztcclxuICAgIH1cclxuICAgIHRoaXMub25DaGFuZ2VSZWdpc3Rlcih0aGlzLkRhdGUpO1xyXG4gIH1cclxuICBvbkNoYW5nZShldmVudDogYW55KSB7XHJcbiAgICBpZiAoZXZlbnQuZGF0ZVZhbHVlIGluc3RhbmNlb2YgRGF0ZSkge1xyXG4gICAgICB0aGlzLkRhdGUgPSB0aGlzLmRhdGVQaXBlLnRyYW5zZm9ybShldmVudC5kYXRlVmFsdWUsIHRoaXMudXNlckZvcm1hdCk7XHJcbiAgICB9XHJcblxyXG4gICAgZWxzZSBpZiAoZXZlbnQuc3RyaW5nVmFsdWUubGVuZ3RoID4gMTApIHtcclxuICAgICAgdGhpcy5EYXRlID0gZXZlbnQuc3RyaW5nVmFsdWUuc3Vic3RyaW5nKDAsIDEwKTtcclxuICAgIH1cclxuICAgIGVsc2UgaWYgKGV2ZW50LnN0cmluZ1ZhbHVlLmxlbmd0aCA9PSAwKSB7XHJcbiAgICAgIHRoaXMuRGF0ZSA9ICcnO1xyXG4gICAgfVxyXG4gICAgZWxzZSB7XHJcbiAgICAgIHRoaXMudmFsdWUgPSBldmVudC5zdHJpbmdWYWx1ZTtcclxuICAgICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHRoaXMuRGF0ZSk7XHJcbiAgICAgIHJldHVybiBmYWxzZTtcclxuICAgIH1cclxuICAgIHRoaXMub25DaGFuZ2VSZWdpc3Rlcih0aGlzLkRhdGUpO1xyXG4gIH1cclxuXHJcbiAgd3JpdGVWYWx1ZSh2YWw6IGFueSk6IHZvaWQge1xyXG4gICAgaWYgKHZhbCAmJiB2YWwgIT0gJycpIHtcclxuICAgICAgdGhpcy5EYXRlID0gdmFsOyAvLy90aGlzLmhlbHBlci5jb252ZXJ0RGF0ZVRvQ29udHJvbEZvcm1hdCh2YWwsIHRoaXMudXNlckZvcm1hdCk7XHJcbiAgICB9XHJcbiAgICBlbHNlIHtcclxuICAgICAgdGhpcy5EYXRlID0gbnVsbDtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25DaGFuZ2UoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyID0gZm47XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uVG91Y2hlZChmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uVG91Y2hlZCA9IGZuO1xyXG4gIH1cclxuXHJcbiAgc2V0RGlzYWJsZWRTdGF0ZSh2YWx1ZSk6IHZvaWQge1xyXG4gICAgdGhpcy5kaXNhYmxlZCA9IHZhbHVlO1xyXG4gIH1cclxufVxyXG4iXX0=