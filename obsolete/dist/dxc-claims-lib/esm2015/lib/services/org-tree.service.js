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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoib3JnLXRyZWUuc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL3NlcnZpY2VzL29yZy10cmVlLnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQVksT0FBTyxFQUFFLE1BQU0seUNBQXlDLENBQUM7QUFFNUUsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLHNDQUFzQyxDQUFDO0FBQ3ZFLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7OztBQUszQyxNQUFNLE9BQU8sY0FBYzs7OztJQUV6QixZQUFvQixTQUEwQjtRQUExQixjQUFTLEdBQVQsU0FBUyxDQUFpQjtJQUFJLENBQUM7Ozs7O0lBRW5ELFdBQVcsQ0FBQyxPQUFpQjtRQUMzQixRQUFRLE9BQU8sQ0FBQyxVQUFVLEVBQUU7WUFDMUIsS0FBSyxPQUFPLENBQUMsR0FBRztnQkFDZCxPQUFPLElBQUksQ0FBQyxTQUFTLENBQUMsR0FBRyxDQUFDLE9BQU8sQ0FBQyxHQUFHLEVBQUUsT0FBTyxDQUFDLE1BQU0sQ0FBQyxDQUFDO2dCQUN2RCxNQUFNO1lBQ1IsS0FBSyxPQUFPLENBQUMsSUFBSTtnQkFDZixPQUFPLElBQUksQ0FBQyxTQUFTLENBQUMsSUFBSSxDQUFDLE9BQU8sQ0FBQyxHQUFHLEVBQUUsT0FBTyxDQUFDLElBQUksRUFBRSxPQUFPLENBQUMsTUFBTSxDQUFDLENBQUM7Z0JBQ3RFLE1BQU07WUFDUjtnQkFDRSxNQUFNO1NBQ1Q7SUFFSCxDQUFDOzs7OztJQUVELGFBQWEsQ0FBQyxPQUFpQjtRQUM3QixRQUFRLE9BQU8sQ0FBQyxVQUFVLEVBQUU7WUFDMUIsS0FBSyxPQUFPLENBQUMsR0FBRztnQkFDZCxPQUFPLElBQUksQ0FBQyxTQUFTLENBQUMsR0FBRyxDQUFDLE9BQU8sQ0FBQyxHQUFHLENBQUMsQ0FBQztnQkFDdkMsTUFBTTtZQUNSLEtBQUssT0FBTyxDQUFDLElBQUk7Z0JBQ2YsT0FBTyxJQUFJLENBQUMsU0FBUyxDQUFDLElBQUksQ0FBQyxPQUFPLENBQUMsR0FBRyxFQUFFLE9BQU8sQ0FBQyxJQUFJLEVBQUUsT0FBTyxDQUFDLE1BQU0sQ0FBQyxDQUFDO2dCQUN0RSxNQUFNO1lBQ1I7Z0JBQ0UsTUFBTTtTQUNUO0lBQ0gsQ0FBQzs7O1lBaENGLFVBQVUsU0FBQztnQkFDVixVQUFVLEVBQUUsTUFBTTthQUNuQjs7OztZQUxRLGVBQWU7Ozs7Ozs7O0lBUVYsbUNBQWtDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgSVJlcXVlc3QsIEVNZXRob2QgfSBmcm9tICcuLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBPYnNlcnZhYmxlIH0gZnJvbSAncnhqcyc7XHJcbmltcG9ydCB7IEh0dHBjYWxsU2VydmljZSB9IGZyb20gJy4vaHR0cGNvbmZpZ3VyYXRpb24vaHR0cGNhbGwuc2VydmljZSc7XHJcbmltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuXHJcbkBJbmplY3RhYmxlKHtcclxuICBwcm92aWRlZEluOiAncm9vdCdcclxufSlcclxuZXhwb3J0IGNsYXNzIE9yZ1RyZWVTZXJ2aWNlIHtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSB1eGFwaWNhbGw6IEh0dHBjYWxsU2VydmljZSkgeyB9XHJcblxyXG4gIGdldFRyZWVMaXN0KHJlcXVlc3Q6IElSZXF1ZXN0KTogT2JzZXJ2YWJsZTxhbnk+IHtcclxuICAgIHN3aXRjaCAocmVxdWVzdC5tZXRob2R0eXBlKSB7XHJcbiAgICAgIGNhc2UgRU1ldGhvZC5HRVQ6XHJcbiAgICAgICAgcmV0dXJuIHRoaXMudXhhcGljYWxsLmdldChyZXF1ZXN0LnVybCwgcmVxdWVzdC5wYXJhbXMpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEVNZXRob2QuUE9TVDpcclxuICAgICAgICByZXR1cm4gdGhpcy51eGFwaWNhbGwucG9zdChyZXF1ZXN0LnVybCwgcmVxdWVzdC5ib2R5LCByZXF1ZXN0LnBhcmFtcyk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcblxyXG4gIH1cclxuXHJcbiAgY2hpbGROb2RlTGlzdChyZXF1ZXN0OiBJUmVxdWVzdCk6IE9ic2VydmFibGU8YW55PiB7XHJcbiAgICBzd2l0Y2ggKHJlcXVlc3QubWV0aG9kdHlwZSkge1xyXG4gICAgICBjYXNlIEVNZXRob2QuR0VUOlxyXG4gICAgICAgIHJldHVybiB0aGlzLnV4YXBpY2FsbC5nZXQocmVxdWVzdC51cmwpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEVNZXRob2QuUE9TVDpcclxuICAgICAgICByZXR1cm4gdGhpcy51eGFwaWNhbGwucG9zdChyZXF1ZXN0LnVybCwgcmVxdWVzdC5ib2R5LCByZXF1ZXN0LnBhcmFtcyk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgfVxyXG59XHJcbiJdfQ==