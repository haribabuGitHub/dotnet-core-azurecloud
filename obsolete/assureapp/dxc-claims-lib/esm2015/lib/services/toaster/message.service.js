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
     * @param {?=} source
     * @return {?}
     */
    Error(message, header, source) {
        /** @type {?} */
        var toasterDisplayTime = "2000";
        /** @type {?} */
        let activeToast = this.toastr.error(message, header, {
            disableTimeOut: true,
            positionClass: 'toast-top-full-width',
        });
        activeToast.onHidden.subscribe((/**
         * @param {?} response
         * @return {?}
         */
        (response) => {
            try {
                if (window.document.getElementById(source) != null) {
                    if (window.document.getElementById(source).getElementsByTagName('input')[0] != undefined) {
                        window.document.getElementById(source).getElementsByTagName('input')[0].focus();
                    }
                    else {
                        window.document.getElementById(source).focus();
                    }
                }
            }
            catch (ex) {
                console.log(ex);
            }
        }));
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibWVzc2FnZS5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvc2VydmljZXMvdG9hc3Rlci9tZXNzYWdlLnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSx5Q0FBeUMsQ0FBQztBQUNwRixPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQzNDLE9BQU8sRUFBZSxhQUFhLEVBQUUsTUFBTSxZQUFZLENBQUM7Ozs7QUFLeEQsTUFBTSxPQUFPLGNBQWM7Ozs7O0lBRXpCLFlBQ1UsTUFBcUIsRUFDckIsTUFBaUM7UUFEakMsV0FBTSxHQUFOLE1BQU0sQ0FBZTtRQUNyQixXQUFNLEdBQU4sTUFBTSxDQUEyQjtRQUgzQyxnQkFBVyxHQUFHLElBQUksQ0FBQztJQU9uQixDQUFDOzs7Ozs7SUFFRCxPQUFPLENBQUMsT0FBZSxFQUFFLE1BQWU7UUFDdEMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxPQUFPLENBQUMsT0FBTyxFQUFFLE1BQU0sRUFBRTtZQUNuQyxPQUFPLEVBQUUsUUFBUSxDQUFDLElBQUksQ0FBQyxNQUFNLENBQUMsYUFBYSxDQUFDLFFBQVEsQ0FBQyxrQkFBa0IsRUFBRSxDQUFDLENBQUM7WUFDM0UsYUFBYSxFQUFFLG9CQUFvQjtTQUNwQyxDQUFDLENBQUM7SUFDTCxDQUFDOzs7Ozs7O0lBRUQsS0FBSyxDQUFDLE9BQWUsRUFBRSxNQUFlLEVBQUUsTUFBZTs7WUFDakQsa0JBQWtCLEdBQUcsTUFBTTs7WUFFM0IsV0FBVyxHQUFHLElBQUksQ0FBQyxNQUFNLENBQUMsS0FBSyxDQUFDLE9BQU8sRUFBRSxNQUFNLEVBQUU7WUFDbkQsY0FBYyxFQUFFLElBQUk7WUFDcEIsYUFBYSxFQUFFLHNCQUFzQjtTQUV0QyxDQUFDO1FBQ0YsV0FBVyxDQUFDLFFBQVEsQ0FBQyxTQUFTOzs7O1FBQUMsQ0FBQyxRQUFRLEVBQUUsRUFBRTtZQUMxQyxJQUFJO2dCQUNGLElBQUksTUFBTSxDQUFDLFFBQVEsQ0FBQyxjQUFjLENBQUMsTUFBTSxDQUFDLElBQUksSUFBSSxFQUFFO29CQUNsRCxJQUFJLE1BQU0sQ0FBQyxRQUFRLENBQUMsY0FBYyxDQUFDLE1BQU0sQ0FBQyxDQUFDLG9CQUFvQixDQUFDLE9BQU8sQ0FBQyxDQUFDLENBQUMsQ0FBQyxJQUFJLFNBQVMsRUFBRTt3QkFDeEYsTUFBTSxDQUFDLFFBQVEsQ0FBQyxjQUFjLENBQUMsTUFBTSxDQUFDLENBQUMsb0JBQW9CLENBQUMsT0FBTyxDQUFDLENBQUMsQ0FBQyxDQUFDLENBQUMsS0FBSyxFQUFFLENBQUM7cUJBQ2pGO3lCQUNJO3dCQUNILE1BQU0sQ0FBQyxRQUFRLENBQUMsY0FBYyxDQUFDLE1BQU0sQ0FBQyxDQUFDLEtBQUssRUFBRSxDQUFDO3FCQUNoRDtpQkFDRjthQUNGO1lBQUMsT0FBTyxFQUFFLEVBQUU7Z0JBQ1gsT0FBTyxDQUFDLEdBQUcsQ0FBQyxFQUFFLENBQUMsQ0FBQzthQUNqQjtRQUVILENBQUMsRUFBQyxDQUFBO0lBQ0osQ0FBQzs7Ozs7O0lBRUQsT0FBTyxDQUFDLE9BQWUsRUFBRSxNQUFlO1FBQ3RDLElBQUksQ0FBQyxNQUFNLENBQUMsT0FBTyxDQUFDLE9BQU8sRUFBRSxNQUFNLEVBQUU7WUFDbkMsY0FBYyxFQUFFLElBQUk7WUFDcEIsYUFBYSxFQUFFLGdCQUFnQjtTQUNoQyxDQUFDLENBQUM7SUFDTCxDQUFDOzs7Ozs7SUFFRCxJQUFJLENBQUMsT0FBZSxFQUFFLE1BQWU7UUFDbkMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxJQUFJLENBQUMsT0FBTyxFQUFFLE1BQU0sRUFBRTtZQUNoQyxjQUFjLEVBQUUsSUFBSTtZQUNwQixhQUFhLEVBQUUsb0JBQW9CO1NBQ3BDLENBQUMsQ0FBQztJQUNMLENBQUM7Ozs7O0lBRUQsS0FBSyxDQUFDLE9BQWdCO1FBQ3BCLElBQUksQ0FBQyxNQUFNLENBQUMsS0FBSyxDQUFDLE9BQU8sQ0FBQyxDQUFDO0lBQzdCLENBQUM7Ozs7OztJQUVPLE1BQU0sQ0FBQyxPQUFlO0lBQzlCLENBQUM7OztZQWhFRixVQUFVLFNBQUM7Z0JBQ1YsVUFBVSxFQUFFLE1BQU07YUFDbkI7Ozs7WUFKcUIsYUFBYTtZQUYxQix5QkFBeUI7Ozs7O0lBUWhDLHFDQUFtQjs7Ozs7SUFFakIsZ0NBQTZCOzs7OztJQUM3QixnQ0FBeUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi8uLi9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgSW5qZWN0YWJsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBBY3RpdmVUb2FzdCwgVG9hc3RyU2VydmljZSB9IGZyb20gJ25neC10b2FzdHInO1xyXG5cclxuQEluamVjdGFibGUoe1xyXG4gIHByb3ZpZGVkSW46ICdyb290J1xyXG59KVxyXG5leHBvcnQgY2xhc3MgTWVzc2FnZVNlcnZpY2Uge1xyXG4gIHRvYXN0ZXJUaW1lID0gMjAwMDtcclxuICBjb25zdHJ1Y3RvcihcclxuICAgIHByaXZhdGUgdG9hc3RyOiBUb2FzdHJTZXJ2aWNlLFxyXG4gICAgcHJpdmF0ZSBjb25maWc6IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2VcclxuXHJcbiAgKSB7XHJcblxyXG4gIH1cclxuXHJcbiAgU3VjY2VzcyhtZXNzYWdlOiBzdHJpbmcsIGhlYWRlcj86IHN0cmluZykge1xyXG4gICAgdGhpcy50b2FzdHIuc3VjY2VzcyhtZXNzYWdlLCBoZWFkZXIsIHtcclxuICAgICAgdGltZU91dDogcGFyc2VJbnQodGhpcy5jb25maWcuY29uZmlnc2VydmljZS5TZXR0aW5ncy50b2FzdGVyRGlzcGxheVRpbWUsIDApLFxyXG4gICAgICBwb3NpdGlvbkNsYXNzOiAndG9hc3QtYm90dG9tLXJpZ2h0JyxcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgRXJyb3IobWVzc2FnZTogc3RyaW5nLCBoZWFkZXI/OiBzdHJpbmcsIHNvdXJjZT86IHN0cmluZykge1xyXG4gICAgdmFyIHRvYXN0ZXJEaXNwbGF5VGltZSA9IFwiMjAwMFwiO1xyXG5cclxuICAgIGxldCBhY3RpdmVUb2FzdCA9IHRoaXMudG9hc3RyLmVycm9yKG1lc3NhZ2UsIGhlYWRlciwge1xyXG4gICAgICBkaXNhYmxlVGltZU91dDogdHJ1ZSxcclxuICAgICAgcG9zaXRpb25DbGFzczogJ3RvYXN0LXRvcC1mdWxsLXdpZHRoJyxcclxuXHJcbiAgICB9KTtcclxuICAgIGFjdGl2ZVRvYXN0Lm9uSGlkZGVuLnN1YnNjcmliZSgocmVzcG9uc2UpID0+IHtcclxuICAgICAgdHJ5IHtcclxuICAgICAgICBpZiAod2luZG93LmRvY3VtZW50LmdldEVsZW1lbnRCeUlkKHNvdXJjZSkgIT0gbnVsbCkge1xyXG4gICAgICAgICAgaWYgKHdpbmRvdy5kb2N1bWVudC5nZXRFbGVtZW50QnlJZChzb3VyY2UpLmdldEVsZW1lbnRzQnlUYWdOYW1lKCdpbnB1dCcpWzBdICE9IHVuZGVmaW5lZCkge1xyXG4gICAgICAgICAgICB3aW5kb3cuZG9jdW1lbnQuZ2V0RWxlbWVudEJ5SWQoc291cmNlKS5nZXRFbGVtZW50c0J5VGFnTmFtZSgnaW5wdXQnKVswXS5mb2N1cygpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgZWxzZSB7XHJcbiAgICAgICAgICAgIHdpbmRvdy5kb2N1bWVudC5nZXRFbGVtZW50QnlJZChzb3VyY2UpLmZvY3VzKCk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9IGNhdGNoIChleCkge1xyXG4gICAgICAgIGNvbnNvbGUubG9nKGV4KTtcclxuICAgICAgfVxyXG5cclxuICAgIH0pXHJcbiAgfVxyXG5cclxuICBXYXJuaW5nKG1lc3NhZ2U6IHN0cmluZywgaGVhZGVyPzogc3RyaW5nKSB7XHJcbiAgICB0aGlzLnRvYXN0ci53YXJuaW5nKG1lc3NhZ2UsIGhlYWRlciwge1xyXG4gICAgICBkaXNhYmxlVGltZU91dDogdHJ1ZSxcclxuICAgICAgcG9zaXRpb25DbGFzczogJ3RvYXN0LXRvcC1mdWxsJyxcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgSW5mbyhtZXNzYWdlOiBzdHJpbmcsIGhlYWRlcj86IHN0cmluZykge1xyXG4gICAgdGhpcy50b2FzdHIuaW5mbyhtZXNzYWdlLCBoZWFkZXIsIHtcclxuICAgICAgZGlzYWJsZVRpbWVPdXQ6IHRydWUsXHJcbiAgICAgIHBvc2l0aW9uQ2xhc3M6ICd0b2FzdC1ib3R0b20tcmlnaHQnLFxyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBDbGVhcih0b2FzdElkPzogbnVtYmVyKSB7XHJcbiAgICB0aGlzLnRvYXN0ci5jbGVhcih0b2FzdElkKTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgQ3VzdG9tKG1lc3NhZ2U6IHN0cmluZykge1xyXG4gIH1cclxufVxyXG4iXX0=