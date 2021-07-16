/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/datepicker/datepicker.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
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
var moment = moment_;
var DatepickerComponent = /** @class */ (function (_super) {
    tslib_1.__extends(DatepickerComponent, _super);
    function DatepickerComponent(config, messageService, datePipe, _localStorageService, helper) {
        var _this = _super.call(this) || this;
        _this.config = config;
        _this.messageService = messageService;
        _this.datePipe = datePipe;
        _this._localStorageService = _localStorageService;
        _this.helper = helper;
        _this.disabled = false;
        _this.view = 'month';
        _this.seletiondisabled = false;
        _this.startDate = new Date();
        _this.label = '';
        _this.iconSrc = '';
        _this.size = 'fillParent';
        _this.name = '';
        _this.disableRipple = false;
        _this.defaultDateChange = new EventEmitter();
        _this.dateOnBlur = new EventEmitter();
        _this.userDate = '';
        _this.onTouched = (/**
         * @return {?}
         */
        function () { });
        _this.onChangeRegister = (/**
         * @param {?} val
         * @return {?}
         */
        function (val) {
        });
        _this.formAtDateStrtoObj = (/**
         * @param {?} dateStr
         * @param {?} format
         * @return {?}
         */
        function (dateStr, format) {
            if (dateStr) {
                if (dateStr.toString().length == 10) {
                    return ((/** @type {?} */ (moment(dateStr, format.toUpperCase()))))._d;
                }
            }
        });
        /** @type {?} */
        var currentYear = new Date().getFullYear();
        _this.min = new Date(1900, 0, 1);
        _this.max = new Date(currentYear + 100, 11, 31);
        return _this;
    }
    Object.defineProperty(DatepickerComponent.prototype, "Date", {
        get: /**
         * @return {?}
         */
        function () {
            return this.userDate;
        },
        set: /**
         * @param {?} val
         * @return {?}
         */
        function (val) {
            if (val && val != '') {
                this.value = this.helper.dateLostFocus(val, this.userFormat);
                if (this.value == '') {
                    this.userDate = '';
                    this.value = null;
                }
                /** @type {?} */
                var ustDate = '';
                if (this.value && this.value != null) {
                    ustDate = this.helper.convertDateToUserFormat(this.formAtDateStrtoObj(this.value, this.userFormat));
                    this.userDate = this.value;
                }
            }
            else {
                this.value = null;
                this.userDate = '';
            }
        },
        enumerable: true,
        configurable: true
    });
    Object.defineProperty(DatepickerComponent.prototype, "format", {
        get: /**
         * @return {?}
         */
        function () {
            return this._format;
        },
        set: /**
         * @param {?} val
         * @return {?}
         */
        function (val) {
            this._format = val;
        },
        enumerable: true,
        configurable: true
    });
    /**
     * @return {?}
     */
    DatepickerComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.userFormat = (this._format && this._format != '') ? this._format : 'MM/dd/yyyy';
        this._format = this.userFormat;
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    DatepickerComponent.prototype.onKeyPress = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        /** @type {?} */
        var keyCode = $event.keyCode || $event.charCode;
        /** @type {?} */
        var value = String.fromCharCode(keyCode);
        if (!$event.ctrlKey && !value.match(/^[0-9\/]+$/) && keyCode != 9 && keyCode != 37 &&
            keyCode != 39 && keyCode != 8 && keyCode != 46 && keyCode != 35 && keyCode != 36) {
            $event.preventDefault();
        }
    };
    /**
     * @param {?} event
     * @return {?}
     */
    DatepickerComponent.prototype.onBlurHandler = /**
     * @param {?} event
     * @return {?}
     */
    function (event) {
        if (event != '' && event != null) {
            this.Date = event;
        }
        else {
            this.Date = '';
        }
        this.onChangeRegister(this.Date);
    };
    /**
     * @param {?} event
     * @return {?}
     */
    DatepickerComponent.prototype.onChange = /**
     * @param {?} event
     * @return {?}
     */
    function (event) {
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
    };
    /**
     * @param {?} val
     * @return {?}
     */
    DatepickerComponent.prototype.writeValue = /**
     * @param {?} val
     * @return {?}
     */
    function (val) {
        if (val && val != '') {
            this.Date = val; ///this.helper.convertDateToControlFormat(val, this.userFormat);
        }
        else {
            this.Date = null;
        }
    };
    /**
     * @param {?} fn
     * @return {?}
     */
    DatepickerComponent.prototype.registerOnChange = /**
     * @param {?} fn
     * @return {?}
     */
    function (fn) {
        this.onChangeRegister = fn;
    };
    /**
     * @param {?} fn
     * @return {?}
     */
    DatepickerComponent.prototype.registerOnTouched = /**
     * @param {?} fn
     * @return {?}
     */
    function (fn) {
        this.onTouched = fn;
    };
    /**
     * @param {?} value
     * @return {?}
     */
    DatepickerComponent.prototype.setDisabledState = /**
     * @param {?} value
     * @return {?}
     */
    function (value) {
        this.disabled = value;
    };
    DatepickerComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-claims-datepicker',
                    template: "<dxc-date  [format]='_format' [iconSrc]=\"iconSrc\" [name]=\"name\"\r\n[disabled]=\"disabled\" [required]=\"required\" \u00A0[disableRipple]=\"disableRipple\"\r\n(keypress)=\"onKeyPress($event)\" [size]=\"size\" [value]='value'\r\n(onBlur)=\"onBlurHandler($event)\"\r\n(onInputChange)=\"onChange($event)\" [arialabelledby]=\"arialabelledby\">\r\n</dxc-date>\r\n",
                    providers: [{
                            provide: NG_VALUE_ACCESSOR,
                            useExisting: forwardRef((/**
                             * @return {?}
                             */
                            function () { return DatepickerComponent; })),
                            multi: true
                        }, DatePipe, Helper],
                    styles: [""]
                }] }
    ];
    /** @nocollapse */
    DatepickerComponent.ctorParameters = function () { return [
        { type: ConfigurationsetupService },
        { type: MessageService },
        { type: DatePipe },
        { type: LocalStorageService },
        { type: Helper }
    ]; };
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
    return DatepickerComponent;
}(BaseComponent));
export { DatepickerComponent };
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZGF0ZXBpY2tlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2RhdGVwaWNrZXIvZGF0ZXBpY2tlci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7O0FBQUEsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0scURBQXFELENBQUM7QUFDaEcsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQUUsVUFBVSxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDM0YsT0FBTyxFQUF3QixpQkFBaUIsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ3pFLE9BQU8sRUFBRSxhQUFhLEVBQUUsTUFBTSxrQkFBa0IsQ0FBQztBQUNqRCxPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0saUJBQWlCLENBQUM7QUFDM0MsT0FBTyxFQUFFLGNBQWMsRUFBRSxNQUFNLDBDQUEwQyxDQUFDO0FBQzFFLE9BQU8sRUFBRSxNQUFNLEVBQUUsTUFBTSw2QkFBNkIsQ0FBQztBQUNyRCxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSx5QkFBeUIsQ0FBQztBQUM5RCxPQUFPLEtBQUssT0FBTyxNQUFNLFFBQVEsQ0FBQzs7SUFDNUIsTUFBTSxHQUFHLE9BQU87QUFHdEI7SUFXeUMsK0NBQWE7SUE4RHBELDZCQUFvQixNQUFpQyxFQUFVLGNBQThCLEVBQVUsUUFBa0IsRUFFL0csb0JBQXlDLEVBQVUsTUFBYztRQUYzRSxZQUdFLGlCQUFPLFNBSVI7UUFQbUIsWUFBTSxHQUFOLE1BQU0sQ0FBMkI7UUFBVSxvQkFBYyxHQUFkLGNBQWMsQ0FBZ0I7UUFBVSxjQUFRLEdBQVIsUUFBUSxDQUFVO1FBRS9HLDBCQUFvQixHQUFwQixvQkFBb0IsQ0FBcUI7UUFBVSxZQUFNLEdBQU4sTUFBTSxDQUFRO1FBL0RsRSxjQUFRLEdBQUcsS0FBSyxDQUFDO1FBQ2pCLFVBQUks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RSx1Q0FBMEI7Ozs7O0lBRXZILG1EQUFpRDs7Ozs7SUFBRSxxQ0FBc0IiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi9zZXJ2aWNlcy9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgQ29tcG9uZW50LCBPbkluaXQsIElucHV0LCBmb3J3YXJkUmVmLCBPdXRwdXQsIEV2ZW50RW1pdHRlciB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBDb250cm9sVmFsdWVBY2Nlc3NvciwgTkdfVkFMVUVfQUNDRVNTT1IgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcbmltcG9ydCB7IEJhc2VDb21wb25lbnQgfSBmcm9tICcuLi9iYXNlY29tcG9uZW50JztcclxuaW1wb3J0IHsgRGF0ZVBpcGUgfSBmcm9tICdAYW5ndWxhci9jb21tb24nO1xyXG5pbXBvcnQgeyBNZXNzYWdlU2VydmljZSB9IGZyb20gJy4vLi4vLi4vc2VydmljZXMvdG9hc3Rlci9tZXNzYWdlLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBIZWxwZXIgfSBmcm9tICcuLy4uLy4uL2hlbHBlcnMvZGF0ZS9oZWxwZXInO1xyXG5pbXBvcnQgeyBMb2NhbFN0b3JhZ2VTZXJ2aWNlIH0gZnJvbSAnYW5ndWxhci0yLWxvY2FsLXN0b3JhZ2UnO1xyXG5pbXBvcnQgKiBhcyBtb21lbnRfIGZyb20gJ21vbWVudCc7XHJcbmNvbnN0IG1vbWVudCA9IG1vbWVudF87XHJcblxyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtY2xhaW1zLWRhdGVwaWNrZXInLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9kYXRlcGlja2VyLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9kYXRlcGlja2VyLmNvbXBvbmVudC5zY3NzJ10sXHJcbiAgcHJvdmlkZXJzOiBbe1xyXG4gICAgcHJvdmlkZTogTkdfVkFMVUVfQUNDRVNTT1IsXHJcbiAgICB1c2VFeGlzdGluZzogZm9yd2FyZFJlZigoKSA9PiBEYXRlcGlja2VyQ29tcG9uZW50KSxcclxuICAgIG11bHRpOiB0cnVlXHJcbiAgfSwgRGF0ZVBpcGUsIEhlbHBlcl1cclxufSlcclxuXHJcbmV4cG9ydCBjbGFzcyBEYXRlcGlja2VyQ29tcG9uZW50IGV4dGVuZHMgQmFzZUNvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCwgQ29udHJvbFZhbHVlQWNjZXNzb3Ige1xyXG4gIEBJbnB1dCgpIGRpc2FibGVkID0gZmFsc2U7XHJcbiAgQElucHV0KCkgdmlldyA9ICdtb250aCc7XHJcbiAgQElucHV0KCkgc2VsZXRpb25kaXNhYmxlZCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIHN0YXJ0RGF0ZSA9IG5ldyBEYXRlKCk7XHJcbiAgQElucHV0KCkgbWluOiBEYXRlO1xyXG4gIEBJbnB1dCgpIG1heDogRGF0ZTtcclxuICBASW5wdXQoKSBsYWJlbCA9ICcnO1xyXG4gIEBJbnB1dCgpIGljb25TcmMgPSAnJztcclxuICBASW5wdXQoKSByZXF1aXJlZDogYm9vbGVhbjtcclxuICBASW5wdXQoKSBzaXplID0gJ2ZpbGxQYXJlbnQnO1xyXG4gIEBJbnB1dCgpIG5hbWUgPSAnJztcclxuICBASW5wdXQoKSBkaXNhYmxlUmlwcGxlID0gZmFsc2U7XHJcbiAgQElucHV0KCkgYXJpYWxhYmVsbGVkYnk6IHN0cmluZztcclxuICBAT3V0cHV0KCkgZGVmYXVsdERhdGVDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPHN0cmluZz4oKTtcclxuICBAT3V0cHV0KCkgZGF0ZU9uQmx1ciA9IG5ldyBFdmVudEVtaXR0ZXI8c3RyaW5nPigpO1xyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCBEYXRlKCkge1xyXG4gICAgcmV0dXJuIHRoaXMudXNlckRhdGU7XHJcbiAgfVxyXG4gIHNldCBEYXRlKHZhbDogc3RyaW5nKSB7XHJcbiAgICBpZiAodmFsICYmIHZhbCAhPSAnJykge1xyXG4gICAgICB0aGlzLnZhbHVlID0gdGhpcy5oZWxwZXIuZGF0ZUxvc3RGb2N1cyh2YWwsIHRoaXMudXNlckZvcm1hdCk7XHJcbiAgICAgIGlmICh0aGlzLnZhbHVlID09ICcnKSB7XHJcbiAgICAgICAgdGhpcy51c2VyRGF0ZSA9ICcnO1xyXG4gICAgICAgIHRoaXMudmFsdWUgPSBudWxsO1xyXG4gICAgICB9XHJcblxyXG4gICAgICBsZXQgdXN0RGF0ZSA9ICcnO1xyXG4gICAgICBpZiAodGhpcy52YWx1ZSAmJiB0aGlzLnZhbHVlICE9IG51bGwpIHtcclxuICAgICAgICB1c3REYXRlID0gdGhpcy5oZWxwZXIuY29udmVydERhdGVUb1VzZXJGb3JtYXQodGhpcy5mb3JtQXREYXRlU3RydG9PYmoodGhpcy52YWx1ZSwgdGhpcy51c2VyRm9ybWF0KSk7XHJcbiAgICAgICAgdGhpcy51c2VyRGF0ZSA9IHRoaXMudmFsdWU7XHJcbiAgICAgIH1cclxuICAgIH1cclxuICAgIGVsc2Uge1xyXG4gICAgICB0aGlzLnZhbHVlID0gbnVsbDtcclxuICAgICAgdGhpcy51c2VyRGF0ZSA9ICcnO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgQElucHV0KClcclxuICBnZXQgZm9ybWF0KCkge1xyXG4gICAgcmV0dXJuIHRoaXMuX2Zvcm1hdDtcclxuICB9XHJcbiAgc2V0IGZvcm1hdCh2YWwpIHtcclxuICAgIHRoaXMuX2Zvcm1hdCA9IHZhbDtcclxuICB9XHJcblxyXG4gIHVzZXJEYXRlOiBzdHJpbmcgPSAnJztcclxuICB2YWx1ZTogc3RyaW5nO1xyXG4gIF9mb3JtYXQ6IHN0cmluZztcclxuICB1c2VyRm9ybWF0OiBzdHJpbmc7XHJcbiAgc3lzdGVtT3ZlcnJpZGVEYXRlOiBEYXRlO1xyXG4gIHVzZXJDdWx0dXJlOiBzdHJpbmc7XHJcbiAgdXNlcklnbm9yZVNzbkNoZWNraW5nOiBib29sZWFuO1xyXG5cclxuICBwdWJsaWMgb25Ub3VjaGVkOiAoKSA9PiB2b2lkID0gKCkgPT4geyB9O1xyXG4gIG9uQ2hhbmdlUmVnaXN0ZXIgPSAodmFsKSA9PiB7XHJcblxyXG4gIH1cclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBjb25maWc6IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UsIHByaXZhdGUgbWVzc2FnZVNlcnZpY2U6IE1lc3NhZ2VTZXJ2aWNlLCBwcml2YXRlIGRhdGVQaXBlOiBEYXRlUGlwZSxcclxuXHJcbiAgICBwcml2YXRlIF9sb2NhbFN0b3JhZ2VTZXJ2aWNlOiBMb2NhbFN0b3JhZ2VTZXJ2aWNlLCBwcml2YXRlIGhlbHBlcjogSGVscGVyKSB7XHJcbiAgICBzdXBlcigpO1xyXG4gICAgY29uc3QgY3VycmVudFllYXIgPSBuZXcgRGF0ZSgpLmdldEZ1bGxZZWFyKCk7XHJcbiAgICB0aGlzLm1pbiA9IG5ldyBEYXRlKDE5MDAsIDAsIDEpO1xyXG4gICAgdGhpcy5tYXggPSBuZXcgRGF0ZShjdXJyZW50WWVhciArIDEwMCwgMTEsIDMxKVxyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLnVzZXJGb3JtYXQgPSAodGhpcy5fZm9ybWF0ICYmIHRoaXMuX2Zvcm1hdCAhPSAnJykgPyB0aGlzLl9mb3JtYXQgOiAnTU0vZGQveXl5eSc7XHJcbiAgICB0aGlzLl9mb3JtYXQgPSB0aGlzLnVzZXJGb3JtYXQ7XHJcbiAgfVxyXG5cclxuICBmb3JtQXREYXRlU3RydG9PYmogPSAoZGF0ZVN0cjogc3RyaW5nLCBmb3JtYXQ6IHN0cmluZykgPT4ge1xyXG4gICAgaWYgKGRhdGVTdHIpIHtcclxuICAgICAgaWYgKGRhdGVTdHIudG9TdHJpbmcoKS5sZW5ndGggPT0gMTApIHtcclxuICAgICAgICByZXR1cm4gKG1vbWVudChkYXRlU3RyLCBmb3JtYXQudG9VcHBlckNhc2UoKSkgYXMgYW55KS5fZDtcclxuICAgICAgfVxyXG4gICAgfVxyXG4gIH1cclxuICBvbktleVByZXNzKCRldmVudCkge1xyXG4gICAgdmFyIGtleUNvZGUgPSAkZXZlbnQua2V5Q29kZSB8fCAkZXZlbnQuY2hhckNvZGU7XHJcbiAgICB2YXIgdmFsdWUgPSBTdHJpbmcuZnJvbUNoYXJDb2RlKGtleUNvZGUpO1xyXG4gICAgaWYgKCEkZXZlbnQuY3RybEtleSAmJiAhdmFsdWUubWF0Y2goL15bMC05XFwvXSskLykgJiYga2V5Q29kZSAhPSA5ICYmIGtleUNvZGUgIT0gMzcgJiZcclxuICAgICAga2V5Q29kZSAhPSAzOSAmJiBrZXlDb2RlICE9IDggJiYga2V5Q29kZSAhPSA0NiAmJiBrZXlDb2RlICE9IDM1ICYmIGtleUNvZGUgIT0gMzYpIHtcclxuICAgICAgJGV2ZW50LnByZXZlbnREZWZhdWx0KCk7XHJcbiAgICB9XHJcbiAgfVxyXG4gIG9uQmx1ckhhbmRsZXIoZXZlbnQpIHtcclxuICAgIGlmIChldmVudCAhPSAnJyAmJiBldmVudCAhPSBudWxsKSB7XHJcbiAgICAgIHRoaXMuRGF0ZSA9IGV2ZW50O1xyXG4gICAgfVxyXG4gICAgZWxzZSB7XHJcbiAgICAgIHRoaXMuRGF0ZSA9ICcnO1xyXG4gICAgfVxyXG4gICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHRoaXMuRGF0ZSk7XHJcbiAgfVxyXG4gIG9uQ2hhbmdlKGV2ZW50OiBhbnkpIHtcclxuICAgIGlmIChldmVudC5kYXRlVmFsdWUgaW5zdGFuY2VvZiBEYXRlKSB7XHJcbiAgICAgIHRoaXMuRGF0ZSA9IHRoaXMuZGF0ZVBpcGUudHJhbnNmb3JtKGV2ZW50LmRhdGVWYWx1ZSwgdGhpcy51c2VyRm9ybWF0KTtcclxuICAgIH1cclxuXHJcbiAgICBlbHNlIGlmIChldmVudC5zdHJpbmdWYWx1ZS5sZW5ndGggPiAxMCkge1xyXG4gICAgICB0aGlzLkRhdGUgPSBldmVudC5zdHJpbmdWYWx1ZS5zdWJzdHJpbmcoMCwgMTApO1xyXG4gICAgfVxyXG4gICAgZWxzZSBpZiAoZXZlbnQuc3RyaW5nVmFsdWUubGVuZ3RoID09IDApIHtcclxuICAgICAgdGhpcy5EYXRlID0gJyc7XHJcbiAgICB9XHJcbiAgICBlbHNlIHtcclxuICAgICAgdGhpcy52YWx1ZSA9IGV2ZW50LnN0cmluZ1ZhbHVlO1xyXG4gICAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIodGhpcy5EYXRlKTtcclxuICAgICAgcmV0dXJuIGZhbHNlO1xyXG4gICAgfVxyXG4gICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHRoaXMuRGF0ZSk7XHJcbiAgfVxyXG5cclxuICB3cml0ZVZhbHVlKHZhbDogYW55KTogdm9pZCB7XHJcbiAgICBpZiAodmFsICYmIHZhbCAhPSAnJykge1xyXG4gICAgICB0aGlzLkRhdGUgPSB2YWw7IC8vL3RoaXMuaGVscGVyLmNvbnZlcnREYXRlVG9Db250cm9sRm9ybWF0KHZhbCwgdGhpcy51c2VyRm9ybWF0KTtcclxuICAgIH1cclxuICAgIGVsc2Uge1xyXG4gICAgICB0aGlzLkRhdGUgPSBudWxsO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPbkNoYW5nZShmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIgPSBmbjtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25Ub3VjaGVkKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25Ub3VjaGVkID0gZm47XHJcbiAgfVxyXG5cclxuICBzZXREaXNhYmxlZFN0YXRlKHZhbHVlKTogdm9pZCB7XHJcbiAgICB0aGlzLmRpc2FibGVkID0gdmFsdWU7XHJcbiAgfVxyXG59XHJcbiJdfQ==