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
const ɵ0 = MAT_MOMENT_DATE_FORMATS;
export class DxcDateModule {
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
export { ɵ0 };
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWRhdGUubW9kdWxlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vQGRpYWFzL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy1kYXRlL2R4Yy1kYXRlLm1vZHVsZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDekMsT0FBTyxFQUFFLFdBQVcsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQzdDLE9BQU8sRUFDTCxtQkFBbUIsRUFDbkIsZ0JBQWdCLEVBQ2hCLFdBQVcsRUFDWCxlQUFlLEVBQ2hCLE1BQU0sbUJBQW1CLENBQUM7QUFDM0IsT0FBTyxFQUFFLGdCQUFnQixFQUFFLE1BQU0sc0JBQXNCLENBQUM7QUFDeEQsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLGlCQUFpQixDQUFDO0FBQy9DLE9BQU8sRUFBRSx1QkFBdUIsRUFBQyxpQkFBaUIsRUFBRSxtQkFBbUIsRUFBRSxNQUFNLGtDQUFrQyxDQUFDO0FBQ2xILE9BQU8sRUFBRSxrQkFBa0IsRUFBRSxNQUFNLHlDQUF5QyxDQUFDO0FBQzdFLE9BQU8sRUFBRSxnQkFBZ0IsRUFBRSxNQUFNLHdCQUF3QixDQUFDO0FBQzFELE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSwyQkFBMkIsQ0FBQztBQUN6RCxPQUFPLEVBQUUsa0JBQWtCLEVBQUUsTUFBTSxrQkFBa0IsQ0FBQztBQUN0RCxPQUFPLEVBQUUsV0FBVyxFQUFFLE1BQU0sdUJBQXVCLENBQUM7V0FtQlYsdUJBQXVCO0FBTWpFLE1BQU0sT0FBTyxhQUFhOzs7WUF2QnpCLFFBQVEsU0FBQztnQkFDUixZQUFZLEVBQUU7b0JBQ1osZ0JBQWdCO2lCQUNqQjtnQkFDRCxPQUFPLEVBQUU7b0JBQ1AsWUFBWTtvQkFDWixtQkFBbUI7b0JBQ25CLG1CQUFtQjtvQkFDbkIsV0FBVztvQkFDWCxrQkFBa0I7b0JBQ2xCLFlBQVk7b0JBQ1osV0FBVztvQkFDWCxnQkFBZ0I7b0JBQ2hCLGtCQUFrQjtpQkFDbkI7Z0JBQ0QsU0FBUyxFQUFFO29CQUNULEVBQUMsT0FBTyxFQUFFLFdBQVcsRUFBRSxRQUFRLEVBQUUsaUJBQWlCLEVBQUUsSUFBSSxFQUFFLENBQUMsZUFBZSxDQUFDLEVBQUM7b0JBQzVFLEVBQUMsT0FBTyxFQUFFLGdCQUFnQixFQUFFLFFBQVEsSUFBeUIsRUFBQztpQkFDL0Q7Z0JBQ0QsT0FBTyxFQUFFO29CQUNQLGdCQUFnQjtpQkFDakI7YUFDRiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IE5nTW9kdWxlIH0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgRm9ybXNNb2R1bGUgfSBmcm9tIFwiQGFuZ3VsYXIvZm9ybXNcIjtcclxuaW1wb3J0IHtcclxuICBNYXREYXRlcGlja2VyTW9kdWxlLFxyXG4gIE1BVF9EQVRFX0ZPUk1BVFMsXHJcbiAgRGF0ZUFkYXB0ZXIsXHJcbiAgTUFUX0RBVEVfTE9DQUxFXHJcbn0gZnJvbSBcIkBhbmd1bGFyL21hdGVyaWFsXCI7XHJcbmltcG9ydCB7IER4Y0RhdGVDb21wb25lbnQgfSBmcm9tIFwiLi9keGMtZGF0ZS5jb21wb25lbnRcIjtcclxuaW1wb3J0IHsgQ29tbW9uTW9kdWxlIH0gZnJvbSBcIkBhbmd1bGFyL2NvbW1vblwiO1xyXG5pbXBvcnQgeyBNQVRfTU9NRU5UX0RBVEVfRk9STUFUUyxNb21lbnREYXRlQWRhcHRlciwgTWF0TW9tZW50RGF0ZU1vZHVsZSB9IGZyb20gXCJAYW5ndWxhci9tYXRlcmlhbC1tb21lbnQtYWRhcHRlclwiO1xyXG5pbXBvcnQgeyBEWENJbnB1dFRleHRNb2R1bGUgfSBmcm9tICcuLi9keGMtdGV4dC1pbnB1dC9keGMtaW5wdXQtdGV4dC5tb2R1bGUnO1xyXG5pbXBvcnQgeyBNZGVQb3BvdmVyTW9kdWxlIH0gZnJvbSAnQG1hdGVyaWFsLWV4dGVuZGVkL21kZSc7XHJcbmltcG9ydCB7IER4Y0JveE1vZHVsZSB9IGZyb20gJy4uL2R4Yy1ib3gvZHhjLWJveC5tb2R1bGUnO1xyXG5pbXBvcnQgeyBDbGlja091dHNpZGVNb2R1bGUgfSBmcm9tICduZy1jbGljay1vdXRzaWRlJztcclxuaW1wb3J0IHsgVGhlbWVNb2R1bGUgfSBmcm9tICcuLi90aGVtZS90aGVtZS5tb2R1bGUnO1xyXG5cclxuQE5nTW9kdWxlKHtcclxuICBkZWNsYXJhdGlvbnM6IFtcclxuICAgIER4Y0RhdGVDb21wb25lbnRcclxuICBdLFxyXG4gIGltcG9ydHM6IFtcclxuICAgIENvbW1vbk1vZHVsZSxcclxuICAgIE1hdERhdGVwaWNrZXJNb2R1bGUsXHJcbiAgICBNYXRNb21lbnREYXRlTW9kdWxlLFxyXG4gICAgRm9ybXNNb2R1bGUsXHJcbiAgICBEWENJbnB1dFRleHRNb2R1bGUsXHJcbiAgICBEeGNCb3hNb2R1bGUsXHJcbiAgICBUaGVtZU1vZHVsZSxcclxuICAgIE1kZVBvcG92ZXJNb2R1bGUsXHJcbiAgICBDbGlja091dHNpZGVNb2R1bGVcclxuICBdLFxyXG4gIHByb3ZpZGVyczogW1xyXG4gICAge3Byb3ZpZGU6IERhdGVBZGFwdGVyLCB1c2VDbGFzczogTW9tZW50RGF0ZUFkYXB0ZXIsIGRlcHM6IFtNQVRfREFURV9MT0NBTEVdfSxcclxuICAgIHtwcm92aWRlOiBNQVRfREFURV9GT1JNQVRTLCB1c2VWYWx1ZTogTUFUX01PTUVOVF9EQVRFX0ZPUk1BVFN9XHJcbiAgXSxcclxuICBleHBvcnRzOiBbXHJcbiAgICBEeGNEYXRlQ29tcG9uZW50XHJcbiAgXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjRGF0ZU1vZHVsZSB7fVxyXG4iXX0=