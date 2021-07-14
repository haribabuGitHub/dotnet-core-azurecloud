import { NgModule } from "@angular/core";
import { MatExpansionModule } from "@angular/material/expansion";
import { DxcAccordionGroupComponent } from "./dxc-accordionGroup.component";
import { CommonModule } from "@angular/common";
import { MatIconModule } from "@angular/material/icon";
import { DxcAccordionModule } from '../dxc-accordion/dxc-accordion.module';
export class DxcAccordionGroupModule {
}
DxcAccordionGroupModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DxcAccordionGroupComponent],
                imports: [
                    CommonModule,
                    MatExpansionModule,
                    MatIconModule,
                    DxcAccordionModule
                ],
                exports: [DxcAccordionGroupComponent],
            },] }
];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWFjY29yZGlvbkdyb3VwLm1vZHVsZS5qcyIsInNvdXJjZVJvb3QiOiJDOi9Qcm9qZWN0L0Fzc3VyZUNsYWltc0Rldi9Bc3N1cmVDbGFpbXNEZXYvbmd4LWFzc3VyZWFwcC9oYWxzdGFjay1hbmd1bGFyLW1hc3Rlci9wcm9qZWN0cy9keGMtbmd4LWNkay9zcmMvIiwic291cmNlcyI6WyJsaWIvZHhjLWFjY29yZGlvbkdyb3VwL2R4Yy1hY2NvcmRpb25Hcm91cC5tb2R1bGUudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUN6QyxPQUFPLEVBQUUsa0JBQWtCLEVBQUUsTUFBTSw2QkFBNkIsQ0FBQztBQUNqRSxPQUFPLEVBQUUsMEJBQTBCLEVBQUUsTUFBTSxnQ0FBZ0MsQ0FBQztBQUM1RSxPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0saUJBQWlCLENBQUM7QUFDL0MsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLHdCQUF3QixDQUFDO0FBQ3ZELE9BQU8sRUFBRSxrQkFBa0IsRUFBRSxNQUFNLHVDQUF1QyxDQUFDO0FBWTNFLE1BQU0sT0FBTyx1QkFBdUI7OztZQVZuQyxRQUFRLFNBQUM7Z0JBQ1IsWUFBWSxFQUFFLENBQUMsMEJBQTBCLENBQUM7Z0JBQzFDLE9BQU8sRUFBRTtvQkFDUCxZQUFZO29CQUNaLGtCQUFrQjtvQkFDbEIsYUFBYTtvQkFDYixrQkFBa0I7aUJBQ25CO2dCQUNELE9BQU8sRUFBRSxDQUFDLDBCQUEwQixDQUFDO2FBQ3RDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgTmdNb2R1bGUgfSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBNYXRFeHBhbnNpb25Nb2R1bGUgfSBmcm9tIFwiQGFuZ3VsYXIvbWF0ZXJpYWwvZXhwYW5zaW9uXCI7XHJcbmltcG9ydCB7IER4Y0FjY29yZGlvbkdyb3VwQ29tcG9uZW50IH0gZnJvbSBcIi4vZHhjLWFjY29yZGlvbkdyb3VwLmNvbXBvbmVudFwiO1xyXG5pbXBvcnQgeyBDb21tb25Nb2R1bGUgfSBmcm9tIFwiQGFuZ3VsYXIvY29tbW9uXCI7XHJcbmltcG9ydCB7IE1hdEljb25Nb2R1bGUgfSBmcm9tIFwiQGFuZ3VsYXIvbWF0ZXJpYWwvaWNvblwiO1xyXG5pbXBvcnQgeyBEeGNBY2NvcmRpb25Nb2R1bGUgfSBmcm9tICcuLi9keGMtYWNjb3JkaW9uL2R4Yy1hY2NvcmRpb24ubW9kdWxlJztcclxuXHJcbkBOZ01vZHVsZSh7XHJcbiAgZGVjbGFyYXRpb25zOiBbRHhjQWNjb3JkaW9uR3JvdXBDb21wb25lbnRdLFxyXG4gIGltcG9ydHM6IFtcclxuICAgIENvbW1vbk1vZHVsZSxcclxuICAgIE1hdEV4cGFuc2lvbk1vZHVsZSxcclxuICAgIE1hdEljb25Nb2R1bGUsXHJcbiAgICBEeGNBY2NvcmRpb25Nb2R1bGVcclxuICBdLFxyXG4gIGV4cG9ydHM6IFtEeGNBY2NvcmRpb25Hcm91cENvbXBvbmVudF0sXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNBY2NvcmRpb25Hcm91cE1vZHVsZSB7fVxyXG4iXX0=