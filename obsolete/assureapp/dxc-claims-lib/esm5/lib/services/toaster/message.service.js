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
     * @param {?=} source
     * @return {?}
     */
    MessageService.prototype.Error = /**
     * @param {?} message
     * @param {?=} header
     * @param {?=} source
     * @return {?}
     */
    function (message, header, source) {
        /** @type {?} */
        var toasterDisplayTime = "2000";
        /** @type {?} */
        var activeToast = this.toastr.error(message, header, {
            disableTimeOut: true,
            positionClass: 'toast-top-full-width',
        });
        activeToast.onHidden.subscribe((/**
         * @param {?} response
         * @return {?}
         */
        function (response) {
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibWVzc2FnZS5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvc2VydmljZXMvdG9hc3Rlci9tZXNzYWdlLnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSx5Q0FBeUMsQ0FBQztBQUNwRixPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQzNDLE9BQU8sRUFBZSxhQUFhLEVBQUUsTUFBTSxZQUFZLENBQUM7Ozs7QUFFeEQ7SUFLRSx3QkFDVSxNQUFxQixFQUNyQixNQUFpQztRQURqQyxXQUFNLEdBQU4sTUFBTSxDQUFlO1FBQ3JCLFdBQU0sR0FBTixNQUFNLENBQTJCO1FBSDNDLGdCQUFXLEdBQUcsSUFBSSxDQUFDO0lBT25CLENBQUM7Ozs7OztJQUVELGdDQUFPOzs7OztJQUFQLFVBQVEsT0FBZSxFQUFFLE1BQWU7UUFDdEMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxPQUFPLENBQUMsT0FBTyxFQUFFLE1BQU0sRUFBRTtZQUNuQyxPQUFPLEVBQUUsUUFBUSxDQUFDLElBQUksQ0FBQyxNQUFNLENBQUMsYUFBYSxDQUFDLFFBQVEsQ0FBQyxrQkFBa0IsRUFBRSxDQUFDLENBQUM7WUFDM0UsYUFBYSxFQUFFLG9CQUFvQjtTQUNwQyxDQUFDLENBQUM7SUFDTCxDQUFDOzs7Ozs7O0lBRUQsOEJBQUs7Ozs7OztJQUFMLFVBQU0sT0FBZSxFQUFFLE1BQWUsRUFBRSxNQUFlOztZQUNqRCxrQkFBa0IsR0FBRyxNQUFNOztZQUUzQixXQUFXLEdBQUcsSUFBSSxDQUFDLE1BQU0sQ0FBQyxLQUFLLENBQUMsT0FBTyxFQUFFLE1BQU0sRUFBRTtZQUNuRCxjQUFjLEVBQUUsSUFBSTtZQUNwQixhQUFhLEVBQUUsc0JBQXNCO1NBRXRDLENBQUM7UUFDRixXQUFXLENBQUMsUUFBUSxDQUFDLFNBQVM7Ozs7UUFBQyxVQUFDLFFBQVE7WUFDdEMsSUFBSTtnQkFDRixJQUFJLE1BQU0sQ0FBQyxRQUFRLENBQUMsY0FBYyxDQUFDLE1BQU0sQ0FBQyxJQUFJLElBQUksRUFBRTtvQkFDbEQsSUFBSSxNQUFNLENBQUMsUUFBUSxDQUFDLGNBQWMsQ0FBQyxNQUFNLENBQUMsQ0FBQyxvQkFBb0IsQ0FBQyxPQUFPLENBQUMsQ0FBQyxDQUFDLENBQUMsSUFBSSxTQUFTLEVBQUU7d0JBQ3hGLE1BQU0sQ0FBQyxRQUFRLENBQUMsY0FBYyxDQUFDLE1BQU0sQ0FBQyxDQUFDLG9CQUFvQixDQUFDLE9BQU8sQ0FBQyxDQUFDLENBQUMsQ0FBQyxDQUFDLEtBQUssRUFBRSxDQUFDO3FCQUNqRjt5QkFDSTt3QkFDSCxNQUFNLENBQUMsUUFBUSxDQUFDLGNBQWMsQ0FBQyxNQUFNLENBQUMsQ0FBQyxLQUFLLEVBQUUsQ0FBQztxQkFDaEQ7aUJBQ0Y7YUFDRjtZQUFDLE9BQU8sRUFBRSxFQUFFO2dCQUNYLE9BQU8sQ0FBQyxHQUFHLENBQUMsRUFBRSxDQUFDLENBQUM7YUFDakI7UUFFSCxDQUFDLEVBQUMsQ0FBQTtJQUNKLENBQUM7Ozs7OztJQUVELGdDQUFPOzs7OztJQUFQLFVBQVEsT0FBZSxFQUFFLE1BQWU7UUFDdEMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxPQUFPLENBQUMsT0FBTyxFQUFFLE1BQU0sRUFBRTtZQUNuQyxjQUFjLEVBQUUsSUFBSTtZQUNwQixhQUFhLEVBQUUsZ0JBQWdCO1NBQ2hDLENBQUMsQ0FBQztJQUNMLENBQUM7Ozs7OztJQUVELDZCQUFJOzs7OztJQUFKLFVBQUssT0FBZSxFQUFFLE1BQWU7UUFDbkMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxJQUFJLENBQUMsT0FBTyxFQUFFLE1BQU0sRUFBRTtZQUNoQyxjQUFjLEVBQUUsSUFBSTtZQUNwQixhQUFhLEVBQUUsb0JBQW9CO1NBQ3BDLENBQUMsQ0FBQztJQUNMLENBQUM7Ozs7O0lBRUQsOEJBQUs7Ozs7SUFBTCxVQUFNLE9BQWdCO1FBQ3BCLElBQUksQ0FBQyxNQUFNLENBQUMsS0FBSyxDQUFDLE9BQU8sQ0FBQyxDQUFDO0lBQzdCLENBQUM7Ozs7OztJQUVPLCtCQUFNOzs7OztJQUFkLFVBQWUsT0FBZTtJQUM5QixDQUFDOztnQkFoRUYsVUFBVSxTQUFDO29CQUNWLFVBQVUsRUFBRSxNQUFNO2lCQUNuQjs7OztnQkFKcUIsYUFBYTtnQkFGMUIseUJBQXlCOzs7eUJBQWxDO0NBcUVDLEFBakVELElBaUVDO1NBOURZLGNBQWM7OztJQUN6QixxQ0FBbUI7Ozs7O0lBRWpCLGdDQUE2Qjs7Ozs7SUFDN0IsZ0NBQXlDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSB9IGZyb20gJy4vLi4vc3RhcnR1cC9jb25maWd1cmF0aW9uc2V0dXAuc2VydmljZSc7XHJcbmltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgQWN0aXZlVG9hc3QsIFRvYXN0clNlcnZpY2UgfSBmcm9tICduZ3gtdG9hc3RyJztcclxuXHJcbkBJbmplY3RhYmxlKHtcclxuICBwcm92aWRlZEluOiAncm9vdCdcclxufSlcclxuZXhwb3J0IGNsYXNzIE1lc3NhZ2VTZXJ2aWNlIHtcclxuICB0b2FzdGVyVGltZSA9IDIwMDA7XHJcbiAgY29uc3RydWN0b3IoXHJcbiAgICBwcml2YXRlIHRvYXN0cjogVG9hc3RyU2VydmljZSxcclxuICAgIHByaXZhdGUgY29uZmlnOiBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlXHJcblxyXG4gICkge1xyXG5cclxuICB9XHJcblxyXG4gIFN1Y2Nlc3MobWVzc2FnZTogc3RyaW5nLCBoZWFkZXI/OiBzdHJpbmcpIHtcclxuICAgIHRoaXMudG9hc3RyLnN1Y2Nlc3MobWVzc2FnZSwgaGVhZGVyLCB7XHJcbiAgICAgIHRpbWVPdXQ6IHBhcnNlSW50KHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UuU2V0dGluZ3MudG9hc3RlckRpc3BsYXlUaW1lLCAwKSxcclxuICAgICAgcG9zaXRpb25DbGFzczogJ3RvYXN0LWJvdHRvbS1yaWdodCcsXHJcbiAgICB9KTtcclxuICB9XHJcblxyXG4gIEVycm9yKG1lc3NhZ2U6IHN0cmluZywgaGVhZGVyPzogc3RyaW5nLCBzb3VyY2U/OiBzdHJpbmcpIHtcclxuICAgIHZhciB0b2FzdGVyRGlzcGxheVRpbWUgPSBcIjIwMDBcIjtcclxuXHJcbiAgICBsZXQgYWN0aXZlVG9hc3QgPSB0aGlzLnRvYXN0ci5lcnJvcihtZXNzYWdlLCBoZWFkZXIsIHtcclxuICAgICAgZGlzYWJsZVRpbWVPdXQ6IHRydWUsXHJcbiAgICAgIHBvc2l0aW9uQ2xhc3M6ICd0b2FzdC10b3AtZnVsbC13aWR0aCcsXHJcblxyXG4gICAgfSk7XHJcbiAgICBhY3RpdmVUb2FzdC5vbkhpZGRlbi5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgIHRyeSB7XHJcbiAgICAgICAgaWYgKHdpbmRvdy5kb2N1bWVudC5nZXRFbGVtZW50QnlJZChzb3VyY2UpICE9IG51bGwpIHtcclxuICAgICAgICAgIGlmICh3aW5kb3cuZG9jdW1lbnQuZ2V0RWxlbWVudEJ5SWQoc291cmNlKS5nZXRFbGVtZW50c0J5VGFnTmFtZSgnaW5wdXQnKVswXSAhPSB1bmRlZmluZWQpIHtcclxuICAgICAgICAgICAgd2luZG93LmRvY3VtZW50LmdldEVsZW1lbnRCeUlkKHNvdXJjZSkuZ2V0RWxlbWVudHNCeVRhZ05hbWUoJ2lucHV0JylbMF0uZm9jdXMoKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIGVsc2Uge1xyXG4gICAgICAgICAgICB3aW5kb3cuZG9jdW1lbnQuZ2V0RWxlbWVudEJ5SWQoc291cmNlKS5mb2N1cygpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfSBjYXRjaCAoZXgpIHtcclxuICAgICAgICBjb25zb2xlLmxvZyhleCk7XHJcbiAgICAgIH1cclxuXHJcbiAgICB9KVxyXG4gIH1cclxuXHJcbiAgV2FybmluZyhtZXNzYWdlOiBzdHJpbmcsIGhlYWRlcj86IHN0cmluZykge1xyXG4gICAgdGhpcy50b2FzdHIud2FybmluZyhtZXNzYWdlLCBoZWFkZXIsIHtcclxuICAgICAgZGlzYWJsZVRpbWVPdXQ6IHRydWUsXHJcbiAgICAgIHBvc2l0aW9uQ2xhc3M6ICd0b2FzdC10b3AtZnVsbCcsXHJcbiAgICB9KTtcclxuICB9XHJcblxyXG4gIEluZm8obWVzc2FnZTogc3RyaW5nLCBoZWFkZXI/OiBzdHJpbmcpIHtcclxuICAgIHRoaXMudG9hc3RyLmluZm8obWVzc2FnZSwgaGVhZGVyLCB7XHJcbiAgICAgIGRpc2FibGVUaW1lT3V0OiB0cnVlLFxyXG4gICAgICBwb3NpdGlvbkNsYXNzOiAndG9hc3QtYm90dG9tLXJpZ2h0JyxcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgQ2xlYXIodG9hc3RJZD86IG51bWJlcikge1xyXG4gICAgdGhpcy50b2FzdHIuY2xlYXIodG9hc3RJZCk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIEN1c3RvbShtZXNzYWdlOiBzdHJpbmcpIHtcclxuICB9XHJcbn1cclxuIl19