/**
 * @fileoverview added by tsickle
 * Generated from: lib/services/crud-table/crud-table.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { ConfigurationsetupService } from './../startup/configurationsetup.service';
import { HttpcallService } from './../httpconfiguration/httpcall.service';
import { Injectable } from '@angular/core';
import { EMethod as MethodType } from '../../models/startup/configuration.model';
export class CrudTableService {
    /**
     * @param {?} callService
     * @param {?} configuration
     */
    constructor(callService, configuration) {
        this.callService = callService;
        this.configuration = configuration;
    }
    /**
     * @param {?} request
     * @return {?}
     */
    getData(request) {
        /** @type {?} */
        const url = request.url;
        switch (request.methodtype) {
            case MethodType.POST:
                return this.callService.post(url, request.body, request.params);
                break;
            default:
                return this.callService.get(url, request.params);
                break;
        }
    }
    /**
     * @param {?} request
     * @param {?} data
     * @return {?}
     */
    saveData(request, data) {
        /** @type {?} */
        const url = request.url;
        switch (request.methodtype) {
            case MethodType.POST:
                return this.callService.post(url, data, request.params);
                break;
            case MethodType.PATCH:
                return this.callService.patch(url, data);
                break;
            case MethodType.DELETE:
                return this.callService.delete(url);
                break;
            case MethodType.PUT:
                return this.callService.put(url, data);
                break;
        }
    }
    /**
     * @param {?} request
     * @param {?} identifier
     * @param {?} row
     * @return {?}
     */
    deleteData(request, identifier, row) {
        /** @type {?} */
        const url = request.url.replace('{' + identifier + '}', row[identifier]);
        return this.callService.delete(url);
    }
}
CrudTableService.decorators = [
    { type: Injectable }
];
/** @nocollapse */
CrudTableService.ctorParameters = () => [
    { type: HttpcallService },
    { type: ConfigurationsetupService }
];
if (false) {
    /**
     * @type {?}
     * @private
     */
    CrudTableService.prototype.callService;
    /**
     * @type {?}
     * @private
     */
    CrudTableService.prototype.configuration;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY3J1ZC10YWJsZS5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vYXNzdXJlY2xhaW1zLWNvbW1vbi8iLCJzb3VyY2VzIjpbImxpYi9zZXJ2aWNlcy9jcnVkLXRhYmxlL2NydWQtdGFibGUuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUNBLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLHlDQUF5QyxDQUFDO0FBQ3BGLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSx5Q0FBeUMsQ0FBQztBQUMxRSxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQzNDLE9BQU8sRUFBWSxPQUFPLElBQUksVUFBVSxFQUFFLE1BQU0sMENBQTBDLENBQUM7QUFHM0YsTUFBTSxPQUFPLGdCQUFnQjs7Ozs7SUFFM0IsWUFBb0IsV0FBNEIsRUFDdEMsYUFBd0M7UUFEOUIsZ0JBQVcsR0FBWCxXQUFXLENBQWlCO1FBQ3RDLGtCQUFhLEdBQWIsYUFBYSxDQUEyQjtJQUFJLENBQUM7Ozs7O0lBRXZELE9BQU8sQ0FBQyxPQUFpQjs7Y0FDakIsR0FBRyxHQUFHLE9BQU8sQ0FBQyxHQUFHO1FBQ3ZCLFFBQVEsT0FBTyxDQUFDLFVBQVUsRUFBRTtZQUMxQixLQUFLLFVBQVUsQ0FBQyxJQUFJO2dCQUNsQixPQUFPLElBQUksQ0FBQyxXQUFXLENBQUMsSUFBSSxDQUFDLEdBQUcsRUFBRSxPQUFPLENBQUMsSUFBSSxFQUFFLE9BQU8sQ0FBQyxNQUFNLENBQUMsQ0FBQztnQkFDaEUsTUFBTTtZQUNSO2dCQUNFLE9BQU8sSUFBSSxDQUFDLFdBQVcsQ0FBQyxHQUFHLENBQUMsR0FBRyxFQUFFLE9BQU8sQ0FBQyxNQUFNLENBQUMsQ0FBQztnQkFDakQsTUFBTTtTQUNUO0lBQ0gsQ0FBQzs7Ozs7O0lBRUQsUUFBUSxDQUFDLE9BQWlCLEVBQUUsSUFBSTs7Y0FDeEIsR0FBRyxHQUFHLE9BQU8sQ0FBQyxHQUFHO1FBQ3ZCLFFBQVEsT0FBTyxDQUFDLFVBQVUsRUFBRTtZQUMxQixLQUFLLFVBQVUsQ0FBQyxJQUFJO2dCQUNsQixPQUFPLElBQUksQ0FBQyxXQUFXLENBQUMsSUFBSSxDQUFDLEdBQUcsRUFBRSxJQUFJLEVBQUUsT0FBTyxDQUFDLE1BQU0sQ0FBQyxDQUFDO2dCQUN4RCxNQUFNO1lBQ1IsS0FBSyxVQUFVLENBQUMsS0FBSztnQkFDbkIsT0FBTyxJQUFJLENBQUMsV0FBVyxDQUFDLEtBQUssQ0FBQyxHQUFHLEVBQUUsSUFBSSxDQUFDLENBQUM7Z0JBQ3pDLE1BQU07WUFDUixLQUFLLFVBQVUsQ0FBQyxNQUFNO2dCQUNwQixPQUFPLElBQUksQ0FBQyxXQUFXLENBQUMsTUFBTSxDQUFDLEdBQUcsQ0FBQyxDQUFDO2dCQUNwQyxNQUFNO1lBQ1IsS0FBSyxVQUFVLENBQUMsR0FBRztnQkFDakIsT0FBTyxJQUFJLENBQUMsV0FBVyxDQUFDLEdBQUcsQ0FBQyxHQUFHLEVBQUUsSUFBSSxDQUFDLENBQUM7Z0JBQ3ZDLE1BQU07U0FDVDtJQUNILENBQUM7Ozs7Ozs7SUFFRCxVQUFVLENBQUMsT0FBaUIsRUFBRSxVQUFVLEVBQUUsR0FBRzs7Y0FDckMsR0FBRyxHQUFHLE9BQU8sQ0FBQyxHQUFHLENBQUMsT0FBTyxDQUFDLEdBQUcsR0FBRyxVQUFVLEdBQUcsR0FBRyxFQUFFLEdBQUcsQ0FBQyxVQUFVLENBQUMsQ0FBQztRQUN4RSxPQUFPLElBQUksQ0FBQyxXQUFXLENBQUMsTUFBTSxDQUFDLEdBQUcsQ0FBQyxDQUFDO0lBQ3RDLENBQUM7OztZQXZDRixVQUFVOzs7O1lBSkYsZUFBZTtZQURmLHlCQUF5Qjs7Ozs7OztJQVFwQix1Q0FBb0M7Ozs7O0lBQzlDLHlDQUFnRCIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IE9ic2VydmFibGUgfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSB9IGZyb20gJy4vLi4vc3RhcnR1cC9jb25maWd1cmF0aW9uc2V0dXAuc2VydmljZSc7XHJcbmltcG9ydCB7IEh0dHBjYWxsU2VydmljZSB9IGZyb20gJy4vLi4vaHR0cGNvbmZpZ3VyYXRpb24vaHR0cGNhbGwuc2VydmljZSc7XHJcbmltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgSVJlcXVlc3QsIEVNZXRob2QgYXMgTWV0aG9kVHlwZSB9IGZyb20gJy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5cclxuQEluamVjdGFibGUoKVxyXG5leHBvcnQgY2xhc3MgQ3J1ZFRhYmxlU2VydmljZSB7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgY2FsbFNlcnZpY2U6IEh0dHBjYWxsU2VydmljZSxcclxuICAgIHByaXZhdGUgY29uZmlndXJhdGlvbjogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSkgeyB9XHJcblxyXG4gIGdldERhdGEocmVxdWVzdDogSVJlcXVlc3QpOiBPYnNlcnZhYmxlPGFueT4ge1xyXG4gICAgY29uc3QgdXJsID0gcmVxdWVzdC51cmw7XHJcbiAgICBzd2l0Y2ggKHJlcXVlc3QubWV0aG9kdHlwZSkge1xyXG4gICAgICBjYXNlIE1ldGhvZFR5cGUuUE9TVDpcclxuICAgICAgICByZXR1cm4gdGhpcy5jYWxsU2VydmljZS5wb3N0KHVybCwgcmVxdWVzdC5ib2R5LCByZXF1ZXN0LnBhcmFtcyk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgcmV0dXJuIHRoaXMuY2FsbFNlcnZpY2UuZ2V0KHVybCwgcmVxdWVzdC5wYXJhbXMpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgc2F2ZURhdGEocmVxdWVzdDogSVJlcXVlc3QsIGRhdGEpOiBPYnNlcnZhYmxlPGFueT4ge1xyXG4gICAgY29uc3QgdXJsID0gcmVxdWVzdC51cmw7XHJcbiAgICBzd2l0Y2ggKHJlcXVlc3QubWV0aG9kdHlwZSkge1xyXG4gICAgICBjYXNlIE1ldGhvZFR5cGUuUE9TVDpcclxuICAgICAgICByZXR1cm4gdGhpcy5jYWxsU2VydmljZS5wb3N0KHVybCwgZGF0YSwgcmVxdWVzdC5wYXJhbXMpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIE1ldGhvZFR5cGUuUEFUQ0g6XHJcbiAgICAgICAgcmV0dXJuIHRoaXMuY2FsbFNlcnZpY2UucGF0Y2godXJsLCBkYXRhKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBNZXRob2RUeXBlLkRFTEVURTpcclxuICAgICAgICByZXR1cm4gdGhpcy5jYWxsU2VydmljZS5kZWxldGUodXJsKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBNZXRob2RUeXBlLlBVVDpcclxuICAgICAgICByZXR1cm4gdGhpcy5jYWxsU2VydmljZS5wdXQodXJsLCBkYXRhKTtcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGRlbGV0ZURhdGEocmVxdWVzdDogSVJlcXVlc3QsIGlkZW50aWZpZXIsIHJvdyk6IE9ic2VydmFibGU8YW55PiB7XHJcbiAgICBjb25zdCB1cmwgPSByZXF1ZXN0LnVybC5yZXBsYWNlKCd7JyArIGlkZW50aWZpZXIgKyAnfScsIHJvd1tpZGVudGlmaWVyXSk7XHJcbiAgICByZXR1cm4gdGhpcy5jYWxsU2VydmljZS5kZWxldGUodXJsKTtcclxuICB9XHJcbn1cclxuIl19