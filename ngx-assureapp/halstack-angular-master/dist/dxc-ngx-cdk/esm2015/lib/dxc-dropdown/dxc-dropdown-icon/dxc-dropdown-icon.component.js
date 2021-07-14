import { Component, HostBinding } from "@angular/core";
import { css } from "emotion";
export class DxcDropdownIconComponent {
    constructor() { }
    ngOnInit() {
        this.iconClass = `${this.getDynamicStyle()}`;
    }
    getDynamicStyle() {
        return css `
      display: flex;
    `;
    }
}
DxcDropdownIconComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-dropdown-icon",
                template: "<ng-content></ng-content>"
            },] }
];
DxcDropdownIconComponent.ctorParameters = () => [];
DxcDropdownIconComponent.propDecorators = {
    iconClass: [{ type: HostBinding, args: ["class",] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWRyb3Bkb3duLWljb24uY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6IkM6L1Byb2plY3QvQXNzdXJlQ2xhaW1zRGV2L0Fzc3VyZUNsYWltc0Rldi9uZ3gtYXNzdXJlYXBwL2hhbHN0YWNrLWFuZ3VsYXItbWFzdGVyL3Byb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy8iLCJzb3VyY2VzIjpbImxpYi9keGMtZHJvcGRvd24vZHhjLWRyb3Bkb3duLWljb24vZHhjLWRyb3Bkb3duLWljb24uY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQWdCLFdBQVcsRUFBYSxNQUFNLGVBQWUsQ0FBQztBQUNoRixPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBTTlCLE1BQU0sT0FBTyx3QkFBd0I7SUFHbkMsZ0JBQWUsQ0FBQztJQUVoQixRQUFRO1FBQ04sSUFBSSxDQUFDLFNBQVMsR0FBRyxHQUFHLElBQUksQ0FBQyxlQUFlLEVBQUUsRUFBRSxDQUFDO0lBQy9DLENBQUM7SUFFRCxlQUFlO1FBQ2IsT0FBTyxHQUFHLENBQUE7O0tBRVQsQ0FBQztJQUNKLENBQUM7OztZQWpCRixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLG1CQUFtQjtnQkFDN0IscUNBQWlEO2FBQ2xEOzs7O3dCQUVFLFdBQVcsU0FBQyxPQUFPIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29tcG9uZW50LCBFdmVudEVtaXR0ZXIsIEhvc3RCaW5kaW5nLCBPbkNoYW5nZXMgfSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLWRyb3Bkb3duLWljb25cIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy1kcm9wZG93bi1pY29uLmNvbXBvbmVudC5odG1sXCIsXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNEcm9wZG93bkljb25Db21wb25lbnQge1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGljb25DbGFzcztcclxuXHJcbiAgY29uc3RydWN0b3IoKSB7fVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuaWNvbkNsYXNzID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUoKX1gO1xyXG4gIH1cclxuXHJcbiAgZ2V0RHluYW1pY1N0eWxlKCkge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgZGlzcGxheTogZmxleDtcclxuICAgIGA7XHJcbiAgfVxyXG59XHJcbiJdfQ==