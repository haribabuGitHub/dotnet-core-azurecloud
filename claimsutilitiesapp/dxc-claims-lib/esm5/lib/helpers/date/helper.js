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
            if (!valid) {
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiaGVscGVyLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvaGVscGVycy9kYXRlL2hlbHBlci50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDM0MsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0scURBQXFELENBQUM7QUFDaEcsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLGlCQUFpQixDQUFDO0FBQzNDLE9BQU8sRUFBRSxjQUFjLEVBQUUsTUFBTSwwQ0FBMEMsQ0FBQztBQUMxRSxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSx5QkFBeUIsQ0FBQztBQUM5RCxPQUFPLEtBQUssT0FBTyxNQUFNLFFBQVEsQ0FBQzs7Ozs7OztJQUM1QixNQUFNLEdBQUcsT0FBTztBQUV0QjtJQUtJLGdCQUFvQixNQUFpQyxFQUFVLGNBQThCLEVBQVUsUUFBa0IsRUFDN0csb0JBQXlDLEVBQVUsS0FBYTtRQUR4RCxXQUFNLEdBQU4sTUFBTSxDQUEyQjtRQUFVLG1CQUFjLEdBQWQsY0FBYyxDQUFnQjtRQUFVLGFBQVEsR0FBUixRQUFRLENBQVU7UUFDN0cseUJBQW9CLEdBQXBCLG9CQUFvQixDQUFxQjtRQUFVLFVBQUssR0FBTCxLQUFLLENBQVE7SUFDMUUsQ0FBQzs7Ozs7O0lBRUksMkNBQTBCOzs7OztJQUFqQyxVQUFrQyxJQUFZLEVBQUUsVUFBa0I7O1lBQzFELFVBQWtCO1FBQ3RCLElBQUksSUFBSSxJQUFJLElBQUksSUFBSSxFQUFFLEVBQUU7O2dCQUNsQixJQUFJLEdBQUcsSUFBSSxDQUFDLFNBQVMsQ0FBQyxDQUFDLEVBQUUsQ0FBQyxDQUFDOztnQkFDM0IsS0FBSyxHQUFHLENBQUMsUUFBUSxDQUFDLElBQUksQ0FBQyxTQUFTLENBQUMsQ0FBQyxFQUFFLENBQUMsQ0FBQyxDQUFDLEdBQUcsQ0FBQyxDQUFDLENBQUMsUUFBUSxFQUFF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QyxnQkFBZ0IsQ0FBQyxVQUFVLEVBQUUsQ0FBQyxDQUFDO2dCQUN2RCxZQUFZLENBQUMsZUFBZSxDQUFDLGdCQUFnQixDQUFDLGVBQWUsRUFBRSxDQUFDLENBQUM7Z0JBQ2pFLE9BQU8sWUFBWSxDQUFDO2FBQ3JCO1NBQ0Y7SUFDSCxDQUFDOztnQkF6TU4sVUFBVSxTQUFDO29CQUNWLFVBQVUsRUFBRSxNQUFNO2lCQUNuQjs7OztnQkFUUSx5QkFBeUI7Z0JBRXpCLGNBQWM7Z0JBRGQsUUFBUTtnQkFFUixtQkFBbUI7Z0JBVThDLE1BQU07OztpQkFkaEY7Q0FrTkMsQUExTUQsSUEwTUM7U0F2TVksTUFBTTs7Ozs7O0lBRUgsd0JBQXlDOzs7OztJQUFFLGdDQUFzQzs7Ozs7SUFBRSwwQkFBMEI7Ozs7O0lBQ3JILHNDQUFpRDs7Ozs7SUFBRSx1QkFBcUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBJbmplY3RhYmxlIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLy4uLy4uL3NlcnZpY2VzL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBEYXRlUGlwZSB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbic7XHJcbmltcG9ydCB7IE1lc3NhZ2VTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi9zZXJ2aWNlcy90b2FzdGVyL21lc3NhZ2Uuc2VydmljZSc7XHJcbmltcG9ydCB7IExvY2FsU3RvcmFnZVNlcnZpY2UgfSBmcm9tICdhbmd1bGFyLTItbG9jYWwtc3RvcmFnZSc7XHJcbmltcG9ydCAqIGFzIG1vbWVudF8gZnJvbSAnbW9tZW50JztcclxuY29uc3QgbW9tZW50ID0gbW9tZW50XztcclxuXHJcbkBJbmplY3RhYmxlKHtcclxuICBwcm92aWRlZEluOiAncm9vdCdcclxufSlcclxuZXhwb3J0IGNsYXNzIEhlbHBlciB7XHJcbiAgIFxyXG4gICAgY29uc3RydWN0b3IocHJpdmF0ZSBjb25maWc6IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UsIHByaXZhdGUgbWVzc2FnZVNlcnZpY2U6IE1lc3NhZ2VTZXJ2aWNlLCBwcml2YXRlIGRhdGVQaXBlOiBEYXRlUGlwZSxcclxuICAgICAgICBwcml2YXRlIF9sb2NhbFN0b3JhZ2VTZXJ2aWNlOiBMb2NhbFN0b3JhZ2VTZXJ2aWNlLCBwcml2YXRlIGhlbHBlOiBIZWxwZXIpIHtcclxuICAgICAgfVxyXG5cclxuICAgIHB1YmxpYyBjb252ZXJ0RGF0ZVRvQ29udHJvbEZvcm1hdChkYXRlOiBzdHJpbmcsIHVzZXJGb3JtYXQ6IHN0cmluZyk6IHN0cmluZyB7XHJcbiAgICAgICAgbGV0IHJldHVybkRhdGU6IHN0cmluZztcclxuICAgICAgICBpZiAoZGF0ZSAmJiBkYXRlICE9ICcnKSB7XHJcbiAgICAgICAgICBsZXQgeWVhciA9IGRhdGUuc3Vic3RyaW5nKDAsIDQpO1xyXG4gICAgICAgICAgbGV0IG1vbnRoID0gKHBhcnNlSW50KGRhdGUuc3Vic3RyaW5nKDQsIDYpKSAtIDEpLnRvU3RyaW5nKCk7XHJcbiAgICAgICAgICBsZXQgZGF5ID0gZGF0ZS5zdWJzdHJpbmcoNiwgOCk7XHJcbiAgICAgICAgICBsZXQgZGF0ZURiRGF0ZSA9IG5ldyBEYXRlKHBhcnNlSW50KHllYXIpLCBwYXJzZUludChtb250aCksIHBhcnNlSW50KGRheSkpO1xyXG4gICAgICAgICAgcmV0dXJuRGF0ZSA9IHRoaXMuZGF0ZVBpcGUudHJhbnNmb3JtKGRhdGVEYkRhdGUsIHVzZXJGb3JtYXQpO1xyXG4gICAgICAgIH1cclxuICAgICAgICByZXR1cm4gcmV0dXJuRGF0ZTtcclxuICAgICAgfVxyXG4gICAgXHJcbiAgICAgIHB1YmxpYyBjb252ZXJ0RGF0ZVRvVXNlckZvcm1hdChkYXRlVmFsdWU6IERhdGUpOiBzdHJpbmcge1xyXG4gICAgICAgIGxldCByZXR1cm5EYXRlID0gJyc7XHJcbiAgICBcclxuICAgICAgICBpZiAoZGF0ZVZhbHVlICYmIGRhdGVWYWx1ZSAhPSBudWxsKSB7XHJcbiAgICAgICAgICBsZXQgbW9udGhZZWFyID0gZGF0ZVZhbHVlLmdldE1vbnRoKCkgKyAxO1xyXG4gICAgICAgICAgbGV0IG1vbnRoID0gbW9udGhZZWFyIDwgMTAgPyAnMCcgKyBtb250aFllYXIgOiBtb250aFllYXI7XHJcbiAgICAgICAgICBsZXQgZGF5ID0gZGF0ZVZhbHVlLmdldERhdGUoKSA8IDEwID8gJzAnICsgZGF0ZVZhbHVlLmdldERhdGUoKSA6IGRhdGVWYWx1ZS5nZXREYXRlKCk7XHJcbiAgICAgICAgICBsZXQgeWVhciA9IGRhdGVWYWx1ZS5nZXRGdWxsWWVhcigpO1xyXG4gICAgICAgICAgcmV0dXJuRGF0ZSA9IGAke3llYXJ9JHttb250aH0ke2RheX1gO1xyXG4gICAgICAgIH1cclxuICAgICAgICByZXR1cm4gcmV0dXJuRGF0ZTtcclxuICAgICAgfVxyXG4gICAgXHJcbiAgICAgIHB1YmxpYyBjb252ZXJ0RGF0ZVRvVXNlckZvcm1hdFN0cmluZyhkYXRlVmFsdWU6IHN0cmluZyk6IHN0cmluZyB7XHJcbiAgICAgICAgbGV0IHJldHVybkRhdGUgPSAnJztcclxuICAgICAgICBpZiAoZGF0ZVZhbHVlICYmIGRhdGVWYWx1ZSAhPSBudWxsKSB7XHJcbiAgICBcclxuICAgICAgICAgIGxldCB5ZWFyID0gZGF0ZVZhbHVlLnN1YnN0cmluZyg2LCAxMCk7XHJcbiAgICAgICAgICBsZXQgbW9udGggPSBkYXRlVmFsdWUuc3Vic3RyaW5nKDMsIDUpO1xyXG4gICAgICAgICAgbGV0IGRheSA9IGRhdGVWYWx1ZS5zdWJzdHJpbmcoMCwgMik7XHJcbiAgICAgICAgICByZXR1cm4gYCR7eWVhcn0ke21vbnRofSR7ZGF5fWA7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIHJldHVybiByZXR1cm5EYXRlO1xyXG4gICAgICB9XHJcbiAgICBcclxuICAgICAgcHVibGljIGRhdGVMb3N0Rm9jdXMoZGF0ZVZhbHVlOiBzdHJpbmcsIHVzZXJGb3JtYXQ6IHN0cmluZyk6IHN0cmluZyB7XHJcbiAgICAgICAgdmFyIGZvcm1hdCA9IHVzZXJGb3JtYXQucmVwbGFjZSgnWVlZWScsICd5eScpLnJlcGxhY2UoJ3l5eXknLCAneXknKTtcclxuICAgICAgICB2YXIgZm9ybWF0MSA9IGZvcm1hdC5zdWJzdHIoMCwgMikudG9VcHBlckNhc2UoKTtcclxuICAgICAgICB2YXIgZm9ybWF0MiA9IGZvcm1hdC5zdWJzdHIoMywgMikudG9VcHBlckNhc2UoKTtcclxuICAgICAgICB2YXIgZm9ybWF0MyA9IGZvcm1hdC5zdWJzdHIoNiwgNCkudG9VcHBlckNhc2UoKTtcclxuICAgICAgICB2YXIgc0RhdGVTZXBhcmF0b3IgPSBmb3JtYXQuc3Vic3RyKDIsIDEpO1xyXG4gICAgICAgIHZhciBpRGF5UG9zID0gMCwgaU1vbnRoUG9zID0gMDtcclxuICAgICAgICB2YXIgZCA9IG5ldyBEYXRlKDE5OTksIDExLCAyMik7XHJcbiAgICAgICAgdmFyIHMgPSBkLnRvTG9jYWxlU3RyaW5nKCk7XHJcbiAgICAgICAgdmFyIHNSZXQgPSAnJztcclxuICAgICAgICB2YXIgc0RhdGUgPSBkYXRlVmFsdWU7XHJcbiAgICAgICAgaWYgKHNEYXRlID09ICcnKSB7XHJcbiAgICAgICAgICByZXR1cm4gJyc7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGlmIChzRGF0ZS5sZW5ndGggPT0gNCAmJiBzRGF0ZS5pbmRleE9mKCcvJykgPT0gLTEpIHtcclxuICAgICAgICAgIHNEYXRlID0gJzAnICsgc0RhdGUuc3Vic3RyKDAsIDEpICsgJy8nICsgJzAnICsgc0RhdGUuc3Vic3RyKDEsIDEpICsgJy8nICsgc0RhdGUuc3Vic3RyKDIsIDIpO1xyXG4gICAgICAgIH0gZWxzZSBpZiAoc0RhdGUubGVuZ3RoID09IDYgJiYgc0RhdGUuaW5kZXhPZignLycpID09IC0xKSB7XHJcbiAgICAgICAgICBzRGF0ZSA9IHNEYXRlLnN1YnN0cigwLCAyKSArICcvJyArIHNEYXRlLnN1YnN0cigyLCAyKSArICcvJyArIHNEYXRlLnN1YnN0cig0LCA0KTtcclxuICAgICAgICB9IGVsc2UgaWYgKHNEYXRlLmxlbmd0aCA9PSA4ICYmIHNEYXRlLmluZGV4T2YoJy8nKSA9PSAtMSkge1xyXG4gICAgICAgICAgaWYgKGZvcm1hdDEgIT0gJ1lZJykge1xyXG4gICAgICAgICAgICBzRGF0ZSA9IHNEYXRlLnN1YnN0cigwLCAyKSArICcvJyArIHNEYXRlLnN1YnN0cigyLCAyKSArICcvJyArIHNEYXRlLnN1YnN0cig0LCA0KTtcclxuICAgICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAgIGlmIChmb3JtYXQyID09ICdNTScgfHwgZm9ybWF0MiA9PSAnbW0nKVxyXG4gICAgICAgICAgICAgIHNEYXRlID0gc0RhdGUuc3Vic3RyKDAsIDQpICsgJy8nICsgc0RhdGUuc3Vic3RyKDQsIDIpICsgJy8nICsgc0RhdGUuc3Vic3RyKDYsIDIpO1xyXG4gICAgICAgICAgICBlbHNlXHJcbiAgICAgICAgICAgICAgc0RhdGUgPSBzRGF0ZS5zdWJzdHIoMCwgNCkgKyAnLycgKyBzRGF0ZS5zdWJzdHIoNiwgMikgKyAnLycgKyBzRGF0ZS5zdWJzdHIoNCwgMik7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfSBlbHNlIGlmIChzRGF0ZS5sZW5ndGggPT0gMTAgJiYgc0RhdGUuaW5kZXhPZignLycpID09IC0xKSB7XHJcbiAgICAgICAgICB2YXIgcmUgPSBuZXcgUmVnRXhwKCdcXFxcJyArIHNEYXRlU2VwYXJhdG9yLCAnZycpO1xyXG4gICAgICAgICAgdmFyIHN0cmluZ1NlcCA9ICcvJztcclxuICAgICAgICAgIHNEYXRlID0gc0RhdGUucmVwbGFjZShyZSwgc3RyaW5nU2VwKTtcclxuICAgICAgICB9XHJcbiAgICAgICAgdmFyIGlNb250aCA9IDAsIGlEYXkgPSAwLCBpWWVhciA9IDA7XHJcbiAgICAgICAgdmFyIG1vbnRoRGF5cyA9IG5ldyBBcnJheSgzMSwgMjgsIDMxLCAzMCwgMzEsIDMwLCAzMSwgMzEsIDMwLCAzMSwgMzAsIDMxKTtcclxuICAgICAgICBpRGF5UG9zID0gcy5pbmRleE9mKCcyMicpO1xyXG4gICAgICAgIGlNb250aFBvcyA9IHMuaW5kZXhPZignMTEnKTtcclxuICAgICAgICBzRGF0ZVNlcGFyYXRvciA9ICcvJztcclxuICAgICAgICB2YXIgc0FyciA9IHNEYXRlLnNwbGl0KHNEYXRlU2VwYXJhdG9yKTtcclxuICAgICAgICB2YXIgZEFyciA9IG5ldyBBcnJheSgpO1xyXG4gICAgICAgIGlmIChzQXJyLmxlbmd0aCA9PSAzKSB7XHJcbiAgICAgICAgICAvL1Jha2hlbCAtIE1vZGlmaWVkIGZvciBNTCAtIFN0YXJ0XHJcbiAgICAgICAgICBpZiAoZm9ybWF0MS5zdWJzdHJpbmcoMCwgMSkgPT09ICdEJykge1xyXG4gICAgICAgICAgICBkQXJyWzFdID0gbmV3IFN0cmluZyhwYXJzZUludChzQXJyWzBdLCAxMCkpO1xyXG4gICAgICAgICAgICBpZiAoZm9ybWF0My5zdWJzdHJpbmcoMCwgMSkgPT09ICdZJykge1xyXG4gICAgICAgICAgICAgIC8vIGRkbW15eVxyXG4gICAgICAgICAgICAgIGRBcnJbMF0gPSBuZXcgU3RyaW5nKHBhcnNlSW50KHNBcnJbMV0sIDEwKSk7XHJcbiAgICAgICAgICAgICAgZEFyclsyXSA9IG5ldyBTdHJpbmcocGFyc2VJbnQoc0FyclsyXSwgMTApKTtcclxuICAgICAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgICAgICAvL2RkeXltbVxyXG4gICAgICAgICAgICAgIGRBcnJbMF0gPSBuZXcgU3RyaW5nKHBhcnNlSW50KHNBcnJbMl0sIDEwKSk7XHJcbiAgICAgICAgICAgICAgZEFyclsyXSA9IG5ldyBTdHJpbmcocGFyc2VJbnQoc0FyclsxXSwgMTApKTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgaWYgKGZvcm1hdDEuc3Vic3RyaW5nKDAsIDEpID09PSAnTScpIHtcclxuICAgICAgICAgICAgZEFyclswXSA9IG5ldyBTdHJpbmcocGFyc2VJbnQoc0FyclswXSwgMTApKTtcclxuICAgICAgICAgICAgaWYgKGZvcm1hdDMuc3Vic3RyaW5nKDAsIDEpID09PSAnWScpIHtcclxuICAgICAgICAgICAgICAvLyBtbWRkeXlcclxuICAgICAgICAgICAgICBkQXJyWzFdID0gbmV3IFN0cmluZyhwYXJzZUludChzQXJyWzFdLCAxMCkpO1xyXG4gICAgICAgICAgICAgIGRBcnJbMl0gPSBuZXcgU3RyaW5nKHBhcnNlSW50KHNBcnJbMl0sIDEwKSk7XHJcbiAgICAgICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAgICAgLy9tbXl5ZGRcclxuICAgICAgICAgICAgICBkQXJyWzFdID0gbmV3IFN0cmluZyhwYXJzZUludChzQXJyWzJdLCAxMCkpO1xyXG4gICAgICAgICAgICAgIGRBcnJbMl0gPSBuZXcgU3RyaW5nKHBhcnNlSW50KHNBcnJbMV0sIDEwKSk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH1cclxuICAgICAgICAgIGlmIChmb3JtYXQxLnN1YnN0cmluZygwLCAxKSA9PT0gJ1knKSB7XHJcbiAgICAgICAgICAgIGRBcnJbMl0gPSBuZXcgU3RyaW5nKHBhcnNlSW50KHNBcnJbMF0sIDEwKSk7XHJcbiAgICAgICAgICAgIGlmIChmb3JtYXQzLnN1YnN0cmluZygwLCAxKSA9PT0gJ00nKSB7XHJcbiAgICAgICAgICAgICAgLy8geXlkZG1tXHJcbiAgICAgICAgICAgICAgZEFyclsxXSA9IG5ldyBTdHJpbmcocGFyc2VJbnQoc0FyclsxXSwgMTApKTtcclxuICAgICAgICAgICAgICBkQXJyWzBdID0gbmV3IFN0cmluZyhwYXJzZUludChzQXJyWzJdLCAxMCkpO1xyXG4gICAgICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgICAgIC8veXltbWRkXHJcbiAgICAgICAgICAgICAgZEFyclsxXSA9IG5ldyBTdHJpbmcocGFyc2VJbnQoc0FyclsyXSwgMTApKTtcclxuICAgICAgICAgICAgICBkQXJyWzBdID0gbmV3IFN0cmluZyhwYXJzZUludChzQXJyWzFdLCAxMCkpO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBkQXJyWzJdID0gdGhpcy5HZXQ0RGlnaXRZZWFyKGRBcnJbMl0pO1xyXG4gICAgICAgICAgdmFyIHZhbGlkID0gdHJ1ZTtcclxuICAgICAgICAgIGlmIChkQXJyWzBdIDwgMSB8fCBkQXJyWzBdID4gMTIpXHJcbiAgICAgICAgICAgIHZhbGlkID0gZmFsc2U7XHJcbiAgICAgICAgICBlbHNlIGlmIChkQXJyWzFdIDwgMSB8fCBkQXJyWzFdID4gMzEpXHJcbiAgICAgICAgICAgIHZhbGlkID0gZmFsc2U7XHJcbiAgICAgICAgICBlbHNlIGlmIChkQXJyWzJdIDwgMTkwMCB8fCBkQXJyWzJdID4gOTk5OSlcclxuICAgICAgICAgICAgdmFsaWQgPSBmYWxzZTtcclxuICAgICAgICAgIGVsc2UgaWYgKChkQXJyWzBdID09IDQgfHwgZEFyclswXSA9PSA2IHx8IGRBcnJbMF0gPT0gOSB8fCBkQXJyWzBdID09IDExKSAmJiBkQXJyWzFdID4gMzApXHJcbiAgICAgICAgICAgIHZhbGlkID0gZmFsc2U7XHJcbiAgICAgICAgICBlbHNlIGlmIChkQXJyWzBdID09IDIgJiYgKGRBcnJbMl0gJSA0MDAgPT0gMCB8fCBkQXJyWzJdICUgNCA9PSAwKSAmJiBkQXJyWzJdICUgMTAwICE9IDAgJiYgZEFyclsxXSA+IDI5KVxyXG4gICAgICAgICAgICB2YWxpZCA9IGZhbHNlO1xyXG4gICAgICAgICAgZWxzZSBpZiAoZEFyclswXSA9PSAyICYmIGRBcnJbMl0gJSAxMDAgPT0gMCAmJiBkQXJyWzFdID4gMjkpXHJcbiAgICAgICAgICAgIHZhbGlkID0gZmFsc2U7XHJcbiAgICAgICAgICBpZiAoIXZhbGlkKSB7XHJcbiAgICAgICAgICAgIHZhciBtc2cgPSAnUGxlYXNlIGVudGVyIGEgdmFsaWQgZGF0ZSBncmVhdGVyIHRoYW4gb3IgZXF1YWwgdG8gJyArIHRoaXMuZGF0ZVBpcGUudHJhbnNmb3JtKG5ldyBEYXRlKDE5MDAsIDAsIDEpLCB1c2VyRm9ybWF0KTtcclxuICAgICAgICAgICAgdGhpcy5tZXNzYWdlU2VydmljZS5FcnJvcihtc2cpO1xyXG4gICAgICAgICAgICByZXR1cm4gJyc7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICB2YXIgaW5zdCA9IE9iamVjdCgpO1xyXG4gICAgICAgICAgaW5zdC5jdXJyZW50RGF5ID0gcGFyc2VJbnQoZEFyclsxXSk7XHJcbiAgICAgICAgICBpbnN0LmN1cnJlbnRNb250aCA9IHBhcnNlSW50KGRBcnJbMF0pIC0gMTtcclxuICAgICAgICAgIGluc3QuY3VycmVudFllYXIgPSBwYXJzZUludChkQXJyWzJdKTtcclxuICAgICAgICAgIGlmIChpc05hTihpbnN0LmN1cnJlbnREYXkpIHx8IGlzTmFOKGluc3QuY3VycmVudE1vbnRoKSB8fCBpc05hTihpbnN0LmN1cnJlbnRZZWFyKSkge1xyXG4gICAgICAgICAgICByZXR1cm4gJyc7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBpZiAoaW5zdC5jdXJyZW50RGF5IDwgMTApIHtcclxuICAgICAgICAgICAgaW5zdC5jdXJyZW50RGF5ID0gJzAnICsgaW5zdC5jdXJyZW50RGF5O1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgaWYgKGluc3QuY3VycmVudE1vbnRoIDwgMTApIHtcclxuICAgICAgICAgICAgaW5zdC5jdXJyZW50TW9udGggPSAnMCcgKyBpbnN0LmN1cnJlbnRNb250aDtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIHZhciBuZXdEYXRlID0gbmV3IERhdGUoaW5zdC5jdXJyZW50WWVhciwgaW5zdC5jdXJyZW50TW9udGgsIGluc3QuY3VycmVudERheSk7XHJcbiAgICAgICAgICB2YXIgZGF0ZVN0ciA9IHRoaXMuZGF0ZVBpcGUudHJhbnNmb3JtKG5ld0RhdGUsIHVzZXJGb3JtYXQpO1xyXG4gICAgICAgICAgcmV0dXJuIGRhdGVTdHI7XHJcbiAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgIHJldHVybiAnJztcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIFxyXG4gICAgICBwcml2YXRlIEdldDREaWdpdFllYXIoc0lucHV0WWVhcik6IHN0cmluZyB7XHJcbiAgICAgICAgdmFyIHNHdWVzc2VkWWVhciA9IHNJbnB1dFllYXI7XHJcbiAgICAgICAgdmFyIGRDdXJyZW50RGF0ZSA9IHRoaXMuZ2V0U3lzdGVtT3ZlcnJpZGVEYXRlKCk7XHJcbiAgICAgICAgLy92YXIgZEN1cnJlbnREYXRlID0gbmV3IERhdGUoKTtcclxuICAgICAgICB2YXIgaUN1cnJlbnRZZWFyID0gZEN1cnJlbnREYXRlLmdldEZ1bGxZZWFyKCk7XHJcbiAgICAgICAgdmFyIHNDdXJyZW50WWVhciA9IG5ldyBTdHJpbmcoaUN1cnJlbnRZZWFyKTtcclxuICAgICAgICBpZiAoc0lucHV0WWVhci5sZW5ndGggPT0gMSkge1xyXG4gICAgICAgICAgc0lucHV0WWVhciA9ICcwJyArIHNJbnB1dFllYXI7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGlmIChzSW5wdXRZZWFyLmxlbmd0aCA8IDMpIHtcclxuICAgICAgICAgIHNHdWVzc2VkWWVhciA9IHNDdXJyZW50WWVhci5zdWJzdHIoMCwgNCAtIHNJbnB1dFllYXIubGVuZ3RoKSArIHNJbnB1dFllYXI7XHJcbiAgICAgICAgICB2YXIgaUd1ZXNzZWRZZWFyID0gcGFyc2VJbnQoc0d1ZXNzZWRZZWFyKTtcclxuICAgICAgICAgIGlmIChpR3Vlc3NlZFllYXIgLSBpQ3VycmVudFllYXIgPiAyMCkge1xyXG4gICAgICAgICAgICBpR3Vlc3NlZFllYXIgPSBpR3Vlc3NlZFllYXIgLSAxMDA7XHJcbiAgICAgICAgICAgIHNHdWVzc2VkWWVhciA9IG5ldyBTdHJpbmcoaUd1ZXNzZWRZZWFyKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgICAgcmV0dXJuIHNHdWVzc2VkWWVhcjtcclxuICAgICAgfVxyXG4gICAgXHJcbiAgICAgIGdldFN5c3RlbU92ZXJyaWRlRGF0ZSgpOiBEYXRlIHtcclxuICAgICAgICB2YXIgZEN1cnJlbnREYXRlVGltZSA9IG5ldyBEYXRlKCk7XHJcbiAgICAgICAgbGV0IHNTeXN0ZW1EYXRlID0gdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ3N5c3RlbU92ZXJyaWRlRGF0ZScpO1xyXG4gICAgICAgIGlmICghc1N5c3RlbURhdGUpIHtcclxuICAgICAgICAgIHJldHVybiBkQ3VycmVudERhdGVUaW1lO1xyXG4gICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICB2YXIgb3ZlcnJpZGVEYXRlID0gbmV3IERhdGUoc1N5c3RlbURhdGUudG9TdHJpbmcoKSk7XHJcbiAgICAgICAgICBpZiAoIShvdmVycmlkZURhdGUgaW5zdGFuY2VvZiBEYXRlICYmIG92ZXJyaWRlRGF0ZSkpIHtcclxuICAgICAgICAgICAgcmV0dXJuIGRDdXJyZW50RGF0ZVRpbWU7XHJcbiAgICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgICB2YXIgX2RTeXN0ZW1EYXRlID0gbmV3IERhdGUoc1N5c3RlbURhdGUudG9TdHJpbmcoKSk7XHJcbiAgICAgICAgICAgIF9kU3lzdGVtRGF0ZS5zZXRIb3VycyhkQ3VycmVudERhdGVUaW1lLmdldEhvdXJzKCkpO1xyXG4gICAgICAgICAgICBfZFN5c3RlbURhdGUuc2V0TWludXRlcyhkQ3VycmVudERhdGVUaW1lLmdldE1pbnV0ZXMoKSk7XHJcbiAgICAgICAgICAgIF9kU3lzdGVtRGF0ZS5zZXRTZWNvbmRzKGRDdXJyZW50RGF0ZVRpbWUuZ2V0U2Vjb25kcygpKTtcclxuICAgICAgICAgICAgX2RTeXN0ZW1EYXRlLnNldE1pbGxpc2Vjb25kcyhkQ3VycmVudERhdGVUaW1lLmdldE1pbGxpc2Vjb25kcygpKTtcclxuICAgICAgICAgICAgcmV0dXJuIF9kU3lzdGVtRGF0ZTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH1cclxufVxyXG4iXX0=