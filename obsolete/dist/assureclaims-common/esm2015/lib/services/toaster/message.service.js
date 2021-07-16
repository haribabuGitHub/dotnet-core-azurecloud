/**
 * @fileoverview added by tsickle
 * Generated from: lib/services/toaster/message.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { ConfigurationsetupService } from './../startup/configurationsetup.service';
import { Injectable } from '@angular/core';
import { ToastrService } from 'ngx-toastr';
import * as i0 from "@angular/core";
import * as i1 from "ngx-toastr";
import * as i2 from "../startup/configurationsetup.service";
export class MessageService {
    /**
     * @param {?} toastr
     * @param {?} config
     */
    constructor(toastr, config) {
        this.toastr = toastr;
        this.config = config;
        this.toasterTime = 2000;
    }
    /**
     * @param {?} message
     * @param {?=} header
     * @return {?}
     */
    Success(message, header) {
        this.toastr.success(message, header, {
            timeOut: parseInt(this.config.configservice.Settings.toasterDisplayTime, 0),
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
     * @param {?=} toastId
     * @return {?}
     */
    Clear(toastId) {
        this.toastr.clear(toastId);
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
    { type: ToastrService },
    { type: ConfigurationsetupService }
];
/** @nocollapse */ MessageService.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function MessageService_Factory() { return new MessageService(i0.ɵɵinject(i1.ToastrService), i0.ɵɵinject(i2.ConfigurationsetupService)); }, token: MessageService, providedIn: "root" });
if (false) {
    /** @type {?} */
    MessageService.prototype.toasterTime;
    /**
     * @type {?}
     * @private
     */
    MessageService.prototype.toastr;
    /**
     * @type {?}
     * @private
     */
    MessageService.prototype.config;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibWVzc2FnZS5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vYXNzdXJlY2xhaW1zLWNvbW1vbi8iLCJzb3VyY2VzIjpbImxpYi9zZXJ2aWNlcy90b2FzdGVyL21lc3NhZ2Uuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLHlDQUF5QyxDQUFDO0FBQ3BGLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDM0MsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLFlBQVksQ0FBQzs7OztBQUszQyxNQUFNLE9BQU8sY0FBYzs7Ozs7SUFFekIsWUFDVSxNQUFxQixFQUNyQixNQUFpQztRQURqQyxXQUFNLEdBQU4sTUFBTSxDQUFlO1FBQ3JCLFdBQU0sR0FBTixNQUFNLENBQTJCO1FBSDNDLGdCQUFXLEdBQUcsSUFBSSxDQUFDO0lBT25CLENBQUM7Ozs7OztJQUVELE9BQU8sQ0FBQyxPQUFlLEVBQUUsTUFBZTtRQUN0QyxJQUFJLENBQUMsTUFBTSxDQUFDLE9BQU8sQ0FBQyxPQUFPLEVBQUUsTUFBTSxFQUFFO1lBQ25DLE9BQU8sRUFBRSxRQUFRLENBQUMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxhQUFhLENBQUMsUUFBUSxDQUFDLGtCQUFrQixFQUFFLENBQUMsQ0FBQztZQUMzRSxhQUFhLEVBQUUsb0JBQW9CO1NBQ3BDLENBQUMsQ0FBQztJQUNMLENBQUM7Ozs7OztJQUVELEtBQUssQ0FBQyxPQUFlLEVBQUUsTUFBZTtRQUNwQyxJQUFJLENBQUMsTUFBTSxDQUFDLEtBQUssQ0FBQyxPQUFPLEVBQUUsTUFBTSxFQUFFO1lBQ2pDLGNBQWMsRUFBRSxJQUFJO1lBQ3BCLGFBQWEsRUFBRSxzQkFBc0I7U0FDdEMsQ0FBQyxDQUFDO0lBQ0wsQ0FBQzs7Ozs7O0lBRUQsT0FBTyxDQUFDLE9BQWUsRUFBRSxNQUFlO1FBQ3RDLElBQUksQ0FBQyxNQUFNLENBQUMsT0FBTyxDQUFDLE9BQU8sRUFBRSxNQUFNLEVBQUU7WUFDbkMsY0FBYyxFQUFFLElBQUk7WUFDcEIsYUFBYSxFQUFFLGdCQUFnQjtTQUNoQyxDQUFDLENBQUM7SUFDTCxDQUFDOzs7Ozs7SUFFRCxJQUFJLENBQUMsT0FBZSxFQUFFLE1BQWU7UUFDbkMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxJQUFJLENBQUMsT0FBTyxFQUFFLE1BQU0sRUFBRTtZQUNoQyxjQUFjLEVBQUUsSUFBSTtZQUNwQixhQUFhLEVBQUUsb0JBQW9CO1NBQ3BDLENBQUMsQ0FBQztJQUNMLENBQUM7Ozs7O0lBRUQsS0FBSyxDQUFDLE9BQWdCO1FBQ3BCLElBQUksQ0FBQyxNQUFNLENBQUMsS0FBSyxDQUFDLE9BQU8sQ0FBQyxDQUFDO0lBQzdCLENBQUM7Ozs7OztJQUVPLE1BQU0sQ0FBQyxPQUFlO0lBQzlCLENBQUM7OztZQTlDRixVQUFVLFNBQUM7Z0JBQ1YsVUFBVSxFQUFFLE1BQU07YUFDbkI7Ozs7WUFKUSxhQUFhO1lBRmIseUJBQXlCOzs7OztJQVFoQyxxQ0FBbUI7Ozs7O0lBRWpCLGdDQUE2Qjs7Ozs7SUFDN0IsZ0NBQXlDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSB9IGZyb20gJy4vLi4vc3RhcnR1cC9jb25maWd1cmF0aW9uc2V0dXAuc2VydmljZSc7XHJcbmltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgVG9hc3RyU2VydmljZSB9IGZyb20gJ25neC10b2FzdHInO1xyXG5cclxuQEluamVjdGFibGUoe1xyXG4gIHByb3ZpZGVkSW46ICdyb290J1xyXG59KVxyXG5leHBvcnQgY2xhc3MgTWVzc2FnZVNlcnZpY2Uge1xyXG4gIHRvYXN0ZXJUaW1lID0gMjAwMDtcclxuICBjb25zdHJ1Y3RvcihcclxuICAgIHByaXZhdGUgdG9hc3RyOiBUb2FzdHJTZXJ2aWNlLFxyXG4gICAgcHJpdmF0ZSBjb25maWc6IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2VcclxuXHJcbiAgKSB7XHJcblxyXG4gIH1cclxuXHJcbiAgU3VjY2VzcyhtZXNzYWdlOiBzdHJpbmcsIGhlYWRlcj86IHN0cmluZykge1xyXG4gICAgdGhpcy50b2FzdHIuc3VjY2VzcyhtZXNzYWdlLCBoZWFkZXIsIHtcclxuICAgICAgdGltZU91dDogcGFyc2VJbnQodGhpcy5jb25maWcuY29uZmlnc2VydmljZS5TZXR0aW5ncy50b2FzdGVyRGlzcGxheVRpbWUsIDApLFxyXG4gICAgICBwb3NpdGlvbkNsYXNzOiAndG9hc3QtYm90dG9tLXJpZ2h0JyxcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgRXJyb3IobWVzc2FnZTogc3RyaW5nLCBoZWFkZXI/OiBzdHJpbmcpIHtcclxuICAgIHRoaXMudG9hc3RyLmVycm9yKG1lc3NhZ2UsIGhlYWRlciwge1xyXG4gICAgICBkaXNhYmxlVGltZU91dDogdHJ1ZSxcclxuICAgICAgcG9zaXRpb25DbGFzczogJ3RvYXN0LXRvcC1mdWxsLXdpZHRoJyxcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgV2FybmluZyhtZXNzYWdlOiBzdHJpbmcsIGhlYWRlcj86IHN0cmluZykge1xyXG4gICAgdGhpcy50b2FzdHIud2FybmluZyhtZXNzYWdlLCBoZWFkZXIsIHtcclxuICAgICAgZGlzYWJsZVRpbWVPdXQ6IHRydWUsXHJcbiAgICAgIHBvc2l0aW9uQ2xhc3M6ICd0b2FzdC10b3AtZnVsbCcsXHJcbiAgICB9KTtcclxuICB9XHJcblxyXG4gIEluZm8obWVzc2FnZTogc3RyaW5nLCBoZWFkZXI/OiBzdHJpbmcpIHtcclxuICAgIHRoaXMudG9hc3RyLmluZm8obWVzc2FnZSwgaGVhZGVyLCB7XHJcbiAgICAgIGRpc2FibGVUaW1lT3V0OiB0cnVlLFxyXG4gICAgICBwb3NpdGlvbkNsYXNzOiAndG9hc3QtYm90dG9tLXJpZ2h0JyxcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgQ2xlYXIodG9hc3RJZD86IG51bWJlcil7XHJcbiAgICB0aGlzLnRvYXN0ci5jbGVhcih0b2FzdElkKTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgQ3VzdG9tKG1lc3NhZ2U6IHN0cmluZykge1xyXG4gIH1cclxufVxyXG4iXX0=