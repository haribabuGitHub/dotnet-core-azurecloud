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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiaHR0cGNhbGwuc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvc2VydmljZXMvaHR0cGNvbmZpZ3VyYXRpb24vaHR0cGNhbGwuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDM0MsT0FBTyxFQUFFLFVBQVUsRUFBYyxNQUFNLHNCQUFzQixDQUFDOzs7QUFHOUQ7SUFLRSx5QkFBb0IsSUFBZ0I7UUFBaEIsU0FBSSxHQUFKLElBQUksQ0FBWTtJQUVwQyxDQUFDOzs7Ozs7O0lBQ0QsNkJBQUc7Ozs7OztJQUFILFVBQU8sR0FBVyxFQUFFLE9BQW9CO1FBRXBDLE9BQU8sSUFBSSxDQUFDLElBQUksQ0FBQyxHQUFHLENBQUksR0FBRyxFQUFFLEVBQUUsTUFBTSxFQUFFLE9BQU8sRUFBRSxDQUFDLENBQUM7SUFDdEQsQ0FBQzs7Ozs7Ozs7SUFFRCw4QkFBSTs7Ozs7OztJQUFKLFVBQVEsR0FBVyxFQUFFLElBQVMsRUFBRSxPQUFvQjtRQUNoRCxPQUFPLElBQUksQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFJLEdBQUcsRUFBRSxJQUFJLEVBQUUsRUFBRSxNQUFNLEVBQUUsT0FBTyxFQUFFLENBQUMsQ0FBQztJQUM3RCxDQUFDOzs7Ozs7O0lBRUQsNkJBQUc7Ozs7OztJQUFILFVBQU8sR0FBVyxFQUFFLElBQVM7UUFDekIsT0FBTyxJQUFJLENBQUMsSUFBSSxDQUFDLEdBQUcsQ0FBSSxHQUFHLEVBQUUsSUFBSSxDQUFDLENBQUM7SUFDdkMsQ0FBQzs7Ozs7O0lBRUQsZ0NBQU07Ozs7O0lBQU4sVUFBVSxHQUFXO1FBQ2pCLE9BQU8sSUFBSSxDQUFDLElBQUksQ0FBQyxNQUFNLENBQUksR0FBRyxDQUFDLENBQUM7SUFDcEMsQ0FBQzs7Ozs7OztJQUVELCtCQUFLOzs7Ozs7SUFBTCxVQUFTLEdBQVcsRUFBRSxJQUFZO1FBQzlCLE9BQU8sSUFBSSxDQUFDLElBQUksQ0FBQyxLQUFLLENBQUksR0FBRyxFQUFFLElBQUksQ0FBQyxDQUFDO0lBQ3pDLENBQUM7O2dCQTNCRixVQUFVLFNBQUM7b0JBQ1YsVUFBVSxFQUFFLE1BQU07aUJBQ25COzs7O2dCQUxRLFVBQVU7OzswQkFEbkI7Q0FnQ0MsQUE1QkQsSUE0QkM7U0F6QlksZUFBZTs7Ozs7O0lBRWQsK0JBQXdCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgSW5qZWN0YWJsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBIdHRwQ2xpZW50LCBIdHRwUGFyYW1zIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBPYnNlcnZhYmxlIH0gZnJvbSAncnhqcyc7XHJcblxyXG5ASW5qZWN0YWJsZSh7XHJcbiAgcHJvdmlkZWRJbjogJ3Jvb3QnXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBIdHRwY2FsbFNlcnZpY2Uge1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGh0dHA6IEh0dHBDbGllbnQpIHtcclxuXHJcbiAgfVxyXG4gIGdldDxUPih1cmw6IHN0cmluZywgcGFyYW1zUT86IEh0dHBQYXJhbXMpOiBPYnNlcnZhYmxlPFQ+IHtcclxuXHJcbiAgICAgIHJldHVybiB0aGlzLmh0dHAuZ2V0PFQ+KHVybCwgeyBwYXJhbXM6IHBhcmFtc1EgfSk7XHJcbiAgfVxyXG5cclxuICBwb3N0PFQ+KHVybDogc3RyaW5nLCBib2R5OiBhbnksIHBhcmFtc1E/OiBIdHRwUGFyYW1zKTogT2JzZXJ2YWJsZTxUPiB7XHJcbiAgICAgIHJldHVybiB0aGlzLmh0dHAucG9zdDxUPih1cmwsIGJvZHksIHsgcGFyYW1zOiBwYXJhbXNRIH0pO1xyXG4gIH1cclxuXHJcbiAgcHV0PFQ+KHVybDogc3RyaW5nLCBib2R5OiBhbnkpOiBPYnNlcnZhYmxlPFQ+IHtcclxuICAgICAgcmV0dXJuIHRoaXMuaHR0cC5wdXQ8VD4odXJsLCBib2R5KTtcclxuICB9XHJcblxyXG4gIGRlbGV0ZTxUPih1cmw6IHN0cmluZyk6IE9ic2VydmFibGU8VD4ge1xyXG4gICAgICByZXR1cm4gdGhpcy5odHRwLmRlbGV0ZTxUPih1cmwpO1xyXG4gIH1cclxuXHJcbiAgcGF0Y2g8VD4odXJsOiBzdHJpbmcsIGJvZHk6IHN0cmluZyk6IE9ic2VydmFibGU8VD4ge1xyXG4gICAgICByZXR1cm4gdGhpcy5odHRwLnBhdGNoPFQ+KHVybCwgYm9keSk7XHJcbiAgfVxyXG59XHJcbiJdfQ==