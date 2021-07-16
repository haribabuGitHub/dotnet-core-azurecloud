/**
 * @fileoverview added by tsickle
 * Generated from: lib/services/lookup/lookup.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Injectable } from '@angular/core';
import { HttpcallService } from '../httpconfiguration/httpcall.service';
import { ConfigurationsetupService } from '../startup/configurationsetup.service';
import { EMethod as MethodType } from '../../models/startup/configuration.model';
import * as i0 from "@angular/core";
import * as i1 from "../httpconfiguration/httpcall.service";
import * as i2 from "../startup/configurationsetup.service";
var LookupService = /** @class */ (function () {
    function LookupService(callService, configuration) {
        this.callService = callService;
        this.configuration = configuration;
    }
    /**
     * @param {?} request
     * @return {?}
     */
    LookupService.prototype.getData = /**
     * @param {?} request
     * @return {?}
     */
    function (request) {
        /** @type {?} */
        var url = request.url;
        switch (request.methodtype) {
            case MethodType.POST:
                return this.callService.post(url, request.body, request.params);
                break;
            default:
                return this.callService.get(url, request.params);
                break;
        }
    };
    /**
     * @param {?} request
     * @return {?}
     */
    LookupService.prototype.updateFavoriteUser = /**
     * @param {?} request
     * @return {?}
     */
    function (request) {
        /** @type {?} */
        var url = request.url;
        switch (request.methodtype) {
            case MethodType.POST:
                return this.callService.post(url, request.body, request.params);
                break;
            case MethodType.PATCH:
                return this.callService.patch(url, request.body);
                break;
            default:
                return this.callService.patch(url, request.body);
                break;
        }
    };
    /**
     * @param {?} gridRequest
     * @return {?}
     */
    LookupService.prototype.getResource = /**
     * @param {?} gridRequest
     * @return {?}
     */
    function (gridRequest) {
        /** @type {?} */
        var url = gridRequest.url;
        switch (gridRequest.methodtype) {
            case MethodType.GET:
                return this.callService.get(url, gridRequest.params);
                break;
            case MethodType.POST:
                return this.callService.post(url, gridRequest.body, gridRequest.params);
            default:
                return this.callService.get(url, gridRequest.params);
                break;
        }
    };
    LookupService.decorators = [
        { type: Injectable, args: [{
                    providedIn: 'root'
                },] }
    ];
    /** @nocollapse */
    LookupService.ctorParameters = function () { return [
        { type: HttpcallService },
        { type: ConfigurationsetupService }
    ]; };
    /** @nocollapse */ LookupService.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function LookupService_Factory() { return new LookupService(i0.ɵɵinject(i1.HttpcallService), i0.ɵɵinject(i2.ConfigurationsetupService)); }, token: LookupService, providedIn: "root" });
    return LookupService;
}());
export { LookupService };
if (false) {
    /**
     * @type {?}
     * @private
     */
    LookupService.prototype.callService;
    /**
     * @type {?}
     * @private
     */
    LookupService.prototype.configuration;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibG9va3VwLnNlcnZpY2UuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9zZXJ2aWNlcy9sb29rdXAvbG9va3VwLnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBRTNDLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSx1Q0FBdUMsQ0FBQztBQUN4RSxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSx1Q0FBdUMsQ0FBQztBQUNsRixPQUFPLEVBQVksT0FBTyxJQUFJLFVBQVUsRUFBRSxNQUFNLDBDQUEwQyxDQUFDOzs7O0FBRTNGO0lBS0UsdUJBQW9CLFdBQTRCLEVBQVUsYUFBd0M7UUFBOUUsZ0JBQVcsR0FBWCxXQUFXLENBQWlCO1FBQVUsa0JBQWEsR0FBYixhQUFhLENBQTJCO0lBQUksQ0FBQzs7Ozs7SUFFdkcsK0JBQU87Ozs7SUFBUCxVQUFRLE9BQWlCOztZQUNqQixHQUFHLEdBQUcsT0FBTyxDQUFDLEdBQUc7UUFDdkIsUUFBUSxPQUFPLENBQUMsVUFBVSxFQUFFO1lBQzFCLEtBQUssVUFBVSxDQUFDLElBQUk7Z0JBQ2xCLE9BQU8sSUFBSSxDQUFDLFdBQVcsQ0FBQyxJQUFJLENBQUMsR0FBRyxFQUFFLE9BQU8sQ0FBQyxJQUFJLEVBQUUsT0FBTyxDQUFDLE1BQU0sQ0FBQyxDQUFDO2dCQUNoRSxNQUFNO1lBQ1I7Z0JBQ0UsT0FBTyxJQUFJLENBQUMsV0FBVyxDQUFDLEdBQUcsQ0FBQyxHQUFHLEVBQUUsT0FBTyxDQUFDLE1BQU0sQ0FBQyxDQUFDO2dCQUNqRCxNQUFNO1NBQ1Q7SUFDSCxDQUFDOzs7OztJQUVELDBDQUFrQjs7OztJQUFsQixVQUFtQixPQUFpQjs7WUFDNUIsR0FBRyxHQUFHLE9BQU8sQ0FBQyxHQUFHO1FBQ3ZCLFFBQVEsT0FBTyxDQUFDLFVBQVUsRUFBRTtZQUMxQixLQUFLLFVBQVUsQ0FBQyxJQUFJO2dCQUNsQixPQUFPLElBQUksQ0FBQyxXQUFXLENBQUMsSUFBSSxDQUFDLEdBQUcsRUFBRSxPQUFPLENBQUMsSUFBSSxFQUFFLE9BQU8sQ0FBQyxNQUFNLENBQUMsQ0FBQztnQkFDaEUsTUFBTTtZQUNSLEtBQUssVUFBVSxDQUFDLEtBQUs7Z0JBQ25CLE9BQU8sSUFBSSxDQUFDLFdBQVcsQ0FBQyxLQUFLLENBQUMsR0FBRyxFQUFFLE9BQU8sQ0FBQyxJQUFJLENBQUMsQ0FBQztnQkFDakQsTUFBTTtZQUNSO2dCQUNFLE9BQU8sSUFBSSxDQUFDLFdBQVcsQ0FBQyxLQUFLLENBQUMsR0FBRyxFQUFFLE9BQU8sQ0FBQyxJQUFJLENBQUMsQ0FBQztnQkFDakQsTUFBTTtTQUNUO0lBQ0gsQ0FBQzs7Ozs7SUFFRCxtQ0FBVzs7OztJQUFYLFVBQVksV0FBcUI7O1lBQ3pCLEdBQUcsR0FBRyxXQUFXLENBQUMsR0FBRztRQUMzQixRQUFRLFdBQVcsQ0FBQyxVQUFVLEVBQUU7WUFDOUIsS0FBSyxVQUFVLENBQUMsR0FBRztnQkFDakIsT0FBTyxJQUFJLENBQUMsV0FBVyxDQUFDLEdBQUcsQ0FBQyxHQUFHLEVBQUUsV0FBVyxDQUFDLE1BQU0sQ0FBQyxDQUFDO2dCQUNyRCxNQUFNO1lBQ1IsS0FBSyxVQUFVLENBQUMsSUFBSTtnQkFDbEIsT0FBTyxJQUFJLENBQUMsV0FBVyxDQUFDLElBQUksQ0FBQyxHQUFHLEVBQUUsV0FBVyxDQUFDLElBQUksRUFBRSxXQUFXLENBQUMsTUFBTSxDQUFDLENBQUM7WUFDMUU7Z0JBQ0UsT0FBTyxJQUFJLENBQUMsV0FBVyxDQUFDLEdBQUcsQ0FBQyxHQUFHLEVBQUUsV0FBVyxDQUFDLE1BQU0sQ0FBQyxDQUFDO2dCQUNyRCxNQUFNO1NBQ1Q7SUFDSCxDQUFDOztnQkE5Q0YsVUFBVSxTQUFDO29CQUNWLFVBQVUsRUFBRSxNQUFNO2lCQUNuQjs7OztnQkFOUSxlQUFlO2dCQUNmLHlCQUF5Qjs7O3dCQUhsQztDQXFEQyxBQS9DRCxJQStDQztTQTVDWSxhQUFhOzs7Ozs7SUFFWixvQ0FBb0M7Ozs7O0lBQUUsc0NBQWdEIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgSW5qZWN0YWJsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBPYnNlcnZhYmxlIH0gZnJvbSAncnhqcyc7XHJcbmltcG9ydCB7IEh0dHBjYWxsU2VydmljZSB9IGZyb20gJy4uL2h0dHBjb25maWd1cmF0aW9uL2h0dHBjYWxsLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi4vc3RhcnR1cC9jb25maWd1cmF0aW9uc2V0dXAuc2VydmljZSc7XHJcbmltcG9ydCB7IElSZXF1ZXN0LCBFTWV0aG9kIGFzIE1ldGhvZFR5cGUgfSBmcm9tICcuLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuXHJcbkBJbmplY3RhYmxlKHtcclxuICBwcm92aWRlZEluOiAncm9vdCdcclxufSlcclxuZXhwb3J0IGNsYXNzIExvb2t1cFNlcnZpY2Uge1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGNhbGxTZXJ2aWNlOiBIdHRwY2FsbFNlcnZpY2UsIHByaXZhdGUgY29uZmlndXJhdGlvbjogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSkgeyB9XHJcblxyXG4gIGdldERhdGEocmVxdWVzdDogSVJlcXVlc3QpOiBPYnNlcnZhYmxlPGFueT4ge1xyXG4gICAgY29uc3QgdXJsID0gcmVxdWVzdC51cmw7XHJcbiAgICBzd2l0Y2ggKHJlcXVlc3QubWV0aG9kdHlwZSkge1xyXG4gICAgICBjYXNlIE1ldGhvZFR5cGUuUE9TVDpcclxuICAgICAgICByZXR1cm4gdGhpcy5jYWxsU2VydmljZS5wb3N0KHVybCwgcmVxdWVzdC5ib2R5LCByZXF1ZXN0LnBhcmFtcyk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgcmV0dXJuIHRoaXMuY2FsbFNlcnZpY2UuZ2V0KHVybCwgcmVxdWVzdC5wYXJhbXMpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgdXBkYXRlRmF2b3JpdGVVc2VyKHJlcXVlc3Q6IElSZXF1ZXN0KTogT2JzZXJ2YWJsZTxhbnk+IHtcclxuICAgIGNvbnN0IHVybCA9IHJlcXVlc3QudXJsO1xyXG4gICAgc3dpdGNoIChyZXF1ZXN0Lm1ldGhvZHR5cGUpIHtcclxuICAgICAgY2FzZSBNZXRob2RUeXBlLlBPU1Q6XHJcbiAgICAgICAgcmV0dXJuIHRoaXMuY2FsbFNlcnZpY2UucG9zdCh1cmwsIHJlcXVlc3QuYm9keSwgcmVxdWVzdC5wYXJhbXMpO1xyXG4gICAgICAgIGJyZWFrOyAgICAgICAgXHJcbiAgICAgIGNhc2UgTWV0aG9kVHlwZS5QQVRDSDpcclxuICAgICAgICByZXR1cm4gdGhpcy5jYWxsU2VydmljZS5wYXRjaCh1cmwsIHJlcXVlc3QuYm9keSk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgcmV0dXJuIHRoaXMuY2FsbFNlcnZpY2UucGF0Y2godXJsLCByZXF1ZXN0LmJvZHkpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZ2V0UmVzb3VyY2UoZ3JpZFJlcXVlc3Q6IElSZXF1ZXN0KTogT2JzZXJ2YWJsZTxhbnk+IHtcclxuICAgIGNvbnN0IHVybCA9IGdyaWRSZXF1ZXN0LnVybDtcclxuICAgIHN3aXRjaCAoZ3JpZFJlcXVlc3QubWV0aG9kdHlwZSkge1xyXG4gICAgICBjYXNlIE1ldGhvZFR5cGUuR0VUOlxyXG4gICAgICAgIHJldHVybiB0aGlzLmNhbGxTZXJ2aWNlLmdldCh1cmwsIGdyaWRSZXF1ZXN0LnBhcmFtcyk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgTWV0aG9kVHlwZS5QT1NUOlxyXG4gICAgICAgIHJldHVybiB0aGlzLmNhbGxTZXJ2aWNlLnBvc3QodXJsLCBncmlkUmVxdWVzdC5ib2R5LCBncmlkUmVxdWVzdC5wYXJhbXMpO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIHJldHVybiB0aGlzLmNhbGxTZXJ2aWNlLmdldCh1cmwsIGdyaWRSZXF1ZXN0LnBhcmFtcyk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgfVxyXG59XHJcbiJdfQ==