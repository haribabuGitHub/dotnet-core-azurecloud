/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-date/dxc-date.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { NgModule } from "@angular/core";
import { FormsModule, ReactiveFormsModule } from "@angular/forms";
import { MatDatepickerModule, MatFormFieldModule, MatNativeDateModule, MatInputModule, MAT_DATE_FORMATS, DateAdapter, MAT_DATE_LOCALE } from "@angular/material";
import { DxcDateComponent } from "./dxc-date.component";
import { CommonModule, DatePipe } from "@angular/common";
import { NgxMaskModule } from "ngx-mask";
import { DXCMaskDirective } from "./dxc-mask.directive";
import { MomentDateAdapter, MatMomentDateModule } from "@angular/material-moment-adapter";
import { ThemeModule, defaultTheme } from '../theme';
/** @type {?} */
export var MY_FORMATS = {
    parse: {
        dateInput: "L"
    },
    display: {
        dateInput: "L",
        monthYearLabel: "MMM YYYY",
        dateA11yLabel: "L",
        monthYearA11yLabel: "MMMM YYYY"
    }
};
var DxcDateModule = /** @class */ (function () {
    function DxcDateModule() {
    }
    DxcDateModule.decorators = [
        { type: NgModule, args: [{
                    declarations: [DxcDateComponent, DXCMaskDirective],
                    imports: [
                        CommonModule,
                        MatDatepickerModule,
                        MatNativeDateModule,
                        MatInputModule,
                        MatNativeDateModule,
                        MatMomentDateModule,
                        MatFormFieldModule,
                        ReactiveFormsModule,
                        FormsModule,
                        NgxMaskModule.forRoot(),
                        ThemeModule.forRoot({
                            themes: [defaultTheme],
                            active: "default"
                        })
                    ],
                    providers: [
                        { provide: DateAdapter, useClass: MomentDateAdapter, deps: [MAT_DATE_LOCALE] },
                        { provide: MAT_DATE_FORMATS, useValue: MY_FORMATS },
                        DatePipe
                    ],
                    exports: [DxcDateComponent]
                },] }
    ];
    return DxcDateModule;
}());
export { DxcDateModule };
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWRhdGUubW9kdWxlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vQGRpYWFzL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy1kYXRlL2R4Yy1kYXRlLm1vZHVsZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDekMsT0FBTyxFQUFFLFdBQVcsRUFBRSxtQkFBbUIsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ2xFLE9BQU8sRUFDTCxtQkFBbUIsRUFDbkIsa0JBQWtCLEVBQ2xCLG1CQUFtQixFQUNuQixjQUFjLEVBQ2QsZ0JBQWdCLEVBQ2hCLFdBQVcsRUFDWCxlQUFlLEVBQ2hCLE1BQU0sbUJBQW1CLENBQUM7QUFDM0IsT0FBTyxFQUFFLGdCQUFnQixFQUFFLE1BQU0sc0JBQXNCLENBQUM7QUFDeEQsT0FBTyxFQUFFLFlBQVksRUFBRSxRQUFRLEVBQUUsTUFBTSxpQkFBaUIsQ0FBQztBQUN6RCxPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0sVUFBVSxDQUFDO0FBQ3pDLE9BQU8sRUFBRSxnQkFBZ0IsRUFBRSxNQUFNLHNCQUFzQixDQUFDO0FBQ3hELE9BQU8sRUFFTCxpQkFBaUIsRUFDakIsbUJBQW1CLEVBQ3BCLE1BQU0sa0NBQWtDLENBQUM7QUFDMUMsT0FBTyxFQUFFLFdBQVcsRUFBRSxZQUFZLEVBQUUsTUFBTSxVQUFVLENBQUM7O0FBQ3JELE1BQU0sS0FBTyxVQUFVLEdBQUc7SUFDeEIsS0FBSyxFQUFFO1FBQ0wsU0FBUyxFQUFFLEdBQUc7S0FDZjtJQUNELE9BQU8sRUFBRTtRQUNQLFNBQVMsRUFBRSxHQUFHO1FBQ2QsY0FBYyxFQUFFLFVBQVU7UUFDMUIsYUFBYSxFQUFFLEdBQUc7UUFDbEIsa0JBQWtCLEVBQUUsV0FBVztLQUNoQztDQUNGO0FBRUQ7SUFBQTtJQTBCNEIsQ0FBQzs7Z0JBMUI1QixRQUFRLFNBQUM7b0JBQ1IsWUFBWSxFQUFFLENBQUMsZ0JBQWdCLEVBQUUsZ0JBQWdCLENBQUM7b0JBQ2xELE9BQU8sRUFBRTt3QkFDUCxZQUFZO3dCQUNaLG1CQUFtQjt3QkFDbkIsbUJBQW1CO3dCQUNuQixjQUFjO3dCQUNkLG1CQUFtQjt3QkFDbkIsbUJBQW1CO3dCQUNuQixrQkFBa0I7d0JBQ2xCLG1CQUFtQjt3QkFDbkIsV0FBVzt3QkFDWCxhQUFhLENBQUMsT0FBTyxFQUFFO3dCQUN2QixXQUFXLENBQUMsT0FBTyxDQUFDOzRCQUNsQixNQUFNLEVBQUUsQ0FBQyxZQUFZLENBQUM7NEJBQ3RCLE1BQU0sRUFBRSxTQUFTO3lCQUNsQixDQUFDO3FCQUNIO29CQUNELFNBQVMsRUFBRTt3QkFDVCxFQUFDLE9BQU8sRUFBRSxXQUFXLEVBQUUsUUFBUSxFQUFFLGlCQUFpQixFQUFFLElBQUksRUFBRSxDQUFDLGVBQWUsQ0FBQyxFQUFDO3dCQUM1RSxFQUFDLE9BQU8sRUFBRSxnQkFBZ0IsRUFBRSxRQUFRLEVBQUUsVUFBVSxFQUFDO3dCQUNqRCxRQUFRO3FCQUNUO29CQUVELE9BQU8sRUFBRSxDQUFDLGdCQUFnQixDQUFDO2lCQUM1Qjs7SUFDMkIsb0JBQUM7Q0FBQSxBQTFCN0IsSUEwQjZCO1NBQWhCLGFBQWEiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBOZ01vZHVsZSB9IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IEZvcm1zTW9kdWxlLCBSZWFjdGl2ZUZvcm1zTW9kdWxlIH0gZnJvbSBcIkBhbmd1bGFyL2Zvcm1zXCI7XHJcbmltcG9ydCB7XHJcbiAgTWF0RGF0ZXBpY2tlck1vZHVsZSxcclxuICBNYXRGb3JtRmllbGRNb2R1bGUsXHJcbiAgTWF0TmF0aXZlRGF0ZU1vZHVsZSxcclxuICBNYXRJbnB1dE1vZHVsZSxcclxuICBNQVRfREFURV9GT1JNQVRTLFxyXG4gIERhdGVBZGFwdGVyLFxyXG4gIE1BVF9EQVRFX0xPQ0FMRVxyXG59IGZyb20gXCJAYW5ndWxhci9tYXRlcmlhbFwiO1xyXG5pbXBvcnQgeyBEeGNEYXRlQ29tcG9uZW50IH0gZnJvbSBcIi4vZHhjLWRhdGUuY29tcG9uZW50XCI7XHJcbmltcG9ydCB7IENvbW1vbk1vZHVsZSwgRGF0ZVBpcGUgfSBmcm9tIFwiQGFuZ3VsYXIvY29tbW9uXCI7XHJcbmltcG9ydCB7IE5neE1hc2tNb2R1bGUgfSBmcm9tIFwibmd4LW1hc2tcIjtcclxuaW1wb3J0IHsgRFhDTWFza0RpcmVjdGl2ZSB9IGZyb20gXCIuL2R4Yy1tYXNrLmRpcmVjdGl2ZVwiO1xyXG5pbXBvcnQge1xyXG4gIE1BVF9NT01FTlRfREFURV9GT1JNQVRTLFxyXG4gIE1vbWVudERhdGVBZGFwdGVyLFxyXG4gIE1hdE1vbWVudERhdGVNb2R1bGVcclxufSBmcm9tIFwiQGFuZ3VsYXIvbWF0ZXJpYWwtbW9tZW50LWFkYXB0ZXJcIjtcclxuaW1wb3J0IHsgVGhlbWVNb2R1bGUsIGRlZmF1bHRUaGVtZSB9IGZyb20gJy4uL3RoZW1lJztcclxuZXhwb3J0IGNvbnN0IE1ZX0ZPUk1BVFMgPSB7XHJcbiAgcGFyc2U6IHtcclxuICAgIGRhdGVJbnB1dDogXCJMXCJcclxuICB9LFxyXG4gIGRpc3BsYXk6IHtcclxuICAgIGRhdGVJbnB1dDogXCJMXCIsXHJcbiAgICBtb250aFllYXJMYWJlbDogXCJNTU0gWVlZWVwiLFxyXG4gICAgZGF0ZUExMXlMYWJlbDogXCJMXCIsXHJcbiAgICBtb250aFllYXJBMTF5TGFiZWw6IFwiTU1NTSBZWVlZXCJcclxuICB9XHJcbn07XHJcblxyXG5ATmdNb2R1bGUoe1xyXG4gIGRlY2xhcmF0aW9uczogW0R4Y0RhdGVDb21wb25lbnQsIERYQ01hc2tEaXJlY3RpdmVdLFxyXG4gIGltcG9ydHM6IFtcclxuICAgIENvbW1vbk1vZHVsZSxcclxuICAgIE1hdERhdGVwaWNrZXJNb2R1bGUsXHJcbiAgICBNYXROYXRpdmVEYXRlTW9kdWxlLFxyXG4gICAgTWF0SW5wdXRNb2R1bGUsXHJcbiAgICBNYXROYXRpdmVEYXRlTW9kdWxlLFxyXG4gICAgTWF0TW9tZW50RGF0ZU1vZHVsZSxcclxuICAgIE1hdEZvcm1GaWVsZE1vZHVsZSxcclxuICAgIFJlYWN0aXZlRm9ybXNNb2R1bGUsXHJcbiAgICBGb3Jtc01vZHVsZSxcclxuICAgIE5neE1hc2tNb2R1bGUuZm9yUm9vdCgpLFxyXG4gICAgVGhlbWVNb2R1bGUuZm9yUm9vdCh7XHJcbiAgICAgIHRoZW1lczogW2RlZmF1bHRUaGVtZV0sXHJcbiAgICAgIGFjdGl2ZTogXCJkZWZhdWx0XCJcclxuICAgIH0pXHJcbiAgXSxcclxuICBwcm92aWRlcnM6IFtcclxuICAgIHtwcm92aWRlOiBEYXRlQWRhcHRlciwgdXNlQ2xhc3M6IE1vbWVudERhdGVBZGFwdGVyLCBkZXBzOiBbTUFUX0RBVEVfTE9DQUxFXX0sXHJcbiAgICB7cHJvdmlkZTogTUFUX0RBVEVfRk9STUFUUywgdXNlVmFsdWU6IE1ZX0ZPUk1BVFN9LFxyXG4gICAgRGF0ZVBpcGVcclxuICBdLFxyXG5cclxuICBleHBvcnRzOiBbRHhjRGF0ZUNvbXBvbmVudF1cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y0RhdGVNb2R1bGUge31cclxuIl19