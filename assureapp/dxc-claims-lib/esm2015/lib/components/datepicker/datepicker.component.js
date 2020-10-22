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
                    ustDate = this.helper.convertDateToUserFormat(new Date(this.value));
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
                template: "<dxc-date  [format]='_format' [iconSrc]=\"iconSrc\" [name]=\"name\"\r\n[disabled]=\"disabled\" [required]=\"required\" \u00A0[disableRipple]=\"disableRipple\"\r\n[label]=\"label\" \r\n(keypress)=\"onKeyPress($event)\" [size]=\"size\" [value]='value'\r\n(onBlur)=\"onBlurHandler($event)\"\r\n(onInputChange)=\"onChange($event)\">\r\n</dxc-date>",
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZGF0ZXBpY2tlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2RhdGVwaWNrZXIvZGF0ZXBpY2tlci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSxxREFBcUQsQ0FBQztBQUNoRyxPQUFPLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBRSxVQUFVLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUMzRixPQUFPLEVBQXdCLGlCQUFpQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDekUsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLGtCQUFrQixDQUFDO0FBQ2pELE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxpQkFBaUIsQ0FBQztBQUMzQyxPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0sMENBQTBDLENBQUM7QUFDMUUsT0FBTyxFQUFFLE1BQU0sRUFBRSxNQUFNLDZCQUE2QixDQUFDO0FBQ3JELE9BQU8sRUFBRSxtQkFBbUIsRUFBRSxNQUFNLHlCQUF5QixDQUFDO0FBQzlELE9BQU8sS0FBSyxPQUFPLE1BQU0sUUFBUSxDQUFDOztNQUM1QixNQUFNLEdBQUcsT0FBTztBQWN0QixNQUFNLE9BQU8sbUJBQW9CLFNBQVEsYUFBYTs7Ozs7Ozs7SUFxRXBELFlBQW9CLE1BQWlDLEVBQVUsY0FBOEIsRUFBVSxRQUFrQixFQUUvRyxvQkFBeUMsRUFBVSxNQUFlO1FBQzFFLEtBQUssRUFBRSxDQUFDO1FBSFUsV0FBTSxHQUFOLE1BQU0sQ0FBMkI7UUFBVSxtQkFBYyxHQUFkLGNBQWMsQ0FBZ0I7UUFBVSxhQUFRLEdBQVIsUUFBUSxDQUFVO1FBRS9HLHlCQUFvQixHQUFwQixvQkFBb0IsQ0FBcUI7UUFBVSxXQUFNLEdBQU4sTUFBTSxDQUFTO1FBdEVuRSxhQUFRLEdBQUcsS0FBSyxDQUFDO1FBQ2pCLFNBQUksR0FBRyxPQUFPLENBQUM7UUFDZixxQkFBZ0IsR0FBRyxLQUFLLENBQUM7UUFDekIsY0FBUyxHQUFHLElBQUksSUFBSSxFQUFFLENBQUM7UUFHdkIsVUFBSyxHQUFHLEVBQUUsQ0FBQztRQUNYLFlBQU8sR0FBRyxFQUFFLENBQUM7UUFFYixTQUFJLEdBQUcsWUFBWSxDQUFDO1FBQ3BCLFNBQUksR0FBRyxFQUFFLENBQUM7UUFDVixrQkFBYSxHQUFHLEtBQUssQ0FBQztRQUVyQixzQkFBaUIsR0FBRyxJQUFJLFlBQVksRUFBVSxDQUFDO1FBQy9DLGVBQVUsR0FBRyxJQUFJLFlBQVksRUFBVSxDQUFDO1FBeUNsRCxhQUFRLEdBQVcsRUFBRSxDQUFDO1FBUWYsY0FBUzs7O1FBQWUsR0FBRyxFQUFFLEdBQUcsQ0FBQyxFQUFDO1FBQ3pDLHFCQUFnQjs7OztRQUFHLENBQUMsR0FBRyxFQUFFLEVBQUU7UUFFM0IsQ0FBQyxFQUFBOztjQU1PLFdBQVcsR0FBRyxJQUFJLElBQUksRUFBRSxDQUFDLFdBQVcsRUFBRTtRQUM1QyxJQUFJLENBQUMsR0FBRyxHQUFHLElBQUksSUFBSSxDQUFDLElBQUksRUFBRSxDQUFDLEVBQUUsQ0FBQyxDQUFDLENBQUM7UUFDaEMsSUFBSSxDQUFDLEdBQUcsR0FBRyxJQUFJLElBQUksQ0FBQyxXQUFXLEdBQUcsR0FBRyxFQUFFLEVBQUUsRUFBRSxFQUFFLENBQUMsQ0FBQTtJQUNoRCxDQUFDOzs7O0lBM0RELElBQ0ksSUFBSTtRQUNOLE9BQU8sSUFBSSxDQUFDLFFBQVEsQ0FBQztJQUN2QixDQUFDOzs7OztJQUNELElBQUksSUFBSSxDQUFDLEdBQVc7UUFDbEIsSUFBSSxHQUFHLElBQUksR0FBRyxJQUFJLEVBQUUsRUFBRTtZQUNwQixJQUFJLENBQUMsS0FBSyxHQUFHLElBQUksQ0FBQyxNQUFNLENBQUMsYUFBYSxDQUFDLEdBQUcsRUFBRSxJQUFJLENBQUMsVUFBVSxDQUFDLENBQUMsQ0FBQyxlQUFlO1lBQzdFLElBQUksSUFBSSxDQUFDLEtBQUssSUFBSSxFQUFFLEVBQUU7Z0JBQ3BCLElBQUksQ0FBQyxRQUFRLEdBQUcsRUFBRSxDQUFDO2dCQUNqQixJQUFJLENBQUMsS0FBSyxHQUFHLElBQUksQ0FBQzthQUNyQjs7Z0JBRUcsT0FBTyxHQUFHLEVBQUU7WUFDaEIsSUFBSSxJQUFJLENBQUMsS0FBSyxJQUFJLElBQUksQ0FBQyxLQUFLLElBQUksSUFBSSxFQUFFO2dCQUNwQyxJQUFJLElBQUksQ0FBQyxVQUFVLElBQUksWUFBWSxJQUFJLElBQUksQ0FBQyxVQUFVLElBQUksWUFBWSxJQUFJLElBQUksQ0FBQyxVQUFVLElBQUksWUFBWSxFQUFFO29CQUN6RyxPQUFPLEdBQUcsSUFBSSxDQUFDLE1BQU0sQ0FBQyw2QkFBNkIsQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLENBQUM7aUJBQ2pFO3FCQUNJO29CQUNILE9BQU8sR0FBRyxJQUFJLENBQUMsTUFBTSxDQUFDLHVCQUF1QixDQUFDLElBQUksSUFBSSxDQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsQ0FBQyxDQUFDO2lCQUNyRTthQUNGO1lBQ0QsSUFBSSxDQUFDLFFBQVEsR0FBRyxPQUFPLENBQUMsQ0FBQyxVQUFVO1lBQ25DLHVDQUF1QztZQUN2QyxnQ0FBZ0M7U0FDakM7YUFDSTtZQUNILElBQUksQ0FBQyxLQUFLLEdBQUcsSUFBSSxDQUFDO1lBQ2xCLElBQUksQ0FBQyxRQUFRLEdBQUcsRUFBRSxDQUFDO1NBQ3BCO0lBQ0gsQ0FBQzs7OztJQUVELElBQ0ksTUFBTTtRQUNSLE9BQU8sSUFBSSxDQUFDLE9BQU8sQ0FBQztJQUN0QixDQUFDOzs7OztJQUNELElBQUksTUFBTSxDQUFDLEdBQUc7UUFDWixJQUFJLENBQUMsT0FBTyxHQUFHLEdBQUcsQ0FBQztJQUNyQixDQUFDOzs7O0lBd0JELFFBQVE7UUFDTixJQUFJLENBQUMsVUFBVSxHQUFHLENBQUMsSUFBSSxDQUFDLE9BQU8sSUFBSSxJQUFJLENBQUMsT0FBTyxJQUFJLEVBQUUsQ0FBQyxDQUFDLENBQUMsQ0FBQyxJQUFJLENBQUMsT0FBTyxDQUFDLENBQUMsQ0FBQyxZQUFZLENBQUM7UUFDckYsNkRBQTZEO1FBQzdELElBQUksQ0FBQyxPQUFPLEdBQUcsSUFBSSxDQUFDLFVBQVUsQ0FBQztRQUMvQixpR0FBaUc7UUFDakcsNkVBQTZFO0lBRS9FLENBQUM7Ozs7O0lBRUQsVUFBVSxDQUFDLE1BQU07O1lBQ1gsT0FBTyxHQUFHLE1BQU0sQ0FBQyxPQUFPLElBQUksTUFBTSxDQUFDLFFBQVE7O1lBQzNDLEtBQUssR0FBRyxNQUFNLENBQUMsWUFBWSxDQUFDLE9BQU8sQ0FBQztRQUN4QyxJQUFJLENBQUMsTUFBTSxDQUFDLE9BQU8sSUFBSSxDQUFDLEtBQUssQ0FBQyxLQUFLLENBQUMsWUFBWSxDQUFDLElBQUksT0FBTyxJQUFJLENBQUMsSUFBSSxPQUFPLElBQUksRUFBRTtZQUNoRixPQUFPLElBQUksRUFBRSxJQUFJLE9BQU8sSUFBSSxDQUFDLElBQUksT0FBTyxJQUFJLEVBQUUsSUFBSSxPQUFPLElBQUksRUFBRSxJQUFJLE9BQU8sSUFBSSxFQUFFLEVBQUU7WUFDbEYsTUFBTSxDQUFDLGNBQWMsRUFBRSxDQUFDO1NBQ3pCO0lBQ0gsQ0FBQzs7Ozs7SUFDRCxhQUFhLENBQUMsS0FBSztRQUNqQixJQUFJLEtBQUssSUFBSSxFQUFFLElBQUksS0FBSyxJQUFJLElBQUksRUFBRTtZQUNoQyxJQUFJLENBQUMsSUFBSSxHQUFHLEtBQUssQ0FBQztTQUNuQjthQUNJO1lBQ0gsSUFBSSxDQUFDLElBQUksR0FBRyxFQUFFLENBQUM7U0FDaEI7UUFDRCxJQUFJLENBQUMsZ0JBQWdCLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBQyxDQUFDO0lBQ25DLENBQUM7Ozs7O0lBQ0QsUUFBUSxDQUFDLEtBQVU7UUFDakIsSUFBSSxLQUFLLENBQUMsU0FBUyxZQUFZLElBQUksRUFBRTtZQUNuQyxJQUFJLENBQUMsSUFBSSxHQUFHLElBQUksQ0FBQyxRQUFRLENBQUMsU0FBUyxDQUFDLEtBQUssQ0FBQyxTQUFTLEVBQUUsSUFBSSxDQUFDLFVBQVUsQ0FBQyxDQUFDO1NBQ3ZFO2FBRUksSUFBSSxLQUFLLENBQUMsV0FBVyxDQUFDLE1BQU0sR0FBRyxFQUFFLEVBQUU7WUFDdEMsSUFBSSxDQUFDLElBQUksR0FBRyxLQUFLLENBQUMsV0FBVyxDQUFDLFNBQVMsQ0FBQyxDQUFDLEVBQUUsRUFBRSxDQUFDLENBQUM7U0FDaEQ7YUFDSSxJQUFJLEtBQUssQ0FBQyxXQUFXLENBQUMsTUFBTSxJQUFJLENBQUMsRUFBRTtZQUN0QyxJQUFJLENBQUMsSUFBSSxHQUFHLEVBQUUsQ0FBQztTQUNoQjthQUNJO1lBQ0gsSUFBSSxDQUFDLEtBQUssR0FBRyxLQUFLLENBQUMsV0FBVyxDQUFDO1lBQy9CLElBQUksQ0FBQyxnQkFBZ0IsQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLENBQUM7WUFDakMsT0FBTyxLQUFLLENBQUM7U0FDZDtRQUNELElBQUksQ0FBQyxnQkFBZ0IsQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLENBQUM7SUFDbkMsQ0FBQzs7Ozs7SUFFRCxVQUFVLENBQUMsR0FBUTtRQUNqQixJQUFJLEdBQUcsSUFBSSxHQUFHLElBQUksRUFBRSxFQUFFO1lBQ3BCLElBQUksQ0FBQyxJQUFJLEdBQUcsSUFBSSxDQUFDLE1BQU0sQ0FBQywwQkFBMEIsQ0FBQyxHQUFHLEVBQUUsSUFBSSxDQUFDLFVBQVUsQ0FBQyxDQUFDO1NBQzFFO2FBQ0k7WUFDSCxJQUFJLENBQUMsSUFBSSxHQUFHLElBQUksQ0FBQztTQUNsQjtJQUNILENBQUM7Ozs7O0lBRUQsZ0JBQWdCLENBQUMsRUFBTztRQUN0QixJQUFJLENBQUMsZ0JBQWdCLEdBQUcsRUFBRSxDQUFDO0lBQzdCLENBQUM7Ozs7O0lBRUQsaUJBQWlCLENBQUMsRUFBTztRQUN2QixJQUFJLENBQUMsU0FBUyxHQUFHLEVBQUUsQ0FBQztJQUN0QixDQUFDOzs7OztJQUVELGdCQUFnQixDQUFDLEtBQUs7UUFDcEIsSUFBSSxDQUFDLFFBQVEsR0FBRyxLQUFLLENBQUM7SUFDeEIsQ0FBQzs7O1lBekpGLFNBQVMsU0FBQztnQkFDVCxRQUFRLEVBQUUsdUJBQXVCO2dCQUNqQyxtV0FBMEM7Z0JBRTFDLFNBQVMsRUFBRSxDQUFDO3dCQUNWLE9BQU8sRUFBRSxpQkFBaUI7d0JBQzFCLFdBQVcsRUFBRSxVQUFVOzs7d0JBQUMsR0FBRyxFQUFFLENBQUMsbUJBQW1CLEVBQUM7d0JBQ2xELEtBQUssRUFBRSxJQUFJO3FCQUNaLENBQUM7O2FBQ0g7Ozs7WUFyQlEseUJBQXlCO1lBS3pCLGNBQWM7WUFEZCxRQUFRO1lBR1IsbUJBQW1CO1lBRG5CLE1BQU07Ozt1QkFrQlosS0FBSzttQkFDTCxLQUFLOytCQUNMLEtBQUs7d0JBQ0wsS0FBSztrQkFDTCxLQUFLO2tCQUNMLEtBQUs7b0JBQ0wsS0FBSztzQkFDTCxLQUFLO3VCQUNMLEtBQUs7bUJBQ0wsS0FBSzttQkFDTCxLQUFLOzRCQUNMLEtBQUs7NkJBQ0wsS0FBSztnQ0FDTCxNQUFNO3lCQUNOLE1BQU07bUJBRU4sS0FBSztxQkErQkwsS0FBSzs7OztJQS9DTix1Q0FBMEI7O0lBQzFCLG1DQUF3Qjs7SUFDeEIsK0NBQWtDOztJQUNsQyx3Q0FBZ0M7O0lBQ2hDLGtDQUFtQjs7SUFDbkIsa0NBQW1COztJQUNuQixvQ0FBb0I7O0lBQ3BCLHNDQUFzQjs7SUFDdEIsdUNBQTJCOztJQUMzQixtQ0FBNkI7O0lBQzdCLG1DQUFtQjs7SUFDbkIsNENBQStCOztJQUMvQiw2Q0FBZ0M7O0lBQ2hDLGdEQUF5RDs7SUFDekQseUNBQWtEOztJQXlDbEQsdUNBQXNCOztJQUN0QixvQ0FBYzs7SUFDZCxzQ0FBZ0I7O0lBQ2hCLHlDQUFtQjs7SUFDbkIsaURBQXlCOztJQUN6QiwwQ0FBb0I7O0lBQ3BCLG9EQUErQjs7SUFFL0Isd0NBQXlDOztJQUN6QywrQ0FFQzs7Ozs7SUFFVyxxQ0FBeUM7Ozs7O0lBQUUsNkNBQXNDOzs7OztJQUFFLHVDQUEwQjs7Ozs7SUFFdkgsbURBQWlEOzs7OztJQUFFLHFDQUF1QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLy4uLy4uL3NlcnZpY2VzL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIGZvcndhcmRSZWYsIE91dHB1dCwgRXZlbnRFbWl0dGVyIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IENvbnRyb2xWYWx1ZUFjY2Vzc29yLCBOR19WQUxVRV9BQ0NFU1NPUiB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgQmFzZUNvbXBvbmVudCB9IGZyb20gJy4uL2Jhc2Vjb21wb25lbnQnO1xyXG5pbXBvcnQgeyBEYXRlUGlwZSB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbic7XHJcbmltcG9ydCB7IE1lc3NhZ2VTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi9zZXJ2aWNlcy90b2FzdGVyL21lc3NhZ2Uuc2VydmljZSc7XHJcbmltcG9ydCB7IEhlbHBlciB9IGZyb20gJy4vLi4vLi4vaGVscGVycy9kYXRlL2hlbHBlcic7XHJcbmltcG9ydCB7IExvY2FsU3RvcmFnZVNlcnZpY2UgfSBmcm9tICdhbmd1bGFyLTItbG9jYWwtc3RvcmFnZSc7XHJcbmltcG9ydCAqIGFzIG1vbWVudF8gZnJvbSAnbW9tZW50JztcclxuY29uc3QgbW9tZW50ID0gbW9tZW50XztcclxuXHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1jbGFpbXMtZGF0ZXBpY2tlcicsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL2RhdGVwaWNrZXIuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2RhdGVwaWNrZXIuY29tcG9uZW50LnNjc3MnXSxcclxuICBwcm92aWRlcnM6IFt7XHJcbiAgICBwcm92aWRlOiBOR19WQUxVRV9BQ0NFU1NPUixcclxuICAgIHVzZUV4aXN0aW5nOiBmb3J3YXJkUmVmKCgpID0+IERhdGVwaWNrZXJDb21wb25lbnQpLFxyXG4gICAgbXVsdGk6IHRydWVcclxuICB9XVxyXG59KVxyXG5cclxuZXhwb3J0IGNsYXNzIERhdGVwaWNrZXJDb21wb25lbnQgZXh0ZW5kcyBCYXNlQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0LCBDb250cm9sVmFsdWVBY2Nlc3NvciB7XHJcbiAgQElucHV0KCkgZGlzYWJsZWQgPSBmYWxzZTtcclxuICBASW5wdXQoKSB2aWV3ID0gJ21vbnRoJztcclxuICBASW5wdXQoKSBzZWxldGlvbmRpc2FibGVkID0gZmFsc2U7XHJcbiAgQElucHV0KCkgc3RhcnREYXRlID0gbmV3IERhdGUoKTtcclxuICBASW5wdXQoKSBtaW46IERhdGU7XHJcbiAgQElucHV0KCkgbWF4OiBEYXRlO1xyXG4gIEBJbnB1dCgpIGxhYmVsID0gJyc7XHJcbiAgQElucHV0KCkgaWNvblNyYyA9ICcnO1xyXG4gIEBJbnB1dCgpIHJlcXVpcmVkOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIHNpemUgPSAnZmlsbFBhcmVudCc7XHJcbiAgQElucHV0KCkgbmFtZSA9ICcnO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVSaXBwbGUgPSBmYWxzZTtcclxuICBASW5wdXQoKSBhcmlhbGFiZWxsZWRieTogc3RyaW5nO1xyXG4gIEBPdXRwdXQoKSBkZWZhdWx0RGF0ZUNoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8c3RyaW5nPigpO1xyXG4gIEBPdXRwdXQoKSBkYXRlT25CbHVyID0gbmV3IEV2ZW50RW1pdHRlcjxzdHJpbmc+KCk7XHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IERhdGUoKSB7XHJcbiAgICByZXR1cm4gdGhpcy51c2VyRGF0ZTtcclxuICB9XHJcbiAgc2V0IERhdGUodmFsOiBzdHJpbmcpIHtcclxuICAgIGlmICh2YWwgJiYgdmFsICE9ICcnKSB7XHJcbiAgICAgIHRoaXMudmFsdWUgPSB0aGlzLmhlbHBlci5kYXRlTG9zdEZvY3VzKHZhbCwgdGhpcy51c2VyRm9ybWF0KTsgLy8gXCJNTS9ERC9ZWVlZXCJcclxuICAgICAgaWYgKHRoaXMudmFsdWUgPT0gJycpIHtcclxuICAgICAgICB0aGlzLnVzZXJEYXRlID0gJyc7XHJcbiAgICAgICAgICB0aGlzLnZhbHVlID0gbnVsbDtcclxuICAgICAgfVxyXG5cclxuICAgICAgbGV0IHVzdERhdGUgPSAnJztcclxuICAgICAgaWYgKHRoaXMudmFsdWUgJiYgdGhpcy52YWx1ZSAhPSBudWxsKSB7XHJcbiAgICAgICAgaWYgKHRoaXMudXNlckZvcm1hdCA9PSAnZGQvTU0veXl5eScgfHwgdGhpcy51c2VyRm9ybWF0ID09IFwiZGQtTU0teXl5eVwiIHx8IHRoaXMudXNlckZvcm1hdCA9PSAnZGQuTU0ueXl5eScpIHtcclxuICAgICAgICAgIHVzdERhdGUgPSB0aGlzLmhlbHBlci5jb252ZXJ0RGF0ZVRvVXNlckZvcm1hdFN0cmluZyh0aGlzLnZhbHVlKTtcclxuICAgICAgICB9XHJcbiAgICAgICAgZWxzZSB7XHJcbiAgICAgICAgICB1c3REYXRlID0gdGhpcy5oZWxwZXIuY29udmVydERhdGVUb1VzZXJGb3JtYXQobmV3IERhdGUodGhpcy52YWx1ZSkpO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICB0aGlzLnVzZXJEYXRlID0gdXN0RGF0ZTsgLy8gXCJwbGFpblwiXHJcbiAgICAgIC8vdGhpcy5kZWZhdWx0RGF0ZUNoYW5nZS5lbWl0KHVzdERhdGUpO1xyXG4gICAgICAvL3RoaXMuZGF0ZU9uQmx1ci5lbWl0KHVzdERhdGUpO1xyXG4gICAgfVxyXG4gICAgZWxzZSB7XHJcbiAgICAgIHRoaXMudmFsdWUgPSBudWxsO1xyXG4gICAgICB0aGlzLnVzZXJEYXRlID0gJyc7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCBmb3JtYXQoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5fZm9ybWF0O1xyXG4gIH1cclxuICBzZXQgZm9ybWF0KHZhbCkge1xyXG4gICAgdGhpcy5fZm9ybWF0ID0gdmFsO1xyXG4gIH1cclxuXHJcbiAgdXNlckRhdGU6IHN0cmluZyA9ICcnO1xyXG4gIHZhbHVlOiBzdHJpbmc7XHJcbiAgX2Zvcm1hdDogc3RyaW5nO1xyXG4gIHVzZXJGb3JtYXQ6IHN0cmluZztcclxuICBzeXN0ZW1PdmVycmlkZURhdGU6IERhdGU7XHJcbiAgdXNlckN1bHR1cmU6IHN0cmluZztcclxuICB1c2VySWdub3JlU3NuQ2hlY2tpbmc6IGJvb2xlYW47XHJcblxyXG4gIHB1YmxpYyBvblRvdWNoZWQ6ICgpID0+IHZvaWQgPSAoKSA9PiB7IH07XHJcbiAgb25DaGFuZ2VSZWdpc3RlciA9ICh2YWwpID0+IHtcclxuXHJcbiAgfVxyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGNvbmZpZzogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSwgcHJpdmF0ZSBtZXNzYWdlU2VydmljZTogTWVzc2FnZVNlcnZpY2UsIHByaXZhdGUgZGF0ZVBpcGU6IERhdGVQaXBlLFxyXG5cclxuICAgIHByaXZhdGUgX2xvY2FsU3RvcmFnZVNlcnZpY2U6IExvY2FsU3RvcmFnZVNlcnZpY2UsIHByaXZhdGUgaGVscGVyIDogSGVscGVyKSB7XHJcbiAgICBzdXBlcigpO1xyXG4gICAgY29uc3QgY3VycmVudFllYXIgPSBuZXcgRGF0ZSgpLmdldEZ1bGxZZWFyKCk7XHJcbiAgICB0aGlzLm1pbiA9IG5ldyBEYXRlKDE5MDAsIDAsIDEpO1xyXG4gICAgdGhpcy5tYXggPSBuZXcgRGF0ZShjdXJyZW50WWVhciArIDEwMCwgMTEsIDMxKVxyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLnVzZXJGb3JtYXQgPSAodGhpcy5fZm9ybWF0ICYmIHRoaXMuX2Zvcm1hdCAhPSAnJykgPyB0aGlzLl9mb3JtYXQgOiAnTU0vZGQveXl5eSc7XHJcbiAgICAvL3RoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UuU2V0dGluZ3MudXNlcmxvY2FsWydkYXRlRm9ybWF0J107XHJcbiAgICB0aGlzLl9mb3JtYXQgPSB0aGlzLnVzZXJGb3JtYXQ7XHJcbiAgICAvL3RoaXMudXNlcklnbm9yZVNzbkNoZWNraW5nID0gdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5TZXR0aW5ncy51c2VybG9jYWxbJ2lnbm9yZVNTTkNoZWNraW5nJ107XHJcbiAgICAvL3RoaXMudXNlckN1bHR1cmUgPSB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlNldHRpbmdzLnVzZXJsb2NhbFsnY3VsdHVyZSddO1xyXG5cclxuICB9XHJcblxyXG4gIG9uS2V5UHJlc3MoJGV2ZW50KSB7XHJcbiAgICB2YXIga2V5Q29kZSA9ICRldmVudC5rZXlDb2RlIHx8ICRldmVudC5jaGFyQ29kZTtcclxuICAgIHZhciB2YWx1ZSA9IFN0cmluZy5mcm9tQ2hhckNvZGUoa2V5Q29kZSk7XHJcbiAgICBpZiAoISRldmVudC5jdHJsS2V5ICYmICF2YWx1ZS5tYXRjaCgvXlswLTlcXC9dKyQvKSAmJiBrZXlDb2RlICE9IDkgJiYga2V5Q29kZSAhPSAzNyAmJlxyXG4gICAgICBrZXlDb2RlICE9IDM5ICYmIGtleUNvZGUgIT0gOCAmJiBrZXlDb2RlICE9IDQ2ICYmIGtleUNvZGUgIT0gMzUgJiYga2V5Q29kZSAhPSAzNikge1xyXG4gICAgICAkZXZlbnQucHJldmVudERlZmF1bHQoKTtcclxuICAgIH1cclxuICB9XHJcbiAgb25CbHVySGFuZGxlcihldmVudCkge1xyXG4gICAgaWYgKGV2ZW50ICE9ICcnICYmIGV2ZW50ICE9IG51bGwpIHtcclxuICAgICAgdGhpcy5EYXRlID0gZXZlbnQ7XHJcbiAgICB9XHJcbiAgICBlbHNlIHtcclxuICAgICAgdGhpcy5EYXRlID0gJyc7XHJcbiAgICB9XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIodGhpcy5EYXRlKTtcclxuICB9XHJcbiAgb25DaGFuZ2UoZXZlbnQ6IGFueSkge1xyXG4gICAgaWYgKGV2ZW50LmRhdGVWYWx1ZSBpbnN0YW5jZW9mIERhdGUpIHtcclxuICAgICAgdGhpcy5EYXRlID0gdGhpcy5kYXRlUGlwZS50cmFuc2Zvcm0oZXZlbnQuZGF0ZVZhbHVlLCB0aGlzLnVzZXJGb3JtYXQpO1xyXG4gICAgfVxyXG5cclxuICAgIGVsc2UgaWYgKGV2ZW50LnN0cmluZ1ZhbHVlLmxlbmd0aCA+IDEwKSB7XHJcbiAgICAgIHRoaXMuRGF0ZSA9IGV2ZW50LnN0cmluZ1ZhbHVlLnN1YnN0cmluZygwLCAxMCk7XHJcbiAgICB9XHJcbiAgICBlbHNlIGlmIChldmVudC5zdHJpbmdWYWx1ZS5sZW5ndGggPT0gMCkge1xyXG4gICAgICB0aGlzLkRhdGUgPSAnJztcclxuICAgIH1cclxuICAgIGVsc2Uge1xyXG4gICAgICB0aGlzLnZhbHVlID0gZXZlbnQuc3RyaW5nVmFsdWU7XHJcbiAgICAgIHRoaXMub25DaGFuZ2VSZWdpc3Rlcih0aGlzLkRhdGUpO1xyXG4gICAgICByZXR1cm4gZmFsc2U7XHJcbiAgICB9XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIodGhpcy5EYXRlKTtcclxuICB9XHJcblxyXG4gIHdyaXRlVmFsdWUodmFsOiBhbnkpOiB2b2lkIHtcclxuICAgIGlmICh2YWwgJiYgdmFsICE9ICcnKSB7XHJcbiAgICAgIHRoaXMuRGF0ZSA9IHRoaXMuaGVscGVyLmNvbnZlcnREYXRlVG9Db250cm9sRm9ybWF0KHZhbCwgdGhpcy51c2VyRm9ybWF0KTtcclxuICAgIH1cclxuICAgIGVsc2Uge1xyXG4gICAgICB0aGlzLkRhdGUgPSBudWxsO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPbkNoYW5nZShmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIgPSBmbjtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25Ub3VjaGVkKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25Ub3VjaGVkID0gZm47XHJcbiAgfVxyXG5cclxuICBzZXREaXNhYmxlZFN0YXRlKHZhbHVlKTogdm9pZCB7XHJcbiAgICB0aGlzLmRpc2FibGVkID0gdmFsdWU7XHJcbiAgfVxyXG59XHJcbiJdfQ==