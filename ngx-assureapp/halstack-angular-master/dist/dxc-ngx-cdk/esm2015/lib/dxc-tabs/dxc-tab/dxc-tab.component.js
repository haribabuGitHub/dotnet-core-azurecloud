import { Component, Input, ViewChild, Output, EventEmitter, ChangeDetectorRef, ContentChildren, } from "@angular/core";
import { MatTab } from "@angular/material/tabs";
import { DxcTabIconComponent } from "./dxc-tab-icon/dxc-tab-icon.component";
import { QueryList } from "@angular/core";
import { TabService } from "../services/tab.service";
export class DxcTabComponent {
    constructor(cdRef, service) {
        this.cdRef = cdRef;
        this.service = service;
        this.disabled = false;
        this.onTabClick = new EventEmitter();
        this.onTabHover = new EventEmitter();
        this.showDotIndicator = false;
        this.tabIcon = false;
        this.service.iconPosition.subscribe((value) => {
            if (value) {
                this.iconPosition = value;
                this.getLabelClass();
            }
        });
    }
    ngOnChanges() {
        this.getLabelClass();
        if (this.matTab) {
            this.matTab.disabled = this.disabled;
            this.cdRef.detectChanges();
        }
    }
    ngAfterViewInit() {
        if (this.dxcTabIcon.length !== 0) {
            this.iconSrc = "";
            this.tabIcon = true;
        }
        this.getLabelClass();
        this.cdRef.detectChanges();
        this.matTab.disabled = this.disabled;
    }
    onClickHandler() {
        this.onTabClick.emit(this.id);
    }
    onHoverHandler() {
        this.onTabHover.emit();
    }
    getLabelClass() {
        if ((this.iconSrc || this.tabIcon) && this.label) {
            if (this.iconPosition === "top") {
                this.labelClass = "icon-top";
            }
            else {
                this.labelClass = "icon-left";
            }
        }
        else if (!this.iconSrc && !this.tabIcon) {
            this.labelClass = "only-text";
        }
        else {
            this.labelClass = "only-icon";
        }
    }
}
DxcTabComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-tab",
                template: "<mat-tab [disabled]=\"disabled\">\r\n  <ng-template mat-tab-label>\r\n    <div [ngClass]=\"labelClass\" >\r\n      <img *ngIf=\"iconSrc\" src=\"{{ iconSrc }}\" />\r\n      <ng-content select=\"dxc-tab-icon\"></ng-content>\r\n      <div class=\"dxc-tab-label\">\r\n        <span>{{ label }}</span>\r\n      </div>\r\n    </div>\r\n  </ng-template>\r\n  <ng-content></ng-content>\r\n</mat-tab>"
            },] }
];
DxcTabComponent.ctorParameters = () => [
    { type: ChangeDetectorRef },
    { type: TabService }
];
DxcTabComponent.propDecorators = {
    label: [{ type: Input }],
    iconSrc: [{ type: Input }],
    disabled: [{ type: Input }],
    id: [{ type: Input }],
    onTabClick: [{ type: Output }],
    onTabHover: [{ type: Output }],
    matTab: [{ type: ViewChild, args: [MatTab, { static: false },] }],
    dxcTabIcon: [{ type: ContentChildren, args: [DxcTabIconComponent,] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRhYi5jb21wb25lbnQuanMiLCJzb3VyY2VSb290IjoiQzovUHJvamVjdC9Bc3N1cmVDbGFpbXNEZXYvQXNzdXJlQ2xhaW1zRGV2L25neC1hc3N1cmVhcHAvaGFsc3RhY2stYW5ndWxhci1tYXN0ZXIvcHJvamVjdHMvZHhjLW5neC1jZGsvc3JjLyIsInNvdXJjZXMiOlsibGliL2R4Yy10YWJzL2R4Yy10YWIvZHhjLXRhYi5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUNMLFNBQVMsRUFDVCxLQUFLLEVBRUwsU0FBUyxFQUNULE1BQU0sRUFDTixZQUFZLEVBQ1osaUJBQWlCLEVBQ2pCLGVBQWUsR0FDaEIsTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLE1BQU0sRUFBRSxNQUFNLHdCQUF3QixDQUFDO0FBQ2hELE9BQU8sRUFBRSxtQkFBbUIsRUFBRSxNQUFNLHVDQUF1QyxDQUFDO0FBQzVFLE9BQU8sRUFBRSxTQUFTLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDMUMsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLHlCQUF5QixDQUFDO0FBS3JELE1BQU0sT0FBTyxlQUFlO0lBcUIxQixZQUFvQixLQUF3QixFQUFVLE9BQW1CO1FBQXJELFVBQUssR0FBTCxLQUFLLENBQW1CO1FBQVUsWUFBTyxHQUFQLE9BQU8sQ0FBWTtRQWpCaEUsYUFBUSxHQUFZLEtBQUssQ0FBQztRQUV6QixlQUFVLEdBQUcsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUNyQyxlQUFVLEdBQUcsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUUvQyxxQkFBZ0IsR0FBWSxLQUFLLENBQUM7UUFRbEMsWUFBTyxHQUFZLEtBQUssQ0FBQztRQUt2QixJQUFJLENBQUMsT0FBTyxDQUFDLFlBQVksQ0FBQyxTQUFTLENBQUMsQ0FBQyxLQUFLLEVBQUUsRUFBRTtZQUM1QyxJQUFJLEtBQUssRUFBRTtnQkFDVCxJQUFJLENBQUMsWUFBWSxHQUFHLEtBQUssQ0FBQztnQkFDMUIsSUFBSSxDQUFDLGFBQWEsRUFBRSxDQUFDO2FBQ3RCO1FBQ0gsQ0FBQyxDQUFDLENBQUM7SUFDTCxDQUFDO0lBRU0sV0FBVztRQUNoQixJQUFJLENBQUMsYUFBYSxFQUFFLENBQUM7UUFDckIsSUFBSSxJQUFJLENBQUMsTUFBTSxFQUFFO1lBQ2YsSUFBSSxDQUFDLE1BQU0sQ0FBQyxRQUFRLEdBQUcsSUFBSSxDQUFDLFFBQVEsQ0FBQztZQUNyQyxJQUFJLENBQUMsS0FBSyxDQUFDLGFBQWEsRUFBRSxDQUFDO1NBQzVCO0lBQ0gsQ0FBQztJQUVNLGVBQWU7UUFDcEIsSUFBSSxJQUFJLENBQUMsVUFBVSxDQUFDLE1BQU0sS0FBSyxDQUFDLEVBQUU7WUFDaEMsSUFBSSxDQUFDLE9BQU8sR0FBRyxFQUFFLENBQUM7WUFDbEIsSUFBSSxDQUFDLE9BQU8sR0FBRyxJQUFJLENBQUM7U0FDckI7UUFDRCxJQUFJLENBQUMsYUFBYSxFQUFFLENBQUM7UUFDckIsSUFBSSxDQUFDLEtBQUssQ0FBQyxhQUFhLEVBQUUsQ0FBQztRQUMzQixJQUFJLENBQUMsTUFBTSxDQUFDLFFBQVEsR0FBRyxJQUFJLENBQUMsUUFBUSxDQUFDO0lBQ3ZDLENBQUM7SUFFTSxjQUFjO1FBQ25CLElBQUksQ0FBQyxVQUFVLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBQyxFQUFFLENBQUMsQ0FBQztJQUNoQyxDQUFDO0lBRU0sY0FBYztRQUNuQixJQUFJLENBQUMsVUFBVSxDQUFDLElBQUksRUFBRSxDQUFDO0lBQ3pCLENBQUM7SUFFRCxhQUFhO1FBQ1gsSUFBSSxDQUFDLElBQUksQ0FBQyxPQUFPLElBQUksSUFBSSxDQUFDLE9BQU8sQ0FBQyxJQUFJLElBQUksQ0FBQyxLQUFLLEVBQUU7WUFDaEQsSUFBSSxJQUFJLENBQUMsWUFBWSxLQUFLLEtBQUssRUFBRTtnQkFDL0IsSUFBSSxDQUFDLFVBQVUsR0FBRyxVQUFVLENBQUM7YUFDOUI7aUJBQU07Z0JBQ0wsSUFBSSxDQUFDLFVBQVUsR0FBRyxXQUFXLENBQUM7YUFDL0I7U0FDRjthQUFNLElBQUksQ0FBQyxJQUFJLENBQUMsT0FBTyxJQUFJLENBQUMsSUFBSSxDQUFDLE9BQU8sRUFBRTtZQUN6QyxJQUFJLENBQUMsVUFBVSxHQUFHLFdBQVcsQ0FBQztTQUMvQjthQUFNO1lBQ0wsSUFBSSxDQUFDLFVBQVUsR0FBRyxXQUFXLENBQUM7U0FDL0I7SUFDSCxDQUFDOzs7WUF4RUYsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxTQUFTO2dCQUNuQixtWkFBdUM7YUFDeEM7OztZQVZDLGlCQUFpQjtZQU1WLFVBQVU7OztvQkFPaEIsS0FBSztzQkFDTCxLQUFLO3VCQUNMLEtBQUs7aUJBQ0wsS0FBSzt5QkFDTCxNQUFNO3lCQUNOLE1BQU07cUJBSU4sU0FBUyxTQUFDLE1BQU0sRUFBRSxFQUFFLE1BQU0sRUFBRSxLQUFLLEVBQUU7eUJBR25DLGVBQWUsU0FBQyxtQkFBbUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBJbnB1dCxcclxuICBPbkNoYW5nZXMsXHJcbiAgVmlld0NoaWxkLFxyXG4gIE91dHB1dCxcclxuICBFdmVudEVtaXR0ZXIsXHJcbiAgQ2hhbmdlRGV0ZWN0b3JSZWYsXHJcbiAgQ29udGVudENoaWxkcmVuLFxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IE1hdFRhYiB9IGZyb20gXCJAYW5ndWxhci9tYXRlcmlhbC90YWJzXCI7XHJcbmltcG9ydCB7IER4Y1RhYkljb25Db21wb25lbnQgfSBmcm9tIFwiLi9keGMtdGFiLWljb24vZHhjLXRhYi1pY29uLmNvbXBvbmVudFwiO1xyXG5pbXBvcnQgeyBRdWVyeUxpc3QgfSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBUYWJTZXJ2aWNlIH0gZnJvbSBcIi4uL3NlcnZpY2VzL3RhYi5zZXJ2aWNlXCI7XHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy10YWJcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy10YWIuY29tcG9uZW50Lmh0bWxcIixcclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y1RhYkNvbXBvbmVudCBpbXBsZW1lbnRzIE9uQ2hhbmdlcyB7XHJcbiAgLy9EZWZhdWx0IHZhbHVlc1xyXG4gIEBJbnB1dCgpIGxhYmVsOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgaWNvblNyYzogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVkOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQElucHV0KCkgaWQ6IG51bWJlcjtcclxuICBAT3V0cHV0KCkgb25UYWJDbGljayA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBvblRhYkhvdmVyID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcblxyXG4gIHNob3dEb3RJbmRpY2F0b3I6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBsYWJlbENsYXNzOiBzdHJpbmc7XHJcbiAgQFZpZXdDaGlsZChNYXRUYWIsIHsgc3RhdGljOiBmYWxzZSB9KVxyXG4gIHB1YmxpYyBtYXRUYWI6IE1hdFRhYjtcclxuXHJcbiAgQENvbnRlbnRDaGlsZHJlbihEeGNUYWJJY29uQ29tcG9uZW50KVxyXG4gIGR4Y1RhYkljb246IFF1ZXJ5TGlzdDxEeGNUYWJJY29uQ29tcG9uZW50PjtcclxuXHJcbiAgdGFiSWNvbjogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICBpY29uUG9zaXRpb246IHN0cmluZztcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBjZFJlZjogQ2hhbmdlRGV0ZWN0b3JSZWYsIHByaXZhdGUgc2VydmljZTogVGFiU2VydmljZSkge1xyXG4gICAgdGhpcy5zZXJ2aWNlLmljb25Qb3NpdGlvbi5zdWJzY3JpYmUoKHZhbHVlKSA9PiB7XHJcbiAgICAgIGlmICh2YWx1ZSkge1xyXG4gICAgICAgIHRoaXMuaWNvblBvc2l0aW9uID0gdmFsdWU7XHJcbiAgICAgICAgdGhpcy5nZXRMYWJlbENsYXNzKCk7XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKCk6IHZvaWQge1xyXG4gICAgdGhpcy5nZXRMYWJlbENsYXNzKCk7XHJcbiAgICBpZiAodGhpcy5tYXRUYWIpIHtcclxuICAgICAgdGhpcy5tYXRUYWIuZGlzYWJsZWQgPSB0aGlzLmRpc2FibGVkO1xyXG4gICAgICB0aGlzLmNkUmVmLmRldGVjdENoYW5nZXMoKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHB1YmxpYyBuZ0FmdGVyVmlld0luaXQoKSB7XHJcbiAgICBpZiAodGhpcy5keGNUYWJJY29uLmxlbmd0aCAhPT0gMCkge1xyXG4gICAgICB0aGlzLmljb25TcmMgPSBcIlwiO1xyXG4gICAgICB0aGlzLnRhYkljb24gPSB0cnVlO1xyXG4gICAgfVxyXG4gICAgdGhpcy5nZXRMYWJlbENsYXNzKCk7XHJcbiAgICB0aGlzLmNkUmVmLmRldGVjdENoYW5nZXMoKTtcclxuICAgIHRoaXMubWF0VGFiLmRpc2FibGVkID0gdGhpcy5kaXNhYmxlZDtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkNsaWNrSGFuZGxlcigpOiB2b2lkIHtcclxuICAgIHRoaXMub25UYWJDbGljay5lbWl0KHRoaXMuaWQpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uSG92ZXJIYW5kbGVyKCk6IHZvaWQge1xyXG4gICAgdGhpcy5vblRhYkhvdmVyLmVtaXQoKTtcclxuICB9XHJcblxyXG4gIGdldExhYmVsQ2xhc3MoKSB7XHJcbiAgICBpZiAoKHRoaXMuaWNvblNyYyB8fCB0aGlzLnRhYkljb24pICYmIHRoaXMubGFiZWwpIHtcclxuICAgICAgaWYgKHRoaXMuaWNvblBvc2l0aW9uID09PSBcInRvcFwiKSB7XHJcbiAgICAgICAgdGhpcy5sYWJlbENsYXNzID0gXCJpY29uLXRvcFwiO1xyXG4gICAgICB9IGVsc2Uge1xyXG4gICAgICAgIHRoaXMubGFiZWxDbGFzcyA9IFwiaWNvbi1sZWZ0XCI7XHJcbiAgICAgIH1cclxuICAgIH0gZWxzZSBpZiAoIXRoaXMuaWNvblNyYyAmJiAhdGhpcy50YWJJY29uKSB7XHJcbiAgICAgIHRoaXMubGFiZWxDbGFzcyA9IFwib25seS10ZXh0XCI7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmxhYmVsQ2xhc3MgPSBcIm9ubHktaWNvblwiO1xyXG4gICAgfVxyXG4gIH1cclxufVxyXG4iXX0=