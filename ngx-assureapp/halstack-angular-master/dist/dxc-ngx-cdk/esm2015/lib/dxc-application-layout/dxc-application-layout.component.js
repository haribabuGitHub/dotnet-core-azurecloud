import { Component, HostBinding, ContentChildren, ChangeDetectorRef, } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { css } from "emotion";
import { CssUtils } from "../utils";
import { HostListener, QueryList } from "@angular/core";
import { SidenavService } from "./dxc-application-layout-sidenav/services/sidenav.service";
import { DxcHeaderComponent } from "../dxc-header/dxc-header.component";
import { DxcApplicationLayoutHeaderComponent } from "./dxc-application-layout-header/dxc-application-layout-header.component";
import { DxcFooterComponent } from "../dxc-footer/dxc-footer.component";
import { DxcApplicationLayoutFooterComponent } from "./dxc-application-layout-footer/dxc-application-layout-footer.component";
export class DxcApplicationLayoutComponent {
    constructor(service, cdRef) {
        this.service = service;
        this.cdRef = cdRef;
        this.defaultHeader = false;
        this.defaultFooter = false;
        this.defaultInputs = new BehaviorSubject({
            innerWidth,
            isModePush: true,
        });
        this.service.isMenuShown.subscribe((value) => {
            this.isMenuShown = value;
            this.updateCss();
        });
        this.service.isPushMode.subscribe((value) => {
            this.isModePush = value;
            this.updateCss();
        });
    }
    onResize(event) {
        this.innerWidth = event.target.innerWidth;
        this.updateCss();
    }
    ngOnInit() {
        this.innerWidth = window.innerWidth;
        this.updateCss();
    }
    ngAfterContentInit() {
        if (this.dxcHeader.length === 0 && this.dxcCustomHeader.length !== 0) {
            this.customHeader = "customHeader";
        }
        else if (this.dxcHeader.length === 1) {
            this.customHeader = "customDxcHeader";
        }
        else if (this.dxcHeader.length === 0 &&
            this.dxcCustomHeader.length === 0) {
            this.defaultHeader = true;
        }
        if (this.dxcFooter.length === 0 && this.dxcCustomFooter.length !== 0) {
            this.customFooter = "customFooter";
        }
        else if (this.dxcFooter.length === 1) {
            this.customFooter = "customDxcFooter";
        }
        else if (this.dxcFooter.length === 0 &&
            this.dxcCustomFooter.length === 0) {
            this.defaultFooter = true;
        }
        this.cdRef.detectChanges();
    }
    updateCss() {
        this.layoutStyles = `${this.getDynamicStyle(Object.assign(Object.assign({}, this.defaultInputs.getValue()), { innerWidth: this.innerWidth, isModePush: this.isModePush }))}`;
    }
    getDynamicStyle(inputs) {
        return css `
      z-index: 400;
      position: absolute;
      top: 0;
      left: 0;
      right: 0;
      margin: 0;
      display: flex;
      flex-direction: column;
      height: 100vh;
      dxc-header {
        width: 100%;
        max-height: 64px;
        mat-toolbar {
          z-index: 500;
          mat-toolbar-row {
            height: 64px !important;
          }
        }
      }
      dxc-application-layout-header {
        width: 100%;
        z-index: 500;
        max-height: 64px;
        overflow: hidden;
      }
      dxc-application-layout-header, dxc-header {
        position: fixed;
        z-index: 500;
      }
      .application-content {
        display: flex;
        position: relative;
        height: 100%;
        margin-top: 64px;
        .sidenav {
          background-color: var(--sidenav-backgroundColor);
        }
      }
      div.main {
        width: 100%;
        display: flex;
        flex-direction: column;
        justify-content: space-between;
        dxc-application-layout-main {
          transition: width 0.4s ease-in-out;
          width: 100%;
          height: fit-content;
          display: flex;
          align-items: center;
          flex-direction: column;
        }
      }
      dxc-application-layout-sidenav {
        ${this.isModePush && this.isMenuShown ? "width: 300px; height: 100%; display: block;" : ""}
        .sidenavContainerClass {
          max-height: 100vh;
          position: fixed;
        }
      }
      dxc-footer {
        width: 100%;
        transition: width 0.4s ease-in-out;
      }
    `;
    }
}
DxcApplicationLayoutComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-application-layout",
                template: "<ng-content\r\n  *ngIf=\"customHeader === 'customDxcHeader'\"\r\n  select=\"dxc-header\"\r\n></ng-content>\r\n<ng-content\r\n  *ngIf=\"customHeader === 'customHeader'\"\r\n  select=\"dxc-application-layout-header\"\r\n></ng-content>\r\n<dxc-header *ngIf=\"defaultHeader\"></dxc-header>\r\n<div class=\"application-content\">\r\n  <div class=\"sidenav\">\r\n    <ng-content select=\"dxc-application-layout-sidenav\"></ng-content>\r\n  </div>\r\n  <div class=\"main\">\r\n    <ng-content select=\"dxc-application-layout-main\"></ng-content>\r\n    <ng-content\r\n      *ngIf=\"customFooter === 'customDxcFooter'\"\r\n      select=\"dxc-footer\"\r\n    ></ng-content>\r\n    <ng-content\r\n      *ngIf=\"customFooter === 'customFooter'\"\r\n      select=\"dxc-application-layout-footer\"\r\n    ></ng-content>\r\n    <dxc-footer class=\"footer\" *ngIf=\"defaultFooter\"></dxc-footer>\r\n  </div>\r\n</div>\r\n",
                providers: [CssUtils, SidenavService]
            },] }
];
DxcApplicationLayoutComponent.ctorParameters = () => [
    { type: SidenavService },
    { type: ChangeDetectorRef }
];
DxcApplicationLayoutComponent.propDecorators = {
    layoutStyles: [{ type: HostBinding, args: ["class",] }],
    dxcHeader: [{ type: ContentChildren, args: [DxcHeaderComponent,] }],
    dxcCustomHeader: [{ type: ContentChildren, args: [DxcApplicationLayoutHeaderComponent,] }],
    dxcFooter: [{ type: ContentChildren, args: [DxcFooterComponent,] }],
    dxcCustomFooter: [{ type: ContentChildren, args: [DxcApplicationLayoutFooterComponent,] }],
    onResize: [{ type: HostListener, args: ["window:resize", ["$event"],] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWFwcGxpY2F0aW9uLWxheW91dC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290IjoiQzovUHJvamVjdC9Bc3N1cmVDbGFpbXNEZXYvQXNzdXJlQ2xhaW1zRGV2L25neC1hc3N1cmVhcHAvaGFsc3RhY2stYW5ndWxhci1tYXN0ZXIvcHJvamVjdHMvZHhjLW5neC1jZGsvc3JjLyIsInNvdXJjZXMiOlsibGliL2R4Yy1hcHBsaWNhdGlvbi1sYXlvdXQvZHhjLWFwcGxpY2F0aW9uLWxheW91dC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUNMLFNBQVMsRUFFVCxXQUFXLEVBQ1gsZUFBZSxFQUNmLGlCQUFpQixHQUNsQixNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUNwQyxPQUFPLEVBQUUsWUFBWSxFQUFFLFNBQVMsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUN4RCxPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0sMkRBQTJELENBQUM7QUFDM0YsT0FBTyxFQUFFLGtCQUFrQixFQUFFLE1BQU0sb0NBQW9DLENBQUM7QUFDeEUsT0FBTyxFQUFFLG1DQUFtQyxFQUFFLE1BQU0seUVBQXlFLENBQUM7QUFDOUgsT0FBTyxFQUFFLGtCQUFrQixFQUFFLE1BQU0sb0NBQW9DLENBQUM7QUFDeEUsT0FBTyxFQUFFLG1DQUFtQyxFQUFFLE1BQU0seUVBQXlFLENBQUM7QUFPOUgsTUFBTSxPQUFPLDZCQUE2QjtJQThCeEMsWUFDVSxPQUF1QixFQUN2QixLQUF3QjtRQUR4QixZQUFPLEdBQVAsT0FBTyxDQUFnQjtRQUN2QixVQUFLLEdBQUwsS0FBSyxDQUFtQjtRQXhCbEMsa0JBQWEsR0FBRyxLQUFLLENBQUM7UUFHdEIsa0JBQWEsR0FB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QUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLHdCQUF3QjtnQkFDbEMsczVCQUFzRDtnQkFDdEQsU0FBUyxFQUFFLENBQUMsUUFBUSxFQUFFLGNBQWMsQ0FBQzthQUN0Qzs7O1lBVlEsY0FBYztZQU5yQixpQkFBaUI7OzsyQkFrQmhCLFdBQVcsU0FBQyxPQUFPO3dCQWlCbkIsZUFBZSxTQUFDLGtCQUFrQjs4QkFHbEMsZUFBZSxTQUFDLG1DQUFtQzt3QkFHbkQsZUFBZSxTQUFDLGtCQUFrQjs4QkFHbEMsZUFBZSxTQUFDLG1DQUFtQzt1QkFpQm5ELFlBQVksU0FBQyxlQUFlLEVBQUUsQ0FBQyxRQUFRLENBQUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBPbkluaXQsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgQ29udGVudENoaWxkcmVuLFxyXG4gIENoYW5nZURldGVjdG9yUmVmLFxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gXCJyeGpzXCI7XHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IENzc1V0aWxzIH0gZnJvbSBcIi4uL3V0aWxzXCI7XHJcbmltcG9ydCB7IEhvc3RMaXN0ZW5lciwgUXVlcnlMaXN0IH0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgU2lkZW5hdlNlcnZpY2UgfSBmcm9tIFwiLi9keGMtYXBwbGljYXRpb24tbGF5b3V0LXNpZGVuYXYvc2VydmljZXMvc2lkZW5hdi5zZXJ2aWNlXCI7XHJcbmltcG9ydCB7IER4Y0hlYWRlckNvbXBvbmVudCB9IGZyb20gXCIuLi9keGMtaGVhZGVyL2R4Yy1oZWFkZXIuY29tcG9uZW50XCI7XHJcbmltcG9ydCB7IER4Y0FwcGxpY2F0aW9uTGF5b3V0SGVhZGVyQ29tcG9uZW50IH0gZnJvbSBcIi4vZHhjLWFwcGxpY2F0aW9uLWxheW91dC1oZWFkZXIvZHhjLWFwcGxpY2F0aW9uLWxheW91dC1oZWFkZXIuY29tcG9uZW50XCI7XHJcbmltcG9ydCB7IER4Y0Zvb3RlckNvbXBvbmVudCB9IGZyb20gXCIuLi9keGMtZm9vdGVyL2R4Yy1mb290ZXIuY29tcG9uZW50XCI7XHJcbmltcG9ydCB7IER4Y0FwcGxpY2F0aW9uTGF5b3V0Rm9vdGVyQ29tcG9uZW50IH0gZnJvbSBcIi4vZHhjLWFwcGxpY2F0aW9uLWxheW91dC1mb290ZXIvZHhjLWFwcGxpY2F0aW9uLWxheW91dC1mb290ZXIuY29tcG9uZW50XCI7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtYXBwbGljYXRpb24tbGF5b3V0XCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtYXBwbGljYXRpb24tbGF5b3V0LmNvbXBvbmVudC5odG1sXCIsXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHMsIFNpZGVuYXZTZXJ2aWNlXSxcclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y0FwcGxpY2F0aW9uTGF5b3V0Q29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0IHtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzc1wiKSBsYXlvdXRTdHlsZXM7XHJcblxyXG4gIGlubmVyV2lkdGg7XHJcbiAgaXNNZW51U2hvd247XHJcbiAgaXNNb2RlUHVzaDtcclxuXHJcbiAgY3VzdG9tSGVhZGVyO1xyXG4gIGRlZmF1bHRIZWFkZXIgPSBmYWxzZTtcclxuXHJcbiAgY3VzdG9tRm9vdGVyO1xyXG4gIGRlZmF1bHRGb290ZXIgPSBmYWxzZTtcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICBpbm5lcldpZHRoLFxyXG4gICAgaXNNb2RlUHVzaDogdHJ1ZSxcclxuICB9KTtcclxuXHJcbiAgQENvbnRlbnRDaGlsZHJlbihEeGNIZWFkZXJDb21wb25lbnQpXHJcbiAgZHhjSGVhZGVyOiBRdWVyeUxpc3Q8RHhjSGVhZGVyQ29tcG9uZW50PjtcclxuXHJcbiAgQENvbnRlbnRDaGlsZHJlbihEeGNBcHBsaWNhdGlvbkxheW91dEhlYWRlckNvbXBvbmVudClcclxuICBkeGNDdXN0b21IZWFkZXI6IFF1ZXJ5TGlzdDxEeGNBcHBsaWNhdGlvbkxheW91dEhlYWRlckNvbXBvbmVudD47XHJcblxyXG4gIEBDb250ZW50Q2hpbGRyZW4oRHhjRm9vdGVyQ29tcG9uZW50KVxyXG4gIGR4Y0Zvb3RlcjogUXVlcnlMaXN0PER4Y0Zvb3RlckNvbXBvbmVudD47XHJcblxyXG4gIEBDb250ZW50Q2hpbGRyZW4oRHhjQXBwbGljYXRpb25MYXlvdXRGb290ZXJDb21wb25lbnQpXHJcbiAgZHhjQ3VzdG9tRm9vdGVyOiBRdWVyeUxpc3Q8RHhjQXBwbGljYXRpb25MYXlvdXRGb290ZXJDb21wb25lbnQ+O1xyXG5cclxuICBjb25zdHJ1Y3RvcihcclxuICAgIHByaXZhdGUgc2VydmljZTogU2lkZW5hdlNlcnZpY2UsXHJcbiAgICBwcml2YXRlIGNkUmVmOiBDaGFuZ2VEZXRlY3RvclJlZlxyXG4gICkge1xyXG4gICAgdGhpcy5zZXJ2aWNlLmlzTWVudVNob3duLnN1YnNjcmliZSgodmFsdWUpID0+IHtcclxuICAgICAgdGhpcy5pc01lbnVTaG93biA9IHZhbHVlO1xyXG4gICAgICB0aGlzLnVwZGF0ZUNzcygpO1xyXG4gICAgfSk7XHJcbiAgICB0aGlzLnNlcnZpY2UuaXNQdXNoTW9kZS5zdWJzY3JpYmUoKHZhbHVlKSA9PiB7XHJcbiAgICAgIHRoaXMuaXNNb2RlUHVzaCA9IHZhbHVlO1xyXG4gICAgICB0aGlzLnVwZGF0ZUNzcygpO1xyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBASG9zdExpc3RlbmVyKFwid2luZG93OnJlc2l6ZVwiLCBbXCIkZXZlbnRcIl0pXHJcbiAgb25SZXNpemUoZXZlbnQpIHtcclxuICAgIHRoaXMuaW5uZXJXaWR0aCA9IGV2ZW50LnRhcmdldC5pbm5lcldpZHRoO1xyXG4gICAgdGhpcy51cGRhdGVDc3MoKTtcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5pbm5lcldpZHRoID0gd2luZG93LmlubmVyV2lkdGg7XHJcbiAgICB0aGlzLnVwZGF0ZUNzcygpO1xyXG4gIH1cclxuXHJcbiAgbmdBZnRlckNvbnRlbnRJbml0KCkge1xyXG4gICAgaWYgKHRoaXMuZHhjSGVhZGVyLmxlbmd0aCA9PT0gMCAmJiB0aGlzLmR4Y0N1c3RvbUhlYWRlci5sZW5ndGggIT09IDApIHtcclxuICAgICAgdGhpcy5jdXN0b21IZWFkZXIgPSBcImN1c3RvbUhlYWRlclwiO1xyXG4gICAgfSBlbHNlIGlmICh0aGlzLmR4Y0hlYWRlci5sZW5ndGggPT09IDEpIHtcclxuICAgICAgdGhpcy5jdXN0b21IZWFkZXIgPSBcImN1c3RvbUR4Y0hlYWRlclwiO1xyXG4gICAgfSBlbHNlIGlmIChcclxuICAgICAgdGhpcy5keGNIZWFkZXIubGVuZ3RoID09PSAwICYmXHJcbiAgICAgIHRoaXMuZHhjQ3VzdG9tSGVhZGVyLmxlbmd0aCA9PT0gMFxyXG4gICAgKSB7XHJcbiAgICAgIHRoaXMuZGVmYXVsdEhlYWRlciA9IHRydWU7XHJcbiAgICB9XHJcblxyXG4gICAgaWYgKHRoaXMuZHhjRm9vdGVyLmxlbmd0aCA9PT0gMCAmJiB0aGlzLmR4Y0N1c3RvbUZvb3Rlci5sZW5ndGggIT09IDApIHtcclxuICAgICAgdGhpcy5jdXN0b21Gb290ZXIgPSBcImN1c3RvbUZvb3RlclwiO1xyXG4gICAgfSBlbHNlIGlmICh0aGlzLmR4Y0Zvb3Rlci5sZW5ndGggPT09IDEpIHtcclxuICAgICAgdGhpcy5jdXN0b21Gb290ZXIgPSBcImN1c3RvbUR4Y0Zvb3RlclwiO1xyXG4gICAgfSBlbHNlIGlmIChcclxuICAgICAgdGhpcy5keGNGb290ZXIubGVuZ3RoID09PSAwICYmXHJcbiAgICAgIHRoaXMuZHhjQ3VzdG9tRm9vdGVyLmxlbmd0aCA9PT0gMFxyXG4gICAgKSB7XHJcbiAgICAgIHRoaXMuZGVmYXVsdEZvb3RlciA9IHRydWU7XHJcbiAgICB9XHJcblxyXG4gICAgdGhpcy5jZFJlZi5kZXRlY3RDaGFuZ2VzKCk7XHJcbiAgfVxyXG5cclxuICB1cGRhdGVDc3MoKSB7XHJcbiAgICB0aGlzLmxheW91dFN0eWxlcyA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHtcclxuICAgICAgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksXHJcbiAgICAgIGlubmVyV2lkdGg6IHRoaXMuaW5uZXJXaWR0aCxcclxuICAgICAgaXNNb2RlUHVzaDogdGhpcy5pc01vZGVQdXNoLFxyXG4gICAgfSl9YDtcclxuICB9XHJcblxyXG4gIGdldER5bmFtaWNTdHlsZShpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIHotaW5kZXg6IDQwMDtcclxuICAgICAgcG9zaXRpb246IGFic29sdXRlO1xyXG4gICAgICB0b3A6IDA7XHJcbiAgICAgIGxlZnQ6IDA7XHJcbiAgICAgIHJpZ2h0OiAwO1xyXG4gICAgICBtYXJnaW46IDA7XHJcbiAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgIGZsZXgtZGlyZWN0aW9uOiBjb2x1bW47XHJcbiAgICAgIGhlaWdodDogMTAwdmg7XHJcbiAgICAgIGR4Yy1oZWFkZXIge1xyXG4gICAgICAgIHdpZHRoOiAxMDAlO1xyXG4gICAgICAgIG1heC1oZWlnaHQ6IDY0cHg7XHJcbiAgICAgICAgbWF0LXRvb2xiYXIge1xyXG4gICAgICAgICAgei1pbmRleDogNTAwO1xyXG4gICAgICAgICAgbWF0LXRvb2xiYXItcm93IHtcclxuICAgICAgICAgICAgaGVpZ2h0OiA2NHB4ICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIGR4Yy1hcHBsaWNhdGlvbi1sYXlvdXQtaGVhZGVyIHtcclxuICAgICAgICB3aWR0aDogMTAwJTtcclxuICAgICAgICB6LWluZGV4OiA1MDA7XHJcbiAgICAgICAgbWF4LWhlaWdodDogNjRweDtcclxuICAgICAgICBvdmVyZmxvdzogaGlkZGVuO1xyXG4gICAgICB9XHJcbiAgICAgIGR4Yy1hcHBsaWNhdGlvbi1sYXlvdXQtaGVhZGVyLCBkeGMtaGVhZGVyIHtcclxuICAgICAgICBwb3NpdGlvbjogZml4ZWQ7XHJcbiAgICAgICAgei1pbmRleDogNTAwO1xyXG4gICAgICB9XHJcbiAgICAgIC5hcHBsaWNhdGlvbi1jb250ZW50IHtcclxuICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgIHBvc2l0aW9uOiByZWxhdGl2ZTtcclxuICAgICAgICBoZWlnaHQ6IDEwMCU7XHJcbiAgICAgICAgbWFyZ2luLXRvcDogNjRweDtcclxuICAgICAgICAuc2lkZW5hdiB7XHJcbiAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1zaWRlbmF2LWJhY2tncm91bmRDb2xvcik7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIGRpdi5tYWluIHtcclxuICAgICAgICB3aWR0aDogMTAwJTtcclxuICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgIGZsZXgtZGlyZWN0aW9uOiBjb2x1bW47XHJcbiAgICAgICAganVzdGlmeS1jb250ZW50OiBzcGFjZS1iZXR3ZWVuO1xyXG4gICAgICAgIGR4Yy1hcHBsaWNhdGlvbi1sYXlvdXQtbWFpbiB7XHJcbiAgICAgICAgICB0cmFuc2l0aW9uOiB3aWR0aCAwLjRzIGVhc2UtaW4tb3V0O1xyXG4gICAgICAgICAgd2lkdGg6IDEwMCU7XHJcbiAgICAgICAgICBoZWlnaHQ6IGZpdC1jb250ZW50O1xyXG4gICAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgICAgICBmbGV4LWRpcmVjdGlvbjogY29sdW1uO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICBkeGMtYXBwbGljYXRpb24tbGF5b3V0LXNpZGVuYXYge1xyXG4gICAgICAgICR7dGhpcy5pc01vZGVQdXNoICYmIHRoaXMuaXNNZW51U2hvd24gPyBcIndpZHRoOiAzMDBweDsgaGVpZ2h0OiAxMDAlOyBkaXNwbGF5OiBibG9jaztcIiA6IFwiXCJ9XHJcbiAgICAgICAgLnNpZGVuYXZDb250YWluZXJDbGFzcyB7XHJcbiAgICAgICAgICBtYXgtaGVpZ2h0OiAxMDB2aDtcclxuICAgICAgICAgIHBvc2l0aW9uOiBmaXhlZDtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgZHhjLWZvb3RlciB7XHJcbiAgICAgICAgd2lkdGg6IDEwMCU7XHJcbiAgICAgICAgdHJhbnNpdGlvbjogd2lkdGggMC40cyBlYXNlLWluLW91dDtcclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcbn1cclxuIl19