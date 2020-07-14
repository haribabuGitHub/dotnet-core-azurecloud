/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-tabbed-section/dxc-tabbed-section.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { NgModule } from "@angular/core";
import { MatTabsModule, MatIconModule } from '@angular/material';
import { ReactiveFormsModule, FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { DxcTabbedSectionComponent } from './dxc-tabbed-section.component';
import { ScrollSpyModule } from '../scroll-spy/scroll-spy.module';
import { DxcTabsModule } from '../dxc-tabs/dxc-tabs.module';
var DxcTabbedSectionModule = /** @class */ (function () {
    function DxcTabbedSectionModule() {
    }
    DxcTabbedSectionModule.decorators = [
        { type: NgModule, args: [{
                    declarations: [
                        DxcTabbedSectionComponent
                    ],
                    imports: [
                        ReactiveFormsModule,
                        FormsModule,
                        CommonModule,
                        MatTabsModule,
                        MatIconModule,
                        ScrollSpyModule,
                        DxcTabsModule
                    ],
                    exports: [
                        DxcTabbedSectionComponent
                    ]
                },] }
    ];
    return DxcTabbedSectionModule;
}());
export { DxcTabbedSectionModule };
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRhYmJlZC1zZWN0aW9uLm1vZHVsZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL0BkaWFhcy9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtdGFiYmVkLXNlY3Rpb24vZHhjLXRhYmJlZC1zZWN0aW9uLm1vZHVsZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDekMsT0FBTyxFQUFFLGFBQWEsRUFBRSxhQUFhLEVBQUUsTUFBTSxtQkFBbUIsQ0FBQztBQUNqRSxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsV0FBVyxFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDbEUsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLGlCQUFpQixDQUFDO0FBRS9DLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLGdDQUFnQyxDQUFDO0FBQzNFLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxpQ0FBaUMsQ0FBQztBQUNsRSxPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0sNkJBQTZCLENBQUM7QUFFNUQ7SUFBQTtJQWlCcUMsQ0FBQzs7Z0JBakJyQyxRQUFRLFNBQUM7b0JBQ1IsWUFBWSxFQUFFO3dCQUNaLHlCQUF5QjtxQkFDeEI7b0JBQ0gsT0FBTyxFQUFFO3dCQUNQLG1CQUFtQjt3QkFDbkIsV0FBVzt3QkFDWCxZQUFZO3dCQUNaLGFBQWE7d0JBQ2IsYUFBYTt3QkFDYixlQUFlO3dCQUNmLGFBQWE7cUJBQ2Q7b0JBQ0QsT0FBTyxFQUFFO3dCQUNQLHlCQUF5QjtxQkFDMUI7aUJBQ0Y7O0lBQ29DLDZCQUFDO0NBQUEsQUFqQnRDLElBaUJzQztTQUF6QixzQkFBc0IiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBOZ01vZHVsZSB9IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IE1hdFRhYnNNb2R1bGUsIE1hdEljb25Nb2R1bGUgfSBmcm9tICdAYW5ndWxhci9tYXRlcmlhbCc7XHJcbmltcG9ydCB7IFJlYWN0aXZlRm9ybXNNb2R1bGUsIEZvcm1zTW9kdWxlIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBDb21tb25Nb2R1bGUgfSBmcm9tICdAYW5ndWxhci9jb21tb24nO1xyXG5cclxuaW1wb3J0IHsgRHhjVGFiYmVkU2VjdGlvbkNvbXBvbmVudCB9IGZyb20gJy4vZHhjLXRhYmJlZC1zZWN0aW9uLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IFNjcm9sbFNweU1vZHVsZSB9IGZyb20gJy4uL3Njcm9sbC1zcHkvc2Nyb2xsLXNweS5tb2R1bGUnO1xyXG5pbXBvcnQgeyBEeGNUYWJzTW9kdWxlIH0gZnJvbSAnLi4vZHhjLXRhYnMvZHhjLXRhYnMubW9kdWxlJztcclxuXHJcbkBOZ01vZHVsZSh7XHJcbiAgZGVjbGFyYXRpb25zOiBbICAgIFxyXG4gICAgRHhjVGFiYmVkU2VjdGlvbkNvbXBvbmVudFxyXG4gICAgXSxcclxuICBpbXBvcnRzOiBbXHJcbiAgICBSZWFjdGl2ZUZvcm1zTW9kdWxlLFxyXG4gICAgRm9ybXNNb2R1bGUsXHJcbiAgICBDb21tb25Nb2R1bGUsXHJcbiAgICBNYXRUYWJzTW9kdWxlLFxyXG4gICAgTWF0SWNvbk1vZHVsZSxcclxuICAgIFNjcm9sbFNweU1vZHVsZSxcclxuICAgIER4Y1RhYnNNb2R1bGVcclxuICBdLFxyXG4gIGV4cG9ydHM6IFtcclxuICAgIER4Y1RhYmJlZFNlY3Rpb25Db21wb25lbnRcclxuICBdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNUYWJiZWRTZWN0aW9uTW9kdWxlIHt9XHJcbiJdfQ==