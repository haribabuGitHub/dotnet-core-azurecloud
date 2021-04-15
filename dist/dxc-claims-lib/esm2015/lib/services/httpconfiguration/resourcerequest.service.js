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
export class ResourceRequestService {
    /**
     * @param {?} config
     * @param {?} serviceRequest
     */
    constructor(config, serviceRequest) {
        this.config = config;
        this.serviceRequest = serviceRequest;
    }
    /**
     * @param {?} request
     * @return {?}
     */
    claimResource(request) {
        /** @type {?} */
        const server = this.getServer(ServiceRequest.CLAIMSERVER, this.config.configservice);
        request.url = server + '/' + request.url;
        return this.resourceRequest(request);
    }
    /**
     * @param {?} request
     * @param {?=} allowOverideServer
     * @return {?}
     */
    utilityResource(request, allowOverideServer = false) {
        if (!allowOverideServer) {
            /** @type {?} */
            const server = this.getServer(ServiceRequest.UTITILTYSERVER, this.config.configservice);
            request.url = server + '/' + request.url;
        }
        return this.resourceRequest(request);
    }
    /**
     * @param {?} request
     * @param {?=} allowOverideServer
     * @return {?}
     */
    workFlowResource(request, allowOverideServer = false) {
        if (!allowOverideServer) {
            /** @type {?} */
            const server = this.getServer(ServiceRequest.WORKFLOW, this.config.configservice);
            request.url = server + '/' + request.url;
        }
        return this.resourceRequest(request);
    }
    /**
     * @param {?} request
     * @return {?}
     */
    codesResource(request) {
        /** @type {?} */
        const server = this.getServer(ServiceRequest.CODESERVER, this.config.configservice);
        request.url = server + '/' + request.url;
        return this.resourceRequest(request);
    }
    /**
     * @param {?} request
     * @return {?}
     */
    userResource(request) {
        /** @type {?} */
        const server = this.getServer(ServiceRequest.USERSERVER, this.config.configservice);
        request.url = server + '/' + request.url;
        return this.resourceRequest(request);
    }
    /**
     * @param {?} request
     * @return {?}
     */
    multiLingualResource(request) {
        /** @type {?} */
        const server = this.getServer(ServiceRequest.RESOURCESERVER, this.config.configservice);
        request.url = server + '/' + request.url;
        return this.resourceRequest(request);
    }
    /**
     * @param {?} request
     * @return {?}
     */
    claimAPIResource(request) {
        /** @type {?} */
        const server = this.getServer(ServiceRequest.RMASERVER, this.config.configservice);
        request.url = server + '/' + request.url;
        return this.resourceRequest(request);
    }
    /**
     * @param {?} href
     * @return {?}
     */
    createClaimAPIPath(href) {
        return this.getServer(ServiceRequest.RMASERVER, this.config.configservice) + '/' + href;
    }
    /**
     * @param {?} href
     * @return {?}
     */
    createClaimPath(href) {
        return this.getServer(ServiceRequest.CLAIMSERVER, this.config.configservice) + '/' + href;
    }
    /**
     * @param {?} href
     * @return {?}
     */
    createUserPath(href) {
        return this.getServer(ServiceRequest.USERSERVER, this.config.configservice) + '/' + href;
    }
    /**
     * @param {?} href
     * @return {?}
     */
    createCodePath(href) {
        return this.getServer(ServiceRequest.CODESERVER, this.config.configservice) + '/' + href;
    }
    /**
     * @param {?} href
     * @return {?}
     */
    createUtiltyPath(href) {
        return this.getServer(ServiceRequest.UTITILTYSERVER, this.config.configservice) + '/' + href;
    }
    /**
     * @param {?} href
     * @return {?}
     */
    createResourcePath(href) {
        return this.getServer(ServiceRequest.RESOURCESERVER, this.config.configservice) + '/' + href;
    }
    /**
     * @param {?} href
     * @return {?}
     */
    createWorkFlowPath(href) {
        return this.getServer(ServiceRequest.WORKFLOW, this.config.configservice) + '/' + href;
    }
    /**
     * @param {?} href
     * @return {?}
     */
    createEnitiyPath(href) {
        return this.getServer(ServiceRequest.ENTITYSERVER, this.config.configservice) + '/' + href;
    }
    /**
     * @private
     * @param {?} request
     * @return {?}
     */
    resourceRequest(request) {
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
    }
    /**
     * @private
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
ResourceRequestService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
/** @nocollapse */
ResourceRequestService.ctorParameters = () => [
    { type: ConfigurationsetupService },
    { type: HttpcallService }
];
/** @nocollapse */ ResourceRequestService.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function ResourceRequestService_Factory() { return new ResourceRequestService(i0.ɵɵinject(i1.ConfigurationsetupService), i0.ɵɵinject(i2.HttpcallService)); }, token: ResourceRequestService, providedIn: "root" });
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoicmVzb3VyY2VyZXF1ZXN0LnNlcnZpY2UuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9zZXJ2aWNlcy9odHRwY29uZmlndXJhdGlvbi9yZXNvdXJjZXJlcXVlc3Quc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUVBLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDM0MsT0FBTyxFQUFZLE9BQU8sR0FBRyxNQUFNLDBDQUEwQyxDQUFDO0FBQzlFLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSx1Q0FBdUMsQ0FBQztBQUN4RSxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSx1Q0FBdUMsQ0FBQztBQUNsRixPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0saUNBQWlDLENBQUM7Ozs7QUFLakUsTUFBTSxPQUFPLHNCQUFzQjs7Ozs7SUFFakMsWUFBb0IsTUFBaUMsRUFDM0MsY0FBK0I7UUFEckIsV0FBTSxHQUFOLE1BQU0sQ0FBMkI7UUFDM0MsbUJBQWMsR0FBZCxjQUFjLENBQWlCO0lBQUksQ0FBQzs7Ozs7SUFFOUMsYUFBYSxDQUFDLE9BQWlCOztjQUN2QixNQUFNLEdBQUcsSUFBSSxDQUFDLFNBQVMsQ0FBQyxjQUFjLENBQUMsV0FBVyxFQUFFLElBQUksQ0FBQyxNQUFNLENBQUMsYUFBYSxDQUFDO1FBQ3BGLE9BQU8sQ0FBQyxHQUFHLEdBQUcsTUFBTSxHQUFHLEdBQUcsR0FBRyxPQUFPLENBQUMsR0FBRyxDQUFDO1FBQ3pDLE9BQU8sSUFBSSxDQUFDLGVBQWUsQ0FBQyxPQUFPLENBQUMsQ0FBQztJQUN2QyxDQUFDOzs7Ozs7SUFFRCxlQUFlLENBQUMsT0FBaUIsRUFBRSxrQkFBa0IsR0FBRyxLQUFLO1FBQzNELElBQUksQ0FBQyxrQkFBa0IsRUFBRTs7a0JBQ2pCLE1BQU0sR0FBRyxJQUFJLENBQUMsU0FBUyxDQUFDLGNBQWMsQ0FBQyxjQUFjLEVBQUUsSUFBSSxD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dGVudCI6WyJpbXBvcnQgeyBJQ29uZmlnIH0gZnJvbSAnLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IE9ic2VydmFibGUgfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgSW5qZWN0YWJsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBJUmVxdWVzdCwgRU1ldGhvZCwgfSBmcm9tICcuLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuaW1wb3J0IHsgSHR0cGNhbGxTZXJ2aWNlIH0gZnJvbSAnLi4vaHR0cGNvbmZpZ3VyYXRpb24vaHR0cGNhbGwuc2VydmljZSc7XHJcbmltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLi9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgU2VydmljZVJlcXVlc3QgfSBmcm9tICcuLi8uLi9zZXJ2aWNlLXJlc291cmNlLmNvbnN0YW50JztcclxuXHJcbkBJbmplY3RhYmxlKHtcclxuICBwcm92aWRlZEluOiAncm9vdCdcclxufSlcclxuZXhwb3J0IGNsYXNzIFJlc291cmNlUmVxdWVzdFNlcnZpY2Uge1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGNvbmZpZzogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSxcclxuICAgIHByaXZhdGUgc2VydmljZVJlcXVlc3Q6IEh0dHBjYWxsU2VydmljZSkgeyB9XHJcblxyXG4gIGNsYWltUmVzb3VyY2UocmVxdWVzdDogSVJlcXVlc3QpOiBPYnNlcnZhYmxlPGFueT4ge1xyXG4gICAgY29uc3Qgc2VydmVyID0gdGhpcy5nZXRTZXJ2ZXIoU2VydmljZVJlcXVlc3QuQ0xBSU1TRVJWRVIsIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UpO1xyXG4gICAgcmVxdWVzdC51cmwgPSBzZXJ2ZXIgKyAnLycgKyByZXF1ZXN0LnVybDtcclxuICAgIHJldHVybiB0aGlzLnJlc291cmNlUmVxdWVzdChyZXF1ZXN0KTtcclxuICB9XHJcblxyXG4gIHV0aWxpdHlSZXNvdXJjZShyZXF1ZXN0OiBJUmVxdWVzdCwgYWxsb3dPdmVyaWRlU2VydmVyID0gZmFsc2UpOiBPYnNlcnZhYmxlPGFueT4ge1xyXG4gICAgaWYgKCFhbGxvd092ZXJpZGVTZXJ2ZXIpIHtcclxuICAgICAgY29uc3Qgc2VydmVyID0gdGhpcy5nZXRTZXJ2ZXIoU2VydmljZVJlcXVlc3QuVVRJVElMVFlTRVJWRVIsIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UpO1xyXG4gICAgICByZXF1ZXN0LnVybCA9IHNlcnZlciArICcvJyArIHJlcXVlc3QudXJsO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIHRoaXMucmVzb3VyY2VSZXF1ZXN0KHJlcXVlc3QpO1xyXG4gIH1cclxuXHJcbiAgd29ya0Zsb3dSZXNvdXJjZShyZXF1ZXN0OiBJUmVxdWVzdCwgYWxsb3dPdmVyaWRlU2VydmVyID0gZmFsc2UpOiBPYnNlcnZhYmxlPGFueT4ge1xyXG4gICAgaWYgKCFhbGxvd092ZXJpZGVTZXJ2ZXIpIHtcclxuICAgICAgY29uc3Qgc2VydmVyID0gdGhpcy5nZXRTZXJ2ZXIoU2VydmljZVJlcXVlc3QuV09SS0ZMT1csIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UpO1xyXG4gICAgICByZXF1ZXN0LnVybCA9IHNlcnZlciArICcvJyArIHJlcXVlc3QudXJsO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIHRoaXMucmVzb3VyY2VSZXF1ZXN0KHJlcXVlc3QpO1xyXG4gIH1cclxuXHJcbiAgY29kZXNSZXNvdXJjZShyZXF1ZXN0OiBJUmVxdWVzdCk6IE9ic2VydmFibGU8YW55PiB7XHJcbiAgICBjb25zdCBzZXJ2ZXIgPSB0aGlzLmdldFNlcnZlcihTZXJ2aWNlUmVxdWVzdC5DT0RFU0VSVkVSLCB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlKTtcclxuICAgIHJlcXVlc3QudXJsID0gc2VydmVyICsgJy8nICsgcmVxdWVzdC51cmw7XHJcbiAgICByZXR1cm4gdGhpcy5yZXNvdXJjZVJlcXVlc3QocmVxdWVzdCk7XHJcbiAgfVxyXG5cclxuICB1c2VyUmVzb3VyY2UocmVxdWVzdDogSVJlcXVlc3QpOiBPYnNlcnZhYmxlPGFueT4ge1xyXG4gICAgY29uc3Qgc2VydmVyID0gdGhpcy5nZXRTZXJ2ZXIoU2VydmljZVJlcXVlc3QuVVNFUlNFUlZFUiwgdGhpcy5jb25maWcuY29uZmlnc2VydmljZSk7XHJcbiAgICByZXF1ZXN0LnVybCA9IHNlcnZlciArICcvJyArIHJlcXVlc3QudXJsO1xyXG4gICAgcmV0dXJuIHRoaXMucmVzb3VyY2VSZXF1ZXN0KHJlcXVlc3QpO1xyXG4gIH1cclxuXHJcbiAgbXVsdGlMaW5ndWFsUmVzb3VyY2UocmVxdWVzdDogSVJlcXVlc3QpOiBPYnNlcnZhYmxlPGFueT4ge1xyXG4gICAgY29uc3Qgc2VydmVyID0gdGhpcy5nZXRTZXJ2ZXIoU2VydmljZVJlcXVlc3QuUkVTT1VSQ0VTRVJWRVIsIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UpO1xyXG4gICAgcmVxdWVzdC51cmwgPSBzZXJ2ZXIgKyAnLycgKyByZXF1ZXN0LnVybDtcclxuICAgIHJldHVybiB0aGlzLnJlc291cmNlUmVxdWVzdChyZXF1ZXN0KTtcclxuICB9XHJcblxyXG4gIGNsYWltQVBJUmVzb3VyY2UocmVxdWVzdDogSVJlcXVlc3QpOiBPYnNlcnZhYmxlPGFueT4ge1xyXG4gICAgY29uc3Qgc2VydmVyID0gdGhpcy5nZXRTZXJ2ZXIoU2VydmljZVJlcXVlc3QuUk1BU0VSVkVSLCB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlKTtcclxuICAgIHJlcXVlc3QudXJsID0gc2VydmVyICsgJy8nICsgcmVxdWVzdC51cmw7XHJcbiAgICByZXR1cm4gdGhpcy5yZXNvdXJjZVJlcXVlc3QocmVxdWVzdCk7XHJcbiAgfVxyXG5cclxuICBjcmVhdGVDbGFpbUFQSVBhdGgoaHJlZjogc3RyaW5nKTogc3RyaW5nIHtcclxuICAgIHJldHVybiB0aGlzLmdldFNlcnZlcihTZXJ2aWNlUmVxdWVzdC5STUFTRVJWRVIsIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UpICsgJy8nICsgaHJlZjtcclxuICB9XHJcblxyXG4gIGNyZWF0ZUNsYWltUGF0aChocmVmOiBzdHJpbmcpOiBzdHJpbmcge1xyXG4gICAgcmV0dXJuIHRoaXMuZ2V0U2VydmVyKFNlcnZpY2VSZXF1ZXN0LkNMQUlNU0VSVkVSLCB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlKSArICcvJyArIGhyZWY7XHJcbiAgfVxyXG5cclxuICBjcmVhdGVVc2VyUGF0aChocmVmOiBzdHJpbmcpOiBzdHJpbmcge1xyXG4gICAgcmV0dXJuIHRoaXMuZ2V0U2VydmVyKFNlcnZpY2VSZXF1ZXN0LlVTRVJTRVJWRVIsIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UpICsgJy8nICsgaHJlZjtcclxuICB9XHJcblxyXG5cclxuICBjcmVhdGVDb2RlUGF0aChocmVmOiBzdHJpbmcpOiBzdHJpbmcge1xyXG4gICAgcmV0dXJuIHRoaXMuZ2V0U2VydmVyKFNlcnZpY2VSZXF1ZXN0LkNPREVTRVJWRVIsIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UpICsgJy8nICsgaHJlZjtcclxuICB9XHJcblxyXG4gIGNyZWF0ZVV0aWx0eVBhdGgoaHJlZjogc3RyaW5nKTogc3RyaW5nIHtcclxuICAgIHJldHVybiB0aGlzLmdldFNlcnZlcihTZXJ2aWNlUmVxdWVzdC5VVElUSUxUWVNFUlZFUiwgdGhpcy5jb25maWcuY29uZmlnc2VydmljZSkgKyAnLycgKyBocmVmO1xyXG4gIH1cclxuXHJcbiAgY3JlYXRlUmVzb3VyY2VQYXRoKGhyZWY6IHN0cmluZyk6IHN0cmluZyB7XHJcbiAgICByZXR1cm4gdGhpcy5nZXRTZXJ2ZXIoU2VydmljZVJlcXVlc3QuUkVTT1VSQ0VTRVJWRVIsIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UpICsgJy8nICsgaHJlZjtcclxuICB9XHJcblxyXG4gIGNyZWF0ZVdvcmtGbG93UGF0aChocmVmOiBzdHJpbmcpOiBzdHJpbmcge1xyXG4gICAgcmV0dXJuIHRoaXMuZ2V0U2VydmVyKFNlcnZpY2VSZXF1ZXN0LldPUktGTE9XLCB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlKSArICcvJyArIGhyZWY7XHJcbiAgfVxyXG4gIFxyXG4gIGNyZWF0ZUVuaXRpeVBhdGgoaHJlZjogc3RyaW5nKTogc3RyaW5nIHtcclxuICAgIHJldHVybiB0aGlzLmdldFNlcnZlcihTZXJ2aWNlUmVxdWVzdC5FTlRJVFlTRVJWRVIsIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UpICsgJy8nICsgaHJlZjtcclxuICB9XHJcblxyXG5cclxuICBwcml2YXRlIHJlc291cmNlUmVxdWVzdChyZXF1ZXN0OiBJUmVxdWVzdCk6IE9ic2VydmFibGU8YW55PiB7XHJcblxyXG4gICAgc3dpdGNoIChyZXF1ZXN0Lm1ldGhvZHR5cGUpIHtcclxuICAgICAgY2FzZSBFTWV0aG9kLkdFVDpcclxuICAgICAgICByZXR1cm4gdGhpcy5zZXJ2aWNlUmVxdWVzdC5nZXQocmVxdWVzdC51cmwsIHJlcXVlc3QucGFyYW1zKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBFTWV0aG9kLlBBVENIOlxyXG4gICAgICAgIHJldHVybiB0aGlzLnNlcnZpY2VSZXF1ZXN0LnBhdGNoKHJlcXVlc3QudXJsLCByZXF1ZXN0LmJvZHkpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEVNZXRob2QuUFVUOlxyXG4gICAgICAgIHJldHVybiB0aGlzLnNlcnZpY2VSZXF1ZXN0LnB1dChyZXF1ZXN0LnVybCwgcmVxdWVzdC5ib2R5KTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBFTWV0aG9kLlBPU1Q6XHJcbiAgICAgICAgcmV0dXJuIHRoaXMuc2VydmljZVJlcXVlc3QucG9zdChyZXF1ZXN0LnVybCwgcmVxdWVzdC5ib2R5LCByZXF1ZXN0LnBhcmFtcyk7XHJcbiAgICAgIGNhc2UgRU1ldGhvZC5ERUxFVEU6XHJcbiAgICAgICAgcmV0dXJuIHRoaXMuc2VydmljZVJlcXVlc3QuZGVsZXRlKHJlcXVlc3QudXJsKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHByaXZhdGUgZ2V0U2VydmVyKHNlcnZpY2VSZXF1ZXN0OiBTZXJ2aWNlUmVxdWVzdCwgY29uZmlnOiBJQ29uZmlnKSB7XHJcbiAgICBsZXQgc2VydmVyID0gJyc7XHJcbiAgICBzZXJ2ZXIgPSBjb25maWcuU0VSVkVSW3NlcnZpY2VSZXF1ZXN0XTtcclxuICAgIGlmIChzZXJ2ZXIgPT09IHVuZGVmaW5lZCB8fCBzZXJ2ZXIgPT09IG51bGwpIHtcclxuICAgICAgc2VydmVyID0gY29uZmlnLlNFUlZFUltTZXJ2aWNlUmVxdWVzdC5DTEFJTVNST09UVVJJXTtcclxuICAgIH1cclxuICAgIHJldHVybiBzZXJ2ZXI7XHJcbiAgfVxyXG59XHJcbiJdfQ==