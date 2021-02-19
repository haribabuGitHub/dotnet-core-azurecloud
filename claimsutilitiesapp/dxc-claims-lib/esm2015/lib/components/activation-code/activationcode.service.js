/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/activation-code/activationcode.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { EMethod } from './../../models/startup/configuration.model';
import { ResourceRequestService } from './../../services/httpconfiguration/resourcerequest.service';
import { Injectable } from '@angular/core';
export class ActivationcodeService {
    /**
     * @param {?} _reqResource
     */
    constructor(_reqResource) {
        this._reqResource = _reqResource;
    }
    /**
     * @param {?} activateCode
     * @return {?}
     */
    activateModuleLicence(activateCode) {
        /** @type {?} */
        const reqBody = activateCode;
        /** @type {?} */
        const request = {
            url: 'GeneralSystemParameter/authorization',
            methodtype: EMethod.POST,
            body: reqBody
        };
        return this._reqResource.utilityResource(request);
    }
}
ActivationcodeService.decorators = [
    { type: Injectable }
];
/** @nocollapse */
ActivationcodeService.ctorParameters = () => [
    { type: ResourceRequestService }
];
if (false) {
    /**
     * @type {?}
     * @private
     */
    ActivationcodeService.prototype._reqResource;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiYWN0aXZhdGlvbmNvZGUuc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvYWN0aXZhdGlvbi1jb2RlL2FjdGl2YXRpb25jb2RlLnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQVksT0FBTyxFQUFFLE1BQU0sNENBQTRDLENBQUM7QUFDL0UsT0FBTyxFQUFFLHNCQUFzQixFQUFFLE1BQU0sNERBQTRELENBQUM7QUFHcEcsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUczQyxNQUFNLE9BQU8scUJBQXFCOzs7O0lBRWhDLFlBQW9CLFlBQW9DO1FBQXBDLGlCQUFZLEdBQVosWUFBWSxDQUF3QjtJQUFJLENBQUM7Ozs7O0lBRTdELHFCQUFxQixDQUFDLFlBQVk7O2NBQzFCLE9BQU8sR0FBRyxZQUFZOztjQUN0QixPQUFPLEdBQWE7WUFDeEIsR0FBRyxFQUFFLHNDQUFzQztZQUMzQyxVQUFVLEVBQUUsT0FBTyxDQUFDLElBQUk7WUFDeEIsSUFBSSxFQUFFLE9BQU87U0FDZDtRQUNELE9BQU8sSUFBSSxDQUFDLFlBQVksQ0FBQyxlQUFlLENBQUMsT0FBTyxDQUFDLENBQUM7SUFDcEQsQ0FBQzs7O1lBYkYsVUFBVTs7OztZQUxGLHNCQUFzQjs7Ozs7OztJQVFqQiw2Q0FBNEMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBJUmVxdWVzdCwgRU1ldGhvZCB9IGZyb20gJy4vLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XG5pbXBvcnQgeyBSZXNvdXJjZVJlcXVlc3RTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi9zZXJ2aWNlcy9odHRwY29uZmlndXJhdGlvbi9yZXNvdXJjZXJlcXVlc3Quc2VydmljZSc7XG5pbXBvcnQgeyBPYnNlcnZhYmxlIH0gZnJvbSAncnhqcyc7XG5cbmltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcblxuQEluamVjdGFibGUoKVxuZXhwb3J0IGNsYXNzIEFjdGl2YXRpb25jb2RlU2VydmljZSB7XG5cbiAgY29uc3RydWN0b3IocHJpdmF0ZSBfcmVxUmVzb3VyY2U6IFJlc291cmNlUmVxdWVzdFNlcnZpY2UpIHsgfVxuXG4gIGFjdGl2YXRlTW9kdWxlTGljZW5jZShhY3RpdmF0ZUNvZGUpOiBPYnNlcnZhYmxlPGFueT4ge1xuICAgIGNvbnN0IHJlcUJvZHkgPSBhY3RpdmF0ZUNvZGU7XG4gICAgY29uc3QgcmVxdWVzdDogSVJlcXVlc3QgPSB7XG4gICAgICB1cmw6ICdHZW5lcmFsU3lzdGVtUGFyYW1ldGVyL2F1dGhvcml6YXRpb24nLFxuICAgICAgbWV0aG9kdHlwZTogRU1ldGhvZC5QT1NULFxuICAgICAgYm9keTogcmVxQm9keVxuICAgIH1cbiAgICByZXR1cm4gdGhpcy5fcmVxUmVzb3VyY2UudXRpbGl0eVJlc291cmNlKHJlcXVlc3QpO1xuICB9XG59XG4iXX0=