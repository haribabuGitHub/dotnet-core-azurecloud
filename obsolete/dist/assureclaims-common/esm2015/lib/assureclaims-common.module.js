/**
 * @fileoverview added by tsickle
 * Generated from: lib/assureclaims-common.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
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
// import { MandatoryDirective } from './directives/mandatory.directive';
import { MdePopoverModule } from '@material-extended/mde';
export class AssureclaimsCommonModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: AssureclaimsCommonModule,
            providers: [HttpcallService, LoaderService, MessageService,
                ConfigurationsetupService, InterceptorService]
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiYXNzdXJlY2xhaW1zLWNvbW1vbi5tb2R1bGUuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2Fzc3VyZWNsYWltcy1jb21tb24ubW9kdWxlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLHNDQUFzQyxDQUFDO0FBQ3BFLE9BQU8sRUFBRSxjQUFjLEVBQUUsTUFBTSxvQ0FBb0MsQ0FBQztBQUNwRSxPQUFPLEVBQUUsUUFBUSxFQUE4QixNQUFNLGVBQWUsQ0FBQztBQUNyRSxPQUFPLEVBQUUsdUJBQXVCLEVBQUUsTUFBTSxzQ0FBc0MsQ0FBQztBQUMvRSxPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0saUJBQWlCLENBQUM7QUFDL0MsT0FBTyxFQUFFLFdBQVcsRUFBRSxtQkFBbUIsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ2xFLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSwrQ0FBK0MsQ0FBQztBQUNoRixPQUFPLEVBQUUsZ0JBQWdCLEVBQUUsaUJBQWlCLEVBQUUsTUFBTSxzQkFBc0IsQ0FBQztBQUMzRSxPQUFPLEVBQUUsa0JBQWtCLEVBQUUsTUFBTSxrREFBa0QsQ0FBQztBQUN0RixPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0sbUNBQW1DLENBQUM7QUFDbEUsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0sK0NBQStDLENBQUM7QUFDMUYsT0FBTyxFQUFFLFlBQVksRUFBRSxvQkFBb0IsRUFBRSxNQUFNLFlBQVksQ0FBQzs7QUFFaEUsT0FBTyxFQUFFLGdCQUFnQixFQUFFLE1BQU0sd0JBQXdCLENBQUM7QUEyQjFELE1BQU0sT0FBTyx3QkFBd0I7Ozs7SUFDbkMsTUFBTSxDQUFDLE9BQU87UUFDWixPQUFPO1lBQ0wsUUFBUSxFQUFFLHdCQUF3QjtZQUNsQyxTQUFTLEVBQUUsQ0FBQyxlQUFlLEVBQUUsYUFBYSxFQUFFLGNBQWM7Z0JBQ3hELHlCQUF5QixFQUFFLGtCQUFrQixDQUFDO1NBQ2pELENBQUM7SUFDSixDQUFDOzs7WUFoQ0YsUUFBUSxTQUFDO2dCQUNSLFlBQVksRUFBRTtvQkFDWixZQUFZO2lCQUViO2dCQUNELGVBQWUsRUFBRSxDQUFDLFlBQVksQ0FBQztnQkFDL0IsT0FBTyxFQUFFO29CQUNQLFlBQVk7b0JBQ1osdUJBQXVCO29CQUN2QixXQUFXO29CQUNYLG1CQUFtQjtvQkFDbkIsZ0JBQWdCO29CQUNoQixnQkFBZ0I7b0JBQ2hCLFlBQVksQ0FBQyxPQUFPLENBQUMsRUFBRSxjQUFjLEVBQUUsWUFBWSxFQUFFLENBQUM7b0JBQ3RELG9CQUFvQjtpQkFDckI7Z0JBQ0QsU0FBUyxFQUFFLENBQUMsZUFBZTtvQkFDekIsa0JBQWtCO29CQUNsQjt3QkFDRSxPQUFPLEVBQUUsaUJBQWlCO3dCQUMxQixRQUFRLEVBQUUsa0JBQWtCO3dCQUM1QixLQUFLLEVBQUUsSUFBSTtxQkFDWixDQUFDO2dCQUNKLE9BQU8sRUFBRSxDQUFDLGdCQUFnQixFQUFFLFlBQVksQ0FBQzthQUMxQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IE1lc3NhZ2VUb2FzdCB9IGZyb20gJy4vc2VydmljZXMvdG9hc3Rlci9tZXNzYWdlLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IE1lc3NhZ2VTZXJ2aWNlIH0gZnJvbSAnLi9zZXJ2aWNlcy90b2FzdGVyL21lc3NhZ2Uuc2VydmljZSc7XHJcbmltcG9ydCB7IE5nTW9kdWxlLCBNb2R1bGVXaXRoUHJvdmlkZXJzLCBJbnB1dCB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBCcm93c2VyQW5pbWF0aW9uc01vZHVsZSB9IGZyb20gJ0Bhbmd1bGFyL3BsYXRmb3JtLWJyb3dzZXIvYW5pbWF0aW9ucyc7XHJcbmltcG9ydCB7IENvbW1vbk1vZHVsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbic7XHJcbmltcG9ydCB7IEZvcm1zTW9kdWxlLCBSZWFjdGl2ZUZvcm1zTW9kdWxlIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBIdHRwY2FsbFNlcnZpY2UgfSBmcm9tICcuL3NlcnZpY2VzL2h0dHBjb25maWd1cmF0aW9uL2h0dHBjYWxsLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBIdHRwQ2xpZW50TW9kdWxlLCBIVFRQX0lOVEVSQ0VQVE9SUyB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbi9odHRwJztcclxuaW1wb3J0IHsgSW50ZXJjZXB0b3JTZXJ2aWNlIH0gZnJvbSAnLi9zZXJ2aWNlcy9odHRwY29uZmlndXJhdGlvbi9pbnRlcmNlcHRvci5zZXJ2aWNlJztcclxuaW1wb3J0IHsgTG9hZGVyU2VydmljZSB9IGZyb20gJy4vc2VydmljZXMvc3Bpbm5lci9sb2FkZXIuc2VydmljZSc7XHJcbmltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuL3NlcnZpY2VzL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBUb2FzdHJNb2R1bGUsIFRvYXN0Q29udGFpbmVyTW9kdWxlIH0gZnJvbSAnbmd4LXRvYXN0cic7XHJcbi8vIGltcG9ydCB7IE1hbmRhdG9yeURpcmVjdGl2ZSB9IGZyb20gJy4vZGlyZWN0aXZlcy9tYW5kYXRvcnkuZGlyZWN0aXZlJztcclxuaW1wb3J0IHsgTWRlUG9wb3Zlck1vZHVsZSB9IGZyb20gJ0BtYXRlcmlhbC1leHRlbmRlZC9tZGUnO1xyXG5cclxuQE5nTW9kdWxlKHtcclxuICBkZWNsYXJhdGlvbnM6IFtcclxuICAgIE1lc3NhZ2VUb2FzdCxcclxuICAgIC8vIE1hbmRhdG9yeURpcmVjdGl2ZVxyXG4gIF0sXHJcbiAgZW50cnlDb21wb25lbnRzOiBbTWVzc2FnZVRvYXN0XSxcclxuICBpbXBvcnRzOiBbXHJcbiAgICBDb21tb25Nb2R1bGUsXHJcbiAgICBCcm93c2VyQW5pbWF0aW9uc01vZHVsZSxcclxuICAgIEZvcm1zTW9kdWxlLFxyXG4gICAgUmVhY3RpdmVGb3Jtc01vZHVsZSxcclxuICAgIEh0dHBDbGllbnRNb2R1bGUsXHJcbiAgICBNZGVQb3BvdmVyTW9kdWxlLFxyXG4gICAgVG9hc3RyTW9kdWxlLmZvclJvb3QoeyB0b2FzdENvbXBvbmVudDogTWVzc2FnZVRvYXN0IH0pLFxyXG4gICAgVG9hc3RDb250YWluZXJNb2R1bGVcclxuICBdLFxyXG4gIHByb3ZpZGVyczogW0h0dHBjYWxsU2VydmljZSxcclxuICAgIEludGVyY2VwdG9yU2VydmljZSxcclxuICAgIHtcclxuICAgICAgcHJvdmlkZTogSFRUUF9JTlRFUkNFUFRPUlMsXHJcbiAgICAgIHVzZUNsYXNzOiBJbnRlcmNlcHRvclNlcnZpY2UsXHJcbiAgICAgIG11bHRpOiB0cnVlLFxyXG4gICAgfV0sXHJcbiAgZXhwb3J0czogW0h0dHBDbGllbnRNb2R1bGUsIE1lc3NhZ2VUb2FzdF1cclxufSlcclxuZXhwb3J0IGNsYXNzIEFzc3VyZWNsYWltc0NvbW1vbk1vZHVsZSB7XHJcbiAgc3RhdGljIGZvclJvb3QoKTogTW9kdWxlV2l0aFByb3ZpZGVycyB7XHJcbiAgICByZXR1cm4ge1xyXG4gICAgICBuZ01vZHVsZTogQXNzdXJlY2xhaW1zQ29tbW9uTW9kdWxlLFxyXG4gICAgICBwcm92aWRlcnM6IFtIdHRwY2FsbFNlcnZpY2UsIExvYWRlclNlcnZpY2UsIE1lc3NhZ2VTZXJ2aWNlLFxyXG4gICAgICAgIENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UsIEludGVyY2VwdG9yU2VydmljZV1cclxuICAgIH07XHJcbiAgfVxyXG59XHJcbiJdfQ==