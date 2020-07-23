/**
 * @fileoverview added by tsickle
 * Generated from: lib/services/httpconfiguration/httpcall.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import * as i0 from "@angular/core";
import * as i1 from "@angular/common/http";
export class HttpcallService {
    /**
     * @param {?} http
     */
    constructor(http) {
        this.http = http;
    }
    /**
     * @template T
     * @param {?} url
     * @param {?=} paramsQ
     * @return {?}
     */
    get(url, paramsQ) {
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
        return this.http.post(url, body, { params: paramsQ });
    }
    /**
     * @template T
     * @param {?} url
     * @param {?} body
     * @return {?}
     */
    put(url, body) {
        return this.http.put(url, body);
    }
    /**
     * @template T
     * @param {?} url
     * @return {?}
     */
    delete(url) {
        return this.http.delete(url);
    }
    /**
     * @template T
     * @param {?} url
     * @param {?} body
     * @return {?}
     */
    patch(url, body) {
        return this.http.patch(url, body);
    }
}
HttpcallService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
/** @nocollapse */
HttpcallService.ctorParameters = () => [
    { type: HttpClient }
];
/** @nocollapse */ HttpcallService.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function HttpcallService_Factory() { return new HttpcallService(i0.ɵɵinject(i1.HttpClient)); }, token: HttpcallService, providedIn: "root" });
if (false) {
    /**
     * @type {?}
     * @private
     */
    HttpcallService.prototype.http;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiaHR0cGNhbGwuc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvc2VydmljZXMvaHR0cGNvbmZpZ3VyYXRpb24vaHR0cGNhbGwuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDM0MsT0FBTyxFQUFFLFVBQVUsRUFBYyxNQUFNLHNCQUFzQixDQUFDOzs7QUFNOUQsTUFBTSxPQUFPLGVBQWU7Ozs7SUFFMUIsWUFBb0IsSUFBZ0I7UUFBaEIsU0FBSSxHQUFKLElBQUksQ0FBWTtJQUVwQyxDQUFDOzs7Ozs7O0lBQ0QsR0FBRyxDQUFJLEdBQVcsRUFBRSxPQUFvQjtRQUVwQyxPQUFPLElBQUksQ0FBQyxJQUFJLENBQUMsR0FBRyxDQUFJLEdBQUcsRUFBRSxFQUFFLE1BQU0sRUFBRSxPQUFPLEVBQUUsQ0FBQyxDQUFDO0lBQ3RELENBQUM7Ozs7Ozs7O0lBRUQsSUFBSSxDQUFJLEdBQVcsRUFBRSxJQUFTLEVBQUUsT0FBb0I7UUFDaEQsT0FBTyxJQUFJLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBSSxHQUFHLEVBQUUsSUFBSSxFQUFFLEVBQUUsTUFBTSxFQUFFLE9BQU8sRUFBRSxDQUFDLENBQUM7SUFDN0QsQ0FBQzs7Ozs7OztJQUVELEdBQUcsQ0FBSSxHQUFXLEVBQUUsSUFBUztRQUN6QixPQUFPLElBQUksQ0FBQyxJQUFJLENBQUMsR0FBRyxDQUFJLEdBQUcsRUFBRSxJQUFJLENBQUMsQ0FBQztJQUN2QyxDQUFDOzs7Ozs7SUFFRCxNQUFNLENBQUksR0FBVztRQUNqQixPQUFPLElBQUksQ0FBQyxJQUFJLENBQUMsTUFBTSxDQUFJLEdBQUcsQ0FBQyxDQUFDO0lBQ3BDLENBQUM7Ozs7Ozs7SUFFRCxLQUFLLENBQUksR0FBVyxFQUFFLElBQVk7UUFDOUIsT0FBTyxJQUFJLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBSSxHQUFHLEVBQUUsSUFBSSxDQUFDLENBQUM7SUFDekMsQ0FBQzs7O1lBM0JGLFVBQVUsU0FBQztnQkFDVixVQUFVLEVBQUUsTUFBTTthQUNuQjs7OztZQUxRLFVBQVU7Ozs7Ozs7O0lBUUwsK0JBQXdCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgSW5qZWN0YWJsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xuaW1wb3J0IHsgSHR0cENsaWVudCwgSHR0cFBhcmFtcyB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbi9odHRwJztcbmltcG9ydCB7IE9ic2VydmFibGUgfSBmcm9tICdyeGpzJztcblxuQEluamVjdGFibGUoe1xuICBwcm92aWRlZEluOiAncm9vdCdcbn0pXG5leHBvcnQgY2xhc3MgSHR0cGNhbGxTZXJ2aWNlIHtcblxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGh0dHA6IEh0dHBDbGllbnQpIHtcblxuICB9XG4gIGdldDxUPih1cmw6IHN0cmluZywgcGFyYW1zUT86IEh0dHBQYXJhbXMpOiBPYnNlcnZhYmxlPFQ+IHtcblxuICAgICAgcmV0dXJuIHRoaXMuaHR0cC5nZXQ8VD4odXJsLCB7IHBhcmFtczogcGFyYW1zUSB9KTtcbiAgfVxuXG4gIHBvc3Q8VD4odXJsOiBzdHJpbmcsIGJvZHk6IGFueSwgcGFyYW1zUT86IEh0dHBQYXJhbXMpOiBPYnNlcnZhYmxlPFQ+IHtcbiAgICAgIHJldHVybiB0aGlzLmh0dHAucG9zdDxUPih1cmwsIGJvZHksIHsgcGFyYW1zOiBwYXJhbXNRIH0pO1xuICB9XG5cbiAgcHV0PFQ+KHVybDogc3RyaW5nLCBib2R5OiBhbnkpOiBPYnNlcnZhYmxlPFQ+IHtcbiAgICAgIHJldHVybiB0aGlzLmh0dHAucHV0PFQ+KHVybCwgYm9keSk7XG4gIH1cblxuICBkZWxldGU8VD4odXJsOiBzdHJpbmcpOiBPYnNlcnZhYmxlPFQ+IHtcbiAgICAgIHJldHVybiB0aGlzLmh0dHAuZGVsZXRlPFQ+KHVybCk7XG4gIH1cblxuICBwYXRjaDxUPih1cmw6IHN0cmluZywgYm9keTogc3RyaW5nKTogT2JzZXJ2YWJsZTxUPiB7XG4gICAgICByZXR1cm4gdGhpcy5odHRwLnBhdGNoPFQ+KHVybCwgYm9keSk7XG4gIH1cbn1cbiJdfQ==