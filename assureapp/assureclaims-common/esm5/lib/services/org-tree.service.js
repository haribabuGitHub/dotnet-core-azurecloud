/**
 * @fileoverview added by tsickle
 * Generated from: lib/services/org-tree.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { EMethod } from './../models/startup/configuration.model';
import { HttpcallService } from './httpconfiguration/httpcall.service';
import { Injectable } from '@angular/core';
import * as i0 from "@angular/core";
import * as i1 from "./httpconfiguration/httpcall.service";
var OrgTreeService = /** @class */ (function () {
    function OrgTreeService(uxapicall) {
        this.uxapicall = uxapicall;
    }
    /**
     * @param {?} request
     * @return {?}
     */
    OrgTreeService.prototype.getTreeList = /**
     * @param {?} request
     * @return {?}
     */
    function (request) {
        switch (request.methodtype) {
            case EMethod.GET:
                return this.uxapicall.get(request.url);
                break;
            case EMethod.POST:
                return this.uxapicall.post(request.url, request.body, request.params);
                break;
            default:
                break;
        }
    };
    /**
     * @param {?} request
     * @return {?}
     */
    OrgTreeService.prototype.childNodeList = /**
     * @param {?} request
     * @return {?}
     */
    function (request) {
        switch (request.methodtype) {
            case EMethod.GET:
                return this.uxapicall.get(request.url);
                break;
            case EMethod.POST:
                return this.uxapicall.post(request.url, request.body, request.params);
                break;
            default:
                break;
        }
    };
    OrgTreeService.decorators = [
        { type: Injectable, args: [{
                    providedIn: 'root'
                },] }
    ];
    /** @nocollapse */
    OrgTreeService.ctorParameters = function () { return [
        { type: HttpcallService }
    ]; };
    /** @nocollapse */ OrgTreeService.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function OrgTreeService_Factory() { return new OrgTreeService(i0.ɵɵinject(i1.HttpcallService)); }, token: OrgTreeService, providedIn: "root" });
    return OrgTreeService;
}());
export { OrgTreeService };
if (false) {
    /**
     * @type {?}
     * @private
     */
    OrgTreeService.prototype.uxapicall;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoib3JnLXRyZWUuc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvc2VydmljZXMvb3JnLXRyZWUuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBWSxPQUFPLEVBQUUsTUFBTSx5Q0FBeUMsQ0FBQztBQUU1RSxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sc0NBQXNDLENBQUM7QUFDdkUsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLGVBQWUsQ0FBQzs7O0FBRTNDO0lBS0Usd0JBQW9CLFNBQTBCO1FBQTFCLGNBQVMsR0FBVCxTQUFTLENBQWlCO0lBQUksQ0FBQzs7Ozs7SUFFbkQsb0NBQVc7Ozs7SUFBWCxVQUFZLE9BQWlCO1FBQzNCLFFBQVEsT0FBTyxDQUFDLFVBQVUsRUFBRTtZQUMxQixLQUFLLE9BQU8sQ0FBQyxHQUFHO2dCQUNkLE9BQU8sSUFBSSxDQUFDLFNBQVMsQ0FBQyxHQUFHLENBQUMsT0FBTyxDQUFDLEdBQUcsQ0FBQyxDQUFDO2dCQUN2QyxNQUFNO1lBQ1IsS0FBSyxPQUFPLENBQUMsSUFBSTtnQkFDZixPQUFPLElBQUksQ0FBQyxTQUFTLENBQUMsSUFBSSxDQUFDLE9BQU8sQ0FBQyxHQUFHLEVBQUUsT0FBTyxDQUFDLElBQUksRUFBRSxPQUFPLENBQUMsTUFBTSxDQUFDLENBQUM7Z0JBQ3RFLE1BQU07WUFDUjtnQkFDRSxNQUFNO1NBQ1Q7SUFFSCxDQUFDOzs7OztJQUVELHNDQUFhOzs7O0lBQWIsVUFBYyxPQUFpQjtRQUM3QixRQUFRLE9BQU8sQ0FBQyxVQUFVLEVBQUU7WUFDMUIsS0FBSyxPQUFPLENBQUMsR0FBRztnQkFDZCxPQUFPLElBQUksQ0FBQyxTQUFTLENBQUMsR0FBRyxDQUFDLE9BQU8sQ0FBQyxHQUFHLENBQUMsQ0FBQztnQkFDdkMsTUFBTTtZQUNSLEtBQUssT0FBTyxDQUFDLElBQUk7Z0JBQ2YsT0FBTyxJQUFJLENBQUMsU0FBUyxDQUFDLElBQUksQ0FBQyxPQUFPLENBQUMsR0FBRyxFQUFFLE9BQU8sQ0FBQyxJQUFJLEVBQUUsT0FBTyxDQUFDLE1BQU0sQ0FBQyxDQUFDO2dCQUN0RSxNQUFNO1lBQ1I7Z0JBQ0UsTUFBTTtTQUNUO0lBQ0gsQ0FBQzs7Z0JBaENGLFVBQVUsU0FBQztvQkFDVixVQUFVLEVBQUUsTUFBTTtpQkFDbkI7Ozs7Z0JBTFEsZUFBZTs7O3lCQUZ4QjtDQXNDQyxBQWpDRCxJQWlDQztTQTlCWSxjQUFjOzs7Ozs7SUFFYixtQ0FBa0MiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBJUmVxdWVzdCwgRU1ldGhvZCB9IGZyb20gJy4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IE9ic2VydmFibGUgfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgSHR0cGNhbGxTZXJ2aWNlIH0gZnJvbSAnLi9odHRwY29uZmlndXJhdGlvbi9odHRwY2FsbC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgSW5qZWN0YWJsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5cclxuQEluamVjdGFibGUoe1xyXG4gIHByb3ZpZGVkSW46ICdyb290J1xyXG59KVxyXG5leHBvcnQgY2xhc3MgT3JnVHJlZVNlcnZpY2Uge1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIHV4YXBpY2FsbDogSHR0cGNhbGxTZXJ2aWNlKSB7IH1cclxuXHJcbiAgZ2V0VHJlZUxpc3QocmVxdWVzdDogSVJlcXVlc3QpOiBPYnNlcnZhYmxlPGFueT4ge1xyXG4gICAgc3dpdGNoIChyZXF1ZXN0Lm1ldGhvZHR5cGUpIHtcclxuICAgICAgY2FzZSBFTWV0aG9kLkdFVDpcclxuICAgICAgICByZXR1cm4gdGhpcy51eGFwaWNhbGwuZ2V0KHJlcXVlc3QudXJsKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBFTWV0aG9kLlBPU1Q6XHJcbiAgICAgICAgcmV0dXJuIHRoaXMudXhhcGljYWxsLnBvc3QocmVxdWVzdC51cmwsIHJlcXVlc3QuYm9keSwgcmVxdWVzdC5wYXJhbXMpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG5cclxuICB9XHJcblxyXG4gIGNoaWxkTm9kZUxpc3QocmVxdWVzdDogSVJlcXVlc3QpOiBPYnNlcnZhYmxlPGFueT4ge1xyXG4gICAgc3dpdGNoIChyZXF1ZXN0Lm1ldGhvZHR5cGUpIHtcclxuICAgICAgY2FzZSBFTWV0aG9kLkdFVDpcclxuICAgICAgICByZXR1cm4gdGhpcy51eGFwaWNhbGwuZ2V0KHJlcXVlc3QudXJsKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBFTWV0aG9kLlBPU1Q6XHJcbiAgICAgICAgcmV0dXJuIHRoaXMudXhhcGljYWxsLnBvc3QocmVxdWVzdC51cmwsIHJlcXVlc3QuYm9keSwgcmVxdWVzdC5wYXJhbXMpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gIH1cclxufVxyXG4iXX0=