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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiYWN0aXZhdGlvbmNvZGUuc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvYWN0aXZhdGlvbi1jb2RlL2FjdGl2YXRpb25jb2RlLnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQVksT0FBTyxFQUFFLE1BQU0sNENBQTRDLENBQUM7QUFDL0UsT0FBTyxFQUFFLHNCQUFzQixFQUFFLE1BQU0sNERBQTRELENBQUM7QUFHcEcsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUUzQztJQUdFLCtCQUFvQixZQUFvQztRQUFwQyxpQkFBWSxHQUFaLFlBQVksQ0FBd0I7SUFBSSxDQUFDOzs7OztJQUU3RCxxREFBcUI7Ozs7SUFBckIsVUFBc0IsWUFBWTs7WUFDMUIsT0FBTyxHQUFHLFlBQVk7O1lBQ3RCLE9BQU8sR0FBYTtZQUN4QixHQUFHLEVBQUUsc0NBQXNDO1lBQzNDLFVBQVUsRUFBRSxPQUFPLENBQUMsSUFBSTtZQUN4QixJQUFJLEVBQUUsT0FBTztTQUNkO1FBQ0QsT0FBTyxJQUFJLENBQUMsWUFBWSxDQUFDLGVBQWUsQ0FBQyxPQUFPLENBQUMsQ0FBQztJQUNwRCxDQUFDOztnQkFiRixVQUFVOzs7O2dCQUxGLHNCQUFzQjs7SUFtQi9CLDRCQUFDO0NBQUEsQUFkRCxJQWNDO1NBYlkscUJBQXFCOzs7Ozs7SUFFcEIsNkNBQTRDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgSVJlcXVlc3QsIEVNZXRob2QgfSBmcm9tICcuLy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xuaW1wb3J0IHsgUmVzb3VyY2VSZXF1ZXN0U2VydmljZSB9IGZyb20gJy4vLi4vLi4vc2VydmljZXMvaHR0cGNvbmZpZ3VyYXRpb24vcmVzb3VyY2VyZXF1ZXN0LnNlcnZpY2UnO1xuaW1wb3J0IHsgT2JzZXJ2YWJsZSB9IGZyb20gJ3J4anMnO1xuXG5pbXBvcnQgeyBJbmplY3RhYmxlIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XG5cbkBJbmplY3RhYmxlKClcbmV4cG9ydCBjbGFzcyBBY3RpdmF0aW9uY29kZVNlcnZpY2Uge1xuXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgX3JlcVJlc291cmNlOiBSZXNvdXJjZVJlcXVlc3RTZXJ2aWNlKSB7IH1cblxuICBhY3RpdmF0ZU1vZHVsZUxpY2VuY2UoYWN0aXZhdGVDb2RlKTogT2JzZXJ2YWJsZTxhbnk+IHtcbiAgICBjb25zdCByZXFCb2R5ID0gYWN0aXZhdGVDb2RlO1xuICAgIGNvbnN0IHJlcXVlc3Q6IElSZXF1ZXN0ID0ge1xuICAgICAgdXJsOiAnR2VuZXJhbFN5c3RlbVBhcmFtZXRlci9hdXRob3JpemF0aW9uJyxcbiAgICAgIG1ldGhvZHR5cGU6IEVNZXRob2QuUE9TVCxcbiAgICAgIGJvZHk6IHJlcUJvZHlcbiAgICB9XG4gICAgcmV0dXJuIHRoaXMuX3JlcVJlc291cmNlLnV0aWxpdHlSZXNvdXJjZShyZXF1ZXN0KTtcbiAgfVxufVxuIl19