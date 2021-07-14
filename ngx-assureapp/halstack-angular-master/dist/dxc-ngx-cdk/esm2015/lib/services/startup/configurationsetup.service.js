import { ServiceRequest } from './../../service-resource.constant';
import { Injectable } from '@angular/core';
import * as i0 from "@angular/core";
export class ConfigurationsetupService {
    constructor() {
        this.config = (config) => {
            this.configservice = config;
            return this.configservice;
        };
    }
    getServer(serviceRequest, config) {
        let server = '';
        server = config.SERVER[serviceRequest];
        if (server === undefined || server === null) {
            server = config.SERVER[ServiceRequest.CLAIMSROOTURI];
        }
        return server;
    }
}
ConfigurationsetupService.ɵprov = i0.ɵɵdefineInjectable({ factory: function ConfigurationsetupService_Factory() { return new ConfigurationsetupService(); }, token: ConfigurationsetupService, providedIn: "root" });
ConfigurationsetupService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
ConfigurationsetupService.ctorParameters = () => [];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UuanMiLCJzb3VyY2VSb290IjoiQzovUHJvamVjdC9Bc3N1cmVDbGFpbXNEZXYvQXNzdXJlQ2xhaW1zRGV2L25neC1hc3N1cmVhcHAvaGFsc3RhY2stYW5ndWxhci1tYXN0ZXIvcHJvamVjdHMvZHhjLW5neC1jZGsvc3JjLyIsInNvdXJjZXMiOlsibGliL3NlcnZpY2VzL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUFFLGNBQWMsRUFBRSxNQUFNLG1DQUFtQyxDQUFDO0FBQ25FLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7O0FBTTNDLE1BQU0sT0FBTyx5QkFBeUI7SUFFcEM7UUFFQSxXQUFNLEdBQUcsQ0FBQyxNQUFnQixFQUFXLEVBQUU7WUFDckMsSUFBSSxDQUFDLGFBQWEsR0FBRyxNQUFNLENBQUM7WUFDNUIsT0FBTyxJQUFJLENBQUMsYUFBYSxDQUFDO1FBQzVCLENBQUMsQ0FBQTtJQUxlLENBQUM7SUFPakIsU0FBUyxDQUFDLGNBQThCLEVBQUUsTUFBZTtRQUN2RCxJQUFJLE1BQU0sR0FBRyxFQUFFLENBQUM7UUFDaEIsTUFBTSxHQUFHLE1BQU0sQ0FBQyxNQUFNLENBQUMsY0FBYyxDQUFDLENBQUM7UUFDdkMsSUFBSSxNQUFNLEtBQUssU0FBUyxJQUFJLE1BQU0sS0FBSyxJQUFJLEVBQUU7WUFDM0MsTUFBTSxHQUFHLE1BQU0sQ0FBQyxNQUFNLENBQUMsY0FBYyxDQUFDLGFBQWEsQ0FBQyxDQUFDO1NBQ3REO1FBQ0QsT0FBTyxNQUFNLENBQUM7SUFDaEIsQ0FBQzs7OztZQW5CRixVQUFVLFNBQUM7Z0JBQ1YsVUFBVSxFQUFFLE1BQU07YUFDbkIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBTZXJ2aWNlUmVxdWVzdCB9IGZyb20gJy4vLi4vLi4vc2VydmljZS1yZXNvdXJjZS5jb25zdGFudCc7XHJcbmltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgSUNvbmZpZyB9IGZyb20gJy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5cclxuQEluamVjdGFibGUoe1xyXG4gIHByb3ZpZGVkSW46ICdyb290J1xyXG59KVxyXG5leHBvcnQgY2xhc3MgQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSB7XHJcbiAgY29uZmlnc2VydmljZTogSUNvbmZpZztcclxuICBjb25zdHJ1Y3RvcigpIHsgfVxyXG5cclxuICBjb25maWcgPSAoY29uZmlnPzogSUNvbmZpZyk6IElDb25maWcgPT4ge1xyXG4gICAgdGhpcy5jb25maWdzZXJ2aWNlID0gY29uZmlnO1xyXG4gICAgcmV0dXJuIHRoaXMuY29uZmlnc2VydmljZTtcclxuICB9XHJcblxyXG4gIGdldFNlcnZlcihzZXJ2aWNlUmVxdWVzdDogU2VydmljZVJlcXVlc3QsIGNvbmZpZzogSUNvbmZpZykge1xyXG4gICAgbGV0IHNlcnZlciA9ICcnO1xyXG4gICAgc2VydmVyID0gY29uZmlnLlNFUlZFUltzZXJ2aWNlUmVxdWVzdF07XHJcbiAgICBpZiAoc2VydmVyID09PSB1bmRlZmluZWQgfHwgc2VydmVyID09PSBudWxsKSB7XHJcbiAgICAgIHNlcnZlciA9IGNvbmZpZy5TRVJWRVJbU2VydmljZVJlcXVlc3QuQ0xBSU1TUk9PVFVSSV07XHJcbiAgICB9XHJcbiAgICByZXR1cm4gc2VydmVyO1xyXG4gIH1cclxufVxyXG4iXX0=