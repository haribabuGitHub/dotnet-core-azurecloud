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
            if (dateStr != undefined && dateStr != "undefined" && dateStr != "") {
                if (dateStr.toString().length == 10) {
                    return ((/** @type {?} */ (moment(dateStr, format.toUpperCase()))))._d;
                }
                else {
                    return new Date(dateStr);
                }
            }
            else
                return '';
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
            this.value = this.helper.dateLostFocus(val, this.userFormat); // "MM/DD/YYYY"
            if (this.value == '') {
                this.userDate = '';
                this.value = null;
            }
            /** @type {?} */
            let ustDate = '';
            if (this.value && this.value != null) {
                if (this.userFormat == 'dd/MM/yyyy' || this.userFormat == "dd-MM-yyyy" || this.userFormat == 'dd.MM.yyyy') {
                    ustDate = this.helper.convertDateToUserFormatString(this.value);
                }
                else {
                    ustDate = this.helper.convertDateToUserFormat(this.formAtDateStrtoObj(this.value, this.userFormat));
                }
            }
            this.userDate = ustDate; // "plain"
            //this.defaultDateChange.emit(ustDate);
            //this.dateOnBlur.emit(ustDate);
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
        //this.config.configservice.Settings.userlocal['dateFormat'];
        this._format = this.userFormat;
        //this.userIgnoreSsnChecking = this.config.configservice.Settings.userlocal['ignoreSSNChecking'];
        //this.userCulture = this.config.configservice.Settings.userlocal['culture'];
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
            this.Date = this.helper.convertDateToControlFormat(val, this.userFormat);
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
                template: "<dxc-date  [format]='_format' [iconSrc]=\"iconSrc\" [name]=\"name\"\r\n[disabled]=\"disabled\" [required]=\"required\" \u00A0[disableRipple]=\"disableRipple\"\r\n(keypress)=\"onKeyPress($event)\" [size]=\"size\" [value]='value'\r\n(onBlur)=\"onBlurHandler($event)\"\r\n(onInputChange)=\"onChange($event)\">\r\n</dxc-date>",
                providers: [{
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef((/**
                         * @return {?}
                         */
                        () => DatepickerComponent)),
                        multi: true
                    }],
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZGF0ZXBpY2tlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2RhdGVwaWNrZXIvZGF0ZXBpY2tlci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSxxREFBcUQsQ0FBQztBQUNoRyxPQUFPLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBRSxVQUFVLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUMzRixPQUFPLEVBQXdCLGlCQUFpQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDekUsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLGtCQUFrQixDQUFDO0FBQ2pELE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxpQkFBaUIsQ0FBQztBQUMzQyxPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0sMENBQTBDLENBQUM7QUFDMUUsT0FBTyxFQUFFLE1BQU0sRUFBRSxNQUFNLDZCQUE2QixDQUFDO0FBQ3JELE9BQU8sRUFBRSxtQkFBbUIsRUFBRSxNQUFNLHlCQUF5QixDQUFDO0FBQzlELE9BQU8sS0FBSyxPQUFPLE1BQU0sUUFBUSxDQUFDOztNQUM1QixNQUFNLEdBQUcsT0FBTztBQWN0QixNQUFNLE9BQU8sbUJBQW9CLFNBQVEsYUFBYTs7Ozs7Ozs7SUFxRXBELFlBQW9CLE1BQWlDLEVBQVUsY0FBOEIsRUFBVSxRQUFrQixFQUUvRyxvQkFBeUMsRUFBVSxNQUFjO1FBQ3pFLEtBQUssRUFBRSxDQUFDO1FBSFUsV0FBTSxHQUFOLE1BQU0sQ0FBMkI7UUFBVSxtQkFBYyxHQUFkLGNBQWMsQ0FBZ0I7UUFBVSxhQUFRLEdBQVIsUUFBUSxDQUFVO1FBRS9HLHlCQUFvQixHQUFwQixvQkFBb0IsQ0FBcUI7UUFBVSxXQUFNLEdBQU4sTUFBTSxDQUFRO1FBdEVsRSxhQUFRLEdBQUcsS0FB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bUI7O0lBQ25CLG9DQUFvQjs7SUFDcEIsc0NBQXNCOztJQUN0Qix1Q0FBMkI7O0lBQzNCLG1DQUE2Qjs7SUFDN0IsbUNBQW1COztJQUNuQiw0Q0FBK0I7O0lBQy9CLDZDQUFnQzs7SUFDaEMsZ0RBQXlEOztJQUN6RCx5Q0FBa0Q7O0lBeUNsRCx1Q0FBc0I7O0lBQ3RCLG9DQUFjOztJQUNkLHNDQUFnQjs7SUFDaEIseUNBQW1COztJQUNuQixpREFBeUI7O0lBQ3pCLDBDQUFvQjs7SUFDcEIsb0RBQStCOztJQUUvQix3Q0FBeUM7O0lBQ3pDLCtDQUVDOztJQW1CRCxpREFXQzs7Ozs7SUE1QlcscUNBQXlDOzs7OztJQUFFLDZDQUFzQzs7Ozs7SUFBRSx1Q0FBMEI7Ozs7O0lBRXZILG1EQUFpRDs7Ozs7SUFBRSxxQ0FBc0IiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi9zZXJ2aWNlcy9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgQ29tcG9uZW50LCBPbkluaXQsIElucHV0LCBmb3J3YXJkUmVmLCBPdXRwdXQsIEV2ZW50RW1pdHRlciB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBDb250cm9sVmFsdWVBY2Nlc3NvciwgTkdfVkFMVUVfQUNDRVNTT1IgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcbmltcG9ydCB7IEJhc2VDb21wb25lbnQgfSBmcm9tICcuLi9iYXNlY29tcG9uZW50JztcclxuaW1wb3J0IHsgRGF0ZVBpcGUgfSBmcm9tICdAYW5ndWxhci9jb21tb24nO1xyXG5pbXBvcnQgeyBNZXNzYWdlU2VydmljZSB9IGZyb20gJy4vLi4vLi4vc2VydmljZXMvdG9hc3Rlci9tZXNzYWdlLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBIZWxwZXIgfSBmcm9tICcuLy4uLy4uL2hlbHBlcnMvZGF0ZS9oZWxwZXInO1xyXG5pbXBvcnQgeyBMb2NhbFN0b3JhZ2VTZXJ2aWNlIH0gZnJvbSAnYW5ndWxhci0yLWxvY2FsLXN0b3JhZ2UnO1xyXG5pbXBvcnQgKiBhcyBtb21lbnRfIGZyb20gJ21vbWVudCc7XHJcbmNvbnN0IG1vbWVudCA9IG1vbWVudF87XHJcblxyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtY2xhaW1zLWRhdGVwaWNrZXInLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9kYXRlcGlja2VyLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9kYXRlcGlja2VyLmNvbXBvbmVudC5zY3NzJ10sXHJcbiAgcHJvdmlkZXJzOiBbe1xyXG4gICAgcHJvdmlkZTogTkdfVkFMVUVfQUNDRVNTT1IsXHJcbiAgICB1c2VFeGlzdGluZzogZm9yd2FyZFJlZigoKSA9PiBEYXRlcGlja2VyQ29tcG9uZW50KSxcclxuICAgIG11bHRpOiB0cnVlXHJcbiAgfV1cclxufSlcclxuXHJcbmV4cG9ydCBjbGFzcyBEYXRlcGlja2VyQ29tcG9uZW50IGV4dGVuZHMgQmFzZUNvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCwgQ29udHJvbFZhbHVlQWNjZXNzb3Ige1xyXG4gIEBJbnB1dCgpIGRpc2FibGVkID0gZmFsc2U7XHJcbiAgQElucHV0KCkgdmlldyA9ICdtb250aCc7XHJcbiAgQElucHV0KCkgc2VsZXRpb25kaXNhYmxlZCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIHN0YXJ0RGF0ZSA9IG5ldyBEYXRlKCk7XHJcbiAgQElucHV0KCkgbWluOiBEYXRlO1xyXG4gIEBJbnB1dCgpIG1heDogRGF0ZTtcclxuICBASW5wdXQoKSBsYWJlbCA9ICcnO1xyXG4gIEBJbnB1dCgpIGljb25TcmMgPSAnJztcclxuICBASW5wdXQoKSByZXF1aXJlZDogYm9vbGVhbjtcclxuICBASW5wdXQoKSBzaXplID0gJ2ZpbGxQYXJlbnQnO1xyXG4gIEBJbnB1dCgpIG5hbWUgPSAnJztcclxuICBASW5wdXQoKSBkaXNhYmxlUmlwcGxlID0gZmFsc2U7XHJcbiAgQElucHV0KCkgYXJpYWxhYmVsbGVkYnk6IHN0cmluZztcclxuICBAT3V0cHV0KCkgZGVmYXVsdERhdGVDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPHN0cmluZz4oKTtcclxuICBAT3V0cHV0KCkgZGF0ZU9uQmx1ciA9IG5ldyBFdmVudEVtaXR0ZXI8c3RyaW5nPigpO1xyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCBEYXRlKCkge1xyXG4gICAgcmV0dXJuIHRoaXMudXNlckRhdGU7XHJcbiAgfVxyXG4gIHNldCBEYXRlKHZhbDogc3RyaW5nKSB7XHJcbiAgICBpZiAodmFsICYmIHZhbCAhPSAnJykge1xyXG4gICAgICB0aGlzLnZhbHVlID0gdGhpcy5oZWxwZXIuZGF0ZUxvc3RGb2N1cyh2YWwsIHRoaXMudXNlckZvcm1hdCk7IC8vIFwiTU0vREQvWVlZWVwiXHJcbiAgICAgIGlmICh0aGlzLnZhbHVlID09ICcnKSB7XHJcbiAgICAgICAgdGhpcy51c2VyRGF0ZSA9ICcnO1xyXG4gICAgICAgIHRoaXMudmFsdWUgPSBudWxsO1xyXG4gICAgICB9XHJcblxyXG4gICAgICBsZXQgdXN0RGF0ZSA9ICcnO1xyXG4gICAgICBpZiAodGhpcy52YWx1ZSAmJiB0aGlzLnZhbHVlICE9IG51bGwpIHtcclxuICAgICAgICBpZiAodGhpcy51c2VyRm9ybWF0ID09ICdkZC9NTS95eXl5JyB8fCB0aGlzLnVzZXJGb3JtYXQgPT0gXCJkZC1NTS15eXl5XCIgfHwgdGhpcy51c2VyRm9ybWF0ID09ICdkZC5NTS55eXl5Jykge1xyXG4gICAgICAgICAgdXN0RGF0ZSA9IHRoaXMuaGVscGVyLmNvbnZlcnREYXRlVG9Vc2VyRm9ybWF0U3RyaW5nKHRoaXMudmFsdWUpO1xyXG4gICAgICAgIH1cclxuICAgICAgICBlbHNlIHtcclxuICAgICAgICAgIHVzdERhdGUgPSB0aGlzLmhlbHBlci5jb252ZXJ0RGF0ZVRvVXNlckZvcm1hdCh0aGlzLmZvcm1BdERhdGVTdHJ0b09iaih0aGlzLnZhbHVlLCB0aGlzLnVzZXJGb3JtYXQpKTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgdGhpcy51c2VyRGF0ZSA9IHVzdERhdGU7IC8vIFwicGxhaW5cIlxyXG4gICAgICAvL3RoaXMuZGVmYXVsdERhdGVDaGFuZ2UuZW1pdCh1c3REYXRlKTtcclxuICAgICAgLy90aGlzLmRhdGVPbkJsdXIuZW1pdCh1c3REYXRlKTtcclxuICAgIH1cclxuICAgIGVsc2Uge1xyXG4gICAgICB0aGlzLnZhbHVlID0gbnVsbDtcclxuICAgICAgdGhpcy51c2VyRGF0ZSA9ICcnO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgQElucHV0KClcclxuICBnZXQgZm9ybWF0KCkge1xyXG4gICAgcmV0dXJuIHRoaXMuX2Zvcm1hdDtcclxuICB9XHJcbiAgc2V0IGZvcm1hdCh2YWwpIHtcclxuICAgIHRoaXMuX2Zvcm1hdCA9IHZhbDtcclxuICB9XHJcblxyXG4gIHVzZXJEYXRlOiBzdHJpbmcgPSAnJztcclxuICB2YWx1ZTogc3RyaW5nO1xyXG4gIF9mb3JtYXQ6IHN0cmluZztcclxuICB1c2VyRm9ybWF0OiBzdHJpbmc7XHJcbiAgc3lzdGVtT3ZlcnJpZGVEYXRlOiBEYXRlO1xyXG4gIHVzZXJDdWx0dXJlOiBzdHJpbmc7XHJcbiAgdXNlcklnbm9yZVNzbkNoZWNraW5nOiBib29sZWFuO1xyXG5cclxuICBwdWJsaWMgb25Ub3VjaGVkOiAoKSA9PiB2b2lkID0gKCkgPT4geyB9O1xyXG4gIG9uQ2hhbmdlUmVnaXN0ZXIgPSAodmFsKSA9PiB7XHJcblxyXG4gIH1cclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBjb25maWc6IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UsIHByaXZhdGUgbWVzc2FnZVNlcnZpY2U6IE1lc3NhZ2VTZXJ2aWNlLCBwcml2YXRlIGRhdGVQaXBlOiBEYXRlUGlwZSxcclxuXHJcbiAgICBwcml2YXRlIF9sb2NhbFN0b3JhZ2VTZXJ2aWNlOiBMb2NhbFN0b3JhZ2VTZXJ2aWNlLCBwcml2YXRlIGhlbHBlcjogSGVscGVyKSB7XHJcbiAgICBzdXBlcigpO1xyXG4gICAgY29uc3QgY3VycmVudFllYXIgPSBuZXcgRGF0ZSgpLmdldEZ1bGxZZWFyKCk7XHJcbiAgICB0aGlzLm1pbiA9IG5ldyBEYXRlKDE5MDAsIDAsIDEpO1xyXG4gICAgdGhpcy5tYXggPSBuZXcgRGF0ZShjdXJyZW50WWVhciArIDEwMCwgMTEsIDMxKVxyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLnVzZXJGb3JtYXQgPSAodGhpcy5fZm9ybWF0ICYmIHRoaXMuX2Zvcm1hdCAhPSAnJykgPyB0aGlzLl9mb3JtYXQgOiAnTU0vZGQveXl5eSc7XHJcbiAgICAvL3RoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UuU2V0dGluZ3MudXNlcmxvY2FsWydkYXRlRm9ybWF0J107XHJcbiAgICB0aGlzLl9mb3JtYXQgPSB0aGlzLnVzZXJGb3JtYXQ7XHJcbiAgICAvL3RoaXMudXNlcklnbm9yZVNzbkNoZWNraW5nID0gdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5TZXR0aW5ncy51c2VybG9jYWxbJ2lnbm9yZVNTTkNoZWNraW5nJ107XHJcbiAgICAvL3RoaXMudXNlckN1bHR1cmUgPSB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlNldHRpbmdzLnVzZXJsb2NhbFsnY3VsdHVyZSddO1xyXG5cclxuICB9XHJcbiAgZm9ybUF0RGF0ZVN0cnRvT2JqID0gKGRhdGVTdHIsIGZvcm1hdCkgPT4ge1xyXG4gICAgaWYgKGRhdGVTdHIgIT0gdW5kZWZpbmVkICYmIGRhdGVTdHIgIT0gXCJ1bmRlZmluZWRcIiAmJiBkYXRlU3RyICE9IFwiXCIpIHtcclxuICAgICAgaWYgKGRhdGVTdHIudG9TdHJpbmcoKS5sZW5ndGggPT0gMTApIHtcclxuICAgICAgICByZXR1cm4gKG1vbWVudChkYXRlU3RyLCBmb3JtYXQudG9VcHBlckNhc2UoKSkgYXMgYW55KS5fZDtcclxuICAgICAgfVxyXG4gICAgICBlbHNlIHtcclxuICAgICAgICByZXR1cm4gbmV3IERhdGUoZGF0ZVN0cik7XHJcbiAgICAgIH1cclxuICAgIH1cclxuICAgIGVsc2VcclxuICAgICAgcmV0dXJuICcnO1xyXG4gIH1cclxuICBvbktleVByZXNzKCRldmVudCkge1xyXG4gICAgdmFyIGtleUNvZGUgPSAkZXZlbnQua2V5Q29kZSB8fCAkZXZlbnQuY2hhckNvZGU7XHJcbiAgICB2YXIgdmFsdWUgPSBTdHJpbmcuZnJvbUNoYXJDb2RlKGtleUNvZGUpO1xyXG4gICAgaWYgKCEkZXZlbnQuY3RybEtleSAmJiAhdmFsdWUubWF0Y2goL15bMC05XFwvXSskLykgJiYga2V5Q29kZSAhPSA5ICYmIGtleUNvZGUgIT0gMzcgJiZcclxuICAgICAga2V5Q29kZSAhPSAzOSAmJiBrZXlDb2RlICE9IDggJiYga2V5Q29kZSAhPSA0NiAmJiBrZXlDb2RlICE9IDM1ICYmIGtleUNvZGUgIT0gMzYpIHtcclxuICAgICAgJGV2ZW50LnByZXZlbnREZWZhdWx0KCk7XHJcbiAgICB9XHJcbiAgfVxyXG4gIG9uQmx1ckhhbmRsZXIoZXZlbnQpIHtcclxuICAgIGlmIChldmVudCAhPSAnJyAmJiBldmVudCAhPSBudWxsKSB7XHJcbiAgICAgIHRoaXMuRGF0ZSA9IGV2ZW50O1xyXG4gICAgfVxyXG4gICAgZWxzZSB7XHJcbiAgICAgIHRoaXMuRGF0ZSA9ICcnO1xyXG4gICAgfVxyXG4gICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHRoaXMuRGF0ZSk7XHJcbiAgfVxyXG4gIG9uQ2hhbmdlKGV2ZW50OiBhbnkpIHtcclxuICAgIGlmIChldmVudC5kYXRlVmFsdWUgaW5zdGFuY2VvZiBEYXRlKSB7XHJcbiAgICAgIHRoaXMuRGF0ZSA9IHRoaXMuZGF0ZVBpcGUudHJhbnNmb3JtKGV2ZW50LmRhdGVWYWx1ZSwgdGhpcy51c2VyRm9ybWF0KTtcclxuICAgIH1cclxuXHJcbiAgICBlbHNlIGlmIChldmVudC5zdHJpbmdWYWx1ZS5sZW5ndGggPiAxMCkge1xyXG4gICAgICB0aGlzLkRhdGUgPSBldmVudC5zdHJpbmdWYWx1ZS5zdWJzdHJpbmcoMCwgMTApO1xyXG4gICAgfVxyXG4gICAgZWxzZSBpZiAoZXZlbnQuc3RyaW5nVmFsdWUubGVuZ3RoID09IDApIHtcclxuICAgICAgdGhpcy5EYXRlID0gJyc7XHJcbiAgICB9XHJcbiAgICBlbHNlIHtcclxuICAgICAgdGhpcy52YWx1ZSA9IGV2ZW50LnN0cmluZ1ZhbHVlO1xyXG4gICAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIodGhpcy5EYXRlKTtcclxuICAgICAgcmV0dXJuIGZhbHNlO1xyXG4gICAgfVxyXG4gICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHRoaXMuRGF0ZSk7XHJcbiAgfVxyXG5cclxuICB3cml0ZVZhbHVlKHZhbDogYW55KTogdm9pZCB7XHJcbiAgICBpZiAodmFsICYmIHZhbCAhPSAnJykge1xyXG4gICAgICB0aGlzLkRhdGUgPSB0aGlzLmhlbHBlci5jb252ZXJ0RGF0ZVRvQ29udHJvbEZvcm1hdCh2YWwsIHRoaXMudXNlckZvcm1hdCk7XHJcbiAgICB9XHJcbiAgICBlbHNlIHtcclxuICAgICAgdGhpcy5EYXRlID0gbnVsbDtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25DaGFuZ2UoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyID0gZm47XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uVG91Y2hlZChmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uVG91Y2hlZCA9IGZuO1xyXG4gIH1cclxuXHJcbiAgc2V0RGlzYWJsZWRTdGF0ZSh2YWx1ZSk6IHZvaWQge1xyXG4gICAgdGhpcy5kaXNhYmxlZCA9IHZhbHVlO1xyXG4gIH1cclxufVxyXG4iXX0=