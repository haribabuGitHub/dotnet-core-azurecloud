/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-select/dxc-select.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { NgModule } from "@angular/core";
import { MatFormFieldModule, MatSelectModule } from "@angular/material";
import { FormsModule } from "@angular/forms";
import { CommonModule } from "@angular/common";
import { DxcSelectComponent } from './dxc-select.component';
import { ThemeModule, defaultTheme } from '../theme';
var DXCSelectModule = /** @class */ (function () {
    function DXCSelectModule() {
    }
    DXCSelectModule.decorators = [
        { type: NgModule, args: [{
                    declarations: [DxcSelectComponent],
                    imports: [
                        CommonModule,
                        MatSelectModule,
                        MatFormFieldModule,
                        FormsModule,
                        ThemeModule.forRoot({
                            themes: [defaultTheme],
                            active: "default"
                        })
                    ],
                    exports: [DxcSelectComponent]
                },] }
    ];
    return DXCSelectModule;
}());
export { DXCSelectModule };
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXNlbGVjdC5tb2R1bGUuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXNlbGVjdC9keGMtc2VsZWN0Lm1vZHVsZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDekMsT0FBTyxFQUNMLGtCQUFrQixFQUNsQixlQUFlLEVBQ2hCLE1BQU0sbUJBQW1CLENBQUM7QUFDM0IsT0FBTyxFQUFFLFdBQVcsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQzdDLE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSxpQkFBaUIsQ0FBQztBQUMvQyxPQUFPLEVBQUUsa0JBQWtCLEVBQUUsTUFBTSx3QkFBd0IsQ0FBQztBQUM1RCxPQUFPLEVBQUUsV0FBVyxFQUFFLFlBQVksRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUVyRDtJQUFBO0lBYzhCLENBQUM7O2dCQWQ5QixRQUFRLFNBQUM7b0JBQ1IsWUFBWSxFQUFFLENBQUMsa0JBQWtCLENBQUM7b0JBQ2xDLE9BQU8sRUFBRTt3QkFDUCxZQUFZO3dCQUNaLGVBQWU7d0JBQ2Ysa0JBQWtCO3dCQUNsQixXQUFXO3dCQUNYLFdBQVcsQ0FBQyxPQUFPLENBQUM7NEJBQ2xCLE1BQU0sRUFBRSxDQUFDLFlBQVksQ0FBQzs0QkFDdEIsTUFBTSxFQUFFLFNBQVM7eUJBQ2xCLENBQUM7cUJBQ0g7b0JBQ0QsT0FBTyxFQUFFLENBQUMsa0JBQWtCLENBQUM7aUJBQzlCOztJQUM2QixzQkFBQztDQUFBLEFBZC9CLElBYytCO1NBQWxCLGVBQWUiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBOZ01vZHVsZSB9IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7XHJcbiAgTWF0Rm9ybUZpZWxkTW9kdWxlLFxyXG4gIE1hdFNlbGVjdE1vZHVsZVxyXG59IGZyb20gXCJAYW5ndWxhci9tYXRlcmlhbFwiO1xyXG5pbXBvcnQgeyBGb3Jtc01vZHVsZSB9IGZyb20gXCJAYW5ndWxhci9mb3Jtc1wiO1xyXG5pbXBvcnQgeyBDb21tb25Nb2R1bGUgfSBmcm9tIFwiQGFuZ3VsYXIvY29tbW9uXCI7XHJcbmltcG9ydCB7IER4Y1NlbGVjdENvbXBvbmVudCB9IGZyb20gJy4vZHhjLXNlbGVjdC5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBUaGVtZU1vZHVsZSwgZGVmYXVsdFRoZW1lIH0gZnJvbSAnLi4vdGhlbWUnO1xyXG5cclxuQE5nTW9kdWxlKHtcclxuICBkZWNsYXJhdGlvbnM6IFtEeGNTZWxlY3RDb21wb25lbnRdLFxyXG4gIGltcG9ydHM6IFtcclxuICAgIENvbW1vbk1vZHVsZSxcclxuICAgIE1hdFNlbGVjdE1vZHVsZSxcclxuICAgIE1hdEZvcm1GaWVsZE1vZHVsZSxcclxuICAgIEZvcm1zTW9kdWxlLFxyXG4gICAgVGhlbWVNb2R1bGUuZm9yUm9vdCh7XHJcbiAgICAgIHRoZW1lczogW2RlZmF1bHRUaGVtZV0sXHJcbiAgICAgIGFjdGl2ZTogXCJkZWZhdWx0XCJcclxuICAgIH0pXHJcbiAgXSxcclxuICBleHBvcnRzOiBbRHhjU2VsZWN0Q29tcG9uZW50XVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRFhDU2VsZWN0TW9kdWxlIHt9XHJcbiJdfQ==