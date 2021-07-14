import { NgModule } from "@angular/core";
import { DxcApplicationLayoutComponent } from "./dxc-application-layout.component";
import { CommonModule } from "@angular/common";
import { ObserversModule } from "@angular/cdk/observers";
import { DxcApplicationLayoutMainComponent } from "./dxc-application-layout-main/dxc-application-layout-main.component";
import { DxcApplicationLayoutSidenavComponent } from "./dxc-application-layout-sidenav/dxc-application-layout-sidenav.component";
import { DxcApplicationLayoutHeaderComponent } from "./dxc-application-layout-header/dxc-application-layout-header.component";
import { DxcApplicationLayoutFooterComponent } from './dxc-application-layout-footer/dxc-application-layout-footer.component';
import { DxcHeaderModule } from '../dxc-header/dxc-header.module';
import { DxcFooterModule } from '../dxc-footer/dxc-footer.module';
export class DxcApplicationLayoutModule {
}
DxcApplicationLayoutModule.decorators = [
    { type: NgModule, args: [{
                declarations: [
                    DxcApplicationLayoutComponent,
                    DxcApplicationLayoutMainComponent,
                    DxcApplicationLayoutSidenavComponent,
                    DxcApplicationLayoutHeaderComponent,
                    DxcApplicationLayoutFooterComponent
                ],
                imports: [CommonModule, ObserversModule, DxcHeaderModule, DxcFooterModule],
                exports: [
                    DxcApplicationLayoutComponent,
                    DxcApplicationLayoutMainComponent,
                    DxcApplicationLayoutSidenavComponent,
                    DxcApplicationLayoutHeaderComponent,
                    DxcApplicationLayoutFooterComponent
                ],
                providers: [],
            },] }
];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWFwcGxpY2F0aW9uLWxheW91dC5tb2R1bGUuanMiLCJzb3VyY2VSb290IjoiQzovUHJvamVjdC9Bc3N1cmVDbGFpbXNEZXYvQXNzdXJlQ2xhaW1zRGV2L25neC1hc3N1cmVhcHAvaGFsc3RhY2stYW5ndWxhci1tYXN0ZXIvcHJvamVjdHMvZHhjLW5neC1jZGsvc3JjLyIsInNvdXJjZXMiOlsibGliL2R4Yy1hcHBsaWNhdGlvbi1sYXlvdXQvZHhjLWFwcGxpY2F0aW9uLWxheW91dC5tb2R1bGUudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUN6QyxPQUFPLEVBQUUsNkJBQTZCLEVBQUUsTUFBTSxvQ0FBb0MsQ0FBQztBQUNuRixPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0saUJBQWlCLENBQUM7QUFDL0MsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLHdCQUF3QixDQUFDO0FBQ3pELE9BQU8sRUFBRSxpQ0FBaUMsRUFBRSxNQUFNLHFFQUFxRSxDQUFDO0FBQ3hILE9BQU8sRUFBRSxvQ0FBb0MsRUFBRSxNQUFNLDJFQUEyRSxDQUFDO0FBQ2pJLE9BQU8sRUFBRSxtQ0FBbUMsRUFBRSxNQUFNLHlFQUF5RSxDQUFDO0FBQzlILE9BQU8sRUFBRSxtQ0FBbUMsRUFBRSxNQUFNLHlFQUF5RSxDQUFDO0FBQzlILE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxpQ0FBaUMsQ0FBQztBQUNsRSxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0saUNBQWlDLENBQUM7QUFvQmxFLE1BQU0sT0FBTywwQkFBMEI7OztZQWxCdEMsUUFBUSxTQUFDO2dCQUNSLFlBQVksRUFBRTtvQkFDWiw2QkFBNkI7b0JBQzdCLGlDQUFpQztvQkFDakMsb0NBQW9DO29CQUNwQyxtQ0FBbUM7b0JBQ25DLG1DQUFtQztpQkFDcEM7Z0JBQ0QsT0FBTyxFQUFFLENBQUMsWUFBWSxFQUFFLGVBQWUsRUFBRSxlQUFlLEVBQUUsZUFBZSxDQUFDO2dCQUMxRSxPQUFPLEVBQUU7b0JBQ1AsNkJBQTZCO29CQUM3QixpQ0FBaUM7b0JBQ2pDLG9DQUFvQztvQkFDcEMsbUNBQW1DO29CQUNuQyxtQ0FBbUM7aUJBQ3BDO2dCQUNELFNBQVMsRUFBRSxFQUFFO2FBQ2QiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBOZ01vZHVsZSB9IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IER4Y0FwcGxpY2F0aW9uTGF5b3V0Q29tcG9uZW50IH0gZnJvbSBcIi4vZHhjLWFwcGxpY2F0aW9uLWxheW91dC5jb21wb25lbnRcIjtcclxuaW1wb3J0IHsgQ29tbW9uTW9kdWxlIH0gZnJvbSBcIkBhbmd1bGFyL2NvbW1vblwiO1xyXG5pbXBvcnQgeyBPYnNlcnZlcnNNb2R1bGUgfSBmcm9tIFwiQGFuZ3VsYXIvY2RrL29ic2VydmVyc1wiO1xyXG5pbXBvcnQgeyBEeGNBcHBsaWNhdGlvbkxheW91dE1haW5Db21wb25lbnQgfSBmcm9tIFwiLi9keGMtYXBwbGljYXRpb24tbGF5b3V0LW1haW4vZHhjLWFwcGxpY2F0aW9uLWxheW91dC1tYWluLmNvbXBvbmVudFwiO1xyXG5pbXBvcnQgeyBEeGNBcHBsaWNhdGlvbkxheW91dFNpZGVuYXZDb21wb25lbnQgfSBmcm9tIFwiLi9keGMtYXBwbGljYXRpb24tbGF5b3V0LXNpZGVuYXYvZHhjLWFwcGxpY2F0aW9uLWxheW91dC1zaWRlbmF2LmNvbXBvbmVudFwiO1xyXG5pbXBvcnQgeyBEeGNBcHBsaWNhdGlvbkxheW91dEhlYWRlckNvbXBvbmVudCB9IGZyb20gXCIuL2R4Yy1hcHBsaWNhdGlvbi1sYXlvdXQtaGVhZGVyL2R4Yy1hcHBsaWNhdGlvbi1sYXlvdXQtaGVhZGVyLmNvbXBvbmVudFwiO1xyXG5pbXBvcnQgeyBEeGNBcHBsaWNhdGlvbkxheW91dEZvb3RlckNvbXBvbmVudCB9IGZyb20gJy4vZHhjLWFwcGxpY2F0aW9uLWxheW91dC1mb290ZXIvZHhjLWFwcGxpY2F0aW9uLWxheW91dC1mb290ZXIuY29tcG9uZW50JztcclxuaW1wb3J0IHsgRHhjSGVhZGVyTW9kdWxlIH0gZnJvbSAnLi4vZHhjLWhlYWRlci9keGMtaGVhZGVyLm1vZHVsZSc7XHJcbmltcG9ydCB7IER4Y0Zvb3Rlck1vZHVsZSB9IGZyb20gJy4uL2R4Yy1mb290ZXIvZHhjLWZvb3Rlci5tb2R1bGUnO1xyXG5cclxuQE5nTW9kdWxlKHtcclxuICBkZWNsYXJhdGlvbnM6IFtcclxuICAgIER4Y0FwcGxpY2F0aW9uTGF5b3V0Q29tcG9uZW50LFxyXG4gICAgRHhjQXBwbGljYXRpb25MYXlvdXRNYWluQ29tcG9uZW50LFxyXG4gICAgRHhjQXBwbGljYXRpb25MYXlvdXRTaWRlbmF2Q29tcG9uZW50LFxyXG4gICAgRHhjQXBwbGljYXRpb25MYXlvdXRIZWFkZXJDb21wb25lbnQsXHJcbiAgICBEeGNBcHBsaWNhdGlvbkxheW91dEZvb3RlckNvbXBvbmVudFxyXG4gIF0sXHJcbiAgaW1wb3J0czogW0NvbW1vbk1vZHVsZSwgT2JzZXJ2ZXJzTW9kdWxlLCBEeGNIZWFkZXJNb2R1bGUsIER4Y0Zvb3Rlck1vZHVsZV0sXHJcbiAgZXhwb3J0czogW1xyXG4gICAgRHhjQXBwbGljYXRpb25MYXlvdXRDb21wb25lbnQsXHJcbiAgICBEeGNBcHBsaWNhdGlvbkxheW91dE1haW5Db21wb25lbnQsXHJcbiAgICBEeGNBcHBsaWNhdGlvbkxheW91dFNpZGVuYXZDb21wb25lbnQsXHJcbiAgICBEeGNBcHBsaWNhdGlvbkxheW91dEhlYWRlckNvbXBvbmVudCxcclxuICAgIER4Y0FwcGxpY2F0aW9uTGF5b3V0Rm9vdGVyQ29tcG9uZW50XHJcbiAgXSxcclxuICBwcm92aWRlcnM6IFtdLFxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjQXBwbGljYXRpb25MYXlvdXRNb2R1bGUge31cclxuIl19