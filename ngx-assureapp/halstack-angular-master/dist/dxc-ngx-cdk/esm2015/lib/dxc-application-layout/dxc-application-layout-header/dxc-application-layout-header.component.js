import { Component, ElementRef, } from "@angular/core";
import { CssUtils } from "../../utils";
export class DxcApplicationLayoutHeaderComponent {
    constructor(element) {
        this.element = element;
    }
    ngOnInit() {
    }
}
DxcApplicationLayoutHeaderComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-application-layout-header",
                template: "<ng-content></ng-content>",
                providers: [CssUtils]
            },] }
];
DxcApplicationLayoutHeaderComponent.ctorParameters = () => [
    { type: ElementRef }
];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWFwcGxpY2F0aW9uLWxheW91dC1oZWFkZXIuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6IkM6L1Byb2plY3QvQXNzdXJlQ2xhaW1zRGV2L0Fzc3VyZUNsYWltc0Rldi9uZ3gtYXNzdXJlYXBwL2hhbHN0YWNrLWFuZ3VsYXItbWFzdGVyL3Byb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy8iLCJzb3VyY2VzIjpbImxpYi9keGMtYXBwbGljYXRpb24tbGF5b3V0L2R4Yy1hcHBsaWNhdGlvbi1sYXlvdXQtaGVhZGVyL2R4Yy1hcHBsaWNhdGlvbi1sYXlvdXQtaGVhZGVyLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiQUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUNULFVBQVUsR0FFWCxNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sYUFBYSxDQUFDO0FBTXZDLE1BQU0sT0FBTyxtQ0FBbUM7SUFFOUMsWUFBbUIsT0FBbUI7UUFBbkIsWUFBTyxHQUFQLE9BQU8sQ0FBWTtJQUFHLENBQUM7SUFFMUMsUUFBUTtJQUNSLENBQUM7OztZQVZGLFNBQVMsU0FBQztnQkFDVCxRQUFRLEVBQUUsK0JBQStCO2dCQUN6QyxxQ0FBNkQ7Z0JBQzdELFNBQVMsRUFBRSxDQUFDLFFBQVEsQ0FBQzthQUN0Qjs7O1lBUkMsVUFBVSIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIEVsZW1lbnRSZWYsXHJcbiAgT25Jbml0LFxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IENzc1V0aWxzIH0gZnJvbSBcIi4uLy4uL3V0aWxzXCI7XHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1hcHBsaWNhdGlvbi1sYXlvdXQtaGVhZGVyXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtYXBwbGljYXRpb24tbGF5b3V0LWhlYWRlci5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHByb3ZpZGVyczogW0Nzc1V0aWxzXSxcclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y0FwcGxpY2F0aW9uTGF5b3V0SGVhZGVyQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0IHtcclxuXHJcbiAgY29uc3RydWN0b3IocHVibGljIGVsZW1lbnQ6IEVsZW1lbnRSZWYpIHt9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gIH1cclxuXHJcbn1cclxuIl19