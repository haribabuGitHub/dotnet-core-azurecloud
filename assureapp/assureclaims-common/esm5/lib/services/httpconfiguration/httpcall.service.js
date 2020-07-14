/**
 * @fileoverview added by tsickle
 * Generated from: lib/services/httpconfiguration/httpcall.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import * as i0 from "@angular/core";
import * as i1 from "@angular/common/http";
var HttpcallService = /** @class */ (function () {
    function HttpcallService(http) {
        this.http = http;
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
        return this.http.patch(url, body);
    };
    HttpcallService.decorators = [
        { type: Injectable, args: [{
                    providedIn: 'root'
                },] }
    ];
    /** @nocollapse */
    HttpcallService.ctorParameters = function () { return [
        { type: HttpClient }
    ]; };
    /** @nocollapse */ HttpcallService.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function HttpcallService_Factory() { return new HttpcallService(i0.ɵɵinject(i1.HttpClient)); }, token: HttpcallService, providedIn: "root" });
    return HttpcallService;
}());
export { HttpcallService };
if (false) {
    /**
     * @type {?}
     * @private
     */
    HttpcallService.prototype.http;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiaHR0cGNhbGwuc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvc2VydmljZXMvaHR0cGNvbmZpZ3VyYXRpb24vaHR0cGNhbGwuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDM0MsT0FBTyxFQUFFLFVBQVUsRUFBYyxNQUFNLHNCQUFzQixDQUFDOzs7QUFHOUQ7SUFLRSx5QkFBb0IsSUFBZ0I7UUFBaEIsU0FBSSxHQUFKLElBQUksQ0FBWTtJQUVwQyxDQUFDOzs7Ozs7O0lBQ0QsNkJBQUc7Ozs7OztJQUFILFVBQU8sR0FBVyxFQUFFLE9BQW9CO1FBRXBDLE9BQU8sSUFBSSxDQUFDLElBQUksQ0FBQyxHQUFHLENBQUksR0FBRyxFQUFFLEVBQUUsTUFBTSxFQUFFLE9BQU8sRUFBRSxDQUFDLENBQUM7SUFDdEQsQ0FBQzs7Ozs7Ozs7SUFFRCw4QkFBSTs7Ozs7OztJQUFKLFVBQVEsR0FBVyxFQUFFLElBQVMsRUFBRSxPQUFvQjtRQUNoRCxPQUFPLElBQUksQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFJLEdBQUcsRUFBRSxJQUFJLEVBQUUsRUFBRSxNQUFNLEVBQUUsT0FBTyxFQUFFLENBQUMsQ0FBQztJQUM3RCxDQUFDOzs7Ozs7O0lBRUQsNkJBQUc7Ozs7OztJQUFILFVBQU8sR0FBVyxFQUFFLElBQVM7UUFDekIsT0FBTyxJQUFJLENBQUMsSUFBSSxDQUFDLEdBQUcsQ0FBSSxHQUFHLEVBQUUsSUFBSSxDQUFDLENBQUM7SUFDdkMsQ0FBQzs7Ozs7O0lBRUQsZ0NBQU07Ozs7O0lBQU4sVUFBVSxHQUFXO1FBQ2pCLE9BQU8sSUFBSSxDQUFDLElBQUksQ0FBQyxNQUFNLENBQUksR0FBRyxDQUFDLENBQUM7SUFDcEMsQ0FBQzs7Ozs7OztJQUVELCtCQUFLOzs7Ozs7SUFBTCxVQUFTLEdBQVcsRUFBRSxJQUFZO1FBQzlCLE9BQU8sSUFBSSxDQUFDLElBQUksQ0FBQyxLQUFLLENBQUksR0FBRyxFQUFFLElBQUksQ0FBQyxDQUFDO0lBQ3pDLENBQUM7O2dCQTNCRixVQUFVLFNBQUM7b0JBQ1YsVUFBVSxFQUFFLE1BQU07aUJBQ25COzs7O2dCQUxRLFVBQVU7OzswQkFEbkI7Q0FnQ0MsQUE1QkQsSUE0QkM7U0F6QlksZUFBZTs7Ozs7O0lBRWQsK0JBQXdCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgSW5qZWN0YWJsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xuaW1wb3J0IHsgSHR0cENsaWVudCwgSHR0cFBhcmFtcyB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbi9odHRwJztcbmltcG9ydCB7IE9ic2VydmFibGUgfSBmcm9tICdyeGpzJztcblxuQEluamVjdGFibGUoe1xuICBwcm92aWRlZEluOiAncm9vdCdcbn0pXG5leHBvcnQgY2xhc3MgSHR0cGNhbGxTZXJ2aWNlIHtcblxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGh0dHA6IEh0dHBDbGllbnQpIHtcblxuICB9XG4gIGdldDxUPih1cmw6IHN0cmluZywgcGFyYW1zUT86IEh0dHBQYXJhbXMpOiBPYnNlcnZhYmxlPFQ+IHtcblxuICAgICAgcmV0dXJuIHRoaXMuaHR0cC5nZXQ8VD4odXJsLCB7IHBhcmFtczogcGFyYW1zUSB9KTtcbiAgfVxuXG4gIHBvc3Q8VD4odXJsOiBzdHJpbmcsIGJvZHk6IGFueSwgcGFyYW1zUT86IEh0dHBQYXJhbXMpOiBPYnNlcnZhYmxlPFQ+IHtcbiAgICAgIHJldHVybiB0aGlzLmh0dHAucG9zdDxUPih1cmwsIGJvZHksIHsgcGFyYW1zOiBwYXJhbXNRIH0pO1xuICB9XG5cbiAgcHV0PFQ+KHVybDogc3RyaW5nLCBib2R5OiBhbnkpOiBPYnNlcnZhYmxlPFQ+IHtcbiAgICAgIHJldHVybiB0aGlzLmh0dHAucHV0PFQ+KHVybCwgYm9keSk7XG4gIH1cblxuICBkZWxldGU8VD4odXJsOiBzdHJpbmcpOiBPYnNlcnZhYmxlPFQ+IHtcbiAgICAgIHJldHVybiB0aGlzLmh0dHAuZGVsZXRlPFQ+KHVybCk7XG4gIH1cblxuICBwYXRjaDxUPih1cmw6IHN0cmluZywgYm9keTogc3RyaW5nKTogT2JzZXJ2YWJsZTxUPiB7XG4gICAgICByZXR1cm4gdGhpcy5odHRwLnBhdGNoPFQ+KHVybCwgYm9keSk7XG4gIH1cbn1cbiJdfQ==