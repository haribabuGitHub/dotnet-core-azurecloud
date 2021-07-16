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
var MessageService = /** @class */ (function () {
    function MessageService(toastr, config) {
        this.toastr = toastr;
        this.config = config;
        this.toasterTime = 2000;
    }
    /**
     * @param {?} message
     * @param {?=} header
     * @return {?}
     */
    MessageService.prototype.Success = /**
     * @param {?} message
     * @param {?=} header
     * @return {?}
     */
    function (message, header) {
        this.toastr.success(message, header, {
            timeOut: parseInt(this.config.configservice.Settings.toasterDisplayTime, 0),
            positionClass: 'toast-bottom-right',
        });
    };
    /**
     * @param {?} message
     * @param {?=} header
     * @return {?}
     */
    MessageService.prototype.Error = /**
     * @param {?} message
     * @param {?=} header
     * @return {?}
     */
    function (message, header) {
        this.toastr.error(message, header, {
            disableTimeOut: true,
            positionClass: 'toast-top-full-width',
        });
    };
    /**
     * @param {?} message
     * @param {?=} header
     * @return {?}
     */
    MessageService.prototype.Warning = /**
     * @param {?} message
     * @param {?=} header
     * @return {?}
     */
    function (message, header) {
        this.toastr.warning(message, header, {
            disableTimeOut: true,
            positionClass: 'toast-top-full',
        });
    };
    /**
     * @param {?} message
     * @param {?=} header
     * @return {?}
     */
    MessageService.prototype.Info = /**
     * @param {?} message
     * @param {?=} header
     * @return {?}
     */
    function (message, header) {
        this.toastr.info(message, header, {
            disableTimeOut: true,
            positionClass: 'toast-bottom-right',
        });
    };
    /**
     * @param {?=} toastId
     * @return {?}
     */
    MessageService.prototype.Clear = /**
     * @param {?=} toastId
     * @return {?}
     */
    function (toastId) {
        this.toastr.clear(toastId);
    };
    /**
     * @private
     * @param {?} message
     * @return {?}
     */
    MessageService.prototype.Custom = /**
     * @private
     * @param {?} message
     * @return {?}
     */
    function (message) {
    };
    MessageService.decorators = [
        { type: Injectable, args: [{
                    providedIn: 'root'
                },] }
    ];
    /** @nocollapse */
    MessageService.ctorParameters = function () { return [
        { type: ToastrService },
        { type: ConfigurationsetupService }
    ]; };
    /** @nocollapse */ MessageService.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function MessageService_Factory() { return new MessageService(i0.ɵɵinject(i1.ToastrService), i0.ɵɵinject(i2.ConfigurationsetupService)); }, token: MessageService, providedIn: "root" });
    return MessageService;
}());
export { MessageService };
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibWVzc2FnZS5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvc2VydmljZXMvdG9hc3Rlci9tZXNzYWdlLnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSx5Q0FBeUMsQ0FBQztBQUNwRixPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQzNDLE9BQU8sRUFBRSxhQUFhLEVBQUUsTUFBTSxZQUFZLENBQUM7Ozs7QUFFM0M7SUFLRSx3QkFDVSxNQUFxQixFQUNyQixNQUFpQztRQURqQyxXQUFNLEdBQU4sTUFBTSxDQUFlO1FBQ3JCLFdBQU0sR0FBTixNQUFNLENBQTJCO1FBSDNDLGdCQUFXLEdBQUcsSUFBSSxDQUFDO0lBT25CLENBQUM7Ozs7OztJQUVELGdDQUFPOzs7OztJQUFQLFVBQVEsT0FBZSxFQUFFLE1BQWU7UUFDdEMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxPQUFPLENBQUMsT0FBTyxFQUFFLE1BQU0sRUFBRTtZQUNuQyxPQUFPLEVBQUUsUUFBUSxDQUFDLElBQUksQ0FBQyxNQUFNLENBQUMsYUFBYSxDQUFDLFFBQVEsQ0FBQyxrQkFBa0IsRUFBRSxDQUFDLENBQUM7WUFDM0UsYUFBYSxFQUFFLG9CQUFvQjtTQUNwQyxDQUFDLENBQUM7SUFDTCxDQUFDOzs7Ozs7SUFFRCw4QkFBSzs7Ozs7SUFBTCxVQUFNLE9BQWUsRUFBRSxNQUFlO1FBQ3BDLElBQUksQ0FBQyxNQUFNLENBQUMsS0FBSyxDQUFDLE9BQU8sRUFBRSxNQUFNLEVBQUU7WUFDakMsY0FBYyxFQUFFLElBQUk7WUFDcEIsYUFBYSxFQUFFLHNCQUFzQjtTQUN0QyxDQUFDLENBQUM7SUFDTCxDQUFDOzs7Ozs7SUFFRCxnQ0FBTzs7Ozs7SUFBUCxVQUFRLE9BQWUsRUFBRSxNQUFlO1FBQ3RDLElBQUksQ0FBQyxNQUFNLENBQUMsT0FBTyxDQUFDLE9BQU8sRUFBRSxNQUFNLEVBQUU7WUFDbkMsY0FBYyxFQUFFLElBQUk7WUFDcEIsYUFBYSxFQUFFLGdCQUFnQjtTQUNoQyxDQUFDLENBQUM7SUFDTCxDQUFDOzs7Ozs7SUFFRCw2QkFBSTs7Ozs7SUFBSixVQUFLLE9BQWUsRUFBRSxNQUFlO1FBQ25DLElBQUksQ0FBQyxNQUFNLENBQUMsSUFBSSxDQUFDLE9BQU8sRUFBRSxNQUFNLEVBQUU7WUFDaEMsY0FBYyxFQUFFLElBQUk7WUFDcEIsYUFBYSxFQUFFLG9CQUFvQjtTQUNwQyxDQUFDLENBQUM7SUFDTCxDQUFDOzs7OztJQUVELDhCQUFLOzs7O0lBQUwsVUFBTSxPQUFnQjtRQUNwQixJQUFJLENBQUMsTUFBTSxDQUFDLEtBQUssQ0FBQyxPQUFPLENBQUMsQ0FBQztJQUM3QixDQUFDOzs7Ozs7SUFFTywrQkFBTTs7Ozs7SUFBZCxVQUFlLE9BQWU7SUFDOUIsQ0FBQzs7Z0JBOUNGLFVBQVUsU0FBQztvQkFDVixVQUFVLEVBQUUsTUFBTTtpQkFDbkI7Ozs7Z0JBSlEsYUFBYTtnQkFGYix5QkFBeUI7Ozt5QkFBbEM7Q0FtREMsQUEvQ0QsSUErQ0M7U0E1Q1ksY0FBYzs7O0lBQ3pCLHFDQUFtQjs7Ozs7SUFFakIsZ0NBQTZCOzs7OztJQUM3QixnQ0FBeUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi8uLi9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgSW5qZWN0YWJsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBUb2FzdHJTZXJ2aWNlIH0gZnJvbSAnbmd4LXRvYXN0cic7XHJcblxyXG5ASW5qZWN0YWJsZSh7XHJcbiAgcHJvdmlkZWRJbjogJ3Jvb3QnXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBNZXNzYWdlU2VydmljZSB7XHJcbiAgdG9hc3RlclRpbWUgPSAyMDAwO1xyXG4gIGNvbnN0cnVjdG9yKFxyXG4gICAgcHJpdmF0ZSB0b2FzdHI6IFRvYXN0clNlcnZpY2UsXHJcbiAgICBwcml2YXRlIGNvbmZpZzogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZVxyXG5cclxuICApIHtcclxuXHJcbiAgfVxyXG5cclxuICBTdWNjZXNzKG1lc3NhZ2U6IHN0cmluZywgaGVhZGVyPzogc3RyaW5nKSB7XHJcbiAgICB0aGlzLnRvYXN0ci5zdWNjZXNzKG1lc3NhZ2UsIGhlYWRlciwge1xyXG4gICAgICB0aW1lT3V0OiBwYXJzZUludCh0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlNldHRpbmdzLnRvYXN0ZXJEaXNwbGF5VGltZSwgMCksXHJcbiAgICAgIHBvc2l0aW9uQ2xhc3M6ICd0b2FzdC1ib3R0b20tcmlnaHQnLFxyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBFcnJvcihtZXNzYWdlOiBzdHJpbmcsIGhlYWRlcj86IHN0cmluZykge1xyXG4gICAgdGhpcy50b2FzdHIuZXJyb3IobWVzc2FnZSwgaGVhZGVyLCB7XHJcbiAgICAgIGRpc2FibGVUaW1lT3V0OiB0cnVlLFxyXG4gICAgICBwb3NpdGlvbkNsYXNzOiAndG9hc3QtdG9wLWZ1bGwtd2lkdGgnLFxyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBXYXJuaW5nKG1lc3NhZ2U6IHN0cmluZywgaGVhZGVyPzogc3RyaW5nKSB7XHJcbiAgICB0aGlzLnRvYXN0ci53YXJuaW5nKG1lc3NhZ2UsIGhlYWRlciwge1xyXG4gICAgICBkaXNhYmxlVGltZU91dDogdHJ1ZSxcclxuICAgICAgcG9zaXRpb25DbGFzczogJ3RvYXN0LXRvcC1mdWxsJyxcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgSW5mbyhtZXNzYWdlOiBzdHJpbmcsIGhlYWRlcj86IHN0cmluZykge1xyXG4gICAgdGhpcy50b2FzdHIuaW5mbyhtZXNzYWdlLCBoZWFkZXIsIHtcclxuICAgICAgZGlzYWJsZVRpbWVPdXQ6IHRydWUsXHJcbiAgICAgIHBvc2l0aW9uQ2xhc3M6ICd0b2FzdC1ib3R0b20tcmlnaHQnLFxyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBDbGVhcih0b2FzdElkPzogbnVtYmVyKXtcclxuICAgIHRoaXMudG9hc3RyLmNsZWFyKHRvYXN0SWQpO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBDdXN0b20obWVzc2FnZTogc3RyaW5nKSB7XHJcbiAgfVxyXG59XHJcbiJdfQ==