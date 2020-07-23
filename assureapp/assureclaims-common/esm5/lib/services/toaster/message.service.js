/**
 * @fileoverview added by tsickle
 * Generated from: lib/services/toaster/message.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Injectable } from '@angular/core';
import { ToastrService } from 'ngx-toastr';
import * as i0 from "@angular/core";
import * as i1 from "ngx-toastr";
var MessageService = /** @class */ (function () {
    function MessageService(toastr) {
        this.toastr = toastr;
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
            disableTimeOut: true,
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
        { type: ToastrService }
    ]; };
    /** @nocollapse */ MessageService.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function MessageService_Factory() { return new MessageService(i0.ɵɵinject(i1.ToastrService)); }, token: MessageService, providedIn: "root" });
    return MessageService;
}());
export { MessageService };
if (false) {
    /**
     * @type {?}
     * @private
     */
    MessageService.prototype.toastr;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibWVzc2FnZS5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vYXNzdXJlY2xhaW1zLWNvbW1vbi8iLCJzb3VyY2VzIjpbImxpYi9zZXJ2aWNlcy90b2FzdGVyL21lc3NhZ2Uuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDM0MsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLFlBQVksQ0FBQzs7O0FBRTNDO0lBS0Usd0JBQ1UsTUFBcUI7UUFBckIsV0FBTSxHQUFOLE1BQU0sQ0FBZTtJQUUvQixDQUFDOzs7Ozs7SUFFRCxnQ0FBTzs7Ozs7SUFBUCxVQUFRLE9BQWUsRUFBRSxNQUFlO1FBQ3RDLElBQUksQ0FBQyxNQUFNLENBQUMsT0FBTyxDQUFDLE9BQU8sRUFBRSxNQUFNLEVBQUU7WUFDbkMsY0FBYyxFQUFFLElBQUk7WUFDcEIsYUFBYSxFQUFFLG9CQUFvQjtTQUNwQyxDQUFDLENBQUM7SUFDTCxDQUFDOzs7Ozs7SUFFRCw4QkFBSzs7Ozs7SUFBTCxVQUFNLE9BQWUsRUFBRSxNQUFlO1FBQ3BDLElBQUksQ0FBQyxNQUFNLENBQUMsS0FBSyxDQUFDLE9BQU8sRUFBRSxNQUFNLEVBQUU7WUFDakMsY0FBYyxFQUFFLElBQUk7WUFDcEIsYUFBYSxFQUFFLHNCQUFzQjtTQUN0QyxDQUFDLENBQUM7SUFDTCxDQUFDOzs7Ozs7SUFFRCxnQ0FBTzs7Ozs7SUFBUCxVQUFRLE9BQWUsRUFBRSxNQUFlO1FBQ3RDLElBQUksQ0FBQyxNQUFNLENBQUMsT0FBTyxDQUFDLE9BQU8sRUFBRSxNQUFNLEVBQUU7WUFDbkMsY0FBYyxFQUFFLElBQUk7WUFDcEIsYUFBYSxFQUFFLGdCQUFnQjtTQUNoQyxDQUFDLENBQUM7SUFDTCxDQUFDOzs7Ozs7SUFFRCw2QkFBSTs7Ozs7SUFBSixVQUFLLE9BQWUsRUFBRSxNQUFlO1FBQ25DLElBQUksQ0FBQyxNQUFNLENBQUMsSUFBSSxDQUFDLE9BQU8sRUFBRSxNQUFNLEVBQUU7WUFDaEMsY0FBYyxFQUFFLElBQUk7WUFDcEIsYUFBYSxFQUFFLG9CQUFvQjtTQUNwQyxDQUFDLENBQUM7SUFDTCxDQUFDOzs7Ozs7SUFFTywrQkFBTTs7Ozs7SUFBZCxVQUFlLE9BQWU7SUFDOUIsQ0FBQzs7Z0JBdkNGLFVBQVUsU0FBQztvQkFDVixVQUFVLEVBQUUsTUFBTTtpQkFDbkI7Ozs7Z0JBSlEsYUFBYTs7O3lCQUR0QjtDQTJDQyxBQXhDRCxJQXdDQztTQXJDWSxjQUFjOzs7Ozs7SUFHdkIsZ0NBQTZCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgSW5qZWN0YWJsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBUb2FzdHJTZXJ2aWNlIH0gZnJvbSAnbmd4LXRvYXN0cic7XHJcblxyXG5ASW5qZWN0YWJsZSh7XHJcbiAgcHJvdmlkZWRJbjogJ3Jvb3QnXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBNZXNzYWdlU2VydmljZSB7XHJcblxyXG4gIGNvbnN0cnVjdG9yKFxyXG4gICAgcHJpdmF0ZSB0b2FzdHI6IFRvYXN0clNlcnZpY2VcclxuICApIHtcclxuICB9XHJcblxyXG4gIFN1Y2Nlc3MobWVzc2FnZTogc3RyaW5nLCBoZWFkZXI/OiBzdHJpbmcpIHtcclxuICAgIHRoaXMudG9hc3RyLnN1Y2Nlc3MobWVzc2FnZSwgaGVhZGVyLCB7XHJcbiAgICAgIGRpc2FibGVUaW1lT3V0OiB0cnVlLFxyXG4gICAgICBwb3NpdGlvbkNsYXNzOiAndG9hc3QtYm90dG9tLXJpZ2h0JyxcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgRXJyb3IobWVzc2FnZTogc3RyaW5nLCBoZWFkZXI/OiBzdHJpbmcpIHtcclxuICAgIHRoaXMudG9hc3RyLmVycm9yKG1lc3NhZ2UsIGhlYWRlciwge1xyXG4gICAgICBkaXNhYmxlVGltZU91dDogdHJ1ZSxcclxuICAgICAgcG9zaXRpb25DbGFzczogJ3RvYXN0LXRvcC1mdWxsLXdpZHRoJyxcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgV2FybmluZyhtZXNzYWdlOiBzdHJpbmcsIGhlYWRlcj86IHN0cmluZykge1xyXG4gICAgdGhpcy50b2FzdHIud2FybmluZyhtZXNzYWdlLCBoZWFkZXIsIHtcclxuICAgICAgZGlzYWJsZVRpbWVPdXQ6IHRydWUsXHJcbiAgICAgIHBvc2l0aW9uQ2xhc3M6ICd0b2FzdC10b3AtZnVsbCcsXHJcbiAgICB9KTtcclxuICB9XHJcblxyXG4gIEluZm8obWVzc2FnZTogc3RyaW5nLCBoZWFkZXI/OiBzdHJpbmcpIHtcclxuICAgIHRoaXMudG9hc3RyLmluZm8obWVzc2FnZSwgaGVhZGVyLCB7XHJcbiAgICAgIGRpc2FibGVUaW1lT3V0OiB0cnVlLFxyXG4gICAgICBwb3NpdGlvbkNsYXNzOiAndG9hc3QtYm90dG9tLXJpZ2h0JyxcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBDdXN0b20obWVzc2FnZTogc3RyaW5nKSB7XHJcbiAgfVxyXG59XHJcbiJdfQ==