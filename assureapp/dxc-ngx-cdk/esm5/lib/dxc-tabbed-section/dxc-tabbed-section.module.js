/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-tabbed-section/dxc-tabbed-section.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { NgModule } from "@angular/core";
import { MatTabsModule, MatIconModule } from '@angular/material';
import { BrowserModule } from '@angular/platform-browser';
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
                        BrowserModule,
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRhYmJlZC1zZWN0aW9uLm1vZHVsZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL0BkaWFhcy9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtdGFiYmVkLXNlY3Rpb24vZHhjLXRhYmJlZC1zZWN0aW9uLm1vZHVsZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDekMsT0FBTyxFQUFFLGFBQWEsRUFBRSxhQUFhLEVBQUUsTUFBTSxtQkFBbUIsQ0FBQztBQUNqRSxPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0sMkJBQTJCLENBQUM7QUFDMUQsT0FBTyxFQUFFLG1CQUFtQixFQUFFLFdBQVcsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ2xFLE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSxpQkFBaUIsQ0FBQztBQUUvQyxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSxnQ0FBZ0MsQ0FBQztBQUMzRSxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0saUNBQWlDLENBQUM7QUFDbEUsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLDZCQUE2QixDQUFDO0FBRTVEO0lBQUE7SUFrQnFDLENBQUM7O2dCQWxCckMsUUFBUSxTQUFDO29CQUNSLFlBQVksRUFBRTt3QkFDWix5QkFBeUI7cUJBQ3hCO29CQUNILE9BQU8sRUFBRTt3QkFDUCxhQUFhO3dCQUNiLG1CQUFtQjt3QkFDbkIsV0FBVzt3QkFDWCxZQUFZO3dCQUNaLGFBQWE7d0JBQ2IsYUFBYTt3QkFDYixlQUFlO3dCQUNmLGFBQWE7cUJBQ2Q7b0JBQ0QsT0FBTyxFQUFFO3dCQUNQLHlCQUF5QjtxQkFDMUI7aUJBQ0Y7O0lBQ29DLDZCQUFDO0NBQUEsQUFsQnRDLElBa0JzQztTQUF6QixzQkFBc0IiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBOZ01vZHVsZSB9IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IE1hdFRhYnNNb2R1bGUsIE1hdEljb25Nb2R1bGUgfSBmcm9tICdAYW5ndWxhci9tYXRlcmlhbCc7XHJcbmltcG9ydCB7IEJyb3dzZXJNb2R1bGUgfSBmcm9tICdAYW5ndWxhci9wbGF0Zm9ybS1icm93c2VyJztcclxuaW1wb3J0IHsgUmVhY3RpdmVGb3Jtc01vZHVsZSwgRm9ybXNNb2R1bGUgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcbmltcG9ydCB7IENvbW1vbk1vZHVsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbic7XHJcblxyXG5pbXBvcnQgeyBEeGNUYWJiZWRTZWN0aW9uQ29tcG9uZW50IH0gZnJvbSAnLi9keGMtdGFiYmVkLXNlY3Rpb24uY29tcG9uZW50JztcclxuaW1wb3J0IHsgU2Nyb2xsU3B5TW9kdWxlIH0gZnJvbSAnLi4vc2Nyb2xsLXNweS9zY3JvbGwtc3B5Lm1vZHVsZSc7XHJcbmltcG9ydCB7IER4Y1RhYnNNb2R1bGUgfSBmcm9tICcuLi9keGMtdGFicy9keGMtdGFicy5tb2R1bGUnO1xyXG5cclxuQE5nTW9kdWxlKHtcclxuICBkZWNsYXJhdGlvbnM6IFsgICAgXHJcbiAgICBEeGNUYWJiZWRTZWN0aW9uQ29tcG9uZW50XHJcbiAgICBdLFxyXG4gIGltcG9ydHM6IFtcclxuICAgIEJyb3dzZXJNb2R1bGUsXHJcbiAgICBSZWFjdGl2ZUZvcm1zTW9kdWxlLFxyXG4gICAgRm9ybXNNb2R1bGUsXHJcbiAgICBDb21tb25Nb2R1bGUsXHJcbiAgICBNYXRUYWJzTW9kdWxlLFxyXG4gICAgTWF0SWNvbk1vZHVsZSxcclxuICAgIFNjcm9sbFNweU1vZHVsZSxcclxuICAgIER4Y1RhYnNNb2R1bGVcclxuICBdLFxyXG4gIGV4cG9ydHM6IFtcclxuICAgIER4Y1RhYmJlZFNlY3Rpb25Db21wb25lbnRcclxuICBdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNUYWJiZWRTZWN0aW9uTW9kdWxlIHt9XHJcbiJdfQ==