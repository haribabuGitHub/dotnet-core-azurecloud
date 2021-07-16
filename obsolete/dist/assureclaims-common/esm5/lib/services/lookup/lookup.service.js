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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibG9va3VwLnNlcnZpY2UuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL3NlcnZpY2VzL2xvb2t1cC9sb29rdXAuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFFM0MsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLHVDQUF1QyxDQUFDO0FBQ3hFLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLHVDQUF1QyxDQUFDO0FBQ2xGLE9BQU8sRUFBWSxPQUFPLElBQUksVUFBVSxFQUFFLE1BQU0sMENBQTBDLENBQUM7Ozs7QUFFM0Y7SUFLRSx1QkFBb0IsV0FBNEIsRUFBVSxhQUF3QztRQUE5RSxnQkFBVyxHQUFYLFdBQVcsQ0FBaUI7UUFBVSxrQkFBYSxHQUFiLGFBQWEsQ0FBMkI7SUFBSSxDQUFDOzs7OztJQUV2RywrQkFBTzs7OztJQUFQLFVBQVEsT0FBaUI7O1lBQ2pCLEdBQUcsR0FBRyxPQUFPLENBQUMsR0FBRztRQUN2QixRQUFRLE9BQU8sQ0FBQyxVQUFVLEVBQUU7WUFDMUIsS0FBSyxVQUFVLENBQUMsSUFBSTtnQkFDbEIsT0FBTyxJQUFJLENBQUMsV0FBVyxDQUFDLElBQUksQ0FBQyxHQUFHLEVBQUUsT0FBTyxDQUFDLElBQUksRUFBRSxPQUFPLENBQUMsTUFBTSxDQUFDLENBQUM7Z0JBQ2hFLE1BQU07WUFDUjtnQkFDRSxPQUFPLElBQUksQ0FBQyxXQUFXLENBQUMsR0FBRyxDQUFDLEdBQUcsRUFBRSxPQUFPLENBQUMsTUFBTSxDQUFDLENBQUM7Z0JBQ2pELE1BQU07U0FDVDtJQUNILENBQUM7Ozs7O0lBRUQsMENBQWtCOzs7O0lBQWxCLFVBQW1CLE9BQWlCOztZQUM1QixHQUFHLEdBQUcsT0FBTyxDQUFDLEdBQUc7UUFDdkIsUUFBUSxPQUFPLENBQUMsVUFBVSxFQUFFO1lBQzFCLEtBQUssVUFBVSxDQUFDLElBQUk7Z0JBQ2xCLE9BQU8sSUFBSSxDQUFDLFdBQVcsQ0FBQyxJQUFJLENBQUMsR0FBRyxFQUFFLE9BQU8sQ0FBQyxJQUFJLEVBQUUsT0FBTyxDQUFDLE1BQU0sQ0FBQyxDQUFDO2dCQUNoRSxNQUFNO1lBQ1IsS0FBSyxVQUFVLENBQUMsS0FBSztnQkFDbkIsT0FBTyxJQUFJLENBQUMsV0FBVyxDQUFDLEtBQUssQ0FBQyxHQUFHLEVBQUUsT0FBTyxDQUFDLElBQUksQ0FBQyxDQUFDO2dCQUNqRCxNQUFNO1lBQ1I7Z0JBQ0UsT0FBTyxJQUFJLENBQUMsV0FBVyxDQUFDLEtBQUssQ0FBQyxHQUFHLEVBQUUsT0FBTyxDQUFDLElBQUksQ0FBQyxDQUFDO2dCQUNqRCxNQUFNO1NBQ1Q7SUFDSCxDQUFDOzs7OztJQUVELG1DQUFXOzs7O0lBQVgsVUFBWSxXQUFxQjs7WUFDekIsR0FBRyxHQUFHLFdBQVcsQ0FBQyxHQUFHO1FBQzNCLFFBQVEsV0FBVyxDQUFDLFVBQVUsRUFBRTtZQUM5QixLQUFLLFVBQVUsQ0FBQyxHQUFHO2dCQUNqQixPQUFPLElBQUksQ0FBQyxXQUFXLENBQUMsR0FBRyxDQUFDLEdBQUcsRUFBRSxXQUFXLENBQUMsTUFBTSxDQUFDLENBQUM7Z0JBQ3JELE1BQU07WUFDUixLQUFLLFVBQVUsQ0FBQyxJQUFJO2dCQUNsQixPQUFPLElBQUksQ0FBQyxXQUFXLENBQUMsSUFBSSxDQUFDLEdBQUcsRUFBRSxXQUFXLENBQUMsSUFBSSxFQUFFLFdBQVcsQ0FBQyxNQUFNLENBQUMsQ0FBQztZQUMxRTtnQkFDRSxPQUFPLElBQUksQ0FBQyxXQUFXLENBQUMsR0FBRyxDQUFDLEdBQUcsRUFBRSxXQUFXLENBQUMsTUFBTSxDQUFDLENBQUM7Z0JBQ3JELE1BQU07U0FDVDtJQUNILENBQUM7O2dCQTlDRixVQUFVLFNBQUM7b0JBQ1YsVUFBVSxFQUFFLE1BQU07aUJBQ25COzs7O2dCQU5RLGVBQWU7Z0JBQ2YseUJBQXlCOzs7d0JBSGxDO0NBcURDLEFBL0NELElBK0NDO1NBNUNZLGFBQWE7Ozs7OztJQUVaLG9DQUFvQzs7Ozs7SUFBRSxzQ0FBZ0QiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBJbmplY3RhYmxlIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IE9ic2VydmFibGUgfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgSHR0cGNhbGxTZXJ2aWNlIH0gZnJvbSAnLi4vaHR0cGNvbmZpZ3VyYXRpb24vaHR0cGNhbGwuc2VydmljZSc7XHJcbmltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLi9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgSVJlcXVlc3QsIEVNZXRob2QgYXMgTWV0aG9kVHlwZSB9IGZyb20gJy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5cclxuQEluamVjdGFibGUoe1xyXG4gIHByb3ZpZGVkSW46ICdyb290J1xyXG59KVxyXG5leHBvcnQgY2xhc3MgTG9va3VwU2VydmljZSB7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgY2FsbFNlcnZpY2U6IEh0dHBjYWxsU2VydmljZSwgcHJpdmF0ZSBjb25maWd1cmF0aW9uOiBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlKSB7IH1cclxuXHJcbiAgZ2V0RGF0YShyZXF1ZXN0OiBJUmVxdWVzdCk6IE9ic2VydmFibGU8YW55PiB7XHJcbiAgICBjb25zdCB1cmwgPSByZXF1ZXN0LnVybDtcclxuICAgIHN3aXRjaCAocmVxdWVzdC5tZXRob2R0eXBlKSB7XHJcbiAgICAgIGNhc2UgTWV0aG9kVHlwZS5QT1NUOlxyXG4gICAgICAgIHJldHVybiB0aGlzLmNhbGxTZXJ2aWNlLnBvc3QodXJsLCByZXF1ZXN0LmJvZHksIHJlcXVlc3QucGFyYW1zKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICByZXR1cm4gdGhpcy5jYWxsU2VydmljZS5nZXQodXJsLCByZXF1ZXN0LnBhcmFtcyk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICB1cGRhdGVGYXZvcml0ZVVzZXIocmVxdWVzdDogSVJlcXVlc3QpOiBPYnNlcnZhYmxlPGFueT4ge1xyXG4gICAgY29uc3QgdXJsID0gcmVxdWVzdC51cmw7XHJcbiAgICBzd2l0Y2ggKHJlcXVlc3QubWV0aG9kdHlwZSkge1xyXG4gICAgICBjYXNlIE1ldGhvZFR5cGUuUE9TVDpcclxuICAgICAgICByZXR1cm4gdGhpcy5jYWxsU2VydmljZS5wb3N0KHVybCwgcmVxdWVzdC5ib2R5LCByZXF1ZXN0LnBhcmFtcyk7XHJcbiAgICAgICAgYnJlYWs7ICAgICAgICBcclxuICAgICAgY2FzZSBNZXRob2RUeXBlLlBBVENIOlxyXG4gICAgICAgIHJldHVybiB0aGlzLmNhbGxTZXJ2aWNlLnBhdGNoKHVybCwgcmVxdWVzdC5ib2R5KTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICByZXR1cm4gdGhpcy5jYWxsU2VydmljZS5wYXRjaCh1cmwsIHJlcXVlc3QuYm9keSk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBnZXRSZXNvdXJjZShncmlkUmVxdWVzdDogSVJlcXVlc3QpOiBPYnNlcnZhYmxlPGFueT4ge1xyXG4gICAgY29uc3QgdXJsID0gZ3JpZFJlcXVlc3QudXJsO1xyXG4gICAgc3dpdGNoIChncmlkUmVxdWVzdC5tZXRob2R0eXBlKSB7XHJcbiAgICAgIGNhc2UgTWV0aG9kVHlwZS5HRVQ6XHJcbiAgICAgICAgcmV0dXJuIHRoaXMuY2FsbFNlcnZpY2UuZ2V0KHVybCwgZ3JpZFJlcXVlc3QucGFyYW1zKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBNZXRob2RUeXBlLlBPU1Q6XHJcbiAgICAgICAgcmV0dXJuIHRoaXMuY2FsbFNlcnZpY2UucG9zdCh1cmwsIGdyaWRSZXF1ZXN0LmJvZHksIGdyaWRSZXF1ZXN0LnBhcmFtcyk7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgcmV0dXJuIHRoaXMuY2FsbFNlcnZpY2UuZ2V0KHVybCwgZ3JpZFJlcXVlc3QucGFyYW1zKTtcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICB9XHJcbn1cclxuIl19