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
     * @return {?}
     */
    GridService.prototype.getData = /**
     * @param {?} gridRequest
     * @param {?} params
     * @return {?}
     */
    function (gridRequest, params) {
        /** @type {?} */
        var url = gridRequest.url;
        switch (gridRequest.methodtype) {
            case EMethod.GET:
                return this.uxapicall.get(url, params);
                break;
            case EMethod.POST:
                return this.uxapicall.post(url, gridRequest.body, params);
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
        var url = '/RiskmasterAPI/commongrid/gridStates?global=false&gridId=' + gridId;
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
        var url = '/RiskmasterAPI/commongrid/gridStates/' + gridId + '/restore';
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZ3JpZC5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvc2VydmljZXMvZ3JpZC9ncmlkLnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFDQSxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQzNDLE9BQU8sRUFBRSxPQUFPLEVBQWMsTUFBTSxNQUFNLENBQUM7QUFFM0MsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLHVDQUF1QyxDQUFDO0FBQ3hFLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLHVDQUF1QyxDQUFDO0FBR2xGLE9BQU8sRUFBdUIsT0FBTyxFQUFFLE1BQU0sMENBQTBDLENBQUM7Ozs7QUFJeEY7SUFNRSxxQkFBb0IsU0FBMEIsRUFBVSxhQUF3QztRQUE1RSxjQUFTLEdBQVQsU0FBUyxDQUFpQjtRQUFVLGtCQUFhLEdBQWIsYUFBYSxDQUEyQjtRQUZ4RixxQkFBZ0IsR0FBRyxJQUFJLE9BQU8sRUFBTyxDQUFDO0lBRXNELENBQUM7Ozs7O0lBSXJHLDhCQUFROzs7O0lBQVIsVUFBUyxXQUFxQjtRQUM1QixPQUFPLElBQUksQ0FBQyxTQUFTLENBQUMsR0FBRyxDQUFDLFdBQVcsQ0FBQyxHQUFHLEVBQUUsV0FBVyxDQUFDLE1BQU0sQ0FBQyxDQUFDO0lBQ2pFLENBQUM7Ozs7OztJQUVELDZCQUFPOzs7OztJQUFQLFVBQVEsV0FBcUIsRUFBRSxNQUFrQjs7WUFDekMsR0FBRyxHQUFHLFdBQVcsQ0FBQyxHQUFHO1FBQzNCLFFBQVEsV0FBVyxDQUFDLFVBQVUsRUFBRTtZQUM5QixLQUFLLE9BQU8sQ0FBQyxHQUFHO2dCQUNkLE9BQU8sSUFBSSxDQUFDLFNBQVMsQ0FBQyxHQUFHLENBQUMsR0FBRyxFQUFFLE1BQU0sQ0FBQyxDQUFDO2dCQUN2QyxNQUFNO1lBQ1IsS0FBSyxPQUFPLENBQUMsSUFBSTtnQkFDZixPQUFPLElBQUksQ0FBQyxTQUFTLENBQUMsSUFBSSxDQUFDLEdBQUcsRUFBRSxXQUFXLENBQUMsSUFBSSxFQUFFLE1BQU0sQ0FBQyxDQUFDO1lBQzVEO2dCQUNFLE9BQU8sSUFBSSxDQUFDLFNBQVMsQ0FBQyxHQUFHLENBQUMsR0FBRyxFQUFFLE1BQU0sQ0FBQyxDQUFDO2dCQUN2QyxNQUFNO1NBQ1Q7SUFDSCxDQUFDOzs7OztJQUVELGlDQUFXOzs7O0lBQVgsVUFBWSxXQUFxQjs7WUFDekIsR0FBRyxHQUFHLFdBQVcsQ0FBQyxHQUFHO1FBQzNCLFFBQVEsV0FBVyxDQUFDLFVBQVUsRUFBRTtZQUM5QixLQUFLLE9BQU8sQ0FBQyxHQUFHO2dCQUNkLE9BQU8sSUFBSSxDQUFDLFNBQVMsQ0FBQyxHQUFHLENBQUMsR0FBRyxFQUFFLFdBQVcsQ0FBQyxNQUFNLENBQUMsQ0FBQztnQkFDbkQsTUFBTTtZQUNSLEtBQUssT0FBTyxDQUFDLElBQUk7Z0JBQ2YsT0FBTyxJQUFJLENBQUMsU0FBUyxDQUFDLElBQUksQ0FBQyxHQUFHLEVBQUUsV0FBVyxDQUFDLElBQUksRUFBRSxXQUFXLENBQUMsTUFBTSxDQUFDLENBQUM7WUFDeEU7Z0JBQ0UsT0FBTyxJQUFJLENBQUMsU0FBUyxDQUFDLEdBQUcsQ0FBQyxHQUFHLEVBQUUsV0FBVyxDQUFDLE1BQU0sQ0FBQyxDQUFDO2dCQUNuRCxNQUFNO1NBQ1Q7SUFDSCxDQUFDOzs7Ozs7SUFFRCwrQkFBUzs7Ozs7SUFBVCxVQUFVLFNBQWMsRUFBRSxNQUFjOztZQUNoQyxNQUFNLEdBQUcsRUFBRSxPQUFPLEVBQUUsRUFBRSxFQUFFO1FBQzlCLE1BQU0sQ0FBQyxPQUFPLEdBQUcsU0FBUyxDQUFDOztZQUNyQixHQUFHLEdBQUcsMkRBQTJELEdBQUcsTUFBTTtRQUNoRixPQUFPLElBQUksQ0FBQyxTQUFTLENBQUMsSUFBSSxDQUFDLEdBQUcsRUFBRSxNQUFNLENBQUMsQ0FBQztJQUMxQyxDQUFDOzs7OztJQUVELGtDQUFZOzs7O0lBQVosVUFBYSxNQUFjOztZQUNuQixHQUFHLEdBQUcsdUNBQXVDLEdBQUcsTUFBTSxHQUFHLFVBQVU7UUFDekUsT0FBTyxJQUFJLENBQUMsU0FBUyxDQUFDLEdBQUcsQ0FBQyxHQUFHLENBQUMsQ0FBQztJQUVqQyxDQUFDOztnQkFyREYsVUFBVSxTQUFDO29CQUNWLFVBQVUsRUFBRSxNQUFNO2lCQUNuQjs7OztnQkFWUSxlQUFlO2dCQUNmLHlCQUF5Qjs7O3NCQUxsQztDQW1FQyxBQXZERCxJQXVEQztTQXBEWSxXQUFXOzs7Ozs7SUFDdEIsdUNBQThDOzs7OztJQUVsQyxnQ0FBa0M7Ozs7O0lBQUUsb0NBQWdEIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgSHR0cFBhcmFtcyB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbi9odHRwJztcclxuaW1wb3J0IHsgSW5qZWN0YWJsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBTdWJqZWN0LCBPYnNlcnZhYmxlIH0gZnJvbSAncnhqcyc7XHJcblxyXG5pbXBvcnQgeyBIdHRwY2FsbFNlcnZpY2UgfSBmcm9tICcuLi9odHRwY29uZmlndXJhdGlvbi9odHRwY2FsbC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSB9IGZyb20gJy4uL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5cclxuaW1wb3J0IHsgSVJlc291cmNlIH0gZnJvbSAnLi4vLi4vbW9kZWxzL2dyaWQvZ3JpZC5tb2RlbCc7XHJcbmltcG9ydCB7IElSZXF1ZXN0LCBJUmVzcG9uc2UsIEVNZXRob2QgfSBmcm9tICcuLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuaW1wb3J0IHsgTGlzdCB9IGZyb20gJ2ltbXV0YWJsZSc7XHJcblxyXG5cclxuQEluamVjdGFibGUoe1xyXG4gIHByb3ZpZGVkSW46ICdyb290J1xyXG59KVxyXG5leHBvcnQgY2xhc3MgR3JpZFNlcnZpY2Uge1xyXG4gIHByaXZhdGUgZ3JpZFJlcXVlc3RFdmVudCA9IG5ldyBTdWJqZWN0PGFueT4oKTtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSB1eGFwaWNhbGw6IEh0dHBjYWxsU2VydmljZSwgcHJpdmF0ZSBjb25maWd1cmF0aW9uOiBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlKSB7IH1cclxuXHJcblxyXG5cclxuICBnZXRTdGF0ZShncmlkUmVxdWVzdDogSVJlcXVlc3QpOiBPYnNlcnZhYmxlPHN0cmluZz4ge1xyXG4gICAgcmV0dXJuIHRoaXMudXhhcGljYWxsLmdldChncmlkUmVxdWVzdC51cmwsIGdyaWRSZXF1ZXN0LnBhcmFtcyk7XHJcbiAgfVxyXG5cclxuICBnZXREYXRhKGdyaWRSZXF1ZXN0OiBJUmVxdWVzdCwgcGFyYW1zOiBIdHRwUGFyYW1zKTogT2JzZXJ2YWJsZTxJUmVzcG9uc2U+IHtcclxuICAgIGNvbnN0IHVybCA9IGdyaWRSZXF1ZXN0LnVybDtcclxuICAgIHN3aXRjaCAoZ3JpZFJlcXVlc3QubWV0aG9kdHlwZSkge1xyXG4gICAgICBjYXNlIEVNZXRob2QuR0VUOlxyXG4gICAgICAgIHJldHVybiB0aGlzLnV4YXBpY2FsbC5nZXQodXJsLCBwYXJhbXMpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEVNZXRob2QuUE9TVDpcclxuICAgICAgICByZXR1cm4gdGhpcy51eGFwaWNhbGwucG9zdCh1cmwsIGdyaWRSZXF1ZXN0LmJvZHksIHBhcmFtcyk7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgcmV0dXJuIHRoaXMudXhhcGljYWxsLmdldCh1cmwsIHBhcmFtcyk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBnZXRSZXNvdXJjZShncmlkUmVxdWVzdDogSVJlcXVlc3QpOiBPYnNlcnZhYmxlPElSZXNvdXJjZT4ge1xyXG4gICAgY29uc3QgdXJsID0gZ3JpZFJlcXVlc3QudXJsO1xyXG4gICAgc3dpdGNoIChncmlkUmVxdWVzdC5tZXRob2R0eXBlKSB7XHJcbiAgICAgIGNhc2UgRU1ldGhvZC5HRVQ6XHJcbiAgICAgICAgcmV0dXJuIHRoaXMudXhhcGljYWxsLmdldCh1cmwsIGdyaWRSZXF1ZXN0LnBhcmFtcyk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgRU1ldGhvZC5QT1NUOlxyXG4gICAgICAgIHJldHVybiB0aGlzLnV4YXBpY2FsbC5wb3N0KHVybCwgZ3JpZFJlcXVlc3QuYm9keSwgZ3JpZFJlcXVlc3QucGFyYW1zKTtcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICByZXR1cm4gdGhpcy51eGFwaWNhbGwuZ2V0KHVybCwgZ3JpZFJlcXVlc3QucGFyYW1zKTtcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHNhdmVTdGF0ZShncmlkU3RhdGU6IGFueSwgZ3JpZElkOiBzdHJpbmcpOiBPYnNlcnZhYmxlPGFueT4ge1xyXG4gICAgY29uc3QgY29sZGVmID0geyBjb2x1bW5zOiB7fSB9O1xyXG4gICAgY29sZGVmLmNvbHVtbnMgPSBncmlkU3RhdGU7XHJcbiAgICBjb25zdCB1cmwgPSAnL1Jpc2ttYXN0ZXJBUEkvY29tbW9uZ3JpZC9ncmlkU3RhdGVzP2dsb2JhbD1mYWxzZSZncmlkSWQ9JyArIGdyaWRJZDtcclxuICAgIHJldHVybiB0aGlzLnV4YXBpY2FsbC5wb3N0KHVybCwgY29sZGVmKTtcclxuICB9XHJcblxyXG4gIHJlc3RvcmVTdGF0ZShncmlkSWQ6IHN0cmluZyk6IE9ic2VydmFibGU8YW55PiB7XHJcbiAgICBjb25zdCB1cmwgPSAnL1Jpc2ttYXN0ZXJBUEkvY29tbW9uZ3JpZC9ncmlkU3RhdGVzLycgKyBncmlkSWQgKyAnL3Jlc3RvcmUnO1xyXG4gICAgcmV0dXJuIHRoaXMudXhhcGljYWxsLmdldCh1cmwpO1xyXG5cclxuICB9XHJcblxyXG59XHJcbiJdfQ==