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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZ3JpZC5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vYXNzdXJlY2xhaW1zLWNvbW1vbi8iLCJzb3VyY2VzIjpbImxpYi9zZXJ2aWNlcy9ncmlkL2dyaWQuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUNBLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDM0MsT0FBTyxFQUFFLE9BQU8sRUFBYyxNQUFNLE1BQU0sQ0FBQztBQUUzQyxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sdUNBQXVDLENBQUM7QUFDeEUsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0sdUNBQXVDLENBQUM7QUFHbEYsT0FBTyxFQUF1QixPQUFPLEVBQUUsTUFBTSwwQ0FBMEMsQ0FBQzs7OztBQUl4RjtJQU1FLHFCQUFvQixTQUEwQixFQUFVLGFBQXdDO1FBQTVFLGNBQVMsR0FBVCxTQUFTLENBQWlCO1FBQVUsa0JBQWEsR0FBYixhQUFhLENBQTJCO1FBRnhGLHFCQUFnQixHQUFHLElBQUksT0FBTyxFQUFPLENBQUM7SUFFc0QsQ0FBQzs7Ozs7SUFJckcsOEJBQVE7Ozs7SUFBUixVQUFTLFdBQXFCO1FBQzVCLE9BQU8sSUFBSSxDQUFDLFNBQVMsQ0FBQyxHQUFHLENBQUMsV0FBVyxDQUFDLEdBQUcsRUFBRSxXQUFXLENBQUMsTUFBTSxDQUFDLENBQUM7SUFDakUsQ0FBQzs7Ozs7O0lBRUQsNkJBQU87Ozs7O0lBQVAsVUFBUSxXQUFxQixFQUFFLE1BQWtCOztZQUN6QyxHQUFHLEdBQUcsV0FBVyxDQUFDLEdBQUc7UUFDM0IsUUFBUSxXQUFXLENBQUMsVUFBVSxFQUFFO1lBQzlCLEtBQUssT0FBTyxDQUFDLEdBQUc7Z0JBQ2QsT0FBTyxJQUFJLENBQUMsU0FBUyxDQUFDLEdBQUcsQ0FBQyxHQUFHLEVBQUUsTUFBTSxDQUFDLENBQUM7Z0JBQ3ZDLE1BQU07WUFDUixLQUFLLE9BQU8sQ0FBQyxJQUFJO2dCQUNmLE9BQU8sSUFBSSxDQUFDLFNBQVMsQ0FBQyxJQUFJLENBQUMsR0FBRyxFQUFFLFdBQVcsQ0FBQyxJQUFJLEVBQUUsTUFBTSxDQUFDLENBQUM7WUFDNUQ7Z0JBQ0UsT0FBTyxJQUFJLENBQUMsU0FBUyxDQUFDLEdBQUcsQ0FBQyxHQUFHLEVBQUUsTUFBTSxDQUFDLENBQUM7Z0JBQ3ZDLE1BQU07U0FDVDtJQUNILENBQUM7Ozs7O0lBRUQsaUNBQVc7Ozs7SUFBWCxVQUFZLFdBQXFCOztZQUN6QixHQUFHLEdBQUcsV0FBVyxDQUFDLEdBQUc7UUFDM0IsUUFBUSxXQUFXLENBQUMsVUFBVSxFQUFFO1lBQzlCLEtBQUssT0FBTyxDQUFDLEdBQUc7Z0JBQ2QsT0FBTyxJQUFJLENBQUMsU0FBUyxDQUFDLEdBQUcsQ0FBQyxHQUFHLEVBQUUsV0FBVyxDQUFDLE1BQU0sQ0FBQyxDQUFDO2dCQUNuRCxNQUFNO1lBQ1IsS0FBSyxPQUFPLENBQUMsSUFBSTtnQkFDZixPQUFPLElBQUksQ0FBQyxTQUFTLENBQUMsSUFBSSxDQUFDLEdBQUcsRUFBRSxXQUFXLENBQUMsSUFBSSxFQUFFLFdBQVcsQ0FBQyxNQUFNLENBQUMsQ0FBQztZQUN4RTtnQkFDRSxPQUFPLElBQUksQ0FBQyxTQUFTLENBQUMsR0FBRyxDQUFDLEdBQUcsRUFBRSxXQUFXLENBQUMsTUFBTSxDQUFDLENBQUM7Z0JBQ25ELE1BQU07U0FDVDtJQUNILENBQUM7Ozs7OztJQUVELCtCQUFTOzs7OztJQUFULFVBQVUsU0FBYyxFQUFFLE1BQWM7O1lBQ2hDLE1BQU0sR0FBRyxFQUFFLE9BQU8sRUFBRSxFQUFFLEVBQUU7UUFDOUIsTUFBTSxDQUFDLE9BQU8sR0FBRyxTQUFTLENBQUM7O1lBQ3JCLEdBQUcsR0FBRywyREFBMkQsR0FBRyxNQUFNO1FBQ2hGLE9BQU8sSUFBSSxDQUFDLFNBQVMsQ0FBQyxJQUFJLENBQUMsR0FBRyxFQUFFLE1BQU0sQ0FBQyxDQUFDO0lBQzFDLENBQUM7Ozs7O0lBRUQsa0NBQVk7Ozs7SUFBWixVQUFhLE1BQWM7O1lBQ25CLEdBQUcsR0FBRyx1Q0FBdUMsR0FBRyxNQUFNLEdBQUcsVUFBVTtRQUN6RSxPQUFPLElBQUksQ0FBQyxTQUFTLENBQUMsR0FBRyxDQUFDLEdBQUcsQ0FBQyxDQUFDO0lBRWpDLENBQUM7O2dCQXJERixVQUFVLFNBQUM7b0JBQ1YsVUFBVSxFQUFFLE1BQU07aUJBQ25COzs7O2dCQVZRLGVBQWU7Z0JBQ2YseUJBQXlCOzs7c0JBTGxDO0NBbUVDLEFBdkRELElBdURDO1NBcERZLFdBQVc7Ozs7OztJQUN0Qix1Q0FBOEM7Ozs7O0lBRWxDLGdDQUFrQzs7Ozs7SUFBRSxvQ0FBZ0QiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBIdHRwUGFyYW1zIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBJbmplY3RhYmxlIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IFN1YmplY3QsIE9ic2VydmFibGUgfSBmcm9tICdyeGpzJztcclxuXHJcbmltcG9ydCB7IEh0dHBjYWxsU2VydmljZSB9IGZyb20gJy4uL2h0dHBjb25maWd1cmF0aW9uL2h0dHBjYWxsLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi4vc3RhcnR1cC9jb25maWd1cmF0aW9uc2V0dXAuc2VydmljZSc7XHJcblxyXG5pbXBvcnQgeyBJUmVzb3VyY2UgfSBmcm9tICcuLi8uLi9tb2RlbHMvZ3JpZC9ncmlkLm1vZGVsJztcclxuaW1wb3J0IHsgSVJlcXVlc3QsIElSZXNwb25zZSwgRU1ldGhvZCB9IGZyb20gJy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBMaXN0IH0gZnJvbSAnaW1tdXRhYmxlJztcclxuXHJcblxyXG5ASW5qZWN0YWJsZSh7XHJcbiAgcHJvdmlkZWRJbjogJ3Jvb3QnXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBHcmlkU2VydmljZSB7XHJcbiAgcHJpdmF0ZSBncmlkUmVxdWVzdEV2ZW50ID0gbmV3IFN1YmplY3Q8YW55PigpO1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIHV4YXBpY2FsbDogSHR0cGNhbGxTZXJ2aWNlLCBwcml2YXRlIGNvbmZpZ3VyYXRpb246IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UpIHsgfVxyXG5cclxuXHJcblxyXG4gIGdldFN0YXRlKGdyaWRSZXF1ZXN0OiBJUmVxdWVzdCk6IE9ic2VydmFibGU8c3RyaW5nPiB7XHJcbiAgICByZXR1cm4gdGhpcy51eGFwaWNhbGwuZ2V0KGdyaWRSZXF1ZXN0LnVybCwgZ3JpZFJlcXVlc3QucGFyYW1zKTtcclxuICB9XHJcblxyXG4gIGdldERhdGEoZ3JpZFJlcXVlc3Q6IElSZXF1ZXN0LCBwYXJhbXM6IEh0dHBQYXJhbXMpOiBPYnNlcnZhYmxlPElSZXNwb25zZT4ge1xyXG4gICAgY29uc3QgdXJsID0gZ3JpZFJlcXVlc3QudXJsO1xyXG4gICAgc3dpdGNoIChncmlkUmVxdWVzdC5tZXRob2R0eXBlKSB7XHJcbiAgICAgIGNhc2UgRU1ldGhvZC5HRVQ6XHJcbiAgICAgICAgcmV0dXJuIHRoaXMudXhhcGljYWxsLmdldCh1cmwsIHBhcmFtcyk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgRU1ldGhvZC5QT1NUOlxyXG4gICAgICAgIHJldHVybiB0aGlzLnV4YXBpY2FsbC5wb3N0KHVybCwgZ3JpZFJlcXVlc3QuYm9keSwgcGFyYW1zKTtcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICByZXR1cm4gdGhpcy51eGFwaWNhbGwuZ2V0KHVybCwgcGFyYW1zKTtcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGdldFJlc291cmNlKGdyaWRSZXF1ZXN0OiBJUmVxdWVzdCk6IE9ic2VydmFibGU8SVJlc291cmNlPiB7XHJcbiAgICBjb25zdCB1cmwgPSBncmlkUmVxdWVzdC51cmw7XHJcbiAgICBzd2l0Y2ggKGdyaWRSZXF1ZXN0Lm1ldGhvZHR5cGUpIHtcclxuICAgICAgY2FzZSBFTWV0aG9kLkdFVDpcclxuICAgICAgICByZXR1cm4gdGhpcy51eGFwaWNhbGwuZ2V0KHVybCwgZ3JpZFJlcXVlc3QucGFyYW1zKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBFTWV0aG9kLlBPU1Q6XHJcbiAgICAgICAgcmV0dXJuIHRoaXMudXhhcGljYWxsLnBvc3QodXJsLCBncmlkUmVxdWVzdC5ib2R5LCBncmlkUmVxdWVzdC5wYXJhbXMpO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIHJldHVybiB0aGlzLnV4YXBpY2FsbC5nZXQodXJsLCBncmlkUmVxdWVzdC5wYXJhbXMpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgc2F2ZVN0YXRlKGdyaWRTdGF0ZTogYW55LCBncmlkSWQ6IHN0cmluZyk6IE9ic2VydmFibGU8YW55PiB7XHJcbiAgICBjb25zdCBjb2xkZWYgPSB7IGNvbHVtbnM6IHt9IH07XHJcbiAgICBjb2xkZWYuY29sdW1ucyA9IGdyaWRTdGF0ZTtcclxuICAgIGNvbnN0IHVybCA9ICcvUmlza21hc3RlckFQSS9jb21tb25ncmlkL2dyaWRTdGF0ZXM/Z2xvYmFsPWZhbHNlJmdyaWRJZD0nICsgZ3JpZElkO1xyXG4gICAgcmV0dXJuIHRoaXMudXhhcGljYWxsLnBvc3QodXJsLCBjb2xkZWYpO1xyXG4gIH1cclxuXHJcbiAgcmVzdG9yZVN0YXRlKGdyaWRJZDogc3RyaW5nKTogT2JzZXJ2YWJsZTxhbnk+IHtcclxuICAgIGNvbnN0IHVybCA9ICcvUmlza21hc3RlckFQSS9jb21tb25ncmlkL2dyaWRTdGF0ZXMvJyArIGdyaWRJZCArICcvcmVzdG9yZSc7XHJcbiAgICByZXR1cm4gdGhpcy51eGFwaWNhbGwuZ2V0KHVybCk7XHJcblxyXG4gIH1cclxuXHJcbn1cclxuIl19