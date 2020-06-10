/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-slider/dxc-slider.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { NgModule } from "@angular/core";
import { MatSliderModule, MatInputModule, MatFormFieldModule } from "@angular/material";
import { FormsModule } from "@angular/forms";
import { DxcSliderComponent } from "./dxc-slider.component";
import { CommonModule } from "@angular/common";
import { ThemeModule, defaultTheme } from '../theme';
var DxcSliderModule = /** @class */ (function () {
    function DxcSliderModule() {
    }
    DxcSliderModule.decorators = [
        { type: NgModule, args: [{
                    declarations: [DxcSliderComponent],
                    imports: [
                        CommonModule,
                        MatSliderModule,
                        MatInputModule,
                        MatFormFieldModule,
                        FormsModule,
                        ThemeModule.forRoot({
                            themes: [defaultTheme],
                            active: "default"
                        })
                    ],
                    exports: [DxcSliderComponent]
                },] }
    ];
    return DxcSliderModule;
}());
export { DxcSliderModule };
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXNsaWRlci5tb2R1bGUuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXNsaWRlci9keGMtc2xpZGVyLm1vZHVsZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDekMsT0FBTyxFQUNMLGVBQWUsRUFDZixjQUFjLEVBQ2Qsa0JBQWtCLEVBQ25CLE1BQU0sbUJBQW1CLENBQUM7QUFDM0IsT0FBTyxFQUFFLFdBQVcsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQzdDLE9BQU8sRUFBRSxrQkFBa0IsRUFBRSxNQUFNLHdCQUF3QixDQUFDO0FBQzVELE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSxpQkFBaUIsQ0FBQztBQUMvQyxPQUFPLEVBQUUsV0FBVyxFQUFFLFlBQVksRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUVyRDtJQUFBO0lBZThCLENBQUM7O2dCQWY5QixRQUFRLFNBQUM7b0JBQ1IsWUFBWSxFQUFFLENBQUMsa0JBQWtCLENBQUM7b0JBQ2xDLE9BQU8sRUFBRTt3QkFDUCxZQUFZO3dCQUNaLGVBQWU7d0JBQ2YsY0FBYzt3QkFDZCxrQkFBa0I7d0JBQ2xCLFdBQVc7d0JBQ1gsV0FBVyxDQUFDLE9BQU8sQ0FBQzs0QkFDbEIsTUFBTSxFQUFFLENBQUMsWUFBWSxDQUFDOzRCQUN0QixNQUFNLEVBQUUsU0FBUzt5QkFDbEIsQ0FBQztxQkFDSDtvQkFDRCxPQUFPLEVBQUUsQ0FBQyxrQkFBa0IsQ0FBQztpQkFDOUI7O0lBQzZCLHNCQUFDO0NBQUEsQUFmL0IsSUFlK0I7U0FBbEIsZUFBZSIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IE5nTW9kdWxlIH0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHtcclxuICBNYXRTbGlkZXJNb2R1bGUsXHJcbiAgTWF0SW5wdXRNb2R1bGUsXHJcbiAgTWF0Rm9ybUZpZWxkTW9kdWxlXHJcbn0gZnJvbSBcIkBhbmd1bGFyL21hdGVyaWFsXCI7XHJcbmltcG9ydCB7IEZvcm1zTW9kdWxlIH0gZnJvbSBcIkBhbmd1bGFyL2Zvcm1zXCI7XHJcbmltcG9ydCB7IER4Y1NsaWRlckNvbXBvbmVudCB9IGZyb20gXCIuL2R4Yy1zbGlkZXIuY29tcG9uZW50XCI7XHJcbmltcG9ydCB7IENvbW1vbk1vZHVsZSB9IGZyb20gXCJAYW5ndWxhci9jb21tb25cIjtcclxuaW1wb3J0IHsgVGhlbWVNb2R1bGUsIGRlZmF1bHRUaGVtZSB9IGZyb20gJy4uL3RoZW1lJztcclxuXHJcbkBOZ01vZHVsZSh7XHJcbiAgZGVjbGFyYXRpb25zOiBbRHhjU2xpZGVyQ29tcG9uZW50XSxcclxuICBpbXBvcnRzOiBbXHJcbiAgICBDb21tb25Nb2R1bGUsXHJcbiAgICBNYXRTbGlkZXJNb2R1bGUsXHJcbiAgICBNYXRJbnB1dE1vZHVsZSxcclxuICAgIE1hdEZvcm1GaWVsZE1vZHVsZSxcclxuICAgIEZvcm1zTW9kdWxlLFxyXG4gICAgVGhlbWVNb2R1bGUuZm9yUm9vdCh7XHJcbiAgICAgIHRoZW1lczogW2RlZmF1bHRUaGVtZV0sXHJcbiAgICAgIGFjdGl2ZTogXCJkZWZhdWx0XCJcclxuICAgIH0pXHJcbiAgXSxcclxuICBleHBvcnRzOiBbRHhjU2xpZGVyQ29tcG9uZW50XVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjU2xpZGVyTW9kdWxlIHt9XHJcbiJdfQ==