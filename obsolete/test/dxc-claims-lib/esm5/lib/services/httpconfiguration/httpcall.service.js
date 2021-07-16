/**
 * @fileoverview added by tsickle
 * Generated from: lib/services/httpconfiguration/httpcall.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { LocalStorageService } from 'angular-2-local-storage';
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import * as i0 from "@angular/core";
import * as i1 from "@angular/common/http";
import * as i2 from "angular-2-local-storage";
var HttpcallService = /** @class */ (function () {
    function HttpcallService(http, _localStorageService) {
        var _this = this;
        this.http = http;
        this._localStorageService = _localStorageService;
        this.processExecution = (/**
         * @return {?}
         */
        function () {
            if (sessionStorage.getItem('session') != null &&
                (_this._localStorageService.get('session') == null ||
                    _this._localStorageService.get('session') === '')) {
                _this._localStorageService.set('session', sessionStorage.getItem('session'));
            }
            if (_this._localStorageService.get('session') != null &&
                sessionStorage.getItem('session') == null) {
                //Now we remove localStorage for session if sessionStorage does not have session
                _this._localStorageService.remove('session');
            }
            if ((_this._localStorageService.get('session') != null && sessionStorage.getItem('session') != null) && (_this._localStorageService.get('session') != sessionStorage.getItem('session'))) {
                sessionStorage.setItem('session', _this._localStorageService.get('session'));
            }
        });
    }
    /**
     * @template T
     * @param {?} url
     * @param {?=} paramsQ
     * @return {?}
     */
    HttpcallService.prototype.get = /**
     * @template T
     * @param {?} url
     * @param {?=} paramsQ
     * @return {?}
     */
    function (url, paramsQ) {
        this.processExecution();
        return this.http.get(url, { params: paramsQ });
    };
    /**
     * @template T
     * @param {?} url
     * @param {?} body
     * @param {?=} paramsQ
     * @return {?}
     */
    HttpcallService.prototype.post = /**
     * @template T
     * @param {?} url
     * @param {?} body
     * @param {?=} paramsQ
     * @return {?}
     */
    function (url, body, paramsQ) {
        this.processExecution();
        return this.http.post(url, body, { params: paramsQ });
    };
    /**
     * @template T
     * @param {?} url
     * @param {?} body
     * @return {?}
     */
    HttpcallService.prototype.put = /**
     * @template T
     * @param {?} url
     * @param {?} body
     * @return {?}
     */
    function (url, body) {
        this.processExecution();
        return this.http.put(url, body);
    };
    /**
     * @template T
     * @param {?} url
     * @return {?}
     */
    HttpcallService.prototype.delete = /**
     * @template T
     * @param {?} url
     * @return {?}
     */
    function (url) {
        this.processExecution();
        return this.http.delete(url);
    };
    /**
     * @template T
     * @param {?} url
     * @param {?} body
     * @return {?}
     */
    HttpcallService.prototype.patch = /**
     * @template T
     * @param {?} url
     * @param {?} body
     * @return {?}
     */
    function (url, body) {
        this.processExecution();
        return this.http.patch(url, body);
    };
    HttpcallService.decorators = [
        { type: Injectable, args: [{
                    providedIn: 'root'
                },] }
    ];
    /** @nocollapse */
    HttpcallService.ctorParameters = function () { return [
        { type: HttpClient },
        { type: LocalStorageService }
    ]; };
    /** @nocollapse */ HttpcallService.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function HttpcallService_Factory() { return new HttpcallService(i0.ɵɵinject(i1.HttpClient), i0.ɵɵinject(i2.LocalStorageService)); }, token: HttpcallService, providedIn: "root" });
    return HttpcallService;
}());
export { HttpcallService };
if (false) {
    /** @type {?} */
    HttpcallService.prototype.processExecution;
    /**
     * @type {?}
     * @private
     */
    HttpcallService.prototype.http;
    /**
     * @type {?}
     * @private
     */
    HttpcallService.prototype._localStorageService;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiaHR0cGNhbGwuc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL3NlcnZpY2VzL2h0dHBjb25maWd1cmF0aW9uL2h0dHBjYWxsLnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSx5QkFBeUIsQ0FBQztBQUM5RCxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQzNDLE9BQU8sRUFBRSxVQUFVLEVBQWMsTUFBTSxzQkFBc0IsQ0FBQzs7OztBQUc5RDtJQUtFLHlCQUFvQixJQUFnQixFQUFVLG9CQUF5QztRQUF2RixpQkFFQztRQUZtQixTQUFJLEdBQUosSUFBSSxDQUFZO1FBQVUseUJBQW9CLEdBQXBCLG9CQUFvQixDQUFxQjtRQTRCdkYscUJBQWdCOzs7UUFBRztZQUNqQixJQUFJLGNBQWMsQ0FBQyxPQUFPLENBQUMsU0FBUyxDQUFDLElBQUksSUFBSTtnQkFDM0MsQ0FBQyxLQUFJLENBQUMsb0JBQW9CLENBQUMsR0FBRyxDQUFDLFNBQVMsQ0FBQyxJQUFJLElBQUk7b0JBQy9DLEtBQUksQ0FBQyxvQkFBb0IsQ0FBQyxHQUFHLENBQUMsU0FBUyxDQUFDLEtBQUssRUFBRSxDQUFDLEVBQUU7Z0JBQ3BELEtBQUksQ0FBQyxvQkFBb0IsQ0FBQyxHQUFHLENBQUMsU0FBUyxFQUFFLGNBQWMsQ0FBQyxPQUFPLENBQUMsU0FBUyxDQUFDLENBQUMsQ0FBQzthQUM3RTtZQUVELElBQUksS0FBSSxDQUFDLG9CQUFvQixDQUFDLEdBQUcsQ0FBQyxTQUFTLENBQUMsSUFBSSxJQUFJO2dCQUNsRCxjQUFjLENBQUMsT0FBTyxDQUFDLFNBQVMsQ0FBQyxJQUFJLElBQUksRUFBRTtnQkFDM0MsZ0ZBQWdGO2dCQUNoRixLQUFJLENBQUMsb0JBQW9CLENBQUMsTUFBTSxDQUFDLFNBQVMsQ0FBQyxDQUFDO2FBQzdDO1lBRUQsSUFBSSxDQUFDLEtBQUksQ0FBQyxvQkFBb0IsQ0FBQyxHQUFHLENBQUMsU0FBUyxDQUFDLElBQUksSUFBSSxJQUFJLGNBQWMsQ0FBQyxPQUFPLENBQUMsU0FBUyxDQUFDLElBQUksSUFBSSxDQUFDLElBQUksQ0FBQyxLQUFJLENBQUMsb0JBQW9CLENBQUMsR0FBRyxDQUFDLFNBQVMsQ0FBQyxJQUFJLGNBQWMsQ0FBQyxPQUFPLENBQUMsU0FBUyxDQUFDLENBQUMsRUFBRTtnQkFDdEwsY0FBYyxDQUFDLE9BQU8sQ0FBQyxTQUFTLEVBQUUsS0FBSSxDQUFDLG9CQUFvQixDQUFDLEdBQUcsQ0FBQyxTQUFTLENBQUMsQ0FBQyxDQUFDO2FBQzdFO1FBRUgsQ0FBQyxFQUFBO0lBM0NELENBQUM7Ozs7Ozs7SUFDRCw2QkFBRzs7Ozs7O0lBQUgsVUFBTyxHQUFXLEVBQUUsT0FBb0I7UUFDdEMsSUFBSSxDQUFDLGdCQUFnQixFQUFFLENBQUM7UUFDeEIsT0FBTyxJQUFJLENBQUMsSUFBSSxDQUFDLEdBQUcsQ0FBSSxHQUFHLEVBQUUsRUFBRSxNQUFNLEVBQUUsT0FBTyxFQUFFLENBQUMsQ0FBQztJQUNwRCxDQUFDOzs7Ozs7OztJQUVELDhCQUFJOzs7Ozs7O0lBQUosVUFBUSxHQUFXLEVBQUUsSUFBUyxFQUFFLE9BQW9CO1FBQ2xELElBQUksQ0FBQyxnQkFBZ0IsRUFBRSxDQUFDO1FBQ3hCLE9BQU8sSUFBSSxDQUFDLElBQUksQ0FBQyxJQUFJLENBQUksR0FBRyxFQUFFLElBQUksRUFBRSxFQUFFLE1BQU0sRUFBRSxPQUFPLEVBQUUsQ0FBQyxDQUFDO0lBQzNELENBQUM7Ozs7Ozs7SUFFRCw2QkFBRzs7Ozs7O0lBQUgsVUFBTyxHQUFXLEVBQUUsSUFBUztRQUMzQixJQUFJLENBQUMsZ0JBQWdCLEVBQUUsQ0FBQztRQUN4QixPQUFPLElBQUksQ0FBQyxJQUFJLENBQUMsR0FBRyxDQUFJLEdBQUcsRUFBRSxJQUFJLENBQUMsQ0FBQztJQUNyQyxDQUFDOzs7Ozs7SUFFRCxnQ0FBTTs7Ozs7SUFBTixVQUFVLEdBQVc7UUFDbkIsSUFBSSxDQUFDLGdCQUFnQixFQUFFLENBQUM7UUFDeEIsT0FBTyxJQUFJLENBQUMsSUFBSSxDQUFDLE1BQU0sQ0FBSSxHQUFHLENBQUMsQ0FBQztJQUNsQyxDQUFDOzs7Ozs7O0lBRUQsK0JBQUs7Ozs7OztJQUFMLFVBQVMsR0FBVyxFQUFFLElBQVk7UUFDaEMsSUFBSSxDQUFDLGdCQUFnQixFQUFFLENBQUM7UUFDeEIsT0FBTyxJQUFJLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBSSxHQUFHLEVBQUUsSUFBSSxDQUFDLENBQUM7SUFDdkMsQ0FBQzs7Z0JBL0JGLFVBQVUsU0FBQztvQkFDVixVQUFVLEVBQUUsTUFBTTtpQkFDbkI7Ozs7Z0JBTFEsVUFBVTtnQkFGVixtQkFBbUI7OzswQkFBNUI7Q0F3REMsQUFuREQsSUFtREM7U0FoRFksZUFBZTs7O0lBOEIxQiwyQ0FpQkM7Ozs7O0lBN0NXLCtCQUF3Qjs7Ozs7SUFBRSwrQ0FBaUQiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBMb2NhbFN0b3JhZ2VTZXJ2aWNlIH0gZnJvbSAnYW5ndWxhci0yLWxvY2FsLXN0b3JhZ2UnO1xyXG5pbXBvcnQgeyBJbmplY3RhYmxlIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IEh0dHBDbGllbnQsIEh0dHBQYXJhbXMgfSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IE9ic2VydmFibGUgfSBmcm9tICdyeGpzJztcclxuXHJcbkBJbmplY3RhYmxlKHtcclxuICBwcm92aWRlZEluOiAncm9vdCdcclxufSlcclxuZXhwb3J0IGNsYXNzIEh0dHBjYWxsU2VydmljZSB7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgaHR0cDogSHR0cENsaWVudCwgcHJpdmF0ZSBfbG9jYWxTdG9yYWdlU2VydmljZTogTG9jYWxTdG9yYWdlU2VydmljZSkge1xyXG5cclxuICB9XHJcbiAgZ2V0PFQ+KHVybDogc3RyaW5nLCBwYXJhbXNRPzogSHR0cFBhcmFtcyk6IE9ic2VydmFibGU8VD4ge1xyXG4gICAgdGhpcy5wcm9jZXNzRXhlY3V0aW9uKCk7XHJcbiAgICByZXR1cm4gdGhpcy5odHRwLmdldDxUPih1cmwsIHsgcGFyYW1zOiBwYXJhbXNRIH0pO1xyXG4gIH1cclxuXHJcbiAgcG9zdDxUPih1cmw6IHN0cmluZywgYm9keTogYW55LCBwYXJhbXNRPzogSHR0cFBhcmFtcyk6IE9ic2VydmFibGU8VD4ge1xyXG4gICAgdGhpcy5wcm9jZXNzRXhlY3V0aW9uKCk7XHJcbiAgICByZXR1cm4gdGhpcy5odHRwLnBvc3Q8VD4odXJsLCBib2R5LCB7IHBhcmFtczogcGFyYW1zUSB9KTtcclxuICB9XHJcblxyXG4gIHB1dDxUPih1cmw6IHN0cmluZywgYm9keTogYW55KTogT2JzZXJ2YWJsZTxUPiB7XHJcbiAgICB0aGlzLnByb2Nlc3NFeGVjdXRpb24oKTtcclxuICAgIHJldHVybiB0aGlzLmh0dHAucHV0PFQ+KHVybCwgYm9keSk7XHJcbiAgfVxyXG5cclxuICBkZWxldGU8VD4odXJsOiBzdHJpbmcpOiBPYnNlcnZhYmxlPFQ+IHtcclxuICAgIHRoaXMucHJvY2Vzc0V4ZWN1dGlvbigpO1xyXG4gICAgcmV0dXJuIHRoaXMuaHR0cC5kZWxldGU8VD4odXJsKTtcclxuICB9XHJcblxyXG4gIHBhdGNoPFQ+KHVybDogc3RyaW5nLCBib2R5OiBzdHJpbmcpOiBPYnNlcnZhYmxlPFQ+IHtcclxuICAgIHRoaXMucHJvY2Vzc0V4ZWN1dGlvbigpO1xyXG4gICAgcmV0dXJuIHRoaXMuaHR0cC5wYXRjaDxUPih1cmwsIGJvZHkpO1xyXG4gIH1cclxuXHJcbiAgcHJvY2Vzc0V4ZWN1dGlvbiA9ICgpID0+IHtcclxuICAgIGlmIChzZXNzaW9uU3RvcmFnZS5nZXRJdGVtKCdzZXNzaW9uJykgIT0gbnVsbCAmJlxyXG4gICAgICAodGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ3Nlc3Npb24nKSA9PSBudWxsIHx8XHJcbiAgICAgICAgdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ3Nlc3Npb24nKSA9PT0gJycpKSB7XHJcbiAgICAgIHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2Uuc2V0KCdzZXNzaW9uJywgc2Vzc2lvblN0b3JhZ2UuZ2V0SXRlbSgnc2Vzc2lvbicpKTtcclxuICAgIH1cclxuXHJcbiAgICBpZiAodGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ3Nlc3Npb24nKSAhPSBudWxsICYmXHJcbiAgICAgIHNlc3Npb25TdG9yYWdlLmdldEl0ZW0oJ3Nlc3Npb24nKSA9PSBudWxsKSB7XHJcbiAgICAgIC8vTm93IHdlIHJlbW92ZSBsb2NhbFN0b3JhZ2UgZm9yIHNlc3Npb24gaWYgc2Vzc2lvblN0b3JhZ2UgZG9lcyBub3QgaGF2ZSBzZXNzaW9uXHJcbiAgICAgIHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UucmVtb3ZlKCdzZXNzaW9uJyk7XHJcbiAgICB9XHJcblxyXG4gICAgaWYgKCh0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnc2Vzc2lvbicpICE9IG51bGwgJiYgc2Vzc2lvblN0b3JhZ2UuZ2V0SXRlbSgnc2Vzc2lvbicpICE9IG51bGwpICYmICh0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnc2Vzc2lvbicpICE9IHNlc3Npb25TdG9yYWdlLmdldEl0ZW0oJ3Nlc3Npb24nKSkpIHtcclxuICAgICAgc2Vzc2lvblN0b3JhZ2Uuc2V0SXRlbSgnc2Vzc2lvbicsIHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdzZXNzaW9uJykpO1xyXG4gICAgfVxyXG5cclxuICB9XHJcbn1cclxuIl19