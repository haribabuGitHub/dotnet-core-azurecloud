/**
 * @fileoverview added by tsickle
 * Generated from: lib/services/startup/configurationsetup.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { ServiceRequest } from './../../service-resource.constant';
import { Injectable } from '@angular/core';
import * as i0 from "@angular/core";
export class ConfigurationsetupService {
    constructor() {
        this.config = (/**
         * @param {?=} config
         * @return {?}
         */
        (config) => {
            this.configservice = config;
            return this.configservice;
        });
    }
    /**
     * @param {?} serviceRequest
     * @param {?} config
     * @return {?}
     */
    getServer(serviceRequest, config) {
        /** @type {?} */
        let server = '';
        server = config.SERVER[serviceRequest];
        if (server === undefined || server === null) {
            server = config.SERVER[ServiceRequest.CLAIMSROOTURI];
        }
        return server;
    }
}
ConfigurationsetupService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
/** @nocollapse */
ConfigurationsetupService.ctorParameters = () => [];
/** @nocollapse */ ConfigurationsetupService.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function ConfigurationsetupService_Factory() { return new ConfigurationsetupService(); }, token: ConfigurationsetupService, providedIn: "root" });
if (false) {
    /** @type {?} */
    ConfigurationsetupService.prototype.configservice;
    /** @type {?} */
    ConfigurationsetupService.prototype.config;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9zZXJ2aWNlcy9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLGNBQWMsRUFBRSxNQUFNLG1DQUFtQyxDQUFDO0FBQ25FLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7O0FBTTNDLE1BQU0sT0FBTyx5QkFBeUI7SUFFcEM7UUFFQSxXQUFNOzs7O1FBQUcsQ0FBQyxNQUFnQixFQUFXLEVBQUU7WUFDckMsSUFBSSxDQUFDLGFBQWEsR0FBRyxNQUFNLENBQUM7WUFDNUIsT0FBTyxJQUFJLENBQUMsYUFBYSxDQUFDO1FBQzVCLENBQUMsRUFBQTtJQUxlLENBQUM7Ozs7OztJQU9qQixTQUFTLENBQUMsY0FBOEIsRUFBRSxNQUFlOztZQUNuRCxNQUFNLEdBQUcsRUFBRTtRQUNmLE1BQU0sR0FBRyxNQUFNLENBQUMsTUFBTSxDQUFDLGNBQWMsQ0FBQyxDQUFDO1FBQ3ZDLElBQUksTUFBTSxLQUFLLFNBQVMsSUFBSSxNQUFNLEtBQUssSUFBSSxFQUFFO1lBQzNDLE1BQU0sR0FBRyxNQUFNLENBQUMsTUFBTSxDQUFDLGNBQWMsQ0FBQyxhQUFhLENBQUMsQ0FBQztTQUN0RDtRQUNELE9BQU8sTUFBTSxDQUFDO0lBQ2hCLENBQUM7OztZQW5CRixVQUFVLFNBQUM7Z0JBQ1YsVUFBVSxFQUFFLE1BQU07YUFDbkI7Ozs7Ozs7SUFFQyxrREFBdUI7O0lBR3ZCLDJDQUdDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgU2VydmljZVJlcXVlc3QgfSBmcm9tICcuLy4uLy4uL3NlcnZpY2UtcmVzb3VyY2UuY29uc3RhbnQnO1xyXG5pbXBvcnQgeyBJbmplY3RhYmxlIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IElDb25maWcgfSBmcm9tICcuLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuXHJcbkBJbmplY3RhYmxlKHtcclxuICBwcm92aWRlZEluOiAncm9vdCdcclxufSlcclxuZXhwb3J0IGNsYXNzIENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2Uge1xyXG4gIGNvbmZpZ3NlcnZpY2U6IElDb25maWc7XHJcbiAgY29uc3RydWN0b3IoKSB7IH1cclxuXHJcbiAgY29uZmlnID0gKGNvbmZpZz86IElDb25maWcpOiBJQ29uZmlnID0+IHtcclxuICAgIHRoaXMuY29uZmlnc2VydmljZSA9IGNvbmZpZztcclxuICAgIHJldHVybiB0aGlzLmNvbmZpZ3NlcnZpY2U7XHJcbiAgfVxyXG5cclxuICBnZXRTZXJ2ZXIoc2VydmljZVJlcXVlc3Q6IFNlcnZpY2VSZXF1ZXN0LCBjb25maWc6IElDb25maWcpIHtcclxuICAgIGxldCBzZXJ2ZXIgPSAnJztcclxuICAgIHNlcnZlciA9IGNvbmZpZy5TRVJWRVJbc2VydmljZVJlcXVlc3RdO1xyXG4gICAgaWYgKHNlcnZlciA9PT0gdW5kZWZpbmVkIHx8IHNlcnZlciA9PT0gbnVsbCkge1xyXG4gICAgICBzZXJ2ZXIgPSBjb25maWcuU0VSVkVSW1NlcnZpY2VSZXF1ZXN0LkNMQUlNU1JPT1RVUkldO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIHNlcnZlcjtcclxuICB9XHJcbn1cclxuIl19