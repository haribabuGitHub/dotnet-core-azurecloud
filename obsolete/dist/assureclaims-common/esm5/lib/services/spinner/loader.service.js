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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibG9hZGVyLnNlcnZpY2UuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL3NlcnZpY2VzL3NwaW5uZXIvbG9hZGVyLnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQzNDLE9BQU8sRUFBRSxPQUFPLEVBQUUsTUFBTSxNQUFNLENBQUM7Ozs7O0FBRS9CLDBCQUVDOzs7SUFEQywyQkFBYzs7QUFHaEI7SUFLRTtRQURRLGtCQUFhLEdBQUcsSUFBSSxPQUFPLEVBQWUsQ0FBQztRQUFFLGdCQUFXLEdBQUcsSUFBSSxDQUFDLGFBQWEsQ0FBQyxZQUFZLEVBQUUsQ0FBQztJQUNyRixDQUFDOzs7O0lBQ2pCLDRCQUFJOzs7SUFBSjtRQUNFLElBQUksQ0FBQyxhQUFhLENBQUMsSUFBSSxDQUFDLEVBQUUsSUFBSSxFQUFFLElBQUksRUFBRSxDQUFDLENBQUM7SUFDMUMsQ0FBQzs7OztJQUNELDRCQUFJOzs7SUFBSjtRQUNFLElBQUksQ0FBQyxhQUFhLENBQUMsSUFBSSxDQUFDLEVBQUUsSUFBSSxFQUFFLEtBQUssRUFBRSxDQUFDLENBQUM7SUFDM0MsQ0FBQzs7Z0JBWEYsVUFBVSxTQUFDO29CQUNWLFVBQVUsRUFBRSxNQUFNO2lCQUNuQjs7Ozs7d0JBVEQ7Q0FtQkMsQUFaRCxJQVlDO1NBVFksYUFBYTs7Ozs7O0lBQ3hCLHNDQUFtRDs7SUFBRSxvQ0FBZ0QiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBJbmplY3RhYmxlIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IFN1YmplY3QgfSBmcm9tICdyeGpzJztcclxuXHJcbmludGVyZmFjZSBMb2FkZXJTdGF0ZSB7XHJcbiAgc2hvdzogYm9vbGVhbjtcclxufVxyXG5cclxuQEluamVjdGFibGUoe1xyXG4gIHByb3ZpZGVkSW46ICdyb290J1xyXG59KVxyXG5leHBvcnQgY2xhc3MgTG9hZGVyU2VydmljZSB7XHJcbiAgcHJpdmF0ZSBsb2FkZXJTdWJqZWN0ID0gbmV3IFN1YmplY3Q8TG9hZGVyU3RhdGU+KCk7ICBsb2FkZXJTdGF0ZSA9IHRoaXMubG9hZGVyU3ViamVjdC5hc09ic2VydmFibGUoKTtcclxuICBjb25zdHJ1Y3RvcigpIHsgfVxyXG4gIHNob3coKSB7XHJcbiAgICB0aGlzLmxvYWRlclN1YmplY3QubmV4dCh7IHNob3c6IHRydWUgfSk7XHJcbiAgfVxyXG4gIGhpZGUoKSB7XHJcbiAgICB0aGlzLmxvYWRlclN1YmplY3QubmV4dCh7IHNob3c6IGZhbHNlIH0pO1xyXG4gIH1cclxufVxyXG4iXX0=