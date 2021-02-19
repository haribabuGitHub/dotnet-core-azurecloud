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
                this.value = this.helper.dateLostFocus(val, this.userFormat); // "MM/DD/YYYY"
                if (this.value == '') {
                    this.userDate = '';
                    this.value = null;
                }
                /** @type {?} */
                var ustDate = '';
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
        //this.config.configservice.Settings.userlocal['dateFormat'];
        this._format = this.userFormat;
        //this.userIgnoreSsnChecking = this.config.configservice.Settings.userlocal['ignoreSSNChecking'];
        //this.userCulture = this.config.configservice.Settings.userlocal['culture'];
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
            this.Date = this.helper.convertDateToControlFormat(val, this.userFormat);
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
                    template: "<dxc-date  [format]='_format' [iconSrc]=\"iconSrc\" [name]=\"name\"\r\n[disabled]=\"disabled\" [required]=\"required\" \u00A0[disableRipple]=\"disableRipple\"\r\n(keypress)=\"onKeyPress($event)\" [size]=\"size\" [value]='value'\r\n(onBlur)=\"onBlurHandler($event)\"\r\n(onInputChange)=\"onChange($event)\">\r\n</dxc-date>",
                    providers: [{
                            provide: NG_VALUE_ACCESSOR,
                            useExisting: forwardRef((/**
                             * @return {?}
                             */
                            function () { return DatepickerComponent; })),
                            multi: true
                        }],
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZGF0ZXBpY2tlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2RhdGVwaWNrZXIvZGF0ZXBpY2tlci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7O0FBQUEsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0scURBQXFELENBQUM7QUFDaEcsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQUUsVUFBVSxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDM0YsT0FBTyxFQUF3QixpQkFBaUIsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ3pFLE9BQU8sRUFBRSxhQUFhLEVBQUUsTUFBTSxrQkFBa0IsQ0FBQztBQUNqRCxPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0saUJBQWlCLENBQUM7QUFDM0MsT0FBTyxFQUFFLGNBQWMsRUFBRSxNQUFNLDBDQUEwQyxDQUFDO0FBQzFFLE9BQU8sRUFBRSxNQUFNLEVBQUUsTUFBTSw2QkFBNkIsQ0FBQztBQUNyRCxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSx5QkFBeUIsQ0FBQztBQUM5RCxPQUFPLEtBQUssT0FBTyxNQUFNLFFBQVEsQ0FBQzs7SUFDNUIsTUFBTSxHQUFHLE9BQU87QUFHdEI7SUFXeUMsK0NBQWE7SUFxRXBELDZCQUFvQixNQUFpQyxFQUFVLGNBQThCLEVBQVUsUUFBa0IsRUFFL0csb0JBQXlDLEVBQVUsTUFBYztRQUYzRSxZQUdFLGlCQUFPLFNBSVI7UUFQbUIsWUFBTSxHQUFOLE1BQU0sQ0FBMkI7UUFBVSxvQkFBYyxHQUFkLGNBQWMsQ0FBZ0I7UUFBVSxjQUFRLEdBQVIsUUFBUSxDQUFVO1FBRS9HLDBCQUFvQixHQUFwQixvQkFBb0IsQ0FBcUI7UUFBVSxZQUFNLEdBQU4sTUFBTSxDQUFRO1FBdEVsRSxjQUFRLEdBQUcsS0FBSyxDQUFDO1FBQ2pCLFVBQUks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S0QsQ0FXeUMsYUFBYSxHQTBKckQ7U0ExSlksbUJBQW1COzs7SUFDOUIsdUNBQTBCOztJQUMxQixtQ0FBd0I7O0lBQ3hCLCtDQUFrQzs7SUFDbEMsd0NBQWdDOztJQUNoQyxrQ0FBbUI7O0lBQ25CLGtDQUFtQjs7SUFDbkIsb0NBQW9COztJQUNwQixzQ0FBc0I7O0lBQ3RCLHVDQUEyQjs7SUFDM0IsbUNBQTZCOztJQUM3QixtQ0FBbUI7O0lBQ25CLDRDQUErQjs7SUFDL0IsNkNBQWdDOztJQUNoQyxnREFBeUQ7O0lBQ3pELHlDQUFrRDs7SUF5Q2xELHVDQUFzQjs7SUFDdEIsb0NBQWM7O0lBQ2Qsc0NBQWdCOztJQUNoQix5Q0FBbUI7O0lBQ25CLGlEQUF5Qjs7SUFDekIsMENBQW9COztJQUNwQixvREFBK0I7O0lBRS9CLHdDQUF5Qzs7SUFDekMsK0NBRUM7O0lBbUJELGlEQVdDOzs7OztJQTVCVyxxQ0FBeUM7Ozs7O0lBQUUsNkNBQXNDOzs7OztJQUFFLHVDQUEwQjs7Ozs7SUFFdkgsbURBQWlEOzs7OztJQUFFLHFDQUFzQiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLy4uLy4uL3NlcnZpY2VzL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIGZvcndhcmRSZWYsIE91dHB1dCwgRXZlbnRFbWl0dGVyIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IENvbnRyb2xWYWx1ZUFjY2Vzc29yLCBOR19WQUxVRV9BQ0NFU1NPUiB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgQmFzZUNvbXBvbmVudCB9IGZyb20gJy4uL2Jhc2Vjb21wb25lbnQnO1xyXG5pbXBvcnQgeyBEYXRlUGlwZSB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbic7XHJcbmltcG9ydCB7IE1lc3NhZ2VTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi9zZXJ2aWNlcy90b2FzdGVyL21lc3NhZ2Uuc2VydmljZSc7XHJcbmltcG9ydCB7IEhlbHBlciB9IGZyb20gJy4vLi4vLi4vaGVscGVycy9kYXRlL2hlbHBlcic7XHJcbmltcG9ydCB7IExvY2FsU3RvcmFnZVNlcnZpY2UgfSBmcm9tICdhbmd1bGFyLTItbG9jYWwtc3RvcmFnZSc7XHJcbmltcG9ydCAqIGFzIG1vbWVudF8gZnJvbSAnbW9tZW50JztcclxuY29uc3QgbW9tZW50ID0gbW9tZW50XztcclxuXHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1jbGFpbXMtZGF0ZXBpY2tlcicsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL2RhdGVwaWNrZXIuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2RhdGVwaWNrZXIuY29tcG9uZW50LnNjc3MnXSxcclxuICBwcm92aWRlcnM6IFt7XHJcbiAgICBwcm92aWRlOiBOR19WQUxVRV9BQ0NFU1NPUixcclxuICAgIHVzZUV4aXN0aW5nOiBmb3J3YXJkUmVmKCgpID0+IERhdGVwaWNrZXJDb21wb25lbnQpLFxyXG4gICAgbXVsdGk6IHRydWVcclxuICB9XVxyXG59KVxyXG5cclxuZXhwb3J0IGNsYXNzIERhdGVwaWNrZXJDb21wb25lbnQgZXh0ZW5kcyBCYXNlQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0LCBDb250cm9sVmFsdWVBY2Nlc3NvciB7XHJcbiAgQElucHV0KCkgZGlzYWJsZWQgPSBmYWxzZTtcclxuICBASW5wdXQoKSB2aWV3ID0gJ21vbnRoJztcclxuICBASW5wdXQoKSBzZWxldGlvbmRpc2FibGVkID0gZmFsc2U7XHJcbiAgQElucHV0KCkgc3RhcnREYXRlID0gbmV3IERhdGUoKTtcclxuICBASW5wdXQoKSBtaW46IERhdGU7XHJcbiAgQElucHV0KCkgbWF4OiBEYXRlO1xyXG4gIEBJbnB1dCgpIGxhYmVsID0gJyc7XHJcbiAgQElucHV0KCkgaWNvblNyYyA9ICcnO1xyXG4gIEBJbnB1dCgpIHJlcXVpcmVkOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIHNpemUgPSAnZmlsbFBhcmVudCc7XHJcbiAgQElucHV0KCkgbmFtZSA9ICcnO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVSaXBwbGUgPSBmYWxzZTtcclxuICBASW5wdXQoKSBhcmlhbGFiZWxsZWRieTogc3RyaW5nO1xyXG4gIEBPdXRwdXQoKSBkZWZhdWx0RGF0ZUNoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8c3RyaW5nPigpO1xyXG4gIEBPdXRwdXQoKSBkYXRlT25CbHVyID0gbmV3IEV2ZW50RW1pdHRlcjxzdHJpbmc+KCk7XHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IERhdGUoKSB7XHJcbiAgICByZXR1cm4gdGhpcy51c2VyRGF0ZTtcclxuICB9XHJcbiAgc2V0IERhdGUodmFsOiBzdHJpbmcpIHtcclxuICAgIGlmICh2YWwgJiYgdmFsICE9ICcnKSB7XHJcbiAgICAgIHRoaXMudmFsdWUgPSB0aGlzLmhlbHBlci5kYXRlTG9zdEZvY3VzKHZhbCwgdGhpcy51c2VyRm9ybWF0KTsgLy8gXCJNTS9ERC9ZWVlZXCJcclxuICAgICAgaWYgKHRoaXMudmFsdWUgPT0gJycpIHtcclxuICAgICAgICB0aGlzLnVzZXJEYXRlID0gJyc7XHJcbiAgICAgICAgdGhpcy52YWx1ZSA9IG51bGw7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIGxldCB1c3REYXRlID0gJyc7XHJcbiAgICAgIGlmICh0aGlzLnZhbHVlICYmIHRoaXMudmFsdWUgIT0gbnVsbCkge1xyXG4gICAgICAgIGlmICh0aGlzLnVzZXJGb3JtYXQgPT0gJ2RkL01NL3l5eXknIHx8IHRoaXMudXNlckZvcm1hdCA9PSBcImRkLU1NLXl5eXlcIiB8fCB0aGlzLnVzZXJGb3JtYXQgPT0gJ2RkLk1NLnl5eXknKSB7XHJcbiAgICAgICAgICB1c3REYXRlID0gdGhpcy5oZWxwZXIuY29udmVydERhdGVUb1VzZXJGb3JtYXRTdHJpbmcodGhpcy52YWx1ZSk7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGVsc2Uge1xyXG4gICAgICAgICAgdXN0RGF0ZSA9IHRoaXMuaGVscGVyLmNvbnZlcnREYXRlVG9Vc2VyRm9ybWF0KHRoaXMuZm9ybUF0RGF0ZVN0cnRvT2JqKHRoaXMudmFsdWUsIHRoaXMudXNlckZvcm1hdCkpO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICB0aGlzLnVzZXJEYXRlID0gdXN0RGF0ZTsgLy8gXCJwbGFpblwiXHJcbiAgICAgIC8vdGhpcy5kZWZhdWx0RGF0ZUNoYW5nZS5lbWl0KHVzdERhdGUpO1xyXG4gICAgICAvL3RoaXMuZGF0ZU9uQmx1ci5lbWl0KHVzdERhdGUpO1xyXG4gICAgfVxyXG4gICAgZWxzZSB7XHJcbiAgICAgIHRoaXMudmFsdWUgPSBudWxsO1xyXG4gICAgICB0aGlzLnVzZXJEYXRlID0gJyc7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCBmb3JtYXQoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5fZm9ybWF0O1xyXG4gIH1cclxuICBzZXQgZm9ybWF0KHZhbCkge1xyXG4gICAgdGhpcy5fZm9ybWF0ID0gdmFsO1xyXG4gIH1cclxuXHJcbiAgdXNlckRhdGU6IHN0cmluZyA9ICcnO1xyXG4gIHZhbHVlOiBzdHJpbmc7XHJcbiAgX2Zvcm1hdDogc3RyaW5nO1xyXG4gIHVzZXJGb3JtYXQ6IHN0cmluZztcclxuICBzeXN0ZW1PdmVycmlkZURhdGU6IERhdGU7XHJcbiAgdXNlckN1bHR1cmU6IHN0cmluZztcclxuICB1c2VySWdub3JlU3NuQ2hlY2tpbmc6IGJvb2xlYW47XHJcblxyXG4gIHB1YmxpYyBvblRvdWNoZWQ6ICgpID0+IHZvaWQgPSAoKSA9PiB7IH07XHJcbiAgb25DaGFuZ2VSZWdpc3RlciA9ICh2YWwpID0+IHtcclxuXHJcbiAgfVxyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGNvbmZpZzogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSwgcHJpdmF0ZSBtZXNzYWdlU2VydmljZTogTWVzc2FnZVNlcnZpY2UsIHByaXZhdGUgZGF0ZVBpcGU6IERhdGVQaXBlLFxyXG5cclxuICAgIHByaXZhdGUgX2xvY2FsU3RvcmFnZVNlcnZpY2U6IExvY2FsU3RvcmFnZVNlcnZpY2UsIHByaXZhdGUgaGVscGVyOiBIZWxwZXIpIHtcclxuICAgIHN1cGVyKCk7XHJcbiAgICBjb25zdCBjdXJyZW50WWVhciA9IG5ldyBEYXRlKCkuZ2V0RnVsbFllYXIoKTtcclxuICAgIHRoaXMubWluID0gbmV3IERhdGUoMTkwMCwgMCwgMSk7XHJcbiAgICB0aGlzLm1heCA9IG5ldyBEYXRlKGN1cnJlbnRZZWFyICsgMTAwLCAxMSwgMzEpXHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMudXNlckZvcm1hdCA9ICh0aGlzLl9mb3JtYXQgJiYgdGhpcy5fZm9ybWF0ICE9ICcnKSA/IHRoaXMuX2Zvcm1hdCA6ICdNTS9kZC95eXl5JztcclxuICAgIC8vdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5TZXR0aW5ncy51c2VybG9jYWxbJ2RhdGVGb3JtYXQnXTtcclxuICAgIHRoaXMuX2Zvcm1hdCA9IHRoaXMudXNlckZvcm1hdDtcclxuICAgIC8vdGhpcy51c2VySWdub3JlU3NuQ2hlY2tpbmcgPSB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlNldHRpbmdzLnVzZXJsb2NhbFsnaWdub3JlU1NOQ2hlY2tpbmcnXTtcclxuICAgIC8vdGhpcy51c2VyQ3VsdHVyZSA9IHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UuU2V0dGluZ3MudXNlcmxvY2FsWydjdWx0dXJlJ107XHJcblxyXG4gIH1cclxuICBmb3JtQXREYXRlU3RydG9PYmogPSAoZGF0ZVN0ciwgZm9ybWF0KSA9PiB7XHJcbiAgICBpZiAoZGF0ZVN0ciAhPSB1bmRlZmluZWQgJiYgZGF0ZVN0ciAhPSBcInVuZGVmaW5lZFwiICYmIGRhdGVTdHIgIT0gXCJcIikge1xyXG4gICAgICBpZiAoZGF0ZVN0ci50b1N0cmluZygpLmxlbmd0aCA9PSAxMCkge1xyXG4gICAgICAgIHJldHVybiAobW9tZW50KGRhdGVTdHIsIGZvcm1hdC50b1VwcGVyQ2FzZSgpKSBhcyBhbnkpLl9kO1xyXG4gICAgICB9XHJcbiAgICAgIGVsc2Uge1xyXG4gICAgICAgIHJldHVybiBuZXcgRGF0ZShkYXRlU3RyKTtcclxuICAgICAgfVxyXG4gICAgfVxyXG4gICAgZWxzZVxyXG4gICAgICByZXR1cm4gJyc7XHJcbiAgfVxyXG4gIG9uS2V5UHJlc3MoJGV2ZW50KSB7XHJcbiAgICB2YXIga2V5Q29kZSA9ICRldmVudC5rZXlDb2RlIHx8ICRldmVudC5jaGFyQ29kZTtcclxuICAgIHZhciB2YWx1ZSA9IFN0cmluZy5mcm9tQ2hhckNvZGUoa2V5Q29kZSk7XHJcbiAgICBpZiAoISRldmVudC5jdHJsS2V5ICYmICF2YWx1ZS5tYXRjaCgvXlswLTlcXC9dKyQvKSAmJiBrZXlDb2RlICE9IDkgJiYga2V5Q29kZSAhPSAzNyAmJlxyXG4gICAgICBrZXlDb2RlICE9IDM5ICYmIGtleUNvZGUgIT0gOCAmJiBrZXlDb2RlICE9IDQ2ICYmIGtleUNvZGUgIT0gMzUgJiYga2V5Q29kZSAhPSAzNikge1xyXG4gICAgICAkZXZlbnQucHJldmVudERlZmF1bHQoKTtcclxuICAgIH1cclxuICB9XHJcbiAgb25CbHVySGFuZGxlcihldmVudCkge1xyXG4gICAgaWYgKGV2ZW50ICE9ICcnICYmIGV2ZW50ICE9IG51bGwpIHtcclxuICAgICAgdGhpcy5EYXRlID0gZXZlbnQ7XHJcbiAgICB9XHJcbiAgICBlbHNlIHtcclxuICAgICAgdGhpcy5EYXRlID0gJyc7XHJcbiAgICB9XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIodGhpcy5EYXRlKTtcclxuICB9XHJcbiAgb25DaGFuZ2UoZXZlbnQ6IGFueSkge1xyXG4gICAgaWYgKGV2ZW50LmRhdGVWYWx1ZSBpbnN0YW5jZW9mIERhdGUpIHtcclxuICAgICAgdGhpcy5EYXRlID0gdGhpcy5kYXRlUGlwZS50cmFuc2Zvcm0oZXZlbnQuZGF0ZVZhbHVlLCB0aGlzLnVzZXJGb3JtYXQpO1xyXG4gICAgfVxyXG5cclxuICAgIGVsc2UgaWYgKGV2ZW50LnN0cmluZ1ZhbHVlLmxlbmd0aCA+IDEwKSB7XHJcbiAgICAgIHRoaXMuRGF0ZSA9IGV2ZW50LnN0cmluZ1ZhbHVlLnN1YnN0cmluZygwLCAxMCk7XHJcbiAgICB9XHJcbiAgICBlbHNlIGlmIChldmVudC5zdHJpbmdWYWx1ZS5sZW5ndGggPT0gMCkge1xyXG4gICAgICB0aGlzLkRhdGUgPSAnJztcclxuICAgIH1cclxuICAgIGVsc2Uge1xyXG4gICAgICB0aGlzLnZhbHVlID0gZXZlbnQuc3RyaW5nVmFsdWU7XHJcbiAgICAgIHRoaXMub25DaGFuZ2VSZWdpc3Rlcih0aGlzLkRhdGUpO1xyXG4gICAgICByZXR1cm4gZmFsc2U7XHJcbiAgICB9XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIodGhpcy5EYXRlKTtcclxuICB9XHJcblxyXG4gIHdyaXRlVmFsdWUodmFsOiBhbnkpOiB2b2lkIHtcclxuICAgIGlmICh2YWwgJiYgdmFsICE9ICcnKSB7XHJcbiAgICAgIHRoaXMuRGF0ZSA9IHRoaXMuaGVscGVyLmNvbnZlcnREYXRlVG9Db250cm9sRm9ybWF0KHZhbCwgdGhpcy51c2VyRm9ybWF0KTtcclxuICAgIH1cclxuICAgIGVsc2Uge1xyXG4gICAgICB0aGlzLkRhdGUgPSBudWxsO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPbkNoYW5nZShmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIgPSBmbjtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25Ub3VjaGVkKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25Ub3VjaGVkID0gZm47XHJcbiAgfVxyXG5cclxuICBzZXREaXNhYmxlZFN0YXRlKHZhbHVlKTogdm9pZCB7XHJcbiAgICB0aGlzLmRpc2FibGVkID0gdmFsdWU7XHJcbiAgfVxyXG59XHJcbiJdfQ==