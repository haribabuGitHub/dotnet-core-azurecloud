import { NgModule } from "@angular/core";
import { MatMenuModule } from "@angular/material/menu";
import { MatButtonModule } from "@angular/material/button";
import { CommonModule } from "@angular/common";
import { DxcDropdownComponent } from "./dxc-dropdown.component";
import { DxcDropdownOptionComponent } from "./dxc-dropdown-option/dxc-dropdown-option.component";
import { DxcDropdownIconComponent } from "./dxc-dropdown-icon/dxc-dropdown-icon.component";
export class DxcDropdownModule {
}
DxcDropdownModule.decorators = [
    { type: NgModule, args: [{
                declarations: [
                    DxcDropdownComponent,
                    DxcDropdownOptionComponent,
                    DxcDropdownIconComponent,
                ],
                imports: [CommonModule, MatMenuModule, MatButtonModule],
                exports: [
                    DxcDropdownComponent,
                    DxcDropdownOptionComponent,
                    DxcDropdownIconComponent,
                ],
            },] }
];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWRyb3Bkb3duLm1vZHVsZS5qcyIsInNvdXJjZVJvb3QiOiJDOi9Qcm9qZWN0L0Fzc3VyZUNsYWltc0Rldi9Bc3N1cmVDbGFpbXNEZXYvbmd4LWFzc3VyZWFwcC9oYWxzdGFjay1hbmd1bGFyLW1hc3Rlci9wcm9qZWN0cy9keGMtbmd4LWNkay9zcmMvIiwic291cmNlcyI6WyJsaWIvZHhjLWRyb3Bkb3duL2R4Yy1kcm9wZG93bi5tb2R1bGUudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUN6QyxPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0sd0JBQXdCLENBQUM7QUFDdkQsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLDBCQUEwQixDQUFDO0FBQzNELE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSxpQkFBaUIsQ0FBQztBQUMvQyxPQUFPLEVBQUUsb0JBQW9CLEVBQUUsTUFBTSwwQkFBMEIsQ0FBQztBQUNoRSxPQUFPLEVBQUUsMEJBQTBCLEVBQUUsTUFBTSxxREFBcUQsQ0FBQztBQUNqRyxPQUFPLEVBQUUsd0JBQXdCLEVBQUUsTUFBTSxpREFBaUQsQ0FBQztBQWUzRixNQUFNLE9BQU8saUJBQWlCOzs7WUFiN0IsUUFBUSxTQUFDO2dCQUNSLFlBQVksRUFBRTtvQkFDWixvQkFBb0I7b0JBQ3BCLDBCQUEwQjtvQkFDMUIsd0JBQXdCO2lCQUN6QjtnQkFDRCxPQUFPLEVBQUUsQ0FBQyxZQUFZLEVBQUUsYUFBYSxFQUFFLGVBQWUsQ0FBQztnQkFDdkQsT0FBTyxFQUFFO29CQUNQLG9CQUFvQjtvQkFDcEIsMEJBQTBCO29CQUMxQix3QkFBd0I7aUJBQ3pCO2FBQ0YiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBOZ01vZHVsZSB9IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IE1hdE1lbnVNb2R1bGUgfSBmcm9tIFwiQGFuZ3VsYXIvbWF0ZXJpYWwvbWVudVwiO1xyXG5pbXBvcnQgeyBNYXRCdXR0b25Nb2R1bGUgfSBmcm9tIFwiQGFuZ3VsYXIvbWF0ZXJpYWwvYnV0dG9uXCI7XHJcbmltcG9ydCB7IENvbW1vbk1vZHVsZSB9IGZyb20gXCJAYW5ndWxhci9jb21tb25cIjtcclxuaW1wb3J0IHsgRHhjRHJvcGRvd25Db21wb25lbnQgfSBmcm9tIFwiLi9keGMtZHJvcGRvd24uY29tcG9uZW50XCI7XHJcbmltcG9ydCB7IER4Y0Ryb3Bkb3duT3B0aW9uQ29tcG9uZW50IH0gZnJvbSBcIi4vZHhjLWRyb3Bkb3duLW9wdGlvbi9keGMtZHJvcGRvd24tb3B0aW9uLmNvbXBvbmVudFwiO1xyXG5pbXBvcnQgeyBEeGNEcm9wZG93bkljb25Db21wb25lbnQgfSBmcm9tIFwiLi9keGMtZHJvcGRvd24taWNvbi9keGMtZHJvcGRvd24taWNvbi5jb21wb25lbnRcIjtcclxuXHJcbkBOZ01vZHVsZSh7XHJcbiAgZGVjbGFyYXRpb25zOiBbXHJcbiAgICBEeGNEcm9wZG93bkNvbXBvbmVudCxcclxuICAgIER4Y0Ryb3Bkb3duT3B0aW9uQ29tcG9uZW50LFxyXG4gICAgRHhjRHJvcGRvd25JY29uQ29tcG9uZW50LFxyXG4gIF0sXHJcbiAgaW1wb3J0czogW0NvbW1vbk1vZHVsZSwgTWF0TWVudU1vZHVsZSwgTWF0QnV0dG9uTW9kdWxlXSxcclxuICBleHBvcnRzOiBbXHJcbiAgICBEeGNEcm9wZG93bkNvbXBvbmVudCxcclxuICAgIER4Y0Ryb3Bkb3duT3B0aW9uQ29tcG9uZW50LFxyXG4gICAgRHhjRHJvcGRvd25JY29uQ29tcG9uZW50LFxyXG4gIF0sXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNEcm9wZG93bk1vZHVsZSB7fVxyXG4iXX0=