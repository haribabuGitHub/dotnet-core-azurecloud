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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoib3JnaGxvb2t1cC5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9sb29rdXAvb3JnaGxvb2t1cC9vcmdobG9va3VwLnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFFQSxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sd0RBQXdELENBQUM7QUFDekYsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0sd0RBQXdELENBQUM7QUFDbkcsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLGVBQWUsQ0FBQzs7OztBQUczQztJQUtFLDJCQUFvQixNQUFpQyxFQUMzQyxjQUErQjtRQURyQixXQUFNLEdBQU4sTUFBTSxDQUEyQjtRQUMzQyxtQkFBYyxHQUFkLGNBQWMsQ0FBaUI7SUFBSSxDQUFDOzs7OztJQUU5QyxnREFBb0I7Ozs7SUFBcEIsVUFBcUIsT0FBaUI7UUFDcEMsT0FBTyxJQUFJLENBQUMsY0FBYyxDQUFDLEdBQUcsQ0FBQyxPQUFPLENBQUMsR0FBRyxFQUFFLE9BQU8sQ0FBQyxNQUFNLENBQUMsQ0FBQztJQUM5RCxDQUFDOztnQkFWRixVQUFVLFNBQUM7b0JBQ1YsVUFBVSxFQUFFLE1BQU07aUJBQ25COzs7O2dCQU5RLHlCQUF5QjtnQkFEekIsZUFBZTs7OzRCQUZ4QjtDQW1CQyxBQVpELElBWUM7U0FUWSxpQkFBaUI7Ozs7OztJQUVoQixtQ0FBeUM7Ozs7O0lBQ25ELDJDQUF1QyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IFNlcnZpY2VSZXF1ZXN0IH0gZnJvbSAnLi8uLi8uLi8uLi9zZXJ2aWNlLXJlc291cmNlLmNvbnN0YW50JztcclxuaW1wb3J0IHsgSVJlcXVlc3QgfSBmcm9tICcuLy4uLy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBIdHRwY2FsbFNlcnZpY2UgfSBmcm9tICcuLy4uLy4uLy4uL3NlcnZpY2VzL2h0dHBjb25maWd1cmF0aW9uL2h0dHBjYWxsLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi8uLi9zZXJ2aWNlcy9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgSW5qZWN0YWJsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBvYnNlcnZhYmxlLCBPYnNlcnZhYmxlIH0gZnJvbSAncnhqcyc7XHJcblxyXG5ASW5qZWN0YWJsZSh7XHJcbiAgcHJvdmlkZWRJbjogJ3Jvb3QnXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBPcmdobG9va3VwU2VydmljZSB7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgY29uZmlnOiBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlLFxyXG4gICAgcHJpdmF0ZSBzZXJ2aWNlUmVxdWVzdDogSHR0cGNhbGxTZXJ2aWNlKSB7IH1cclxuXHJcbiAgbXVsdGlMaW5ndWFsUmVzb3VyY2UocmVxdWVzdDogSVJlcXVlc3QpOiBPYnNlcnZhYmxlPGFueT4ge1xyXG4gICAgcmV0dXJuIHRoaXMuc2VydmljZVJlcXVlc3QuZ2V0KHJlcXVlc3QudXJsLCByZXF1ZXN0LnBhcmFtcyk7XHJcbiAgfVxyXG5cclxufVxyXG5cclxuIl19