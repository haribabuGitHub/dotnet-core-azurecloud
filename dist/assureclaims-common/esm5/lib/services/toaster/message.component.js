/**
 * @fileoverview added by tsickle
 * Generated from: lib/services/toaster/message.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { animate, keyframes, state, style, transition, trigger } from '@angular/animations';
import { Component } from '@angular/core';
import { Toast, ToastrService, ToastPackage } from 'ngx-toastr';
var MessageToast = /** @class */ (function (_super) {
    tslib_1.__extends(MessageToast, _super);
    // constructor is only necessary when not using AoT
    function MessageToast(toastrService, toastPackage) {
        var _this = _super.call(this, toastrService, toastPackage) || this;
        _this.toastrService = toastrService;
        _this.toastPackage = toastPackage;
        // used for demo purposes
        _this.undoString = 'undo';
        return _this;
    }
    /**
     * @param {?} event
     * @return {?}
     */
    MessageToast.prototype.action = /**
     * @param {?} event
     * @return {?}
     */
    function (event) {
        event.stopPropagation();
        this.undoString = 'undid';
        this.toastPackage.triggerAction();
        return false;
    };
    MessageToast.decorators = [
        { type: Component, args: [{
                    selector: '[pink-toast-component]',
                    template: "\n  <div class=\"row\" [style.display]=\"state.value === 'inactive' ? 'none' : ''\">\n    <div class=\"col-9\">\n      <div *ngIf=\"title\" [class]=\"options.titleClass\" [attr.aria-label]=\"title\">\n        {{ title }}\n      </div>\n      <div *ngIf=\"message && options.enableHtml\" role=\"alert\" aria-live=\"polite\"\n        [class]=\"options.messageClass\" [innerHTML]=\"message\">\n      </div>\n      <div *ngIf=\"message && !options.enableHtml\" role=\"alert\" aria-live=\"polite\"\n        [class]=\"options.messageClass\" [attr.aria-label]=\"message\">\n        {{ message }}\n      </div>\n    </div>\n    <div class=\"col-3 text-right\">\n      <!-- <a *ngIf=\"!options.closeButton\" class=\"btn btn-pink btn-sm\" (click)=\"action($event)\">\n        {{ undoString }}\n      </a> -->\n      <a *ngIf=\"options.closeButton\" (click)=\"remove()\" class=\"btn btn-pink btn-sm\">\n        close\n      </a>\n    </div>\n  </div>\n  <div *ngIf=\"options.progressBar\">\n    <div class=\"toast-progress\" [style.width]=\"width + '%'\"></div>\n  </div>\n  ",
                    animations: [
                        trigger('flyInOut', [
                            state('inactive', style({
                                opacity: 0,
                            })),
                            transition('inactive => active', animate('400ms ease-out', keyframes([
                                style({
                                    transform: 'translate3d(100%, 0, 0) skewX(-30deg)',
                                    opacity: 0,
                                }),
                                style({
                                    transform: 'skewX(20deg)',
                                    opacity: 1,
                                }),
                                style({
                                    transform: 'skewX(-5deg)',
                                    opacity: 1,
                                }),
                                style({
                                    transform: 'none',
                                    opacity: 1,
                                }),
                            ]))),
                            transition('active => removed', animate('400ms ease-out', keyframes([
                                style({
                                    opacity: 1,
                                }),
                                style({
                                    transform: 'translate3d(100%, 0, 0) skewX(30deg)',
                                    opacity: 0,
                                }),
                            ]))),
                        ]),
                    ],
                    preserveWhitespaces: false,
                    styles: ["\n    :host {\n      /* background-color: #cb2431; */\n      position: relative;\n      overflow: hidden;\n      margin: 0 0 6px;\n      padding: 10px 10px 10px 10px;\n      width: 300px;\n      border-radius: 3px 3px 3px 3px;\n      color: #FFFFFF;\n      pointer-events: all;\n      cursor: pointer;\n    }\n    .btn-pink {\n      -webkit-backface-visibility: hidden;\n      -webkit-transform: translateZ(0);\n    }\n  "]
                }] }
    ];
    /** @nocollapse */
    MessageToast.ctorParameters = function () { return [
        { type: ToastrService },
        { type: ToastPackage }
    ]; };
    return MessageToast;
}(Toast));
export { MessageToast };
if (false) {
    /** @type {?} */
    MessageToast.prototype.undoString;
    /**
     * @type {?}
     * @protected
     */
    MessageToast.prototype.toastrService;
    /** @type {?} */
    MessageToast.prototype.toastPackage;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibWVzc2FnZS5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL3NlcnZpY2VzL3RvYXN0ZXIvbWVzc2FnZS5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7O0FBQUEsT0FBTyxFQUNMLE9BQU8sRUFDUCxTQUFTLEVBQ1QsS0FBSyxFQUNMLEtBQUssRUFDTCxVQUFVLEVBQ1YsT0FBTyxFQUNSLE1BQU0scUJBQXFCLENBQUM7QUFDN0IsT0FBTyxFQUFFLFNBQVMsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUUxQyxPQUFPLEVBQUUsS0FBSyxFQUFFLGFBQWEsRUFBRSxZQUFZLEVBQUUsTUFBTSxZQUFZLENBQUM7QUFFaEU7SUFtRmtDLHdDQUFLO0lBSXJDLG1EQUFtRDtJQUNuRCxzQkFDWSxhQUE0QixFQUMvQixZQUEwQjtRQUZuQyxZQUlFLGtCQUFNLGFBQWEsRUFBRSxZQUFZLENBQUMsU0FDbkM7UUFKVyxtQkFBYSxHQUFiLGFBQWEsQ0FBZTtRQUMvQixrQkFBWSxHQUFaLFlBQVksQ0FBYzs7UUFMbkMsZ0JBQVUsR0FBRyxNQUFNLENBQUM7O0lBUXBCLENBQUM7Ozs7O0lBRUQsNkJBQU07Ozs7SUFBTixVQUFPLEtBQVk7UUFDakIsS0FBSyxDQUFDLGVBQWUsRUFBRSxDQUFDO1FBQ3hCLElBQUksQ0FBQyxVQUFVLEdBQUcsT0FBTyxDQUFDO1FBQzFCLElBQUksQ0FBQyxZQUFZLENBQUMsYUFBYSxFQUFFLENBQUM7UUFDbEMsT0FBTyxLQUFLLENBQUM7SUFDZixDQUFDOztnQkFwR0YsU0FBUyxTQUFDO29CQUNULFFBQVEsRUFBRSx3QkFBd0I7b0JBbUJsQyxRQUFRLEVBQUUsMGlDQTBCVDtvQkFDRCxVQUFVLEVBQUU7d0JBQ1YsT0FBTyxDQUFDLFVBQVUsRUFBRTs0QkFDbEIsS0FBSyxDQUFDLFVBQVUsRUFBRSxLQUFLLENBQUM7Z0NBQ3RCLE9BQU8sRUFBRSxDQUFDOzZCQUNYLENBQUMsQ0FBQzs0QkFDSCxVQUFVLENBQUMsb0JBQW9CLEVBQUUsT0FBTyxDQUFDLGdCQUFnQixFQUFFLFNBQVMsQ0FBQztnQ0FDbkUsS0FBSyxDQUFDO29DQUNKLFNBQVMsRUFBRSx1Q0FBdUM7b0NBQ2xELE9BQU8sRUFBRSxDQUFDO2lDQUNYLENBQUM7Z0NBQ0YsS0FBSyxDQUFDO29DQUNKLFNBQVMsRUFBRSxjQUFjO29DQUN6QixPQUFPLEVBQUUsQ0FBQztpQ0FDWCxDQUFDO2dDQUNGLEtBQUssQ0FBQztvQ0FDSixTQUFTLEVBQUUsY0FBYztvQ0FDekIsT0FBTyxFQUFFLENBQUM7aUNBQ1gsQ0FBQztnQ0FDRixLQUFLLENBQUM7b0NBQ0osU0FBUyxFQUFFLE1BQU07b0NBQ2pCLE9BQU8sRUFBRSxDQUFDO2lDQUNYLENBQUM7NkJBQ0gsQ0FBQyxDQUFDLENBQUM7NEJBQ0osVUFBVSxDQUFDLG1CQUFtQixFQUFFLE9BQU8sQ0FBQyxnQkFBZ0IsRUFBRSxTQUFTLENBQUM7Z0NBQ2xFLEtBQUssQ0FBQztvQ0FDSixPQUFPLEVBQUUsQ0FBQztpQ0FDWCxDQUFDO2dDQUNGLEtBQUssQ0FBQztvQ0FDSixTQUFTLEVBQUUsc0NBQXNDO29DQUNqRCxPQUFPLEVBQUUsQ0FBQztpQ0FDWCxDQUFDOzZCQUNILENBQUMsQ0FBQyxDQUFDO3lCQUNMLENBQUM7cUJBQ0g7b0JBQ0QsbUJBQW1CLEVBQUUsS0FBSzs2QkEvRWpCLHVhQWlCUjtpQkErREY7Ozs7Z0JBcEZlLGFBQWE7Z0JBQUUsWUFBWTs7SUF1RzNDLG1CQUFDO0NBQUEsQUFyR0QsQ0FtRmtDLEtBQUssR0FrQnRDO1NBbEJZLFlBQVk7OztJQUV2QixrQ0FBb0I7Ozs7O0lBSWxCLHFDQUFzQzs7SUFDdEMsb0NBQWlDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBhbmltYXRlLFxyXG4gIGtleWZyYW1lcyxcclxuICBzdGF0ZSxcclxuICBzdHlsZSxcclxuICB0cmFuc2l0aW9uLFxyXG4gIHRyaWdnZXJcclxufSBmcm9tICdAYW5ndWxhci9hbmltYXRpb25zJztcclxuaW1wb3J0IHsgQ29tcG9uZW50IH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcblxyXG5pbXBvcnQgeyBUb2FzdCwgVG9hc3RyU2VydmljZSwgVG9hc3RQYWNrYWdlIH0gZnJvbSAnbmd4LXRvYXN0cic7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ1twaW5rLXRvYXN0LWNvbXBvbmVudF0nLFxyXG4gIHN0eWxlczogW2BcclxuICAgIDpob3N0IHtcclxuICAgICAgLyogYmFja2dyb3VuZC1jb2xvcjogI2NiMjQzMTsgKi9cclxuICAgICAgcG9zaXRpb246IHJlbGF0aXZlO1xyXG4gICAgICBvdmVyZmxvdzogaGlkZGVuO1xyXG4gICAgICBtYXJnaW46IDAgMCA2cHg7XHJcbiAgICAgIHBhZGRpbmc6IDEwcHggMTBweCAxMHB4IDEwcHg7XHJcbiAgICAgIHdpZHRoOiAzMDBweDtcclxuICAgICAgYm9yZGVyLXJhZGl1czogM3B4IDNweCAzcHggM3B4O1xyXG4gICAgICBjb2xvcjogI0ZGRkZGRjtcclxuICAgICAgcG9pbnRlci1ldmVudHM6IGFsbDtcclxuICAgICAgY3Vyc29yOiBwb2ludGVyO1xyXG4gICAgfVxyXG4gICAgLmJ0bi1waW5rIHtcclxuICAgICAgLXdlYmtpdC1iYWNrZmFjZS12aXNpYmlsaXR5OiBoaWRkZW47XHJcbiAgICAgIC13ZWJraXQtdHJhbnNmb3JtOiB0cmFuc2xhdGVaKDApO1xyXG4gICAgfVxyXG4gIGBdLFxyXG4gIHRlbXBsYXRlOiBgXHJcbiAgPGRpdiBjbGFzcz1cInJvd1wiIFtzdHlsZS5kaXNwbGF5XT1cInN0YXRlLnZhbHVlID09PSAnaW5hY3RpdmUnID8gJ25vbmUnIDogJydcIj5cclxuICAgIDxkaXYgY2xhc3M9XCJjb2wtOVwiPlxyXG4gICAgICA8ZGl2ICpuZ0lmPVwidGl0bGVcIiBbY2xhc3NdPVwib3B0aW9ucy50aXRsZUNsYXNzXCIgW2F0dHIuYXJpYS1sYWJlbF09XCJ0aXRsZVwiPlxyXG4gICAgICAgIHt7IHRpdGxlIH19XHJcbiAgICAgIDwvZGl2PlxyXG4gICAgICA8ZGl2ICpuZ0lmPVwibWVzc2FnZSAmJiBvcHRpb25zLmVuYWJsZUh0bWxcIiByb2xlPVwiYWxlcnRcIiBhcmlhLWxpdmU9XCJwb2xpdGVcIlxyXG4gICAgICAgIFtjbGFzc109XCJvcHRpb25zLm1lc3NhZ2VDbGFzc1wiIFtpbm5lckhUTUxdPVwibWVzc2FnZVwiPlxyXG4gICAgICA8L2Rpdj5cclxuICAgICAgPGRpdiAqbmdJZj1cIm1lc3NhZ2UgJiYgIW9wdGlvbnMuZW5hYmxlSHRtbFwiIHJvbGU9XCJhbGVydFwiIGFyaWEtbGl2ZT1cInBvbGl0ZVwiXHJcbiAgICAgICAgW2NsYXNzXT1cIm9wdGlvbnMubWVzc2FnZUNsYXNzXCIgW2F0dHIuYXJpYS1sYWJlbF09XCJtZXNzYWdlXCI+XHJcbiAgICAgICAge3sgbWVzc2FnZSB9fVxyXG4gICAgICA8L2Rpdj5cclxuICAgIDwvZGl2PlxyXG4gICAgPGRpdiBjbGFzcz1cImNvbC0zIHRleHQtcmlnaHRcIj5cclxuICAgICAgPCEtLSA8YSAqbmdJZj1cIiFvcHRpb25zLmNsb3NlQnV0dG9uXCIgY2xhc3M9XCJidG4gYnRuLXBpbmsgYnRuLXNtXCIgKGNsaWNrKT1cImFjdGlvbigkZXZlbnQpXCI+XHJcbiAgICAgICAge3sgdW5kb1N0cmluZyB9fVxyXG4gICAgICA8L2E+IC0tPlxyXG4gICAgICA8YSAqbmdJZj1cIm9wdGlvbnMuY2xvc2VCdXR0b25cIiAoY2xpY2spPVwicmVtb3ZlKClcIiBjbGFzcz1cImJ0biBidG4tcGluayBidG4tc21cIj5cclxuICAgICAgICBjbG9zZVxyXG4gICAgICA8L2E+XHJcbiAgICA8L2Rpdj5cclxuICA8L2Rpdj5cclxuICA8ZGl2ICpuZ0lmPVwib3B0aW9ucy5wcm9ncmVzc0JhclwiPlxyXG4gICAgPGRpdiBjbGFzcz1cInRvYXN0LXByb2dyZXNzXCIgW3N0eWxlLndpZHRoXT1cIndpZHRoICsgJyUnXCI+PC9kaXY+XHJcbiAgPC9kaXY+XHJcbiAgYCxcclxuICBhbmltYXRpb25zOiBbXHJcbiAgICB0cmlnZ2VyKCdmbHlJbk91dCcsIFtcclxuICAgICAgc3RhdGUoJ2luYWN0aXZlJywgc3R5bGUoe1xyXG4gICAgICAgIG9wYWNpdHk6IDAsXHJcbiAgICAgIH0pKSxcclxuICAgICAgdHJhbnNpdGlvbignaW5hY3RpdmUgPT4gYWN0aXZlJywgYW5pbWF0ZSgnNDAwbXMgZWFzZS1vdXQnLCBrZXlmcmFtZXMoW1xyXG4gICAgICAgIHN0eWxlKHtcclxuICAgICAgICAgIHRyYW5zZm9ybTogJ3RyYW5zbGF0ZTNkKDEwMCUsIDAsIDApIHNrZXdYKC0zMGRlZyknLFxyXG4gICAgICAgICAgb3BhY2l0eTogMCxcclxuICAgICAgICB9KSxcclxuICAgICAgICBzdHlsZSh7XHJcbiAgICAgICAgICB0cmFuc2Zvcm06ICdza2V3WCgyMGRlZyknLFxyXG4gICAgICAgICAgb3BhY2l0eTogMSxcclxuICAgICAgICB9KSxcclxuICAgICAgICBzdHlsZSh7XHJcbiAgICAgICAgICB0cmFuc2Zvcm06ICdza2V3WCgtNWRlZyknLFxyXG4gICAgICAgICAgb3BhY2l0eTogMSxcclxuICAgICAgICB9KSxcclxuICAgICAgICBzdHlsZSh7XHJcbiAgICAgICAgICB0cmFuc2Zvcm06ICdub25lJyxcclxuICAgICAgICAgIG9wYWNpdHk6IDEsXHJcbiAgICAgICAgfSksXHJcbiAgICAgIF0pKSksXHJcbiAgICAgIHRyYW5zaXRpb24oJ2FjdGl2ZSA9PiByZW1vdmVkJywgYW5pbWF0ZSgnNDAwbXMgZWFzZS1vdXQnLCBrZXlmcmFtZXMoW1xyXG4gICAgICAgIHN0eWxlKHtcclxuICAgICAgICAgIG9wYWNpdHk6IDEsXHJcbiAgICAgICAgfSksXHJcbiAgICAgICAgc3R5bGUoe1xyXG4gICAgICAgICAgdHJhbnNmb3JtOiAndHJhbnNsYXRlM2QoMTAwJSwgMCwgMCkgc2tld1goMzBkZWcpJyxcclxuICAgICAgICAgIG9wYWNpdHk6IDAsXHJcbiAgICAgICAgfSksXHJcbiAgICAgIF0pKSksXHJcbiAgICBdKSxcclxuICBdLFxyXG4gIHByZXNlcnZlV2hpdGVzcGFjZXM6IGZhbHNlLFxyXG59KVxyXG5leHBvcnQgY2xhc3MgTWVzc2FnZVRvYXN0IGV4dGVuZHMgVG9hc3Qge1xyXG4gIC8vIHVzZWQgZm9yIGRlbW8gcHVycG9zZXNcclxuICB1bmRvU3RyaW5nID0gJ3VuZG8nO1xyXG5cclxuICAvLyBjb25zdHJ1Y3RvciBpcyBvbmx5IG5lY2Vzc2FyeSB3aGVuIG5vdCB1c2luZyBBb1RcclxuICBjb25zdHJ1Y3RvcihcclxuICAgIHByb3RlY3RlZCB0b2FzdHJTZXJ2aWNlOiBUb2FzdHJTZXJ2aWNlLFxyXG4gICAgcHVibGljIHRvYXN0UGFja2FnZTogVG9hc3RQYWNrYWdlLFxyXG4gICkge1xyXG4gICAgc3VwZXIodG9hc3RyU2VydmljZSwgdG9hc3RQYWNrYWdlKTtcclxuICB9XHJcblxyXG4gIGFjdGlvbihldmVudDogRXZlbnQpIHtcclxuICAgIGV2ZW50LnN0b3BQcm9wYWdhdGlvbigpO1xyXG4gICAgdGhpcy51bmRvU3RyaW5nID0gJ3VuZGlkJztcclxuICAgIHRoaXMudG9hc3RQYWNrYWdlLnRyaWdnZXJBY3Rpb24oKTtcclxuICAgIHJldHVybiBmYWxzZTtcclxuICB9XHJcbn1cclxuIl19