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
export class LoaderService {
    constructor() {
        this.loaderSubject = new Subject();
        this.loaderState = this.loaderSubject.asObservable();
    }
    /**
     * @return {?}
     */
    show() {
        this.loaderSubject.next({ show: true });
    }
    /**
     * @return {?}
     */
    hide() {
        this.loaderSubject.next({ show: false });
    }
}
LoaderService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
/** @nocollapse */
LoaderService.ctorParameters = () => [];
/** @nocollapse */ LoaderService.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function LoaderService_Factory() { return new LoaderService(); }, token: LoaderService, providedIn: "root" });
if (false) {
    /**
     * @type {?}
     * @private
     */
    LoaderService.prototype.loaderSubject;
    /** @type {?} */
    LoaderService.prototype.loaderState;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibG9hZGVyLnNlcnZpY2UuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL3NlcnZpY2VzL3NwaW5uZXIvbG9hZGVyLnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQzNDLE9BQU8sRUFBRSxPQUFPLEVBQUUsTUFBTSxNQUFNLENBQUM7Ozs7O0FBRS9CLDBCQUVDOzs7SUFEQywyQkFBYzs7QUFNaEIsTUFBTSxPQUFPLGFBQWE7SUFFeEI7UUFEUSxrQkFBYSxHQUFHLElBQUksT0FBTyxFQUFlLENBQUM7UUFBRSxnQkFBVyxHQUFHLElBQUksQ0FBQyxhQUFhLENBQUMsWUFBWSxFQUFFLENBQUM7SUFDckYsQ0FBQzs7OztJQUNqQixJQUFJO1FBQ0YsSUFBSSxDQUFDLGFBQWEsQ0FBQyxJQUFJLENBQUMsRUFBRSxJQUFJLEVBQUUsSUFBSSxFQUFFLENBQUMsQ0FBQztJQUMxQyxDQUFDOzs7O0lBQ0QsSUFBSTtRQUNGLElBQUksQ0FBQyxhQUFhLENBQUMsSUFBSSxDQUFDLEVBQUUsSUFBSSxFQUFFLEtBQUssRUFBRSxDQUFDLENBQUM7SUFDM0MsQ0FBQzs7O1lBWEYsVUFBVSxTQUFDO2dCQUNWLFVBQVUsRUFBRSxNQUFNO2FBQ25COzs7Ozs7Ozs7O0lBRUMsc0NBQW1EOztJQUFFLG9DQUFnRCIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcbmltcG9ydCB7IFN1YmplY3QgfSBmcm9tICdyeGpzJztcblxuaW50ZXJmYWNlIExvYWRlclN0YXRlIHtcbiAgc2hvdzogYm9vbGVhbjtcbn1cblxuQEluamVjdGFibGUoe1xuICBwcm92aWRlZEluOiAncm9vdCdcbn0pXG5leHBvcnQgY2xhc3MgTG9hZGVyU2VydmljZSB7XG4gIHByaXZhdGUgbG9hZGVyU3ViamVjdCA9IG5ldyBTdWJqZWN0PExvYWRlclN0YXRlPigpOyAgbG9hZGVyU3RhdGUgPSB0aGlzLmxvYWRlclN1YmplY3QuYXNPYnNlcnZhYmxlKCk7XG4gIGNvbnN0cnVjdG9yKCkgeyB9XG4gIHNob3coKSB7XG4gICAgdGhpcy5sb2FkZXJTdWJqZWN0Lm5leHQoeyBzaG93OiB0cnVlIH0pO1xuICB9XG4gIGhpZGUoKSB7XG4gICAgdGhpcy5sb2FkZXJTdWJqZWN0Lm5leHQoeyBzaG93OiBmYWxzZSB9KTtcbiAgfVxufVxuIl19