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
export class OrghlookupService {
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
    multiLingualResource(request) {
        return this.serviceRequest.get(request.url, request.params);
    }
}
OrghlookupService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
/** @nocollapse */
OrghlookupService.ctorParameters = () => [
    { type: ConfigurationsetupService },
    { type: HttpcallService }
];
/** @nocollapse */ OrghlookupService.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function OrghlookupService_Factory() { return new OrghlookupService(i0.ɵɵinject(i1.ConfigurationsetupService), i0.ɵɵinject(i2.HttpcallService)); }, token: OrghlookupService, providedIn: "root" });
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoib3JnaGxvb2t1cC5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vYXNzdXJlY2xhaW1zLWNvbW1vbi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2xvb2t1cC9vcmdobG9va3VwL29yZ2hsb29rdXAuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUVBLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSx3REFBd0QsQ0FBQztBQUN6RixPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSx3REFBd0QsQ0FBQztBQUNuRyxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDOzs7O0FBTTNDLE1BQU0sT0FBTyxpQkFBaUI7Ozs7O0lBRTVCLFlBQW9CLE1BQWlDLEVBQzNDLGNBQStCO1FBRHJCLFdBQU0sR0FBTixNQUFNLENBQTJCO1FBQzNDLG1CQUFjLEdBQWQsY0FBYyxDQUFpQjtJQUFJLENBQUM7Ozs7O0lBRTlDLG9CQUFvQixDQUFDLE9BQWlCO1FBQ3BDLE9BQU8sSUFBSSxDQUFDLGNBQWMsQ0FBQyxHQUFHLENBQUMsT0FBTyxDQUFDLEdBQUcsRUFBRSxPQUFPLENBQUMsTUFBTSxDQUFDLENBQUM7SUFDOUQsQ0FBQzs7O1lBVkYsVUFBVSxTQUFDO2dCQUNWLFVBQVUsRUFBRSxNQUFNO2FBQ25COzs7O1lBTlEseUJBQXlCO1lBRHpCLGVBQWU7Ozs7Ozs7O0lBVVYsbUNBQXlDOzs7OztJQUNuRCwyQ0FBdUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBTZXJ2aWNlUmVxdWVzdCB9IGZyb20gJy4vLi4vLi4vLi4vc2VydmljZS1yZXNvdXJjZS5jb25zdGFudCc7XG5pbXBvcnQgeyBJUmVxdWVzdCB9IGZyb20gJy4vLi4vLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XG5pbXBvcnQgeyBIdHRwY2FsbFNlcnZpY2UgfSBmcm9tICcuLy4uLy4uLy4uL3NlcnZpY2VzL2h0dHBjb25maWd1cmF0aW9uL2h0dHBjYWxsLnNlcnZpY2UnO1xuaW1wb3J0IHsgQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSB9IGZyb20gJy4vLi4vLi4vLi4vc2VydmljZXMvc3RhcnR1cC9jb25maWd1cmF0aW9uc2V0dXAuc2VydmljZSc7XG5pbXBvcnQgeyBJbmplY3RhYmxlIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XG5pbXBvcnQgeyBvYnNlcnZhYmxlLCBPYnNlcnZhYmxlIH0gZnJvbSAncnhqcyc7XG5cbkBJbmplY3RhYmxlKHtcbiAgcHJvdmlkZWRJbjogJ3Jvb3QnXG59KVxuZXhwb3J0IGNsYXNzIE9yZ2hsb29rdXBTZXJ2aWNlIHtcblxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGNvbmZpZzogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSxcbiAgICBwcml2YXRlIHNlcnZpY2VSZXF1ZXN0OiBIdHRwY2FsbFNlcnZpY2UpIHsgfVxuXG4gIG11bHRpTGluZ3VhbFJlc291cmNlKHJlcXVlc3Q6IElSZXF1ZXN0KTogT2JzZXJ2YWJsZTxhbnk+IHtcbiAgICByZXR1cm4gdGhpcy5zZXJ2aWNlUmVxdWVzdC5nZXQocmVxdWVzdC51cmwsIHJlcXVlc3QucGFyYW1zKTtcbiAgfVxuXG59XG5cbiJdfQ==