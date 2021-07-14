import { Directive, HostListener, Optional, ElementRef, ViewContainerRef, } from "@angular/core";
import { DxcHeaderComponent } from "../dxc-header.component";
export class ClosableDirective {
    constructor(elementRef, viewContainerRef, parent) {
        this.elementRef = elementRef;
        this.viewContainerRef = viewContainerRef;
        if (parent) {
            this.parent = parent;
        }
    }
    click() {
        this.parent.showMenu();
    }
}
ClosableDirective.decorators = [
    { type: Directive, args: [{
                selector: "[isClosable]",
            },] }
];
ClosableDirective.ctorParameters = () => [
    { type: ElementRef },
    { type: ViewContainerRef },
    { type: DxcHeaderComponent, decorators: [{ type: Optional }] }
];
ClosableDirective.propDecorators = {
    click: [{ type: HostListener, args: ["click",] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY2xvc2FibGUuZGlyZWN0aXZlLmpzIiwic291cmNlUm9vdCI6IkM6L1Byb2plY3QvQXNzdXJlQ2xhaW1zRGV2L0Fzc3VyZUNsYWltc0Rldi9uZ3gtYXNzdXJlYXBwL2hhbHN0YWNrLWFuZ3VsYXItbWFzdGVyL3Byb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy8iLCJzb3VyY2VzIjpbImxpYi9keGMtaGVhZGVyL2RpcmVjdGl2ZXMvY2xvc2FibGUuZGlyZWN0aXZlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBLE9BQU8sRUFDTCxTQUFTLEVBQ1QsWUFBWSxFQUNaLFFBQVEsRUFDUixVQUFVLEVBQ1YsZ0JBQWdCLEdBQ2pCLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxrQkFBa0IsRUFBRSxNQUFNLHlCQUF5QixDQUFDO0FBSzdELE1BQU0sT0FBTyxpQkFBaUI7SUFPNUIsWUFDUyxVQUFzQixFQUN0QixnQkFBa0MsRUFDN0IsTUFBMEI7UUFGL0IsZUFBVSxHQUFWLFVBQVUsQ0FBWTtRQUN0QixxQkFBZ0IsR0FBaEIsZ0JBQWdCLENBQWtCO1FBR3pDLElBQUksTUFBTSxFQUFFO1lBQ1YsSUFBSSxDQUFDLE1BQU0sR0FBRyxNQUFNLENBQUM7U0FDdEI7SUFDSCxDQUFDO0lBWnNCLEtBQUs7UUFDMUIsSUFBSSxDQUFDLE1BQU0sQ0FBQyxRQUFRLEVBQUUsQ0FBQztJQUN6QixDQUFDOzs7WUFSRixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLGNBQWM7YUFDekI7OztZQVBDLFVBQVU7WUFDVixnQkFBZ0I7WUFFVCxrQkFBa0IsdUJBZXRCLFFBQVE7OztvQkFQVixZQUFZLFNBQUMsT0FBTyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgRGlyZWN0aXZlLFxyXG4gIEhvc3RMaXN0ZW5lcixcclxuICBPcHRpb25hbCxcclxuICBFbGVtZW50UmVmLFxyXG4gIFZpZXdDb250YWluZXJSZWYsXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgRHhjSGVhZGVyQ29tcG9uZW50IH0gZnJvbSBcIi4uL2R4Yy1oZWFkZXIuY29tcG9uZW50XCI7XHJcblxyXG5ARGlyZWN0aXZlKHtcclxuICBzZWxlY3RvcjogXCJbaXNDbG9zYWJsZV1cIixcclxufSlcclxuZXhwb3J0IGNsYXNzIENsb3NhYmxlRGlyZWN0aXZlIHtcclxuICBwYXJlbnQ6IER4Y0hlYWRlckNvbXBvbmVudDtcclxuXHJcbiAgQEhvc3RMaXN0ZW5lcihcImNsaWNrXCIpIGNsaWNrKCkge1xyXG4gICAgdGhpcy5wYXJlbnQuc2hvd01lbnUoKTtcclxuICB9XHJcblxyXG4gIGNvbnN0cnVjdG9yKFxyXG4gICAgcHVibGljIGVsZW1lbnRSZWY6IEVsZW1lbnRSZWYsXHJcbiAgICBwdWJsaWMgdmlld0NvbnRhaW5lclJlZjogVmlld0NvbnRhaW5lclJlZixcclxuICAgIEBPcHRpb25hbCgpIHBhcmVudDogRHhjSGVhZGVyQ29tcG9uZW50XHJcbiAgKSB7XHJcbiAgICBpZiAocGFyZW50KSB7XHJcbiAgICAgIHRoaXMucGFyZW50ID0gcGFyZW50O1xyXG4gICAgfVxyXG4gIH1cclxufVxyXG4iXX0=