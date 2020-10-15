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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibWVzc2FnZS5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvc2VydmljZXMvdG9hc3Rlci9tZXNzYWdlLnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSx5Q0FBeUMsQ0FBQztBQUNwRixPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQzNDLE9BQU8sRUFBRSxhQUFhLEVBQUUsTUFBTSxZQUFZLENBQUM7Ozs7QUFLM0MsTUFBTSxPQUFPLGNBQWM7Ozs7O0lBRXpCLFlBQ1UsTUFBcUIsRUFDckIsTUFBaUM7UUFEakMsV0FBTSxHQUFOLE1BQU0sQ0FBZTtRQUNyQixXQUFNLEdBQU4sTUFBTSxDQUEyQjtRQUgzQyxnQkFBVyxHQUFHLElBQUksQ0FBQztJQU9uQixDQUFDOzs7Ozs7SUFFRCxPQUFPLENBQUMsT0FBZSxFQUFFLE1BQWU7UUFDdEMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxPQUFPLENBQUMsT0FBTyxFQUFFLE1BQU0sRUFBRTtZQUNuQyxPQUFPLEVBQUUsUUFBUSxDQUFDLElBQUksQ0FBQyxNQUFNLENBQUMsYUFBYSxDQUFDLFFBQVEsQ0FBQyxrQkFBa0IsRUFBRSxDQUFDLENBQUM7WUFDM0UsYUFBYSxFQUFFLG9CQUFvQjtTQUNwQyxDQUFDLENBQUM7SUFDTCxDQUFDOzs7Ozs7SUFFRCxLQUFLLENBQUMsT0FBZSxFQUFFLE1BQWU7UUFDcEMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxLQUFLLENBQUMsT0FBTyxFQUFFLE1BQU0sRUFBRTtZQUNqQyxjQUFjLEVBQUUsSUFBSTtZQUNwQixhQUFhLEVBQUUsc0JBQXNCO1NBQ3RDLENBQUMsQ0FBQztJQUNMLENBQUM7Ozs7OztJQUVELE9BQU8sQ0FBQyxPQUFlLEVBQUUsTUFBZTtRQUN0QyxJQUFJLENBQUMsTUFBTSxDQUFDLE9BQU8sQ0FBQyxPQUFPLEVBQUUsTUFBTSxFQUFFO1lBQ25DLGNBQWMsRUFBRSxJQUFJO1lBQ3BCLGFBQWEsRUFBRSxnQkFBZ0I7U0FDaEMsQ0FBQyxDQUFDO0lBQ0wsQ0FBQzs7Ozs7O0lBRUQsSUFBSSxDQUFDLE9BQWUsRUFBRSxNQUFlO1FBQ25DLElBQUksQ0FBQyxNQUFNLENBQUMsSUFBSSxDQUFDLE9BQU8sRUFBRSxNQUFNLEVBQUU7WUFDaEMsY0FBYyxFQUFFLElBQUk7WUFDcEIsYUFBYSxFQUFFLG9CQUFvQjtTQUNwQyxDQUFDLENBQUM7SUFDTCxDQUFDOzs7OztJQUVELEtBQUssQ0FBQyxPQUFnQjtRQUNwQixJQUFJLENBQUMsTUFBTSxDQUFDLEtBQUssQ0FBQyxPQUFPLENBQUMsQ0FBQztJQUM3QixDQUFDOzs7Ozs7SUFFTyxNQUFNLENBQUMsT0FBZTtJQUM5QixDQUFDOzs7WUE5Q0YsVUFBVSxTQUFDO2dCQUNWLFVBQVUsRUFBRSxNQUFNO2FBQ25COzs7O1lBSlEsYUFBYTtZQUZiLHlCQUF5Qjs7Ozs7SUFRaEMscUNBQW1COzs7OztJQUVqQixnQ0FBNkI7Ozs7O0lBQzdCLGdDQUF5QyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLy4uL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBJbmplY3RhYmxlIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IFRvYXN0clNlcnZpY2UgfSBmcm9tICduZ3gtdG9hc3RyJztcclxuXHJcbkBJbmplY3RhYmxlKHtcclxuICBwcm92aWRlZEluOiAncm9vdCdcclxufSlcclxuZXhwb3J0IGNsYXNzIE1lc3NhZ2VTZXJ2aWNlIHtcclxuICB0b2FzdGVyVGltZSA9IDIwMDA7XHJcbiAgY29uc3RydWN0b3IoXHJcbiAgICBwcml2YXRlIHRvYXN0cjogVG9hc3RyU2VydmljZSxcclxuICAgIHByaXZhdGUgY29uZmlnOiBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlXHJcblxyXG4gICkge1xyXG5cclxuICB9XHJcblxyXG4gIFN1Y2Nlc3MobWVzc2FnZTogc3RyaW5nLCBoZWFkZXI/OiBzdHJpbmcpIHtcclxuICAgIHRoaXMudG9hc3RyLnN1Y2Nlc3MobWVzc2FnZSwgaGVhZGVyLCB7XHJcbiAgICAgIHRpbWVPdXQ6IHBhcnNlSW50KHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UuU2V0dGluZ3MudG9hc3RlckRpc3BsYXlUaW1lLCAwKSxcclxuICAgICAgcG9zaXRpb25DbGFzczogJ3RvYXN0LWJvdHRvbS1yaWdodCcsXHJcbiAgICB9KTtcclxuICB9XHJcblxyXG4gIEVycm9yKG1lc3NhZ2U6IHN0cmluZywgaGVhZGVyPzogc3RyaW5nKSB7XHJcbiAgICB0aGlzLnRvYXN0ci5lcnJvcihtZXNzYWdlLCBoZWFkZXIsIHtcclxuICAgICAgZGlzYWJsZVRpbWVPdXQ6IHRydWUsXHJcbiAgICAgIHBvc2l0aW9uQ2xhc3M6ICd0b2FzdC10b3AtZnVsbC13aWR0aCcsXHJcbiAgICB9KTtcclxuICB9XHJcblxyXG4gIFdhcm5pbmcobWVzc2FnZTogc3RyaW5nLCBoZWFkZXI/OiBzdHJpbmcpIHtcclxuICAgIHRoaXMudG9hc3RyLndhcm5pbmcobWVzc2FnZSwgaGVhZGVyLCB7XHJcbiAgICAgIGRpc2FibGVUaW1lT3V0OiB0cnVlLFxyXG4gICAgICBwb3NpdGlvbkNsYXNzOiAndG9hc3QtdG9wLWZ1bGwnLFxyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBJbmZvKG1lc3NhZ2U6IHN0cmluZywgaGVhZGVyPzogc3RyaW5nKSB7XHJcbiAgICB0aGlzLnRvYXN0ci5pbmZvKG1lc3NhZ2UsIGhlYWRlciwge1xyXG4gICAgICBkaXNhYmxlVGltZU91dDogdHJ1ZSxcclxuICAgICAgcG9zaXRpb25DbGFzczogJ3RvYXN0LWJvdHRvbS1yaWdodCcsXHJcbiAgICB9KTtcclxuICB9XHJcblxyXG4gIENsZWFyKHRvYXN0SWQ/OiBudW1iZXIpe1xyXG4gICAgdGhpcy50b2FzdHIuY2xlYXIodG9hc3RJZCk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIEN1c3RvbShtZXNzYWdlOiBzdHJpbmcpIHtcclxuICB9XHJcbn1cclxuIl19