/**
 * @fileoverview added by tsickle
 * Generated from: lib/services/grid/grid.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Injectable } from '@angular/core';
import { Subject } from 'rxjs';
import { HttpcallService } from '../httpconfiguration/httpcall.service';
import { ConfigurationsetupService } from '../startup/configurationsetup.service';
import { EMethod } from '../../models/startup/configuration.model';
import * as i0 from "@angular/core";
import * as i1 from "../httpconfiguration/httpcall.service";
import * as i2 from "../startup/configurationsetup.service";
var GridService = /** @class */ (function () {
    function GridService(uxapicall, configuration) {
        this.uxapicall = uxapicall;
        this.configuration = configuration;
        this.gridRequestEvent = new Subject();
    }
    /**
     * @param {?} gridRequest
     * @return {?}
     */
    GridService.prototype.getState = /**
     * @param {?} gridRequest
     * @return {?}
     */
    function (gridRequest) {
        return this.uxapicall.get(gridRequest.url, gridRequest.params);
    };
    /**
     * @param {?} gridRequest
     * @param {?} params
     * @param {?=} headers
     * @return {?}
     */
    GridService.prototype.getData = /**
     * @param {?} gridRequest
     * @param {?} params
     * @param {?=} headers
     * @return {?}
     */
    function (gridRequest, params, headers) {
        /** @type {?} */
        var url = gridRequest.url;
        switch (gridRequest.methodtype) {
            case EMethod.GET:
                if (headers != null) {
                    return this.uxapicall.getWithHeaders(url, { headers: headers, params: params });
                }
                else {
                    return this.uxapicall.get(url, params);
                }
                break;
            case EMethod.POST:
                if (headers != null) {
                    return this.uxapicall.postWithHeaders(url, gridRequest.body, { headers: headers, params: params });
                }
                else {
                    return this.uxapicall.post(url, gridRequest.body, params);
                }
            default:
                return this.uxapicall.get(url, params);
                break;
        }
    };
    /**
     * @param {?} gridRequest
     * @return {?}
     */
    GridService.prototype.getResource = /**
     * @param {?} gridRequest
     * @return {?}
     */
    function (gridRequest) {
        /** @type {?} */
        var url = gridRequest.url;
        switch (gridRequest.methodtype) {
            case EMethod.GET:
                return this.uxapicall.get(url, gridRequest.params);
                break;
            case EMethod.POST:
                return this.uxapicall.post(url, gridRequest.body, gridRequest.params);
            default:
                return this.uxapicall.get(url, gridRequest.params);
                break;
        }
    };
    /**
     * @param {?} gridState
     * @param {?} gridId
     * @return {?}
     */
    GridService.prototype.saveState = /**
     * @param {?} gridState
     * @param {?} gridId
     * @return {?}
     */
    function (gridState, gridId) {
        /** @type {?} */
        var coldef = { columns: {} };
        coldef.columns = gridState;
        /** @type {?} */
        var url = '/commongrid/gridStates?global=false&gridId=' + gridId;
        return this.uxapicall.post(url, coldef);
    };
    /**
     * @param {?} gridId
     * @return {?}
     */
    GridService.prototype.restoreState = /**
     * @param {?} gridId
     * @return {?}
     */
    function (gridId) {
        /** @type {?} */
        var url = '/commongrid/gridStates/' + gridId + '/restore';
        return this.uxapicall.get(url);
    };
    GridService.decorators = [
        { type: Injectable, args: [{
                    providedIn: 'root'
                },] }
    ];
    /** @nocollapse */
    GridService.ctorParameters = function () { return [
        { type: HttpcallService },
        { type: ConfigurationsetupService }
    ]; };
    /** @nocollapse */ GridService.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function GridService_Factory() { return new GridService(i0.ɵɵinject(i1.HttpcallService), i0.ɵɵinject(i2.ConfigurationsetupService)); }, token: GridService, providedIn: "root" });
    return GridService;
}());
export { GridService };
if (false) {
    /**
     * @type {?}
     * @private
     */
    GridService.prototype.gridRequestEvent;
    /**
     * @type {?}
     * @private
     */
    GridService.prototype.uxapicall;
    /**
     * @type {?}
     * @private
     */
    GridService.prototype.configuration;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZ3JpZC5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvc2VydmljZXMvZ3JpZC9ncmlkLnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFDQSxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQzNDLE9BQU8sRUFBRSxPQUFPLEVBQWMsTUFBTSxNQUFNLENBQUM7QUFFM0MsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLHVDQUF1QyxDQUFDO0FBQ3hFLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLHVDQUF1QyxDQUFDO0FBR2xGLE9BQU8sRUFBdUIsT0FBTyxFQUFFLE1BQU0sMENBQTBDLENBQUM7Ozs7QUFJeEY7SUFNRSxxQkFBb0IsU0FBMEIsRUFBVSxhQUF3QztRQUE1RSxjQUFTLEdBQVQsU0FBUyxDQUFpQjtRQUFVLGtCQUFhLEdBQWIsYUFBYSxDQUEyQjtRQUZ4RixxQkFBZ0IsR0FBRyxJQUFJLE9BQU8sRUFBTyxDQUFDO0lBRXNELENBQUM7Ozs7O0lBSXJHLDhCQUFROzs7O0lBQVIsVUFBUyxXQUFxQjtRQUM1QixPQUFPLElBQUksQ0FBQyxTQUFTLENBQUMsR0FBRyxDQUFDLFdBQVcsQ0FBQyxHQUFHLEVBQUUsV0FBVyxDQUFDLE1BQU0sQ0FBQyxDQUFDO0lBQ2pFLENBQUM7Ozs7Ozs7SUFFRCw2QkFBTzs7Ozs7O0lBQVAsVUFBUSxXQUFxQixFQUFFLE1BQWtCLEVBQUUsT0FBcUI7O1lBQ2hFLEdBQUcsR0FBRyxXQUFXLENBQUMsR0FBRztRQUMzQixRQUFRLFdBQVcsQ0FBQyxVQUFVLEVBQUU7WUFDOUIsS0FBSyxPQUFPLENBQUMsR0FBRztnQkFDZCxJQUFJLE9BQU8sSUFBSSxJQUFJLEVBQUU7b0JBQ25CLE9BQU8sSUFBSSxDQUFDLFNBQVMsQ0FBQyxjQUFjLENBQUMsR0FBRyxFQUFFLEVBQUUsT0FBTyxTQUFBLEVBQUUsTUFBTSxRQUFBLEVBQUUsQ0FBQyxDQUFDO2lCQUNoRTtxQkFDSTtvQkFDSCxPQUFPLElBQUksQ0FBQyxTQUFTLENBQUMsR0FBRyxDQUFDLEdBQUcsRUFBRSxNQUFNLENBQUMsQ0FBQztpQkFDeEM7Z0JBQ0QsTUFBTTtZQUNSLEtBQUssT0FBTyxDQUFDLElBQUk7Z0JBQ2YsSUFBSSxPQUFPLElBQUksSUFBSSxFQUFFO29CQUNuQixPQUFPLElBQUksQ0FBQyxTQUFTLENBQUMsZUFBZSxDQUFDLEdBQUcsRUFBRSxXQUFXLENBQUMsSUFBSSxFQUFFLEVBQUUsT0FBTyxTQUFBLEVBQUUsTUFBTSxRQUFBLEVBQUUsQ0FBQyxDQUFDO2lCQUNuRjtxQkFDSTtvQkFDSCxPQUFPLElBQUksQ0FBQyxTQUFTLENBQUMsSUFBSSxDQUFDLEdBQUcsRUFBRSxXQUFXLENBQUMsSUFBSSxFQUFFLE1BQU0sQ0FBQyxDQUFDO2lCQUMzRDtZQUNIO2dCQUNFLE9BQU8sSUFBSSxDQUFDLFNBQVMsQ0FBQyxHQUFHLENBQUMsR0FBRyxFQUFFLE1BQU0sQ0FBQyxDQUFDO2dCQUN2QyxNQUFNO1NBQ1Q7SUFDSCxDQUFDOzs7OztJQUVELGlDQUFXOzs7O0lBQVgsVUFBWSxXQUFxQjs7WUFDekIsR0FBRyxHQUFHLFdBQVcsQ0FBQyxHQUFHO1FBQzNCLFFBQVEsV0FBVyxDQUFDLFVBQVUsRUFBRTtZQUM5QixLQUFLLE9BQU8sQ0FBQyxHQUFHO2dCQUNkLE9BQU8sSUFBSSxDQUFDLFNBQVMsQ0FBQyxHQUFHLENBQUMsR0FBRyxFQUFFLFdBQVcsQ0FBQyxNQUFNLENBQUMsQ0FBQztnQkFDbkQsTUFBTTtZQUNSLEtBQUssT0FBTyxDQUFDLElBQUk7Z0JBQ2YsT0FBTyxJQUFJLENBQUMsU0FBUyxDQUFDLElBQUksQ0FBQyxHQUFHLEVBQUUsV0FBVyxDQUFDLElBQUksRUFBRSxXQUFXLENBQUMsTUFBTSxDQUFDLENBQUM7WUFDeEU7Z0JBQ0UsT0FBTyxJQUFJLENBQUMsU0FBUyxDQUFDLEdBQUcsQ0FBQyxHQUFHLEVBQUUsV0FBVyxDQUFDLE1BQU0sQ0FBQyxDQUFDO2dCQUNuRCxNQUFNO1NBQ1Q7SUFDSCxDQUFDOzs7Ozs7SUFFRCwrQkFBUzs7Ozs7SUFBVCxVQUFVLFNBQWMsRUFBRSxNQUFjOztZQUNoQyxNQUFNLEdBQUcsRUFBRSxPQUFPLEVBQUUsRUFBRSxFQUFFO1FBQzlCLE1BQU0sQ0FBQyxPQUFPLEdBQUcsU0FBUyxDQUFDOztZQUNyQixHQUFHLEdBQUcsNkNBQTZDLEdBQUcsTUFBTTtRQUNsRSxPQUFPLElBQUksQ0FBQyxTQUFTLENBQUMsSUFBSSxDQUFDLEdBQUcsRUFBRSxNQUFNLENBQUMsQ0FBQztJQUMxQyxDQUFDOzs7OztJQUVELGtDQUFZOzs7O0lBQVosVUFBYSxNQUFjOztZQUNuQixHQUFHLEdBQUcseUJBQXlCLEdBQUcsTUFBTSxHQUFHLFVBQVU7UUFDM0QsT0FBTyxJQUFJLENBQUMsU0FBUyxDQUFDLEdBQUcsQ0FBQyxHQUFHLENBQUMsQ0FBQztJQUVqQyxDQUFDOztnQkEvREYsVUFBVSxTQUFDO29CQUNWLFVBQVUsRUFBRSxNQUFNO2lCQUNuQjs7OztnQkFWUSxlQUFlO2dCQUNmLHlCQUF5Qjs7O3NCQUxsQztDQTZFQyxBQWpFRCxJQWlFQztTQTlEWSxXQUFXOzs7Ozs7SUFDdEIsdUNBQThDOzs7OztJQUVsQyxnQ0FBa0M7Ozs7O0lBQUUsb0NBQWdEIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgSHR0cFBhcmFtcywgSHR0cEhlYWRlcnMgfSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgU3ViamVjdCwgT2JzZXJ2YWJsZSB9IGZyb20gJ3J4anMnO1xyXG5cclxuaW1wb3J0IHsgSHR0cGNhbGxTZXJ2aWNlIH0gZnJvbSAnLi4vaHR0cGNvbmZpZ3VyYXRpb24vaHR0cGNhbGwuc2VydmljZSc7XHJcbmltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLi9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuXHJcbmltcG9ydCB7IElSZXNvdXJjZSB9IGZyb20gJy4uLy4uL21vZGVscy9ncmlkL2dyaWQubW9kZWwnO1xyXG5pbXBvcnQgeyBJUmVxdWVzdCwgSVJlc3BvbnNlLCBFTWV0aG9kIH0gZnJvbSAnLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IExpc3QgfSBmcm9tICdpbW11dGFibGUnO1xyXG5cclxuXHJcbkBJbmplY3RhYmxlKHtcclxuICBwcm92aWRlZEluOiAncm9vdCdcclxufSlcclxuZXhwb3J0IGNsYXNzIEdyaWRTZXJ2aWNlIHtcclxuICBwcml2YXRlIGdyaWRSZXF1ZXN0RXZlbnQgPSBuZXcgU3ViamVjdDxhbnk+KCk7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXhhcGljYWxsOiBIdHRwY2FsbFNlcnZpY2UsIHByaXZhdGUgY29uZmlndXJhdGlvbjogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSkgeyB9XHJcblxyXG5cclxuXHJcbiAgZ2V0U3RhdGUoZ3JpZFJlcXVlc3Q6IElSZXF1ZXN0KTogT2JzZXJ2YWJsZTxzdHJpbmc+IHtcclxuICAgIHJldHVybiB0aGlzLnV4YXBpY2FsbC5nZXQoZ3JpZFJlcXVlc3QudXJsLCBncmlkUmVxdWVzdC5wYXJhbXMpO1xyXG4gIH1cclxuXHJcbiAgZ2V0RGF0YShncmlkUmVxdWVzdDogSVJlcXVlc3QsIHBhcmFtczogSHR0cFBhcmFtcywgaGVhZGVycz86IEh0dHBIZWFkZXJzKTogT2JzZXJ2YWJsZTxJUmVzcG9uc2U+IHtcclxuICAgIGNvbnN0IHVybCA9IGdyaWRSZXF1ZXN0LnVybDtcclxuICAgIHN3aXRjaCAoZ3JpZFJlcXVlc3QubWV0aG9kdHlwZSkge1xyXG4gICAgICBjYXNlIEVNZXRob2QuR0VUOlxyXG4gICAgICAgIGlmIChoZWFkZXJzICE9IG51bGwpIHtcclxuICAgICAgICAgIHJldHVybiB0aGlzLnV4YXBpY2FsbC5nZXRXaXRoSGVhZGVycyh1cmwsIHsgaGVhZGVycywgcGFyYW1zIH0pO1xyXG4gICAgICAgIH1cclxuICAgICAgICBlbHNlIHtcclxuICAgICAgICAgIHJldHVybiB0aGlzLnV4YXBpY2FsbC5nZXQodXJsLCBwYXJhbXMpO1xyXG4gICAgICAgIH1cclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBFTWV0aG9kLlBPU1Q6XHJcbiAgICAgICAgaWYgKGhlYWRlcnMgIT0gbnVsbCkge1xyXG4gICAgICAgICAgcmV0dXJuIHRoaXMudXhhcGljYWxsLnBvc3RXaXRoSGVhZGVycyh1cmwsIGdyaWRSZXF1ZXN0LmJvZHksIHsgaGVhZGVycywgcGFyYW1zIH0pO1xyXG4gICAgICAgIH1cclxuICAgICAgICBlbHNlIHtcclxuICAgICAgICAgIHJldHVybiB0aGlzLnV4YXBpY2FsbC5wb3N0KHVybCwgZ3JpZFJlcXVlc3QuYm9keSwgcGFyYW1zKTtcclxuICAgICAgICB9XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgcmV0dXJuIHRoaXMudXhhcGljYWxsLmdldCh1cmwsIHBhcmFtcyk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBnZXRSZXNvdXJjZShncmlkUmVxdWVzdDogSVJlcXVlc3QpOiBPYnNlcnZhYmxlPElSZXNvdXJjZT4ge1xyXG4gICAgY29uc3QgdXJsID0gZ3JpZFJlcXVlc3QudXJsO1xyXG4gICAgc3dpdGNoIChncmlkUmVxdWVzdC5tZXRob2R0eXBlKSB7XHJcbiAgICAgIGNhc2UgRU1ldGhvZC5HRVQ6XHJcbiAgICAgICAgcmV0dXJuIHRoaXMudXhhcGljYWxsLmdldCh1cmwsIGdyaWRSZXF1ZXN0LnBhcmFtcyk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgRU1ldGhvZC5QT1NUOlxyXG4gICAgICAgIHJldHVybiB0aGlzLnV4YXBpY2FsbC5wb3N0KHVybCwgZ3JpZFJlcXVlc3QuYm9keSwgZ3JpZFJlcXVlc3QucGFyYW1zKTtcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICByZXR1cm4gdGhpcy51eGFwaWNhbGwuZ2V0KHVybCwgZ3JpZFJlcXVlc3QucGFyYW1zKTtcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHNhdmVTdGF0ZShncmlkU3RhdGU6IGFueSwgZ3JpZElkOiBzdHJpbmcpOiBPYnNlcnZhYmxlPGFueT4ge1xyXG4gICAgY29uc3QgY29sZGVmID0geyBjb2x1bW5zOiB7fSB9O1xyXG4gICAgY29sZGVmLmNvbHVtbnMgPSBncmlkU3RhdGU7XHJcbiAgICBjb25zdCB1cmwgPSAnL2NvbW1vbmdyaWQvZ3JpZFN0YXRlcz9nbG9iYWw9ZmFsc2UmZ3JpZElkPScgKyBncmlkSWQ7XHJcbiAgICByZXR1cm4gdGhpcy51eGFwaWNhbGwucG9zdCh1cmwsIGNvbGRlZik7XHJcbiAgfVxyXG5cclxuICByZXN0b3JlU3RhdGUoZ3JpZElkOiBzdHJpbmcpOiBPYnNlcnZhYmxlPGFueT4ge1xyXG4gICAgY29uc3QgdXJsID0gJy9jb21tb25ncmlkL2dyaWRTdGF0ZXMvJyArIGdyaWRJZCArICcvcmVzdG9yZSc7XHJcbiAgICByZXR1cm4gdGhpcy51eGFwaWNhbGwuZ2V0KHVybCk7XHJcblxyXG4gIH1cclxuXHJcbn1cclxuIl19