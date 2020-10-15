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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibWVzc2FnZS5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9zZXJ2aWNlcy90b2FzdGVyL21lc3NhZ2UuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUFBLE9BQU8sRUFDTCxPQUFPLEVBQ1AsU0FBUyxFQUNULEtBQUssRUFDTCxLQUFLLEVBQ0wsVUFBVSxFQUNWLE9BQU8sRUFDUixNQUFNLHFCQUFxQixDQUFDO0FBQzdCLE9BQU8sRUFBRSxTQUFTLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFFMUMsT0FBTyxFQUFFLEtBQUssRUFBRSxhQUFhLEVBQUUsWUFBWSxFQUFFLE1BQU0sWUFBWSxDQUFDO0FBRWhFO0lBbUZrQyx3Q0FBSztJQUlyQyxtREFBbUQ7SUFDbkQsc0JBQ1ksYUFBNEIsRUFDL0IsWUFBMEI7UUFGbkMsWUFJRSxrQkFBTSxhQUFhLEVBQUUsWUFBWSxDQUFDLFNBQ25DO1FBSlcsbUJBQWEsR0FBYixhQUFhLENBQWU7UUFDL0Isa0JBQVksR0FBWixZQUFZLENBQWM7O1FBTG5DLGdCQUFVLEdBQUcsTUFBTSxDQUFDOztJQVFwQixDQUFDOzs7OztJQUVELDZCQUFNOzs7O0lBQU4sVUFBTyxLQUFZO1FBQ2pCLEtBQUssQ0FBQyxlQUFlLEVBQUUsQ0FBQztRQUN4QixJQUFJLENBQUMsVUFBVSxHQUFHLE9BQU8sQ0FBQztRQUMxQixJQUFJLENBQUMsWUFBWSxDQUFDLGFBQWEsRUFBRSxDQUFDO1FBQ2xDLE9BQU8sS0FBSyxDQUFDO0lBQ2YsQ0FBQzs7Z0JBcEdGLFNBQVMsU0FBQztvQkFDVCxRQUFRLEVBQUUsd0JBQXdCO29CQW1CbEMsUUFBUSxFQUFFLDBpQ0EwQlQ7b0JBQ0QsVUFBVSxFQUFFO3dCQUNWLE9BQU8sQ0FBQyxVQUFVLEVBQUU7NEJBQ2xCLEtBQUssQ0FBQyxVQUFVLEVBQUUsS0FBSyxDQUFDO2dDQUN0QixPQUFPLEVBQUUsQ0FBQzs2QkFDWCxDQUFDLENBQUM7NEJBQ0gsVUFBVSxDQUFDLG9CQUFvQixFQUFFLE9BQU8sQ0FBQyxnQkFBZ0IsRUFBRSxTQUFTLENBQUM7Z0NBQ25FLEtBQUssQ0FBQztvQ0FDSixTQUFTLEVBQUUsdUNBQXVDO29DQUNsRCxPQUFPLEVBQUUsQ0FBQztpQ0FDWCxDQUFDO2dDQUNGLEtBQUssQ0FBQztvQ0FDSixTQUFTLEVBQUUsY0FBYztvQ0FDekIsT0FBTyxFQUFFLENBQUM7aUNBQ1gsQ0FBQztnQ0FDRixLQUFLLENBQUM7b0NBQ0osU0FBUyxFQUFFLGNBQWM7b0NBQ3pCLE9BQU8sRUFBRSxDQUFDO2lDQUNYLENBQUM7Z0NBQ0YsS0FBSyxDQUFDO29DQUNKLFNBQVMsRUFBRSxNQUFNO29DQUNqQixPQUFPLEVBQUUsQ0FBQztpQ0FDWCxDQUFDOzZCQUNILENBQUMsQ0FBQyxDQUFDOzRCQUNKLFVBQVUsQ0FBQyxtQkFBbUIsRUFBRSxPQUFPLENBQUMsZ0JBQWdCLEVBQUUsU0FBUyxDQUFDO2dDQUNsRSxLQUFLLENBQUM7b0NBQ0osT0FBTyxFQUFFLENBQUM7aUNBQ1gsQ0FBQztnQ0FDRixLQUFLLENBQUM7b0NBQ0osU0FBUyxFQUFFLHNDQUFzQztvQ0FDakQsT0FBTyxFQUFFLENBQUM7aUNBQ1gsQ0FBQzs2QkFDSCxDQUFDLENBQUMsQ0FBQzt5QkFDTCxDQUFDO3FCQUNIO29CQUNELG1CQUFtQixFQUFFLEtBQUs7NkJBL0VqQix1YUFpQlI7aUJBK0RGOzs7O2dCQXBGZSxhQUFhO2dCQUFFLFlBQVk7O0lBdUczQyxtQkFBQztDQUFBLEFBckdELENBbUZrQyxLQUFLLEdBa0J0QztTQWxCWSxZQUFZOzs7SUFFdkIsa0NBQW9COzs7OztJQUlsQixxQ0FBc0M7O0lBQ3RDLG9DQUFpQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgYW5pbWF0ZSxcclxuICBrZXlmcmFtZXMsXHJcbiAgc3RhdGUsXHJcbiAgc3R5bGUsXHJcbiAgdHJhbnNpdGlvbixcclxuICB0cmlnZ2VyXHJcbn0gZnJvbSAnQGFuZ3VsYXIvYW5pbWF0aW9ucyc7XHJcbmltcG9ydCB7IENvbXBvbmVudCB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5cclxuaW1wb3J0IHsgVG9hc3QsIFRvYXN0clNlcnZpY2UsIFRvYXN0UGFja2FnZSB9IGZyb20gJ25neC10b2FzdHInO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdbcGluay10b2FzdC1jb21wb25lbnRdJyxcclxuICBzdHlsZXM6IFtgXHJcbiAgICA6aG9zdCB7XHJcbiAgICAgIC8qIGJhY2tncm91bmQtY29sb3I6ICNjYjI0MzE7ICovXHJcbiAgICAgIHBvc2l0aW9uOiByZWxhdGl2ZTtcclxuICAgICAgb3ZlcmZsb3c6IGhpZGRlbjtcclxuICAgICAgbWFyZ2luOiAwIDAgNnB4O1xyXG4gICAgICBwYWRkaW5nOiAxMHB4IDEwcHggMTBweCAxMHB4O1xyXG4gICAgICB3aWR0aDogMzAwcHg7XHJcbiAgICAgIGJvcmRlci1yYWRpdXM6IDNweCAzcHggM3B4IDNweDtcclxuICAgICAgY29sb3I6ICNGRkZGRkY7XHJcbiAgICAgIHBvaW50ZXItZXZlbnRzOiBhbGw7XHJcbiAgICAgIGN1cnNvcjogcG9pbnRlcjtcclxuICAgIH1cclxuICAgIC5idG4tcGluayB7XHJcbiAgICAgIC13ZWJraXQtYmFja2ZhY2UtdmlzaWJpbGl0eTogaGlkZGVuO1xyXG4gICAgICAtd2Via2l0LXRyYW5zZm9ybTogdHJhbnNsYXRlWigwKTtcclxuICAgIH1cclxuICBgXSxcclxuICB0ZW1wbGF0ZTogYFxyXG4gIDxkaXYgY2xhc3M9XCJyb3dcIiBbc3R5bGUuZGlzcGxheV09XCJzdGF0ZS52YWx1ZSA9PT0gJ2luYWN0aXZlJyA/ICdub25lJyA6ICcnXCI+XHJcbiAgICA8ZGl2IGNsYXNzPVwiY29sLTlcIj5cclxuICAgICAgPGRpdiAqbmdJZj1cInRpdGxlXCIgW2NsYXNzXT1cIm9wdGlvbnMudGl0bGVDbGFzc1wiIFthdHRyLmFyaWEtbGFiZWxdPVwidGl0bGVcIj5cclxuICAgICAgICB7eyB0aXRsZSB9fVxyXG4gICAgICA8L2Rpdj5cclxuICAgICAgPGRpdiAqbmdJZj1cIm1lc3NhZ2UgJiYgb3B0aW9ucy5lbmFibGVIdG1sXCIgcm9sZT1cImFsZXJ0XCIgYXJpYS1saXZlPVwicG9saXRlXCJcclxuICAgICAgICBbY2xhc3NdPVwib3B0aW9ucy5tZXNzYWdlQ2xhc3NcIiBbaW5uZXJIVE1MXT1cIm1lc3NhZ2VcIj5cclxuICAgICAgPC9kaXY+XHJcbiAgICAgIDxkaXYgKm5nSWY9XCJtZXNzYWdlICYmICFvcHRpb25zLmVuYWJsZUh0bWxcIiByb2xlPVwiYWxlcnRcIiBhcmlhLWxpdmU9XCJwb2xpdGVcIlxyXG4gICAgICAgIFtjbGFzc109XCJvcHRpb25zLm1lc3NhZ2VDbGFzc1wiIFthdHRyLmFyaWEtbGFiZWxdPVwibWVzc2FnZVwiPlxyXG4gICAgICAgIHt7IG1lc3NhZ2UgfX1cclxuICAgICAgPC9kaXY+XHJcbiAgICA8L2Rpdj5cclxuICAgIDxkaXYgY2xhc3M9XCJjb2wtMyB0ZXh0LXJpZ2h0XCI+XHJcbiAgICAgIDwhLS0gPGEgKm5nSWY9XCIhb3B0aW9ucy5jbG9zZUJ1dHRvblwiIGNsYXNzPVwiYnRuIGJ0bi1waW5rIGJ0bi1zbVwiIChjbGljayk9XCJhY3Rpb24oJGV2ZW50KVwiPlxyXG4gICAgICAgIHt7IHVuZG9TdHJpbmcgfX1cclxuICAgICAgPC9hPiAtLT5cclxuICAgICAgPGEgKm5nSWY9XCJvcHRpb25zLmNsb3NlQnV0dG9uXCIgKGNsaWNrKT1cInJlbW92ZSgpXCIgY2xhc3M9XCJidG4gYnRuLXBpbmsgYnRuLXNtXCI+XHJcbiAgICAgICAgY2xvc2VcclxuICAgICAgPC9hPlxyXG4gICAgPC9kaXY+XHJcbiAgPC9kaXY+XHJcbiAgPGRpdiAqbmdJZj1cIm9wdGlvbnMucHJvZ3Jlc3NCYXJcIj5cclxuICAgIDxkaXYgY2xhc3M9XCJ0b2FzdC1wcm9ncmVzc1wiIFtzdHlsZS53aWR0aF09XCJ3aWR0aCArICclJ1wiPjwvZGl2PlxyXG4gIDwvZGl2PlxyXG4gIGAsXHJcbiAgYW5pbWF0aW9uczogW1xyXG4gICAgdHJpZ2dlcignZmx5SW5PdXQnLCBbXHJcbiAgICAgIHN0YXRlKCdpbmFjdGl2ZScsIHN0eWxlKHtcclxuICAgICAgICBvcGFjaXR5OiAwLFxyXG4gICAgICB9KSksXHJcbiAgICAgIHRyYW5zaXRpb24oJ2luYWN0aXZlID0+IGFjdGl2ZScsIGFuaW1hdGUoJzQwMG1zIGVhc2Utb3V0Jywga2V5ZnJhbWVzKFtcclxuICAgICAgICBzdHlsZSh7XHJcbiAgICAgICAgICB0cmFuc2Zvcm06ICd0cmFuc2xhdGUzZCgxMDAlLCAwLCAwKSBza2V3WCgtMzBkZWcpJyxcclxuICAgICAgICAgIG9wYWNpdHk6IDAsXHJcbiAgICAgICAgfSksXHJcbiAgICAgICAgc3R5bGUoe1xyXG4gICAgICAgICAgdHJhbnNmb3JtOiAnc2tld1goMjBkZWcpJyxcclxuICAgICAgICAgIG9wYWNpdHk6IDEsXHJcbiAgICAgICAgfSksXHJcbiAgICAgICAgc3R5bGUoe1xyXG4gICAgICAgICAgdHJhbnNmb3JtOiAnc2tld1goLTVkZWcpJyxcclxuICAgICAgICAgIG9wYWNpdHk6IDEsXHJcbiAgICAgICAgfSksXHJcbiAgICAgICAgc3R5bGUoe1xyXG4gICAgICAgICAgdHJhbnNmb3JtOiAnbm9uZScsXHJcbiAgICAgICAgICBvcGFjaXR5OiAxLFxyXG4gICAgICAgIH0pLFxyXG4gICAgICBdKSkpLFxyXG4gICAgICB0cmFuc2l0aW9uKCdhY3RpdmUgPT4gcmVtb3ZlZCcsIGFuaW1hdGUoJzQwMG1zIGVhc2Utb3V0Jywga2V5ZnJhbWVzKFtcclxuICAgICAgICBzdHlsZSh7XHJcbiAgICAgICAgICBvcGFjaXR5OiAxLFxyXG4gICAgICAgIH0pLFxyXG4gICAgICAgIHN0eWxlKHtcclxuICAgICAgICAgIHRyYW5zZm9ybTogJ3RyYW5zbGF0ZTNkKDEwMCUsIDAsIDApIHNrZXdYKDMwZGVnKScsXHJcbiAgICAgICAgICBvcGFjaXR5OiAwLFxyXG4gICAgICAgIH0pLFxyXG4gICAgICBdKSkpLFxyXG4gICAgXSksXHJcbiAgXSxcclxuICBwcmVzZXJ2ZVdoaXRlc3BhY2VzOiBmYWxzZSxcclxufSlcclxuZXhwb3J0IGNsYXNzIE1lc3NhZ2VUb2FzdCBleHRlbmRzIFRvYXN0IHtcclxuICAvLyB1c2VkIGZvciBkZW1vIHB1cnBvc2VzXHJcbiAgdW5kb1N0cmluZyA9ICd1bmRvJztcclxuXHJcbiAgLy8gY29uc3RydWN0b3IgaXMgb25seSBuZWNlc3Nhcnkgd2hlbiBub3QgdXNpbmcgQW9UXHJcbiAgY29uc3RydWN0b3IoXHJcbiAgICBwcm90ZWN0ZWQgdG9hc3RyU2VydmljZTogVG9hc3RyU2VydmljZSxcclxuICAgIHB1YmxpYyB0b2FzdFBhY2thZ2U6IFRvYXN0UGFja2FnZSxcclxuICApIHtcclxuICAgIHN1cGVyKHRvYXN0clNlcnZpY2UsIHRvYXN0UGFja2FnZSk7XHJcbiAgfVxyXG5cclxuICBhY3Rpb24oZXZlbnQ6IEV2ZW50KSB7XHJcbiAgICBldmVudC5zdG9wUHJvcGFnYXRpb24oKTtcclxuICAgIHRoaXMudW5kb1N0cmluZyA9ICd1bmRpZCc7XHJcbiAgICB0aGlzLnRvYXN0UGFja2FnZS50cmlnZ2VyQWN0aW9uKCk7XHJcbiAgICByZXR1cm4gZmFsc2U7XHJcbiAgfVxyXG59XHJcbiJdfQ==