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
     * @return {?}
     */
    getData(gridRequest, params) {
        /** @type {?} */
        const url = gridRequest.url;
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
        const url = '/RiskmasterAPI/commongrid/gridStates?global=false&gridId=' + gridId;
        return this.uxapicall.post(url, coldef);
    }
    /**
     * @param {?} gridId
     * @return {?}
     */
    restoreState(gridId) {
        /** @type {?} */
        const url = '/RiskmasterAPI/commongrid/gridStates/' + gridId + '/restore';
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZ3JpZC5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vYXNzdXJlY2xhaW1zLWNvbW1vbi8iLCJzb3VyY2VzIjpbImxpYi9zZXJ2aWNlcy9ncmlkL2dyaWQuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUNBLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDM0MsT0FBTyxFQUFFLE9BQU8sRUFBYyxNQUFNLE1BQU0sQ0FBQztBQUUzQyxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sdUNBQXVDLENBQUM7QUFDeEUsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0sdUNBQXVDLENBQUM7QUFHbEYsT0FBTyxFQUF1QixPQUFPLEVBQUUsTUFBTSwwQ0FBMEMsQ0FBQzs7OztBQU94RixNQUFNLE9BQU8sV0FBVzs7Ozs7SUFHdEIsWUFBb0IsU0FBMEIsRUFBVSxhQUF3QztRQUE1RSxjQUFTLEdBQVQsU0FBUyxDQUFpQjtRQUFVLGtCQUFhLEdBQWIsYUFBYSxDQUEyQjtRQUZ4RixxQkFBZ0IsR0FBRyxJQUFJLE9BQU8sRUFBTyxDQUFDO0lBRXNELENBQUM7Ozs7O0lBSXJHLFFBQVEsQ0FBQyxXQUFxQjtRQUM1QixPQUFPLElBQUksQ0FBQyxTQUFTLENBQUMsR0FBRyxDQUFDLFdBQVcsQ0FBQyxHQUFHLEVBQUUsV0FBVyxDQUFDLE1BQU0sQ0FBQyxDQUFDO0lBQ2pFLENBQUM7Ozs7OztJQUVELE9BQU8sQ0FBQyxXQUFxQixFQUFFLE1BQWtCOztjQUN6QyxHQUFHLEdBQUcsV0FBVyxDQUFDLEdBQUc7UUFDM0IsUUFBUSxXQUFXLENBQUMsVUFBVSxFQUFFO1lBQzlCLEtBQUssT0FBTyxDQUFDLEdBQUc7Z0JBQ2QsT0FBTyxJQUFJLENBQUMsU0FBUyxDQUFDLEdBQUcsQ0FBQyxHQUFHLEVBQUUsTUFBTSxDQUFDLENBQUM7Z0JBQ3ZDLE1BQU07WUFDUixLQUFLLE9BQU8sQ0FBQyxJQUFJO2dCQUNmLE9BQU8sSUFBSSxDQUFDLFNBQVMsQ0FBQyxJQUFJLENBQUMsR0FBRyxFQUFFLFdBQVcsQ0FBQyxJQUFJLEVBQUUsTUFBTSxDQUFDLENBQUM7WUFDNUQ7Z0JBQ0UsT0FBTyxJQUFJLENBQUMsU0FBUyxDQUFDLEdBQUcsQ0FBQyxHQUFHLEVBQUUsTUFBTSxDQUFDLENBQUM7Z0JBQ3ZDLE1BQU07U0FDVDtJQUNILENBQUM7Ozs7O0lBRUQsV0FBVyxDQUFDLFdBQXFCOztjQUN6QixHQUFHLEdBQUcsV0FBVyxDQUFDLEdBQUc7UUFDM0IsUUFBUSxXQUFXLENBQUMsVUFBVSxFQUFFO1lBQzlCLEtBQUssT0FBTyxDQUFDLEdBQUc7Z0JBQ2QsT0FBTyxJQUFJLENBQUMsU0FBUyxDQUFDLEdBQUcsQ0FBQyxHQUFHLEVBQUUsV0FBVyxDQUFDLE1BQU0sQ0FBQyxDQUFDO2dCQUNuRCxNQUFNO1lBQ1IsS0FBSyxPQUFPLENBQUMsSUFBSTtnQkFDZixPQUFPLElBQUksQ0FBQyxTQUFTLENBQUMsSUFBSSxDQUFDLEdBQUcsRUFBRSxXQUFXLENBQUMsSUFBSSxFQUFFLFdBQVcsQ0FBQyxNQUFNLENBQUMsQ0FBQztZQUN4RTtnQkFDRSxPQUFPLElBQUksQ0FBQyxTQUFTLENBQUMsR0FBRyxDQUFDLEdBQUcsRUFBRSxXQUFXLENBQUMsTUFBTSxDQUFDLENBQUM7Z0JBQ25ELE1BQU07U0FDVDtJQUNILENBQUM7Ozs7OztJQUVELFNBQVMsQ0FBQyxTQUFjLEVBQUUsTUFBYzs7Y0FDaEMsTUFBTSxHQUFHLEVBQUUsT0FBTyxFQUFFLEVBQUUsRUFBRTtRQUM5QixNQUFNLENBQUMsT0FBTyxHQUFHLFNBQVMsQ0FBQzs7Y0FDckIsR0FBRyxHQUFHLDJEQUEyRCxHQUFHLE1BQU07UUFDaEYsT0FBTyxJQUFJLENBQUMsU0FBUyxDQUFDLElBQUksQ0FBQyxHQUFHLEVBQUUsTUFBTSxDQUFDLENBQUM7SUFDMUMsQ0FBQzs7Ozs7SUFFRCxZQUFZLENBQUMsTUFBYzs7Y0FDbkIsR0FBRyxHQUFHLHVDQUF1QyxHQUFHLE1BQU0sR0FBRyxVQUFVO1FBQ3pFLE9BQU8sSUFBSSxDQUFDLFNBQVMsQ0FBQyxHQUFHLENBQUMsR0FBRyxDQUFDLENBQUM7SUFFakMsQ0FBQzs7O1lBckRGLFVBQVUsU0FBQztnQkFDVixVQUFVLEVBQUUsTUFBTTthQUNuQjs7OztZQVZRLGVBQWU7WUFDZix5QkFBeUI7Ozs7Ozs7O0lBV2hDLHVDQUE4Qzs7Ozs7SUFFbEMsZ0NBQWtDOzs7OztJQUFFLG9DQUFnRCIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEh0dHBQYXJhbXMgfSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgU3ViamVjdCwgT2JzZXJ2YWJsZSB9IGZyb20gJ3J4anMnO1xyXG5cclxuaW1wb3J0IHsgSHR0cGNhbGxTZXJ2aWNlIH0gZnJvbSAnLi4vaHR0cGNvbmZpZ3VyYXRpb24vaHR0cGNhbGwuc2VydmljZSc7XHJcbmltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLi9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuXHJcbmltcG9ydCB7IElSZXNvdXJjZSB9IGZyb20gJy4uLy4uL21vZGVscy9ncmlkL2dyaWQubW9kZWwnO1xyXG5pbXBvcnQgeyBJUmVxdWVzdCwgSVJlc3BvbnNlLCBFTWV0aG9kIH0gZnJvbSAnLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IExpc3QgfSBmcm9tICdpbW11dGFibGUnO1xyXG5cclxuXHJcbkBJbmplY3RhYmxlKHtcclxuICBwcm92aWRlZEluOiAncm9vdCdcclxufSlcclxuZXhwb3J0IGNsYXNzIEdyaWRTZXJ2aWNlIHtcclxuICBwcml2YXRlIGdyaWRSZXF1ZXN0RXZlbnQgPSBuZXcgU3ViamVjdDxhbnk+KCk7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXhhcGljYWxsOiBIdHRwY2FsbFNlcnZpY2UsIHByaXZhdGUgY29uZmlndXJhdGlvbjogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSkgeyB9XHJcblxyXG5cclxuXHJcbiAgZ2V0U3RhdGUoZ3JpZFJlcXVlc3Q6IElSZXF1ZXN0KTogT2JzZXJ2YWJsZTxzdHJpbmc+IHtcclxuICAgIHJldHVybiB0aGlzLnV4YXBpY2FsbC5nZXQoZ3JpZFJlcXVlc3QudXJsLCBncmlkUmVxdWVzdC5wYXJhbXMpO1xyXG4gIH1cclxuXHJcbiAgZ2V0RGF0YShncmlkUmVxdWVzdDogSVJlcXVlc3QsIHBhcmFtczogSHR0cFBhcmFtcyk6IE9ic2VydmFibGU8SVJlc3BvbnNlPiB7XHJcbiAgICBjb25zdCB1cmwgPSBncmlkUmVxdWVzdC51cmw7XHJcbiAgICBzd2l0Y2ggKGdyaWRSZXF1ZXN0Lm1ldGhvZHR5cGUpIHtcclxuICAgICAgY2FzZSBFTWV0aG9kLkdFVDpcclxuICAgICAgICByZXR1cm4gdGhpcy51eGFwaWNhbGwuZ2V0KHVybCwgcGFyYW1zKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBFTWV0aG9kLlBPU1Q6XHJcbiAgICAgICAgcmV0dXJuIHRoaXMudXhhcGljYWxsLnBvc3QodXJsLCBncmlkUmVxdWVzdC5ib2R5LCBwYXJhbXMpO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIHJldHVybiB0aGlzLnV4YXBpY2FsbC5nZXQodXJsLCBwYXJhbXMpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZ2V0UmVzb3VyY2UoZ3JpZFJlcXVlc3Q6IElSZXF1ZXN0KTogT2JzZXJ2YWJsZTxJUmVzb3VyY2U+IHtcclxuICAgIGNvbnN0IHVybCA9IGdyaWRSZXF1ZXN0LnVybDtcclxuICAgIHN3aXRjaCAoZ3JpZFJlcXVlc3QubWV0aG9kdHlwZSkge1xyXG4gICAgICBjYXNlIEVNZXRob2QuR0VUOlxyXG4gICAgICAgIHJldHVybiB0aGlzLnV4YXBpY2FsbC5nZXQodXJsLCBncmlkUmVxdWVzdC5wYXJhbXMpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEVNZXRob2QuUE9TVDpcclxuICAgICAgICByZXR1cm4gdGhpcy51eGFwaWNhbGwucG9zdCh1cmwsIGdyaWRSZXF1ZXN0LmJvZHksIGdyaWRSZXF1ZXN0LnBhcmFtcyk7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgcmV0dXJuIHRoaXMudXhhcGljYWxsLmdldCh1cmwsIGdyaWRSZXF1ZXN0LnBhcmFtcyk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBzYXZlU3RhdGUoZ3JpZFN0YXRlOiBhbnksIGdyaWRJZDogc3RyaW5nKTogT2JzZXJ2YWJsZTxhbnk+IHtcclxuICAgIGNvbnN0IGNvbGRlZiA9IHsgY29sdW1uczoge30gfTtcclxuICAgIGNvbGRlZi5jb2x1bW5zID0gZ3JpZFN0YXRlO1xyXG4gICAgY29uc3QgdXJsID0gJy9SaXNrbWFzdGVyQVBJL2NvbW1vbmdyaWQvZ3JpZFN0YXRlcz9nbG9iYWw9ZmFsc2UmZ3JpZElkPScgKyBncmlkSWQ7XHJcbiAgICByZXR1cm4gdGhpcy51eGFwaWNhbGwucG9zdCh1cmwsIGNvbGRlZik7XHJcbiAgfVxyXG5cclxuICByZXN0b3JlU3RhdGUoZ3JpZElkOiBzdHJpbmcpOiBPYnNlcnZhYmxlPGFueT4ge1xyXG4gICAgY29uc3QgdXJsID0gJy9SaXNrbWFzdGVyQVBJL2NvbW1vbmdyaWQvZ3JpZFN0YXRlcy8nICsgZ3JpZElkICsgJy9yZXN0b3JlJztcclxuICAgIHJldHVybiB0aGlzLnV4YXBpY2FsbC5nZXQodXJsKTtcclxuXHJcbiAgfVxyXG5cclxufVxyXG4iXX0=