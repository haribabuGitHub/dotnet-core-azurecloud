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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL3NlcnZpY2VzL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0sbUNBQW1DLENBQUM7QUFDbkUsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLGVBQWUsQ0FBQzs7QUFNM0MsTUFBTSxPQUFPLHlCQUF5QjtJQUVwQztRQUVBLFdBQU07Ozs7UUFBRyxDQUFDLE1BQWdCLEVBQVcsRUFBRTtZQUNyQyxJQUFJLENBQUMsYUFBYSxHQUFHLE1BQU0sQ0FBQztZQUM1QixPQUFPLElBQUksQ0FBQyxhQUFhLENBQUM7UUFDNUIsQ0FBQyxFQUFBO0lBTGUsQ0FBQzs7Ozs7O0lBT2pCLFNBQVMsQ0FBQyxjQUE4QixFQUFFLE1BQWU7O1lBQ25ELE1BQU0sR0FBRyxFQUFFO1FBQ2YsTUFBTSxHQUFHLE1BQU0sQ0FBQyxNQUFNLENBQUMsY0FBYyxDQUFDLENBQUM7UUFDdkMsSUFBSSxNQUFNLEtBQUssU0FBUyxJQUFJLE1BQU0sS0FBSyxJQUFJLEVBQUU7WUFDM0MsTUFBTSxHQUFHLE1BQU0sQ0FBQyxNQUFNLENBQUMsY0FBYyxDQUFDLGFBQWEsQ0FBQyxDQUFDO1NBQ3REO1FBQ0QsT0FBTyxNQUFNLENBQUM7SUFDaEIsQ0FBQzs7O1lBbkJGLFVBQVUsU0FBQztnQkFDVixVQUFVLEVBQUUsTUFBTTthQUNuQjs7Ozs7OztJQUVDLGtEQUF1Qjs7SUFHdkIsMkNBR0MiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBTZXJ2aWNlUmVxdWVzdCB9IGZyb20gJy4vLi4vLi4vc2VydmljZS1yZXNvdXJjZS5jb25zdGFudCc7XHJcbmltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgSUNvbmZpZyB9IGZyb20gJy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5cclxuQEluamVjdGFibGUoe1xyXG4gIHByb3ZpZGVkSW46ICdyb290J1xyXG59KVxyXG5leHBvcnQgY2xhc3MgQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSB7XHJcbiAgY29uZmlnc2VydmljZTogSUNvbmZpZztcclxuICBjb25zdHJ1Y3RvcigpIHsgfVxyXG5cclxuICBjb25maWcgPSAoY29uZmlnPzogSUNvbmZpZyk6IElDb25maWcgPT4ge1xyXG4gICAgdGhpcy5jb25maWdzZXJ2aWNlID0gY29uZmlnO1xyXG4gICAgcmV0dXJuIHRoaXMuY29uZmlnc2VydmljZTtcclxuICB9XHJcblxyXG4gIGdldFNlcnZlcihzZXJ2aWNlUmVxdWVzdDogU2VydmljZVJlcXVlc3QsIGNvbmZpZzogSUNvbmZpZykge1xyXG4gICAgbGV0IHNlcnZlciA9ICcnO1xyXG4gICAgc2VydmVyID0gY29uZmlnLlNFUlZFUltzZXJ2aWNlUmVxdWVzdF07XHJcbiAgICBpZiAoc2VydmVyID09PSB1bmRlZmluZWQgfHwgc2VydmVyID09PSBudWxsKSB7XHJcbiAgICAgIHNlcnZlciA9IGNvbmZpZy5TRVJWRVJbU2VydmljZVJlcXVlc3QuQ0xBSU1TUk9PVFVSSV07XHJcbiAgICB9XHJcbiAgICByZXR1cm4gc2VydmVyO1xyXG4gIH1cclxufVxyXG4iXX0=