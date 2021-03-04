/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/activation-code/activationcode.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { EMethod } from './../../models/startup/configuration.model';
import { ResourceRequestService } from './../../services/httpconfiguration/resourcerequest.service';
import { Injectable } from '@angular/core';
var ActivationcodeService = /** @class */ (function () {
    function ActivationcodeService(_reqResource) {
        this._reqResource = _reqResource;
    }
    /**
     * @param {?} activateCode
     * @return {?}
     */
    ActivationcodeService.prototype.activateModuleLicence = /**
     * @param {?} activateCode
     * @return {?}
     */
    function (activateCode) {
        /** @type {?} */
        var reqBody = activateCode;
        /** @type {?} */
        var request = {
            url: 'GeneralSystemParameter/authorization',
            methodtype: EMethod.POST,
            body: reqBody
        };
        return this._reqResource.utilityResource(request);
    };
    ActivationcodeService.decorators = [
        { type: Injectable }
    ];
    /** @nocollapse */
    ActivationcodeService.ctorParameters = function () { return [
        { type: ResourceRequestService }
    ]; };
    return ActivationcodeService;
}());
export { ActivationcodeService };
if (false) {
    /**
     * @type {?}
     * @private
     */
    ActivationcodeService.prototype._reqResource;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiYWN0aXZhdGlvbmNvZGUuc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvYWN0aXZhdGlvbi1jb2RlL2FjdGl2YXRpb25jb2RlLnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQVksT0FBTyxFQUFFLE1BQU0sNENBQTRDLENBQUM7QUFDL0UsT0FBTyxFQUFFLHNCQUFzQixFQUFFLE1BQU0sNERBQTRELENBQUM7QUFHcEcsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUUzQztJQUdFLCtCQUFvQixZQUFvQztRQUFwQyxpQkFBWSxHQUFaLFlBQVksQ0FBd0I7SUFBSSxDQUFDOzs7OztJQUU3RCxxREFBcUI7Ozs7SUFBckIsVUFBc0IsWUFBWTs7WUFDMUIsT0FBTyxHQUFHLFlBQVk7O1lBQ3RCLE9BQU8sR0FBYTtZQUN4QixHQUFHLEVBQUUsc0NBQXNDO1lBQzNDLFVBQVUsRUFBRSxPQUFPLENBQUMsSUFBSTtZQUN4QixJQUFJLEVBQUUsT0FBTztTQUNkO1FBQ0QsT0FBTyxJQUFJLENBQUMsWUFBWSxDQUFDLGVBQWUsQ0FBQyxPQUFPLENBQUMsQ0FBQztJQUNwRCxDQUFDOztnQkFiRixVQUFVOzs7O2dCQUxGLHNCQUFzQjs7SUFtQi9CLDRCQUFDO0NBQUEsQUFkRCxJQWNDO1NBYlkscUJBQXFCOzs7Ozs7SUFFcEIsNkNBQTRDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgSVJlcXVlc3QsIEVNZXRob2QgfSBmcm9tICcuLy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBSZXNvdXJjZVJlcXVlc3RTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi9zZXJ2aWNlcy9odHRwY29uZmlndXJhdGlvbi9yZXNvdXJjZXJlcXVlc3Quc2VydmljZSc7XHJcbmltcG9ydCB7IE9ic2VydmFibGUgfSBmcm9tICdyeGpzJztcclxuXHJcbmltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuXHJcbkBJbmplY3RhYmxlKClcclxuZXhwb3J0IGNsYXNzIEFjdGl2YXRpb25jb2RlU2VydmljZSB7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgX3JlcVJlc291cmNlOiBSZXNvdXJjZVJlcXVlc3RTZXJ2aWNlKSB7IH1cclxuXHJcbiAgYWN0aXZhdGVNb2R1bGVMaWNlbmNlKGFjdGl2YXRlQ29kZSk6IE9ic2VydmFibGU8YW55PiB7XHJcbiAgICBjb25zdCByZXFCb2R5ID0gYWN0aXZhdGVDb2RlO1xyXG4gICAgY29uc3QgcmVxdWVzdDogSVJlcXVlc3QgPSB7XHJcbiAgICAgIHVybDogJ0dlbmVyYWxTeXN0ZW1QYXJhbWV0ZXIvYXV0aG9yaXphdGlvbicsXHJcbiAgICAgIG1ldGhvZHR5cGU6IEVNZXRob2QuUE9TVCxcclxuICAgICAgYm9keTogcmVxQm9keVxyXG4gICAgfVxyXG4gICAgcmV0dXJuIHRoaXMuX3JlcVJlc291cmNlLnV0aWxpdHlSZXNvdXJjZShyZXF1ZXN0KTtcclxuICB9XHJcbn1cclxuIl19