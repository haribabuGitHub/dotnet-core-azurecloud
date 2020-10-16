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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWNsYWltcy1saWIubW9kdWxlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvZHhjLWNsYWltcy1saWIubW9kdWxlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUlBLE9BQU8sRUFBRSxzQkFBc0IsRUFBRSxNQUFNLHNEQUFzRCxDQUFDO0FBQzlGLE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSxzQ0FBc0MsQ0FBQztBQUNwRSxPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0sb0NBQW9DLENBQUM7QUFDcEUsT0FBTyxFQUFFLFFBQVEsRUFBb0MsTUFBTSxlQUFlLENBQUM7QUFDM0UsT0FBTyxFQUFFLHVCQUF1QixFQUFFLE1BQU0sc0NBQXNDLENBQUM7QUFDL0UsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLGlCQUFpQixDQUFDO0FBQy9DLE9BQU8sRUFBRSxXQUFXLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUNsRSxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sK0NBQStDLENBQUM7QUFDaEYsT0FBTyxFQUFFLGdCQUFnQixFQUFFLGlCQUFpQixFQUFFLE1BQU0sc0JBQXNCLENBQUM7QUFDM0UsT0FBTyxFQUFFLGtCQUFrQixFQUFFLE1BQU0sa0RBQWtELENBQUM7QUFDdEYsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLG1DQUFtQyxDQUFDO0FBQ2xFLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLCtDQUErQyxDQUFDO0FBQzFGLE9BQU8sRUFBRSxZQUFZLEVBQUUsb0JBQW9CLEVBQUUsTUFBTSxZQUFZLENBQUM7QUFDaEUsT0FBTyxFQUFFLGdCQUFnQixFQUFFLE1BQU0sd0JBQXdCLENBQUM7QUEyQjFELE1BQU0sT0FBTyx3QkFBd0I7Ozs7SUFDbkMsTUFBTSxDQUFDLE9BQU87UUFDWixPQUFPO1lBQ0wsUUFBUSxFQUFFLHdCQUF3QjtZQUNsQyxTQUFTLEVBQUUsQ0FBQyxlQUFlLEVBQUUsYUFBYSxFQUFFLGNBQWM7Z0JBQ3hELHlCQUF5QixFQUFFLGtCQUFrQjtnQkFDN0Msc0JBQXNCLENBQUM7U0FDMUIsQ0FBQztJQUNKLENBQUM7OztZQWpDRixRQUFRLFNBQUM7Z0JBQ1IsWUFBWSxFQUFFO29CQUNaLFlBQVk7aUJBRWI7Z0JBQ0QsZUFBZSxFQUFFLENBQUMsWUFBWSxDQUFDO2dCQUMvQixPQUFPLEVBQUU7b0JBQ1AsWUFBWTtvQkFDWix1QkFBdUI7b0JBQ3ZCLFdBQVc7b0JBQ1gsbUJBQW1CO29CQUNuQixnQkFBZ0I7b0JBQ2hCLGdCQUFnQjtvQkFDaEIsWUFBWSxDQUFDLE9BQU8sQ0FBQyxFQUFFLGNBQWMsRUFBRSxZQUFZLEVBQUUsQ0FBQztvQkFDdEQsb0JBQW9CO2lCQUNyQjtnQkFDRCxTQUFTLEVBQUUsQ0FBQyxlQUFlO29CQUN6QixrQkFBa0I7b0JBQ2xCO3dCQUNFLE9BQU8sRUFBRSxpQkFBaUI7d0JBQzFCLFFBQVEsRUFBRSxrQkFBa0I7d0JBQzVCLEtBQUssRUFBRSxJQUFJO3FCQUNaLENBQUM7Z0JBQ0osT0FBTyxFQUFFLENBQUMsZ0JBQWdCLEVBQUUsWUFBWSxDQUFDO2FBQzFDIiwic291cmNlc0NvbnRlbnQiOlsiLy8gaW1wb3J0IHsgU2VhcmNoUGlwZSB9IGZyb20gJy4vZGlyZWN0aXZlcy9waXBlcy9zZWFyY2gucGlwZSc7XHJcbmltcG9ydCB7IFJlc291cmNlUGlwZSB9IGZyb20gJy4vZGlyZWN0aXZlcy9waXBlcy9yZXNvdXJjZS9yZXNvdXJjZS5waXBlJztcclxuLy8gaW1wb3J0IHsgU29ydEJ5UGlwZSB9IGZyb20gJy4vZGlyZWN0aXZlcy9waXBlcy9zb3J0LnBpcGUnO1xyXG5cclxuaW1wb3J0IHsgUmVzb3VyY2VSZXF1ZXN0U2VydmljZSB9IGZyb20gJy4vc2VydmljZXMvaHR0cGNvbmZpZ3VyYXRpb24vcmVzb3VyY2VyZXF1ZXN0LnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBNZXNzYWdlVG9hc3QgfSBmcm9tICcuL3NlcnZpY2VzL3RvYXN0ZXIvbWVzc2FnZS5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBNZXNzYWdlU2VydmljZSB9IGZyb20gJy4vc2VydmljZXMvdG9hc3Rlci9tZXNzYWdlLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBOZ01vZHVsZSwgTW9kdWxlV2l0aFByb3ZpZGVycywgSW5wdXQsIFBpcGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgQnJvd3NlckFuaW1hdGlvbnNNb2R1bGUgfSBmcm9tICdAYW5ndWxhci9wbGF0Zm9ybS1icm93c2VyL2FuaW1hdGlvbnMnO1xyXG5pbXBvcnQgeyBDb21tb25Nb2R1bGUgfSBmcm9tICdAYW5ndWxhci9jb21tb24nO1xyXG5pbXBvcnQgeyBGb3Jtc01vZHVsZSwgUmVhY3RpdmVGb3Jtc01vZHVsZSB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgSHR0cGNhbGxTZXJ2aWNlIH0gZnJvbSAnLi9zZXJ2aWNlcy9odHRwY29uZmlndXJhdGlvbi9odHRwY2FsbC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgSHR0cENsaWVudE1vZHVsZSwgSFRUUF9JTlRFUkNFUFRPUlMgfSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IEludGVyY2VwdG9yU2VydmljZSB9IGZyb20gJy4vc2VydmljZXMvaHR0cGNvbmZpZ3VyYXRpb24vaW50ZXJjZXB0b3Iuc2VydmljZSc7XHJcbmltcG9ydCB7IExvYWRlclNlcnZpY2UgfSBmcm9tICcuL3NlcnZpY2VzL3NwaW5uZXIvbG9hZGVyLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi9zZXJ2aWNlcy9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgVG9hc3RyTW9kdWxlLCBUb2FzdENvbnRhaW5lck1vZHVsZSB9IGZyb20gJ25neC10b2FzdHInO1xyXG5pbXBvcnQgeyBNZGVQb3BvdmVyTW9kdWxlIH0gZnJvbSAnQG1hdGVyaWFsLWV4dGVuZGVkL21kZSc7XHJcblxyXG5ATmdNb2R1bGUoe1xyXG4gIGRlY2xhcmF0aW9uczogW1xyXG4gICAgTWVzc2FnZVRvYXN0LFxyXG4gICAgLy8gU29ydEJ5UGlwZSwgUmVzb3VyY2VQaXBlLCBTZWFyY2hQaXBlXHJcbiAgXSxcclxuICBlbnRyeUNvbXBvbmVudHM6IFtNZXNzYWdlVG9hc3RdLFxyXG4gIGltcG9ydHM6IFtcclxuICAgIENvbW1vbk1vZHVsZSxcclxuICAgIEJyb3dzZXJBbmltYXRpb25zTW9kdWxlLFxyXG4gICAgRm9ybXNNb2R1bGUsXHJcbiAgICBSZWFjdGl2ZUZvcm1zTW9kdWxlLFxyXG4gICAgSHR0cENsaWVudE1vZHVsZSxcclxuICAgIE1kZVBvcG92ZXJNb2R1bGUsXHJcbiAgICBUb2FzdHJNb2R1bGUuZm9yUm9vdCh7IHRvYXN0Q29tcG9uZW50OiBNZXNzYWdlVG9hc3QgfSksXHJcbiAgICBUb2FzdENvbnRhaW5lck1vZHVsZVxyXG4gIF0sXHJcbiAgcHJvdmlkZXJzOiBbSHR0cGNhbGxTZXJ2aWNlLFxyXG4gICAgSW50ZXJjZXB0b3JTZXJ2aWNlLFxyXG4gICAge1xyXG4gICAgICBwcm92aWRlOiBIVFRQX0lOVEVSQ0VQVE9SUyxcclxuICAgICAgdXNlQ2xhc3M6IEludGVyY2VwdG9yU2VydmljZSxcclxuICAgICAgbXVsdGk6IHRydWUsXHJcbiAgICB9XSxcclxuICBleHBvcnRzOiBbSHR0cENsaWVudE1vZHVsZSwgTWVzc2FnZVRvYXN0XVxyXG59KVxyXG5leHBvcnQgY2xhc3MgQXNzdXJlY2xhaW1zQ29tbW9uTW9kdWxlIHtcclxuICBzdGF0aWMgZm9yUm9vdCgpOiBNb2R1bGVXaXRoUHJvdmlkZXJzIHtcclxuICAgIHJldHVybiB7XHJcbiAgICAgIG5nTW9kdWxlOiBBc3N1cmVjbGFpbXNDb21tb25Nb2R1bGUsXHJcbiAgICAgIHByb3ZpZGVyczogW0h0dHBjYWxsU2VydmljZSwgTG9hZGVyU2VydmljZSwgTWVzc2FnZVNlcnZpY2UsXHJcbiAgICAgICAgQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSwgSW50ZXJjZXB0b3JTZXJ2aWNlLFxyXG4gICAgICAgIFJlc291cmNlUmVxdWVzdFNlcnZpY2VdXHJcbiAgICB9O1xyXG4gIH1cclxufVxyXG4iXX0=