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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWNsYWltcy1saWIubW9kdWxlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvZHhjLWNsYWltcy1saWIubW9kdWxlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUlBLE9BQU8sRUFBRSxzQkFBc0IsRUFBRSxNQUFNLHNEQUFzRCxDQUFDO0FBQzlGLE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSxzQ0FBc0MsQ0FBQztBQUNwRSxPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0sb0NBQW9DLENBQUM7QUFDcEUsT0FBTyxFQUFFLFFBQVEsRUFBb0MsTUFBTSxlQUFlLENBQUM7QUFDM0UsT0FBTyxFQUFFLHVCQUF1QixFQUFFLE1BQU0sc0NBQXNDLENBQUM7QUFDL0UsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLGlCQUFpQixDQUFDO0FBQy9DLE9BQU8sRUFBRSxXQUFXLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUNsRSxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sK0NBQStDLENBQUM7QUFDaEYsT0FBTyxFQUFFLGdCQUFnQixFQUFFLGlCQUFpQixFQUFFLE1BQU0sc0JBQXNCLENBQUM7QUFDM0UsT0FBTyxFQUFFLGtCQUFrQixFQUFFLE1BQU0sa0RBQWtELENBQUM7QUFDdEYsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLG1DQUFtQyxDQUFDO0FBQ2xFLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLCtDQUErQyxDQUFDO0FBQzFGLE9BQU8sRUFBRSxZQUFZLEVBQUUsb0JBQW9CLEVBQUUsTUFBTSxZQUFZLENBQUM7QUFDaEUsT0FBTyxFQUFFLGdCQUFnQixFQUFFLE1BQU0sd0JBQXdCLENBQUM7QUFFMUQ7SUFBQTtJQWtDQSxDQUFDOzs7O0lBUlEsZ0NBQU87OztJQUFkO1FBQ0UsT0FBTztZQUNMLFFBQVEsRUFBRSx3QkFBd0I7WUFDbEMsU0FBUyxFQUFFLENBQUMsZUFBZSxFQUFFLGFBQWEsRUFBRSxjQUFjO2dCQUN4RCx5QkFBeUIsRUFBRSxrQkFBa0I7Z0JBQzdDLHNCQUFzQixDQUFDO1NBQzFCLENBQUM7SUFDSixDQUFDOztnQkFqQ0YsUUFBUSxTQUFDO29CQUNSLFlBQVksRUFBRTt3QkFDWixZQUFZO3dCQUNaLHVDQUF1QztxQkFDeEM7b0JBQ0QsZUFBZSxFQUFFLENBQUMsWUFBWSxDQUFDO29CQUMvQixPQUFPLEVBQUU7d0JBQ1AsWUFBWTt3QkFDWix1QkFBdUI7d0JBQ3ZCLFdBQVc7d0JBQ1gsbUJBQW1CO3dCQUNuQixnQkFBZ0I7d0JBQ2hCLGdCQUFnQjt3QkFDaEIsWUFBWSxDQUFDLE9BQU8sQ0FBQyxFQUFFLGNBQWMsRUFBRSxZQUFZLEVBQUUsQ0FBQzt3QkFDdEQsb0JBQW9CO3FCQUNyQjtvQkFDRCxTQUFTLEVBQUUsQ0FBQyxlQUFlO3dCQUN6QixrQkFBa0I7d0JBQ2xCOzRCQUNFLE9BQU8sRUFBRSxpQkFBaUI7NEJBQzFCLFFBQVEsRUFBRSxrQkFBa0I7NEJBQzVCLEtBQUssRUFBRSxJQUFJO3lCQUNaLENBQUM7b0JBQ0osT0FBTyxFQUFFLENBQUMsZ0JBQWdCLEVBQUUsWUFBWSxDQUFDO2lCQUMxQzs7SUFVRCwrQkFBQztDQUFBLEFBbENELElBa0NDO1NBVFksd0JBQXdCIiwic291cmNlc0NvbnRlbnQiOlsiLy8gaW1wb3J0IHsgU2VhcmNoUGlwZSB9IGZyb20gJy4vZGlyZWN0aXZlcy9waXBlcy9zZWFyY2gucGlwZSc7XHJcbmltcG9ydCB7IFJlc291cmNlUGlwZSB9IGZyb20gJy4vZGlyZWN0aXZlcy9waXBlcy9yZXNvdXJjZS9yZXNvdXJjZS5waXBlJztcclxuLy8gaW1wb3J0IHsgU29ydEJ5UGlwZSB9IGZyb20gJy4vZGlyZWN0aXZlcy9waXBlcy9zb3J0LnBpcGUnO1xyXG5cclxuaW1wb3J0IHsgUmVzb3VyY2VSZXF1ZXN0U2VydmljZSB9IGZyb20gJy4vc2VydmljZXMvaHR0cGNvbmZpZ3VyYXRpb24vcmVzb3VyY2VyZXF1ZXN0LnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBNZXNzYWdlVG9hc3QgfSBmcm9tICcuL3NlcnZpY2VzL3RvYXN0ZXIvbWVzc2FnZS5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBNZXNzYWdlU2VydmljZSB9IGZyb20gJy4vc2VydmljZXMvdG9hc3Rlci9tZXNzYWdlLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBOZ01vZHVsZSwgTW9kdWxlV2l0aFByb3ZpZGVycywgSW5wdXQsIFBpcGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgQnJvd3NlckFuaW1hdGlvbnNNb2R1bGUgfSBmcm9tICdAYW5ndWxhci9wbGF0Zm9ybS1icm93c2VyL2FuaW1hdGlvbnMnO1xyXG5pbXBvcnQgeyBDb21tb25Nb2R1bGUgfSBmcm9tICdAYW5ndWxhci9jb21tb24nO1xyXG5pbXBvcnQgeyBGb3Jtc01vZHVsZSwgUmVhY3RpdmVGb3Jtc01vZHVsZSB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgSHR0cGNhbGxTZXJ2aWNlIH0gZnJvbSAnLi9zZXJ2aWNlcy9odHRwY29uZmlndXJhdGlvbi9odHRwY2FsbC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgSHR0cENsaWVudE1vZHVsZSwgSFRUUF9JTlRFUkNFUFRPUlMgfSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IEludGVyY2VwdG9yU2VydmljZSB9IGZyb20gJy4vc2VydmljZXMvaHR0cGNvbmZpZ3VyYXRpb24vaW50ZXJjZXB0b3Iuc2VydmljZSc7XHJcbmltcG9ydCB7IExvYWRlclNlcnZpY2UgfSBmcm9tICcuL3NlcnZpY2VzL3NwaW5uZXIvbG9hZGVyLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi9zZXJ2aWNlcy9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgVG9hc3RyTW9kdWxlLCBUb2FzdENvbnRhaW5lck1vZHVsZSB9IGZyb20gJ25neC10b2FzdHInO1xyXG5pbXBvcnQgeyBNZGVQb3BvdmVyTW9kdWxlIH0gZnJvbSAnQG1hdGVyaWFsLWV4dGVuZGVkL21kZSc7XHJcblxyXG5ATmdNb2R1bGUoe1xyXG4gIGRlY2xhcmF0aW9uczogW1xyXG4gICAgTWVzc2FnZVRvYXN0XHJcbiAgICAvLyBTb3J0QnlQaXBlLCBSZXNvdXJjZVBpcGUsIFNlYXJjaFBpcGVcclxuICBdLFxyXG4gIGVudHJ5Q29tcG9uZW50czogW01lc3NhZ2VUb2FzdF0sXHJcbiAgaW1wb3J0czogW1xyXG4gICAgQ29tbW9uTW9kdWxlLFxyXG4gICAgQnJvd3NlckFuaW1hdGlvbnNNb2R1bGUsXHJcbiAgICBGb3Jtc01vZHVsZSxcclxuICAgIFJlYWN0aXZlRm9ybXNNb2R1bGUsXHJcbiAgICBIdHRwQ2xpZW50TW9kdWxlLFxyXG4gICAgTWRlUG9wb3Zlck1vZHVsZSxcclxuICAgIFRvYXN0ck1vZHVsZS5mb3JSb290KHsgdG9hc3RDb21wb25lbnQ6IE1lc3NhZ2VUb2FzdCB9KSxcclxuICAgIFRvYXN0Q29udGFpbmVyTW9kdWxlXHJcbiAgXSxcclxuICBwcm92aWRlcnM6IFtIdHRwY2FsbFNlcnZpY2UsXHJcbiAgICBJbnRlcmNlcHRvclNlcnZpY2UsXHJcbiAgICB7XHJcbiAgICAgIHByb3ZpZGU6IEhUVFBfSU5URVJDRVBUT1JTLFxyXG4gICAgICB1c2VDbGFzczogSW50ZXJjZXB0b3JTZXJ2aWNlLFxyXG4gICAgICBtdWx0aTogdHJ1ZSxcclxuICAgIH1dLFxyXG4gIGV4cG9ydHM6IFtIdHRwQ2xpZW50TW9kdWxlLCBNZXNzYWdlVG9hc3RdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBBc3N1cmVjbGFpbXNDb21tb25Nb2R1bGUge1xyXG4gIHN0YXRpYyBmb3JSb290KCk6IE1vZHVsZVdpdGhQcm92aWRlcnMge1xyXG4gICAgcmV0dXJuIHtcclxuICAgICAgbmdNb2R1bGU6IEFzc3VyZWNsYWltc0NvbW1vbk1vZHVsZSxcclxuICAgICAgcHJvdmlkZXJzOiBbSHR0cGNhbGxTZXJ2aWNlLCBMb2FkZXJTZXJ2aWNlLCBNZXNzYWdlU2VydmljZSxcclxuICAgICAgICBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlLCBJbnRlcmNlcHRvclNlcnZpY2UsXHJcbiAgICAgICAgUmVzb3VyY2VSZXF1ZXN0U2VydmljZV1cclxuICAgIH07XHJcbiAgfVxyXG59XHJcbiJdfQ==