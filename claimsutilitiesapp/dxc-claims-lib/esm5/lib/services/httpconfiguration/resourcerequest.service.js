/**
 * @fileoverview added by tsickle
 * Generated from: lib/services/httpconfiguration/resourcerequest.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Injectable } from '@angular/core';
import { EMethod, } from '../../models/startup/configuration.model';
import { HttpcallService } from '../httpconfiguration/httpcall.service';
import { ConfigurationsetupService } from '../startup/configurationsetup.service';
import { ServiceRequest } from '../../service-resource.constant';
import * as i0 from "@angular/core";
import * as i1 from "../startup/configurationsetup.service";
import * as i2 from "./httpcall.service";
var ResourceRequestService = /** @class */ (function () {
    function ResourceRequestService(config, serviceRequest) {
        this.config = config;
        this.serviceRequest = serviceRequest;
    }
    /**
     * @param {?} request
     * @return {?}
     */
    ResourceRequestService.prototype.claimResource = /**
     * @param {?} request
     * @return {?}
     */
    function (request) {
        /** @type {?} */
        var server = this.getServer(ServiceRequest.CLAIMSERVER, this.config.configservice);
        request.url = server + '/' + request.url;
        return this.resourceRequest(request);
    };
    /**
     * @param {?} request
     * @param {?=} allowOverideServer
     * @return {?}
     */
    ResourceRequestService.prototype.utilityResource = /**
     * @param {?} request
     * @param {?=} allowOverideServer
     * @return {?}
     */
    function (request, allowOverideServer) {
        if (allowOverideServer === void 0) { allowOverideServer = false; }
        if (!allowOverideServer) {
            /** @type {?} */
            var server = this.getServer(ServiceRequest.UTITILTYSERVER, this.config.configservice);
            request.url = server + '/' + request.url;
        }
        return this.resourceRequest(request);
    };
    /**
     * @param {?} request
     * @param {?=} allowOverideServer
     * @return {?}
     */
    ResourceRequestService.prototype.workFlowResource = /**
     * @param {?} request
     * @param {?=} allowOverideServer
     * @return {?}
     */
    function (request, allowOverideServer) {
        if (allowOverideServer === void 0) { allowOverideServer = false; }
        if (!allowOverideServer) {
            /** @type {?} */
            var server = this.getServer(ServiceRequest.WORKFLOW, this.config.configservice);
            request.url = server + '/' + request.url;
        }
        return this.resourceRequest(request);
    };
    /**
     * @param {?} request
     * @return {?}
     */
    ResourceRequestService.prototype.codesResource = /**
     * @param {?} request
     * @return {?}
     */
    function (request) {
        /** @type {?} */
        var server = this.getServer(ServiceRequest.CODESERVER, this.config.configservice);
        request.url = server + '/' + request.url;
        return this.resourceRequest(request);
    };
    /**
     * @param {?} request
     * @return {?}
     */
    ResourceRequestService.prototype.userResource = /**
     * @param {?} request
     * @return {?}
     */
    function (request) {
        /** @type {?} */
        var server = this.getServer(ServiceRequest.USERSERVER, this.config.configservice);
        request.url = server + '/' + request.url;
        return this.resourceRequest(request);
    };
    /**
     * @param {?} request
     * @return {?}
     */
    ResourceRequestService.prototype.multiLingualResource = /**
     * @param {?} request
     * @return {?}
     */
    function (request) {
        /** @type {?} */
        var server = this.getServer(ServiceRequest.RESOURCESERVER, this.config.configservice);
        request.url = server + '/' + request.url;
        return this.resourceRequest(request);
    };
    /**
     * @param {?} request
     * @return {?}
     */
    ResourceRequestService.prototype.claimAPIResource = /**
     * @param {?} request
     * @return {?}
     */
    function (request) {
        /** @type {?} */
        var server = this.getServer(ServiceRequest.RMASERVER, this.config.configservice);
        request.url = server + '/' + request.url;
        return this.resourceRequest(request);
    };
    /**
     * @param {?} href
     * @return {?}
     */
    ResourceRequestService.prototype.createClaimAPIPath = /**
     * @param {?} href
     * @return {?}
     */
    function (href) {
        return this.getServer(ServiceRequest.RMASERVER, this.config.configservice) + '/' + href;
    };
    /**
     * @param {?} href
     * @return {?}
     */
    ResourceRequestService.prototype.createClaimPath = /**
     * @param {?} href
     * @return {?}
     */
    function (href) {
        return this.getServer(ServiceRequest.CLAIMSERVER, this.config.configservice) + '/' + href;
    };
    /**
     * @param {?} href
     * @return {?}
     */
    ResourceRequestService.prototype.createUserPath = /**
     * @param {?} href
     * @return {?}
     */
    function (href) {
        return this.getServer(ServiceRequest.USERSERVER, this.config.configservice) + '/' + href;
    };
    /**
     * @param {?} href
     * @return {?}
     */
    ResourceRequestService.prototype.createCodePath = /**
     * @param {?} href
     * @return {?}
     */
    function (href) {
        return this.getServer(ServiceRequest.CODESERVER, this.config.configservice) + '/' + href;
    };
    /**
     * @param {?} href
     * @return {?}
     */
    ResourceRequestService.prototype.createUtiltyPath = /**
     * @param {?} href
     * @return {?}
     */
    function (href) {
        return this.getServer(ServiceRequest.UTITILTYSERVER, this.config.configservice) + '/' + href;
    };
    /**
     * @param {?} href
     * @return {?}
     */
    ResourceRequestService.prototype.createResourcePath = /**
     * @param {?} href
     * @return {?}
     */
    function (href) {
        return this.getServer(ServiceRequest.RESOURCESERVER, this.config.configservice) + '/' + href;
    };
    /**
     * @param {?} href
     * @return {?}
     */
    ResourceRequestService.prototype.createWorkFlowPath = /**
     * @param {?} href
     * @return {?}
     */
    function (href) {
        return this.getServer(ServiceRequest.WORKFLOW, this.config.configservice) + '/' + href;
    };
    /**
     * @param {?} href
     * @return {?}
     */
    ResourceRequestService.prototype.createEnitiyPath = /**
     * @param {?} href
     * @return {?}
     */
    function (href) {
        return this.getServer(ServiceRequest.ENTITYSERVER, this.config.configservice) + '/' + href;
    };
    /**
     * @private
     * @param {?} request
     * @return {?}
     */
    ResourceRequestService.prototype.resourceRequest = /**
     * @private
     * @param {?} request
     * @return {?}
     */
    function (request) {
        switch (request.methodtype) {
            case EMethod.GET:
                return this.serviceRequest.get(request.url, request.params);
                break;
            case EMethod.PATCH:
                return this.serviceRequest.patch(request.url, request.body);
                break;
            case EMethod.PUT:
                return this.serviceRequest.put(request.url, request.body);
                break;
            case EMethod.POST:
                return this.serviceRequest.post(request.url, request.body, request.params);
            case EMethod.DELETE:
                return this.serviceRequest.delete(request.url);
                break;
            default:
                break;
        }
    };
    /**
     * @private
     * @param {?} serviceRequest
     * @param {?} config
     * @return {?}
     */
    ResourceRequestService.prototype.getServer = /**
     * @private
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
    ResourceRequestService.decorators = [
        { type: Injectable, args: [{
                    providedIn: 'root'
                },] }
    ];
    /** @nocollapse */
    ResourceRequestService.ctorParameters = function () { return [
        { type: ConfigurationsetupService },
        { type: HttpcallService }
    ]; };
    /** @nocollapse */ ResourceRequestService.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function ResourceRequestService_Factory() { return new ResourceRequestService(i0.ɵɵinject(i1.ConfigurationsetupService), i0.ɵɵinject(i2.HttpcallService)); }, token: ResourceRequestService, providedIn: "root" });
    return ResourceRequestService;
}());
export { ResourceRequestService };
if (false) {
    /**
     * @type {?}
     * @private
     */
    ResourceRequestService.prototype.config;
    /**
     * @type {?}
     * @private
     */
    ResourceRequestService.prototype.serviceRequest;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoicmVzb3VyY2VyZXF1ZXN0LnNlcnZpY2UuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9zZXJ2aWNlcy9odHRwY29uZmlndXJhdGlvbi9yZXNvdXJjZXJlcXVlc3Quc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUVBLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDM0MsT0FBTyxFQUFZLE9BQU8sR0FBRyxNQUFNLDBDQUEwQyxDQUFDO0FBQzlFLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSx1Q0FBdUMsQ0FBQztBQUN4RSxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSx1Q0FBdUMsQ0FBQztBQUNsRixPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0saUNBQWlDLENBQUM7Ozs7QUFFakU7SUFLRSxnQ0FBb0IsTUFBaUMsRUFDM0MsY0FBK0I7UUFEckIsV0FBTSxHQUFOLE1BQU0sQ0FBMkI7UUFDM0MsbUJBQWMsR0FBZCxjQUFjLENBQWlCO0lBQUksQ0FBQzs7Ozs7SUFFOUMsOENBQWE7Ozs7SUFBYixVQUFjLE9BQWlCOztZQUN2QixNQUFNLEdBQUcsSUFBSSxDQUFDLFNBQVMsQ0FBQyxjQUFjLENBQUMsV0FBVyxFQUFFLElBQUksQ0FBQyxNQUFNLENBQUMsYUFBYSxDQUFDO1FBQ3BGLE9BQU8sQ0FBQyxHQUFHLEdBQUcsTUFBTSxHQUFHLEdBQUcsR0FBRyxPQUFPLENBQUMsR0FBRyxDQUFDO1FBQ3pDLE9BQU8sSUFBSSxDQUFDLGVBQWUsQ0FBQyxPQUFPLENBQUMsQ0FBQztJQUN2QyxDQUFDOzs7Ozs7SUFFRCxnREFBZTs7Ozs7SUFBZixVQUFnQixPQUFpQixFQUFFLGtCQUEwQjtRQUExQixtQ0FBQSxFQUFBLDBCQUEwQjtRQUMzRCxJQUFJLENBQUMsa0JBQWtCLEVBQUU7O2dCQUNqQixNQUFNLEdBQUcsSUFBSSxDQUFDLFNBQVMsQ0FBQyxjQUFjLENBQUMsY0FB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QWMsQ0FBQyxhQUFhLENBQUMsQ0FBQztTQUN0RDtRQUNELE9BQU8sTUFBTSxDQUFDO0lBQ2hCLENBQUM7O2dCQXJIRixVQUFVLFNBQUM7b0JBQ1YsVUFBVSxFQUFFLE1BQU07aUJBQ25COzs7O2dCQUxRLHlCQUF5QjtnQkFEekIsZUFBZTs7O2lDQUp4QjtDQThIQyxBQXRIRCxJQXNIQztTQW5IWSxzQkFBc0I7Ozs7OztJQUVyQix3Q0FBeUM7Ozs7O0lBQ25ELGdEQUF1QyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IElDb25maWcgfSBmcm9tICcuLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuaW1wb3J0IHsgT2JzZXJ2YWJsZSB9IGZyb20gJ3J4anMnO1xyXG5pbXBvcnQgeyBJbmplY3RhYmxlIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IElSZXF1ZXN0LCBFTWV0aG9kLCB9IGZyb20gJy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBIdHRwY2FsbFNlcnZpY2UgfSBmcm9tICcuLi9odHRwY29uZmlndXJhdGlvbi9odHRwY2FsbC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSB9IGZyb20gJy4uL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBTZXJ2aWNlUmVxdWVzdCB9IGZyb20gJy4uLy4uL3NlcnZpY2UtcmVzb3VyY2UuY29uc3RhbnQnO1xyXG5cclxuQEluamVjdGFibGUoe1xyXG4gIHByb3ZpZGVkSW46ICdyb290J1xyXG59KVxyXG5leHBvcnQgY2xhc3MgUmVzb3VyY2VSZXF1ZXN0U2VydmljZSB7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgY29uZmlnOiBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlLFxyXG4gICAgcHJpdmF0ZSBzZXJ2aWNlUmVxdWVzdDogSHR0cGNhbGxTZXJ2aWNlKSB7IH1cclxuXHJcbiAgY2xhaW1SZXNvdXJjZShyZXF1ZXN0OiBJUmVxdWVzdCk6IE9ic2VydmFibGU8YW55PiB7XHJcbiAgICBjb25zdCBzZXJ2ZXIgPSB0aGlzLmdldFNlcnZlcihTZXJ2aWNlUmVxdWVzdC5DTEFJTVNFUlZFUiwgdGhpcy5jb25maWcuY29uZmlnc2VydmljZSk7XHJcbiAgICByZXF1ZXN0LnVybCA9IHNlcnZlciArICcvJyArIHJlcXVlc3QudXJsO1xyXG4gICAgcmV0dXJuIHRoaXMucmVzb3VyY2VSZXF1ZXN0KHJlcXVlc3QpO1xyXG4gIH1cclxuXHJcbiAgdXRpbGl0eVJlc291cmNlKHJlcXVlc3Q6IElSZXF1ZXN0LCBhbGxvd092ZXJpZGVTZXJ2ZXIgPSBmYWxzZSk6IE9ic2VydmFibGU8YW55PiB7XHJcbiAgICBpZiAoIWFsbG93T3ZlcmlkZVNlcnZlcikge1xyXG4gICAgICBjb25zdCBzZXJ2ZXIgPSB0aGlzLmdldFNlcnZlcihTZXJ2aWNlUmVxdWVzdC5VVElUSUxUWVNFUlZFUiwgdGhpcy5jb25maWcuY29uZmlnc2VydmljZSk7XHJcbiAgICAgIHJlcXVlc3QudXJsID0gc2VydmVyICsgJy8nICsgcmVxdWVzdC51cmw7XHJcbiAgICB9XHJcbiAgICByZXR1cm4gdGhpcy5yZXNvdXJjZVJlcXVlc3QocmVxdWVzdCk7XHJcbiAgfVxyXG5cclxuICB3b3JrRmxvd1Jlc291cmNlKHJlcXVlc3Q6IElSZXF1ZXN0LCBhbGxvd092ZXJpZGVTZXJ2ZXIgPSBmYWxzZSk6IE9ic2VydmFibGU8YW55PiB7XHJcbiAgICBpZiAoIWFsbG93T3ZlcmlkZVNlcnZlcikge1xyXG4gICAgICBjb25zdCBzZXJ2ZXIgPSB0aGlzLmdldFNlcnZlcihTZXJ2aWNlUmVxdWVzdC5XT1JLRkxPVywgdGhpcy5jb25maWcuY29uZmlnc2VydmljZSk7XHJcbiAgICAgIHJlcXVlc3QudXJsID0gc2VydmVyICsgJy8nICsgcmVxdWVzdC51cmw7XHJcbiAgICB9XHJcbiAgICByZXR1cm4gdGhpcy5yZXNvdXJjZVJlcXVlc3QocmVxdWVzdCk7XHJcbiAgfVxyXG5cclxuICBjb2Rlc1Jlc291cmNlKHJlcXVlc3Q6IElSZXF1ZXN0KTogT2JzZXJ2YWJsZTxhbnk+IHtcclxuICAgIGNvbnN0IHNlcnZlciA9IHRoaXMuZ2V0U2VydmVyKFNlcnZpY2VSZXF1ZXN0LkNPREVTRVJWRVIsIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UpO1xyXG4gICAgcmVxdWVzdC51cmwgPSBzZXJ2ZXIgKyAnLycgKyByZXF1ZXN0LnVybDtcclxuICAgIHJldHVybiB0aGlzLnJlc291cmNlUmVxdWVzdChyZXF1ZXN0KTtcclxuICB9XHJcblxyXG4gIHVzZXJSZXNvdXJjZShyZXF1ZXN0OiBJUmVxdWVzdCk6IE9ic2VydmFibGU8YW55PiB7XHJcbiAgICBjb25zdCBzZXJ2ZXIgPSB0aGlzLmdldFNlcnZlcihTZXJ2aWNlUmVxdWVzdC5VU0VSU0VSVkVSLCB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlKTtcclxuICAgIHJlcXVlc3QudXJsID0gc2VydmVyICsgJy8nICsgcmVxdWVzdC51cmw7XHJcbiAgICByZXR1cm4gdGhpcy5yZXNvdXJjZVJlcXVlc3QocmVxdWVzdCk7XHJcbiAgfVxyXG5cclxuICBtdWx0aUxpbmd1YWxSZXNvdXJjZShyZXF1ZXN0OiBJUmVxdWVzdCk6IE9ic2VydmFibGU8YW55PiB7XHJcbiAgICBjb25zdCBzZXJ2ZXIgPSB0aGlzLmdldFNlcnZlcihTZXJ2aWNlUmVxdWVzdC5SRVNPVVJDRVNFUlZFUiwgdGhpcy5jb25maWcuY29uZmlnc2VydmljZSk7XHJcbiAgICByZXF1ZXN0LnVybCA9IHNlcnZlciArICcvJyArIHJlcXVlc3QudXJsO1xyXG4gICAgcmV0dXJuIHRoaXMucmVzb3VyY2VSZXF1ZXN0KHJlcXVlc3QpO1xyXG4gIH1cclxuXHJcbiAgY2xhaW1BUElSZXNvdXJjZShyZXF1ZXN0OiBJUmVxdWVzdCk6IE9ic2VydmFibGU8YW55PiB7XHJcbiAgICBjb25zdCBzZXJ2ZXIgPSB0aGlzLmdldFNlcnZlcihTZXJ2aWNlUmVxdWVzdC5STUFTRVJWRVIsIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UpO1xyXG4gICAgcmVxdWVzdC51cmwgPSBzZXJ2ZXIgKyAnLycgKyByZXF1ZXN0LnVybDtcclxuICAgIHJldHVybiB0aGlzLnJlc291cmNlUmVxdWVzdChyZXF1ZXN0KTtcclxuICB9XHJcblxyXG4gIGNyZWF0ZUNsYWltQVBJUGF0aChocmVmOiBzdHJpbmcpOiBzdHJpbmcge1xyXG4gICAgcmV0dXJuIHRoaXMuZ2V0U2VydmVyKFNlcnZpY2VSZXF1ZXN0LlJNQVNFUlZFUiwgdGhpcy5jb25maWcuY29uZmlnc2VydmljZSkgKyAnLycgKyBocmVmO1xyXG4gIH1cclxuXHJcbiAgY3JlYXRlQ2xhaW1QYXRoKGhyZWY6IHN0cmluZyk6IHN0cmluZyB7XHJcbiAgICByZXR1cm4gdGhpcy5nZXRTZXJ2ZXIoU2VydmljZVJlcXVlc3QuQ0xBSU1TRVJWRVIsIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UpICsgJy8nICsgaHJlZjtcclxuICB9XHJcblxyXG4gIGNyZWF0ZVVzZXJQYXRoKGhyZWY6IHN0cmluZyk6IHN0cmluZyB7XHJcbiAgICByZXR1cm4gdGhpcy5nZXRTZXJ2ZXIoU2VydmljZVJlcXVlc3QuVVNFUlNFUlZFUiwgdGhpcy5jb25maWcuY29uZmlnc2VydmljZSkgKyAnLycgKyBocmVmO1xyXG4gIH1cclxuXHJcblxyXG4gIGNyZWF0ZUNvZGVQYXRoKGhyZWY6IHN0cmluZyk6IHN0cmluZyB7XHJcbiAgICByZXR1cm4gdGhpcy5nZXRTZXJ2ZXIoU2VydmljZVJlcXVlc3QuQ09ERVNFUlZFUiwgdGhpcy5jb25maWcuY29uZmlnc2VydmljZSkgKyAnLycgKyBocmVmO1xyXG4gIH1cclxuXHJcbiAgY3JlYXRlVXRpbHR5UGF0aChocmVmOiBzdHJpbmcpOiBzdHJpbmcge1xyXG4gICAgcmV0dXJuIHRoaXMuZ2V0U2VydmVyKFNlcnZpY2VSZXF1ZXN0LlVUSVRJTFRZU0VSVkVSLCB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlKSArICcvJyArIGhyZWY7XHJcbiAgfVxyXG5cclxuICBjcmVhdGVSZXNvdXJjZVBhdGgoaHJlZjogc3RyaW5nKTogc3RyaW5nIHtcclxuICAgIHJldHVybiB0aGlzLmdldFNlcnZlcihTZXJ2aWNlUmVxdWVzdC5SRVNPVVJDRVNFUlZFUiwgdGhpcy5jb25maWcuY29uZmlnc2VydmljZSkgKyAnLycgKyBocmVmO1xyXG4gIH1cclxuXHJcbiAgY3JlYXRlV29ya0Zsb3dQYXRoKGhyZWY6IHN0cmluZyk6IHN0cmluZyB7XHJcbiAgICByZXR1cm4gdGhpcy5nZXRTZXJ2ZXIoU2VydmljZVJlcXVlc3QuV09SS0ZMT1csIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UpICsgJy8nICsgaHJlZjtcclxuICB9XHJcbiAgXHJcbiAgY3JlYXRlRW5pdGl5UGF0aChocmVmOiBzdHJpbmcpOiBzdHJpbmcge1xyXG4gICAgcmV0dXJuIHRoaXMuZ2V0U2VydmVyKFNlcnZpY2VSZXF1ZXN0LkVOVElUWVNFUlZFUiwgdGhpcy5jb25maWcuY29uZmlnc2VydmljZSkgKyAnLycgKyBocmVmO1xyXG4gIH1cclxuXHJcblxyXG4gIHByaXZhdGUgcmVzb3VyY2VSZXF1ZXN0KHJlcXVlc3Q6IElSZXF1ZXN0KTogT2JzZXJ2YWJsZTxhbnk+IHtcclxuXHJcbiAgICBzd2l0Y2ggKHJlcXVlc3QubWV0aG9kdHlwZSkge1xyXG4gICAgICBjYXNlIEVNZXRob2QuR0VUOlxyXG4gICAgICAgIHJldHVybiB0aGlzLnNlcnZpY2VSZXF1ZXN0LmdldChyZXF1ZXN0LnVybCwgcmVxdWVzdC5wYXJhbXMpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEVNZXRob2QuUEFUQ0g6XHJcbiAgICAgICAgcmV0dXJuIHRoaXMuc2VydmljZVJlcXVlc3QucGF0Y2gocmVxdWVzdC51cmwsIHJlcXVlc3QuYm9keSk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgRU1ldGhvZC5QVVQ6XHJcbiAgICAgICAgcmV0dXJuIHRoaXMuc2VydmljZVJlcXVlc3QucHV0KHJlcXVlc3QudXJsLCByZXF1ZXN0LmJvZHkpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEVNZXRob2QuUE9TVDpcclxuICAgICAgICByZXR1cm4gdGhpcy5zZXJ2aWNlUmVxdWVzdC5wb3N0KHJlcXVlc3QudXJsLCByZXF1ZXN0LmJvZHksIHJlcXVlc3QucGFyYW1zKTtcclxuICAgICAgY2FzZSBFTWV0aG9kLkRFTEVURTpcclxuICAgICAgICByZXR1cm4gdGhpcy5zZXJ2aWNlUmVxdWVzdC5kZWxldGUocmVxdWVzdC51cmwpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBnZXRTZXJ2ZXIoc2VydmljZVJlcXVlc3Q6IFNlcnZpY2VSZXF1ZXN0LCBjb25maWc6IElDb25maWcpIHtcclxuICAgIGxldCBzZXJ2ZXIgPSAnJztcclxuICAgIHNlcnZlciA9IGNvbmZpZy5TRVJWRVJbc2VydmljZVJlcXVlc3RdO1xyXG4gICAgaWYgKHNlcnZlciA9PT0gdW5kZWZpbmVkIHx8IHNlcnZlciA9PT0gbnVsbCkge1xyXG4gICAgICBzZXJ2ZXIgPSBjb25maWcuU0VSVkVSW1NlcnZpY2VSZXF1ZXN0LkNMQUlNU1JPT1RVUkldO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIHNlcnZlcjtcclxuICB9XHJcbn1cclxuIl19