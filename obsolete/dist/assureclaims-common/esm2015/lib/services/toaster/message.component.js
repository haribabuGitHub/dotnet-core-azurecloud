/**
 * @fileoverview added by tsickle
 * Generated from: lib/services/toaster/message.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { animate, keyframes, state, style, transition, trigger } from '@angular/animations';
import { Component } from '@angular/core';
import { Toast, ToastrService, ToastPackage } from 'ngx-toastr';
export class MessageToast extends Toast {
    // constructor is only necessary when not using AoT
    /**
     * @param {?} toastrService
     * @param {?} toastPackage
     */
    constructor(toastrService, toastPackage) {
        super(toastrService, toastPackage);
        this.toastrService = toastrService;
        this.toastPackage = toastPackage;
        // used for demo purposes
        this.undoString = 'undo';
    }
    /**
     * @param {?} event
     * @return {?}
     */
    action(event) {
        event.stopPropagation();
        this.undoString = 'undid';
        this.toastPackage.triggerAction();
        return false;
    }
}
MessageToast.decorators = [
    { type: Component, args: [{
                selector: '[pink-toast-component]',
                template: `
  <div class="row" [style.display]="state.value === 'inactive' ? 'none' : ''">
    <div class="col-9">
      <div *ngIf="title" [class]="options.titleClass" [attr.aria-label]="title">
        {{ title }}
      </div>
      <div *ngIf="message && options.enableHtml" role="alert" aria-live="polite"
        [class]="options.messageClass" [innerHTML]="message">
      </div>
      <div *ngIf="message && !options.enableHtml" role="alert" aria-live="polite"
        [class]="options.messageClass" [attr.aria-label]="message">
        {{ message }}
      </div>
    </div>
    <div class="col-3 text-right">
      <!-- <a *ngIf="!options.closeButton" class="btn btn-pink btn-sm" (click)="action($event)">
        {{ undoString }}
      </a> -->
      <a *ngIf="options.closeButton" (click)="remove()" class="btn btn-pink btn-sm">
        close
      </a>
    </div>
  </div>
  <div *ngIf="options.progressBar">
    <div class="toast-progress" [style.width]="width + '%'"></div>
  </div>
  `,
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
                styles: [`
    :host {
      /* background-color: #cb2431; */
      position: relative;
      overflow: hidden;
      margin: 0 0 6px;
      padding: 10px 10px 10px 10px;
      width: 300px;
      border-radius: 3px 3px 3px 3px;
      color: #FFFFFF;
      pointer-events: all;
      cursor: pointer;
    }
    .btn-pink {
      -webkit-backface-visibility: hidden;
      -webkit-transform: translateZ(0);
    }
  `]
            }] }
];
/** @nocollapse */
MessageToast.ctorParameters = () => [
    { type: ToastrService },
    { type: ToastPackage }
];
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibWVzc2FnZS5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL3NlcnZpY2VzL3RvYXN0ZXIvbWVzc2FnZS5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQ0wsT0FBTyxFQUNQLFNBQVMsRUFDVCxLQUFLLEVBQ0wsS0FBSyxFQUNMLFVBQVUsRUFDVixPQUFPLEVBQ1IsTUFBTSxxQkFBcUIsQ0FBQztBQUM3QixPQUFPLEVBQUUsU0FBUyxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBRTFDLE9BQU8sRUFBRSxLQUFLLEVBQUUsYUFBYSxFQUFFLFlBQVksRUFBRSxNQUFNLFlBQVksQ0FBQztBQXFGaEUsTUFBTSxPQUFPLFlBQWEsU0FBUSxLQUFLOzs7Ozs7SUFLckMsWUFDWSxhQUE0QixFQUMvQixZQUEwQjtRQUVqQyxLQUFLLENBQUMsYUFBYSxFQUFFLFlBQVksQ0FBQyxDQUFDO1FBSHpCLGtCQUFhLEdBQWIsYUFBYSxDQUFlO1FBQy9CLGlCQUFZLEdBQVosWUFBWSxDQUFjOztRQUxuQyxlQUFVLEdBQUcsTUFBTSxDQUFDO0lBUXBCLENBQUM7Ozs7O0lBRUQsTUFBTSxDQUFDLEtBQVk7UUFDakIsS0FBSyxDQUFDLGVBQWUsRUFBRSxDQUFDO1FBQ3hCLElBQUksQ0FBQyxVQUFVLEdBQUcsT0FBTyxDQUFDO1FBQzFCLElBQUksQ0FBQyxZQUFZLENBQUMsYUFBYSxFQUFFLENBQUM7UUFDbEMsT0FBTyxLQUFLLENBQUM7SUFDZixDQUFDOzs7WUFwR0YsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSx3QkFBd0I7Z0JBbUJsQyxRQUFRLEVBQUU7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7O0dBMEJUO2dCQUNELFVBQVUsRUFBRTtvQkFDVixPQUFPLENBQUMsVUFBVSxFQUFFO3dCQUNsQixLQUFLLENBQUMsVUFBVSxFQUFFLEtBQUssQ0FBQzs0QkFDdEIsT0FBTyxFQUFFLENBQUM7eUJBQ1gsQ0FBQyxDQUFDO3dCQUNILFVBQVUsQ0FBQyxvQkFBb0IsRUFBRSxPQUFPLENBQUMsZ0JBQWdCLEVBQUUsU0FBUyxDQUFDOzRCQUNuRSxLQUFLLENBQUM7Z0NBQ0osU0FBUyxFQUFFLHVDQUF1QztnQ0FDbEQsT0FBTyxFQUFFLENBQUM7NkJBQ1gsQ0FBQzs0QkFDRixLQUFLLENBQUM7Z0NBQ0osU0FBUyxFQUFFLGNBQWM7Z0NBQ3pCLE9BQU8sRUFBRSxDQUFDOzZCQUNYLENBQUM7NEJBQ0YsS0FBSyxDQUFDO2dDQUNKLFNBQVMsRUFBRSxjQUFjO2dDQUN6QixPQUFPLEVBQUUsQ0FBQzs2QkFDWCxDQUFDOzRCQUNGLEtBQUssQ0FBQztnQ0FDSixTQUFTLEVBQUUsTUFBTTtnQ0FDakIsT0FBTyxFQUFFLENBQUM7NkJBQ1gsQ0FBQzt5QkFDSCxDQUFDLENBQUMsQ0FBQzt3QkFDSixVQUFVLENBQUMsbUJBQW1CLEVBQUUsT0FBTyxDQUFDLGdCQUFnQixFQUFFLFNBQVMsQ0FBQzs0QkFDbEUsS0FBSyxDQUFDO2dDQUNKLE9BQU8sRUFBRSxDQUFDOzZCQUNYLENBQUM7NEJBQ0YsS0FBSyxDQUFDO2dDQUNKLFNBQVMsRUFBRSxzQ0FBc0M7Z0NBQ2pELE9BQU8sRUFBRSxDQUFDOzZCQUNYLENBQUM7eUJBQ0gsQ0FBQyxDQUFDLENBQUM7cUJBQ0wsQ0FBQztpQkFDSDtnQkFDRCxtQkFBbUIsRUFBRSxLQUFLO3lCQS9FakI7Ozs7Ozs7Ozs7Ozs7Ozs7O0dBaUJSO2FBK0RGOzs7O1lBcEZlLGFBQWE7WUFBRSxZQUFZOzs7O0lBdUZ6QyxrQ0FBb0I7Ozs7O0lBSWxCLHFDQUFzQzs7SUFDdEMsb0NBQWlDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBhbmltYXRlLFxyXG4gIGtleWZyYW1lcyxcclxuICBzdGF0ZSxcclxuICBzdHlsZSxcclxuICB0cmFuc2l0aW9uLFxyXG4gIHRyaWdnZXJcclxufSBmcm9tICdAYW5ndWxhci9hbmltYXRpb25zJztcclxuaW1wb3J0IHsgQ29tcG9uZW50IH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcblxyXG5pbXBvcnQgeyBUb2FzdCwgVG9hc3RyU2VydmljZSwgVG9hc3RQYWNrYWdlIH0gZnJvbSAnbmd4LXRvYXN0cic7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ1twaW5rLXRvYXN0LWNvbXBvbmVudF0nLFxyXG4gIHN0eWxlczogW2BcclxuICAgIDpob3N0IHtcclxuICAgICAgLyogYmFja2dyb3VuZC1jb2xvcjogI2NiMjQzMTsgKi9cclxuICAgICAgcG9zaXRpb246IHJlbGF0aXZlO1xyXG4gICAgICBvdmVyZmxvdzogaGlkZGVuO1xyXG4gICAgICBtYXJnaW46IDAgMCA2cHg7XHJcbiAgICAgIHBhZGRpbmc6IDEwcHggMTBweCAxMHB4IDEwcHg7XHJcbiAgICAgIHdpZHRoOiAzMDBweDtcclxuICAgICAgYm9yZGVyLXJhZGl1czogM3B4IDNweCAzcHggM3B4O1xyXG4gICAgICBjb2xvcjogI0ZGRkZGRjtcclxuICAgICAgcG9pbnRlci1ldmVudHM6IGFsbDtcclxuICAgICAgY3Vyc29yOiBwb2ludGVyO1xyXG4gICAgfVxyXG4gICAgLmJ0bi1waW5rIHtcclxuICAgICAgLXdlYmtpdC1iYWNrZmFjZS12aXNpYmlsaXR5OiBoaWRkZW47XHJcbiAgICAgIC13ZWJraXQtdHJhbnNmb3JtOiB0cmFuc2xhdGVaKDApO1xyXG4gICAgfVxyXG4gIGBdLFxyXG4gIHRlbXBsYXRlOiBgXHJcbiAgPGRpdiBjbGFzcz1cInJvd1wiIFtzdHlsZS5kaXNwbGF5XT1cInN0YXRlLnZhbHVlID09PSAnaW5hY3RpdmUnID8gJ25vbmUnIDogJydcIj5cclxuICAgIDxkaXYgY2xhc3M9XCJjb2wtOVwiPlxyXG4gICAgICA8ZGl2ICpuZ0lmPVwidGl0bGVcIiBbY2xhc3NdPVwib3B0aW9ucy50aXRsZUNsYXNzXCIgW2F0dHIuYXJpYS1sYWJlbF09XCJ0aXRsZVwiPlxyXG4gICAgICAgIHt7IHRpdGxlIH19XHJcbiAgICAgIDwvZGl2PlxyXG4gICAgICA8ZGl2ICpuZ0lmPVwibWVzc2FnZSAmJiBvcHRpb25zLmVuYWJsZUh0bWxcIiByb2xlPVwiYWxlcnRcIiBhcmlhLWxpdmU9XCJwb2xpdGVcIlxyXG4gICAgICAgIFtjbGFzc109XCJvcHRpb25zLm1lc3NhZ2VDbGFzc1wiIFtpbm5lckhUTUxdPVwibWVzc2FnZVwiPlxyXG4gICAgICA8L2Rpdj5cclxuICAgICAgPGRpdiAqbmdJZj1cIm1lc3NhZ2UgJiYgIW9wdGlvbnMuZW5hYmxlSHRtbFwiIHJvbGU9XCJhbGVydFwiIGFyaWEtbGl2ZT1cInBvbGl0ZVwiXHJcbiAgICAgICAgW2NsYXNzXT1cIm9wdGlvbnMubWVzc2FnZUNsYXNzXCIgW2F0dHIuYXJpYS1sYWJlbF09XCJtZXNzYWdlXCI+XHJcbiAgICAgICAge3sgbWVzc2FnZSB9fVxyXG4gICAgICA8L2Rpdj5cclxuICAgIDwvZGl2PlxyXG4gICAgPGRpdiBjbGFzcz1cImNvbC0zIHRleHQtcmlnaHRcIj5cclxuICAgICAgPCEtLSA8YSAqbmdJZj1cIiFvcHRpb25zLmNsb3NlQnV0dG9uXCIgY2xhc3M9XCJidG4gYnRuLXBpbmsgYnRuLXNtXCIgKGNsaWNrKT1cImFjdGlvbigkZXZlbnQpXCI+XHJcbiAgICAgICAge3sgdW5kb1N0cmluZyB9fVxyXG4gICAgICA8L2E+IC0tPlxyXG4gICAgICA8YSAqbmdJZj1cIm9wdGlvbnMuY2xvc2VCdXR0b25cIiAoY2xpY2spPVwicmVtb3ZlKClcIiBjbGFzcz1cImJ0biBidG4tcGluayBidG4tc21cIj5cclxuICAgICAgICBjbG9zZVxyXG4gICAgICA8L2E+XHJcbiAgICA8L2Rpdj5cclxuICA8L2Rpdj5cclxuICA8ZGl2ICpuZ0lmPVwib3B0aW9ucy5wcm9ncmVzc0JhclwiPlxyXG4gICAgPGRpdiBjbGFzcz1cInRvYXN0LXByb2dyZXNzXCIgW3N0eWxlLndpZHRoXT1cIndpZHRoICsgJyUnXCI+PC9kaXY+XHJcbiAgPC9kaXY+XHJcbiAgYCxcclxuICBhbmltYXRpb25zOiBbXHJcbiAgICB0cmlnZ2VyKCdmbHlJbk91dCcsIFtcclxuICAgICAgc3RhdGUoJ2luYWN0aXZlJywgc3R5bGUoe1xyXG4gICAgICAgIG9wYWNpdHk6IDAsXHJcbiAgICAgIH0pKSxcclxuICAgICAgdHJhbnNpdGlvbignaW5hY3RpdmUgPT4gYWN0aXZlJywgYW5pbWF0ZSgnNDAwbXMgZWFzZS1vdXQnLCBrZXlmcmFtZXMoW1xyXG4gICAgICAgIHN0eWxlKHtcclxuICAgICAgICAgIHRyYW5zZm9ybTogJ3RyYW5zbGF0ZTNkKDEwMCUsIDAsIDApIHNrZXdYKC0zMGRlZyknLFxyXG4gICAgICAgICAgb3BhY2l0eTogMCxcclxuICAgICAgICB9KSxcclxuICAgICAgICBzdHlsZSh7XHJcbiAgICAgICAgICB0cmFuc2Zvcm06ICdza2V3WCgyMGRlZyknLFxyXG4gICAgICAgICAgb3BhY2l0eTogMSxcclxuICAgICAgICB9KSxcclxuICAgICAgICBzdHlsZSh7XHJcbiAgICAgICAgICB0cmFuc2Zvcm06ICdza2V3WCgtNWRlZyknLFxyXG4gICAgICAgICAgb3BhY2l0eTogMSxcclxuICAgICAgICB9KSxcclxuICAgICAgICBzdHlsZSh7XHJcbiAgICAgICAgICB0cmFuc2Zvcm06ICdub25lJyxcclxuICAgICAgICAgIG9wYWNpdHk6IDEsXHJcbiAgICAgICAgfSksXHJcbiAgICAgIF0pKSksXHJcbiAgICAgIHRyYW5zaXRpb24oJ2FjdGl2ZSA9PiByZW1vdmVkJywgYW5pbWF0ZSgnNDAwbXMgZWFzZS1vdXQnLCBrZXlmcmFtZXMoW1xyXG4gICAgICAgIHN0eWxlKHtcclxuICAgICAgICAgIG9wYWNpdHk6IDEsXHJcbiAgICAgICAgfSksXHJcbiAgICAgICAgc3R5bGUoe1xyXG4gICAgICAgICAgdHJhbnNmb3JtOiAndHJhbnNsYXRlM2QoMTAwJSwgMCwgMCkgc2tld1goMzBkZWcpJyxcclxuICAgICAgICAgIG9wYWNpdHk6IDAsXHJcbiAgICAgICAgfSksXHJcbiAgICAgIF0pKSksXHJcbiAgICBdKSxcclxuICBdLFxyXG4gIHByZXNlcnZlV2hpdGVzcGFjZXM6IGZhbHNlLFxyXG59KVxyXG5leHBvcnQgY2xhc3MgTWVzc2FnZVRvYXN0IGV4dGVuZHMgVG9hc3Qge1xyXG4gIC8vIHVzZWQgZm9yIGRlbW8gcHVycG9zZXNcclxuICB1bmRvU3RyaW5nID0gJ3VuZG8nO1xyXG5cclxuICAvLyBjb25zdHJ1Y3RvciBpcyBvbmx5IG5lY2Vzc2FyeSB3aGVuIG5vdCB1c2luZyBBb1RcclxuICBjb25zdHJ1Y3RvcihcclxuICAgIHByb3RlY3RlZCB0b2FzdHJTZXJ2aWNlOiBUb2FzdHJTZXJ2aWNlLFxyXG4gICAgcHVibGljIHRvYXN0UGFja2FnZTogVG9hc3RQYWNrYWdlLFxyXG4gICkge1xyXG4gICAgc3VwZXIodG9hc3RyU2VydmljZSwgdG9hc3RQYWNrYWdlKTtcclxuICB9XHJcblxyXG4gIGFjdGlvbihldmVudDogRXZlbnQpIHtcclxuICAgIGV2ZW50LnN0b3BQcm9wYWdhdGlvbigpO1xyXG4gICAgdGhpcy51bmRvU3RyaW5nID0gJ3VuZGlkJztcclxuICAgIHRoaXMudG9hc3RQYWNrYWdlLnRyaWdnZXJBY3Rpb24oKTtcclxuICAgIHJldHVybiBmYWxzZTtcclxuICB9XHJcbn1cclxuIl19