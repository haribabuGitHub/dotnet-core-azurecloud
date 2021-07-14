import { HttpcallService } from './../../services/httpconfiguration/httpcall.service';
import { ConfigurationsetupService } from './../../services/startup/configurationsetup.service';
import { Injectable } from '@angular/core';
import * as i0 from "@angular/core";
import * as i1 from "../../services/startup/configurationsetup.service";
import * as i2 from "../../services/httpconfiguration/httpcall.service";
export class DxcOrghlookupService {
    constructor(config, serviceRequest) {
        this.config = config;
        this.serviceRequest = serviceRequest;
    }
    multiLingualResource(request) {
        return this.serviceRequest.get(request.url, request.params);
    }
}
DxcOrghlookupService.ɵprov = i0.ɵɵdefineInjectable({ factory: function DxcOrghlookupService_Factory() { return new DxcOrghlookupService(i0.ɵɵinject(i1.ConfigurationsetupService), i0.ɵɵinject(i2.HttpcallService)); }, token: DxcOrghlookupService, providedIn: "root" });
DxcOrghlookupService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
DxcOrghlookupService.ctorParameters = () => [
    { type: ConfigurationsetupService },
    { type: HttpcallService }
];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLW9yZ2hsb29rdXAuc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiJDOi9Qcm9qZWN0L0Fzc3VyZUNsYWltc0Rldi9Bc3N1cmVDbGFpbXNEZXYvbmd4LWFzc3VyZWFwcC9oYWxzdGFjay1hbmd1bGFyLW1hc3Rlci9wcm9qZWN0cy9keGMtbmd4LWNkay9zcmMvIiwic291cmNlcyI6WyJsaWIvZHhjLWxvb2t1cC9vcmdobG9va3VwL2R4Yy1vcmdobG9va3VwLnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBRUEsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLHFEQUFxRCxDQUFDO0FBQ3RGLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLHFEQUFxRCxDQUFDO0FBQ2hHLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7Ozs7QUFNM0MsTUFBTSxPQUFPLG9CQUFvQjtJQUUvQixZQUFvQixNQUFpQyxFQUMzQyxjQUErQjtRQURyQixXQUFNLEdBQU4sTUFBTSxDQUEyQjtRQUMzQyxtQkFBYyxHQUFkLGNBQWMsQ0FBaUI7SUFBSSxDQUFDO0lBRTlDLG9CQUFvQixDQUFDLE9BQWlCO1FBQ3BDLE9BQU8sSUFBSSxDQUFDLGNBQWMsQ0FBQyxHQUFHLENBQUMsT0FBTyxDQUFDLEdBQUcsRUFBRSxPQUFPLENBQUMsTUFBTSxDQUFDLENBQUM7SUFDOUQsQ0FBQzs7OztZQVZGLFVBQVUsU0FBQztnQkFDVixVQUFVLEVBQUUsTUFBTTthQUNuQjs7O1lBTlEseUJBQXlCO1lBRHpCLGVBQWUiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBTZXJ2aWNlUmVxdWVzdCB9IGZyb20gJy4vLi4vLi4vc2VydmljZS1yZXNvdXJjZS5jb25zdGFudCc7XHJcbmltcG9ydCB7IElSZXF1ZXN0IH0gZnJvbSAnLi8uLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuaW1wb3J0IHsgSHR0cGNhbGxTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi9zZXJ2aWNlcy9odHRwY29uZmlndXJhdGlvbi9odHRwY2FsbC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSB9IGZyb20gJy4vLi4vLi4vc2VydmljZXMvc3RhcnR1cC9jb25maWd1cmF0aW9uc2V0dXAuc2VydmljZSc7XHJcbmltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgb2JzZXJ2YWJsZSwgT2JzZXJ2YWJsZSB9IGZyb20gJ3J4anMnO1xyXG5cclxuQEluamVjdGFibGUoe1xyXG4gIHByb3ZpZGVkSW46ICdyb290J1xyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjT3JnaGxvb2t1cFNlcnZpY2Uge1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGNvbmZpZzogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSxcclxuICAgIHByaXZhdGUgc2VydmljZVJlcXVlc3Q6IEh0dHBjYWxsU2VydmljZSkgeyB9XHJcblxyXG4gIG11bHRpTGluZ3VhbFJlc291cmNlKHJlcXVlc3Q6IElSZXF1ZXN0KTogT2JzZXJ2YWJsZTxhbnk+IHtcclxuICAgIHJldHVybiB0aGlzLnNlcnZpY2VSZXF1ZXN0LmdldChyZXF1ZXN0LnVybCwgcmVxdWVzdC5wYXJhbXMpO1xyXG4gIH1cclxuXHJcbn1cclxuXHJcbiJdfQ==