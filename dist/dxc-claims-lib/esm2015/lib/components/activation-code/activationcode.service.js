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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiYWN0aXZhdGlvbmNvZGUuc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvYWN0aXZhdGlvbi1jb2RlL2FjdGl2YXRpb25jb2RlLnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQVksT0FBTyxFQUFFLE1BQU0sNENBQTRDLENBQUM7QUFDL0UsT0FBTyxFQUFFLHNCQUFzQixFQUFFLE1BQU0sNERBQTRELENBQUM7QUFHcEcsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUczQyxNQUFNLE9BQU8scUJBQXFCOzs7O0lBRWhDLFlBQW9CLFlBQW9DO1FBQXBDLGlCQUFZLEdBQVosWUFBWSxDQUF3QjtJQUFJLENBQUM7Ozs7O0lBRTdELHFCQUFxQixDQUFDLFlBQVk7O2NBQzFCLE9BQU8sR0FBRyxZQUFZOztjQUN0QixPQUFPLEdBQWE7WUFDeEIsR0FBRyxFQUFFLHNDQUFzQztZQUMzQyxVQUFVLEVBQUUsT0FBTyxDQUFDLElBQUk7WUFDeEIsSUFBSSxFQUFFLE9BQU87U0FDZDtRQUNELE9BQU8sSUFBSSxDQUFDLFlBQVksQ0FBQyxlQUFlLENBQUMsT0FBTyxDQUFDLENBQUM7SUFDcEQsQ0FBQzs7O1lBYkYsVUFBVTs7OztZQUxGLHNCQUFzQjs7Ozs7OztJQVFqQiw2Q0FBNEMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBJUmVxdWVzdCwgRU1ldGhvZCB9IGZyb20gJy4vLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IFJlc291cmNlUmVxdWVzdFNlcnZpY2UgfSBmcm9tICcuLy4uLy4uL3NlcnZpY2VzL2h0dHBjb25maWd1cmF0aW9uL3Jlc291cmNlcmVxdWVzdC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgT2JzZXJ2YWJsZSB9IGZyb20gJ3J4anMnO1xyXG5cclxuaW1wb3J0IHsgSW5qZWN0YWJsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5cclxuQEluamVjdGFibGUoKVxyXG5leHBvcnQgY2xhc3MgQWN0aXZhdGlvbmNvZGVTZXJ2aWNlIHtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBfcmVxUmVzb3VyY2U6IFJlc291cmNlUmVxdWVzdFNlcnZpY2UpIHsgfVxyXG5cclxuICBhY3RpdmF0ZU1vZHVsZUxpY2VuY2UoYWN0aXZhdGVDb2RlKTogT2JzZXJ2YWJsZTxhbnk+IHtcclxuICAgIGNvbnN0IHJlcUJvZHkgPSBhY3RpdmF0ZUNvZGU7XHJcbiAgICBjb25zdCByZXF1ZXN0OiBJUmVxdWVzdCA9IHtcclxuICAgICAgdXJsOiAnR2VuZXJhbFN5c3RlbVBhcmFtZXRlci9hdXRob3JpemF0aW9uJyxcclxuICAgICAgbWV0aG9kdHlwZTogRU1ldGhvZC5QT1NULFxyXG4gICAgICBib2R5OiByZXFCb2R5XHJcbiAgICB9XHJcbiAgICByZXR1cm4gdGhpcy5fcmVxUmVzb3VyY2UudXRpbGl0eVJlc291cmNlKHJlcXVlc3QpO1xyXG4gIH1cclxufVxyXG4iXX0=