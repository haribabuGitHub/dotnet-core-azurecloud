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
export class HttpcallService {
    /**
     * @param {?} http
     * @param {?} _localStorageService
     */
    constructor(http, _localStorageService) {
        this.http = http;
        this._localStorageService = _localStorageService;
        this.processExecution = (/**
         * @return {?}
         */
        () => {
            if (sessionStorage.getItem('session') != null &&
                (this._localStorageService.get('session') == null ||
                    this._localStorageService.get('session') === '')) {
                this._localStorageService.set('session', sessionStorage.getItem('session'));
            }
            if (this._localStorageService.get('session') != null &&
                sessionStorage.getItem('session') == null) {
                //Now we remove localStorage for session if sessionStorage does not have session
                this._localStorageService.remove('session');
            }
            if ((this._localStorageService.get('session') != null && sessionStorage.getItem('session') != null) && (this._localStorageService.get('session') != sessionStorage.getItem('session'))) {
                sessionStorage.setItem('session', this._localStorageService.get('session'));
            }
        });
    }
    /**
     * @template T
     * @param {?} url
     * @param {?=} paramsQ
     * @return {?}
     */
    get(url, paramsQ) {
        this.processExecution();
        return this.http.get(url, { params: paramsQ });
    }
    /**
     * @template T
     * @param {?} url
     * @param {?} body
     * @param {?=} paramsQ
     * @return {?}
     */
    post(url, body, paramsQ) {
        this.processExecution();
        return this.http.post(url, body, { params: paramsQ });
    }
    /**
     * @template T
     * @param {?} url
     * @param {?} body
     * @return {?}
     */
    put(url, body) {
        this.processExecution();
        return this.http.put(url, body);
    }
    /**
     * @template T
     * @param {?} url
     * @return {?}
     */
    delete(url) {
        this.processExecution();
        return this.http.delete(url);
    }
    /**
     * @template T
     * @param {?} url
     * @param {?} body
     * @return {?}
     */
    patch(url, body) {
        this.processExecution();
        return this.http.patch(url, body);
    }
    /**
     * @template T
     * @param {?} url
     * @param {?=} optionsData
     * @return {?}
     */
    getWithHeaders(url, optionsData) {
        return this.http.get(url, optionsData);
    }
    /**
     * @template T
     * @param {?} url
     * @param {?} body
     * @param {?=} optionsData
     * @return {?}
     */
    postWithHeaders(url, body, optionsData) {
        return this.http.post(url, body, optionsData);
    }
}
HttpcallService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
/** @nocollapse */
HttpcallService.ctorParameters = () => [
    { type: HttpClient },
    { type: LocalStorageService }
];
/** @nocollapse */ HttpcallService.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function HttpcallService_Factory() { return new HttpcallService(i0.ɵɵinject(i1.HttpClient), i0.ɵɵinject(i2.LocalStorageService)); }, token: HttpcallService, providedIn: "root" });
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiaHR0cGNhbGwuc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL3NlcnZpY2VzL2h0dHBjb25maWd1cmF0aW9uL2h0dHBjYWxsLnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSx5QkFBeUIsQ0FBQztBQUM5RCxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQzNDLE9BQU8sRUFBRSxVQUFVLEVBQWMsTUFBTSxzQkFBc0IsQ0FBQzs7OztBQU05RCxNQUFNLE9BQU8sZUFBZTs7Ozs7SUFFMUIsWUFBb0IsSUFBZ0IsRUFBVSxvQkFBeUM7UUFBbkUsU0FBSSxHQUFKLElBQUksQ0FBWTtRQUFVLHlCQUFvQixHQUFwQixvQkFBb0IsQ0FBcUI7UUFvQ3ZGLHFCQUFnQjs7O1FBQUcsR0FBRyxFQUFFO1lBQ3RCLElBQUksY0FBYyxDQUFDLE9BQU8sQ0FBQyxTQUFTLENBQUMsSUFBSSxJQUFJO2dCQUMzQyxDQUFDLElBQUksQ0FBQyxvQkFBb0IsQ0FBQyxHQUFHLENBQUMsU0FBUyxDQUFDLElBQUksSUFBSTtvQkFDL0MsSUFBSSxDQUFDLG9CQUFvQixDQUFDLEdBQUcsQ0FBQyxTQUFTLENBQUMsS0FBSyxFQUFFLENBQUMsRUFBRTtnQkFDcEQsSUFBSSxDQUFDLG9CQUFvQixDQUFDLEdBQUcsQ0FBQyxTQUFTLEVBQUUsY0FBYyxDQUFDLE9BQU8sQ0FBQyxTQUFTLENBQUMsQ0FBQyxDQUFDO2FBQzdFO1lBRUQsSUFBSSxJQUFJLENBQUMsb0JBQW9CLENBQUMsR0FBRyxDQUFDLFNBQVMsQ0FBQyxJQUFJLElBQUk7Z0JBQ2xELGNBQWMsQ0FBQyxPQUFPLENBQUMsU0FBUyxDQUFDLElBQUksSUFBSSxFQUFFO2dCQUMzQyxnRkFBZ0Y7Z0JBQ2hGLElBQUksQ0FBQyxvQkFBb0IsQ0FBQyxNQUFNLENBQUMsU0FBUyxDQUFDLENBQUM7YUFDN0M7WUFFRCxJQUFJLENBQUMsSUFBSSxDQUFDLG9CQUFvQixDQUFDLEdBQUcsQ0FBQyxTQUFTLENBQUMsSUFBSSxJQUFJLElBQUksY0FBYyxDQUFDLE9BQU8sQ0FBQyxTQUFTLENBQUMsSUFBSSxJQUFJLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBQyxvQkFBb0IsQ0FBQyxHQUFHLENBQUMsU0FBUyxDQUFDLElBQUksY0FBYyxDQUFDLE9BQU8sQ0FBQyxTQUFTLENBQUMsQ0FBQyxFQUFFO2dCQUN0TCxjQUFjLENBQUMsT0FBTyxDQUFDLFNBQVMsRUFBRSxJQUFJLENBQUMsb0JBQW9CLENBQUMsR0FBRyxDQUFDLFNBQVMsQ0FBQyxDQUFDLENBQUM7YUFDN0U7UUFFSCxDQUFDLEVBQUE7SUFuREQsQ0FBQzs7Ozs7OztJQUNELEdBQUcsQ0FBSSxHQUFXLEVBQUUsT0FBb0I7UUFDdEMsSUFBSSxDQUFDLGdCQUFnQixFQUFFLENBQUM7UUFDeEIsT0FBTyxJQUFJLENBQUMsSUFBSSxDQUFDLEdBQUcsQ0FBSSxHQUFHLEVBQUUsRUFBRSxNQUFNLEVBQUUsT0FBTyxFQUFFLENBQUMsQ0FBQztJQUNwRCxDQUFDOzs7Ozs7OztJQUVELElBQUksQ0FBSSxHQUFXLEVBQUUsSUFBUyxFQUFFLE9BQW9CO1FBQ2xELElBQUksQ0FBQyxnQkFBZ0IsRUFBRSxDQUFDO1FBQ3hCLE9BQU8sSUFBSSxDQUFDLElBQUksQ0FBQyxJQUFJLENBQUksR0FBRyxFQUFFLElBQUksRUFBRSxFQUFFLE1BQU0sRUFBRSxPQUFPLEVBQUUsQ0FBQyxDQUFDO0lBQzNELENBQUM7Ozs7Ozs7SUFFRCxHQUFHLENBQUksR0FBVyxFQUFFLElBQVM7UUFDM0IsSUFBSSxDQUFDLGdCQUFnQixFQUFFLENBQUM7UUFDeEIsT0FBTyxJQUFJLENBQUMsSUFBSSxDQUFDLEdBQUcsQ0FBSSxHQUFHLEVBQUUsSUFBSSxDQUFDLENBQUM7SUFDckMsQ0FBQzs7Ozs7O0lBRUQsTUFBTSxDQUFJLEdBQVc7UUFDbkIsSUFBSSxDQUFDLGdCQUFnQixFQUFFLENBQUM7UUFDeEIsT0FBTyxJQUFJLENBQUMsSUFBSSxDQUFDLE1BQU0sQ0FBSSxHQUFHLENBQUMsQ0FBQztJQUNsQyxDQUFDOzs7Ozs7O0lBRUQsS0FBSyxDQUFJLEdBQVcsRUFBRSxJQUFZO1FBQ2hDLElBQUksQ0FBQyxnQkFBZ0IsRUFBRSxDQUFDO1FBQ3hCLE9BQU8sSUFBSSxDQUFDLElBQUksQ0FBQyxLQUFLLENBQUksR0FBRyxFQUFFLElBQUksQ0FBQyxDQUFDO0lBQ3ZDLENBQUM7Ozs7Ozs7SUFFRCxjQUFjLENBQUksR0FBVyxFQUFFLFdBQW9CO1FBQ2pELE9BQU8sSUFBSSxDQUFDLElBQUksQ0FBQyxHQUFHLENBQUksR0FBRyxFQUFFLFdBQVcsQ0FBQyxDQUFDO0lBQzVDLENBQUM7Ozs7Ozs7O0lBRUQsZUFBZSxDQUFJLEdBQVcsRUFBRSxJQUFTLEVBQUUsV0FBb0I7UUFDN0QsT0FBTyxJQUFJLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBSSxHQUFHLEVBQUUsSUFBSSxFQUFFLFdBQVcsQ0FBQyxDQUFDO0lBQ25ELENBQUM7OztZQXZDRixVQUFVLFNBQUM7Z0JBQ1YsVUFBVSxFQUFFLE1BQU07YUFDbkI7Ozs7WUFMUSxVQUFVO1lBRlYsbUJBQW1COzs7OztJQThDMUIsMkNBaUJDOzs7OztJQXJEVywrQkFBd0I7Ozs7O0lBQUUsK0NBQWlEIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgTG9jYWxTdG9yYWdlU2VydmljZSB9IGZyb20gJ2FuZ3VsYXItMi1sb2NhbC1zdG9yYWdlJztcclxuaW1wb3J0IHsgSW5qZWN0YWJsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBIdHRwQ2xpZW50LCBIdHRwUGFyYW1zIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBPYnNlcnZhYmxlIH0gZnJvbSAncnhqcyc7XHJcblxyXG5ASW5qZWN0YWJsZSh7XHJcbiAgcHJvdmlkZWRJbjogJ3Jvb3QnXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBIdHRwY2FsbFNlcnZpY2Uge1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGh0dHA6IEh0dHBDbGllbnQsIHByaXZhdGUgX2xvY2FsU3RvcmFnZVNlcnZpY2U6IExvY2FsU3RvcmFnZVNlcnZpY2UpIHtcclxuXHJcbiAgfVxyXG4gIGdldDxUPih1cmw6IHN0cmluZywgcGFyYW1zUT86IEh0dHBQYXJhbXMpOiBPYnNlcnZhYmxlPFQ+IHtcclxuICAgIHRoaXMucHJvY2Vzc0V4ZWN1dGlvbigpO1xyXG4gICAgcmV0dXJuIHRoaXMuaHR0cC5nZXQ8VD4odXJsLCB7IHBhcmFtczogcGFyYW1zUSB9KTtcclxuICB9XHJcblxyXG4gIHBvc3Q8VD4odXJsOiBzdHJpbmcsIGJvZHk6IGFueSwgcGFyYW1zUT86IEh0dHBQYXJhbXMpOiBPYnNlcnZhYmxlPFQ+IHtcclxuICAgIHRoaXMucHJvY2Vzc0V4ZWN1dGlvbigpO1xyXG4gICAgcmV0dXJuIHRoaXMuaHR0cC5wb3N0PFQ+KHVybCwgYm9keSwgeyBwYXJhbXM6IHBhcmFtc1EgfSk7XHJcbiAgfVxyXG5cclxuICBwdXQ8VD4odXJsOiBzdHJpbmcsIGJvZHk6IGFueSk6IE9ic2VydmFibGU8VD4ge1xyXG4gICAgdGhpcy5wcm9jZXNzRXhlY3V0aW9uKCk7XHJcbiAgICByZXR1cm4gdGhpcy5odHRwLnB1dDxUPih1cmwsIGJvZHkpO1xyXG4gIH1cclxuXHJcbiAgZGVsZXRlPFQ+KHVybDogc3RyaW5nKTogT2JzZXJ2YWJsZTxUPiB7XHJcbiAgICB0aGlzLnByb2Nlc3NFeGVjdXRpb24oKTtcclxuICAgIHJldHVybiB0aGlzLmh0dHAuZGVsZXRlPFQ+KHVybCk7XHJcbiAgfVxyXG5cclxuICBwYXRjaDxUPih1cmw6IHN0cmluZywgYm9keTogc3RyaW5nKTogT2JzZXJ2YWJsZTxUPiB7XHJcbiAgICB0aGlzLnByb2Nlc3NFeGVjdXRpb24oKTtcclxuICAgIHJldHVybiB0aGlzLmh0dHAucGF0Y2g8VD4odXJsLCBib2R5KTtcclxuICB9XHJcblxyXG4gIGdldFdpdGhIZWFkZXJzPFQ+KHVybDogc3RyaW5nLCBvcHRpb25zRGF0YT86IG9iamVjdCk6IE9ic2VydmFibGU8VD4ge1xyXG4gICAgcmV0dXJuIHRoaXMuaHR0cC5nZXQ8VD4odXJsLCBvcHRpb25zRGF0YSk7XHJcbiAgfVxyXG5cclxuICBwb3N0V2l0aEhlYWRlcnM8VD4odXJsOiBzdHJpbmcsIGJvZHk6IGFueSwgb3B0aW9uc0RhdGE/OiBvYmplY3QpOiBPYnNlcnZhYmxlPFQ+IHtcclxuICAgIHJldHVybiB0aGlzLmh0dHAucG9zdDxUPih1cmwsIGJvZHksIG9wdGlvbnNEYXRhKTtcclxuICB9XHJcblxyXG4gIHByb2Nlc3NFeGVjdXRpb24gPSAoKSA9PiB7XHJcbiAgICBpZiAoc2Vzc2lvblN0b3JhZ2UuZ2V0SXRlbSgnc2Vzc2lvbicpICE9IG51bGwgJiZcclxuICAgICAgKHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdzZXNzaW9uJykgPT0gbnVsbCB8fFxyXG4gICAgICAgIHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdzZXNzaW9uJykgPT09ICcnKSkge1xyXG4gICAgICB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLnNldCgnc2Vzc2lvbicsIHNlc3Npb25TdG9yYWdlLmdldEl0ZW0oJ3Nlc3Npb24nKSk7XHJcbiAgICB9XHJcblxyXG4gICAgaWYgKHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdzZXNzaW9uJykgIT0gbnVsbCAmJlxyXG4gICAgICBzZXNzaW9uU3RvcmFnZS5nZXRJdGVtKCdzZXNzaW9uJykgPT0gbnVsbCkge1xyXG4gICAgICAvL05vdyB3ZSByZW1vdmUgbG9jYWxTdG9yYWdlIGZvciBzZXNzaW9uIGlmIHNlc3Npb25TdG9yYWdlIGRvZXMgbm90IGhhdmUgc2Vzc2lvblxyXG4gICAgICB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLnJlbW92ZSgnc2Vzc2lvbicpO1xyXG4gICAgfVxyXG5cclxuICAgIGlmICgodGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ3Nlc3Npb24nKSAhPSBudWxsICYmIHNlc3Npb25TdG9yYWdlLmdldEl0ZW0oJ3Nlc3Npb24nKSAhPSBudWxsKSAmJiAodGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ3Nlc3Npb24nKSAhPSBzZXNzaW9uU3RvcmFnZS5nZXRJdGVtKCdzZXNzaW9uJykpKSB7XHJcbiAgICAgIHNlc3Npb25TdG9yYWdlLnNldEl0ZW0oJ3Nlc3Npb24nLCB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnc2Vzc2lvbicpKTtcclxuICAgIH1cclxuXHJcbiAgfVxyXG59XHJcbiJdfQ==