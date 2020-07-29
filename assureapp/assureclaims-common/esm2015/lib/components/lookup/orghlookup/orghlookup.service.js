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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoib3JnaGxvb2t1cC5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vYXNzdXJlY2xhaW1zLWNvbW1vbi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2xvb2t1cC9vcmdobG9va3VwL29yZ2hsb29rdXAuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUVBLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSx3REFBd0QsQ0FBQztBQUN6RixPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSx3REFBd0QsQ0FBQztBQUNuRyxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDOzs7O0FBTTNDLE1BQU0sT0FBTyxpQkFBaUI7Ozs7O0lBRTVCLFlBQW9CLE1BQWlDLEVBQzNDLGNBQStCO1FBRHJCLFdBQU0sR0FBTixNQUFNLENBQTJCO1FBQzNDLG1CQUFjLEdBQWQsY0FBYyxDQUFpQjtJQUFJLENBQUM7Ozs7O0lBRTlDLG9CQUFvQixDQUFDLE9BQWlCO1FBQ3BDLE9BQU8sSUFBSSxDQUFDLGNBQWMsQ0FBQyxHQUFHLENBQUMsT0FBTyxDQUFDLEdBQUcsRUFBRSxPQUFPLENBQUMsTUFBTSxDQUFDLENBQUM7SUFDOUQsQ0FBQzs7O1lBVkYsVUFBVSxTQUFDO2dCQUNWLFVBQVUsRUFBRSxNQUFNO2FBQ25COzs7O1lBTlEseUJBQXlCO1lBRHpCLGVBQWU7Ozs7Ozs7O0lBVVYsbUNBQXlDOzs7OztJQUNuRCwyQ0FBdUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBTZXJ2aWNlUmVxdWVzdCB9IGZyb20gJy4vLi4vLi4vLi4vc2VydmljZS1yZXNvdXJjZS5jb25zdGFudCc7XHJcbmltcG9ydCB7IElSZXF1ZXN0IH0gZnJvbSAnLi8uLi8uLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuaW1wb3J0IHsgSHR0cGNhbGxTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi8uLi9zZXJ2aWNlcy9odHRwY29uZmlndXJhdGlvbi9odHRwY2FsbC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSB9IGZyb20gJy4vLi4vLi4vLi4vc2VydmljZXMvc3RhcnR1cC9jb25maWd1cmF0aW9uc2V0dXAuc2VydmljZSc7XHJcbmltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgb2JzZXJ2YWJsZSwgT2JzZXJ2YWJsZSB9IGZyb20gJ3J4anMnO1xyXG5cclxuQEluamVjdGFibGUoe1xyXG4gIHByb3ZpZGVkSW46ICdyb290J1xyXG59KVxyXG5leHBvcnQgY2xhc3MgT3JnaGxvb2t1cFNlcnZpY2Uge1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGNvbmZpZzogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSxcclxuICAgIHByaXZhdGUgc2VydmljZVJlcXVlc3Q6IEh0dHBjYWxsU2VydmljZSkgeyB9XHJcblxyXG4gIG11bHRpTGluZ3VhbFJlc291cmNlKHJlcXVlc3Q6IElSZXF1ZXN0KTogT2JzZXJ2YWJsZTxhbnk+IHtcclxuICAgIHJldHVybiB0aGlzLnNlcnZpY2VSZXF1ZXN0LmdldChyZXF1ZXN0LnVybCwgcmVxdWVzdC5wYXJhbXMpO1xyXG4gIH1cclxuXHJcbn1cclxuXHJcbiJdfQ==