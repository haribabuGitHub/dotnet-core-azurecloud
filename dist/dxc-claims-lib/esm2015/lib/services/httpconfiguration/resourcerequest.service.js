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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoicmVzb3VyY2VyZXF1ZXN0LnNlcnZpY2UuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9zZXJ2aWNlcy9odHRwY29uZmlndXJhdGlvbi9yZXNvdXJjZXJlcXVlc3Quc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUVBLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDM0MsT0FBTyxFQUFZLE9BQU8sR0FBRyxNQUFNLDBDQUEwQyxDQUFDO0FBQzlFLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSx1Q0FBdUMsQ0FBQztBQUN4RSxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSx1Q0FBdUMsQ0FBQztBQUNsRixPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0saUNBQWlDLENBQUM7Ozs7QUFLakUsTUFBTSxPQUFPLHNCQUFzQjs7Ozs7SUFFakMsWUFBb0IsTUFBaUMsRUFDM0MsY0FBK0I7UUFEckIsV0FBTSxHQUFOLE1BQU0sQ0FBMkI7UUFDM0MsbUJBQWMsR0FBZCxjQUFjLENBQWlCO0lBQUksQ0FBQzs7Ozs7SUFFOUMsYUFBYSxDQUFDLE9BQWlCOztjQUN2QixNQUFNLEdBQUcsSUFBSSxDQUFDLFNBQVMsQ0FBQyxjQUFjLENBQUMsV0FBVyxFQUFFLElBQUksQ0FBQyxNQUFNLENBQUMsYUFBYSxDQUFDO1FBQ3BGLE9BQU8sQ0FBQyxHQUFHLEdBQUcsTUFBTSxHQUFHLEdBQUcsR0FBRyxPQUFPLENBQUMsR0FBRyxDQUFDO1FBQ3pDLE9BQU8sSUFBSSxDQUFDLGVBQWUsQ0FBQyxPQUFPLENBQUMsQ0FBQztJQUN2QyxDQUFDOzs7Ozs7SUFFRCxlQUFlLENBQUMsT0FBaUIsRUFBRSxrQkFBa0IsR0FBRyxLQUFLO1FBQzNELElBQUksQ0FBQyxrQkFBa0IsRUFBRTs7a0JBQ2pCLE1BQU0sR0FBRyxJQUFJLENBQUMsU0FBUyxDQUFDLGNBQWMsQ0FBQyxjQUFjLEVBQUUsSUFBSSxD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QWMsQ0FBQyxNQUFNLENBQUMsT0FBTyxDQUFDLEdBQUcsQ0FBQyxDQUFDO2dCQUMvQyxNQUFNO1lBQ1I7Z0JBQ0UsTUFBTTtTQUNUO0lBQ0gsQ0FBQzs7Ozs7OztJQUVPLFNBQVMsQ0FBQyxjQUE4QixFQUFFLE1BQWU7O1lBQzNELE1BQU0sR0FBRyxFQUFFO1FBQ2YsTUFBTSxHQUFHLE1BQU0sQ0FBQyxNQUFNLENBQUMsY0FBYyxDQUFDLENBQUM7UUFDdkMsSUFBSSxNQUFNLEtBQUssU0FBUyxJQUFJLE1BQU0sS0FBSyxJQUFJLEVBQUU7WUFDM0MsTUFBTSxHQUFHLE1BQU0sQ0FBQyxNQUFNLENBQUMsY0FBYyxDQUFDLGFBQWEsQ0FBQyxDQUFDO1NBQ3REO1FBQ0QsT0FBTyxNQUFNLENBQUM7SUFDaEIsQ0FBQzs7O1lBekdGLFVBQVUsU0FBQztnQkFDVixVQUFVLEVBQUUsTUFBTTthQUNuQjs7OztZQUxRLHlCQUF5QjtZQUR6QixlQUFlOzs7Ozs7OztJQVNWLHdDQUF5Qzs7Ozs7SUFDbkQsZ0RBQXVDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgSUNvbmZpZyB9IGZyb20gJy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBPYnNlcnZhYmxlIH0gZnJvbSAncnhqcyc7XHJcbmltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgSVJlcXVlc3QsIEVNZXRob2QsIH0gZnJvbSAnLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IEh0dHBjYWxsU2VydmljZSB9IGZyb20gJy4uL2h0dHBjb25maWd1cmF0aW9uL2h0dHBjYWxsLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi4vc3RhcnR1cC9jb25maWd1cmF0aW9uc2V0dXAuc2VydmljZSc7XHJcbmltcG9ydCB7IFNlcnZpY2VSZXF1ZXN0IH0gZnJvbSAnLi4vLi4vc2VydmljZS1yZXNvdXJjZS5jb25zdGFudCc7XHJcblxyXG5ASW5qZWN0YWJsZSh7XHJcbiAgcHJvdmlkZWRJbjogJ3Jvb3QnXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBSZXNvdXJjZVJlcXVlc3RTZXJ2aWNlIHtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBjb25maWc6IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UsXHJcbiAgICBwcml2YXRlIHNlcnZpY2VSZXF1ZXN0OiBIdHRwY2FsbFNlcnZpY2UpIHsgfVxyXG5cclxuICBjbGFpbVJlc291cmNlKHJlcXVlc3Q6IElSZXF1ZXN0KTogT2JzZXJ2YWJsZTxhbnk+IHtcclxuICAgIGNvbnN0IHNlcnZlciA9IHRoaXMuZ2V0U2VydmVyKFNlcnZpY2VSZXF1ZXN0LkNMQUlNU0VSVkVSLCB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlKTtcclxuICAgIHJlcXVlc3QudXJsID0gc2VydmVyICsgJy8nICsgcmVxdWVzdC51cmw7XHJcbiAgICByZXR1cm4gdGhpcy5yZXNvdXJjZVJlcXVlc3QocmVxdWVzdCk7XHJcbiAgfVxyXG5cclxuICB1dGlsaXR5UmVzb3VyY2UocmVxdWVzdDogSVJlcXVlc3QsIGFsbG93T3ZlcmlkZVNlcnZlciA9IGZhbHNlKTogT2JzZXJ2YWJsZTxhbnk+IHtcclxuICAgIGlmICghYWxsb3dPdmVyaWRlU2VydmVyKSB7XHJcbiAgICAgIGNvbnN0IHNlcnZlciA9IHRoaXMuZ2V0U2VydmVyKFNlcnZpY2VSZXF1ZXN0LlVUSVRJTFRZU0VSVkVSLCB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlKTtcclxuICAgICAgcmVxdWVzdC51cmwgPSBzZXJ2ZXIgKyAnLycgKyByZXF1ZXN0LnVybDtcclxuICAgIH1cclxuICAgIHJldHVybiB0aGlzLnJlc291cmNlUmVxdWVzdChyZXF1ZXN0KTtcclxuICB9XHJcblxyXG4gIGNvZGVzUmVzb3VyY2UocmVxdWVzdDogSVJlcXVlc3QpOiBPYnNlcnZhYmxlPGFueT4ge1xyXG4gICAgY29uc3Qgc2VydmVyID0gdGhpcy5nZXRTZXJ2ZXIoU2VydmljZVJlcXVlc3QuQ09ERVNFUlZFUiwgdGhpcy5jb25maWcuY29uZmlnc2VydmljZSk7XHJcbiAgICByZXF1ZXN0LnVybCA9IHNlcnZlciArICcvJyArIHJlcXVlc3QudXJsO1xyXG4gICAgcmV0dXJuIHRoaXMucmVzb3VyY2VSZXF1ZXN0KHJlcXVlc3QpO1xyXG4gIH1cclxuXHJcbiAgdXNlclJlc291cmNlKHJlcXVlc3Q6IElSZXF1ZXN0KTogT2JzZXJ2YWJsZTxhbnk+IHtcclxuICAgIGNvbnN0IHNlcnZlciA9IHRoaXMuZ2V0U2VydmVyKFNlcnZpY2VSZXF1ZXN0LlVTRVJTRVJWRVIsIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UpO1xyXG4gICAgcmVxdWVzdC51cmwgPSBzZXJ2ZXIgKyAnLycgKyByZXF1ZXN0LnVybDtcclxuICAgIHJldHVybiB0aGlzLnJlc291cmNlUmVxdWVzdChyZXF1ZXN0KTtcclxuICB9XHJcblxyXG4gIG11bHRpTGluZ3VhbFJlc291cmNlKHJlcXVlc3Q6IElSZXF1ZXN0KTogT2JzZXJ2YWJsZTxhbnk+IHtcclxuICAgIGNvbnN0IHNlcnZlciA9IHRoaXMuZ2V0U2VydmVyKFNlcnZpY2VSZXF1ZXN0LlJFU09VUkNFU0VSVkVSLCB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlKTtcclxuICAgIHJlcXVlc3QudXJsID0gc2VydmVyICsgJy8nICsgcmVxdWVzdC51cmw7XHJcbiAgICByZXR1cm4gdGhpcy5yZXNvdXJjZVJlcXVlc3QocmVxdWVzdCk7XHJcbiAgfVxyXG5cclxuICBjbGFpbUFQSVJlc291cmNlKHJlcXVlc3Q6IElSZXF1ZXN0KTogT2JzZXJ2YWJsZTxhbnk+IHtcclxuICAgIGNvbnN0IHNlcnZlciA9IHRoaXMuZ2V0U2VydmVyKFNlcnZpY2VSZXF1ZXN0LlJNQVNFUlZFUiwgdGhpcy5jb25maWcuY29uZmlnc2VydmljZSk7XHJcbiAgICByZXF1ZXN0LnVybCA9IHNlcnZlciArICcvJyArIHJlcXVlc3QudXJsO1xyXG4gICAgcmV0dXJuIHRoaXMucmVzb3VyY2VSZXF1ZXN0KHJlcXVlc3QpO1xyXG4gIH1cclxuXHJcbiAgY3JlYXRlQ2xhaW1BUElQYXRoKGhyZWY6IHN0cmluZyk6IHN0cmluZyB7XHJcbiAgICByZXR1cm4gdGhpcy5nZXRTZXJ2ZXIoU2VydmljZVJlcXVlc3QuUk1BU0VSVkVSLCB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlKSArICcvJyArIGhyZWY7XHJcbiAgfVxyXG5cclxuICBjcmVhdGVDbGFpbVBhdGgoaHJlZjogc3RyaW5nKTogc3RyaW5nIHtcclxuICAgIHJldHVybiB0aGlzLmdldFNlcnZlcihTZXJ2aWNlUmVxdWVzdC5DTEFJTVNFUlZFUiwgdGhpcy5jb25maWcuY29uZmlnc2VydmljZSkgKyAnLycgKyBocmVmO1xyXG4gIH1cclxuXHJcbiAgY3JlYXRlVXNlclBhdGgoaHJlZjogc3RyaW5nKTogc3RyaW5nIHtcclxuICAgIHJldHVybiB0aGlzLmdldFNlcnZlcihTZXJ2aWNlUmVxdWVzdC5VU0VSU0VSVkVSLCB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlKSArICcvJyArIGhyZWY7XHJcbiAgfVxyXG5cclxuXHJcbiAgY3JlYXRlQ29kZVBhdGgoaHJlZjogc3RyaW5nKTogc3RyaW5nIHtcclxuICAgIHJldHVybiB0aGlzLmdldFNlcnZlcihTZXJ2aWNlUmVxdWVzdC5DT0RFU0VSVkVSLCB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlKSArICcvJyArIGhyZWY7XHJcbiAgfVxyXG5cclxuICBjcmVhdGVVdGlsdHlQYXRoKGhyZWY6IHN0cmluZyk6IHN0cmluZyB7XHJcbiAgICByZXR1cm4gdGhpcy5nZXRTZXJ2ZXIoU2VydmljZVJlcXVlc3QuVVRJVElMVFlTRVJWRVIsIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UpICsgJy8nICsgaHJlZjtcclxuICB9XHJcblxyXG4gIGNyZWF0ZVJlc291cmNlUGF0aChocmVmOiBzdHJpbmcpOiBzdHJpbmcge1xyXG4gICAgcmV0dXJuIHRoaXMuZ2V0U2VydmVyKFNlcnZpY2VSZXF1ZXN0LlJFU09VUkNFU0VSVkVSLCB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlKSArICcvJyArIGhyZWY7XHJcbiAgfVxyXG5cclxuICBjcmVhdGVFbml0aXlQYXRoKGhyZWY6IHN0cmluZyk6IHN0cmluZyB7XHJcbiAgICByZXR1cm4gdGhpcy5nZXRTZXJ2ZXIoU2VydmljZVJlcXVlc3QuRU5USVRZU0VSVkVSLCB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlKSArICcvJyArIGhyZWY7XHJcbiAgfVxyXG5cclxuXHJcbiAgcHJpdmF0ZSByZXNvdXJjZVJlcXVlc3QocmVxdWVzdDogSVJlcXVlc3QpOiBPYnNlcnZhYmxlPGFueT4ge1xyXG5cclxuICAgIHN3aXRjaCAocmVxdWVzdC5tZXRob2R0eXBlKSB7XHJcbiAgICAgIGNhc2UgRU1ldGhvZC5HRVQ6XHJcbiAgICAgICAgcmV0dXJuIHRoaXMuc2VydmljZVJlcXVlc3QuZ2V0KHJlcXVlc3QudXJsLCByZXF1ZXN0LnBhcmFtcyk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgRU1ldGhvZC5QQVRDSDpcclxuICAgICAgICByZXR1cm4gdGhpcy5zZXJ2aWNlUmVxdWVzdC5wYXRjaChyZXF1ZXN0LnVybCwgcmVxdWVzdC5ib2R5KTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBFTWV0aG9kLlBVVDpcclxuICAgICAgICByZXR1cm4gdGhpcy5zZXJ2aWNlUmVxdWVzdC5wdXQocmVxdWVzdC51cmwsIHJlcXVlc3QuYm9keSk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgRU1ldGhvZC5QT1NUOlxyXG4gICAgICAgIHJldHVybiB0aGlzLnNlcnZpY2VSZXF1ZXN0LnBvc3QocmVxdWVzdC51cmwsIHJlcXVlc3QuYm9keSwgcmVxdWVzdC5wYXJhbXMpO1xyXG4gICAgICBjYXNlIEVNZXRob2QuREVMRVRFOlxyXG4gICAgICAgIHJldHVybiB0aGlzLnNlcnZpY2VSZXF1ZXN0LmRlbGV0ZShyZXF1ZXN0LnVybCk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGdldFNlcnZlcihzZXJ2aWNlUmVxdWVzdDogU2VydmljZVJlcXVlc3QsIGNvbmZpZzogSUNvbmZpZykge1xyXG4gICAgbGV0IHNlcnZlciA9ICcnO1xyXG4gICAgc2VydmVyID0gY29uZmlnLlNFUlZFUltzZXJ2aWNlUmVxdWVzdF07XHJcbiAgICBpZiAoc2VydmVyID09PSB1bmRlZmluZWQgfHwgc2VydmVyID09PSBudWxsKSB7XHJcbiAgICAgIHNlcnZlciA9IGNvbmZpZy5TRVJWRVJbU2VydmljZVJlcXVlc3QuQ0xBSU1TUk9PVFVSSV07XHJcbiAgICB9XHJcbiAgICByZXR1cm4gc2VydmVyO1xyXG4gIH1cclxufVxyXG4iXX0=