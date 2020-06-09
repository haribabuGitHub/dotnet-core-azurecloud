/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-checkbox/dxc-checkbox.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { NgModule } from "@angular/core";
import { MatCheckboxModule } from "@angular/material";
import { FormsModule } from "@angular/forms";
import { DxcCheckboxComponent } from "./dxc-checkbox.component";
import { CommonModule } from "@angular/common";
import { ThemeModule, defaultTheme } from "../theme";
var DxcCheckboxModule = /** @class */ (function () {
    function DxcCheckboxModule() {
    }
    DxcCheckboxModule.decorators = [
        { type: NgModule, args: [{
                    declarations: [DxcCheckboxComponent],
                    imports: [
                        CommonModule,
                        MatCheckboxModule,
                        FormsModule,
                        ThemeModule.forRoot({
                            themes: [defaultTheme],
                            active: "default"
                        })
                    ],
                    exports: [DxcCheckboxComponent]
                },] }
    ];
    return DxcCheckboxModule;
}());
export { DxcCheckboxModule };
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWNoZWNrYm94Lm1vZHVsZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL0BkaWFhcy9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtY2hlY2tib3gvZHhjLWNoZWNrYm94Lm1vZHVsZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDekMsT0FBTyxFQUFFLGlCQUFpQixFQUFFLE1BQU0sbUJBQW1CLENBQUM7QUFDdEQsT0FBTyxFQUFFLFdBQVcsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQzdDLE9BQU8sRUFBRSxvQkFBb0IsRUFBRSxNQUFNLDBCQUEwQixDQUFDO0FBQ2hFLE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSxpQkFBaUIsQ0FBQztBQUMvQyxPQUFPLEVBQUUsV0FBVyxFQUFFLFlBQVksRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUVyRDtJQUFBO0lBYWdDLENBQUM7O2dCQWJoQyxRQUFRLFNBQUM7b0JBQ1IsWUFBWSxFQUFFLENBQUMsb0JBQW9CLENBQUM7b0JBQ3BDLE9BQU8sRUFBRTt3QkFDUCxZQUFZO3dCQUNaLGlCQUFpQjt3QkFDakIsV0FBVzt3QkFDWCxXQUFXLENBQUMsT0FBTyxDQUFDOzRCQUNsQixNQUFNLEVBQUUsQ0FBQyxZQUFZLENBQUM7NEJBQ3RCLE1BQU0sRUFBRSxTQUFTO3lCQUNsQixDQUFDO3FCQUNIO29CQUNELE9BQU8sRUFBRSxDQUFDLG9CQUFvQixDQUFDO2lCQUNoQzs7SUFDK0Isd0JBQUM7Q0FBQSxBQWJqQyxJQWFpQztTQUFwQixpQkFBaUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBOZ01vZHVsZSB9IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IE1hdENoZWNrYm94TW9kdWxlIH0gZnJvbSBcIkBhbmd1bGFyL21hdGVyaWFsXCI7XHJcbmltcG9ydCB7IEZvcm1zTW9kdWxlIH0gZnJvbSBcIkBhbmd1bGFyL2Zvcm1zXCI7XHJcbmltcG9ydCB7IER4Y0NoZWNrYm94Q29tcG9uZW50IH0gZnJvbSBcIi4vZHhjLWNoZWNrYm94LmNvbXBvbmVudFwiO1xyXG5pbXBvcnQgeyBDb21tb25Nb2R1bGUgfSBmcm9tIFwiQGFuZ3VsYXIvY29tbW9uXCI7XHJcbmltcG9ydCB7IFRoZW1lTW9kdWxlLCBkZWZhdWx0VGhlbWUgfSBmcm9tIFwiLi4vdGhlbWVcIjtcclxuXHJcbkBOZ01vZHVsZSh7XHJcbiAgZGVjbGFyYXRpb25zOiBbRHhjQ2hlY2tib3hDb21wb25lbnRdLFxyXG4gIGltcG9ydHM6IFtcclxuICAgIENvbW1vbk1vZHVsZSxcclxuICAgIE1hdENoZWNrYm94TW9kdWxlLFxyXG4gICAgRm9ybXNNb2R1bGUsXHJcbiAgICBUaGVtZU1vZHVsZS5mb3JSb290KHtcclxuICAgICAgdGhlbWVzOiBbZGVmYXVsdFRoZW1lXSxcclxuICAgICAgYWN0aXZlOiBcImRlZmF1bHRcIlxyXG4gICAgfSlcclxuICBdLFxyXG4gIGV4cG9ydHM6IFtEeGNDaGVja2JveENvbXBvbmVudF1cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y0NoZWNrYm94TW9kdWxlIHt9XHJcbiJdfQ==