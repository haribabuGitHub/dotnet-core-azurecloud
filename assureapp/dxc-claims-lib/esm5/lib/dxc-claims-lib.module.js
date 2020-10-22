/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-claims-lib.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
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
var AssureclaimsCommonModule = /** @class */ (function () {
    function AssureclaimsCommonModule() {
    }
    /**
     * @return {?}
     */
    AssureclaimsCommonModule.forRoot = /**
     * @return {?}
     */
    function () {
        return {
            ngModule: AssureclaimsCommonModule,
            providers: [HttpcallService, LoaderService, MessageService,
                ConfigurationsetupService, InterceptorService,
                ResourceRequestService]
        };
    };
    AssureclaimsCommonModule.decorators = [
        { type: NgModule, args: [{
                    declarations: [
                        MessageToast
                        // SortByPipe, ResourcePipe, SearchPipe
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
    return AssureclaimsCommonModule;
}());
export { AssureclaimsCommonModule };
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWNsYWltcy1saWIubW9kdWxlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvZHhjLWNsYWltcy1saWIubW9kdWxlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQ0EsT0FBTyxFQUFFLHNCQUFzQixFQUFFLE1BQU0sc0RBQXNELENBQUM7QUFDOUYsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLHNDQUFzQyxDQUFDO0FBQ3BFLE9BQU8sRUFBRSxjQUFjLEVBQUUsTUFBTSxvQ0FBb0MsQ0FBQztBQUNwRSxPQUFPLEVBQUUsUUFBUSxFQUFvQyxNQUFNLGVBQWUsQ0FBQztBQUMzRSxPQUFPLEVBQUUsdUJBQXVCLEVBQUUsTUFBTSxzQ0FBc0MsQ0FBQztBQUMvRSxPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0saUJBQWlCLENBQUM7QUFDL0MsT0FBTyxFQUFFLFdBQVcsRUFBRSxtQkFBbUIsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ2xFLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSwrQ0FBK0MsQ0FBQztBQUNoRixPQUFPLEVBQUUsZ0JBQWdCLEVBQUUsaUJBQWlCLEVBQUUsTUFBTSxzQkFBc0IsQ0FBQztBQUMzRSxPQUFPLEVBQUUsa0JBQWtCLEVBQUUsTUFBTSxrREFBa0QsQ0FBQztBQUN0RixPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0sbUNBQW1DLENBQUM7QUFDbEUsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0sK0NBQStDLENBQUM7QUFDMUYsT0FBTyxFQUFFLFlBQVksRUFBRSxvQkFBb0IsRUFBRSxNQUFNLFlBQVksQ0FBQztBQUNoRSxPQUFPLEVBQUUsZ0JBQWdCLEVBQUUsTUFBTSx3QkFBd0IsQ0FBQztBQUUxRDtJQUFBO0lBa0NBLENBQUM7Ozs7SUFSUSxnQ0FBTzs7O0lBQWQ7UUFDRSxPQUFPO1lBQ0wsUUFBUSxFQUFFLHdCQUF3QjtZQUNsQyxTQUFTLEVBQUUsQ0FBQyxlQUFlLEVBQUUsYUFBYSxFQUFFLGNBQWM7Z0JBQ3hELHlCQUF5QixFQUFFLGtCQUFrQjtnQkFDN0Msc0JBQXNCLENBQUM7U0FDMUIsQ0FBQztJQUNKLENBQUM7O2dCQWpDRixRQUFRLFNBQUM7b0JBQ1IsWUFBWSxFQUFFO3dCQUNaLFlBQVk7d0JBQ1osdUNBQXVDO3FCQUN4QztvQkFDRCxlQUFlLEVBQUUsQ0FBQyxZQUFZLENBQUM7b0JBQy9CLE9BQU8sRUFBRTt3QkFDUCxZQUFZO3dCQUNaLHVCQUF1Qjt3QkFDdkIsV0FBVzt3QkFDWCxtQkFBbUI7d0JBQ25CLGdCQUFnQjt3QkFDaEIsZ0JBQWdCO3dCQUNoQixZQUFZLENBQUMsT0FBTyxDQUFDLEVBQUUsY0FBYyxFQUFFLFlBQVksRUFBRSxDQUFDO3dCQUN0RCxvQkFBb0I7cUJBQ3JCO29CQUNELFNBQVMsRUFBRSxDQUFDLGVBQWU7d0JBQ3pCLGtCQUFrQjt3QkFDbEI7NEJBQ0UsT0FBTyxFQUFFLGlCQUFpQjs0QkFDMUIsUUFBUSxFQUFFLGtCQUFrQjs0QkFDNUIsS0FBSyxFQUFFLElBQUk7eUJBQ1osQ0FBQztvQkFDSixPQUFPLEVBQUUsQ0FBQyxnQkFBZ0IsRUFBRSxZQUFZLENBQUM7aUJBQzFDOztJQVVELCtCQUFDO0NBQUEsQUFsQ0QsSUFrQ0M7U0FUWSx3QkFBd0IiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBSZXNvdXJjZVBpcGUgfSBmcm9tICcuL2RpcmVjdGl2ZXMvcGlwZXMvcmVzb3VyY2UvcmVzb3VyY2UucGlwZSc7XHJcbmltcG9ydCB7IFJlc291cmNlUmVxdWVzdFNlcnZpY2UgfSBmcm9tICcuL3NlcnZpY2VzL2h0dHBjb25maWd1cmF0aW9uL3Jlc291cmNlcmVxdWVzdC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgTWVzc2FnZVRvYXN0IH0gZnJvbSAnLi9zZXJ2aWNlcy90b2FzdGVyL21lc3NhZ2UuY29tcG9uZW50JztcclxuaW1wb3J0IHsgTWVzc2FnZVNlcnZpY2UgfSBmcm9tICcuL3NlcnZpY2VzL3RvYXN0ZXIvbWVzc2FnZS5zZXJ2aWNlJztcclxuaW1wb3J0IHsgTmdNb2R1bGUsIE1vZHVsZVdpdGhQcm92aWRlcnMsIElucHV0LCBQaXBlIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IEJyb3dzZXJBbmltYXRpb25zTW9kdWxlIH0gZnJvbSAnQGFuZ3VsYXIvcGxhdGZvcm0tYnJvd3Nlci9hbmltYXRpb25zJztcclxuaW1wb3J0IHsgQ29tbW9uTW9kdWxlIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uJztcclxuaW1wb3J0IHsgRm9ybXNNb2R1bGUsIFJlYWN0aXZlRm9ybXNNb2R1bGUgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcbmltcG9ydCB7IEh0dHBjYWxsU2VydmljZSB9IGZyb20gJy4vc2VydmljZXMvaHR0cGNvbmZpZ3VyYXRpb24vaHR0cGNhbGwuc2VydmljZSc7XHJcbmltcG9ydCB7IEh0dHBDbGllbnRNb2R1bGUsIEhUVFBfSU5URVJDRVBUT1JTIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBJbnRlcmNlcHRvclNlcnZpY2UgfSBmcm9tICcuL3NlcnZpY2VzL2h0dHBjb25maWd1cmF0aW9uL2ludGVyY2VwdG9yLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBMb2FkZXJTZXJ2aWNlIH0gZnJvbSAnLi9zZXJ2aWNlcy9zcGlubmVyL2xvYWRlci5zZXJ2aWNlJztcclxuaW1wb3J0IHsgQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSB9IGZyb20gJy4vc2VydmljZXMvc3RhcnR1cC9jb25maWd1cmF0aW9uc2V0dXAuc2VydmljZSc7XHJcbmltcG9ydCB7IFRvYXN0ck1vZHVsZSwgVG9hc3RDb250YWluZXJNb2R1bGUgfSBmcm9tICduZ3gtdG9hc3RyJztcclxuaW1wb3J0IHsgTWRlUG9wb3Zlck1vZHVsZSB9IGZyb20gJ0BtYXRlcmlhbC1leHRlbmRlZC9tZGUnO1xyXG5cclxuQE5nTW9kdWxlKHtcclxuICBkZWNsYXJhdGlvbnM6IFtcclxuICAgIE1lc3NhZ2VUb2FzdFxyXG4gICAgLy8gU29ydEJ5UGlwZSwgUmVzb3VyY2VQaXBlLCBTZWFyY2hQaXBlXHJcbiAgXSxcclxuICBlbnRyeUNvbXBvbmVudHM6IFtNZXNzYWdlVG9hc3RdLFxyXG4gIGltcG9ydHM6IFtcclxuICAgIENvbW1vbk1vZHVsZSxcclxuICAgIEJyb3dzZXJBbmltYXRpb25zTW9kdWxlLFxyXG4gICAgRm9ybXNNb2R1bGUsXHJcbiAgICBSZWFjdGl2ZUZvcm1zTW9kdWxlLFxyXG4gICAgSHR0cENsaWVudE1vZHVsZSxcclxuICAgIE1kZVBvcG92ZXJNb2R1bGUsXHJcbiAgICBUb2FzdHJNb2R1bGUuZm9yUm9vdCh7IHRvYXN0Q29tcG9uZW50OiBNZXNzYWdlVG9hc3QgfSksXHJcbiAgICBUb2FzdENvbnRhaW5lck1vZHVsZVxyXG4gIF0sXHJcbiAgcHJvdmlkZXJzOiBbSHR0cGNhbGxTZXJ2aWNlLFxyXG4gICAgSW50ZXJjZXB0b3JTZXJ2aWNlLFxyXG4gICAge1xyXG4gICAgICBwcm92aWRlOiBIVFRQX0lOVEVSQ0VQVE9SUyxcclxuICAgICAgdXNlQ2xhc3M6IEludGVyY2VwdG9yU2VydmljZSxcclxuICAgICAgbXVsdGk6IHRydWUsXHJcbiAgICB9XSxcclxuICBleHBvcnRzOiBbSHR0cENsaWVudE1vZHVsZSwgTWVzc2FnZVRvYXN0XVxyXG59KVxyXG5leHBvcnQgY2xhc3MgQXNzdXJlY2xhaW1zQ29tbW9uTW9kdWxlIHtcclxuICBzdGF0aWMgZm9yUm9vdCgpOiBNb2R1bGVXaXRoUHJvdmlkZXJzIHtcclxuICAgIHJldHVybiB7XHJcbiAgICAgIG5nTW9kdWxlOiBBc3N1cmVjbGFpbXNDb21tb25Nb2R1bGUsXHJcbiAgICAgIHByb3ZpZGVyczogW0h0dHBjYWxsU2VydmljZSwgTG9hZGVyU2VydmljZSwgTWVzc2FnZVNlcnZpY2UsXHJcbiAgICAgICAgQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSwgSW50ZXJjZXB0b3JTZXJ2aWNlLFxyXG4gICAgICAgIFJlc291cmNlUmVxdWVzdFNlcnZpY2VdXHJcbiAgICB9O1xyXG4gIH1cclxufVxyXG4iXX0=