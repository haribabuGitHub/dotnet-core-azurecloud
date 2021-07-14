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
export class GridService {
    /**
     * @param {?} uxapicall
     * @param {?} configuration
     */
    constructor(uxapicall, configuration) {
        this.uxapicall = uxapicall;
        this.configuration = configuration;
        this.gridRequestEvent = new Subject();
    }
    /**
     * @param {?} gridRequest
     * @return {?}
     */
    getState(gridRequest) {
        return this.uxapicall.get(gridRequest.url, gridRequest.params);
    }
    /**
     * @param {?} gridRequest
     * @param {?} params
     * @param {?=} headers
     * @return {?}
     */
    getData(gridRequest, params, headers) {
        /** @type {?} */
        const url = gridRequest.url;
        switch (gridRequest.methodtype) {
            case EMethod.GET:
                if (headers != null) {
                    return this.uxapicall.getWithHeaders(url, { headers, params });
                }
                else {
                    return this.uxapicall.get(url, params);
                }
                break;
            case EMethod.POST:
                if (headers != null) {
                    return this.uxapicall.postWithHeaders(url, gridRequest.body, { headers, params });
                }
                else {
                    return this.uxapicall.post(url, gridRequest.body, params);
                }
            default:
                return this.uxapicall.get(url, params);
                break;
        }
    }
    /**
     * @param {?} gridRequest
     * @return {?}
     */
    getResource(gridRequest) {
        /** @type {?} */
        const url = gridRequest.url;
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
    }
    /**
     * @param {?} gridState
     * @param {?} gridId
     * @return {?}
     */
    saveState(gridState, gridId) {
        /** @type {?} */
        const coldef = { columns: {} };
        coldef.columns = gridState;
        /** @type {?} */
        const url = '/commongrid/gridStates?global=false&gridId=' + gridId;
        return this.uxapicall.post(url, coldef);
    }
    /**
     * @param {?} gridId
     * @return {?}
     */
    restoreState(gridId) {
        /** @type {?} */
        const url = '/commongrid/gridStates/' + gridId + '/restore';
        return this.uxapicall.get(url);
    }
}
GridService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
/** @nocollapse */
GridService.ctorParameters = () => [
    { type: HttpcallService },
    { type: ConfigurationsetupService }
];
/** @nocollapse */ GridService.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function GridService_Factory() { return new GridService(i0.ɵɵinject(i1.HttpcallService), i0.ɵɵinject(i2.ConfigurationsetupService)); }, token: GridService, providedIn: "root" });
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZ3JpZC5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvc2VydmljZXMvZ3JpZC9ncmlkLnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFDQSxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQzNDLE9BQU8sRUFBRSxPQUFPLEVBQWMsTUFBTSxNQUFNLENBQUM7QUFFM0MsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLHVDQUF1QyxDQUFDO0FBQ3hFLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLHVDQUF1QyxDQUFDO0FBR2xGLE9BQU8sRUFBdUIsT0FBTyxFQUFFLE1BQU0sMENBQTBDLENBQUM7Ozs7QUFPeEYsTUFBTSxPQUFPLFdBQVc7Ozs7O0lBR3RCLFlBQW9CLFNBQTBCLEVBQVUsYUFBd0M7UUFBNUUsY0FBUyxHQUFULFNBQVMsQ0FBaUI7UUFBVSxrQkFBYSxHQUFiLGFBQWEsQ0FBMkI7UUFGeEYscUJBQWdCLEdBQUcsSUFBSSxPQUFPLEVBQU8sQ0FBQztJQUVzRCxDQUFDOzs7OztJQUlyRyxRQUFRLENBQUMsV0FBcUI7UUFDNUIsT0FBTyxJQUFJLENBQUMsU0FBUyxDQUFDLEdBQUcsQ0FBQyxXQUFXLENBQUMsR0FBRyxFQUFFLFdBQVcsQ0FBQyxNQUFNLENBQUMsQ0FBQztJQUNqRSxDQUFDOzs7Ozs7O0lBRUQsT0FBTyxDQUFDLFdBQXFCLEVBQUUsTUFBa0IsRUFBRSxPQUFxQjs7Y0FDaEUsR0FBRyxHQUFHLFdBQVcsQ0FBQyxHQUFHO1FBQzNCLFFBQVEsV0FBVyxDQUFDLFVBQVUsRUFBRTtZQUM5QixLQUFLLE9BQU8sQ0FBQyxHQUFHO2dCQUNkLElBQUksT0FBTyxJQUFJLElBQUksRUFBRTtvQkFDbkIsT0FBTyxJQUFJLENBQUMsU0FBUyxDQUFDLGNBQWMsQ0FBQyxHQUFHLEVBQUUsRUFBRSxPQUFPLEVBQUUsTUFBTSxFQUFFLENBQUMsQ0FBQztpQkFDaEU7cUJBQ0k7b0JBQ0gsT0FBTyxJQUFJLENBQUMsU0FBUyxDQUFDLEdBQUcsQ0FBQyxHQUFHLEVBQUUsTUFBTSxDQUFDLENBQUM7aUJBQ3hDO2dCQUNELE1BQU07WUFDUixLQUFLLE9BQU8sQ0FBQyxJQUFJO2dCQUNmLElBQUksT0FBTyxJQUFJLElBQUksRUFBRTtvQkFDbkIsT0FBTyxJQUFJLENBQUMsU0FBUyxDQUFDLGVBQWUsQ0FBQyxHQUFHLEVBQUUsV0FBVyxDQUFDLElBQUksRUFBRSxFQUFFLE9BQU8sRUFBRSxNQUFNLEVBQUUsQ0FBQyxDQUFDO2lCQUNuRjtxQkFDSTtvQkFDSCxPQUFPLElBQUksQ0FBQyxTQUFTLENBQUMsSUFBSSxDQUFDLEdBQUcsRUFBRSxXQUFXLENBQUMsSUFBSSxFQUFFLE1BQU0sQ0FBQyxDQUFDO2lCQUMzRDtZQUNIO2dCQUNFLE9BQU8sSUFBSSxDQUFDLFNBQVMsQ0FBQyxHQUFHLENBQUMsR0FBRyxFQUFFLE1BQU0sQ0FBQyxDQUFDO2dCQUN2QyxNQUFNO1NBQ1Q7SUFDSCxDQUFDOzs7OztJQUVELFdBQVcsQ0FBQyxXQUFxQjs7Y0FDekIsR0FBRyxHQUFHLFdBQVcsQ0FBQyxHQUFHO1FBQzNCLFFBQVEsV0FBVyxDQUFDLFVBQVUsRUFBRTtZQUM5QixLQUFLLE9BQU8sQ0FBQyxHQUFHO2dCQUNkLE9BQU8sSUFBSSxDQUFDLFNBQVMsQ0FBQyxHQUFHLENBQUMsR0FBRyxFQUFFLFdBQVcsQ0FBQyxNQUFNLENBQUMsQ0FBQztnQkFDbkQsTUFBTTtZQUNSLEtBQUssT0FBTyxDQUFDLElBQUk7Z0JBQ2YsT0FBTyxJQUFJLENBQUMsU0FBUyxDQUFDLElBQUksQ0FBQyxHQUFHLEVBQUUsV0FBVyxDQUFDLElBQUksRUFBRSxXQUFXLENBQUMsTUFBTSxDQUFDLENBQUM7WUFDeEU7Z0JBQ0UsT0FBTyxJQUFJLENBQUMsU0FBUyxDQUFDLEdBQUcsQ0FBQyxHQUFHLEVBQUUsV0FBVyxDQUFDLE1BQU0sQ0FBQyxDQUFDO2dCQUNuRCxNQUFNO1NBQ1Q7SUFDSCxDQUFDOzs7Ozs7SUFFRCxTQUFTLENBQUMsU0FBYyxFQUFFLE1BQWM7O2NBQ2hDLE1BQU0sR0FBRyxFQUFFLE9BQU8sRUFBRSxFQUFFLEVBQUU7UUFDOUIsTUFBTSxDQUFDLE9BQU8sR0FBRyxTQUFTLENBQUM7O2NBQ3JCLEdBQUcsR0FBRyw2Q0FBNkMsR0FBRyxNQUFNO1FBQ2xFLE9BQU8sSUFBSSxDQUFDLFNBQVMsQ0FBQyxJQUFJLENBQUMsR0FBRyxFQUFFLE1BQU0sQ0FBQyxDQUFDO0lBQzFDLENBQUM7Ozs7O0lBRUQsWUFBWSxDQUFDLE1BQWM7O2NBQ25CLEdBQUcsR0FBRyx5QkFBeUIsR0FBRyxNQUFNLEdBQUcsVUFBVTtRQUMzRCxPQUFPLElBQUksQ0FBQyxTQUFTLENBQUMsR0FBRyxDQUFDLEdBQUcsQ0FBQyxDQUFDO0lBRWpDLENBQUM7OztZQS9ERixVQUFVLFNBQUM7Z0JBQ1YsVUFBVSxFQUFFLE1BQU07YUFDbkI7Ozs7WUFWUSxlQUFlO1lBQ2YseUJBQXlCOzs7Ozs7OztJQVdoQyx1Q0FBOEM7Ozs7O0lBRWxDLGdDQUFrQzs7Ozs7SUFBRSxvQ0FBZ0QiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBIdHRwUGFyYW1zLCBIdHRwSGVhZGVycyB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbi9odHRwJztcclxuaW1wb3J0IHsgSW5qZWN0YWJsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBTdWJqZWN0LCBPYnNlcnZhYmxlIH0gZnJvbSAncnhqcyc7XHJcblxyXG5pbXBvcnQgeyBIdHRwY2FsbFNlcnZpY2UgfSBmcm9tICcuLi9odHRwY29uZmlndXJhdGlvbi9odHRwY2FsbC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSB9IGZyb20gJy4uL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5cclxuaW1wb3J0IHsgSVJlc291cmNlIH0gZnJvbSAnLi4vLi4vbW9kZWxzL2dyaWQvZ3JpZC5tb2RlbCc7XHJcbmltcG9ydCB7IElSZXF1ZXN0LCBJUmVzcG9uc2UsIEVNZXRob2QgfSBmcm9tICcuLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuaW1wb3J0IHsgTGlzdCB9IGZyb20gJ2ltbXV0YWJsZSc7XHJcblxyXG5cclxuQEluamVjdGFibGUoe1xyXG4gIHByb3ZpZGVkSW46ICdyb290J1xyXG59KVxyXG5leHBvcnQgY2xhc3MgR3JpZFNlcnZpY2Uge1xyXG4gIHByaXZhdGUgZ3JpZFJlcXVlc3RFdmVudCA9IG5ldyBTdWJqZWN0PGFueT4oKTtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSB1eGFwaWNhbGw6IEh0dHBjYWxsU2VydmljZSwgcHJpdmF0ZSBjb25maWd1cmF0aW9uOiBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlKSB7IH1cclxuXHJcblxyXG5cclxuICBnZXRTdGF0ZShncmlkUmVxdWVzdDogSVJlcXVlc3QpOiBPYnNlcnZhYmxlPHN0cmluZz4ge1xyXG4gICAgcmV0dXJuIHRoaXMudXhhcGljYWxsLmdldChncmlkUmVxdWVzdC51cmwsIGdyaWRSZXF1ZXN0LnBhcmFtcyk7XHJcbiAgfVxyXG5cclxuICBnZXREYXRhKGdyaWRSZXF1ZXN0OiBJUmVxdWVzdCwgcGFyYW1zOiBIdHRwUGFyYW1zLCBoZWFkZXJzPzogSHR0cEhlYWRlcnMpOiBPYnNlcnZhYmxlPElSZXNwb25zZT4ge1xyXG4gICAgY29uc3QgdXJsID0gZ3JpZFJlcXVlc3QudXJsO1xyXG4gICAgc3dpdGNoIChncmlkUmVxdWVzdC5tZXRob2R0eXBlKSB7XHJcbiAgICAgIGNhc2UgRU1ldGhvZC5HRVQ6XHJcbiAgICAgICAgaWYgKGhlYWRlcnMgIT0gbnVsbCkge1xyXG4gICAgICAgICAgcmV0dXJuIHRoaXMudXhhcGljYWxsLmdldFdpdGhIZWFkZXJzKHVybCwgeyBoZWFkZXJzLCBwYXJhbXMgfSk7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGVsc2Uge1xyXG4gICAgICAgICAgcmV0dXJuIHRoaXMudXhhcGljYWxsLmdldCh1cmwsIHBhcmFtcyk7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEVNZXRob2QuUE9TVDpcclxuICAgICAgICBpZiAoaGVhZGVycyAhPSBudWxsKSB7XHJcbiAgICAgICAgICByZXR1cm4gdGhpcy51eGFwaWNhbGwucG9zdFdpdGhIZWFkZXJzKHVybCwgZ3JpZFJlcXVlc3QuYm9keSwgeyBoZWFkZXJzLCBwYXJhbXMgfSk7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGVsc2Uge1xyXG4gICAgICAgICAgcmV0dXJuIHRoaXMudXhhcGljYWxsLnBvc3QodXJsLCBncmlkUmVxdWVzdC5ib2R5LCBwYXJhbXMpO1xyXG4gICAgICAgIH1cclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICByZXR1cm4gdGhpcy51eGFwaWNhbGwuZ2V0KHVybCwgcGFyYW1zKTtcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGdldFJlc291cmNlKGdyaWRSZXF1ZXN0OiBJUmVxdWVzdCk6IE9ic2VydmFibGU8SVJlc291cmNlPiB7XHJcbiAgICBjb25zdCB1cmwgPSBncmlkUmVxdWVzdC51cmw7XHJcbiAgICBzd2l0Y2ggKGdyaWRSZXF1ZXN0Lm1ldGhvZHR5cGUpIHtcclxuICAgICAgY2FzZSBFTWV0aG9kLkdFVDpcclxuICAgICAgICByZXR1cm4gdGhpcy51eGFwaWNhbGwuZ2V0KHVybCwgZ3JpZFJlcXVlc3QucGFyYW1zKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBFTWV0aG9kLlBPU1Q6XHJcbiAgICAgICAgcmV0dXJuIHRoaXMudXhhcGljYWxsLnBvc3QodXJsLCBncmlkUmVxdWVzdC5ib2R5LCBncmlkUmVxdWVzdC5wYXJhbXMpO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIHJldHVybiB0aGlzLnV4YXBpY2FsbC5nZXQodXJsLCBncmlkUmVxdWVzdC5wYXJhbXMpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgc2F2ZVN0YXRlKGdyaWRTdGF0ZTogYW55LCBncmlkSWQ6IHN0cmluZyk6IE9ic2VydmFibGU8YW55PiB7XHJcbiAgICBjb25zdCBjb2xkZWYgPSB7IGNvbHVtbnM6IHt9IH07XHJcbiAgICBjb2xkZWYuY29sdW1ucyA9IGdyaWRTdGF0ZTtcclxuICAgIGNvbnN0IHVybCA9ICcvY29tbW9uZ3JpZC9ncmlkU3RhdGVzP2dsb2JhbD1mYWxzZSZncmlkSWQ9JyArIGdyaWRJZDtcclxuICAgIHJldHVybiB0aGlzLnV4YXBpY2FsbC5wb3N0KHVybCwgY29sZGVmKTtcclxuICB9XHJcblxyXG4gIHJlc3RvcmVTdGF0ZShncmlkSWQ6IHN0cmluZyk6IE9ic2VydmFibGU8YW55PiB7XHJcbiAgICBjb25zdCB1cmwgPSAnL2NvbW1vbmdyaWQvZ3JpZFN0YXRlcy8nICsgZ3JpZElkICsgJy9yZXN0b3JlJztcclxuICAgIHJldHVybiB0aGlzLnV4YXBpY2FsbC5nZXQodXJsKTtcclxuXHJcbiAgfVxyXG5cclxufVxyXG4iXX0=