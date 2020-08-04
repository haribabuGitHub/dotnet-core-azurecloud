/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-tabs/dxc-tabs.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { NgModule } from "@angular/core";
import { MatInputModule, MatFormFieldModule, MatTabsModule, MatTab, MatTabGroup } from "@angular/material";
import { FormsModule } from "@angular/forms";
import { CommonModule } from "@angular/common";
import { DxcTabsComponent } from './dxc-tabs.component';
import { DxcTabComponent } from './dxc-tab/dxc-tab.component';
var DxcTabsModule = /** @class */ (function () {
    function DxcTabsModule() {
    }
    DxcTabsModule.decorators = [
        { type: NgModule, args: [{
                    declarations: [DxcTabsComponent, DxcTabComponent],
                    imports: [
                        CommonModule,
                        MatInputModule,
                        MatTabsModule,
                        MatFormFieldModule,
                        FormsModule
                    ],
                    exports: [DxcTabsComponent, DxcTabComponent],
                    entryComponents: [MatTab, MatTabGroup]
                },] }
    ];
    return DxcTabsModule;
}());
export { DxcTabsModule };
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRhYnMubW9kdWxlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXRhYnMvZHhjLXRhYnMubW9kdWxlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUN6QyxPQUFPLEVBQ0wsY0FBYyxFQUNkLGtCQUFrQixFQUNsQixhQUFhLEVBQ2IsTUFBTSxFQUNOLFdBQVcsRUFDWixNQUFNLG1CQUFtQixDQUFDO0FBQzNCLE9BQU8sRUFBRSxXQUFXLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUM3QyxPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0saUJBQWlCLENBQUM7QUFDL0MsT0FBTyxFQUFFLGdCQUFnQixFQUFFLE1BQU0sc0JBQXNCLENBQUM7QUFDeEQsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLDZCQUE2QixDQUFDO0FBRTlEO0lBQUE7SUFZNEIsQ0FBQzs7Z0JBWjVCLFFBQVEsU0FBQztvQkFDUixZQUFZLEVBQUUsQ0FBQyxnQkFBZ0IsRUFBRSxlQUFlLENBQUM7b0JBQ2pELE9BQU8sRUFBRTt3QkFDUCxZQUFZO3dCQUNaLGNBQWM7d0JBQ2QsYUFBYTt3QkFDYixrQkFBa0I7d0JBQ2xCLFdBQVc7cUJBQ1o7b0JBQ0QsT0FBTyxFQUFFLENBQUMsZ0JBQWdCLEVBQUMsZUFBZSxDQUFDO29CQUMzQyxlQUFlLEVBQUMsQ0FBQyxNQUFNLEVBQUMsV0FBVyxDQUFDO2lCQUNyQzs7SUFDMkIsb0JBQUM7Q0FBQSxBQVo3QixJQVk2QjtTQUFoQixhQUFhIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgTmdNb2R1bGUgfSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQge1xyXG4gIE1hdElucHV0TW9kdWxlLFxyXG4gIE1hdEZvcm1GaWVsZE1vZHVsZSxcclxuICBNYXRUYWJzTW9kdWxlLFxyXG4gIE1hdFRhYixcclxuICBNYXRUYWJHcm91cFxyXG59IGZyb20gXCJAYW5ndWxhci9tYXRlcmlhbFwiO1xyXG5pbXBvcnQgeyBGb3Jtc01vZHVsZSB9IGZyb20gXCJAYW5ndWxhci9mb3Jtc1wiO1xyXG5pbXBvcnQgeyBDb21tb25Nb2R1bGUgfSBmcm9tIFwiQGFuZ3VsYXIvY29tbW9uXCI7XHJcbmltcG9ydCB7IER4Y1RhYnNDb21wb25lbnQgfSBmcm9tICcuL2R4Yy10YWJzLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IER4Y1RhYkNvbXBvbmVudCB9IGZyb20gJy4vZHhjLXRhYi9keGMtdGFiLmNvbXBvbmVudCc7XHJcblxyXG5ATmdNb2R1bGUoe1xyXG4gIGRlY2xhcmF0aW9uczogW0R4Y1RhYnNDb21wb25lbnQsIER4Y1RhYkNvbXBvbmVudF0sXHJcbiAgaW1wb3J0czogW1xyXG4gICAgQ29tbW9uTW9kdWxlLFxyXG4gICAgTWF0SW5wdXRNb2R1bGUsXHJcbiAgICBNYXRUYWJzTW9kdWxlLFxyXG4gICAgTWF0Rm9ybUZpZWxkTW9kdWxlLFxyXG4gICAgRm9ybXNNb2R1bGVcclxuICBdLFxyXG4gIGV4cG9ydHM6IFtEeGNUYWJzQ29tcG9uZW50LER4Y1RhYkNvbXBvbmVudF0sXHJcbiAgZW50cnlDb21wb25lbnRzOltNYXRUYWIsTWF0VGFiR3JvdXBdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNUYWJzTW9kdWxlIHt9XHJcbiJdfQ==