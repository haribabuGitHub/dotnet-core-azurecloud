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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY3J1ZC10YWJsZS5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vYXNzdXJlY2xhaW1zLWNvbW1vbi8iLCJzb3VyY2VzIjpbImxpYi9zZXJ2aWNlcy9jcnVkLXRhYmxlL2NydWQtdGFibGUuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUNBLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLHlDQUF5QyxDQUFDO0FBQ3BGLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSx5Q0FBeUMsQ0FBQztBQUMxRSxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQzNDLE9BQU8sRUFBWSxPQUFPLElBQUksVUFBVSxFQUFFLE1BQU0sMENBQTBDLENBQUM7QUFFM0Y7SUFHRSwwQkFBb0IsV0FBNEIsRUFDdEMsYUFBd0M7UUFEOUIsZ0JBQVcsR0FBWCxXQUFXLENBQWlCO1FBQ3RDLGtCQUFhLEdBQWIsYUFBYSxDQUEyQjtJQUFJLENBQUM7Ozs7O0lBRXZELGtDQUFPOzs7O0lBQVAsVUFBUSxPQUFpQjs7WUFDakIsR0FBRyxHQUFHLE9BQU8sQ0FBQyxHQUFHO1FBQ3ZCLFFBQVEsT0FBTyxDQUFDLFVBQVUsRUFBRTtZQUMxQixLQUFLLFVBQVUsQ0FBQyxJQUFJO2dCQUNsQixPQUFPLElBQUksQ0FBQyxXQUFXLENBQUMsSUFBSSxDQUFDLEdBQUcsRUFBRSxPQUFPLENBQUMsSUFBSSxFQUFFLE9BQU8sQ0FBQyxNQUFNLENBQUMsQ0FBQztnQkFDaEUsTUFBTTtZQUNSO2dCQUNFLE9BQU8sSUFBSSxDQUFDLFdBQVcsQ0FBQyxHQUFHLENBQUMsR0FBRyxFQUFFLE9BQU8sQ0FBQyxNQUFNLENBQUMsQ0FBQztnQkFDakQsTUFBTTtTQUNUO0lBQ0gsQ0FBQzs7Ozs7O0lBRUQsbUNBQVE7Ozs7O0lBQVIsVUFBUyxPQUFpQixFQUFFLElBQUk7O1lBQ3hCLEdBQUcsR0FBRyxPQUFPLENBQUMsR0FBRztRQUN2QixRQUFRLE9BQU8sQ0FBQyxVQUFVLEVBQUU7WUFDMUIsS0FBSyxVQUFVLENBQUMsSUFBSTtnQkFDbEIsT0FBTyxJQUFJLENBQUMsV0FBVyxDQUFDLElBQUksQ0FBQyxHQUFHLEVBQUUsSUFBSSxFQUFFLE9BQU8sQ0FBQyxNQUFNLENBQUMsQ0FBQztnQkFDeEQsTUFBTTtZQUNSLEtBQUssVUFBVSxDQUFDLEtBQUs7Z0JBQ25CLE9BQU8sSUFBSSxDQUFDLFdBQVcsQ0FBQyxLQUFLLENBQUMsR0FBRyxFQUFFLElBQUksQ0FBQyxDQUFDO2dCQUN6QyxNQUFNO1lBQ1IsS0FBSyxVQUFVLENBQUMsTUFBTTtnQkFDcEIsT0FBTyxJQUFJLENBQUMsV0FBVyxDQUFDLE1BQU0sQ0FBQyxHQUFHLENBQUMsQ0FBQztnQkFDcEMsTUFBTTtZQUNSLEtBQUssVUFBVSxDQUFDLEdBQUc7Z0JBQ2pCLE9BQU8sSUFBSSxDQUFDLFdBQVcsQ0FBQyxHQUFHLENBQUMsR0FBRyxFQUFFLElBQUksQ0FBQyxDQUFDO2dCQUN2QyxNQUFNO1NBQ1Q7SUFDSCxDQUFDOzs7Ozs7O0lBRUQscUNBQVU7Ozs7OztJQUFWLFVBQVcsT0FBaUIsRUFBRSxVQUFVLEVBQUUsR0FBRzs7WUFDckMsR0FBRyxHQUFHLE9BQU8sQ0FBQyxHQUFHLENBQUMsT0FBTyxDQUFDLEdBQUcsR0FBRyxVQUFVLEdBQUcsR0FBRyxFQUFFLEdBQUcsQ0FBQyxVQUFVLENBQUMsQ0FBQztRQUN4RSxPQUFPLElBQUksQ0FBQyxXQUFXLENBQUMsTUFBTSxDQUFDLEdBQUcsQ0FBQyxDQUFDO0lBQ3RDLENBQUM7O2dCQXZDRixVQUFVOzs7O2dCQUpGLGVBQWU7Z0JBRGYseUJBQXlCOztJQTZDbEMsdUJBQUM7Q0FBQSxBQXhDRCxJQXdDQztTQXZDWSxnQkFBZ0I7Ozs7OztJQUVmLHVDQUFvQzs7Ozs7SUFDOUMseUNBQWdEIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgT2JzZXJ2YWJsZSB9IGZyb20gJ3J4anMnO1xyXG5pbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi8uLi9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgSHR0cGNhbGxTZXJ2aWNlIH0gZnJvbSAnLi8uLi9odHRwY29uZmlndXJhdGlvbi9odHRwY2FsbC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgSW5qZWN0YWJsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBJUmVxdWVzdCwgRU1ldGhvZCBhcyBNZXRob2RUeXBlIH0gZnJvbSAnLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcblxyXG5ASW5qZWN0YWJsZSgpXHJcbmV4cG9ydCBjbGFzcyBDcnVkVGFibGVTZXJ2aWNlIHtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBjYWxsU2VydmljZTogSHR0cGNhbGxTZXJ2aWNlLFxyXG4gICAgcHJpdmF0ZSBjb25maWd1cmF0aW9uOiBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlKSB7IH1cclxuXHJcbiAgZ2V0RGF0YShyZXF1ZXN0OiBJUmVxdWVzdCk6IE9ic2VydmFibGU8YW55PiB7XHJcbiAgICBjb25zdCB1cmwgPSByZXF1ZXN0LnVybDtcclxuICAgIHN3aXRjaCAocmVxdWVzdC5tZXRob2R0eXBlKSB7XHJcbiAgICAgIGNhc2UgTWV0aG9kVHlwZS5QT1NUOlxyXG4gICAgICAgIHJldHVybiB0aGlzLmNhbGxTZXJ2aWNlLnBvc3QodXJsLCByZXF1ZXN0LmJvZHksIHJlcXVlc3QucGFyYW1zKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICByZXR1cm4gdGhpcy5jYWxsU2VydmljZS5nZXQodXJsLCByZXF1ZXN0LnBhcmFtcyk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBzYXZlRGF0YShyZXF1ZXN0OiBJUmVxdWVzdCwgZGF0YSk6IE9ic2VydmFibGU8YW55PiB7XHJcbiAgICBjb25zdCB1cmwgPSByZXF1ZXN0LnVybDtcclxuICAgIHN3aXRjaCAocmVxdWVzdC5tZXRob2R0eXBlKSB7XHJcbiAgICAgIGNhc2UgTWV0aG9kVHlwZS5QT1NUOlxyXG4gICAgICAgIHJldHVybiB0aGlzLmNhbGxTZXJ2aWNlLnBvc3QodXJsLCBkYXRhLCByZXF1ZXN0LnBhcmFtcyk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgTWV0aG9kVHlwZS5QQVRDSDpcclxuICAgICAgICByZXR1cm4gdGhpcy5jYWxsU2VydmljZS5wYXRjaCh1cmwsIGRhdGEpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIE1ldGhvZFR5cGUuREVMRVRFOlxyXG4gICAgICAgIHJldHVybiB0aGlzLmNhbGxTZXJ2aWNlLmRlbGV0ZSh1cmwpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIE1ldGhvZFR5cGUuUFVUOlxyXG4gICAgICAgIHJldHVybiB0aGlzLmNhbGxTZXJ2aWNlLnB1dCh1cmwsIGRhdGEpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZGVsZXRlRGF0YShyZXF1ZXN0OiBJUmVxdWVzdCwgaWRlbnRpZmllciwgcm93KTogT2JzZXJ2YWJsZTxhbnk+IHtcclxuICAgIGNvbnN0IHVybCA9IHJlcXVlc3QudXJsLnJlcGxhY2UoJ3snICsgaWRlbnRpZmllciArICd9Jywgcm93W2lkZW50aWZpZXJdKTtcclxuICAgIHJldHVybiB0aGlzLmNhbGxTZXJ2aWNlLmRlbGV0ZSh1cmwpO1xyXG4gIH1cclxufVxyXG4iXX0=