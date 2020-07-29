/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/lookup/orghlookup/orghlookup.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { HttpcallService } from './../../../services/httpconfiguration/httpcall.service';
import { ConfigurationsetupService } from './../../../services/startup/configurationsetup.service';
import { Injectable } from '@angular/core';
import * as i0 from "@angular/core";
import * as i1 from "../../../services/startup/configurationsetup.service";
import * as i2 from "../../../services/httpconfiguration/httpcall.service";
var OrghlookupService = /** @class */ (function () {
    function OrghlookupService(config, serviceRequest) {
        this.config = config;
        this.serviceRequest = serviceRequest;
    }
    /**
     * @param {?} request
     * @return {?}
     */
    OrghlookupService.prototype.multiLingualResource = /**
     * @param {?} request
     * @return {?}
     */
    function (request) {
        return this.serviceRequest.get(request.url, request.params);
    };
    OrghlookupService.decorators = [
        { type: Injectable, args: [{
                    providedIn: 'root'
                },] }
    ];
    /** @nocollapse */
    OrghlookupService.ctorParameters = function () { return [
        { type: ConfigurationsetupService },
        { type: HttpcallService }
    ]; };
    /** @nocollapse */ OrghlookupService.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function OrghlookupService_Factory() { return new OrghlookupService(i0.ɵɵinject(i1.ConfigurationsetupService), i0.ɵɵinject(i2.HttpcallService)); }, token: OrghlookupService, providedIn: "root" });
    return OrghlookupService;
}());
export { OrghlookupService };
if (false) {
    /**
     * @type {?}
     * @private
     */
    OrghlookupService.prototype.config;
    /**
     * @type {?}
     * @private
     */
    OrghlookupService.prototype.serviceRequest;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoib3JnaGxvb2t1cC5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vYXNzdXJlY2xhaW1zLWNvbW1vbi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2xvb2t1cC9vcmdobG9va3VwL29yZ2hsb29rdXAuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUVBLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSx3REFBd0QsQ0FBQztBQUN6RixPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSx3REFBd0QsQ0FBQztBQUNuRyxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDOzs7O0FBRzNDO0lBS0UsMkJBQW9CLE1BQWlDLEVBQzNDLGNBQStCO1FBRHJCLFdBQU0sR0FBTixNQUFNLENBQTJCO1FBQzNDLG1CQUFjLEdBQWQsY0FBYyxDQUFpQjtJQUFJLENBQUM7Ozs7O0lBRTlDLGdEQUFvQjs7OztJQUFwQixVQUFxQixPQUFpQjtRQUNwQyxPQUFPLElBQUksQ0FBQyxjQUFjLENBQUMsR0FBRyxDQUFDLE9BQU8sQ0FBQyxHQUFHLEVBQUUsT0FBTyxDQUFDLE1BQU0sQ0FBQyxDQUFDO0lBQzlELENBQUM7O2dCQVZGLFVBQVUsU0FBQztvQkFDVixVQUFVLEVBQUUsTUFBTTtpQkFDbkI7Ozs7Z0JBTlEseUJBQXlCO2dCQUR6QixlQUFlOzs7NEJBRnhCO0NBbUJDLEFBWkQsSUFZQztTQVRZLGlCQUFpQjs7Ozs7O0lBRWhCLG1DQUF5Qzs7Ozs7SUFDbkQsMkNBQXVDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgU2VydmljZVJlcXVlc3QgfSBmcm9tICcuLy4uLy4uLy4uL3NlcnZpY2UtcmVzb3VyY2UuY29uc3RhbnQnO1xyXG5pbXBvcnQgeyBJUmVxdWVzdCB9IGZyb20gJy4vLi4vLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IEh0dHBjYWxsU2VydmljZSB9IGZyb20gJy4vLi4vLi4vLi4vc2VydmljZXMvaHR0cGNvbmZpZ3VyYXRpb24vaHR0cGNhbGwuc2VydmljZSc7XHJcbmltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLy4uLy4uLy4uL3NlcnZpY2VzL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBJbmplY3RhYmxlIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IG9ic2VydmFibGUsIE9ic2VydmFibGUgfSBmcm9tICdyeGpzJztcclxuXHJcbkBJbmplY3RhYmxlKHtcclxuICBwcm92aWRlZEluOiAncm9vdCdcclxufSlcclxuZXhwb3J0IGNsYXNzIE9yZ2hsb29rdXBTZXJ2aWNlIHtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBjb25maWc6IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UsXHJcbiAgICBwcml2YXRlIHNlcnZpY2VSZXF1ZXN0OiBIdHRwY2FsbFNlcnZpY2UpIHsgfVxyXG5cclxuICBtdWx0aUxpbmd1YWxSZXNvdXJjZShyZXF1ZXN0OiBJUmVxdWVzdCk6IE9ic2VydmFibGU8YW55PiB7XHJcbiAgICByZXR1cm4gdGhpcy5zZXJ2aWNlUmVxdWVzdC5nZXQocmVxdWVzdC51cmwsIHJlcXVlc3QucGFyYW1zKTtcclxuICB9XHJcblxyXG59XHJcblxyXG4iXX0=