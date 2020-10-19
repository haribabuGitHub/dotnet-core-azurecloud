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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiaHR0cGNhbGwuc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvc2VydmljZXMvaHR0cGNvbmZpZ3VyYXRpb24vaHR0cGNhbGwuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxtQkFBbUIsRUFBRSxNQUFNLHlCQUF5QixDQUFDO0FBQzlELE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDM0MsT0FBTyxFQUFFLFVBQVUsRUFBYyxNQUFNLHNCQUFzQixDQUFDOzs7O0FBRzlEO0lBS0UseUJBQW9CLElBQWdCLEVBQVUsb0JBQXlDO1FBQXZGLGlCQUVDO1FBRm1CLFNBQUksR0FBSixJQUFJLENBQVk7UUFBVSx5QkFBb0IsR0FBcEIsb0JBQW9CLENBQXFCO1FBNEJ2RixxQkFBZ0I7OztRQUFHO1lBQ2pCLElBQUksY0FBYyxDQUFDLE9BQU8sQ0FBQyxTQUFTLENBQUMsSUFBSSxJQUFJO2dCQUMzQyxDQUFDLEtBQUksQ0FBQyxvQkFBb0IsQ0FBQyxHQUFHLENBQUMsU0FBUyxDQUFDLElBQUksSUFBSTtvQkFDL0MsS0FBSSxDQUFDLG9CQUFvQixDQUFDLEdBQUcsQ0FBQyxTQUFTLENBQUMsS0FBSyxFQUFFLENBQUMsRUFBRTtnQkFDcEQsS0FBSSxDQUFDLG9CQUFvQixDQUFDLEdBQUcsQ0FBQyxTQUFTLEVBQUUsY0FBYyxDQUFDLE9BQU8sQ0FBQyxTQUFTLENBQUMsQ0FBQyxDQUFDO2FBQzdFO1lBRUQsSUFBSSxLQUFJLENBQUMsb0JBQW9CLENBQUMsR0FBRyxDQUFDLFNBQVMsQ0FBQyxJQUFJLElBQUk7Z0JBQ2xELGNBQWMsQ0FBQyxPQUFPLENBQUMsU0FBUyxDQUFDLElBQUksSUFBSSxFQUFFO2dCQUMzQyxnRkFBZ0Y7Z0JBQ2hGLEtBQUksQ0FBQyxvQkFBb0IsQ0FBQyxNQUFNLENBQUMsU0FBUyxDQUFDLENBQUM7YUFDN0M7WUFFRCxJQUFJLENBQUMsS0FBSSxDQUFDLG9CQUFvQixDQUFDLEdBQUcsQ0FBQyxTQUFTLENBQUMsSUFBSSxJQUFJLElBQUksY0FBYyxDQUFDLE9BQU8sQ0FBQyxTQUFTLENBQUMsSUFBSSxJQUFJLENBQUMsSUFBSSxDQUFDLEtBQUksQ0FBQyxvQkFBb0IsQ0FBQyxHQUFHLENBQUMsU0FBUyxDQUFDLElBQUksY0FBYyxDQUFDLE9BQU8sQ0FBQyxTQUFTLENBQUMsQ0FBQyxFQUFFO2dCQUN0TCxjQUFjLENBQUMsT0FBTyxDQUFDLFNBQVMsRUFBRSxLQUFJLENBQUMsb0JBQW9CLENBQUMsR0FBRyxDQUFDLFNBQVMsQ0FBQyxDQUFDLENBQUM7YUFDN0U7UUFFSCxDQUFDLEVBQUE7SUEzQ0QsQ0FBQzs7Ozs7OztJQUNELDZCQUFHOzs7Ozs7SUFBSCxVQUFPLEdBQVcsRUFBRSxPQUFvQjtRQUN0QyxJQUFJLENBQUMsZ0JBQWdCLEVBQUUsQ0FBQztRQUN4QixPQUFPLElBQUksQ0FBQyxJQUFJLENBQUMsR0FBRyxDQUFJLEdBQUcsRUFBRSxFQUFFLE1BQU0sRUFBRSxPQUFPLEVBQUUsQ0FBQyxDQUFDO0lBQ3BELENBQUM7Ozs7Ozs7O0lBRUQsOEJBQUk7Ozs7Ozs7SUFBSixVQUFRLEdBQVcsRUFBRSxJQUFTLEVBQUUsT0FBb0I7UUFDbEQsSUFBSSxDQUFDLGdCQUFnQixFQUFFLENBQUM7UUFDeEIsT0FBTyxJQUFJLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBSSxHQUFHLEVBQUUsSUFBSSxFQUFFLEVBQUUsTUFBTSxFQUFFLE9BQU8sRUFBRSxDQUFDLENBQUM7SUFDM0QsQ0FBQzs7Ozs7OztJQUVELDZCQUFHOzs7Ozs7SUFBSCxVQUFPLEdBQVcsRUFBRSxJQUFTO1FBQzNCLElBQUksQ0FBQyxnQkFBZ0IsRUFBRSxDQUFDO1FBQ3hCLE9BQU8sSUFBSSxDQUFDLElBQUksQ0FBQyxHQUFHLENBQUksR0FBRyxFQUFFLElBQUksQ0FBQyxDQUFDO0lBQ3JDLENBQUM7Ozs7OztJQUVELGdDQUFNOzs7OztJQUFOLFVBQVUsR0FBVztRQUNuQixJQUFJLENBQUMsZ0JBQWdCLEVBQUUsQ0FBQztRQUN4QixPQUFPLElBQUksQ0FBQyxJQUFJLENBQUMsTUFBTSxDQUFJLEdBQUcsQ0FBQyxDQUFDO0lBQ2xDLENBQUM7Ozs7Ozs7SUFFRCwrQkFBSzs7Ozs7O0lBQUwsVUFBUyxHQUFXLEVBQUUsSUFBWTtRQUNoQyxJQUFJLENBQUMsZ0JBQWdCLEVBQUUsQ0FBQztRQUN4QixPQUFPLElBQUksQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFJLEdBQUcsRUFBRSxJQUFJLENBQUMsQ0FBQztJQUN2QyxDQUFDOztnQkEvQkYsVUFBVSxTQUFDO29CQUNWLFVBQVUsRUFBRSxNQUFNO2lCQUNuQjs7OztnQkFMUSxVQUFVO2dCQUZWLG1CQUFtQjs7OzBCQUE1QjtDQXdEQyxBQW5ERCxJQW1EQztTQWhEWSxlQUFlOzs7SUE4QjFCLDJDQWlCQzs7Ozs7SUE3Q1csK0JBQXdCOzs7OztJQUFFLCtDQUFpRCIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IExvY2FsU3RvcmFnZVNlcnZpY2UgfSBmcm9tICdhbmd1bGFyLTItbG9jYWwtc3RvcmFnZSc7XHJcbmltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgSHR0cENsaWVudCwgSHR0cFBhcmFtcyB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbi9odHRwJztcclxuaW1wb3J0IHsgT2JzZXJ2YWJsZSB9IGZyb20gJ3J4anMnO1xyXG5cclxuQEluamVjdGFibGUoe1xyXG4gIHByb3ZpZGVkSW46ICdyb290J1xyXG59KVxyXG5leHBvcnQgY2xhc3MgSHR0cGNhbGxTZXJ2aWNlIHtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBodHRwOiBIdHRwQ2xpZW50LCBwcml2YXRlIF9sb2NhbFN0b3JhZ2VTZXJ2aWNlOiBMb2NhbFN0b3JhZ2VTZXJ2aWNlKSB7XHJcblxyXG4gIH1cclxuICBnZXQ8VD4odXJsOiBzdHJpbmcsIHBhcmFtc1E/OiBIdHRwUGFyYW1zKTogT2JzZXJ2YWJsZTxUPiB7XHJcbiAgICB0aGlzLnByb2Nlc3NFeGVjdXRpb24oKTtcclxuICAgIHJldHVybiB0aGlzLmh0dHAuZ2V0PFQ+KHVybCwgeyBwYXJhbXM6IHBhcmFtc1EgfSk7XHJcbiAgfVxyXG5cclxuICBwb3N0PFQ+KHVybDogc3RyaW5nLCBib2R5OiBhbnksIHBhcmFtc1E/OiBIdHRwUGFyYW1zKTogT2JzZXJ2YWJsZTxUPiB7XHJcbiAgICB0aGlzLnByb2Nlc3NFeGVjdXRpb24oKTtcclxuICAgIHJldHVybiB0aGlzLmh0dHAucG9zdDxUPih1cmwsIGJvZHksIHsgcGFyYW1zOiBwYXJhbXNRIH0pO1xyXG4gIH1cclxuXHJcbiAgcHV0PFQ+KHVybDogc3RyaW5nLCBib2R5OiBhbnkpOiBPYnNlcnZhYmxlPFQ+IHtcclxuICAgIHRoaXMucHJvY2Vzc0V4ZWN1dGlvbigpO1xyXG4gICAgcmV0dXJuIHRoaXMuaHR0cC5wdXQ8VD4odXJsLCBib2R5KTtcclxuICB9XHJcblxyXG4gIGRlbGV0ZTxUPih1cmw6IHN0cmluZyk6IE9ic2VydmFibGU8VD4ge1xyXG4gICAgdGhpcy5wcm9jZXNzRXhlY3V0aW9uKCk7XHJcbiAgICByZXR1cm4gdGhpcy5odHRwLmRlbGV0ZTxUPih1cmwpO1xyXG4gIH1cclxuXHJcbiAgcGF0Y2g8VD4odXJsOiBzdHJpbmcsIGJvZHk6IHN0cmluZyk6IE9ic2VydmFibGU8VD4ge1xyXG4gICAgdGhpcy5wcm9jZXNzRXhlY3V0aW9uKCk7XHJcbiAgICByZXR1cm4gdGhpcy5odHRwLnBhdGNoPFQ+KHVybCwgYm9keSk7XHJcbiAgfVxyXG5cclxuICBwcm9jZXNzRXhlY3V0aW9uID0gKCkgPT4ge1xyXG4gICAgaWYgKHNlc3Npb25TdG9yYWdlLmdldEl0ZW0oJ3Nlc3Npb24nKSAhPSBudWxsICYmXHJcbiAgICAgICh0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnc2Vzc2lvbicpID09IG51bGwgfHxcclxuICAgICAgICB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnc2Vzc2lvbicpID09PSAnJykpIHtcclxuICAgICAgdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5zZXQoJ3Nlc3Npb24nLCBzZXNzaW9uU3RvcmFnZS5nZXRJdGVtKCdzZXNzaW9uJykpO1xyXG4gICAgfVxyXG5cclxuICAgIGlmICh0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnc2Vzc2lvbicpICE9IG51bGwgJiZcclxuICAgICAgc2Vzc2lvblN0b3JhZ2UuZ2V0SXRlbSgnc2Vzc2lvbicpID09IG51bGwpIHtcclxuICAgICAgLy9Ob3cgd2UgcmVtb3ZlIGxvY2FsU3RvcmFnZSBmb3Igc2Vzc2lvbiBpZiBzZXNzaW9uU3RvcmFnZSBkb2VzIG5vdCBoYXZlIHNlc3Npb25cclxuICAgICAgdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5yZW1vdmUoJ3Nlc3Npb24nKTtcclxuICAgIH1cclxuXHJcbiAgICBpZiAoKHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdzZXNzaW9uJykgIT0gbnVsbCAmJiBzZXNzaW9uU3RvcmFnZS5nZXRJdGVtKCdzZXNzaW9uJykgIT0gbnVsbCkgJiYgKHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdzZXNzaW9uJykgIT0gc2Vzc2lvblN0b3JhZ2UuZ2V0SXRlbSgnc2Vzc2lvbicpKSkge1xyXG4gICAgICBzZXNzaW9uU3RvcmFnZS5zZXRJdGVtKCdzZXNzaW9uJywgdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ3Nlc3Npb24nKSk7XHJcbiAgICB9XHJcblxyXG4gIH1cclxufVxyXG4iXX0=