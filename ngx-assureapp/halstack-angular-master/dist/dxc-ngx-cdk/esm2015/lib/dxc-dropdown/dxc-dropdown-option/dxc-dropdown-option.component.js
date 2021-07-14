import { Component, Input } from "@angular/core";
import { DropdownService } from '../services/dropdown.service';
export class DxcDropdownOptionComponent {
    constructor(service) {
        this.service = service;
    }
    ngOnChanges() {
    }
    selectedOption() {
        this.service.setSelected(this.value);
    }
}
DxcDropdownOptionComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-dropdown-option",
                template: "<button mat-menu-item (click)=\"selectedOption()\" class=\"option\">\r\n  <div>\r\n    <ng-content select=\"dxc-dropdown-icon\"></ng-content>\r\n    {{label}}\r\n  </div>\r\n</button>\r\n"
            },] }
];
DxcDropdownOptionComponent.ctorParameters = () => [
    { type: DropdownService }
];
DxcDropdownOptionComponent.propDecorators = {
    value: [{ type: Input }],
    label: [{ type: Input }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWRyb3Bkb3duLW9wdGlvbi5jb21wb25lbnQuanMiLCJzb3VyY2VSb290IjoiQzovUHJvamVjdC9Bc3N1cmVDbGFpbXNEZXYvQXNzdXJlQ2xhaW1zRGV2L25neC1hc3N1cmVhcHAvaGFsc3RhY2stYW5ndWxhci1tYXN0ZXIvcHJvamVjdHMvZHhjLW5neC1jZGsvc3JjLyIsInNvdXJjZXMiOlsibGliL2R4Yy1kcm9wZG93bi9keGMtZHJvcGRvd24tb3B0aW9uL2R4Yy1kcm9wZG93bi1vcHRpb24uY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQWdCLEtBQUssRUFBcUIsTUFBTSxlQUFlLENBQUM7QUFDbEYsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLDhCQUE4QixDQUFDO0FBTS9ELE1BQU0sT0FBTywwQkFBMEI7SUFJckMsWUFBb0IsT0FBd0I7UUFBeEIsWUFBTyxHQUFQLE9BQU8sQ0FBaUI7SUFBRyxDQUFDO0lBRXpDLFdBQVc7SUFDbEIsQ0FBQztJQUVELGNBQWM7UUFDVixJQUFJLENBQUMsT0FBTyxDQUFDLFdBQVcsQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLENBQUM7SUFDekMsQ0FBQzs7O1lBZkYsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxxQkFBcUI7Z0JBQy9CLHVNQUFtRDthQUNwRDs7O1lBTFEsZUFBZTs7O29CQU9yQixLQUFLO29CQUNMLEtBQUsiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIEV2ZW50RW1pdHRlciwgSW5wdXQsIE9uQ2hhbmdlcywgT3V0cHV0IH0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgRHJvcGRvd25TZXJ2aWNlIH0gZnJvbSAnLi4vc2VydmljZXMvZHJvcGRvd24uc2VydmljZSc7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtZHJvcGRvd24tb3B0aW9uXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtZHJvcGRvd24tb3B0aW9uLmNvbXBvbmVudC5odG1sXCIsXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNEcm9wZG93bk9wdGlvbkNvbXBvbmVudCBpbXBsZW1lbnRzIE9uQ2hhbmdlcyB7XHJcbiAgQElucHV0KCkgcHVibGljIHZhbHVlO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBsYWJlbDogc3RyaW5nO1xyXG4gIFxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgc2VydmljZTogRHJvcGRvd25TZXJ2aWNlKSB7fVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoKTogdm9pZCB7XHJcbiAgfVxyXG5cclxuICBzZWxlY3RlZE9wdGlvbigpIHtcclxuICAgICAgdGhpcy5zZXJ2aWNlLnNldFNlbGVjdGVkKHRoaXMudmFsdWUpO1xyXG4gIH1cclxufVxyXG4iXX0=