/**
 * @fileoverview added by tsickle
 * Generated from: lib/services/crud-table/crud-table.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { ConfigurationsetupService } from './../startup/configurationsetup.service';
import { HttpcallService } from './../httpconfiguration/httpcall.service';
import { Injectable } from '@angular/core';
import { EMethod as MethodType } from '../../models/startup/configuration.model';
var CrudTableService = /** @class */ (function () {
    function CrudTableService(callService, configuration) {
        this.callService = callService;
        this.configuration = configuration;
    }
    /**
     * @param {?} request
     * @return {?}
     */
    CrudTableService.prototype.getData = /**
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
     * @param {?} data
     * @return {?}
     */
    CrudTableService.prototype.saveData = /**
     * @param {?} request
     * @param {?} data
     * @return {?}
     */
    function (request, data) {
        /** @type {?} */
        var url = request.url;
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
    };
    /**
     * @param {?} request
     * @param {?} identifier
     * @param {?} row
     * @return {?}
     */
    CrudTableService.prototype.deleteData = /**
     * @param {?} request
     * @param {?} identifier
     * @param {?} row
     * @return {?}
     */
    function (request, identifier, row) {
        /** @type {?} */
        var url = request.url.replace('{' + identifier + '}', row[identifier]);
        return this.callService.delete(url);
    };
    CrudTableService.decorators = [
        { type: Injectable }
    ];
    /** @nocollapse */
    CrudTableService.ctorParameters = function () { return [
        { type: HttpcallService },
        { type: ConfigurationsetupService }
    ]; };
    return CrudTableService;
}());
export { CrudTableService };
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY3J1ZC10YWJsZS5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvc2VydmljZXMvY3J1ZC10YWJsZS9jcnVkLXRhYmxlLnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFDQSxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSx5Q0FBeUMsQ0FBQztBQUNwRixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0seUNBQXlDLENBQUM7QUFDMUUsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUMzQyxPQUFPLEVBQVksT0FBTyxJQUFJLFVBQVUsRUFBRSxNQUFNLDBDQUEwQyxDQUFDO0FBRTNGO0lBR0UsMEJBQW9CLFdBQTRCLEVBQ3RDLGFBQXdDO1FBRDlCLGdCQUFXLEdBQVgsV0FBVyxDQUFpQjtRQUN0QyxrQkFBYSxHQUFiLGFBQWEsQ0FBMkI7SUFBSSxDQUFDOzs7OztJQUV2RCxrQ0FBTzs7OztJQUFQLFVBQVEsT0FBaUI7O1lBQ2pCLEdBQUcsR0FBRyxPQUFPLENBQUMsR0FBRztRQUN2QixRQUFRLE9BQU8sQ0FBQyxVQUFVLEVBQUU7WUFDMUIsS0FBSyxVQUFVLENBQUMsSUFBSTtnQkFDbEIsT0FBTyxJQUFJLENBQUMsV0FBVyxDQUFDLElBQUksQ0FBQyxHQUFHLEVBQUUsT0FBTyxDQUFDLElBQUksRUFBRSxPQUFPLENBQUMsTUFBTSxDQUFDLENBQUM7Z0JBQ2hFLE1BQU07WUFDUjtnQkFDRSxPQUFPLElBQUksQ0FBQyxXQUFXLENBQUMsR0FBRyxDQUFDLEdBQUcsRUFBRSxPQUFPLENBQUMsTUFBTSxDQUFDLENBQUM7Z0JBQ2pELE1BQU07U0FDVDtJQUNILENBQUM7Ozs7OztJQUVELG1DQUFROzs7OztJQUFSLFVBQVMsT0FBaUIsRUFBRSxJQUFJOztZQUN4QixHQUFHLEdBQUcsT0FBTyxDQUFDLEdBQUc7UUFDdkIsUUFBUSxPQUFPLENBQUMsVUFBVSxFQUFFO1lBQzFCLEtBQUssVUFBVSxDQUFDLElBQUk7Z0JBQ2xCLE9BQU8sSUFBSSxDQUFDLFdBQVcsQ0FBQyxJQUFJLENBQUMsR0FBRyxFQUFFLElBQUksRUFBRSxPQUFPLENBQUMsTUFBTSxDQUFDLENBQUM7Z0JBQ3hELE1BQU07WUFDUixLQUFLLFVBQVUsQ0FBQyxLQUFLO2dCQUNuQixPQUFPLElBQUksQ0FBQyxXQUFXLENBQUMsS0FBSyxDQUFDLEdBQUcsRUFBRSxJQUFJLENBQUMsQ0FBQztnQkFDekMsTUFBTTtZQUNSLEtBQUssVUFBVSxDQUFDLE1BQU07Z0JBQ3BCLE9BQU8sSUFBSSxDQUFDLFdBQVcsQ0FBQyxNQUFNLENBQUMsR0FBRyxDQUFDLENBQUM7Z0JBQ3BDLE1BQU07WUFDUixLQUFLLFVBQVUsQ0FBQyxHQUFHO2dCQUNqQixPQUFPLElBQUksQ0FBQyxXQUFXLENBQUMsR0FBRyxDQUFDLEdBQUcsRUFBRSxJQUFJLENBQUMsQ0FBQztnQkFDdkMsTUFBTTtTQUNUO0lBQ0gsQ0FBQzs7Ozs7OztJQUVELHFDQUFVOzs7Ozs7SUFBVixVQUFXLE9BQWlCLEVBQUUsVUFBVSxFQUFFLEdBQUc7O1lBQ3JDLEdBQUcsR0FBRyxPQUFPLENBQUMsR0FBRyxDQUFDLE9BQU8sQ0FBQyxHQUFHLEdBQUcsVUFBVSxHQUFHLEdBQUcsRUFBRSxHQUFHLENBQUMsVUFBVSxDQUFDLENBQUM7UUFDeEUsT0FBTyxJQUFJLENBQUMsV0FBVyxDQUFDLE1BQU0sQ0FBQyxHQUFHLENBQUMsQ0FBQztJQUN0QyxDQUFDOztnQkF2Q0YsVUFBVTs7OztnQkFKRixlQUFlO2dCQURmLHlCQUF5Qjs7SUE2Q2xDLHVCQUFDO0NBQUEsQUF4Q0QsSUF3Q0M7U0F2Q1ksZ0JBQWdCOzs7Ozs7SUFFZix1Q0FBb0M7Ozs7O0lBQzlDLHlDQUFnRCIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IE9ic2VydmFibGUgfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSB9IGZyb20gJy4vLi4vc3RhcnR1cC9jb25maWd1cmF0aW9uc2V0dXAuc2VydmljZSc7XHJcbmltcG9ydCB7IEh0dHBjYWxsU2VydmljZSB9IGZyb20gJy4vLi4vaHR0cGNvbmZpZ3VyYXRpb24vaHR0cGNhbGwuc2VydmljZSc7XHJcbmltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgSVJlcXVlc3QsIEVNZXRob2QgYXMgTWV0aG9kVHlwZSB9IGZyb20gJy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5cclxuQEluamVjdGFibGUoKVxyXG5leHBvcnQgY2xhc3MgQ3J1ZFRhYmxlU2VydmljZSB7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgY2FsbFNlcnZpY2U6IEh0dHBjYWxsU2VydmljZSxcclxuICAgIHByaXZhdGUgY29uZmlndXJhdGlvbjogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSkgeyB9XHJcblxyXG4gIGdldERhdGEocmVxdWVzdDogSVJlcXVlc3QpOiBPYnNlcnZhYmxlPGFueT4ge1xyXG4gICAgY29uc3QgdXJsID0gcmVxdWVzdC51cmw7XHJcbiAgICBzd2l0Y2ggKHJlcXVlc3QubWV0aG9kdHlwZSkge1xyXG4gICAgICBjYXNlIE1ldGhvZFR5cGUuUE9TVDpcclxuICAgICAgICByZXR1cm4gdGhpcy5jYWxsU2VydmljZS5wb3N0KHVybCwgcmVxdWVzdC5ib2R5LCByZXF1ZXN0LnBhcmFtcyk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgcmV0dXJuIHRoaXMuY2FsbFNlcnZpY2UuZ2V0KHVybCwgcmVxdWVzdC5wYXJhbXMpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgc2F2ZURhdGEocmVxdWVzdDogSVJlcXVlc3QsIGRhdGEpOiBPYnNlcnZhYmxlPGFueT4ge1xyXG4gICAgY29uc3QgdXJsID0gcmVxdWVzdC51cmw7XHJcbiAgICBzd2l0Y2ggKHJlcXVlc3QubWV0aG9kdHlwZSkge1xyXG4gICAgICBjYXNlIE1ldGhvZFR5cGUuUE9TVDpcclxuICAgICAgICByZXR1cm4gdGhpcy5jYWxsU2VydmljZS5wb3N0KHVybCwgZGF0YSwgcmVxdWVzdC5wYXJhbXMpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIE1ldGhvZFR5cGUuUEFUQ0g6XHJcbiAgICAgICAgcmV0dXJuIHRoaXMuY2FsbFNlcnZpY2UucGF0Y2godXJsLCBkYXRhKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBNZXRob2RUeXBlLkRFTEVURTpcclxuICAgICAgICByZXR1cm4gdGhpcy5jYWxsU2VydmljZS5kZWxldGUodXJsKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBNZXRob2RUeXBlLlBVVDpcclxuICAgICAgICByZXR1cm4gdGhpcy5jYWxsU2VydmljZS5wdXQodXJsLCBkYXRhKTtcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGRlbGV0ZURhdGEocmVxdWVzdDogSVJlcXVlc3QsIGlkZW50aWZpZXIsIHJvdyk6IE9ic2VydmFibGU8YW55PiB7XHJcbiAgICBjb25zdCB1cmwgPSByZXF1ZXN0LnVybC5yZXBsYWNlKCd7JyArIGlkZW50aWZpZXIgKyAnfScsIHJvd1tpZGVudGlmaWVyXSk7XHJcbiAgICByZXR1cm4gdGhpcy5jYWxsU2VydmljZS5kZWxldGUodXJsKTtcclxuICB9XHJcbn1cclxuIl19