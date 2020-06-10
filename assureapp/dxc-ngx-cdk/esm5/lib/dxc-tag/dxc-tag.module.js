/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-tag/dxc-tag.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { NgModule } from "@angular/core";
import { MatIconModule } from "@angular/material";
import { CommonModule } from "@angular/common";
import { ThemeModule, defaultTheme } from "../theme";
import { DxcTagComponent } from './dxc-tag.component';
import { DxcBoxComponent } from '../dxc-box/dxc-box.component';
import { DxcBoxModule } from '../dxc-box/dxc-box.module';
var DxcTagModule = /** @class */ (function () {
    function DxcTagModule() {
    }
    DxcTagModule.decorators = [
        { type: NgModule, args: [{
                    declarations: [DxcTagComponent],
                    imports: [
                        CommonModule,
                        MatIconModule,
                        DxcBoxModule,
                        ThemeModule.forRoot({
                            themes: [defaultTheme],
                            active: "default"
                        })
                    ],
                    exports: [DxcTagComponent],
                    entryComponents: [DxcBoxComponent]
                },] }
    ];
    return DxcTagModule;
}());
export { DxcTagModule };
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRhZy5tb2R1bGUuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXRhZy9keGMtdGFnLm1vZHVsZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDekMsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLG1CQUFtQixDQUFDO0FBQ2xELE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSxpQkFBaUIsQ0FBQztBQUMvQyxPQUFPLEVBQUUsV0FBVyxFQUFFLFlBQVksRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUNyRCxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0scUJBQXFCLENBQUM7QUFDdEQsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLDhCQUE4QixDQUFDO0FBQy9ELE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSwyQkFBMkIsQ0FBQztBQUV6RDtJQUFBO0lBYzJCLENBQUM7O2dCQWQzQixRQUFRLFNBQUM7b0JBQ1IsWUFBWSxFQUFFLENBQUMsZUFBZSxDQUFDO29CQUMvQixPQUFPLEVBQUU7d0JBQ1AsWUFBWTt3QkFDWixhQUFhO3dCQUNiLFlBQVk7d0JBQ1osV0FBVyxDQUFDLE9BQU8sQ0FBQzs0QkFDbEIsTUFBTSxFQUFFLENBQUMsWUFBWSxDQUFDOzRCQUN0QixNQUFNLEVBQUUsU0FBUzt5QkFDbEIsQ0FBQztxQkFDSDtvQkFDRCxPQUFPLEVBQUUsQ0FBQyxlQUFlLENBQUM7b0JBQzFCLGVBQWUsRUFBRSxDQUFDLGVBQWUsQ0FBQztpQkFDbkM7O0lBQzBCLG1CQUFDO0NBQUEsQUFkNUIsSUFjNEI7U0FBZixZQUFZIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgTmdNb2R1bGUgfSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBNYXRJY29uTW9kdWxlIH0gZnJvbSBcIkBhbmd1bGFyL21hdGVyaWFsXCI7XHJcbmltcG9ydCB7IENvbW1vbk1vZHVsZSB9IGZyb20gXCJAYW5ndWxhci9jb21tb25cIjtcclxuaW1wb3J0IHsgVGhlbWVNb2R1bGUsIGRlZmF1bHRUaGVtZSB9IGZyb20gXCIuLi90aGVtZVwiO1xyXG5pbXBvcnQgeyBEeGNUYWdDb21wb25lbnQgfSBmcm9tICcuL2R4Yy10YWcuY29tcG9uZW50JztcclxuaW1wb3J0IHsgRHhjQm94Q29tcG9uZW50IH0gZnJvbSAnLi4vZHhjLWJveC9keGMtYm94LmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IER4Y0JveE1vZHVsZSB9IGZyb20gJy4uL2R4Yy1ib3gvZHhjLWJveC5tb2R1bGUnO1xyXG5cclxuQE5nTW9kdWxlKHtcclxuICBkZWNsYXJhdGlvbnM6IFtEeGNUYWdDb21wb25lbnRdLFxyXG4gIGltcG9ydHM6IFtcclxuICAgIENvbW1vbk1vZHVsZSxcclxuICAgIE1hdEljb25Nb2R1bGUsXHJcbiAgICBEeGNCb3hNb2R1bGUsXHJcbiAgICBUaGVtZU1vZHVsZS5mb3JSb290KHtcclxuICAgICAgdGhlbWVzOiBbZGVmYXVsdFRoZW1lXSxcclxuICAgICAgYWN0aXZlOiBcImRlZmF1bHRcIlxyXG4gICAgfSlcclxuICBdLFxyXG4gIGV4cG9ydHM6IFtEeGNUYWdDb21wb25lbnRdLFxyXG4gIGVudHJ5Q29tcG9uZW50czogW0R4Y0JveENvbXBvbmVudF1cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y1RhZ01vZHVsZSB7fVxyXG4iXX0=