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
import { ThemeModule } from '../theme/theme.module';
import { defaultTheme } from '../theme/defaultTheme';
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
                        FormsModule,
                        ThemeModule.forRoot({
                            themes: [defaultTheme],
                            active: "default"
                        })
                    ],
                    exports: [DxcTabsComponent, DxcTabComponent],
                    entryComponents: [MatTab, MatTabGroup]
                },] }
    ];
    return DxcTabsModule;
}());
export { DxcTabsModule };
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRhYnMubW9kdWxlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vQGRpYWFzL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy10YWJzL2R4Yy10YWJzLm1vZHVsZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDekMsT0FBTyxFQUNMLGNBQWMsRUFDZCxrQkFBa0IsRUFDbEIsYUFBYSxFQUNiLE1BQU0sRUFDTixXQUFXLEVBQ1osTUFBTSxtQkFBbUIsQ0FBQztBQUMzQixPQUFPLEVBQUUsV0FBVyxFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDN0MsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLGlCQUFpQixDQUFDO0FBQy9DLE9BQU8sRUFBRSxnQkFBZ0IsRUFBRSxNQUFNLHNCQUFzQixDQUFDO0FBQ3hELE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSw2QkFBNkIsQ0FBQztBQUM5RCxPQUFPLEVBQUUsV0FBVyxFQUFFLE1BQU0sdUJBQXVCLENBQUM7QUFDcEQsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLHVCQUF1QixDQUFDO0FBRXJEO0lBQUE7SUFnQjRCLENBQUM7O2dCQWhCNUIsUUFBUSxTQUFDO29CQUNSLFlBQVksRUFBRSxDQUFDLGdCQUFnQixFQUFFLGVBQWUsQ0FBQztvQkFDakQsT0FBTyxFQUFFO3dCQUNQLFlBQVk7d0JBQ1osY0FBYzt3QkFDZCxhQUFhO3dCQUNiLGtCQUFrQjt3QkFDbEIsV0FBVzt3QkFDWCxXQUFXLENBQUMsT0FBTyxDQUFDOzRCQUNsQixNQUFNLEVBQUUsQ0FBQyxZQUFZLENBQUM7NEJBQ3RCLE1BQU0sRUFBRSxTQUFTO3lCQUNsQixDQUFDO3FCQUNIO29CQUNELE9BQU8sRUFBRSxDQUFDLGdCQUFnQixFQUFDLGVBQWUsQ0FBQztvQkFDM0MsZUFBZSxFQUFDLENBQUMsTUFBTSxFQUFDLFdBQVcsQ0FBQztpQkFDckM7O0lBQzJCLG9CQUFDO0NBQUEsQUFoQjdCLElBZ0I2QjtTQUFoQixhQUFhIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgTmdNb2R1bGUgfSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQge1xyXG4gIE1hdElucHV0TW9kdWxlLFxyXG4gIE1hdEZvcm1GaWVsZE1vZHVsZSxcclxuICBNYXRUYWJzTW9kdWxlLFxyXG4gIE1hdFRhYixcclxuICBNYXRUYWJHcm91cFxyXG59IGZyb20gXCJAYW5ndWxhci9tYXRlcmlhbFwiO1xyXG5pbXBvcnQgeyBGb3Jtc01vZHVsZSB9IGZyb20gXCJAYW5ndWxhci9mb3Jtc1wiO1xyXG5pbXBvcnQgeyBDb21tb25Nb2R1bGUgfSBmcm9tIFwiQGFuZ3VsYXIvY29tbW9uXCI7XHJcbmltcG9ydCB7IER4Y1RhYnNDb21wb25lbnQgfSBmcm9tICcuL2R4Yy10YWJzLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IER4Y1RhYkNvbXBvbmVudCB9IGZyb20gJy4vZHhjLXRhYi9keGMtdGFiLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IFRoZW1lTW9kdWxlIH0gZnJvbSAnLi4vdGhlbWUvdGhlbWUubW9kdWxlJztcclxuaW1wb3J0IHsgZGVmYXVsdFRoZW1lIH0gZnJvbSAnLi4vdGhlbWUvZGVmYXVsdFRoZW1lJztcclxuXHJcbkBOZ01vZHVsZSh7XHJcbiAgZGVjbGFyYXRpb25zOiBbRHhjVGFic0NvbXBvbmVudCwgRHhjVGFiQ29tcG9uZW50XSxcclxuICBpbXBvcnRzOiBbXHJcbiAgICBDb21tb25Nb2R1bGUsXHJcbiAgICBNYXRJbnB1dE1vZHVsZSxcclxuICAgIE1hdFRhYnNNb2R1bGUsXHJcbiAgICBNYXRGb3JtRmllbGRNb2R1bGUsXHJcbiAgICBGb3Jtc01vZHVsZSxcclxuICAgIFRoZW1lTW9kdWxlLmZvclJvb3Qoe1xyXG4gICAgICB0aGVtZXM6IFtkZWZhdWx0VGhlbWVdLFxyXG4gICAgICBhY3RpdmU6IFwiZGVmYXVsdFwiXHJcbiAgICB9KVxyXG4gIF0sXHJcbiAgZXhwb3J0czogW0R4Y1RhYnNDb21wb25lbnQsRHhjVGFiQ29tcG9uZW50XSxcclxuICBlbnRyeUNvbXBvbmVudHM6W01hdFRhYixNYXRUYWJHcm91cF1cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y1RhYnNNb2R1bGUge31cclxuIl19