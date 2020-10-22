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
                    template: "<dxc-date  [format]='_format' [iconSrc]=\"iconSrc\" [name]=\"name\"\r\n[disabled]=\"disabled\" [required]=\"required\" \u00A0[disableRipple]=\"disableRipple\"\r\n[label]=\"label\" \r\n(keypress)=\"onKeyPress($event)\" [size]=\"size\" [value]='value'\r\n(onBlur)=\"onBlurHandler($event)\"\r\n(onInputChange)=\"onChange($event)\">\r\n</dxc-date>",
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZGF0ZXBpY2tlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2RhdGVwaWNrZXIvZGF0ZXBpY2tlci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7O0FBQUEsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0scURBQXFELENBQUM7QUFDaEcsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQUUsVUFBVSxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDM0YsT0FBTyxFQUF3QixpQkFBaUIsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ3pFLE9BQU8sRUFBRSxhQUFhLEVBQUUsTUFBTSxrQkFBa0IsQ0FBQztBQUNqRCxPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0saUJBQWlCLENBQUM7QUFDM0MsT0FBTyxFQUFFLGNBQWMsRUFBRSxNQUFNLDBDQUEwQyxDQUFDO0FBQzFFLE9BQU8sRUFBRSxNQUFNLEVBQUUsTUFBTSw2QkFBNkIsQ0FBQztBQUNyRCxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSx5QkFBeUIsQ0FBQztBQUM5RCxPQUFPLEtBQUssT0FBTyxNQUFNLFFBQVEsQ0FBQzs7SUFDNUIsTUFBTSxHQUFHLE9BQU87QUFHdEI7SUFXeUMsK0NBQWE7SUFxRXBELDZCQUFvQixNQUFpQyxFQUFVLGNBQThCLEVBQVUsUUFBa0IsRUFFL0csb0JBQXlDLEVBQVUsTUFBZTtRQUY1RSxZQUdFLGlCQUFPLFNBSVI7UUFQbUIsWUFBTSxHQUFOLE1BQU0sQ0FBMkI7UUFBVSxvQkFBYyxHQUFkLGNBQWMsQ0FBZ0I7UUFBVSxjQUFRLEdBQVIsUUFBUSxDQUFVO1FBRS9HLDBCQUFvQixHQUFwQixvQkFBb0IsQ0FBcUI7UUFBVSxZQUFNLEdBQU4sTUFBTSxDQUFTO1FBdEVuRSxjQUFRLEdBQUcsS0FBSyxDQUFDO1FBQ2pCLFVBQUksR0FBRyxPQUFPLENBQUM7UUFDZixzQkFBZ0IsR0FBRyxLQUFLLENBQUM7UUFDekIsZUFBUyxHQUFHLElBQUksSUFBSSxFQUFFLENBQUM7UUFHdkIsV0FBSyxHQUFHLEVBQUUsQ0FBQztRQUNYLGFBQU8sR0FBRyxFQUFFLENBQUM7UUFFYixVQUFJLEdBQUcsWUFBWSxDQUFDO1FBQ3BCLFVBQUksR0FBRyxFQUFFLENBQUM7UUFDVixtQkFBYSxHQUFHLEtBQUssQ0FBQztRQUVyQix1QkFBaUIsR0FBRyxJQUFJLFlBQVksRUFBVSxDQUFDO1FBQy9DLGdCQUFVLEdBQUcsSUFBSSxZQUFZLEVBQVUsQ0FBQztRQXlDbEQsY0FBUSxHQUFXLEVBQUUsQ0FBQztRQVFmLGVBQVM7OztRQUFlLGNBQVEsQ0FBQyxFQUFDO1FBQ3pDLHNCQUFnQjs7OztRQUFHLFVBQUMsR0FBRztRQUV2QixDQUFDLEVBQUE7O1lBTU8sV0FBVyxHQUFHLElBQUksSUFBSSxFQUFFLENBQUMsV0FBVyxFQUFFO1FBQzVDLEtBQUksQ0FBQyxHQUFHLEdBQUcsSUFBSSxJQUFJLENBQUMsSUFBSSxFQUFFLENBQUMsRUFBRSxDQUFDLENBQUMsQ0FBQztRQUNoQyxLQUFJLENBQUMsR0FBRyxHQUFHLElBQUksSUFBSSxDQUFDLFdBQVcsR0FBRyxHQUFHLEVBQUUsRUFBRSxFQUFFLEVBQUUsQ0FBQyxDQUFBOztJQUNoRCxDQUFDO0lBM0RELHNCQUNJLHFDQUFJOzs7O1FBRFI7WUFFRSxPQUFPLElBQUksQ0FBQyxRQUFRLENBQUM7UUFDdkIsQ0FBQzs7Ozs7UUFDRCxVQUFTLEdBQVc7WUFDbEIsSUFBSSxHQUFHLElBQUksR0FBRyxJQUFJLEVBQUUsRUFBRTtnQkFDcEIsSUFBSSxDQUFDLEtBQUssR0FBRyxJQUFJLENBQUMsTUFBTSxDQUFDLGFBQWEsQ0FBQyxHQUFHLEVBQUUsSUFBSSxDQUFDLFVBQVUsQ0FBQyxDQUFDLENBQUMsZUFBZTtnQkFDN0UsSUFBSSxJQUFJLENBQUMsS0FBSyxJQUFJLEVBQUUsRUFBRTtvQkFDcEIsSUFBSSxDQUFDLFFBQVEsR0FBRyxFQUFFLENBQUM7b0JBQ2pCLElBQUksQ0FBQyxLQUFLLEdBQUcsSUFBSSxDQUFDO2lCQUNyQjs7b0JBRUcsT0FBTyxHQUFHLEVBQUU7Z0JBQ2hCLElBQUksSUFBSSxDQUFDLEtBQUssSUFBSSxJQUFJLENBQUMsS0FBSyxJQUFJLElBQUksRUFBRTtvQkFDcEMsSUFBSSxJQUFJLENBQUMsVUFBVSxJQUFJLFlBQVksSUFBSSxJQUFJLENBQUMsVUFBVSxJQUFJLFlBQVksSUFBSSxJQUFJLENBQUMsVUFBVSxJQUFJLFlBQVksRUFBRTt3QkFDekcsT0FBTyxHQUFHLElBQUksQ0FBQyxNQUFNLENBQUMsNkJBQTZCLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxDQUFDO3FCQUNqRTt5QkFDSTt3QkFDSCxPQUFPLEdBQUcsSUFBSSxDQUFDLE1BQU0sQ0FBQyx1QkFBdUIsQ0FBQyxJQUFJLElBQUksQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLENBQUMsQ0FBQztxQkFDckU7aUJBQ0Y7Z0JBQ0QsSUFBSSxDQUFDLFFBQVEsR0FBRyxPQUFPLENBQUMsQ0FBQyxVQUFVO2dCQUNuQyx1Q0FBdUM7Z0JBQ3ZDLGdDQUFnQzthQUNqQztpQkFDSTtnQkFDSCxJQUFJLENBQUMsS0FBSyxHQUFHLElBQUksQ0FBQztnQkFDbEIsSUFBSSxDQUFDLFFBQVEsR0FBRyxFQUFFLENBQUM7YUFDcEI7UUFDSCxDQUFDOzs7T0ExQkE7SUE0QkQsc0JBQ0ksdUNBQU07Ozs7UUFEVjtZQUVFLE9BQU8sSUFBSSxDQUFDLE9BQU8sQ0FBQztRQUN0QixDQUFDOzs7OztRQUNELFVBQVcsR0FBRztZQUNaLElBQUksQ0FBQyxPQUFPLEdBQUcsR0FBRyxDQUFDO1FBQ3JCLENBQUM7OztPQUhBOzs7O0lBMkJELHNDQUFROzs7SUFBUjtRQUNFLElBQUksQ0FBQyxVQUFVLEdBQUcsQ0FBQyxJQUFJLENBQUMsT0FBTyxJQUFJLElBQUksQ0FBQyxPQUFPLElBQUksRUFBRSxDQUFDLENBQUMsQ0FBQyxDQUFDLElBQUksQ0FBQyxPQUFPLENBQUMsQ0FBQyxDQUFDLFlBQVksQ0FBQztRQUNyRiw2REFBNkQ7UUFDN0QsSUFBSSxDQUFDLE9BQU8sR0FBRyxJQUFJLENBQUMsVUFBVSxDQUFDO1FBQy9CLGlHQUFpRztRQUNqRyw2RUFBNkU7SUFFL0UsQ0FBQzs7Ozs7SUFFRCx3Q0FBVTs7OztJQUFWLFVBQVcsTUFBTTs7WUFDWCxPQUFPLEdBQUcsTUFBTSxDQUFDLE9BQU8sSUFBSSxNQUFNLENBQUMsUUFBUTs7WUFDM0MsS0FBSyxHQUFHLE1BQU0sQ0FBQyxZQUFZLENBQUMsT0FBTyxDQUFDO1FBQ3hDLElBQUksQ0FBQyxNQUFNLENBQUMsT0FBTyxJQUFJLENBQUMsS0FBSyxDQUFDLEtBQUssQ0FBQyxZQUFZLENBQUMsSUFBSSxPQUFPLElBQUksQ0FBQyxJQUFJLE9BQU8sSUFBSSxFQUFFO1lBQ2hGLE9BQU8sSUFBSSxFQUFFLElBQUksT0FBTyxJQUFJLENBQUMsSUFBSSxPQUFPLElBQUksRUFBRSxJQUFJLE9BQU8sSUFBSSxFQUFFLElBQUksT0FBTyxJQUFJLEVBQUUsRUFBRTtZQUNsRixNQUFNLENBQUMsY0FBYyxFQUFFLENBQUM7U0FDekI7SUFDSCxDQUFDOzs7OztJQUNELDJDQUFhOzs7O0lBQWIsVUFBYyxLQUFLO1FBQ2pCLElBQUksS0FBSyxJQUFJLEVBQUUsSUFBSSxLQUFLLElBQUksSUFBSSxFQUFFO1lBQ2hDLElBQUksQ0FBQyxJQUFJLEdBQUcsS0FBSyxDQUFDO1NBQ25CO2FBQ0k7WUFDSCxJQUFJLENBQUMsSUFBSSxHQUFHLEVBQUUsQ0FBQztTQUNoQjtRQUNELElBQUksQ0FBQyxnQkFBZ0IsQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLENBQUM7SUFDbkMsQ0FBQzs7Ozs7SUFDRCxzQ0FBUTs7OztJQUFSLFVBQVMsS0FBVTtRQUNqQixJQUFJLEtBQUssQ0FBQyxTQUFTLFlBQVksSUFBSSxFQUFFO1lBQ25DLElBQUksQ0FBQyxJQUFJLEdBQUcsSUFBSSxDQUFDLFFBQVEsQ0FBQyxTQUFTLENBQUMsS0FBSyxDQUFDLFNBQVMsRUFBRSxJQUFJLENBQUMsVUFBVSxDQUFDLENBQUM7U0FDdkU7YUFFSSxJQUFJLEtBQUssQ0FBQyxXQUFXLENBQUMsTUFBTSxHQUFHLEVBQUUsRUFBRTtZQUN0QyxJQUFJLENBQUMsSUFBSSxHQUFHLEtBQUssQ0FBQyxXQUFXLENBQUMsU0FBUyxDQUFDLENBQUMsRUFBRSxFQUFFLENBQUMsQ0FBQztTQUNoRDthQUNJLElBQUksS0FBSyxDQUFDLFdBQVcsQ0FBQyxNQUFNLElBQUksQ0FBQyxFQUFFO1lBQ3RDLElBQUksQ0FBQyxJQUFJLEdBQUcsRUFBRSxDQUFDO1NBQ2hCO2FBQ0k7WUFDSCxJQUFJLENBQUMsS0FBSyxHQUFHLEtBQUssQ0FBQyxXQUFXLENBQUM7WUFDL0IsSUFBSSxDQUFDLGdCQUFnQixDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsQ0FBQztZQUNqQyxPQUFPLEtBQUssQ0FBQztTQUNkO1FBQ0QsSUFBSSxDQUFDLGdCQUFnQixDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsQ0FBQztJQUNuQyxDQUFDOzs7OztJQUVELHdDQUFVOzs7O0lBQVYsVUFBVyxHQUFRO1FBQ2pCLElBQUksR0FBRyxJQUFJLEdBQUcsSUFBSSxFQUFFLEVBQUU7WUFDcEIsSUFBSSxDQUFDLElBQUksR0FBRyxJQUFJLENBQUMsTUFBTSxDQUFDLDBCQUEwQixDQUFDLEdBQUcsRUFBRSxJQUFJLENBQUMsVUFBVSxDQUFDLENBQUM7U0FDMUU7YUFDSTtZQUNILElBQUksQ0FBQyxJQUFJLEdBQUcsSUFBSSxDQUFDO1NBQ2xCO0lBQ0gsQ0FBQzs7Ozs7SUFFRCw4Q0FBZ0I7Ozs7SUFBaEIsVUFBaUIsRUFBTztRQUN0QixJQUFJLENBQUMsZ0JBQWdCLEdBQUcsRUFBRSxDQUFDO0lBQzdCLENBQUM7Ozs7O0lBRUQsK0NBQWlCOzs7O0lBQWpCLFVBQWtCLEVBQU87UUFDdkIsSUFBSSxDQUFDLFNBQVMsR0FBRyxFQUFFLENBQUM7SUFDdEIsQ0FBQzs7Ozs7SUFFRCw4Q0FBZ0I7Ozs7SUFBaEIsVUFBaUIsS0FBSztRQUNwQixJQUFJLENBQUMsUUFBUSxHQUFHLEtBQUssQ0FBQztJQUN4QixDQUFDOztnQkF6SkYsU0FBUyxTQUFDO29CQUNULFFBQVEsRUFBRSx1QkFBdUI7b0JBQ2pDLG1XQUEwQztvQkFFMUMsU0FBUyxFQUFFLENBQUM7NEJBQ1YsT0FBTyxFQUFFLGlCQUFpQjs0QkFDMUIsV0FBVyxFQUFFLFVBQVU7Ozs0QkFBQyxjQUFNLE9BQUEsbUJBQW1CLEVBQW5CLENBQW1CLEVBQUM7NEJBQ2xELEtBQUssRUFBRSxJQUFJO3lCQUNaLENBQUM7O2lCQUNIOzs7O2dCQXJCUSx5QkFBeUI7Z0JBS3pCLGNBQWM7Z0JBRGQsUUFBUTtnQkFHUixtQkFBbUI7Z0JBRG5CLE1BQU07OzsyQkFrQlosS0FBSzt1QkFDTCxLQUFLO21DQUNMLEtBQUs7NEJBQ0wsS0FBSztzQkFDTCxLQUFLO3NCQUNMLEtBQUs7d0JBQ0wsS0FBSzswQkFDTCxLQUFLOzJCQUNMLEtBQUs7dUJBQ0wsS0FBSzt1QkFDTCxLQUFLO2dDQUNMLEtBQUs7aUNBQ0wsS0FBSztvQ0FDTCxNQUFNOzZCQUNOLE1BQU07dUJBRU4sS0FBSzt5QkErQkwsS0FBSzs7SUErRlIsMEJBQUM7Q0FBQSxBQTFKRCxDQVd5QyxhQUFhLEdBK0lyRDtTQS9JWSxtQkFBbUI7OztJQUM5Qix1Q0FBMEI7O0lBQzFCLG1DQUF3Qjs7SUFDeEIsK0NBQWtDOztJQUNsQyx3Q0FBZ0M7O0lBQ2hDLGtDQUFtQjs7SUFDbkIsa0NBQW1COztJQUNuQixvQ0FBb0I7O0lBQ3BCLHNDQUFzQjs7SUFDdEIsdUNBQTJCOztJQUMzQixtQ0FBNkI7O0lBQzdCLG1DQUFtQjs7SUFDbkIsNENBQStCOztJQUMvQiw2Q0FBZ0M7O0lBQ2hDLGdEQUF5RDs7SUFDekQseUNBQWtEOztJQXlDbEQsdUNBQXNCOztJQUN0QixvQ0FBYzs7SUFDZCxzQ0FBZ0I7O0lBQ2hCLHlDQUFtQjs7SUFDbkIsaURBQXlCOztJQUN6QiwwQ0FBb0I7O0lBQ3BCLG9EQUErQjs7SUFFL0Isd0NBQXlDOztJQUN6QywrQ0FFQzs7Ozs7SUFFVyxxQ0FBeUM7Ozs7O0lBQUUsNkNBQXNDOzs7OztJQUFFLHVDQUEwQjs7Ozs7SUFFdkgsbURBQWlEOzs7OztJQUFFLHFDQUF1QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLy4uLy4uL3NlcnZpY2VzL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIGZvcndhcmRSZWYsIE91dHB1dCwgRXZlbnRFbWl0dGVyIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IENvbnRyb2xWYWx1ZUFjY2Vzc29yLCBOR19WQUxVRV9BQ0NFU1NPUiB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgQmFzZUNvbXBvbmVudCB9IGZyb20gJy4uL2Jhc2Vjb21wb25lbnQnO1xyXG5pbXBvcnQgeyBEYXRlUGlwZSB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbic7XHJcbmltcG9ydCB7IE1lc3NhZ2VTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi9zZXJ2aWNlcy90b2FzdGVyL21lc3NhZ2Uuc2VydmljZSc7XHJcbmltcG9ydCB7IEhlbHBlciB9IGZyb20gJy4vLi4vLi4vaGVscGVycy9kYXRlL2hlbHBlcic7XHJcbmltcG9ydCB7IExvY2FsU3RvcmFnZVNlcnZpY2UgfSBmcm9tICdhbmd1bGFyLTItbG9jYWwtc3RvcmFnZSc7XHJcbmltcG9ydCAqIGFzIG1vbWVudF8gZnJvbSAnbW9tZW50JztcclxuY29uc3QgbW9tZW50ID0gbW9tZW50XztcclxuXHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1jbGFpbXMtZGF0ZXBpY2tlcicsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL2RhdGVwaWNrZXIuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2RhdGVwaWNrZXIuY29tcG9uZW50LnNjc3MnXSxcclxuICBwcm92aWRlcnM6IFt7XHJcbiAgICBwcm92aWRlOiBOR19WQUxVRV9BQ0NFU1NPUixcclxuICAgIHVzZUV4aXN0aW5nOiBmb3J3YXJkUmVmKCgpID0+IERhdGVwaWNrZXJDb21wb25lbnQpLFxyXG4gICAgbXVsdGk6IHRydWVcclxuICB9XVxyXG59KVxyXG5cclxuZXhwb3J0IGNsYXNzIERhdGVwaWNrZXJDb21wb25lbnQgZXh0ZW5kcyBCYXNlQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0LCBDb250cm9sVmFsdWVBY2Nlc3NvciB7XHJcbiAgQElucHV0KCkgZGlzYWJsZWQgPSBmYWxzZTtcclxuICBASW5wdXQoKSB2aWV3ID0gJ21vbnRoJztcclxuICBASW5wdXQoKSBzZWxldGlvbmRpc2FibGVkID0gZmFsc2U7XHJcbiAgQElucHV0KCkgc3RhcnREYXRlID0gbmV3IERhdGUoKTtcclxuICBASW5wdXQoKSBtaW46IERhdGU7XHJcbiAgQElucHV0KCkgbWF4OiBEYXRlO1xyXG4gIEBJbnB1dCgpIGxhYmVsID0gJyc7XHJcbiAgQElucHV0KCkgaWNvblNyYyA9ICcnO1xyXG4gIEBJbnB1dCgpIHJlcXVpcmVkOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIHNpemUgPSAnZmlsbFBhcmVudCc7XHJcbiAgQElucHV0KCkgbmFtZSA9ICcnO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVSaXBwbGUgPSBmYWxzZTtcclxuICBASW5wdXQoKSBhcmlhbGFiZWxsZWRieTogc3RyaW5nO1xyXG4gIEBPdXRwdXQoKSBkZWZhdWx0RGF0ZUNoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8c3RyaW5nPigpO1xyXG4gIEBPdXRwdXQoKSBkYXRlT25CbHVyID0gbmV3IEV2ZW50RW1pdHRlcjxzdHJpbmc+KCk7XHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IERhdGUoKSB7XHJcbiAgICByZXR1cm4gdGhpcy51c2VyRGF0ZTtcclxuICB9XHJcbiAgc2V0IERhdGUodmFsOiBzdHJpbmcpIHtcclxuICAgIGlmICh2YWwgJiYgdmFsICE9ICcnKSB7XHJcbiAgICAgIHRoaXMudmFsdWUgPSB0aGlzLmhlbHBlci5kYXRlTG9zdEZvY3VzKHZhbCwgdGhpcy51c2VyRm9ybWF0KTsgLy8gXCJNTS9ERC9ZWVlZXCJcclxuICAgICAgaWYgKHRoaXMudmFsdWUgPT0gJycpIHtcclxuICAgICAgICB0aGlzLnVzZXJEYXRlID0gJyc7XHJcbiAgICAgICAgICB0aGlzLnZhbHVlID0gbnVsbDtcclxuICAgICAgfVxyXG5cclxuICAgICAgbGV0IHVzdERhdGUgPSAnJztcclxuICAgICAgaWYgKHRoaXMudmFsdWUgJiYgdGhpcy52YWx1ZSAhPSBudWxsKSB7XHJcbiAgICAgICAgaWYgKHRoaXMudXNlckZvcm1hdCA9PSAnZGQvTU0veXl5eScgfHwgdGhpcy51c2VyRm9ybWF0ID09IFwiZGQtTU0teXl5eVwiIHx8IHRoaXMudXNlckZvcm1hdCA9PSAnZGQuTU0ueXl5eScpIHtcclxuICAgICAgICAgIHVzdERhdGUgPSB0aGlzLmhlbHBlci5jb252ZXJ0RGF0ZVRvVXNlckZvcm1hdFN0cmluZyh0aGlzLnZhbHVlKTtcclxuICAgICAgICB9XHJcbiAgICAgICAgZWxzZSB7XHJcbiAgICAgICAgICB1c3REYXRlID0gdGhpcy5oZWxwZXIuY29udmVydERhdGVUb1VzZXJGb3JtYXQobmV3IERhdGUodGhpcy52YWx1ZSkpO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICB0aGlzLnVzZXJEYXRlID0gdXN0RGF0ZTsgLy8gXCJwbGFpblwiXHJcbiAgICAgIC8vdGhpcy5kZWZhdWx0RGF0ZUNoYW5nZS5lbWl0KHVzdERhdGUpO1xyXG4gICAgICAvL3RoaXMuZGF0ZU9uQmx1ci5lbWl0KHVzdERhdGUpO1xyXG4gICAgfVxyXG4gICAgZWxzZSB7XHJcbiAgICAgIHRoaXMudmFsdWUgPSBudWxsO1xyXG4gICAgICB0aGlzLnVzZXJEYXRlID0gJyc7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCBmb3JtYXQoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5fZm9ybWF0O1xyXG4gIH1cclxuICBzZXQgZm9ybWF0KHZhbCkge1xyXG4gICAgdGhpcy5fZm9ybWF0ID0gdmFsO1xyXG4gIH1cclxuXHJcbiAgdXNlckRhdGU6IHN0cmluZyA9ICcnO1xyXG4gIHZhbHVlOiBzdHJpbmc7XHJcbiAgX2Zvcm1hdDogc3RyaW5nO1xyXG4gIHVzZXJGb3JtYXQ6IHN0cmluZztcclxuICBzeXN0ZW1PdmVycmlkZURhdGU6IERhdGU7XHJcbiAgdXNlckN1bHR1cmU6IHN0cmluZztcclxuICB1c2VySWdub3JlU3NuQ2hlY2tpbmc6IGJvb2xlYW47XHJcblxyXG4gIHB1YmxpYyBvblRvdWNoZWQ6ICgpID0+IHZvaWQgPSAoKSA9PiB7IH07XHJcbiAgb25DaGFuZ2VSZWdpc3RlciA9ICh2YWwpID0+IHtcclxuXHJcbiAgfVxyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGNvbmZpZzogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSwgcHJpdmF0ZSBtZXNzYWdlU2VydmljZTogTWVzc2FnZVNlcnZpY2UsIHByaXZhdGUgZGF0ZVBpcGU6IERhdGVQaXBlLFxyXG5cclxuICAgIHByaXZhdGUgX2xvY2FsU3RvcmFnZVNlcnZpY2U6IExvY2FsU3RvcmFnZVNlcnZpY2UsIHByaXZhdGUgaGVscGVyIDogSGVscGVyKSB7XHJcbiAgICBzdXBlcigpO1xyXG4gICAgY29uc3QgY3VycmVudFllYXIgPSBuZXcgRGF0ZSgpLmdldEZ1bGxZZWFyKCk7XHJcbiAgICB0aGlzLm1pbiA9IG5ldyBEYXRlKDE5MDAsIDAsIDEpO1xyXG4gICAgdGhpcy5tYXggPSBuZXcgRGF0ZShjdXJyZW50WWVhciArIDEwMCwgMTEsIDMxKVxyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLnVzZXJGb3JtYXQgPSAodGhpcy5fZm9ybWF0ICYmIHRoaXMuX2Zvcm1hdCAhPSAnJykgPyB0aGlzLl9mb3JtYXQgOiAnTU0vZGQveXl5eSc7XHJcbiAgICAvL3RoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UuU2V0dGluZ3MudXNlcmxvY2FsWydkYXRlRm9ybWF0J107XHJcbiAgICB0aGlzLl9mb3JtYXQgPSB0aGlzLnVzZXJGb3JtYXQ7XHJcbiAgICAvL3RoaXMudXNlcklnbm9yZVNzbkNoZWNraW5nID0gdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5TZXR0aW5ncy51c2VybG9jYWxbJ2lnbm9yZVNTTkNoZWNraW5nJ107XHJcbiAgICAvL3RoaXMudXNlckN1bHR1cmUgPSB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlNldHRpbmdzLnVzZXJsb2NhbFsnY3VsdHVyZSddO1xyXG5cclxuICB9XHJcblxyXG4gIG9uS2V5UHJlc3MoJGV2ZW50KSB7XHJcbiAgICB2YXIga2V5Q29kZSA9ICRldmVudC5rZXlDb2RlIHx8ICRldmVudC5jaGFyQ29kZTtcclxuICAgIHZhciB2YWx1ZSA9IFN0cmluZy5mcm9tQ2hhckNvZGUoa2V5Q29kZSk7XHJcbiAgICBpZiAoISRldmVudC5jdHJsS2V5ICYmICF2YWx1ZS5tYXRjaCgvXlswLTlcXC9dKyQvKSAmJiBrZXlDb2RlICE9IDkgJiYga2V5Q29kZSAhPSAzNyAmJlxyXG4gICAgICBrZXlDb2RlICE9IDM5ICYmIGtleUNvZGUgIT0gOCAmJiBrZXlDb2RlICE9IDQ2ICYmIGtleUNvZGUgIT0gMzUgJiYga2V5Q29kZSAhPSAzNikge1xyXG4gICAgICAkZXZlbnQucHJldmVudERlZmF1bHQoKTtcclxuICAgIH1cclxuICB9XHJcbiAgb25CbHVySGFuZGxlcihldmVudCkge1xyXG4gICAgaWYgKGV2ZW50ICE9ICcnICYmIGV2ZW50ICE9IG51bGwpIHtcclxuICAgICAgdGhpcy5EYXRlID0gZXZlbnQ7XHJcbiAgICB9XHJcbiAgICBlbHNlIHtcclxuICAgICAgdGhpcy5EYXRlID0gJyc7XHJcbiAgICB9XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIodGhpcy5EYXRlKTtcclxuICB9XHJcbiAgb25DaGFuZ2UoZXZlbnQ6IGFueSkge1xyXG4gICAgaWYgKGV2ZW50LmRhdGVWYWx1ZSBpbnN0YW5jZW9mIERhdGUpIHtcclxuICAgICAgdGhpcy5EYXRlID0gdGhpcy5kYXRlUGlwZS50cmFuc2Zvcm0oZXZlbnQuZGF0ZVZhbHVlLCB0aGlzLnVzZXJGb3JtYXQpO1xyXG4gICAgfVxyXG5cclxuICAgIGVsc2UgaWYgKGV2ZW50LnN0cmluZ1ZhbHVlLmxlbmd0aCA+IDEwKSB7XHJcbiAgICAgIHRoaXMuRGF0ZSA9IGV2ZW50LnN0cmluZ1ZhbHVlLnN1YnN0cmluZygwLCAxMCk7XHJcbiAgICB9XHJcbiAgICBlbHNlIGlmIChldmVudC5zdHJpbmdWYWx1ZS5sZW5ndGggPT0gMCkge1xyXG4gICAgICB0aGlzLkRhdGUgPSAnJztcclxuICAgIH1cclxuICAgIGVsc2Uge1xyXG4gICAgICB0aGlzLnZhbHVlID0gZXZlbnQuc3RyaW5nVmFsdWU7XHJcbiAgICAgIHRoaXMub25DaGFuZ2VSZWdpc3Rlcih0aGlzLkRhdGUpO1xyXG4gICAgICByZXR1cm4gZmFsc2U7XHJcbiAgICB9XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIodGhpcy5EYXRlKTtcclxuICB9XHJcblxyXG4gIHdyaXRlVmFsdWUodmFsOiBhbnkpOiB2b2lkIHtcclxuICAgIGlmICh2YWwgJiYgdmFsICE9ICcnKSB7XHJcbiAgICAgIHRoaXMuRGF0ZSA9IHRoaXMuaGVscGVyLmNvbnZlcnREYXRlVG9Db250cm9sRm9ybWF0KHZhbCwgdGhpcy51c2VyRm9ybWF0KTtcclxuICAgIH1cclxuICAgIGVsc2Uge1xyXG4gICAgICB0aGlzLkRhdGUgPSBudWxsO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPbkNoYW5nZShmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIgPSBmbjtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25Ub3VjaGVkKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25Ub3VjaGVkID0gZm47XHJcbiAgfVxyXG5cclxuICBzZXREaXNhYmxlZFN0YXRlKHZhbHVlKTogdm9pZCB7XHJcbiAgICB0aGlzLmRpc2FibGVkID0gdmFsdWU7XHJcbiAgfVxyXG59XHJcbiJdfQ==