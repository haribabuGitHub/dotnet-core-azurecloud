import { NgModule } from "@angular/core";
import { FormsModule } from "@angular/forms";
import { MAT_DATE_FORMATS, DateAdapter, MAT_DATE_LOCALE } from "@angular/material/core";
import { MatDatepickerModule } from "@angular/material/datepicker";
import { DxcDateComponent } from "./dxc-date.component";
import { CommonModule } from "@angular/common";
import { MAT_MOMENT_DATE_FORMATS, MomentDateAdapter, MatMomentDateModule, } from "@angular/material-moment-adapter";
import { DxcInputTextModule } from "../dxc-text-input/dxc-input-text.module";
import { MdePopoverModule } from "@material-extended/mde";
import { DxcBoxModule } from "../dxc-box/dxc-box.module";
import { ThemeModule } from "../theme/theme.module";
import { DateHelper } from '../helpers/date/date-helper';
import { DatePipe } from '@angular/common';
const ɵ0 = MAT_MOMENT_DATE_FORMATS;
export class DxcDateModule {
}
DxcDateModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DxcDateComponent],
                imports: [
                    CommonModule,
                    MatDatepickerModule,
                    MatMomentDateModule,
                    FormsModule,
                    DxcInputTextModule,
                    DxcBoxModule,
                    ThemeModule,
                    MdePopoverModule,
                ],
                providers: [
                    {
                        provide: DateAdapter,
                        useClass: MomentDateAdapter,
                        deps: [MAT_DATE_LOCALE],
                    },
                    { provide: MAT_DATE_FORMATS, useValue: ɵ0 },
                    DateHelper, DatePipe
                ],
                exports: [DxcDateComponent],
            },] }
];
export { ɵ0 };
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWRhdGUubW9kdWxlLmpzIiwic291cmNlUm9vdCI6IkM6L1Byb2plY3QvQXNzdXJlQ2xhaW1zRGV2L0Fzc3VyZUNsYWltc0Rldi9uZ3gtYXNzdXJlYXBwL2hhbHN0YWNrLWFuZ3VsYXItbWFzdGVyL3Byb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy8iLCJzb3VyY2VzIjpbImxpYi9keGMtZGF0ZS9keGMtZGF0ZS5tb2R1bGUudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUN6QyxPQUFPLEVBQUUsV0FBVyxFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDN0MsT0FBTyxFQUFFLGdCQUFnQixFQUFFLFdBQVcsRUFBRSxlQUFlLEVBQUUsTUFBTSx3QkFBd0IsQ0FBQztBQUN4RixPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSw4QkFBOEIsQ0FBQztBQUVuRSxPQUFPLEVBQUUsZ0JBQWdCLEVBQUUsTUFBTSxzQkFBc0IsQ0FBQztBQUN4RCxPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0saUJBQWlCLENBQUM7QUFDL0MsT0FBTyxFQUNMLHVCQUF1QixFQUN2QixpQkFBaUIsRUFDakIsbUJBQW1CLEdBQ3BCLE1BQU0sa0NBQWtDLENBQUM7QUFDMUMsT0FBTyxFQUFFLGtCQUFrQixFQUFFLE1BQU0seUNBQXlDLENBQUM7QUFDN0UsT0FBTyxFQUFFLGdCQUFnQixFQUFFLE1BQU0sd0JBQXdCLENBQUM7QUFDMUQsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLDJCQUEyQixDQUFDO0FBQ3pELE9BQU8sRUFBRSxXQUFXLEVBQUUsTUFBTSx1QkFBdUIsQ0FBQztBQUNwRCxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sNkJBQTZCLENBQUM7QUFDekQsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLGlCQUFpQixDQUFDO1dBbUJBLHVCQUF1QjtBQUtsRSxNQUFNLE9BQU8sYUFBYTs7O1lBdkJ6QixRQUFRLFNBQUM7Z0JBQ1IsWUFBWSxFQUFFLENBQUMsZ0JBQWdCLENBQUM7Z0JBQ2hDLE9BQU8sRUFBRTtvQkFDUCxZQUFZO29CQUNaLG1CQUFtQjtvQkFDbkIsbUJBQW1CO29CQUNuQixXQUFXO29CQUNYLGtCQUFrQjtvQkFDbEIsWUFBWTtvQkFDWixXQUFXO29CQUNYLGdCQUFnQjtpQkFDakI7Z0JBQ0QsU0FBUyxFQUFFO29CQUNUO3dCQUNFLE9BQU8sRUFBRSxXQUFXO3dCQUNwQixRQUFRLEVBQUUsaUJBQWlCO3dCQUMzQixJQUFJLEVBQUUsQ0FBQyxlQUFlLENBQUM7cUJBQ3hCO29CQUNELEVBQUUsT0FBTyxFQUFFLGdCQUFnQixFQUFFLFFBQVEsSUFBeUIsRUFBRTtvQkFDaEUsVUFBVSxFQUFFLFFBQVE7aUJBQ3JCO2dCQUNELE9BQU8sRUFBRSxDQUFDLGdCQUFnQixDQUFDO2FBQzVCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgTmdNb2R1bGUgfSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBGb3Jtc01vZHVsZSB9IGZyb20gXCJAYW5ndWxhci9mb3Jtc1wiO1xyXG5pbXBvcnQgeyBNQVRfREFURV9GT1JNQVRTLCBEYXRlQWRhcHRlciwgTUFUX0RBVEVfTE9DQUxFIH0gZnJvbSBcIkBhbmd1bGFyL21hdGVyaWFsL2NvcmVcIjtcclxuaW1wb3J0IHsgTWF0RGF0ZXBpY2tlck1vZHVsZSB9IGZyb20gXCJAYW5ndWxhci9tYXRlcmlhbC9kYXRlcGlja2VyXCI7XHJcblxyXG5pbXBvcnQgeyBEeGNEYXRlQ29tcG9uZW50IH0gZnJvbSBcIi4vZHhjLWRhdGUuY29tcG9uZW50XCI7XHJcbmltcG9ydCB7IENvbW1vbk1vZHVsZSB9IGZyb20gXCJAYW5ndWxhci9jb21tb25cIjtcclxuaW1wb3J0IHtcclxuICBNQVRfTU9NRU5UX0RBVEVfRk9STUFUUyxcclxuICBNb21lbnREYXRlQWRhcHRlcixcclxuICBNYXRNb21lbnREYXRlTW9kdWxlLFxyXG59IGZyb20gXCJAYW5ndWxhci9tYXRlcmlhbC1tb21lbnQtYWRhcHRlclwiO1xyXG5pbXBvcnQgeyBEeGNJbnB1dFRleHRNb2R1bGUgfSBmcm9tIFwiLi4vZHhjLXRleHQtaW5wdXQvZHhjLWlucHV0LXRleHQubW9kdWxlXCI7XHJcbmltcG9ydCB7IE1kZVBvcG92ZXJNb2R1bGUgfSBmcm9tIFwiQG1hdGVyaWFsLWV4dGVuZGVkL21kZVwiO1xyXG5pbXBvcnQgeyBEeGNCb3hNb2R1bGUgfSBmcm9tIFwiLi4vZHhjLWJveC9keGMtYm94Lm1vZHVsZVwiO1xyXG5pbXBvcnQgeyBUaGVtZU1vZHVsZSB9IGZyb20gXCIuLi90aGVtZS90aGVtZS5tb2R1bGVcIjtcclxuaW1wb3J0IHsgRGF0ZUhlbHBlciB9IGZyb20gJy4uL2hlbHBlcnMvZGF0ZS9kYXRlLWhlbHBlcic7XHJcbmltcG9ydCB7IERhdGVQaXBlIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uJztcclxuQE5nTW9kdWxlKHtcclxuICBkZWNsYXJhdGlvbnM6IFtEeGNEYXRlQ29tcG9uZW50XSxcclxuICBpbXBvcnRzOiBbXHJcbiAgICBDb21tb25Nb2R1bGUsXHJcbiAgICBNYXREYXRlcGlja2VyTW9kdWxlLFxyXG4gICAgTWF0TW9tZW50RGF0ZU1vZHVsZSxcclxuICAgIEZvcm1zTW9kdWxlLFxyXG4gICAgRHhjSW5wdXRUZXh0TW9kdWxlLFxyXG4gICAgRHhjQm94TW9kdWxlLFxyXG4gICAgVGhlbWVNb2R1bGUsXHJcbiAgICBNZGVQb3BvdmVyTW9kdWxlLFxyXG4gIF0sXHJcbiAgcHJvdmlkZXJzOiBbXHJcbiAgICB7XHJcbiAgICAgIHByb3ZpZGU6IERhdGVBZGFwdGVyLFxyXG4gICAgICB1c2VDbGFzczogTW9tZW50RGF0ZUFkYXB0ZXIsXHJcbiAgICAgIGRlcHM6IFtNQVRfREFURV9MT0NBTEVdLFxyXG4gICAgfSxcclxuICAgIHsgcHJvdmlkZTogTUFUX0RBVEVfRk9STUFUUywgdXNlVmFsdWU6IE1BVF9NT01FTlRfREFURV9GT1JNQVRTIH0sXHJcbiAgICBEYXRlSGVscGVyLCBEYXRlUGlwZVxyXG4gIF0sXHJcbiAgZXhwb3J0czogW0R4Y0RhdGVDb21wb25lbnRdLFxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjRGF0ZU1vZHVsZSB7IH1cclxuIl19