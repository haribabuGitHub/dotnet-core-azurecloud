import { Component, ElementRef, HostListener } from '@angular/core';
import { DxcResizeService } from './../services/sizedetector/dxc-size-detector.service';
import { SCREEN_SIZE } from './../services/sizedetector/dxc-size-detector.enum';
export class DxcSizeDetectorComponent {
    constructor(elementRef, resizeSvc) {
        this.elementRef = elementRef;
        this.resizeSvc = resizeSvc;
        this.prefix = 'is-';
        this.sizes = [
            {
                id: SCREEN_SIZE.XS, name: 'xs',
                css: `d-block d-sm-none`
            },
            {
                id: SCREEN_SIZE.SM, name: 'sm',
                css: `d-none d-sm-block d-md-none`
            },
            {
                id: SCREEN_SIZE.MD, name: 'md',
                css: `d-none d-md-block d-lg-none`
            },
            {
                id: SCREEN_SIZE.LG, name: 'lg',
                css: `d-none d-lg-block d-xl-none`
            },
            {
                id: SCREEN_SIZE.XL, name: 'xl',
                css: `d-none d-xl-block`
            },
        ];
    }
    onResize() {
        this.detectScreenSize();
    }
    ngAfterViewInit() {
        this.detectScreenSize();
    }
    detectScreenSize() {
        const currentSize = this.sizes.find(x => {
            const el = this.elementRef.nativeElement.querySelector(`.${this.prefix}${x.id}`);
            const isVisible = window.getComputedStyle(el).display != 'none';
            return isVisible;
        });
        if (currentSize != null)
            this.resizeSvc.onResize(currentSize.id);
    }
}
DxcSizeDetectorComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-size-detector',
                template: "<div style=\"display: none;\" *ngFor=\"let s of sizes\" class=\"{{s.css + ' ' + (prefix + s.id) }}\">{{s.name}}</div>\r\n",
                styles: [""]
            },] }
];
DxcSizeDetectorComponent.ctorParameters = () => [
    { type: ElementRef },
    { type: DxcResizeService }
];
DxcSizeDetectorComponent.propDecorators = {
    onResize: [{ type: HostListener, args: ["window:resize", [],] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXNpemUtZGV0ZWN0b3IuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6IkM6L1Byb2plY3QvQXNzdXJlQ2xhaW1zRGV2L0Fzc3VyZUNsYWltc0Rldi9uZ3gtYXNzdXJlYXBwL2hhbHN0YWNrLWFuZ3VsYXItbWFzdGVyL3Byb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy8iLCJzb3VyY2VzIjpbImxpYi9keGMtc2l6ZS1kZXRlY3Rvci9keGMtc2l6ZS1kZXRlY3Rvci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUFFLFNBQVMsRUFBYSxVQUFVLEVBQWlCLFlBQVksRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUM5RixPQUFPLEVBQUUsZ0JBQWdCLEVBQUUsTUFBTSxzREFBc0QsQ0FBQztBQUN4RixPQUFPLEVBQUUsV0FBVyxFQUFFLE1BQU0sbURBQW1ELENBQUM7QUFPaEYsTUFBTSxPQUFPLHdCQUF3QjtJQXlCbkMsWUFBb0IsVUFBc0IsRUFDaEMsU0FBMkI7UUFEakIsZUFBVSxHQUFWLFVBQVUsQ0FBWTtRQUNoQyxjQUFTLEdBQVQsU0FBUyxDQUFrQjtRQXpCckMsV0FBTSxHQUFHLEtBQUssQ0FBQztRQUNmLFVBQUssR0FBRztZQUNOO2dCQUNFLEVBQUUsRUFBRSxXQUFXLENBQUMsRUFBRSxFQUFFLElBQUksRUFBRSxJQUFJO2dCQUM5QixHQUFHLEVBQUUsbUJBQW1CO2FBQ3pCO1lBQ0Q7Z0JBQ0UsRUFBRSxFQUFFLFdBQVcsQ0FBQyxFQUFFLEVBQUUsSUFBSSxFQUFFLElBQUk7Z0JBQzlCLEdBQUcsRUFBRSw2QkFBNkI7YUFDbkM7WUFDRDtnQkFDRSxFQUFFLEVBQUUsV0FBVyxDQUFDLEVBQUUsRUFBRSxJQUFJLEVBQUUsSUFBSTtnQkFDOUIsR0FBRyxFQUFFLDZCQUE2QjthQUNuQztZQUNEO2dCQUNFLEVBQUUsRUFBRSxXQUFXLENBQUMsRUFBRSxFQUFFLElBQUksRUFBRSxJQUFJO2dCQUM5QixHQUFHLEVBQUUsNkJBQTZCO2FBQ25DO1lBQ0Q7Z0JBQ0UsRUFBRSxFQUFFLFdBQVcsQ0FBQyxFQUFFLEVBQUUsSUFBSSxFQUFFLElBQUk7Z0JBQzlCLEdBQUcsRUFBRSxtQkFBbUI7YUFDekI7U0FDRixDQUFDO0lBR3VDLENBQUM7SUFHMUMsUUFBUTtRQUNOLElBQUksQ0FBQyxnQkFBZ0IsRUFBRSxDQUFDO0lBQzFCLENBQUM7SUFFRCxlQUFlO1FBQ2IsSUFBSSxDQUFDLGdCQUFnQixFQUFFLENBQUM7SUFDMUIsQ0FBQztJQUVPLGdCQUFnQjtRQUN0QixNQUFNLFdBQVcsR0FBRyxJQUFJLENBQUMsS0FBSyxDQUFDLElBQUksQ0FBQyxDQUFDLENBQUMsRUFBRTtZQUN0QyxNQUFNLEVBQUUsR0FBRyxJQUFJLENBQUMsVUFBVSxDQUFDLGFBQWEsQ0FBQyxhQUFhLENBQUMsSUFBSSxJQUFJLENBQUMsTUFBTSxHQUFHLENBQUMsQ0FBQyxFQUFFLEVBQUUsQ0FBQyxDQUFDO1lBQ2pGLE1BQU0sU0FBUyxHQUFHLE1BQU0sQ0FBQyxnQkFBZ0IsQ0FBQyxFQUFFLENBQUMsQ0FBQyxPQUFPLElBQUksTUFBTSxDQUFDO1lBRWhFLE9BQU8sU0FBUyxDQUFDO1FBQ25CLENBQUMsQ0FBQyxDQUFDO1FBQ0gsSUFBSSxXQUFXLElBQUksSUFBSTtZQUNyQixJQUFJLENBQUMsU0FBUyxDQUFDLFFBQVEsQ0FBQyxXQUFXLENBQUMsRUFBRSxDQUFDLENBQUM7SUFDNUMsQ0FBQzs7O1lBbkRGLFNBQVMsU0FBQztnQkFDVCxRQUFRLEVBQUUsbUJBQW1CO2dCQUM3QixxSUFBaUQ7O2FBRWxEOzs7WUFSOEIsVUFBVTtZQUNoQyxnQkFBZ0I7Ozt1QkFvQ3RCLFlBQVksU0FBQyxlQUFlLEVBQUUsRUFBRSIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbXBvbmVudCwgVmlld0NoaWxkLCBFbGVtZW50UmVmLCBBZnRlclZpZXdJbml0LCBIb3N0TGlzdGVuZXIgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgRHhjUmVzaXplU2VydmljZSB9IGZyb20gJy4vLi4vc2VydmljZXMvc2l6ZWRldGVjdG9yL2R4Yy1zaXplLWRldGVjdG9yLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBTQ1JFRU5fU0laRSB9IGZyb20gJy4vLi4vc2VydmljZXMvc2l6ZWRldGVjdG9yL2R4Yy1zaXplLWRldGVjdG9yLmVudW0nO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtc2l6ZS1kZXRlY3RvcicsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL2R4Yy1zaXplLWRldGVjdG9yLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9keGMtc2l6ZS1kZXRlY3Rvci5jb21wb25lbnQuc2NzcyddXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNTaXplRGV0ZWN0b3JDb21wb25lbnQgaW1wbGVtZW50cyBBZnRlclZpZXdJbml0IHtcclxuICBwcmVmaXggPSAnaXMtJztcclxuICBzaXplcyA9IFtcclxuICAgIHtcclxuICAgICAgaWQ6IFNDUkVFTl9TSVpFLlhTLCBuYW1lOiAneHMnLFxyXG4gICAgICBjc3M6IGBkLWJsb2NrIGQtc20tbm9uZWBcclxuICAgIH0sXHJcbiAgICB7XHJcbiAgICAgIGlkOiBTQ1JFRU5fU0laRS5TTSwgbmFtZTogJ3NtJyxcclxuICAgICAgY3NzOiBgZC1ub25lIGQtc20tYmxvY2sgZC1tZC1ub25lYFxyXG4gICAgfSxcclxuICAgIHtcclxuICAgICAgaWQ6IFNDUkVFTl9TSVpFLk1ELCBuYW1lOiAnbWQnLFxyXG4gICAgICBjc3M6IGBkLW5vbmUgZC1tZC1ibG9jayBkLWxnLW5vbmVgXHJcbiAgICB9LFxyXG4gICAge1xyXG4gICAgICBpZDogU0NSRUVOX1NJWkUuTEcsIG5hbWU6ICdsZycsXHJcbiAgICAgIGNzczogYGQtbm9uZSBkLWxnLWJsb2NrIGQteGwtbm9uZWBcclxuICAgIH0sXHJcbiAgICB7XHJcbiAgICAgIGlkOiBTQ1JFRU5fU0laRS5YTCwgbmFtZTogJ3hsJyxcclxuICAgICAgY3NzOiBgZC1ub25lIGQteGwtYmxvY2tgXHJcbiAgICB9LFxyXG4gIF07XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgZWxlbWVudFJlZjogRWxlbWVudFJlZixcclxuICAgIHByaXZhdGUgcmVzaXplU3ZjOiBEeGNSZXNpemVTZXJ2aWNlKSB7IH1cclxuXHJcbiAgQEhvc3RMaXN0ZW5lcihcIndpbmRvdzpyZXNpemVcIiwgW10pXHJcbiAgb25SZXNpemUoKSB7XHJcbiAgICB0aGlzLmRldGVjdFNjcmVlblNpemUoKTtcclxuICB9XHJcblxyXG4gIG5nQWZ0ZXJWaWV3SW5pdCgpIHtcclxuICAgIHRoaXMuZGV0ZWN0U2NyZWVuU2l6ZSgpO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBkZXRlY3RTY3JlZW5TaXplKCkge1xyXG4gICAgY29uc3QgY3VycmVudFNpemUgPSB0aGlzLnNpemVzLmZpbmQoeCA9PiB7XHJcbiAgICAgIGNvbnN0IGVsID0gdGhpcy5lbGVtZW50UmVmLm5hdGl2ZUVsZW1lbnQucXVlcnlTZWxlY3RvcihgLiR7dGhpcy5wcmVmaXh9JHt4LmlkfWApO1xyXG4gICAgICBjb25zdCBpc1Zpc2libGUgPSB3aW5kb3cuZ2V0Q29tcHV0ZWRTdHlsZShlbCkuZGlzcGxheSAhPSAnbm9uZSc7XHJcblxyXG4gICAgICByZXR1cm4gaXNWaXNpYmxlO1xyXG4gICAgfSk7XHJcbiAgICBpZiAoY3VycmVudFNpemUgIT0gbnVsbClcclxuICAgICAgdGhpcy5yZXNpemVTdmMub25SZXNpemUoY3VycmVudFNpemUuaWQpO1xyXG4gIH1cclxuXHJcbn1cclxuIl19