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
export class OrgTreeService {
    /**
     * @param {?} uxapicall
     */
    constructor(uxapicall) {
        this.uxapicall = uxapicall;
    }
    /**
     * @param {?} request
     * @return {?}
     */
    getTreeList(request) {
        switch (request.methodtype) {
            case EMethod.GET:
                return this.uxapicall.get(request.url, request.params);
                break;
            case EMethod.POST:
                return this.uxapicall.post(request.url, request.body, request.params);
                break;
            default:
                break;
        }
    }
    /**
     * @param {?} request
     * @return {?}
     */
    childNodeList(request) {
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
    }
}
OrgTreeService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
/** @nocollapse */
OrgTreeService.ctorParameters = () => [
    { type: HttpcallService }
];
/** @nocollapse */ OrgTreeService.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function OrgTreeService_Factory() { return new OrgTreeService(i0.ɵɵinject(i1.HttpcallService)); }, token: OrgTreeService, providedIn: "root" });
if (false) {
    /**
     * @type {?}
     * @private
     */
    OrgTreeService.prototype.uxapicall;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoib3JnLXRyZWUuc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvc2VydmljZXMvb3JnLXRyZWUuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBWSxPQUFPLEVBQUUsTUFBTSx5Q0FBeUMsQ0FBQztBQUU1RSxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sc0NBQXNDLENBQUM7QUFDdkUsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLGVBQWUsQ0FBQzs7O0FBSzNDLE1BQU0sT0FBTyxjQUFjOzs7O0lBRXpCLFlBQW9CLFNBQTBCO1FBQTFCLGNBQVMsR0FBVCxTQUFTLENBQWlCO0lBQUksQ0FBQzs7Ozs7SUFFbkQsV0FBVyxDQUFDLE9BQWlCO1FBQzNCLFFBQVEsT0FBTyxDQUFDLFVBQVUsRUFBRTtZQUMxQixLQUFLLE9BQU8sQ0FBQyxHQUFHO2dCQUNkLE9BQU8sSUFBSSxDQUFDLFNBQVMsQ0FBQyxHQUFHLENBQUMsT0FBTyxDQUFDLEdBQUcsRUFBRSxPQUFPLENBQUMsTUFBTSxDQUFDLENBQUM7Z0JBQ3ZELE1BQU07WUFDUixLQUFLLE9BQU8sQ0FBQyxJQUFJO2dCQUNmLE9BQU8sSUFBSSxDQUFDLFNBQVMsQ0FBQyxJQUFJLENBQUMsT0FBTyxDQUFDLEdBQUcsRUFBRSxPQUFPLENBQUMsSUFBSSxFQUFFLE9BQU8sQ0FBQyxNQUFNLENBQUMsQ0FBQztnQkFDdEUsTUFBTTtZQUNSO2dCQUNFLE1BQU07U0FDVDtJQUVILENBQUM7Ozs7O0lBRUQsYUFBYSxDQUFDLE9BQWlCO1FBQzdCLFFBQVEsT0FBTyxDQUFDLFVBQVUsRUFBRTtZQUMxQixLQUFLLE9BQU8sQ0FBQyxHQUFHO2dCQUNkLE9BQU8sSUFBSSxDQUFDLFNBQVMsQ0FBQyxHQUFHLENBQUMsT0FBTyxDQUFDLEdBQUcsQ0FBQyxDQUFDO2dCQUN2QyxNQUFNO1lBQ1IsS0FBSyxPQUFPLENBQUMsSUFBSTtnQkFDZixPQUFPLElBQUksQ0FBQyxTQUFTLENBQUMsSUFBSSxDQUFDLE9BQU8sQ0FBQyxHQUFHLEVBQUUsT0FBTyxDQUFDLElBQUksRUFBRSxPQUFPLENBQUMsTUFBTSxDQUFDLENBQUM7Z0JBQ3RFLE1BQU07WUFDUjtnQkFDRSxNQUFNO1NBQ1Q7SUFDSCxDQUFDOzs7WUFoQ0YsVUFBVSxTQUFDO2dCQUNWLFVBQVUsRUFBRSxNQUFNO2FBQ25COzs7O1lBTFEsZUFBZTs7Ozs7Ozs7SUFRVixtQ0FBa0MiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBJUmVxdWVzdCwgRU1ldGhvZCB9IGZyb20gJy4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IE9ic2VydmFibGUgfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgSHR0cGNhbGxTZXJ2aWNlIH0gZnJvbSAnLi9odHRwY29uZmlndXJhdGlvbi9odHRwY2FsbC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgSW5qZWN0YWJsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5cclxuQEluamVjdGFibGUoe1xyXG4gIHByb3ZpZGVkSW46ICdyb290J1xyXG59KVxyXG5leHBvcnQgY2xhc3MgT3JnVHJlZVNlcnZpY2Uge1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIHV4YXBpY2FsbDogSHR0cGNhbGxTZXJ2aWNlKSB7IH1cclxuXHJcbiAgZ2V0VHJlZUxpc3QocmVxdWVzdDogSVJlcXVlc3QpOiBPYnNlcnZhYmxlPGFueT4ge1xyXG4gICAgc3dpdGNoIChyZXF1ZXN0Lm1ldGhvZHR5cGUpIHtcclxuICAgICAgY2FzZSBFTWV0aG9kLkdFVDpcclxuICAgICAgICByZXR1cm4gdGhpcy51eGFwaWNhbGwuZ2V0KHJlcXVlc3QudXJsLCByZXF1ZXN0LnBhcmFtcyk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgRU1ldGhvZC5QT1NUOlxyXG4gICAgICAgIHJldHVybiB0aGlzLnV4YXBpY2FsbC5wb3N0KHJlcXVlc3QudXJsLCByZXF1ZXN0LmJvZHksIHJlcXVlc3QucGFyYW1zKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuXHJcbiAgfVxyXG5cclxuICBjaGlsZE5vZGVMaXN0KHJlcXVlc3Q6IElSZXF1ZXN0KTogT2JzZXJ2YWJsZTxhbnk+IHtcclxuICAgIHN3aXRjaCAocmVxdWVzdC5tZXRob2R0eXBlKSB7XHJcbiAgICAgIGNhc2UgRU1ldGhvZC5HRVQ6XHJcbiAgICAgICAgcmV0dXJuIHRoaXMudXhhcGljYWxsLmdldChyZXF1ZXN0LnVybCk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgRU1ldGhvZC5QT1NUOlxyXG4gICAgICAgIHJldHVybiB0aGlzLnV4YXBpY2FsbC5wb3N0KHJlcXVlc3QudXJsLCByZXF1ZXN0LmJvZHksIHJlcXVlc3QucGFyYW1zKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICB9XHJcbn1cclxuIl19