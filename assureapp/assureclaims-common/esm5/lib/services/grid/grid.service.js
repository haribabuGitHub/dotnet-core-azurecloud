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
     * @return {?}
     */
    GridService.prototype.getData = /**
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZ3JpZC5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vYXNzdXJlY2xhaW1zLWNvbW1vbi8iLCJzb3VyY2VzIjpbImxpYi9zZXJ2aWNlcy9ncmlkL2dyaWQuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDM0MsT0FBTyxFQUFFLE9BQU8sRUFBYyxNQUFNLE1BQU0sQ0FBQztBQUUzQyxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sdUNBQXVDLENBQUM7QUFDeEUsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0sdUNBQXVDLENBQUM7QUFHbEYsT0FBTyxFQUF1QixPQUFPLEVBQUUsTUFBTSwwQ0FBMEMsQ0FBQzs7OztBQUl4RjtJQU1FLHFCQUFvQixTQUEwQixFQUFVLGFBQXdDO1FBQTVFLGNBQVMsR0FBVCxTQUFTLENBQWlCO1FBQVUsa0JBQWEsR0FBYixhQUFhLENBQTJCO1FBRnhGLHFCQUFnQixHQUFHLElBQUksT0FBTyxFQUFPLENBQUM7SUFFc0QsQ0FBQzs7Ozs7SUFJckcsOEJBQVE7Ozs7SUFBUixVQUFTLFdBQXFCO1FBQzVCLE9BQU8sSUFBSSxDQUFDLFNBQVMsQ0FBQyxHQUFHLENBQUMsV0FBVyxDQUFDLEdBQUcsRUFBRSxXQUFXLENBQUMsTUFBTSxDQUFDLENBQUM7SUFDakUsQ0FBQzs7Ozs7SUFFRCw2QkFBTzs7OztJQUFQLFVBQVEsV0FBcUI7O1lBQ3JCLEdBQUcsR0FBRyxXQUFXLENBQUMsR0FBRztRQUMzQixRQUFRLFdBQVcsQ0FBQyxVQUFVLEVBQUU7WUFDOUIsS0FBSyxPQUFPLENBQUMsR0FBRztnQkFDZCxPQUFPLElBQUksQ0FBQyxTQUFTLENBQUMsR0FBRyxDQUFDLEdBQUcsRUFBRSxXQUFXLENBQUMsTUFBTSxDQUFDLENBQUM7Z0JBQ25ELE1BQU07WUFDUixLQUFLLE9BQU8sQ0FBQyxJQUFJO2dCQUNmLE9BQU8sSUFBSSxDQUFDLFNBQVMsQ0FBQyxJQUFJLENBQUMsR0FBRyxFQUFFLFdBQVcsQ0FBQyxJQUFJLEVBQUUsV0FBVyxDQUFDLE1BQU0sQ0FBQyxDQUFDO1lBQ3hFO2dCQUNFLE9BQU8sSUFBSSxDQUFDLFNBQVMsQ0FBQyxHQUFHLENBQUMsR0FBRyxFQUFFLFdBQVcsQ0FBQyxNQUFNLENBQUMsQ0FBQztnQkFDbkQsTUFBTTtTQUNUO0lBQ0gsQ0FBQzs7Ozs7SUFFRCxpQ0FBVzs7OztJQUFYLFVBQVksV0FBcUI7O1lBQ3pCLEdBQUcsR0FBRyxXQUFXLENBQUMsR0FBRztRQUMzQixRQUFRLFdBQVcsQ0FBQyxVQUFVLEVBQUU7WUFDOUIsS0FBSyxPQUFPLENBQUMsR0FBRztnQkFDZCxPQUFPLElBQUksQ0FBQyxTQUFTLENBQUMsR0FBRyxDQUFDLEdBQUcsRUFBRSxXQUFXLENBQUMsTUFBTSxDQUFDLENBQUM7Z0JBQ25ELE1BQU07WUFDUixLQUFLLE9BQU8sQ0FBQyxJQUFJO2dCQUNmLE9BQU8sSUFBSSxDQUFDLFNBQVMsQ0FBQyxJQUFJLENBQUMsR0FBRyxFQUFFLFdBQVcsQ0FBQyxJQUFJLEVBQUUsV0FBVyxDQUFDLE1BQU0sQ0FBQyxDQUFDO1lBQ3hFO2dCQUNFLE9BQU8sSUFBSSxDQUFDLFNBQVMsQ0FBQyxHQUFHLENBQUMsR0FBRyxFQUFFLFdBQVcsQ0FBQyxNQUFNLENBQUMsQ0FBQztnQkFDbkQsTUFBTTtTQUNUO0lBQ0gsQ0FBQzs7Ozs7O0lBRUQsK0JBQVM7Ozs7O0lBQVQsVUFBVSxTQUFjLEVBQUUsTUFBYzs7WUFDaEMsTUFBTSxHQUFHLEVBQUUsT0FBTyxFQUFFLEVBQUUsRUFBRTtRQUM5QixNQUFNLENBQUMsT0FBTyxHQUFHLFNBQVMsQ0FBQzs7WUFDckIsR0FBRyxHQUFHLDJEQUEyRCxHQUFHLE1BQU07UUFDaEYsT0FBTyxJQUFJLENBQUMsU0FBUyxDQUFDLElBQUksQ0FBQyxHQUFHLEVBQUUsTUFBTSxDQUFDLENBQUM7SUFDMUMsQ0FBQzs7Ozs7SUFFRCxrQ0FBWTs7OztJQUFaLFVBQWEsTUFBYzs7WUFDbkIsR0FBRyxHQUFHLHVDQUF1QyxHQUFHLE1BQU0sR0FBRyxVQUFVO1FBQ3pFLE9BQU8sSUFBSSxDQUFDLFNBQVMsQ0FBQyxHQUFHLENBQUMsR0FBRyxDQUFDLENBQUM7SUFFakMsQ0FBQzs7Z0JBckRGLFVBQVUsU0FBQztvQkFDVixVQUFVLEVBQUUsTUFBTTtpQkFDbkI7Ozs7Z0JBVlEsZUFBZTtnQkFDZix5QkFBeUI7OztzQkFKbEM7Q0FrRUMsQUF2REQsSUF1REM7U0FwRFksV0FBVzs7Ozs7O0lBQ3RCLHVDQUE4Qzs7Ozs7SUFFbEMsZ0NBQWtDOzs7OztJQUFFLG9DQUFnRCIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgU3ViamVjdCwgT2JzZXJ2YWJsZSB9IGZyb20gJ3J4anMnO1xyXG5cclxuaW1wb3J0IHsgSHR0cGNhbGxTZXJ2aWNlIH0gZnJvbSAnLi4vaHR0cGNvbmZpZ3VyYXRpb24vaHR0cGNhbGwuc2VydmljZSc7XHJcbmltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLi9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuXHJcbmltcG9ydCB7IElSZXNvdXJjZSB9IGZyb20gJy4uLy4uL21vZGVscy9ncmlkL2dyaWQubW9kZWwnO1xyXG5pbXBvcnQgeyBJUmVxdWVzdCwgSVJlc3BvbnNlLCBFTWV0aG9kIH0gZnJvbSAnLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IExpc3QgfSBmcm9tICdpbW11dGFibGUnO1xyXG5cclxuXHJcbkBJbmplY3RhYmxlKHtcclxuICBwcm92aWRlZEluOiAncm9vdCdcclxufSlcclxuZXhwb3J0IGNsYXNzIEdyaWRTZXJ2aWNlIHtcclxuICBwcml2YXRlIGdyaWRSZXF1ZXN0RXZlbnQgPSBuZXcgU3ViamVjdDxhbnk+KCk7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXhhcGljYWxsOiBIdHRwY2FsbFNlcnZpY2UsIHByaXZhdGUgY29uZmlndXJhdGlvbjogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSkgeyB9XHJcblxyXG5cclxuXHJcbiAgZ2V0U3RhdGUoZ3JpZFJlcXVlc3Q6IElSZXF1ZXN0KTogT2JzZXJ2YWJsZTxzdHJpbmc+IHtcclxuICAgIHJldHVybiB0aGlzLnV4YXBpY2FsbC5nZXQoZ3JpZFJlcXVlc3QudXJsLCBncmlkUmVxdWVzdC5wYXJhbXMpO1xyXG4gIH1cclxuXHJcbiAgZ2V0RGF0YShncmlkUmVxdWVzdDogSVJlcXVlc3QpOiBPYnNlcnZhYmxlPElSZXNwb25zZT4ge1xyXG4gICAgY29uc3QgdXJsID0gZ3JpZFJlcXVlc3QudXJsO1xyXG4gICAgc3dpdGNoIChncmlkUmVxdWVzdC5tZXRob2R0eXBlKSB7XHJcbiAgICAgIGNhc2UgRU1ldGhvZC5HRVQ6XHJcbiAgICAgICAgcmV0dXJuIHRoaXMudXhhcGljYWxsLmdldCh1cmwsIGdyaWRSZXF1ZXN0LnBhcmFtcyk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgRU1ldGhvZC5QT1NUOlxyXG4gICAgICAgIHJldHVybiB0aGlzLnV4YXBpY2FsbC5wb3N0KHVybCwgZ3JpZFJlcXVlc3QuYm9keSwgZ3JpZFJlcXVlc3QucGFyYW1zKTtcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICByZXR1cm4gdGhpcy51eGFwaWNhbGwuZ2V0KHVybCwgZ3JpZFJlcXVlc3QucGFyYW1zKTtcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGdldFJlc291cmNlKGdyaWRSZXF1ZXN0OiBJUmVxdWVzdCk6IE9ic2VydmFibGU8SVJlc291cmNlPiB7XHJcbiAgICBjb25zdCB1cmwgPSBncmlkUmVxdWVzdC51cmw7XHJcbiAgICBzd2l0Y2ggKGdyaWRSZXF1ZXN0Lm1ldGhvZHR5cGUpIHtcclxuICAgICAgY2FzZSBFTWV0aG9kLkdFVDpcclxuICAgICAgICByZXR1cm4gdGhpcy51eGFwaWNhbGwuZ2V0KHVybCwgZ3JpZFJlcXVlc3QucGFyYW1zKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBFTWV0aG9kLlBPU1Q6XHJcbiAgICAgICAgcmV0dXJuIHRoaXMudXhhcGljYWxsLnBvc3QodXJsLCBncmlkUmVxdWVzdC5ib2R5LCBncmlkUmVxdWVzdC5wYXJhbXMpO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIHJldHVybiB0aGlzLnV4YXBpY2FsbC5nZXQodXJsLCBncmlkUmVxdWVzdC5wYXJhbXMpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgc2F2ZVN0YXRlKGdyaWRTdGF0ZTogYW55LCBncmlkSWQ6IHN0cmluZyk6IE9ic2VydmFibGU8YW55PiB7XHJcbiAgICBjb25zdCBjb2xkZWYgPSB7IGNvbHVtbnM6IHt9IH07XHJcbiAgICBjb2xkZWYuY29sdW1ucyA9IGdyaWRTdGF0ZTtcclxuICAgIGNvbnN0IHVybCA9ICcvUmlza21hc3RlckFQSS9jb21tb25ncmlkL2dyaWRTdGF0ZXM/Z2xvYmFsPWZhbHNlJmdyaWRJZD0nICsgZ3JpZElkO1xyXG4gICAgcmV0dXJuIHRoaXMudXhhcGljYWxsLnBvc3QodXJsLCBjb2xkZWYpO1xyXG4gIH1cclxuXHJcbiAgcmVzdG9yZVN0YXRlKGdyaWRJZDogc3RyaW5nKTogT2JzZXJ2YWJsZTxhbnk+IHtcclxuICAgIGNvbnN0IHVybCA9ICcvUmlza21hc3RlckFQSS9jb21tb25ncmlkL2dyaWRTdGF0ZXMvJyArIGdyaWRJZCArICcvcmVzdG9yZSc7XHJcbiAgICByZXR1cm4gdGhpcy51eGFwaWNhbGwuZ2V0KHVybCk7XHJcblxyXG4gIH1cclxuXHJcbn1cclxuIl19