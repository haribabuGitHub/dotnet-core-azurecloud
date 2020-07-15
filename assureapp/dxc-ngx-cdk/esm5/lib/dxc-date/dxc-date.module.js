/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-date/dxc-date.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { NgModule } from "@angular/core";
import { FormsModule } from "@angular/forms";
import { MatDatepickerModule, MAT_DATE_FORMATS, DateAdapter, MAT_DATE_LOCALE } from "@angular/material";
import { DxcDateComponent } from "./dxc-date.component";
import { CommonModule } from "@angular/common";
import { MAT_MOMENT_DATE_FORMATS, MomentDateAdapter, MatMomentDateModule } from "@angular/material-moment-adapter";
import { DXCInputTextModule } from '../dxc-text-input/dxc-input-text.module';
import { MdePopoverModule } from '@material-extended/mde';
import { DxcBoxModule } from '../dxc-box/dxc-box.module';
import { ClickOutsideModule } from 'ng-click-outside';
import { ThemeModule } from '../theme/theme.module';
var ɵ0 = MAT_MOMENT_DATE_FORMATS;
var DxcDateModule = /** @class */ (function () {
    function DxcDateModule() {
    }
    DxcDateModule.decorators = [
        { type: NgModule, args: [{
                    declarations: [
                        DxcDateComponent
                    ],
                    imports: [
                        CommonModule,
                        MatDatepickerModule,
                        MatMomentDateModule,
                        FormsModule,
                        DXCInputTextModule,
                        DxcBoxModule,
                        ThemeModule,
                        MdePopoverModule,
                        ClickOutsideModule
                    ],
                    providers: [
                        { provide: DateAdapter, useClass: MomentDateAdapter, deps: [MAT_DATE_LOCALE] },
                        { provide: MAT_DATE_FORMATS, useValue: ɵ0 }
                    ],
                    exports: [
                        DxcDateComponent
                    ]
                },] }
    ];
    return DxcDateModule;
}());
export { DxcDateModule };
export { ɵ0 };
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWRhdGUubW9kdWxlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vQGRpYWFzL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy1kYXRlL2R4Yy1kYXRlLm1vZHVsZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDekMsT0FBTyxFQUFFLFdBQVcsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQzdDLE9BQU8sRUFDTCxtQkFBbUIsRUFDbkIsZ0JBQWdCLEVBQ2hCLFdBQVcsRUFDWCxlQUFlLEVBQ2hCLE1BQU0sbUJBQW1CLENBQUM7QUFDM0IsT0FBTyxFQUFFLGdCQUFnQixFQUFFLE1BQU0sc0JBQXNCLENBQUM7QUFDeEQsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLGlCQUFpQixDQUFDO0FBQy9DLE9BQU8sRUFBRSx1QkFBdUIsRUFBQyxpQkFBaUIsRUFBRSxtQkFBbUIsRUFBRSxNQUFNLGtDQUFrQyxDQUFDO0FBQ2xILE9BQU8sRUFBRSxrQkFBa0IsRUFBRSxNQUFNLHlDQUF5QyxDQUFDO0FBQzdFLE9BQU8sRUFBRSxnQkFBZ0IsRUFBRSxNQUFNLHdCQUF3QixDQUFDO0FBQzFELE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSwyQkFBMkIsQ0FBQztBQUN6RCxPQUFPLEVBQUUsa0JBQWtCLEVBQUUsTUFBTSxrQkFBa0IsQ0FBQztBQUN0RCxPQUFPLEVBQUUsV0FBVyxFQUFFLE1BQU0sdUJBQXVCLENBQUM7U0FtQlYsdUJBQXVCO0FBakJqRTtJQUFBO0lBdUI0QixDQUFDOztnQkF2QjVCLFFBQVEsU0FBQztvQkFDUixZQUFZLEVBQUU7d0JBQ1osZ0JBQWdCO3FCQUNqQjtvQkFDRCxPQUFPLEVBQUU7d0JBQ1AsWUFBWTt3QkFDWixtQkFBbUI7d0JBQ25CLG1CQUFtQjt3QkFDbkIsV0FBVzt3QkFDWCxrQkFBa0I7d0JBQ2xCLFlBQVk7d0JBQ1osV0FBVzt3QkFDWCxnQkFBZ0I7d0JBQ2hCLGtCQUFrQjtxQkFDbkI7b0JBQ0QsU0FBUyxFQUFFO3dCQUNULEVBQUMsT0FBTyxFQUFFLFdBQVcsRUFBRSxRQUFRLEVBQUUsaUJBQWlCLEVBQUUsSUFBSSxFQUFFLENBQUMsZUFBZSxDQUFDLEVBQUM7d0JBQzVFLEVBQUMsT0FBTyxFQUFFLGdCQUFnQixFQUFFLFFBQVEsSUFBeUIsRUFBQztxQkFDL0Q7b0JBQ0QsT0FBTyxFQUFFO3dCQUNQLGdCQUFnQjtxQkFDakI7aUJBQ0Y7O0lBQzJCLG9CQUFDO0NBQUEsQUF2QjdCLElBdUI2QjtTQUFoQixhQUFhIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgTmdNb2R1bGUgfSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBGb3Jtc01vZHVsZSB9IGZyb20gXCJAYW5ndWxhci9mb3Jtc1wiO1xyXG5pbXBvcnQge1xyXG4gIE1hdERhdGVwaWNrZXJNb2R1bGUsXHJcbiAgTUFUX0RBVEVfRk9STUFUUyxcclxuICBEYXRlQWRhcHRlcixcclxuICBNQVRfREFURV9MT0NBTEVcclxufSBmcm9tIFwiQGFuZ3VsYXIvbWF0ZXJpYWxcIjtcclxuaW1wb3J0IHsgRHhjRGF0ZUNvbXBvbmVudCB9IGZyb20gXCIuL2R4Yy1kYXRlLmNvbXBvbmVudFwiO1xyXG5pbXBvcnQgeyBDb21tb25Nb2R1bGUgfSBmcm9tIFwiQGFuZ3VsYXIvY29tbW9uXCI7XHJcbmltcG9ydCB7IE1BVF9NT01FTlRfREFURV9GT1JNQVRTLE1vbWVudERhdGVBZGFwdGVyLCBNYXRNb21lbnREYXRlTW9kdWxlIH0gZnJvbSBcIkBhbmd1bGFyL21hdGVyaWFsLW1vbWVudC1hZGFwdGVyXCI7XHJcbmltcG9ydCB7IERYQ0lucHV0VGV4dE1vZHVsZSB9IGZyb20gJy4uL2R4Yy10ZXh0LWlucHV0L2R4Yy1pbnB1dC10ZXh0Lm1vZHVsZSc7XHJcbmltcG9ydCB7IE1kZVBvcG92ZXJNb2R1bGUgfSBmcm9tICdAbWF0ZXJpYWwtZXh0ZW5kZWQvbWRlJztcclxuaW1wb3J0IHsgRHhjQm94TW9kdWxlIH0gZnJvbSAnLi4vZHhjLWJveC9keGMtYm94Lm1vZHVsZSc7XHJcbmltcG9ydCB7IENsaWNrT3V0c2lkZU1vZHVsZSB9IGZyb20gJ25nLWNsaWNrLW91dHNpZGUnO1xyXG5pbXBvcnQgeyBUaGVtZU1vZHVsZSB9IGZyb20gJy4uL3RoZW1lL3RoZW1lLm1vZHVsZSc7XHJcblxyXG5ATmdNb2R1bGUoe1xyXG4gIGRlY2xhcmF0aW9uczogW1xyXG4gICAgRHhjRGF0ZUNvbXBvbmVudFxyXG4gIF0sXHJcbiAgaW1wb3J0czogW1xyXG4gICAgQ29tbW9uTW9kdWxlLFxyXG4gICAgTWF0RGF0ZXBpY2tlck1vZHVsZSxcclxuICAgIE1hdE1vbWVudERhdGVNb2R1bGUsXHJcbiAgICBGb3Jtc01vZHVsZSxcclxuICAgIERYQ0lucHV0VGV4dE1vZHVsZSxcclxuICAgIER4Y0JveE1vZHVsZSxcclxuICAgIFRoZW1lTW9kdWxlLFxyXG4gICAgTWRlUG9wb3Zlck1vZHVsZSxcclxuICAgIENsaWNrT3V0c2lkZU1vZHVsZVxyXG4gIF0sXHJcbiAgcHJvdmlkZXJzOiBbXHJcbiAgICB7cHJvdmlkZTogRGF0ZUFkYXB0ZXIsIHVzZUNsYXNzOiBNb21lbnREYXRlQWRhcHRlciwgZGVwczogW01BVF9EQVRFX0xPQ0FMRV19LFxyXG4gICAge3Byb3ZpZGU6IE1BVF9EQVRFX0ZPUk1BVFMsIHVzZVZhbHVlOiBNQVRfTU9NRU5UX0RBVEVfRk9STUFUU31cclxuICBdLFxyXG4gIGV4cG9ydHM6IFtcclxuICAgIER4Y0RhdGVDb21wb25lbnRcclxuICBdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNEYXRlTW9kdWxlIHt9XHJcbiJdfQ==