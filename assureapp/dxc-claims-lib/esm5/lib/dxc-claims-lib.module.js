/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-claims-lib.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
// import { SortByPipe } from './directives/pipes/sort.pipe';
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
                        MessageToast,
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWNsYWltcy1saWIubW9kdWxlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvZHhjLWNsYWltcy1saWIubW9kdWxlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUlBLE9BQU8sRUFBRSxzQkFBc0IsRUFBRSxNQUFNLHNEQUFzRCxDQUFDO0FBQzlGLE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSxzQ0FBc0MsQ0FBQztBQUNwRSxPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0sb0NBQW9DLENBQUM7QUFDcEUsT0FBTyxFQUFFLFFBQVEsRUFBb0MsTUFBTSxlQUFlLENBQUM7QUFDM0UsT0FBTyxFQUFFLHVCQUF1QixFQUFFLE1BQU0sc0NBQXNDLENBQUM7QUFDL0UsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLGlCQUFpQixDQUFDO0FBQy9DLE9BQU8sRUFBRSxXQUFXLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUNsRSxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sK0NBQStDLENBQUM7QUFDaEYsT0FBTyxFQUFFLGdCQUFnQixFQUFFLGlCQUFpQixFQUFFLE1BQU0sc0JBQXNCLENBQUM7QUFDM0UsT0FBTyxFQUFFLGtCQUFrQixFQUFFLE1BQU0sa0RBQWtELENBQUM7QUFDdEYsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLG1DQUFtQyxDQUFDO0FBQ2xFLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLCtDQUErQyxDQUFDO0FBQzFGLE9BQU8sRUFBRSxZQUFZLEVBQUUsb0JBQW9CLEVBQUUsTUFBTSxZQUFZLENBQUM7QUFDaEUsT0FBTyxFQUFFLGdCQUFnQixFQUFFLE1BQU0sd0JBQXdCLENBQUM7QUFFMUQ7SUFBQTtJQWtDQSxDQUFDOzs7O0lBUlEsZ0NBQU87OztJQUFkO1FBQ0UsT0FBTztZQUNMLFFBQVEsRUFBRSx3QkFBd0I7WUFDbEMsU0FBUyxFQUFFLENBQUMsZUFBZSxFQUFFLGFBQWEsRUFBRSxjQUFjO2dCQUN4RCx5QkFBeUIsRUFBRSxrQkFBa0I7Z0JBQzdDLHNCQUFzQixDQUFDO1NBQzFCLENBQUM7SUFDSixDQUFDOztnQkFqQ0YsUUFBUSxTQUFDO29CQUNSLFlBQVksRUFBRTt3QkFDWixZQUFZO3FCQUViO29CQUNELGVBQWUsRUFBRSxDQUFDLFlBQVksQ0FBQztvQkFDL0IsT0FBTyxFQUFFO3dCQUNQLFlBQVk7d0JBQ1osdUJBQXVCO3dCQUN2QixXQUFXO3dCQUNYLG1CQUFtQjt3QkFDbkIsZ0JBQWdCO3dCQUNoQixnQkFBZ0I7d0JBQ2hCLFlBQVksQ0FBQyxPQUFPLENBQUMsRUFBRSxjQUFjLEVBQUUsWUFBWSxFQUFFLENBQUM7d0JBQ3RELG9CQUFvQjtxQkFDckI7b0JBQ0QsU0FBUyxFQUFFLENBQUMsZUFBZTt3QkFDekIsa0JBQWtCO3dCQUNsQjs0QkFDRSxPQUFPLEVBQUUsaUJBQWlCOzRCQUMxQixRQUFRLEVBQUUsa0JBQWtCOzRCQUM1QixLQUFLLEVBQUUsSUFBSTt5QkFDWixDQUFDO29CQUNKLE9BQU8sRUFBRSxDQUFDLGdCQUFnQixFQUFFLFlBQVksQ0FBQztpQkFDMUM7O0lBVUQsK0JBQUM7Q0FBQSxBQWxDRCxJQWtDQztTQVRZLHdCQUF3QiIsInNvdXJjZXNDb250ZW50IjpbIi8vIGltcG9ydCB7IFNlYXJjaFBpcGUgfSBmcm9tICcuL2RpcmVjdGl2ZXMvcGlwZXMvc2VhcmNoLnBpcGUnO1xyXG5pbXBvcnQgeyBSZXNvdXJjZVBpcGUgfSBmcm9tICcuL2RpcmVjdGl2ZXMvcGlwZXMvcmVzb3VyY2UvcmVzb3VyY2UucGlwZSc7XHJcbi8vIGltcG9ydCB7IFNvcnRCeVBpcGUgfSBmcm9tICcuL2RpcmVjdGl2ZXMvcGlwZXMvc29ydC5waXBlJztcclxuXHJcbmltcG9ydCB7IFJlc291cmNlUmVxdWVzdFNlcnZpY2UgfSBmcm9tICcuL3NlcnZpY2VzL2h0dHBjb25maWd1cmF0aW9uL3Jlc291cmNlcmVxdWVzdC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgTWVzc2FnZVRvYXN0IH0gZnJvbSAnLi9zZXJ2aWNlcy90b2FzdGVyL21lc3NhZ2UuY29tcG9uZW50JztcclxuaW1wb3J0IHsgTWVzc2FnZVNlcnZpY2UgfSBmcm9tICcuL3NlcnZpY2VzL3RvYXN0ZXIvbWVzc2FnZS5zZXJ2aWNlJztcclxuaW1wb3J0IHsgTmdNb2R1bGUsIE1vZHVsZVdpdGhQcm92aWRlcnMsIElucHV0LCBQaXBlIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IEJyb3dzZXJBbmltYXRpb25zTW9kdWxlIH0gZnJvbSAnQGFuZ3VsYXIvcGxhdGZvcm0tYnJvd3Nlci9hbmltYXRpb25zJztcclxuaW1wb3J0IHsgQ29tbW9uTW9kdWxlIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uJztcclxuaW1wb3J0IHsgRm9ybXNNb2R1bGUsIFJlYWN0aXZlRm9ybXNNb2R1bGUgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcbmltcG9ydCB7IEh0dHBjYWxsU2VydmljZSB9IGZyb20gJy4vc2VydmljZXMvaHR0cGNvbmZpZ3VyYXRpb24vaHR0cGNhbGwuc2VydmljZSc7XHJcbmltcG9ydCB7IEh0dHBDbGllbnRNb2R1bGUsIEhUVFBfSU5URVJDRVBUT1JTIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBJbnRlcmNlcHRvclNlcnZpY2UgfSBmcm9tICcuL3NlcnZpY2VzL2h0dHBjb25maWd1cmF0aW9uL2ludGVyY2VwdG9yLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBMb2FkZXJTZXJ2aWNlIH0gZnJvbSAnLi9zZXJ2aWNlcy9zcGlubmVyL2xvYWRlci5zZXJ2aWNlJztcclxuaW1wb3J0IHsgQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSB9IGZyb20gJy4vc2VydmljZXMvc3RhcnR1cC9jb25maWd1cmF0aW9uc2V0dXAuc2VydmljZSc7XHJcbmltcG9ydCB7IFRvYXN0ck1vZHVsZSwgVG9hc3RDb250YWluZXJNb2R1bGUgfSBmcm9tICduZ3gtdG9hc3RyJztcclxuaW1wb3J0IHsgTWRlUG9wb3Zlck1vZHVsZSB9IGZyb20gJ0BtYXRlcmlhbC1leHRlbmRlZC9tZGUnO1xyXG5cclxuQE5nTW9kdWxlKHtcclxuICBkZWNsYXJhdGlvbnM6IFtcclxuICAgIE1lc3NhZ2VUb2FzdCxcclxuICAgIC8vIFNvcnRCeVBpcGUsIFJlc291cmNlUGlwZSwgU2VhcmNoUGlwZVxyXG4gIF0sXHJcbiAgZW50cnlDb21wb25lbnRzOiBbTWVzc2FnZVRvYXN0XSxcclxuICBpbXBvcnRzOiBbXHJcbiAgICBDb21tb25Nb2R1bGUsXHJcbiAgICBCcm93c2VyQW5pbWF0aW9uc01vZHVsZSxcclxuICAgIEZvcm1zTW9kdWxlLFxyXG4gICAgUmVhY3RpdmVGb3Jtc01vZHVsZSxcclxuICAgIEh0dHBDbGllbnRNb2R1bGUsXHJcbiAgICBNZGVQb3BvdmVyTW9kdWxlLFxyXG4gICAgVG9hc3RyTW9kdWxlLmZvclJvb3QoeyB0b2FzdENvbXBvbmVudDogTWVzc2FnZVRvYXN0IH0pLFxyXG4gICAgVG9hc3RDb250YWluZXJNb2R1bGVcclxuICBdLFxyXG4gIHByb3ZpZGVyczogW0h0dHBjYWxsU2VydmljZSxcclxuICAgIEludGVyY2VwdG9yU2VydmljZSxcclxuICAgIHtcclxuICAgICAgcHJvdmlkZTogSFRUUF9JTlRFUkNFUFRPUlMsXHJcbiAgICAgIHVzZUNsYXNzOiBJbnRlcmNlcHRvclNlcnZpY2UsXHJcbiAgICAgIG11bHRpOiB0cnVlLFxyXG4gICAgfV0sXHJcbiAgZXhwb3J0czogW0h0dHBDbGllbnRNb2R1bGUsIE1lc3NhZ2VUb2FzdF1cclxufSlcclxuZXhwb3J0IGNsYXNzIEFzc3VyZWNsYWltc0NvbW1vbk1vZHVsZSB7XHJcbiAgc3RhdGljIGZvclJvb3QoKTogTW9kdWxlV2l0aFByb3ZpZGVycyB7XHJcbiAgICByZXR1cm4ge1xyXG4gICAgICBuZ01vZHVsZTogQXNzdXJlY2xhaW1zQ29tbW9uTW9kdWxlLFxyXG4gICAgICBwcm92aWRlcnM6IFtIdHRwY2FsbFNlcnZpY2UsIExvYWRlclNlcnZpY2UsIE1lc3NhZ2VTZXJ2aWNlLFxyXG4gICAgICAgIENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UsIEludGVyY2VwdG9yU2VydmljZSxcclxuICAgICAgICBSZXNvdXJjZVJlcXVlc3RTZXJ2aWNlXVxyXG4gICAgfTtcclxuICB9XHJcbn1cclxuIl19