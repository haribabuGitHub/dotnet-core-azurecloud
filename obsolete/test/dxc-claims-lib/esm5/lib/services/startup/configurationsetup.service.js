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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9zZXJ2aWNlcy9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLGNBQWMsRUFBRSxNQUFNLG1DQUFtQyxDQUFDO0FBQ25FLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7O0FBRzNDO0lBS0U7UUFBQSxpQkFBaUI7UUFFakIsV0FBTTs7OztRQUFHLFVBQUMsTUFBZ0I7WUFDeEIsS0FBSSxDQUFDLGFBQWEsR0FBRyxNQUFNLENBQUM7WUFDNUIsT0FBTyxLQUFJLENBQUMsYUFBYSxDQUFDO1FBQzVCLENBQUMsRUFBQTtJQUxlLENBQUM7Ozs7OztJQU9qQiw2Q0FBUzs7Ozs7SUFBVCxVQUFVLGNBQThCLEVBQUUsTUFBZTs7WUFDbkQsTUFBTSxHQUFHLEVBQUU7UUFDZixNQUFNLEdBQUcsTUFBTSxDQUFDLE1BQU0sQ0FBQyxjQUFjLENBQUMsQ0FBQztRQUN2QyxJQUFJLE1BQU0sS0FBSyxTQUFTLElBQUksTUFBTSxLQUFLLElBQUksRUFBRTtZQUMzQyxNQUFNLEdBQUcsTUFBTSxDQUFDLE1BQU0sQ0FBQyxjQUFjLENBQUMsYUFBYSxDQUFDLENBQUM7U0FDdEQ7UUFDRCxPQUFPLE1BQU0sQ0FBQztJQUNoQixDQUFDOztnQkFuQkYsVUFBVSxTQUFDO29CQUNWLFVBQVUsRUFBRSxNQUFNO2lCQUNuQjs7Ozs7b0NBTkQ7Q0F3QkMsQUFwQkQsSUFvQkM7U0FqQlkseUJBQXlCOzs7SUFDcEMsa0RBQXVCOztJQUd2QiwyQ0FHQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IFNlcnZpY2VSZXF1ZXN0IH0gZnJvbSAnLi8uLi8uLi9zZXJ2aWNlLXJlc291cmNlLmNvbnN0YW50JztcclxuaW1wb3J0IHsgSW5qZWN0YWJsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBJQ29uZmlnIH0gZnJvbSAnLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcblxyXG5ASW5qZWN0YWJsZSh7XHJcbiAgcHJvdmlkZWRJbjogJ3Jvb3QnXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIHtcclxuICBjb25maWdzZXJ2aWNlOiBJQ29uZmlnO1xyXG4gIGNvbnN0cnVjdG9yKCkgeyB9XHJcblxyXG4gIGNvbmZpZyA9IChjb25maWc/OiBJQ29uZmlnKTogSUNvbmZpZyA9PiB7XHJcbiAgICB0aGlzLmNvbmZpZ3NlcnZpY2UgPSBjb25maWc7XHJcbiAgICByZXR1cm4gdGhpcy5jb25maWdzZXJ2aWNlO1xyXG4gIH1cclxuXHJcbiAgZ2V0U2VydmVyKHNlcnZpY2VSZXF1ZXN0OiBTZXJ2aWNlUmVxdWVzdCwgY29uZmlnOiBJQ29uZmlnKSB7XHJcbiAgICBsZXQgc2VydmVyID0gJyc7XHJcbiAgICBzZXJ2ZXIgPSBjb25maWcuU0VSVkVSW3NlcnZpY2VSZXF1ZXN0XTtcclxuICAgIGlmIChzZXJ2ZXIgPT09IHVuZGVmaW5lZCB8fCBzZXJ2ZXIgPT09IG51bGwpIHtcclxuICAgICAgc2VydmVyID0gY29uZmlnLlNFUlZFUltTZXJ2aWNlUmVxdWVzdC5DTEFJTVNST09UVVJJXTtcclxuICAgIH1cclxuICAgIHJldHVybiBzZXJ2ZXI7XHJcbiAgfVxyXG59XHJcbiJdfQ==