/**
 * @fileoverview added by tsickle
 * Generated from: lib/services/toaster/message.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Injectable } from '@angular/core';
import { ToastrService } from 'ngx-toastr';
import * as i0 from "@angular/core";
import * as i1 from "ngx-toastr";
export class MessageService {
    /**
     * @param {?} toastr
     */
    constructor(toastr) {
        this.toastr = toastr;
    }
    /**
     * @param {?} message
     * @param {?=} header
     * @return {?}
     */
    Success(message, header) {
        this.toastr.success(message, header, {
            disableTimeOut: true,
            positionClass: 'toast-bottom-right',
        });
    }
    /**
     * @param {?} message
     * @param {?=} header
     * @return {?}
     */
    Error(message, header) {
        this.toastr.error(message, header, {
            disableTimeOut: true,
            positionClass: 'toast-top-full-width',
        });
    }
    /**
     * @param {?} message
     * @param {?=} header
     * @return {?}
     */
    Warning(message, header) {
        this.toastr.warning(message, header, {
            disableTimeOut: true,
            positionClass: 'toast-top-full',
        });
    }
    /**
     * @param {?} message
     * @param {?=} header
     * @return {?}
     */
    Info(message, header) {
        this.toastr.info(message, header, {
            disableTimeOut: true,
            positionClass: 'toast-bottom-right',
        });
    }
    /**
     * @private
     * @param {?} message
     * @return {?}
     */
    Custom(message) {
    }
}
MessageService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
/** @nocollapse */
MessageService.ctorParameters = () => [
    { type: ToastrService }
];
/** @nocollapse */ MessageService.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function MessageService_Factory() { return new MessageService(i0.ɵɵinject(i1.ToastrService)); }, token: MessageService, providedIn: "root" });
if (false) {
    /**
     * @type {?}
     * @private
     */
    MessageService.prototype.toastr;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibWVzc2FnZS5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vYXNzdXJlY2xhaW1zLWNvbW1vbi8iLCJzb3VyY2VzIjpbImxpYi9zZXJ2aWNlcy90b2FzdGVyL21lc3NhZ2Uuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDM0MsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLFlBQVksQ0FBQzs7O0FBSzNDLE1BQU0sT0FBTyxjQUFjOzs7O0lBRXpCLFlBQ1UsTUFBcUI7UUFBckIsV0FBTSxHQUFOLE1BQU0sQ0FBZTtJQUUvQixDQUFDOzs7Ozs7SUFFRCxPQUFPLENBQUMsT0FBZSxFQUFFLE1BQWU7UUFDdEMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxPQUFPLENBQUMsT0FBTyxFQUFFLE1BQU0sRUFBRTtZQUNuQyxjQUFjLEVBQUUsSUFBSTtZQUNwQixhQUFhLEVBQUUsb0JBQW9CO1NBQ3BDLENBQUMsQ0FBQztJQUNMLENBQUM7Ozs7OztJQUVELEtBQUssQ0FBQyxPQUFlLEVBQUUsTUFBZTtRQUNwQyxJQUFJLENBQUMsTUFBTSxDQUFDLEtBQUssQ0FBQyxPQUFPLEVBQUUsTUFBTSxFQUFFO1lBQ2pDLGNBQWMsRUFBRSxJQUFJO1lBQ3BCLGFBQWEsRUFBRSxzQkFBc0I7U0FDdEMsQ0FBQyxDQUFDO0lBQ0wsQ0FBQzs7Ozs7O0lBRUQsT0FBTyxDQUFDLE9BQWUsRUFBRSxNQUFlO1FBQ3RDLElBQUksQ0FBQyxNQUFNLENBQUMsT0FBTyxDQUFDLE9BQU8sRUFBRSxNQUFNLEVBQUU7WUFDbkMsY0FBYyxFQUFFLElBQUk7WUFDcEIsYUFBYSxFQUFFLGdCQUFnQjtTQUNoQyxDQUFDLENBQUM7SUFDTCxDQUFDOzs7Ozs7SUFFRCxJQUFJLENBQUMsT0FBZSxFQUFFLE1BQWU7UUFDbkMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxJQUFJLENBQUMsT0FBTyxFQUFFLE1BQU0sRUFBRTtZQUNoQyxjQUFjLEVBQUUsSUFBSTtZQUNwQixhQUFhLEVBQUUsb0JBQW9CO1NBQ3BDLENBQUMsQ0FBQztJQUNMLENBQUM7Ozs7OztJQUVPLE1BQU0sQ0FBQyxPQUFlO0lBQzlCLENBQUM7OztZQXZDRixVQUFVLFNBQUM7Z0JBQ1YsVUFBVSxFQUFFLE1BQU07YUFDbkI7Ozs7WUFKUSxhQUFhOzs7Ozs7OztJQVFsQixnQ0FBNkIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBJbmplY3RhYmxlIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IFRvYXN0clNlcnZpY2UgfSBmcm9tICduZ3gtdG9hc3RyJztcclxuXHJcbkBJbmplY3RhYmxlKHtcclxuICBwcm92aWRlZEluOiAncm9vdCdcclxufSlcclxuZXhwb3J0IGNsYXNzIE1lc3NhZ2VTZXJ2aWNlIHtcclxuXHJcbiAgY29uc3RydWN0b3IoXHJcbiAgICBwcml2YXRlIHRvYXN0cjogVG9hc3RyU2VydmljZVxyXG4gICkge1xyXG4gIH1cclxuXHJcbiAgU3VjY2VzcyhtZXNzYWdlOiBzdHJpbmcsIGhlYWRlcj86IHN0cmluZykge1xyXG4gICAgdGhpcy50b2FzdHIuc3VjY2VzcyhtZXNzYWdlLCBoZWFkZXIsIHtcclxuICAgICAgZGlzYWJsZVRpbWVPdXQ6IHRydWUsXHJcbiAgICAgIHBvc2l0aW9uQ2xhc3M6ICd0b2FzdC1ib3R0b20tcmlnaHQnLFxyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBFcnJvcihtZXNzYWdlOiBzdHJpbmcsIGhlYWRlcj86IHN0cmluZykge1xyXG4gICAgdGhpcy50b2FzdHIuZXJyb3IobWVzc2FnZSwgaGVhZGVyLCB7XHJcbiAgICAgIGRpc2FibGVUaW1lT3V0OiB0cnVlLFxyXG4gICAgICBwb3NpdGlvbkNsYXNzOiAndG9hc3QtdG9wLWZ1bGwtd2lkdGgnLFxyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBXYXJuaW5nKG1lc3NhZ2U6IHN0cmluZywgaGVhZGVyPzogc3RyaW5nKSB7XHJcbiAgICB0aGlzLnRvYXN0ci53YXJuaW5nKG1lc3NhZ2UsIGhlYWRlciwge1xyXG4gICAgICBkaXNhYmxlVGltZU91dDogdHJ1ZSxcclxuICAgICAgcG9zaXRpb25DbGFzczogJ3RvYXN0LXRvcC1mdWxsJyxcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgSW5mbyhtZXNzYWdlOiBzdHJpbmcsIGhlYWRlcj86IHN0cmluZykge1xyXG4gICAgdGhpcy50b2FzdHIuaW5mbyhtZXNzYWdlLCBoZWFkZXIsIHtcclxuICAgICAgZGlzYWJsZVRpbWVPdXQ6IHRydWUsXHJcbiAgICAgIHBvc2l0aW9uQ2xhc3M6ICd0b2FzdC1ib3R0b20tcmlnaHQnLFxyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIEN1c3RvbShtZXNzYWdlOiBzdHJpbmcpIHtcclxuICB9XHJcbn1cclxuIl19