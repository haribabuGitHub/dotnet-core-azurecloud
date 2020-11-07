/**
 * @fileoverview added by tsickle
 * Generated from: lib/helpers/date/helper.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Injectable } from '@angular/core';
import { ConfigurationsetupService } from './../../services/startup/configurationsetup.service';
import { DatePipe } from '@angular/common';
import { MessageService } from './../../services/toaster/message.service';
import { LocalStorageService } from 'angular-2-local-storage';
import * as moment_ from 'moment';
import * as i0 from "@angular/core";
import * as i1 from "../../services/startup/configurationsetup.service";
import * as i2 from "../../services/toaster/message.service";
import * as i3 from "@angular/common";
import * as i4 from "angular-2-local-storage";
/** @type {?} */
var moment = moment_;
var Helper = /** @class */ (function () {
    function Helper(config, messageService, datePipe, _localStorageService, helpe) {
        this.config = config;
        this.messageService = messageService;
        this.datePipe = datePipe;
        this._localStorageService = _localStorageService;
        this.helpe = helpe;
    }
    /**
     * @param {?} date
     * @param {?} userFormat
     * @return {?}
     */
    Helper.prototype.convertDateToControlFormat = /**
     * @param {?} date
     * @param {?} userFormat
     * @return {?}
     */
    function (date, userFormat) {
        /** @type {?} */
        var returnDate;
        if (date && date != '') {
            /** @type {?} */
            var year = date.substring(0, 4);
            /** @type {?} */
            var month = (parseInt(date.substring(4, 6)) - 1).toString();
            /** @type {?} */
            var day = date.substring(6, 8);
            /** @type {?} */
            var dateDbDate = new Date(parseInt(year), parseInt(month), parseInt(day));
            returnDate = this.datePipe.transform(dateDbDate, userFormat);
        }
        return returnDate;
    };
    /**
     * @param {?} dateValue
     * @return {?}
     */
    Helper.prototype.convertDateToUserFormat = /**
     * @param {?} dateValue
     * @return {?}
     */
    function (dateValue) {
        /** @type {?} */
        var returnDate = '';
        if (dateValue && dateValue != null) {
            /** @type {?} */
            var monthYear = dateValue.getMonth() + 1;
            /** @type {?} */
            var month = monthYear < 10 ? '0' + monthYear : monthYear;
            /** @type {?} */
            var day = dateValue.getDate() < 10 ? '0' + dateValue.getDate() : dateValue.getDate();
            /** @type {?} */
            var year = dateValue.getFullYear();
            returnDate = "" + year + month + day;
        }
        return returnDate;
    };
    /**
     * @param {?} dateValue
     * @return {?}
     */
    Helper.prototype.convertDateToUserFormatString = /**
     * @param {?} dateValue
     * @return {?}
     */
    function (dateValue) {
        /** @type {?} */
        var returnDate = '';
        if (dateValue && dateValue != null) {
            /** @type {?} */
            var year = dateValue.substring(6, 10);
            /** @type {?} */
            var month = dateValue.substring(3, 5);
            /** @type {?} */
            var day = dateValue.substring(0, 2);
            return "" + year + month + day;
        }
        return returnDate;
    };
    /**
     * @param {?} dateValue
     * @param {?} userFormat
     * @return {?}
     */
    Helper.prototype.dateLostFocus = /**
     * @param {?} dateValue
     * @param {?} userFormat
     * @return {?}
     */
    function (dateValue, userFormat) {
        /** @type {?} */
        var format = userFormat.replace('YYYY', 'yy').replace('yyyy', 'yy');
        /** @type {?} */
        var format1 = format.substr(0, 2).toUpperCase();
        /** @type {?} */
        var format2 = format.substr(3, 2).toUpperCase();
        /** @type {?} */
        var format3 = format.substr(6, 4).toUpperCase();
        /** @type {?} */
        var sDateSeparator = format.substr(2, 1);
        /** @type {?} */
        var iDayPos = 0;
        /** @type {?} */
        var iMonthPos = 0;
        /** @type {?} */
        var d = new Date(1999, 11, 22);
        /** @type {?} */
        var s = d.toLocaleString();
        /** @type {?} */
        var sRet = '';
        /** @type {?} */
        var sDate = dateValue;
        if (sDate == '') {
            return '';
        }
        if (sDate.length == 4 && sDate.indexOf('/') == -1) {
            sDate = '0' + sDate.substr(0, 1) + '/' + '0' + sDate.substr(1, 1) + '/' + sDate.substr(2, 2);
        }
        else if (sDate.length == 6 && sDate.indexOf('/') == -1) {
            sDate = sDate.substr(0, 2) + '/' + sDate.substr(2, 2) + '/' + sDate.substr(4, 4);
        }
        else if (sDate.length == 8 && sDate.indexOf('/') == -1) {
            if (format1 != 'YY') {
                sDate = sDate.substr(0, 2) + '/' + sDate.substr(2, 2) + '/' + sDate.substr(4, 4);
            }
            else {
                if (format2 == 'MM' || format2 == 'mm')
                    sDate = sDate.substr(0, 4) + '/' + sDate.substr(4, 2) + '/' + sDate.substr(6, 2);
                else
                    sDate = sDate.substr(0, 4) + '/' + sDate.substr(6, 2) + '/' + sDate.substr(4, 2);
            }
        }
        else if (sDate.length == 10 && sDate.indexOf('/') == -1) {
            /** @type {?} */
            var re = new RegExp('\\' + sDateSeparator, 'g');
            /** @type {?} */
            var stringSep = '/';
            sDate = sDate.replace(re, stringSep);
        }
        /** @type {?} */
        var iMonth = 0;
        /** @type {?} */
        var iDay = 0;
        /** @type {?} */
        var iYear = 0;
        /** @type {?} */
        var monthDays = new Array(31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31);
        iDayPos = s.indexOf('22');
        iMonthPos = s.indexOf('11');
        sDateSeparator = '/';
        /** @type {?} */
        var sArr = sDate.split(sDateSeparator);
        /** @type {?} */
        var dArr = new Array();
        if (sArr.length == 3) {
            //Rakhel - Modified for ML - Start
            if (format1.substring(0, 1) === 'D') {
                dArr[1] = new String(parseInt(sArr[0], 10));
                if (format3.substring(0, 1) === 'Y') {
                    // ddmmyy
                    dArr[0] = new String(parseInt(sArr[1], 10));
                    dArr[2] = new String(parseInt(sArr[2], 10));
                }
                else {
                    //ddyymm
                    dArr[0] = new String(parseInt(sArr[2], 10));
                    dArr[2] = new String(parseInt(sArr[1], 10));
                }
            }
            if (format1.substring(0, 1) === 'M') {
                dArr[0] = new String(parseInt(sArr[0], 10));
                if (format3.substring(0, 1) === 'Y') {
                    // mmddyy
                    dArr[1] = new String(parseInt(sArr[1], 10));
                    dArr[2] = new String(parseInt(sArr[2], 10));
                }
                else {
                    //mmyydd
                    dArr[1] = new String(parseInt(sArr[2], 10));
                    dArr[2] = new String(parseInt(sArr[1], 10));
                }
            }
            if (format1.substring(0, 1) === 'Y') {
                dArr[2] = new String(parseInt(sArr[0], 10));
                if (format3.substring(0, 1) === 'M') {
                    // yyddmm
                    dArr[1] = new String(parseInt(sArr[1], 10));
                    dArr[0] = new String(parseInt(sArr[2], 10));
                }
                else {
                    //yymmdd
                    dArr[1] = new String(parseInt(sArr[2], 10));
                    dArr[0] = new String(parseInt(sArr[1], 10));
                }
            }
            dArr[2] = this.Get4DigitYear(dArr[2]);
            /** @type {?} */
            var valid = true;
            if (dArr[0] < 1 || dArr[0] > 12)
                valid = false;
            else if (dArr[1] < 1 || dArr[1] > 31)
                valid = false;
            else if (dArr[2] < 1900 || dArr[2] > 9999)
                valid = false;
            else if ((dArr[0] == 4 || dArr[0] == 6 || dArr[0] == 9 || dArr[0] == 11) && dArr[1] > 30)
                valid = false;
            else if (dArr[0] == 2 && (dArr[2] % 400 == 0 || dArr[2] % 4 == 0) && dArr[2] % 100 != 0 && dArr[1] > 29)
                valid = false;
            else if (dArr[0] == 2 && dArr[2] % 100 == 0 && dArr[1] > 29)
                valid = false;
            if (!valid || (dateValue instanceof Date && dateValue.getFullYear() < 1990)) {
                /** @type {?} */
                var msg = 'Please enter a valid date greater than or equal to ' + this.datePipe.transform(new Date(1900, 0, 1), userFormat);
                this.messageService.Error(msg);
                return '';
            }
            /** @type {?} */
            var inst = Object();
            inst.currentDay = parseInt(dArr[1]);
            inst.currentMonth = parseInt(dArr[0]) - 1;
            inst.currentYear = parseInt(dArr[2]);
            if (isNaN(inst.currentDay) || isNaN(inst.currentMonth) || isNaN(inst.currentYear)) {
                return '';
            }
            if (inst.currentDay < 10) {
                inst.currentDay = '0' + inst.currentDay;
            }
            if (inst.currentMonth < 10) {
                inst.currentMonth = '0' + inst.currentMonth;
            }
            /** @type {?} */
            var newDate = new Date(inst.currentYear, inst.currentMonth, inst.currentDay);
            /** @type {?} */
            var dateStr = this.datePipe.transform(newDate, userFormat);
            return dateStr;
        }
        else {
            return '';
        }
    };
    /**
     * @private
     * @param {?} sInputYear
     * @return {?}
     */
    Helper.prototype.Get4DigitYear = /**
     * @private
     * @param {?} sInputYear
     * @return {?}
     */
    function (sInputYear) {
        /** @type {?} */
        var sGuessedYear = sInputYear;
        /** @type {?} */
        var dCurrentDate = this.getSystemOverrideDate();
        //var dCurrentDate = new Date();
        /** @type {?} */
        var iCurrentYear = dCurrentDate.getFullYear();
        /** @type {?} */
        var sCurrentYear = new String(iCurrentYear);
        if (sInputYear.length == 1) {
            sInputYear = '0' + sInputYear;
        }
        if (sInputYear.length < 3) {
            sGuessedYear = sCurrentYear.substr(0, 4 - sInputYear.length) + sInputYear;
            /** @type {?} */
            var iGuessedYear = parseInt(sGuessedYear);
            if (iGuessedYear - iCurrentYear > 20) {
                iGuessedYear = iGuessedYear - 100;
                sGuessedYear = new String(iGuessedYear);
            }
        }
        return sGuessedYear;
    };
    /**
     * @return {?}
     */
    Helper.prototype.getSystemOverrideDate = /**
     * @return {?}
     */
    function () {
        /** @type {?} */
        var dCurrentDateTime = new Date();
        /** @type {?} */
        var sSystemDate = this._localStorageService.get('systemOverrideDate');
        if (!sSystemDate) {
            return dCurrentDateTime;
        }
        else {
            /** @type {?} */
            var overrideDate = new Date(sSystemDate.toString());
            if (!(overrideDate instanceof Date && overrideDate)) {
                return dCurrentDateTime;
            }
            else {
                /** @type {?} */
                var _dSystemDate = new Date(sSystemDate.toString());
                _dSystemDate.setHours(dCurrentDateTime.getHours());
                _dSystemDate.setMinutes(dCurrentDateTime.getMinutes());
                _dSystemDate.setSeconds(dCurrentDateTime.getSeconds());
                _dSystemDate.setMilliseconds(dCurrentDateTime.getMilliseconds());
                return _dSystemDate;
            }
        }
    };
    Helper.decorators = [
        { type: Injectable, args: [{
                    providedIn: 'root'
                },] }
    ];
    /** @nocollapse */
    Helper.ctorParameters = function () { return [
        { type: ConfigurationsetupService },
        { type: MessageService },
        { type: DatePipe },
        { type: LocalStorageService },
        { type: Helper }
    ]; };
    /** @nocollapse */ Helper.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function Helper_Factory() { return new Helper(i0.ɵɵinject(i1.ConfigurationsetupService), i0.ɵɵinject(i2.MessageService), i0.ɵɵinject(i3.DatePipe), i0.ɵɵinject(i4.LocalStorageService), i0.ɵɵinject(Helper)); }, token: Helper, providedIn: "root" });
    return Helper;
}());
export { Helper };
if (false) {
    /**
     * @type {?}
     * @private
     */
    Helper.prototype.config;
    /**
     * @type {?}
     * @private
     */
    Helper.prototype.messageService;
    /**
     * @type {?}
     * @private
     */
    Helper.prototype.datePipe;
    /**
     * @type {?}
     * @private
     */
    Helper.prototype._localStorageService;
    /**
     * @type {?}
     * @private
     */
    Helper.prototype.helpe;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiaGVscGVyLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvaGVscGVycy9kYXRlL2hlbHBlci50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDM0MsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0scURBQXFELENBQUM7QUFDaEcsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLGlCQUFpQixDQUFDO0FBQzNDLE9BQU8sRUFBRSxjQUFjLEVBQUUsTUFBTSwwQ0FBMEMsQ0FBQztBQUMxRSxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSx5QkFBeUIsQ0FBQztBQUM5RCxPQUFPLEtBQUssT0FBTyxNQUFNLFFBQVEsQ0FBQzs7Ozs7OztJQUM1QixNQUFNLEdBQUcsT0FBTztBQUV0QjtJQUtJLGdCQUFvQixNQUFpQyxFQUFVLGNBQThCLEVBQVUsUUFBa0IsRUFDN0csb0JBQXlDLEVBQVUsS0FBYTtRQUR4RCxXQUFNLEdBQU4sTUFBTSxDQUEyQjtRQUFVLG1CQUFjLEdBQWQsY0FBYyxDQUFnQjtRQUFVLGFBQVEsR0FBUixRQUFRLENBQVU7UUFDN0cseUJBQW9CLEdBQXBCLG9CQUFvQixDQUFxQjtRQUFVLFVBQUssR0FBTCxLQUFLLENBQVE7SUFDMUUsQ0FBQzs7Ozs7O0lBRUksMkNBQTBCOzs7OztJQUFqQyxVQUFrQyxJQUFZLEVBQUUsVUFBa0I7O1lBQzFELFVBQWtCO1FBQ3RCLElBQUksSUFBSSxJQUFJLElBQUksSUFBSSxFQUFFLEVBQUU7O2dCQUNsQixJQUFJLEdBQUcsSUFBSSxDQUFDLFNBQVMsQ0FBQyxDQUFDLEVBQUUsQ0FBQyxDQUFDOztnQkFDM0IsS0FBSyxHQUFHLENBQUMsUUFBUSxDQUFDLElBQUksQ0FBQyxTQUFTLENBQUMsQ0FBQyxFQUFFLENBQUMsQ0FBQyxDQUFDLEdBQUcsQ0FBQyxDQUFDLENBQUMsUUFBUSxFQUFFOztnQkFDdkQsR0FBRyxHQUFHLElBQUksQ0FBQyxTQUFTLENBQUMsQ0FBQyxFQUFFLENBQUMsQ0FBQzs7Z0JBQzFCLFVBQVUsR0FBRyxJQUFJLElBQUksQ0FBQyxRQUFRLENBQUMsSUFBSSxDQUFDLEVBQUUsUUFBUSxDQUFDLEtBQUssQ0FBQyxFQUFFLFFBQVEsQ0FBQyxHQUFHLENBQUMsQ0FBQztZQUN6RSxVQUFVLEdBQUcsSUFBSSxDQUFDLFFBQVEsQ0FBQyxTQUFTLENBQUMsVUFBVSxFQUFFLFVBQVUsQ0FBQyxDQUFDO1NBQzlEO1FBQ0QsT0FBTyxVQUFVLENBQUM7SUFDcEIsQ0FBQzs7Ozs7SUFFTSx3Q0FBdUI7Ozs7SUFBOUIsVUFBK0IsU0FBZTs7WUFDeEMsVUFBVSxHQUFHLEVBQUU7UUFFbkIsSUFBSSxTQUFTLElBQUksU0FBUyxJQUFJLElBQUksRUFBRTs7Z0JBQzlCLFNBQVMsR0FBRyxTQUFTLENBQUMsUUFBUSxFQUFFLEdBQUcsQ0FBQzs7Z0JBQ3BDLEtBQUssR0FBRyxTQUFTLEdBQUcsRUFBRSxDQUFDLENBQUMsQ0FBQyxHQUFHLEdBQUcsU0FBUyxDQUFDLENBQUMsQ0FBQyxTQUFTOztnQkFDcEQsR0FBRyxHQUFHLFNBQVMsQ0FBQyxPQUFPLEVBQUUsR0FBRyxFQUFFLENBQUMsQ0FBQyxDQUFDLEdBQUcsR0FBRyxTQUFTLENBQUMsT0FBTyxFQUFFLENBQUMsQ0FBQyxDQUFDLFNBQVMsQ0FBQyxPQUFPLEVBQUU7O2dCQUNoRixJQUFJLEdBQUcsU0FBUyxDQUFDLFdBQVcsRUFBRTtZQUNsQyxVQUFVLEdBQUcsS0FBRyxJQUFJLEdBQUcsS0FBSyxHQUFHLEdBQUssQ0FBQztTQUN0QztRQUNELE9BQU8sVUFBVSxDQUFDO0lBQ3BCLENBQUM7Ozs7O0lBRU0sOENBQTZCOzs7O0lBQXBDLFVBQXFDLFNBQWlCOztZQUNoRCxVQUFVLEdBQUcsRUFBRTtRQUNuQixJQUFJLFNBQVMsSUFBSSxTQUFTLElBQUksSUFBSSxFQUFFOztnQkFFOUIsSUFBSSxHQUFHLFNBQVMsQ0FBQyxTQUFTLENBQUMsQ0FBQyxFQUFFLEVBQUUsQ0FBQzs7Z0JBQ2pDLEtBQUssR0FBRyxTQUFTLENBQUMsU0FBUyxDQUFDLENBQUMsRUFBRSxDQUFDLENBQUM7O2dCQUNqQyxHQUFHLEdBQUcsU0FBUyxDQUFDLFNBQVMsQ0FBQyxDQUFDLEVBQUUsQ0FBQyxDQUFDO1lBQ25DLE9BQU8sS0FBRyxJQUFJLEdBQUcsS0FBSyxHQUFHLEdBQUssQ0FBQztTQUNoQztRQUNELE9BQU8sVUFBVSxDQUFDO0lBQ3BCLENBQUM7Ozs7OztJQUVNLDhCQUFhOzs7OztJQUFwQixVQUFxQixTQUFjLEVBQUUsVUFBa0I7O1lBQ2pELE1BQU0sR0FBRyxVQUFVLENBQUMsT0FBTyxDQUFDLE1BQU0sRUFBRSxJQUFJLENBQUMsQ0FBQyxPQUFPLENBQUMsTUFBTSxFQUFFLElBQUksQ0FBQzs7WUFDL0QsT0FBTyxHQUFHLE1BQU0sQ0FBQyxNQUFNLENBQUMsQ0FBQyxFQUFFLENBQUMsQ0FBQyxDQUFDLFdBQVcsRUFBRTs7WUFDM0MsT0FBTyxHQUFHLE1BQU0sQ0FBQyxNQUFNLENBQUMsQ0FBQyxFQUFFLENBQUMsQ0FBQyxDQUFDLFdBQVcsRUFBRTs7WUFDM0MsT0FBTyxHQUFHLE1BQU0sQ0FBQyxNQUFNLENBQUMsQ0FBQyxFQUFFLENBQUMsQ0FBQyxDQUFDLFdBQVcsRUFBRTs7WUFDM0MsY0FBYyxHQUFHLE1BQU0sQ0FBQyxNQUFNLENBQUMsQ0FBQyxFQUFFLENBQUMsQ0FBQzs7WUFDcEMsT0FBTyxHQUFHLENBQUM7O1lBQUUsU0FBUyxHQUFHLENBQUM7O1lBQzFCLENBQUMsR0FBRyxJQUFJLElBQUksQ0FBQyxJQUFJLEVBQUUsRUFBRSxFQUFFLEVBQUUsQ0FBQzs7WUFDMUIsQ0FBQyxHQUFHLENBQUMsQ0FBQyxjQUFjLEVBQUU7O1lBQ3RCLElBQUksR0FBRyxFQUFFOztZQUNULEtBQUssR0FBRyxTQUFTO1FBQ3JCLElBQUksS0FBSyxJQUFJLEVBQUUsRUFBRTtZQUNmLE9BQU8sRUFBRSxDQUFDO1NBQ1g7UUFDRCxJQUFJLEtBQUssQ0FBQyxNQUFNLElBQUksQ0FBQyxJQUFJLEtBQUssQ0FBQyxPQUFPLENBQUMsR0FBRyxDQUFDLElBQUksQ0FBQyxDQUFDLEVBQUU7WUFDakQsS0FBSyxHQUFHLEdBQUcsR0FBRyxLQUFLLENBQUMsTUFBTSxDQUFDLENBQUMsRUFBRSxDQUFDLENBQUMsR0FBRyxHQUFHLEdBQUcsR0FBRyxHQUFHLEtBQUssQ0FBQyxNQUFNLENBQUMsQ0FBQyxFQUFFLENBQUMsQ0FBQyxHQUFHLEdBQUcsR0FBRyxLQUFLLENBQUMsTUFBTSxDQUFDLENBQUMsRUFBRSxDQUFDLENBQUMsQ0FBQztTQUM5RjthQUFNLElBQUksS0FBSyxDQUFDLE1BQU0sSUFBSSxDQUFDLElBQUksS0FBSyxDQUFDLE9BQU8sQ0FBQyxHQUFHLENBQUMsSUFBSSxDQUFDLENBQUMsRUFBRTtZQUN4RCxLQUFLLEdBQUcsS0FBSyxDQUFDLE1BQU0sQ0FBQyxDQUFDLEVBQUUsQ0FBQyxDQUFDLEdBQUcsR0FBRyxHQUFHLEtBQUssQ0FBQyxNQUFNLENBQUMsQ0FBQyxFQUFFLENBQUMsQ0FBQyxHQUFHLEdBQUcsR0FBRyxLQUFLLENBQUMsTUFBTSxDQUFDLENBQUMsRUFBRSxDQUFDLENBQUMsQ0FBQztTQUNsRjthQUFNLElBQUksS0FBSyxDQUFDLE1BQU0sSUFBSSxDQUFDLElBQUksS0FBSyxDQUFDLE9BQU8sQ0FBQyxHQUFHLENBQUMsSUFBSSxDQUFDLENBQUMsRUFBRTtZQUN4RCxJQUFJLE9BQU8sSUFBSSxJQUFJLEVBQUU7Z0JBQ25CLEtBQUssR0FBRyxLQUFLLENBQUMsTUFBTSxDQUFDLENBQUMsRUFBRSxDQUFDLENBQUMsR0FBRyxHQUFHLEdBQUcsS0FBSyxDQUFDLE1BQU0sQ0FBQyxDQUFDLEVBQUUsQ0FBQyxDQUFDLEdBQUcsR0FBRyxHQUFHLEtBQUssQ0FBQyxNQUFNLENBQUMsQ0FBQyxFQUFFLENBQUMsQ0FBQyxDQUFDO2FBQ2xGO2lCQUFNO2dCQUNMLElBQUksT0FBTyxJQUFJLElBQUksSUFBSSxPQUFPLElBQUksSUFBSTtvQkFDcEMsS0FBSyxHQUFHLEtBQUssQ0FBQyxNQUFNLENBQUMsQ0FBQyxFQUFFLENBQUMsQ0FBQyxHQUFHLEdBQUcsR0FBRyxLQUFLLENBQUMsTUFBTSxDQUFDLENBQUMsRUFBRSxDQUFDLENBQUMsR0FBRyxHQUFHLEdBQUcsS0FBSyxDQUFDLE1BQU0sQ0FBQyxDQUFDLEVBQUUsQ0FBQyxDQUFDLENBQUM7O29CQUVqRixLQUFLLEdBQUcsS0FBSyxDQUFDLE1BQU0sQ0FBQyxDQUFDLEVBQUUsQ0FBQyxDQUFDLEdBQUcsR0FBRyxHQUFHLEtBQUssQ0FBQyxNQUFNLENBQUMsQ0FBQyxFQUFFLENBQUMsQ0FBQyxHQUFHLEdBQUcsR0FBRyxLQUFLLENBQUMsTUFBTSxDQUFDLENBQUMsRUFBRSxDQUFDLENBQUMsQ0FBQzthQUNwRjtTQUNGO2FBQU0sSUFBSSxLQUFLLENBQUMsTUFBTSxJQUFJLEVBQUUsSUFBSSxLQUFLLENBQUMsT0FBTyxDQUFDLEdBQUcsQ0FBQyxJQUFJLENBQUMsQ0FBQyxFQUFFOztnQkFDckQsRUFBRSxHQUFHLElBQUksTUFBTSxDQUFDLElBQUksR0FBRyxjQUFjLEVBQUUsR0FBRyxDQUFDOztnQkFDM0MsU0FBUyxHQUFHLEdBQUc7WUFDbkIsS0FBSyxHQUFHLEtBQUssQ0FBQyxPQUFPLENBQUMsRUFBRSxFQUFFLFNBQVMsQ0FBQyxDQUFDO1NBQ3RDOztZQUNHLE1BQU0sR0FBRyxDQUFDOztZQUFFLElBQUksR0FBRyxDQUFDOztZQUFFLEtBQUssR0FBRyxDQUFDOztZQUMvQixTQUFTLEdBQUcsSUFBSSxLQUFLLENBQUMsRUFBRSxFQUFFLEVBQUUsRUFBRSxFQUFFLEVBQUUsRUFBRSxFQUFFLEVBQUUsRUFBRSxFQUFFLEVBQUUsRUFBRSxFQUFFLEVBQUUsRUFBRSxFQUFFLEVBQUUsRUFBRSxFQUFFLEVBQUUsRUFBRSxFQUFFLENBQUM7UUFDekUsT0FBTyxHQUFHLENBQUMsQ0FBQyxPQUFPLENBQUMsSUFBSSxDQUFDLENBQUM7UUFDMUIsU0FBUyxHQUFHLENBQUMsQ0FBQyxPQUFPLENBQUMsSUFBSSxDQUFDLENBQUM7UUFDNUIsY0FBYyxHQUFHLEdBQUcsQ0FBQzs7WUFDakIsSUFBSSxHQUFHLEtBQUssQ0FBQyxLQUFLLENBQUMsY0FBYyxDQUFDOztZQUNsQyxJQUFJLEdBQUcsSUFBSSxLQUFLLEVBQUU7UUFDdEIsSUFBSSxJQUFJLENBQUMsTUFBTSxJQUFJLENBQUMsRUFBRTtZQUNwQixrQ0FBa0M7WUFDbEMsSUFBSSxPQUFPLENBQUMsU0FBUyxDQUFDLENBQUMsRUFBRSxDQUFDLENBQUMsS0FBSyxHQUFHLEVBQUU7Z0JBQ25DLElBQUksQ0FBQyxDQUFDLENBQUMsR0FBRyxJQUFJLE1BQU0sQ0FBQyxRQUFRLENBQUMsSUFBSSxDQUFDLENBQUMsQ0FBQyxFQUFFLEVBQUUsQ0FBQyxDQUFDLENBQUM7Z0JBQzVDLElBQUksT0FBTyxDQUFDLFNBQVMsQ0FBQyxDQUFDLEVBQUUsQ0FBQyxDQUFDLEtBQUssR0FBRyxFQUFFO29CQUNuQyxTQUFTO29CQUNULElBQUksQ0FBQyxDQUFDLENBQUMsR0FBRyxJQUFJLE1BQU0sQ0FBQyxRQUFRLENBQUMsSUFBSSxDQUFDLENBQUMsQ0FBQyxFQUFFLEVBQUUsQ0FBQyxDQUFDLENBQUM7b0JBQzVDLElBQUksQ0FBQyxDQUFDLENBQUMsR0FBRyxJQUFJLE1BQU0sQ0FBQyxRQUFRLENBQUMsSUFBSSxDQUFDLENBQUMsQ0FBQyxFQUFFLEVBQUUsQ0FBQyxDQUFDLENBQUM7aUJBQzdDO3FCQUFNO29CQUNMLFFBQVE7b0JBQ1IsSUFBSSxDQUFDLENBQUMsQ0FBQyxHQUFHLElBQUksTUFBTSxDQUFDLFFBQVEsQ0FBQyxJQUFJLENBQUMsQ0FBQyxDQUFDLEVBQUUsRUFBRSxDQUFDLENBQUMsQ0FBQztvQkFDNUMsSUFBSSxDQUFDLENBQUMsQ0FBQyxHQUFHLElBQUksTUFBTSxDQUFDLFFBQVEsQ0FBQyxJQUFJLENBQUMsQ0FBQyxDQUFDLEVBQUUsRUFBRSxDQUFDLENBQUMsQ0FBQztpQkFDN0M7YUFDRjtZQUNELElBQUksT0FBTyxDQUFDLFNBQVMsQ0FBQyxDQUFDLEVBQUUsQ0FBQyxDQUFDLEtBQUssR0FBRyxFQUFFO2dCQUNuQyxJQUFJLENBQUMsQ0FBQyxDQUFDLEdBQUcsSUFBSSxNQUFNLENBQUMsUUFBUSxDQUFDLElBQUksQ0FBQyxDQUFDLENBQUMsRUFBRSxFQUFFLENBQUMsQ0FBQyxDQUFDO2dCQUM1QyxJQUFJLE9BQU8sQ0FBQyxTQUFTLENBQUMsQ0FBQyxFQUFFLENBQUMsQ0FBQyxLQUFLLEdBQUcsRUFBRTtvQkFDbkMsU0FBUztvQkFDVCxJQUFJLENBQUMsQ0FBQyxDQUFDLEdBQUcsSUFBSSxNQUFNLENBQUMsUUFBUSxDQUFDLElBQUksQ0FBQyxDQUFDLENBQUMsRUFBRSxFQUFFLENBQUMsQ0FBQyxDQUFDO29CQUM1QyxJQUFJLENBQUMsQ0FBQyxDQUFDLEdBQUcsSUFBSSxNQUFNLENBQUMsUUFBUSxDQUFDLElBQUksQ0FBQyxDQUFDLENBQUMsRUFBRSxFQUFFLENBQUMsQ0FBQyxDQUFDO2lCQUM3QztxQkFBTTtvQkFDTCxRQUFRO29CQUNSLElBQUksQ0FBQyxDQUFDLENBQUMsR0FBRyxJQUFJLE1BQU0sQ0FBQyxRQUFRLENBQUMsSUFBSSxDQUFDLENBQUMsQ0FBQyxFQUFFLEVBQUUsQ0FBQyxDQUFDLENBQUM7b0JBQzVDLElBQUksQ0FBQyxDQUFDLENBQUMsR0FBRyxJQUFJLE1BQU0sQ0FBQyxRQUFRLENBQUMsSUFBSSxDQUFDLENBQUMsQ0FBQyxFQUFFLEVBQUUsQ0FBQyxDQUFDLENBQUM7aUJBQzdDO2FBQ0Y7WUFDRCxJQUFJLE9BQU8sQ0FBQyxTQUFTLENBQUMsQ0FBQyxFQUFFLENBQUMsQ0FBQyxLQUFLLEdBQUcsRUFBRTtnQkFDbkMsSUFBSSxDQUFDLENBQUMsQ0FBQyxHQUFHLElBQUksTUFBTSxDQUFDLFFBQVEsQ0FBQyxJQUFJLENBQUMsQ0FBQyxDQUFDLEVBQUUsRUFBRSxDQUFDLENBQUMsQ0FBQztnQkFDNUMsSUFBSSxPQUFPLENBQUMsU0FBUyxDQUFDLENBQUMsRUFBRSxDQUFDLENBQUMsS0FBSyxHQUFHLEVBQUU7b0JBQ25DLFNBQVM7b0JBQ1QsSUFBSSxDQUFDLENBQUMsQ0FBQyxHQUFHLElBQUksTUFBTSxDQUFDLFFBQVEsQ0FBQyxJQUFJLENBQUMsQ0FBQyxDQUFDLEVBQUUsRUFBRSxDQUFDLENBQUMsQ0FBQztvQkFDNUMsSUFBSSxDQUFDLENBQUMsQ0FBQyxHQUFHLElBQUksTUFBTSxDQUFDLFFBQVEsQ0FBQyxJQUFJLENBQUMsQ0FBQyxDQUFDLEVBQUUsRUFBRSxDQUFDLENBQUMsQ0FBQztpQkFDN0M7cUJBQU07b0JBQ0wsUUFBUTtvQkFDUixJQUFJLENBQUMsQ0FBQyxDQUFDLEdBQUcsSUFBSSxNQUFNLENBQUMsUUFBUSxDQUFDLElBQUksQ0FBQyxDQUFDLENBQUMsRUFBRSxFQUFFLENBQUMsQ0FBQyxDQUFDO29CQUM1QyxJQUFJLENBQUMsQ0FBQyxDQUFDLEdBQUcsSUFBSSxNQUFNLENBQUMsUUFBUSxDQUFDLElBQUksQ0FBQyxDQUFDLENBQUMsRUFBRSxFQUFFLENBQUMsQ0FBQyxDQUFDO2lCQUM3QzthQUNGO1lBQ0QsSUFBSSxDQUFDLENBQUMsQ0FBQyxHQUFHLElBQUksQ0FBQyxhQUFhLENBQUMsSUFBSSxDQUFDLENBQUMsQ0FBQyxDQUFDLENBQUM7O2dCQUNsQyxLQUFLLEdBQUcsSUFBSTtZQUNoQixJQUFJLElBQUksQ0FBQyxDQUFDLENBQUMsR0FBRyxDQUFDLElBQUksSUFBSSxDQUFDLENBQUMsQ0FBQyxHQUFHLEVBQUU7Z0JBQzdCLEtBQUssR0FBRyxLQUFLLENBQUM7aUJBQ1gsSUFBSSxJQUFJLENBQUMsQ0FBQyxDQUFDLEdBQUcsQ0FBQyxJQUFJLElBQUksQ0FBQyxDQUFDLENBQUMsR0FBRyxFQUFFO2dCQUNsQyxLQUFLLEdBQUcsS0FBSyxDQUFDO2lCQUNYLElBQUksSUFBSSxDQUFDLENBQUMsQ0FBQyxHQUFHLElBQUksSUFBSSxJQUFJLENBQUMsQ0FBQyxDQUFDLEdBQUcsSUFBSTtnQkFDdkMsS0FBSyxHQUFHLEtBQUssQ0FBQztpQkFDWCxJQUFJLENBQUMsSUFBSSxDQUFDLENBQUMsQ0FBQyxJQUFJLENBQUMsSUFBSSxJQUFJLENBQUMsQ0FBQyxDQUFDLElBQUksQ0FBQyxJQUFJLElBQUksQ0FBQyxDQUFDLENBQUMsSUFBSSxDQUFDLElBQUksSUFBSSxDQUFDLENBQUMsQ0FBQyxJQUFJLEVBQUUsQ0FBQyxJQUFJLElBQUksQ0FBQyxDQUFDLENBQUMsR0FBRyxFQUFFO2dCQUN0RixLQUFLLEdBQUcsS0FBSyxDQUFDO2lCQUNYLElBQUksSUFBSSxDQUFDLENBQUMsQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBQyxDQUFDLENBQUMsR0FBRyxHQUFHLElBQUksQ0FBQyxJQUFJLElBQUksQ0FBQyxDQUFDLENBQUMsR0FBRyxDQUFDLElBQUksQ0FBQyxDQUFDLElBQUksSUFBSSxDQUFDLENBQUMsQ0FBQyxHQUFHLEdBQUcsSUFBSSxDQUFDLElBQUksSUFBSSxDQUFDLENBQUMsQ0FBQyxHQUFHLEVBQUU7Z0JBQ3JHLEtBQUssR0FBRyxLQUFLLENBQUM7aUJBQ1gsSUFBSSxJQUFJLENBQUMsQ0FBQyxDQUFDLElBQUksQ0FBQyxJQUFJLElBQUksQ0FBQyxDQUFDLENBQUMsR0FBRyxHQUFHLElBQUksQ0FBQyxJQUFJLElBQUksQ0FBQyxDQUFDLENBQUMsR0FBRyxFQUFFO2dCQUN6RCxLQUFLLEdBQUcsS0FBSyxDQUFDO1lBQ2hCLElBQUksQ0FBQyxLQUFLLElBQUksQ0FBQyxTQUFTLFlBQVksSUFBSSxJQUFJLFNBQVMsQ0FBQyxXQUFXLEVBQUUsR0FBRyxJQUFJLENBQUUsRUFBRTs7b0JBQ3hFLEdBQUcsR0FBRyxxREFBcUQsR0FBRyxJQUFJLENBQUMsUUFBUSxDQUFDLFNBQVMsQ0FBQyxJQUFJLElBQUksQ0FBQyxJQUFJLEVBQUUsQ0FBQyxFQUFFLENBQUMsQ0FBQyxFQUFFLFVBQVUsQ0FBQztnQkFDM0gsSUFBSSxDQUFDLGNBQWMsQ0FBQyxLQUFLLENBQUMsR0FBRyxDQUFDLENBQUM7Z0JBQy9CLE9BQU8sRUFBRSxDQUFDO2FBQ1g7O2dCQUNHLElBQUksR0FBRyxNQUFNLEVBQUU7WUFDbkIsSUFBSSxDQUFDLFVBQVUsR0FBRyxRQUFRLENBQUMsSUFBSSxDQUFDLENBQUMsQ0FBQyxDQUFDLENBQUM7WUFDcEMsSUFBSSxDQUFDLFlBQVksR0FBRyxRQUFRLENBQUMsSUFBSSxDQUFDLENBQUMsQ0FBQyxDQUFDLEdBQUcsQ0FBQyxDQUFDO1lBQzFDLElBQUksQ0FBQyxXQUFXLEdBQUcsUUFBUSxDQUFDLElBQUksQ0FBQyxDQUFDLENBQUMsQ0FBQyxDQUFDO1lBQ3JDLElBQUksS0FBSyxDQUFDLElBQUksQ0FBQyxVQUFVLENBQUMsSUFBSSxLQUFLLENBQUMsSUFBSSxDQUFDLFlBQVksQ0FBQyxJQUFJLEtBQUssQ0FBQyxJQUFJLENBQUMsV0FBVyxDQUFDLEVBQUU7Z0JBQ2pGLE9BQU8sRUFBRSxDQUFDO2FBQ1g7WUFDRCxJQUFJLElBQUksQ0FBQyxVQUFVLEdBQUcsRUFBRSxFQUFFO2dCQUN4QixJQUFJLENBQUMsVUFBVSxHQUFHLEdBQUcsR0FBRyxJQUFJLENBQUMsVUFBVSxDQUFDO2FBQ3pDO1lBQ0QsSUFBSSxJQUFJLENBQUMsWUFBWSxHQUFHLEVBQUUsRUFBRTtnQkFDMUIsSUFBSSxDQUFDLFlBQVksR0FBRyxHQUFHLEdBQUcsSUFBSSxDQUFDLFlBQVksQ0FBQzthQUM3Qzs7Z0JBQ0csT0FBTyxHQUFHLElBQUksSUFBSSxDQUFDLElBQUksQ0FBQyxXQUFXLEVBQUUsSUFBSSxDQUFDLFlBQVksRUFBRSxJQUFJLENBQUMsVUFBVSxDQUFDOztnQkFDeEUsT0FBTyxHQUFHLElBQUksQ0FBQyxRQUFRLENBQUMsU0FBUyxDQUFDLE9BQU8sRUFBRSxVQUFVLENBQUM7WUFDMUQsT0FBTyxPQUFPLENBQUM7U0FDaEI7YUFBTTtZQUNMLE9BQU8sRUFBRSxDQUFDO1NBQ1g7SUFDSCxDQUFDOzs7Ozs7SUFFTyw4QkFBYTs7Ozs7SUFBckIsVUFBc0IsVUFBVTs7WUFDMUIsWUFBWSxHQUFHLFVBQVU7O1lBQ3pCLFlBQVksR0FBRyxJQUFJLENBQUMscUJBQXFCLEVBQUU7OztZQUUzQyxZQUFZLEdBQUcsWUFBWSxDQUFDLFdBQVcsRUFBRTs7WUFDekMsWUFBWSxHQUFHLElBQUksTUFBTSxDQUFDLFlBQVksQ0FBQztRQUMzQyxJQUFJLFVBQVUsQ0FBQyxNQUFNLElBQUksQ0FBQyxFQUFFO1lBQzFCLFVBQVUsR0FBRyxHQUFHLEdBQUcsVUFBVSxDQUFDO1NBQy9CO1FBQ0QsSUFBSSxVQUFVLENBQUMsTUFBTSxHQUFHLENBQUMsRUFBRTtZQUN6QixZQUFZLEdBQUcsWUFBWSxDQUFDLE1BQU0sQ0FBQyxDQUFDLEVBQUUsQ0FBQyxHQUFHLFVBQVUsQ0FBQyxNQUFNLENBQUMsR0FBRyxVQUFVLENBQUM7O2dCQUN0RSxZQUFZLEdBQUcsUUFBUSxDQUFDLFlBQVksQ0FBQztZQUN6QyxJQUFJLFlBQVksR0FBRyxZQUFZLEdBQUcsRUFBRSxFQUFFO2dCQUNwQyxZQUFZLEdBQUcsWUFBWSxHQUFHLEdBQUcsQ0FBQztnQkFDbEMsWUFBWSxHQUFHLElBQUksTUFBTSxDQUFDLFlBQVksQ0FBQyxDQUFDO2FBQ3pDO1NBQ0Y7UUFDRCxPQUFPLFlBQVksQ0FBQztJQUN0QixDQUFDOzs7O0lBRUQsc0NBQXFCOzs7SUFBckI7O1lBQ00sZ0JBQWdCLEdBQUcsSUFBSSxJQUFJLEVBQUU7O1lBQzdCLFdBQVcsR0FBRyxJQUFJLENBQUMsb0JBQW9CLENBQUMsR0FBRyxDQUFDLG9CQUFvQixDQUFDO1FBQ3JFLElBQUksQ0FBQyxXQUFXLEVBQUU7WUFDaEIsT0FBTyxnQkFBZ0IsQ0FBQztTQUN6QjthQUFNOztnQkFDRCxZQUFZLEdBQUcsSUFBSSxJQUFJLENBQUMsV0FBVyxDQUFDLFFBQVEsRUFBRSxDQUFDO1lBQ25ELElBQUksQ0FBQyxDQUFDLFlBQVksWUFBWSxJQUFJLElBQUksWUFBWSxDQUFDLEVBQUU7Z0JBQ25ELE9BQU8sZ0JBQWdCLENBQUM7YUFDekI7aUJBQU07O29CQUNELFlBQVksR0FBRyxJQUFJLElBQUksQ0FBQyxXQUFXLENBQUMsUUFBUSxFQUFFLENBQUM7Z0JBQ25ELFlBQVksQ0FBQyxRQUFRLENBQUMsZ0JBQWdCLENBQUMsUUFBUSxFQUFFLENBQUMsQ0FBQztnQkFDbkQsWUFBWSxDQUFDLFVBQVUsQ0FBQyxnQkFBZ0IsQ0FBQyxVQUFVLEVBQUUsQ0FBQyxDQUFDO2dCQUN2RCxZQUFZLENBQUMsVUFBVSxDQUFDLGdCQUFnQixDQUFDLFVBQVUsRUFBRSxDQUFDLENBQUM7Z0JBQ3ZELFlBQVksQ0FBQyxlQUFlLENBQUMsZ0JBQWdCLENBQUMsZUFBZSxFQUFFLENBQUMsQ0FBQztnQkFDakUsT0FBTyxZQUFZLENBQUM7YUFDckI7U0FDRjtJQUNILENBQUM7O2dCQXpNTixVQUFVLFNBQUM7b0JBQ1YsVUFBVSxFQUFFLE1BQU07aUJBQ25COzs7O2dCQVRRLHlCQUF5QjtnQkFFekIsY0FBYztnQkFEZCxRQUFRO2dCQUVSLG1CQUFtQjtnQkFVOEMsTUFBTTs7O2lCQWRoRjtDQWtOQyxBQTFNRCxJQTBNQztTQXZNWSxNQUFNOzs7Ozs7SUFFSCx3QkFBeUM7Ozs7O0lBQUUsZ0NBQXNDOzs7OztJQUFFLDBCQUEwQjs7Ozs7SUFDckgsc0NBQWlEOzs7OztJQUFFLHVCQUFxQiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSB9IGZyb20gJy4vLi4vLi4vc2VydmljZXMvc3RhcnR1cC9jb25maWd1cmF0aW9uc2V0dXAuc2VydmljZSc7XHJcbmltcG9ydCB7IERhdGVQaXBlIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uJztcclxuaW1wb3J0IHsgTWVzc2FnZVNlcnZpY2UgfSBmcm9tICcuLy4uLy4uL3NlcnZpY2VzL3RvYXN0ZXIvbWVzc2FnZS5zZXJ2aWNlJztcclxuaW1wb3J0IHsgTG9jYWxTdG9yYWdlU2VydmljZSB9IGZyb20gJ2FuZ3VsYXItMi1sb2NhbC1zdG9yYWdlJztcclxuaW1wb3J0ICogYXMgbW9tZW50XyBmcm9tICdtb21lbnQnO1xyXG5jb25zdCBtb21lbnQgPSBtb21lbnRfO1xyXG5cclxuQEluamVjdGFibGUoe1xyXG4gIHByb3ZpZGVkSW46ICdyb290J1xyXG59KVxyXG5leHBvcnQgY2xhc3MgSGVscGVyIHtcclxuICAgXHJcbiAgICBjb25zdHJ1Y3Rvcihwcml2YXRlIGNvbmZpZzogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSwgcHJpdmF0ZSBtZXNzYWdlU2VydmljZTogTWVzc2FnZVNlcnZpY2UsIHByaXZhdGUgZGF0ZVBpcGU6IERhdGVQaXBlLFxyXG4gICAgICAgIHByaXZhdGUgX2xvY2FsU3RvcmFnZVNlcnZpY2U6IExvY2FsU3RvcmFnZVNlcnZpY2UsIHByaXZhdGUgaGVscGU6IEhlbHBlcikge1xyXG4gICAgICB9XHJcblxyXG4gICAgcHVibGljIGNvbnZlcnREYXRlVG9Db250cm9sRm9ybWF0KGRhdGU6IHN0cmluZywgdXNlckZvcm1hdDogc3RyaW5nKTogc3RyaW5nIHtcclxuICAgICAgICBsZXQgcmV0dXJuRGF0ZTogc3RyaW5nO1xyXG4gICAgICAgIGlmIChkYXRlICYmIGRhdGUgIT0gJycpIHtcclxuICAgICAgICAgIGxldCB5ZWFyID0gZGF0ZS5zdWJzdHJpbmcoMCwgNCk7XHJcbiAgICAgICAgICBsZXQgbW9udGggPSAocGFyc2VJbnQoZGF0ZS5zdWJzdHJpbmcoNCwgNikpIC0gMSkudG9TdHJpbmcoKTtcclxuICAgICAgICAgIGxldCBkYXkgPSBkYXRlLnN1YnN0cmluZyg2LCA4KTtcclxuICAgICAgICAgIGxldCBkYXRlRGJEYXRlID0gbmV3IERhdGUocGFyc2VJbnQoeWVhciksIHBhcnNlSW50KG1vbnRoKSwgcGFyc2VJbnQoZGF5KSk7XHJcbiAgICAgICAgICByZXR1cm5EYXRlID0gdGhpcy5kYXRlUGlwZS50cmFuc2Zvcm0oZGF0ZURiRGF0ZSwgdXNlckZvcm1hdCk7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIHJldHVybiByZXR1cm5EYXRlO1xyXG4gICAgICB9XHJcbiAgICBcclxuICAgICAgcHVibGljIGNvbnZlcnREYXRlVG9Vc2VyRm9ybWF0KGRhdGVWYWx1ZTogRGF0ZSk6IHN0cmluZyB7XHJcbiAgICAgICAgbGV0IHJldHVybkRhdGUgPSAnJztcclxuICAgIFxyXG4gICAgICAgIGlmIChkYXRlVmFsdWUgJiYgZGF0ZVZhbHVlICE9IG51bGwpIHtcclxuICAgICAgICAgIGxldCBtb250aFllYXIgPSBkYXRlVmFsdWUuZ2V0TW9udGgoKSArIDE7XHJcbiAgICAgICAgICBsZXQgbW9udGggPSBtb250aFllYXIgPCAxMCA/ICcwJyArIG1vbnRoWWVhciA6IG1vbnRoWWVhcjtcclxuICAgICAgICAgIGxldCBkYXkgPSBkYXRlVmFsdWUuZ2V0RGF0ZSgpIDwgMTAgPyAnMCcgKyBkYXRlVmFsdWUuZ2V0RGF0ZSgpIDogZGF0ZVZhbHVlLmdldERhdGUoKTtcclxuICAgICAgICAgIGxldCB5ZWFyID0gZGF0ZVZhbHVlLmdldEZ1bGxZZWFyKCk7XHJcbiAgICAgICAgICByZXR1cm5EYXRlID0gYCR7eWVhcn0ke21vbnRofSR7ZGF5fWA7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIHJldHVybiByZXR1cm5EYXRlO1xyXG4gICAgICB9XHJcbiAgICBcclxuICAgICAgcHVibGljIGNvbnZlcnREYXRlVG9Vc2VyRm9ybWF0U3RyaW5nKGRhdGVWYWx1ZTogc3RyaW5nKTogc3RyaW5nIHtcclxuICAgICAgICBsZXQgcmV0dXJuRGF0ZSA9ICcnO1xyXG4gICAgICAgIGlmIChkYXRlVmFsdWUgJiYgZGF0ZVZhbHVlICE9IG51bGwpIHtcclxuICAgIFxyXG4gICAgICAgICAgbGV0IHllYXIgPSBkYXRlVmFsdWUuc3Vic3RyaW5nKDYsIDEwKTtcclxuICAgICAgICAgIGxldCBtb250aCA9IGRhdGVWYWx1ZS5zdWJzdHJpbmcoMywgNSk7XHJcbiAgICAgICAgICBsZXQgZGF5ID0gZGF0ZVZhbHVlLnN1YnN0cmluZygwLCAyKTtcclxuICAgICAgICAgIHJldHVybiBgJHt5ZWFyfSR7bW9udGh9JHtkYXl9YDtcclxuICAgICAgICB9XHJcbiAgICAgICAgcmV0dXJuIHJldHVybkRhdGU7XHJcbiAgICAgIH1cclxuICAgIFxyXG4gICAgICBwdWJsaWMgZGF0ZUxvc3RGb2N1cyhkYXRlVmFsdWU6IGFueSwgdXNlckZvcm1hdDogc3RyaW5nKTogc3RyaW5nIHtcclxuICAgICAgICB2YXIgZm9ybWF0ID0gdXNlckZvcm1hdC5yZXBsYWNlKCdZWVlZJywgJ3l5JykucmVwbGFjZSgneXl5eScsICd5eScpO1xyXG4gICAgICAgIHZhciBmb3JtYXQxID0gZm9ybWF0LnN1YnN0cigwLCAyKS50b1VwcGVyQ2FzZSgpO1xyXG4gICAgICAgIHZhciBmb3JtYXQyID0gZm9ybWF0LnN1YnN0cigzLCAyKS50b1VwcGVyQ2FzZSgpO1xyXG4gICAgICAgIHZhciBmb3JtYXQzID0gZm9ybWF0LnN1YnN0cig2LCA0KS50b1VwcGVyQ2FzZSgpO1xyXG4gICAgICAgIHZhciBzRGF0ZVNlcGFyYXRvciA9IGZvcm1hdC5zdWJzdHIoMiwgMSk7XHJcbiAgICAgICAgdmFyIGlEYXlQb3MgPSAwLCBpTW9udGhQb3MgPSAwO1xyXG4gICAgICAgIHZhciBkID0gbmV3IERhdGUoMTk5OSwgMTEsIDIyKTtcclxuICAgICAgICB2YXIgcyA9IGQudG9Mb2NhbGVTdHJpbmcoKTtcclxuICAgICAgICB2YXIgc1JldCA9ICcnO1xyXG4gICAgICAgIHZhciBzRGF0ZSA9IGRhdGVWYWx1ZTtcclxuICAgICAgICBpZiAoc0RhdGUgPT0gJycpIHtcclxuICAgICAgICAgIHJldHVybiAnJztcclxuICAgICAgICB9XHJcbiAgICAgICAgaWYgKHNEYXRlLmxlbmd0aCA9PSA0ICYmIHNEYXRlLmluZGV4T2YoJy8nKSA9PSAtMSkge1xyXG4gICAgICAgICAgc0RhdGUgPSAnMCcgKyBzRGF0ZS5zdWJzdHIoMCwgMSkgKyAnLycgKyAnMCcgKyBzRGF0ZS5zdWJzdHIoMSwgMSkgKyAnLycgKyBzRGF0ZS5zdWJzdHIoMiwgMik7XHJcbiAgICAgICAgfSBlbHNlIGlmIChzRGF0ZS5sZW5ndGggPT0gNiAmJiBzRGF0ZS5pbmRleE9mKCcvJykgPT0gLTEpIHtcclxuICAgICAgICAgIHNEYXRlID0gc0RhdGUuc3Vic3RyKDAsIDIpICsgJy8nICsgc0RhdGUuc3Vic3RyKDIsIDIpICsgJy8nICsgc0RhdGUuc3Vic3RyKDQsIDQpO1xyXG4gICAgICAgIH0gZWxzZSBpZiAoc0RhdGUubGVuZ3RoID09IDggJiYgc0RhdGUuaW5kZXhPZignLycpID09IC0xKSB7XHJcbiAgICAgICAgICBpZiAoZm9ybWF0MSAhPSAnWVknKSB7XHJcbiAgICAgICAgICAgIHNEYXRlID0gc0RhdGUuc3Vic3RyKDAsIDIpICsgJy8nICsgc0RhdGUuc3Vic3RyKDIsIDIpICsgJy8nICsgc0RhdGUuc3Vic3RyKDQsIDQpO1xyXG4gICAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgICAgaWYgKGZvcm1hdDIgPT0gJ01NJyB8fCBmb3JtYXQyID09ICdtbScpXHJcbiAgICAgICAgICAgICAgc0RhdGUgPSBzRGF0ZS5zdWJzdHIoMCwgNCkgKyAnLycgKyBzRGF0ZS5zdWJzdHIoNCwgMikgKyAnLycgKyBzRGF0ZS5zdWJzdHIoNiwgMik7XHJcbiAgICAgICAgICAgIGVsc2VcclxuICAgICAgICAgICAgICBzRGF0ZSA9IHNEYXRlLnN1YnN0cigwLCA0KSArICcvJyArIHNEYXRlLnN1YnN0cig2LCAyKSArICcvJyArIHNEYXRlLnN1YnN0cig0LCAyKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9IGVsc2UgaWYgKHNEYXRlLmxlbmd0aCA9PSAxMCAmJiBzRGF0ZS5pbmRleE9mKCcvJykgPT0gLTEpIHtcclxuICAgICAgICAgIHZhciByZSA9IG5ldyBSZWdFeHAoJ1xcXFwnICsgc0RhdGVTZXBhcmF0b3IsICdnJyk7XHJcbiAgICAgICAgICB2YXIgc3RyaW5nU2VwID0gJy8nO1xyXG4gICAgICAgICAgc0RhdGUgPSBzRGF0ZS5yZXBsYWNlKHJlLCBzdHJpbmdTZXApO1xyXG4gICAgICAgIH1cclxuICAgICAgICB2YXIgaU1vbnRoID0gMCwgaURheSA9IDAsIGlZZWFyID0gMDtcclxuICAgICAgICB2YXIgbW9udGhEYXlzID0gbmV3IEFycmF5KDMxLCAyOCwgMzEsIDMwLCAzMSwgMzAsIDMxLCAzMSwgMzAsIDMxLCAzMCwgMzEpO1xyXG4gICAgICAgIGlEYXlQb3MgPSBzLmluZGV4T2YoJzIyJyk7XHJcbiAgICAgICAgaU1vbnRoUG9zID0gcy5pbmRleE9mKCcxMScpO1xyXG4gICAgICAgIHNEYXRlU2VwYXJhdG9yID0gJy8nO1xyXG4gICAgICAgIHZhciBzQXJyID0gc0RhdGUuc3BsaXQoc0RhdGVTZXBhcmF0b3IpO1xyXG4gICAgICAgIHZhciBkQXJyID0gbmV3IEFycmF5KCk7XHJcbiAgICAgICAgaWYgKHNBcnIubGVuZ3RoID09IDMpIHtcclxuICAgICAgICAgIC8vUmFraGVsIC0gTW9kaWZpZWQgZm9yIE1MIC0gU3RhcnRcclxuICAgICAgICAgIGlmIChmb3JtYXQxLnN1YnN0cmluZygwLCAxKSA9PT0gJ0QnKSB7XHJcbiAgICAgICAgICAgIGRBcnJbMV0gPSBuZXcgU3RyaW5nKHBhcnNlSW50KHNBcnJbMF0sIDEwKSk7XHJcbiAgICAgICAgICAgIGlmIChmb3JtYXQzLnN1YnN0cmluZygwLCAxKSA9PT0gJ1knKSB7XHJcbiAgICAgICAgICAgICAgLy8gZGRtbXl5XHJcbiAgICAgICAgICAgICAgZEFyclswXSA9IG5ldyBTdHJpbmcocGFyc2VJbnQoc0FyclsxXSwgMTApKTtcclxuICAgICAgICAgICAgICBkQXJyWzJdID0gbmV3IFN0cmluZyhwYXJzZUludChzQXJyWzJdLCAxMCkpO1xyXG4gICAgICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgICAgIC8vZGR5eW1tXHJcbiAgICAgICAgICAgICAgZEFyclswXSA9IG5ldyBTdHJpbmcocGFyc2VJbnQoc0FyclsyXSwgMTApKTtcclxuICAgICAgICAgICAgICBkQXJyWzJdID0gbmV3IFN0cmluZyhwYXJzZUludChzQXJyWzFdLCAxMCkpO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBpZiAoZm9ybWF0MS5zdWJzdHJpbmcoMCwgMSkgPT09ICdNJykge1xyXG4gICAgICAgICAgICBkQXJyWzBdID0gbmV3IFN0cmluZyhwYXJzZUludChzQXJyWzBdLCAxMCkpO1xyXG4gICAgICAgICAgICBpZiAoZm9ybWF0My5zdWJzdHJpbmcoMCwgMSkgPT09ICdZJykge1xyXG4gICAgICAgICAgICAgIC8vIG1tZGR5eVxyXG4gICAgICAgICAgICAgIGRBcnJbMV0gPSBuZXcgU3RyaW5nKHBhcnNlSW50KHNBcnJbMV0sIDEwKSk7XHJcbiAgICAgICAgICAgICAgZEFyclsyXSA9IG5ldyBTdHJpbmcocGFyc2VJbnQoc0FyclsyXSwgMTApKTtcclxuICAgICAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgICAgICAvL21teXlkZFxyXG4gICAgICAgICAgICAgIGRBcnJbMV0gPSBuZXcgU3RyaW5nKHBhcnNlSW50KHNBcnJbMl0sIDEwKSk7XHJcbiAgICAgICAgICAgICAgZEFyclsyXSA9IG5ldyBTdHJpbmcocGFyc2VJbnQoc0FyclsxXSwgMTApKTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgaWYgKGZvcm1hdDEuc3Vic3RyaW5nKDAsIDEpID09PSAnWScpIHtcclxuICAgICAgICAgICAgZEFyclsyXSA9IG5ldyBTdHJpbmcocGFyc2VJbnQoc0FyclswXSwgMTApKTtcclxuICAgICAgICAgICAgaWYgKGZvcm1hdDMuc3Vic3RyaW5nKDAsIDEpID09PSAnTScpIHtcclxuICAgICAgICAgICAgICAvLyB5eWRkbW1cclxuICAgICAgICAgICAgICBkQXJyWzFdID0gbmV3IFN0cmluZyhwYXJzZUludChzQXJyWzFdLCAxMCkpO1xyXG4gICAgICAgICAgICAgIGRBcnJbMF0gPSBuZXcgU3RyaW5nKHBhcnNlSW50KHNBcnJbMl0sIDEwKSk7XHJcbiAgICAgICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAgICAgLy95eW1tZGRcclxuICAgICAgICAgICAgICBkQXJyWzFdID0gbmV3IFN0cmluZyhwYXJzZUludChzQXJyWzJdLCAxMCkpO1xyXG4gICAgICAgICAgICAgIGRBcnJbMF0gPSBuZXcgU3RyaW5nKHBhcnNlSW50KHNBcnJbMV0sIDEwKSk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH1cclxuICAgICAgICAgIGRBcnJbMl0gPSB0aGlzLkdldDREaWdpdFllYXIoZEFyclsyXSk7XHJcbiAgICAgICAgICB2YXIgdmFsaWQgPSB0cnVlO1xyXG4gICAgICAgICAgaWYgKGRBcnJbMF0gPCAxIHx8IGRBcnJbMF0gPiAxMilcclxuICAgICAgICAgICAgdmFsaWQgPSBmYWxzZTtcclxuICAgICAgICAgIGVsc2UgaWYgKGRBcnJbMV0gPCAxIHx8IGRBcnJbMV0gPiAzMSlcclxuICAgICAgICAgICAgdmFsaWQgPSBmYWxzZTtcclxuICAgICAgICAgIGVsc2UgaWYgKGRBcnJbMl0gPCAxOTAwIHx8IGRBcnJbMl0gPiA5OTk5KVxyXG4gICAgICAgICAgICB2YWxpZCA9IGZhbHNlO1xyXG4gICAgICAgICAgZWxzZSBpZiAoKGRBcnJbMF0gPT0gNCB8fCBkQXJyWzBdID09IDYgfHwgZEFyclswXSA9PSA5IHx8IGRBcnJbMF0gPT0gMTEpICYmIGRBcnJbMV0gPiAzMClcclxuICAgICAgICAgICAgdmFsaWQgPSBmYWxzZTtcclxuICAgICAgICAgIGVsc2UgaWYgKGRBcnJbMF0gPT0gMiAmJiAoZEFyclsyXSAlIDQwMCA9PSAwIHx8IGRBcnJbMl0gJSA0ID09IDApICYmIGRBcnJbMl0gJSAxMDAgIT0gMCAmJiBkQXJyWzFdID4gMjkpXHJcbiAgICAgICAgICAgIHZhbGlkID0gZmFsc2U7XHJcbiAgICAgICAgICBlbHNlIGlmIChkQXJyWzBdID09IDIgJiYgZEFyclsyXSAlIDEwMCA9PSAwICYmIGRBcnJbMV0gPiAyOSlcclxuICAgICAgICAgICAgdmFsaWQgPSBmYWxzZTtcclxuICAgICAgICAgIGlmICghdmFsaWQgfHwgKGRhdGVWYWx1ZSBpbnN0YW5jZW9mIERhdGUgJiYgZGF0ZVZhbHVlLmdldEZ1bGxZZWFyKCkgPCAxOTkwICkpIHtcclxuICAgICAgICAgICAgdmFyIG1zZyA9ICdQbGVhc2UgZW50ZXIgYSB2YWxpZCBkYXRlIGdyZWF0ZXIgdGhhbiBvciBlcXVhbCB0byAnICsgdGhpcy5kYXRlUGlwZS50cmFuc2Zvcm0obmV3IERhdGUoMTkwMCwgMCwgMSksIHVzZXJGb3JtYXQpO1xyXG4gICAgICAgICAgICB0aGlzLm1lc3NhZ2VTZXJ2aWNlLkVycm9yKG1zZyk7XHJcbiAgICAgICAgICAgIHJldHVybiAnJztcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIHZhciBpbnN0ID0gT2JqZWN0KCk7XHJcbiAgICAgICAgICBpbnN0LmN1cnJlbnREYXkgPSBwYXJzZUludChkQXJyWzFdKTtcclxuICAgICAgICAgIGluc3QuY3VycmVudE1vbnRoID0gcGFyc2VJbnQoZEFyclswXSkgLSAxO1xyXG4gICAgICAgICAgaW5zdC5jdXJyZW50WWVhciA9IHBhcnNlSW50KGRBcnJbMl0pO1xyXG4gICAgICAgICAgaWYgKGlzTmFOKGluc3QuY3VycmVudERheSkgfHwgaXNOYU4oaW5zdC5jdXJyZW50TW9udGgpIHx8IGlzTmFOKGluc3QuY3VycmVudFllYXIpKSB7XHJcbiAgICAgICAgICAgIHJldHVybiAnJztcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIGlmIChpbnN0LmN1cnJlbnREYXkgPCAxMCkge1xyXG4gICAgICAgICAgICBpbnN0LmN1cnJlbnREYXkgPSAnMCcgKyBpbnN0LmN1cnJlbnREYXk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBpZiAoaW5zdC5jdXJyZW50TW9udGggPCAxMCkge1xyXG4gICAgICAgICAgICBpbnN0LmN1cnJlbnRNb250aCA9ICcwJyArIGluc3QuY3VycmVudE1vbnRoO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgdmFyIG5ld0RhdGUgPSBuZXcgRGF0ZShpbnN0LmN1cnJlbnRZZWFyLCBpbnN0LmN1cnJlbnRNb250aCwgaW5zdC5jdXJyZW50RGF5KTtcclxuICAgICAgICAgIHZhciBkYXRlU3RyID0gdGhpcy5kYXRlUGlwZS50cmFuc2Zvcm0obmV3RGF0ZSwgdXNlckZvcm1hdCk7XHJcbiAgICAgICAgICByZXR1cm4gZGF0ZVN0cjtcclxuICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgcmV0dXJuICcnO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgXHJcbiAgICAgIHByaXZhdGUgR2V0NERpZ2l0WWVhcihzSW5wdXRZZWFyKTogc3RyaW5nIHtcclxuICAgICAgICB2YXIgc0d1ZXNzZWRZZWFyID0gc0lucHV0WWVhcjtcclxuICAgICAgICB2YXIgZEN1cnJlbnREYXRlID0gdGhpcy5nZXRTeXN0ZW1PdmVycmlkZURhdGUoKTtcclxuICAgICAgICAvL3ZhciBkQ3VycmVudERhdGUgPSBuZXcgRGF0ZSgpO1xyXG4gICAgICAgIHZhciBpQ3VycmVudFllYXIgPSBkQ3VycmVudERhdGUuZ2V0RnVsbFllYXIoKTtcclxuICAgICAgICB2YXIgc0N1cnJlbnRZZWFyID0gbmV3IFN0cmluZyhpQ3VycmVudFllYXIpO1xyXG4gICAgICAgIGlmIChzSW5wdXRZZWFyLmxlbmd0aCA9PSAxKSB7XHJcbiAgICAgICAgICBzSW5wdXRZZWFyID0gJzAnICsgc0lucHV0WWVhcjtcclxuICAgICAgICB9XHJcbiAgICAgICAgaWYgKHNJbnB1dFllYXIubGVuZ3RoIDwgMykge1xyXG4gICAgICAgICAgc0d1ZXNzZWRZZWFyID0gc0N1cnJlbnRZZWFyLnN1YnN0cigwLCA0IC0gc0lucHV0WWVhci5sZW5ndGgpICsgc0lucHV0WWVhcjtcclxuICAgICAgICAgIHZhciBpR3Vlc3NlZFllYXIgPSBwYXJzZUludChzR3Vlc3NlZFllYXIpO1xyXG4gICAgICAgICAgaWYgKGlHdWVzc2VkWWVhciAtIGlDdXJyZW50WWVhciA+IDIwKSB7XHJcbiAgICAgICAgICAgIGlHdWVzc2VkWWVhciA9IGlHdWVzc2VkWWVhciAtIDEwMDtcclxuICAgICAgICAgICAgc0d1ZXNzZWRZZWFyID0gbmV3IFN0cmluZyhpR3Vlc3NlZFllYXIpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgICByZXR1cm4gc0d1ZXNzZWRZZWFyO1xyXG4gICAgICB9XHJcbiAgICBcclxuICAgICAgZ2V0U3lzdGVtT3ZlcnJpZGVEYXRlKCk6IERhdGUge1xyXG4gICAgICAgIHZhciBkQ3VycmVudERhdGVUaW1lID0gbmV3IERhdGUoKTtcclxuICAgICAgICBsZXQgc1N5c3RlbURhdGUgPSB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnc3lzdGVtT3ZlcnJpZGVEYXRlJyk7XHJcbiAgICAgICAgaWYgKCFzU3lzdGVtRGF0ZSkge1xyXG4gICAgICAgICAgcmV0dXJuIGRDdXJyZW50RGF0ZVRpbWU7XHJcbiAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgIHZhciBvdmVycmlkZURhdGUgPSBuZXcgRGF0ZShzU3lzdGVtRGF0ZS50b1N0cmluZygpKTtcclxuICAgICAgICAgIGlmICghKG92ZXJyaWRlRGF0ZSBpbnN0YW5jZW9mIERhdGUgJiYgb3ZlcnJpZGVEYXRlKSkge1xyXG4gICAgICAgICAgICByZXR1cm4gZEN1cnJlbnREYXRlVGltZTtcclxuICAgICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAgIHZhciBfZFN5c3RlbURhdGUgPSBuZXcgRGF0ZShzU3lzdGVtRGF0ZS50b1N0cmluZygpKTtcclxuICAgICAgICAgICAgX2RTeXN0ZW1EYXRlLnNldEhvdXJzKGRDdXJyZW50RGF0ZVRpbWUuZ2V0SG91cnMoKSk7XHJcbiAgICAgICAgICAgIF9kU3lzdGVtRGF0ZS5zZXRNaW51dGVzKGRDdXJyZW50RGF0ZVRpbWUuZ2V0TWludXRlcygpKTtcclxuICAgICAgICAgICAgX2RTeXN0ZW1EYXRlLnNldFNlY29uZHMoZEN1cnJlbnREYXRlVGltZS5nZXRTZWNvbmRzKCkpO1xyXG4gICAgICAgICAgICBfZFN5c3RlbURhdGUuc2V0TWlsbGlzZWNvbmRzKGRDdXJyZW50RGF0ZVRpbWUuZ2V0TWlsbGlzZWNvbmRzKCkpO1xyXG4gICAgICAgICAgICByZXR1cm4gX2RTeXN0ZW1EYXRlO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG59XHJcbiJdfQ==