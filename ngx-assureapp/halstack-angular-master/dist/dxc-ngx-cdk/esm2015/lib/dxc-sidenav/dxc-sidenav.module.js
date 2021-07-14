import { NgModule } from "@angular/core";
import { DxcSidenavComponent } from "./dxc-sidenav.component";
import { CommonModule } from "@angular/common";
import { DxcSidenavTitleComponent } from './dxc-sidenav-title/dxc-sidenav-title.component';
import { DxcSidenavSubtitleComponent } from './dxc-sidenav-subtitle/dxc-sidenav-subtitle.component';
import { DxcSidenavLinkComponent } from './dxc-sidenav-link/dxc-sidenav-link.component';
export class DxcSideNavModule {
}
DxcSideNavModule.decorators = [
    { type: NgModule, args: [{
                declarations: [
                    DxcSidenavComponent,
                    DxcSidenavTitleComponent,
                    DxcSidenavSubtitleComponent,
                    DxcSidenavLinkComponent
                ],
                imports: [CommonModule],
                exports: [
                    DxcSidenavComponent,
                    DxcSidenavTitleComponent,
                    DxcSidenavSubtitleComponent,
                    DxcSidenavLinkComponent
                ],
            },] }
];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXNpZGVuYXYubW9kdWxlLmpzIiwic291cmNlUm9vdCI6IkM6L1Byb2plY3QvQXNzdXJlQ2xhaW1zRGV2L0Fzc3VyZUNsYWltc0Rldi9uZ3gtYXNzdXJlYXBwL2hhbHN0YWNrLWFuZ3VsYXItbWFzdGVyL3Byb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy8iLCJzb3VyY2VzIjpbImxpYi9keGMtc2lkZW5hdi9keGMtc2lkZW5hdi5tb2R1bGUudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUN6QyxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSx5QkFBeUIsQ0FBQztBQUM5RCxPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0saUJBQWlCLENBQUM7QUFDL0MsT0FBTyxFQUFFLHdCQUF3QixFQUFFLE1BQU0saURBQWlELENBQUM7QUFDM0YsT0FBTyxFQUFFLDJCQUEyQixFQUFFLE1BQU0sdURBQXVELENBQUM7QUFDcEcsT0FBTyxFQUFFLHVCQUF1QixFQUFFLE1BQU0sK0NBQStDLENBQUM7QUFpQnhGLE1BQU0sT0FBTyxnQkFBZ0I7OztZQWY1QixRQUFRLFNBQUM7Z0JBQ1IsWUFBWSxFQUFFO29CQUNaLG1CQUFtQjtvQkFDbkIsd0JBQXdCO29CQUN4QiwyQkFBMkI7b0JBQzNCLHVCQUF1QjtpQkFDeEI7Z0JBQ0QsT0FBTyxFQUFFLENBQUMsWUFBWSxDQUFDO2dCQUN2QixPQUFPLEVBQUU7b0JBQ1AsbUJBQW1CO29CQUNuQix3QkFBd0I7b0JBQ3hCLDJCQUEyQjtvQkFDM0IsdUJBQXVCO2lCQUN4QjthQUNGIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgTmdNb2R1bGUgfSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBEeGNTaWRlbmF2Q29tcG9uZW50IH0gZnJvbSBcIi4vZHhjLXNpZGVuYXYuY29tcG9uZW50XCI7XHJcbmltcG9ydCB7IENvbW1vbk1vZHVsZSB9IGZyb20gXCJAYW5ndWxhci9jb21tb25cIjtcclxuaW1wb3J0IHsgRHhjU2lkZW5hdlRpdGxlQ29tcG9uZW50IH0gZnJvbSAnLi9keGMtc2lkZW5hdi10aXRsZS9keGMtc2lkZW5hdi10aXRsZS5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBEeGNTaWRlbmF2U3VidGl0bGVDb21wb25lbnQgfSBmcm9tICcuL2R4Yy1zaWRlbmF2LXN1YnRpdGxlL2R4Yy1zaWRlbmF2LXN1YnRpdGxlLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IER4Y1NpZGVuYXZMaW5rQ29tcG9uZW50IH0gZnJvbSAnLi9keGMtc2lkZW5hdi1saW5rL2R4Yy1zaWRlbmF2LWxpbmsuY29tcG9uZW50JztcclxuXHJcbkBOZ01vZHVsZSh7XHJcbiAgZGVjbGFyYXRpb25zOiBbXHJcbiAgICBEeGNTaWRlbmF2Q29tcG9uZW50LFxyXG4gICAgRHhjU2lkZW5hdlRpdGxlQ29tcG9uZW50LFxyXG4gICAgRHhjU2lkZW5hdlN1YnRpdGxlQ29tcG9uZW50LFxyXG4gICAgRHhjU2lkZW5hdkxpbmtDb21wb25lbnRcclxuICBdLFxyXG4gIGltcG9ydHM6IFtDb21tb25Nb2R1bGVdLFxyXG4gIGV4cG9ydHM6IFtcclxuICAgIER4Y1NpZGVuYXZDb21wb25lbnQsXHJcbiAgICBEeGNTaWRlbmF2VGl0bGVDb21wb25lbnQsXHJcbiAgICBEeGNTaWRlbmF2U3VidGl0bGVDb21wb25lbnQsXHJcbiAgICBEeGNTaWRlbmF2TGlua0NvbXBvbmVudFxyXG4gIF0sXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNTaWRlTmF2TW9kdWxlIHt9XHJcbiJdfQ==