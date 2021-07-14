import { Component, ElementRef, EventEmitter, Input, Output, } from "@angular/core";
import { CssUtils } from "../../utils";
import { SidenavService } from '../services/sidenav.service';
export class DxcSidenavLinkComponent {
    constructor(element, service) {
        this.element = element;
        this.service = service;
        this.onClick = new EventEmitter();
        this.tabIndexValue = 0;
        this.service.tabIndexValue.subscribe((value) => {
            if (value) {
                this.tabIndexValue = value;
            }
        });
    }
    ngOnInit() {
    }
    onClickHandler($event) {
        this.onClick.emit($event);
    }
}
DxcSidenavLinkComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-sidenav-link",
                template: "<a [href]=\"href\" (click)=\"onClickHandler($event)\" [tabIndex]=\"tabIndexValue\">\r\n  <ng-content></ng-content>\r\n</a>\r\n",
                providers: [CssUtils]
            },] }
];
DxcSidenavLinkComponent.ctorParameters = () => [
    { type: ElementRef },
    { type: SidenavService }
];
DxcSidenavLinkComponent.propDecorators = {
    href: [{ type: Input }],
    onClick: [{ type: Output }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXNpZGVuYXYtbGluay5jb21wb25lbnQuanMiLCJzb3VyY2VSb290IjoiQzovUHJvamVjdC9Bc3N1cmVDbGFpbXNEZXYvQXNzdXJlQ2xhaW1zRGV2L25neC1hc3N1cmVhcHAvaGFsc3RhY2stYW5ndWxhci1tYXN0ZXIvcHJvamVjdHMvZHhjLW5neC1jZGsvc3JjLyIsInNvdXJjZXMiOlsibGliL2R4Yy1zaWRlbmF2L2R4Yy1zaWRlbmF2LWxpbmsvZHhjLXNpZGVuYXYtbGluay5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUNMLFNBQVMsRUFDVCxVQUFVLEVBQ1YsWUFBWSxFQUNaLEtBQUssRUFFTCxNQUFNLEdBQ1AsTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLGFBQWEsQ0FBQztBQUN2QyxPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0sNkJBQTZCLENBQUM7QUFNN0QsTUFBTSxPQUFPLHVCQUF1QjtJQU1sQyxZQUFtQixPQUFtQixFQUFVLE9BQXVCO1FBQXBELFlBQU8sR0FBUCxPQUFPLENBQVk7UUFBVSxZQUFPLEdBQVAsT0FBTyxDQUFnQjtRQUo3RCxZQUFPLEdBQUcsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUU1QyxrQkFBYSxHQUFXLENBQUMsQ0FBQztRQUd4QixJQUFJLENBQUMsT0FBTyxDQUFDLGFBQWEsQ0FBQyxTQUFTLENBQUMsQ0FBQyxLQUFLLEVBQUUsRUFBRTtZQUM3QyxJQUFJLEtBQUssRUFBRTtnQkFDVCxJQUFJLENBQUMsYUFBYSxHQUFHLEtBQUssQ0FBQTthQUMzQjtRQUNILENBQUMsQ0FBQyxDQUFDO0lBQ0wsQ0FBQztJQUVELFFBQVE7SUFDUixDQUFDO0lBRU0sY0FBYyxDQUFDLE1BQVc7UUFDL0IsSUFBSSxDQUFDLE9BQU8sQ0FBQyxJQUFJLENBQUMsTUFBTSxDQUFDLENBQUM7SUFDNUIsQ0FBQzs7O1lBeEJGLFNBQVMsU0FBQztnQkFDVCxRQUFRLEVBQUUsa0JBQWtCO2dCQUM1QiwwSUFBZ0Q7Z0JBQ2hELFNBQVMsRUFBRSxDQUFDLFFBQVEsQ0FBQzthQUN0Qjs7O1lBWkMsVUFBVTtZQU9ILGNBQWM7OzttQkFPcEIsS0FBSztzQkFDTCxNQUFNIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgRWxlbWVudFJlZixcclxuICBFdmVudEVtaXR0ZXIsXHJcbiAgSW5wdXQsXHJcbiAgT25Jbml0LFxyXG4gIE91dHB1dCxcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gXCIuLi8uLi91dGlsc1wiO1xyXG5pbXBvcnQgeyBTaWRlbmF2U2VydmljZSB9IGZyb20gJy4uL3NlcnZpY2VzL3NpZGVuYXYuc2VydmljZSc7XHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1zaWRlbmF2LWxpbmtcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy1zaWRlbmF2LWxpbmsuY29tcG9uZW50Lmh0bWxcIixcclxuICBwcm92aWRlcnM6IFtDc3NVdGlsc10sXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNTaWRlbmF2TGlua0NvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCB7XHJcbiAgQElucHV0KCkgaHJlZjogc3RyaW5nO1xyXG4gIEBPdXRwdXQoKSBvbkNsaWNrID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcblxyXG4gIHRhYkluZGV4VmFsdWU6IG51bWJlciA9IDA7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHB1YmxpYyBlbGVtZW50OiBFbGVtZW50UmVmLCBwcml2YXRlIHNlcnZpY2U6IFNpZGVuYXZTZXJ2aWNlKSB7XHJcbiAgICB0aGlzLnNlcnZpY2UudGFiSW5kZXhWYWx1ZS5zdWJzY3JpYmUoKHZhbHVlKSA9PiB7XHJcbiAgICAgIGlmICh2YWx1ZSkge1xyXG4gICAgICAgIHRoaXMudGFiSW5kZXhWYWx1ZSA9IHZhbHVlXHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25DbGlja0hhbmRsZXIoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25DbGljay5lbWl0KCRldmVudCk7XHJcbiAgfVxyXG5cclxufVxyXG4iXX0=