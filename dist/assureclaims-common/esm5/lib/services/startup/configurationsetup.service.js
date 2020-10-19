/**
 * @fileoverview added by tsickle
 * Generated from: lib/services/startup/configurationsetup.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { ServiceRequest } from './../../service-resource.constant';
import { Injectable } from '@angular/core';
import * as i0 from "@angular/core";
var ConfigurationsetupService = /** @class */ (function () {
    function ConfigurationsetupService() {
        var _this = this;
        this.config = (/**
         * @param {?=} config
         * @return {?}
         */
        function (config) {
            _this.configservice = config;
            return _this.configservice;
        });
    }
    /**
     * @param {?} serviceRequest
     * @param {?} config
     * @return {?}
     */
    ConfigurationsetupService.prototype.getServer = /**
     * @param {?} serviceRequest
     * @param {?} config
     * @return {?}
     */
    function (serviceRequest, config) {
        /** @type {?} */
        var server = '';
        server = config.SERVER[serviceRequest];
        if (server === undefined || server === null) {
            server = config.SERVER[ServiceRequest.CLAIMSROOTURI];
        }
        return server;
    };
    ConfigurationsetupService.decorators = [
        { type: Injectable, args: [{
                    providedIn: 'root'
                },] }
    ];
    /** @nocollapse */
    ConfigurationsetupService.ctorParameters = function () { return []; };
    /** @nocollapse */ ConfigurationsetupService.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function ConfigurationsetupService_Factory() { return new ConfigurationsetupService(); }, token: ConfigurationsetupService, providedIn: "root" });
    return ConfigurationsetupService;
}());
export { ConfigurationsetupService };
if (false) {
    /** @type {?} */
    ConfigurationsetupService.prototype.configservice;
    /** @type {?} */
    ConfigurationsetupService.prototype.config;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL3NlcnZpY2VzL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0sbUNBQW1DLENBQUM7QUFDbkUsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLGVBQWUsQ0FBQzs7QUFHM0M7SUFLRTtRQUFBLGlCQUFpQjtRQUVqQixXQUFNOzs7O1FBQUcsVUFBQyxNQUFnQjtZQUN4QixLQUFJLENBQUMsYUFBYSxHQUFHLE1BQU0sQ0FBQztZQUM1QixPQUFPLEtBQUksQ0FBQyxhQUFhLENBQUM7UUFDNUIsQ0FBQyxFQUFBO0lBTGUsQ0FBQzs7Ozs7O0lBT2pCLDZDQUFTOzs7OztJQUFULFVBQVUsY0FBOEIsRUFBRSxNQUFlOztZQUNuRCxNQUFNLEdBQUcsRUFBRTtRQUNmLE1BQU0sR0FBRyxNQUFNLENBQUMsTUFBTSxDQUFDLGNBQWMsQ0FBQyxDQUFDO1FBQ3ZDLElBQUksTUFBTSxLQUFLLFNBQVMsSUFBSSxNQUFNLEtBQUssSUFBSSxFQUFFO1lBQzNDLE1BQU0sR0FBRyxNQUFNLENBQUMsTUFBTSxDQUFDLGNBQWMsQ0FBQyxhQUFhLENBQUMsQ0FBQztTQUN0RDtRQUNELE9BQU8sTUFBTSxDQUFDO0lBQ2hCLENBQUM7O2dCQW5CRixVQUFVLFNBQUM7b0JBQ1YsVUFBVSxFQUFFLE1BQU07aUJBQ25COzs7OztvQ0FORDtDQXdCQyxBQXBCRCxJQW9CQztTQWpCWSx5QkFBeUI7OztJQUNwQyxrREFBdUI7O0lBR3ZCLDJDQUdDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgU2VydmljZVJlcXVlc3QgfSBmcm9tICcuLy4uLy4uL3NlcnZpY2UtcmVzb3VyY2UuY29uc3RhbnQnO1xyXG5pbXBvcnQgeyBJbmplY3RhYmxlIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IElDb25maWcgfSBmcm9tICcuLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuXHJcbkBJbmplY3RhYmxlKHtcclxuICBwcm92aWRlZEluOiAncm9vdCdcclxufSlcclxuZXhwb3J0IGNsYXNzIENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2Uge1xyXG4gIGNvbmZpZ3NlcnZpY2U6IElDb25maWc7XHJcbiAgY29uc3RydWN0b3IoKSB7IH1cclxuXHJcbiAgY29uZmlnID0gKGNvbmZpZz86IElDb25maWcpOiBJQ29uZmlnID0+IHtcclxuICAgIHRoaXMuY29uZmlnc2VydmljZSA9IGNvbmZpZztcclxuICAgIHJldHVybiB0aGlzLmNvbmZpZ3NlcnZpY2U7XHJcbiAgfVxyXG5cclxuICBnZXRTZXJ2ZXIoc2VydmljZVJlcXVlc3Q6IFNlcnZpY2VSZXF1ZXN0LCBjb25maWc6IElDb25maWcpIHtcclxuICAgIGxldCBzZXJ2ZXIgPSAnJztcclxuICAgIHNlcnZlciA9IGNvbmZpZy5TRVJWRVJbc2VydmljZVJlcXVlc3RdO1xyXG4gICAgaWYgKHNlcnZlciA9PT0gdW5kZWZpbmVkIHx8IHNlcnZlciA9PT0gbnVsbCkge1xyXG4gICAgICBzZXJ2ZXIgPSBjb25maWcuU0VSVkVSW1NlcnZpY2VSZXF1ZXN0LkNMQUlNU1JPT1RVUkldO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIHNlcnZlcjtcclxuICB9XHJcbn1cclxuIl19