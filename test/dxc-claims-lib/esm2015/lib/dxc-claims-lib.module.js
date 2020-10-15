/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-claims-lib.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { SortByPipe } from './directives/sort.pipe';
import { ResourceRequestService } from './services/httpconfiguration/resourcerequest.service';
import { MessageToast } from './services/toaster/message.component';
import { MessageService } from './services/toaster/message.service';
import { NgModule } from '@angular/core';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { HttpcallService } from './services/httpconfiguration/httpcall.service';
import { HttpClientModule, HTTP_INTERCEPTORS } from '@angular/common/http';
import { InterceptorService } from './services/httpconfiguration/interceptor.service';
import { LoaderService } from './services/spinner/loader.service';
import { ConfigurationsetupService } from './services/startup/configurationsetup.service';
import { ToastrModule, ToastContainerModule } from 'ngx-toastr';
import { MdePopoverModule } from '@material-extended/mde';
export class AssureclaimsCommonModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: AssureclaimsCommonModule,
            providers: [HttpcallService, LoaderService, MessageService,
                ConfigurationsetupService, InterceptorService,
                ResourceRequestService]
        };
    }
}
AssureclaimsCommonModule.decorators = [
    { type: NgModule, args: [{
                declarations: [
                    MessageToast,
                    SortByPipe
                ],
                entryComponents: [MessageToast],
                imports: [
                    CommonModule,
                    BrowserAnimationsModule,
                    FormsModule,
                    ReactiveFormsModule,
                    HttpClientModule,
                    MdePopoverModule,
                    ToastrModule.forRoot({ toastComponent: MessageToast }),
                    ToastContainerModule
                ],
                providers: [HttpcallService,
                    InterceptorService,
                    {
                        provide: HTTP_INTERCEPTORS,
                        useClass: InterceptorService,
                        multi: true,
                    }],
                exports: [HttpClientModule, MessageToast]
            },] }
];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWNsYWltcy1saWIubW9kdWxlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvZHhjLWNsYWltcy1saWIubW9kdWxlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLHdCQUF3QixDQUFDO0FBQ3BELE9BQU8sRUFBRSxzQkFBc0IsRUFBRSxNQUFNLHNEQUFzRCxDQUFDO0FBQzlGLE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSxzQ0FBc0MsQ0FBQztBQUNwRSxPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0sb0NBQW9DLENBQUM7QUFDcEUsT0FBTyxFQUFFLFFBQVEsRUFBOEIsTUFBTSxlQUFlLENBQUM7QUFDckUsT0FBTyxFQUFFLHVCQUF1QixFQUFFLE1BQU0sc0NBQXNDLENBQUM7QUFDL0UsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLGlCQUFpQixDQUFDO0FBQy9DLE9BQU8sRUFBRSxXQUFXLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUNsRSxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sK0NBQStDLENBQUM7QUFDaEYsT0FBTyxFQUFFLGdCQUFnQixFQUFFLGlCQUFpQixFQUFFLE1BQU0sc0JBQXNCLENBQUM7QUFDM0UsT0FBTyxFQUFFLGtCQUFrQixFQUFFLE1BQU0sa0RBQWtELENBQUM7QUFDdEYsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLG1DQUFtQyxDQUFDO0FBQ2xFLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLCtDQUErQyxDQUFDO0FBQzFGLE9BQU8sRUFBRSxZQUFZLEVBQUUsb0JBQW9CLEVBQUUsTUFBTSxZQUFZLENBQUM7QUFDaEUsT0FBTyxFQUFFLGdCQUFnQixFQUFFLE1BQU0sd0JBQXdCLENBQUM7QUEyQjFELE1BQU0sT0FBTyx3QkFBd0I7Ozs7SUFDbkMsTUFBTSxDQUFDLE9BQU87UUFDWixPQUFPO1lBQ0wsUUFBUSxFQUFFLHdCQUF3QjtZQUNsQyxTQUFTLEVBQUUsQ0FBQyxlQUFlLEVBQUUsYUFBYSxFQUFFLGNBQWM7Z0JBQ3hELHlCQUF5QixFQUFFLGtCQUFrQjtnQkFDNUMsc0JBQXNCLENBQUM7U0FDM0IsQ0FBQztJQUNKLENBQUM7OztZQWpDRixRQUFRLFNBQUM7Z0JBQ1IsWUFBWSxFQUFFO29CQUNaLFlBQVk7b0JBQ1osVUFBVTtpQkFDWDtnQkFDRCxlQUFlLEVBQUUsQ0FBQyxZQUFZLENBQUM7Z0JBQy9CLE9BQU8sRUFBRTtvQkFDUCxZQUFZO29CQUNaLHVCQUF1QjtvQkFDdkIsV0FBVztvQkFDWCxtQkFBbUI7b0JBQ25CLGdCQUFnQjtvQkFDaEIsZ0JBQWdCO29CQUNoQixZQUFZLENBQUMsT0FBTyxDQUFDLEVBQUUsY0FBYyxFQUFFLFlBQVksRUFBRSxDQUFDO29CQUN0RCxvQkFBb0I7aUJBQ3JCO2dCQUNELFNBQVMsRUFBRSxDQUFDLGVBQWU7b0JBQ3pCLGtCQUFrQjtvQkFDbEI7d0JBQ0UsT0FBTyxFQUFFLGlCQUFpQjt3QkFDMUIsUUFBUSxFQUFFLGtCQUFrQjt3QkFDNUIsS0FBSyxFQUFFLElBQUk7cUJBQ1osQ0FBQztnQkFDSixPQUFPLEVBQUUsQ0FBQyxnQkFBZ0IsRUFBRSxZQUFZLENBQUM7YUFDMUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBTb3J0QnlQaXBlIH0gZnJvbSAnLi9kaXJlY3RpdmVzL3NvcnQucGlwZSc7XHJcbmltcG9ydCB7IFJlc291cmNlUmVxdWVzdFNlcnZpY2UgfSBmcm9tICcuL3NlcnZpY2VzL2h0dHBjb25maWd1cmF0aW9uL3Jlc291cmNlcmVxdWVzdC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgTWVzc2FnZVRvYXN0IH0gZnJvbSAnLi9zZXJ2aWNlcy90b2FzdGVyL21lc3NhZ2UuY29tcG9uZW50JztcclxuaW1wb3J0IHsgTWVzc2FnZVNlcnZpY2UgfSBmcm9tICcuL3NlcnZpY2VzL3RvYXN0ZXIvbWVzc2FnZS5zZXJ2aWNlJztcclxuaW1wb3J0IHsgTmdNb2R1bGUsIE1vZHVsZVdpdGhQcm92aWRlcnMsIElucHV0IH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IEJyb3dzZXJBbmltYXRpb25zTW9kdWxlIH0gZnJvbSAnQGFuZ3VsYXIvcGxhdGZvcm0tYnJvd3Nlci9hbmltYXRpb25zJztcclxuaW1wb3J0IHsgQ29tbW9uTW9kdWxlIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uJztcclxuaW1wb3J0IHsgRm9ybXNNb2R1bGUsIFJlYWN0aXZlRm9ybXNNb2R1bGUgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcbmltcG9ydCB7IEh0dHBjYWxsU2VydmljZSB9IGZyb20gJy4vc2VydmljZXMvaHR0cGNvbmZpZ3VyYXRpb24vaHR0cGNhbGwuc2VydmljZSc7XHJcbmltcG9ydCB7IEh0dHBDbGllbnRNb2R1bGUsIEhUVFBfSU5URVJDRVBUT1JTIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBJbnRlcmNlcHRvclNlcnZpY2UgfSBmcm9tICcuL3NlcnZpY2VzL2h0dHBjb25maWd1cmF0aW9uL2ludGVyY2VwdG9yLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBMb2FkZXJTZXJ2aWNlIH0gZnJvbSAnLi9zZXJ2aWNlcy9zcGlubmVyL2xvYWRlci5zZXJ2aWNlJztcclxuaW1wb3J0IHsgQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSB9IGZyb20gJy4vc2VydmljZXMvc3RhcnR1cC9jb25maWd1cmF0aW9uc2V0dXAuc2VydmljZSc7XHJcbmltcG9ydCB7IFRvYXN0ck1vZHVsZSwgVG9hc3RDb250YWluZXJNb2R1bGUgfSBmcm9tICduZ3gtdG9hc3RyJztcclxuaW1wb3J0IHsgTWRlUG9wb3Zlck1vZHVsZSB9IGZyb20gJ0BtYXRlcmlhbC1leHRlbmRlZC9tZGUnO1xyXG5cclxuQE5nTW9kdWxlKHtcclxuICBkZWNsYXJhdGlvbnM6IFtcclxuICAgIE1lc3NhZ2VUb2FzdCxcclxuICAgIFNvcnRCeVBpcGVcclxuICBdLFxyXG4gIGVudHJ5Q29tcG9uZW50czogW01lc3NhZ2VUb2FzdF0sXHJcbiAgaW1wb3J0czogW1xyXG4gICAgQ29tbW9uTW9kdWxlLFxyXG4gICAgQnJvd3NlckFuaW1hdGlvbnNNb2R1bGUsXHJcbiAgICBGb3Jtc01vZHVsZSxcclxuICAgIFJlYWN0aXZlRm9ybXNNb2R1bGUsXHJcbiAgICBIdHRwQ2xpZW50TW9kdWxlLFxyXG4gICAgTWRlUG9wb3Zlck1vZHVsZSxcclxuICAgIFRvYXN0ck1vZHVsZS5mb3JSb290KHsgdG9hc3RDb21wb25lbnQ6IE1lc3NhZ2VUb2FzdCB9KSxcclxuICAgIFRvYXN0Q29udGFpbmVyTW9kdWxlXHJcbiAgXSxcclxuICBwcm92aWRlcnM6IFtIdHRwY2FsbFNlcnZpY2UsXHJcbiAgICBJbnRlcmNlcHRvclNlcnZpY2UsXHJcbiAgICB7XHJcbiAgICAgIHByb3ZpZGU6IEhUVFBfSU5URVJDRVBUT1JTLFxyXG4gICAgICB1c2VDbGFzczogSW50ZXJjZXB0b3JTZXJ2aWNlLFxyXG4gICAgICBtdWx0aTogdHJ1ZSxcclxuICAgIH1dLFxyXG4gIGV4cG9ydHM6IFtIdHRwQ2xpZW50TW9kdWxlLCBNZXNzYWdlVG9hc3RdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBBc3N1cmVjbGFpbXNDb21tb25Nb2R1bGUge1xyXG4gIHN0YXRpYyBmb3JSb290KCk6IE1vZHVsZVdpdGhQcm92aWRlcnMge1xyXG4gICAgcmV0dXJuIHtcclxuICAgICAgbmdNb2R1bGU6IEFzc3VyZWNsYWltc0NvbW1vbk1vZHVsZSxcclxuICAgICAgcHJvdmlkZXJzOiBbSHR0cGNhbGxTZXJ2aWNlLCBMb2FkZXJTZXJ2aWNlLCBNZXNzYWdlU2VydmljZSxcclxuICAgICAgICBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlLCBJbnRlcmNlcHRvclNlcnZpY2UsXHJcbiAgICAgICAgIFJlc291cmNlUmVxdWVzdFNlcnZpY2VdXHJcbiAgICB9O1xyXG4gIH1cclxufVxyXG4iXX0=