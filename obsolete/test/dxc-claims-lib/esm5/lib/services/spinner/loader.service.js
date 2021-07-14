/**
 * @fileoverview added by tsickle
 * Generated from: lib/services/spinner/loader.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Injectable } from '@angular/core';
import { Subject } from 'rxjs';
import * as i0 from "@angular/core";
/**
 * @record
 */
function LoaderState() { }
if (false) {
    /** @type {?} */
    LoaderState.prototype.show;
}
var LoaderService = /** @class */ (function () {
    function LoaderService() {
        this.loaderSubject = new Subject();
        this.loaderState = this.loaderSubject.asObservable();
    }
    /**
     * @return {?}
     */
    LoaderService.prototype.show = /**
     * @return {?}
     */
    function () {
        this.loaderSubject.next({ show: true });
    };
    /**
     * @return {?}
     */
    LoaderService.prototype.hide = /**
     * @return {?}
     */
    function () {
        this.loaderSubject.next({ show: false });
    };
    LoaderService.decorators = [
        { type: Injectable, args: [{
                    providedIn: 'root'
                },] }
    ];
    /** @nocollapse */
    LoaderService.ctorParameters = function () { return []; };
    /** @nocollapse */ LoaderService.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function LoaderService_Factory() { return new LoaderService(); }, token: LoaderService, providedIn: "root" });
    return LoaderService;
}());
export { LoaderService };
if (false) {
    /**
     * @type {?}
     * @private
     */
    LoaderService.prototype.loaderSubject;
    /** @type {?} */
    LoaderService.prototype.loaderState;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibG9hZGVyLnNlcnZpY2UuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9zZXJ2aWNlcy9zcGlubmVyL2xvYWRlci5zZXJ2aWNlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUMzQyxPQUFPLEVBQUUsT0FBTyxFQUFFLE1BQU0sTUFBTSxDQUFDOzs7OztBQUUvQiwwQkFFQzs7O0lBREMsMkJBQWM7O0FBR2hCO0lBS0U7UUFEUSxrQkFBYSxHQUFHLElBQUksT0FBTyxFQUFlLENBQUM7UUFBRSxnQkFBVyxHQUFHLElBQUksQ0FBQyxhQUFhLENBQUMsWUFBWSxFQUFFLENBQUM7SUFDckYsQ0FBQzs7OztJQUNqQiw0QkFBSTs7O0lBQUo7UUFDRSxJQUFJLENBQUMsYUFBYSxDQUFDLElBQUksQ0FBQyxFQUFFLElBQUksRUFBRSxJQUFJLEVBQUUsQ0FBQyxDQUFDO0lBQzFDLENBQUM7Ozs7SUFDRCw0QkFBSTs7O0lBQUo7UUFDRSxJQUFJLENBQUMsYUFBYSxDQUFDLElBQUksQ0FBQyxFQUFFLElBQUksRUFBRSxLQUFLLEVBQUUsQ0FBQyxDQUFDO0lBQzNDLENBQUM7O2dCQVhGLFVBQVUsU0FBQztvQkFDVixVQUFVLEVBQUUsTUFBTTtpQkFDbkI7Ozs7O3dCQVREO0NBbUJDLEFBWkQsSUFZQztTQVRZLGFBQWE7Ozs7OztJQUN4QixzQ0FBbUQ7O0lBQUUsb0NBQWdEIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgSW5qZWN0YWJsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBTdWJqZWN0IH0gZnJvbSAncnhqcyc7XHJcblxyXG5pbnRlcmZhY2UgTG9hZGVyU3RhdGUge1xyXG4gIHNob3c6IGJvb2xlYW47XHJcbn1cclxuXHJcbkBJbmplY3RhYmxlKHtcclxuICBwcm92aWRlZEluOiAncm9vdCdcclxufSlcclxuZXhwb3J0IGNsYXNzIExvYWRlclNlcnZpY2Uge1xyXG4gIHByaXZhdGUgbG9hZGVyU3ViamVjdCA9IG5ldyBTdWJqZWN0PExvYWRlclN0YXRlPigpOyAgbG9hZGVyU3RhdGUgPSB0aGlzLmxvYWRlclN1YmplY3QuYXNPYnNlcnZhYmxlKCk7XHJcbiAgY29uc3RydWN0b3IoKSB7IH1cclxuICBzaG93KCkge1xyXG4gICAgdGhpcy5sb2FkZXJTdWJqZWN0Lm5leHQoeyBzaG93OiB0cnVlIH0pO1xyXG4gIH1cclxuICBoaWRlKCkge1xyXG4gICAgdGhpcy5sb2FkZXJTdWJqZWN0Lm5leHQoeyBzaG93OiBmYWxzZSB9KTtcclxuICB9XHJcbn1cclxuIl19