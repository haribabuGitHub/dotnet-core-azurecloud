/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/crud-table/crud-table.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { LabelModule } from './../label/label.module';
import { TextinputModule } from './../textinput/textinput.module';
import { DropdownModule } from './../dropdown/dropdown.module';
import { LookupModule } from './../lookup/lookup.module';
import { DatepickerModule } from './../datepicker/datepicker.module';
import { TextareaModule } from './../textarea/textarea.module';
import { CheckboxModule } from './../checkbox/checkbox.module';
import { ShowErrorsComponent } from './../error-template.component';
import { ButtonModule } from './../button/button.module';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AssureCrudTableComponent } from './crud-table.component';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { CrudGridHelper } from './../../helpers/crud-grid/crud-grid-helper';
import { DialogModule } from './../dialog/dialog.module';
import { DXCDialogModule } from 'dxc-ngx-cdk';
import { SubHeadingModule } from './../sub-heading/sub-heading.module';
import { MatTableModule, MatPaginatorModule, MatFormFieldModule, MatInputModule, MatDialogModule, MatButtonModule, MatIconModule, MatGridListModule, MatSortModule, MatCardModule, MatTooltipModule, MatDatepickerModule, MatNativeDateModule } from '@angular/material';
export class CrudTableModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: CrudTableModule,
            providers: [CrudGridHelper]
        };
    }
}
CrudTableModule.decorators = [
    { type: NgModule, args: [{
                declarations: [AssureCrudTableComponent, ShowErrorsComponent],
                imports: [
                    CommonModule, MatTableModule, MatPaginatorModule, MatFormFieldModule, MatInputModule, MatDialogModule,
                    MatButtonModule, MatIconModule,
                    MatGridListModule, MatSortModule, MatCardModule, MatTooltipModule, MatDatepickerModule, MatNativeDateModule,
                    FormsModule,
                    ReactiveFormsModule,
                    ButtonModule,
                    TextinputModule,
                    DropdownModule,
                    DatepickerModule,
                    TextareaModule,
                    LabelModule,
                    LookupModule,
                    CheckboxModule,
                    DXCDialogModule,
                    DialogModule,
                    SubHeadingModule
                ],
                exports: [AssureCrudTableComponent]
            },] }
];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY3J1ZC10YWJsZS5tb2R1bGUuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2NydWQtdGFibGUvY3J1ZC10YWJsZS5tb2R1bGUudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsV0FBVyxFQUFFLE1BQU0seUJBQXlCLENBQUM7QUFDdEQsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLGlDQUFpQyxDQUFDO0FBQ2xFLE9BQU8sRUFBRSxjQUFjLEVBQUUsTUFBTSwrQkFBK0IsQ0FBQztBQUMvRCxPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0sMkJBQTJCLENBQUM7QUFDekQsT0FBTyxFQUFFLGdCQUFnQixFQUFFLE1BQU0sbUNBQW1DLENBQUM7QUFDckUsT0FBTyxFQUFFLGNBQWMsRUFBRSxNQUFNLCtCQUErQixDQUFDO0FBQy9ELE9BQU8sRUFBRSxjQUFjLEVBQUUsTUFBTSwrQkFBK0IsQ0FBQztBQUMvRCxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSwrQkFBK0IsQ0FBQztBQUNwRSxPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0sMkJBQTJCLENBQUM7QUFDekQsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUN6QyxPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0saUJBQWlCLENBQUM7QUFDL0MsT0FBTyxFQUFFLHdCQUF3QixFQUFFLE1BQU0sd0JBQXdCLENBQUM7QUFDbEUsT0FBTyxFQUFFLFdBQVcsRUFBRSxtQkFBbUIsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ2xFLE9BQU8sRUFBRSxjQUFjLEVBQUUsTUFBTSw0Q0FBNEMsQ0FBQztBQUM1RSxPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0sMkJBQTJCLENBQUM7QUFDekQsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLGFBQWEsQ0FBQztBQUM5QyxPQUFPLEVBQUUsZ0JBQWdCLEVBQUMsTUFBTyxxQ0FBcUMsQ0FBQTtBQUV0RSxPQUFPLEVBQ0wsY0FBYyxFQUFFLGtCQUFrQixFQUFFLGtCQUFrQixFQUFFLGNBQWMsRUFBRSxlQUFlLEVBQ3ZGLGVBQWUsRUFBRSxhQUFhLEVBQUUsaUJBQWlCLEVBQ2pELGFBQWEsRUFBRSxhQUFhLEVBQUUsZ0JBQWdCLEVBQUUsbUJBQW1CLEVBQUUsbUJBQW1CLEVBQ3pGLE1BQU0sbUJBQW1CLENBQUM7QUF5QjNCLE1BQU0sT0FBTyxlQUFlOzs7O0lBQzFCLE1BQU0sQ0FBQyxPQUFPO1FBQ1osT0FBTztZQUNMLFFBQVEsRUFBRSxlQUFlO1lBQ3pCLFNBQVMsRUFBRSxDQUFDLGNBQWMsQ0FBQztTQUM1QixDQUFDO0lBQ0osQ0FBQzs7O1lBN0JGLFFBQVEsU0FBQztnQkFDUixZQUFZLEVBQUUsQ0FBQyx3QkFBd0IsRUFBRSxtQkFBbUIsQ0FBQztnQkFDN0QsT0FBTyxFQUFFO29CQUNQLFlBQVksRUFBRSxjQUFjLEVBQUUsa0JBQWtCLEVBQUUsa0JBQWtCLEVBQUUsY0FBYyxFQUFFLGVBQWU7b0JBQ3JHLGVBQWUsRUFBRSxhQUFhO29CQUM5QixpQkFBaUIsRUFBRSxhQUFhLEVBQUUsYUFBYSxFQUFFLGdCQUFnQixFQUFFLG1CQUFtQixFQUFFLG1CQUFtQjtvQkFDM0csV0FBVztvQkFDWCxtQkFBbUI7b0JBQ25CLFlBQVk7b0JBQ1osZUFBZTtvQkFDZixjQUFjO29CQUNkLGdCQUFnQjtvQkFDaEIsY0FBYztvQkFDZCxXQUFXO29CQUNYLFlBQVk7b0JBQ1osY0FBYztvQkFDZCxlQUFlO29CQUNmLFlBQVk7b0JBQ1osZ0JBQWdCO2lCQUNqQjtnQkFFRCxPQUFPLEVBQUUsQ0FBQyx3QkFBd0IsQ0FBQzthQUNwQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IExhYmVsTW9kdWxlIH0gZnJvbSAnLi8uLi9sYWJlbC9sYWJlbC5tb2R1bGUnO1xyXG5pbXBvcnQgeyBUZXh0aW5wdXRNb2R1bGUgfSBmcm9tICcuLy4uL3RleHRpbnB1dC90ZXh0aW5wdXQubW9kdWxlJztcclxuaW1wb3J0IHsgRHJvcGRvd25Nb2R1bGUgfSBmcm9tICcuLy4uL2Ryb3Bkb3duL2Ryb3Bkb3duLm1vZHVsZSc7XHJcbmltcG9ydCB7IExvb2t1cE1vZHVsZSB9IGZyb20gJy4vLi4vbG9va3VwL2xvb2t1cC5tb2R1bGUnO1xyXG5pbXBvcnQgeyBEYXRlcGlja2VyTW9kdWxlIH0gZnJvbSAnLi8uLi9kYXRlcGlja2VyL2RhdGVwaWNrZXIubW9kdWxlJztcclxuaW1wb3J0IHsgVGV4dGFyZWFNb2R1bGUgfSBmcm9tICcuLy4uL3RleHRhcmVhL3RleHRhcmVhLm1vZHVsZSc7XHJcbmltcG9ydCB7IENoZWNrYm94TW9kdWxlIH0gZnJvbSAnLi8uLi9jaGVja2JveC9jaGVja2JveC5tb2R1bGUnO1xyXG5pbXBvcnQgeyBTaG93RXJyb3JzQ29tcG9uZW50IH0gZnJvbSAnLi8uLi9lcnJvci10ZW1wbGF0ZS5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBCdXR0b25Nb2R1bGUgfSBmcm9tICcuLy4uL2J1dHRvbi9idXR0b24ubW9kdWxlJztcclxuaW1wb3J0IHsgTmdNb2R1bGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgQ29tbW9uTW9kdWxlIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uJztcclxuaW1wb3J0IHsgQXNzdXJlQ3J1ZFRhYmxlQ29tcG9uZW50IH0gZnJvbSAnLi9jcnVkLXRhYmxlLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IEZvcm1zTW9kdWxlLCBSZWFjdGl2ZUZvcm1zTW9kdWxlIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBDcnVkR3JpZEhlbHBlciB9IGZyb20gJy4vLi4vLi4vaGVscGVycy9jcnVkLWdyaWQvY3J1ZC1ncmlkLWhlbHBlcic7XHJcbmltcG9ydCB7IERpYWxvZ01vZHVsZSB9IGZyb20gJy4vLi4vZGlhbG9nL2RpYWxvZy5tb2R1bGUnO1xyXG5pbXBvcnQgeyBEWENEaWFsb2dNb2R1bGUgfSBmcm9tICdkeGMtbmd4LWNkayc7XHJcbmltcG9ydCB7IFN1YkhlYWRpbmdNb2R1bGV9IGZyb20gICcuLy4uL3N1Yi1oZWFkaW5nL3N1Yi1oZWFkaW5nLm1vZHVsZSdcclxuXHJcbmltcG9ydCB7XHJcbiAgTWF0VGFibGVNb2R1bGUsIE1hdFBhZ2luYXRvck1vZHVsZSwgTWF0Rm9ybUZpZWxkTW9kdWxlLCBNYXRJbnB1dE1vZHVsZSwgTWF0RGlhbG9nTW9kdWxlLFxyXG4gIE1hdEJ1dHRvbk1vZHVsZSwgTWF0SWNvbk1vZHVsZSwgTWF0R3JpZExpc3RNb2R1bGUsXHJcbiAgTWF0U29ydE1vZHVsZSwgTWF0Q2FyZE1vZHVsZSwgTWF0VG9vbHRpcE1vZHVsZSwgTWF0RGF0ZXBpY2tlck1vZHVsZSwgTWF0TmF0aXZlRGF0ZU1vZHVsZVxyXG59IGZyb20gJ0Bhbmd1bGFyL21hdGVyaWFsJztcclxuXHJcbkBOZ01vZHVsZSh7XHJcbiAgZGVjbGFyYXRpb25zOiBbQXNzdXJlQ3J1ZFRhYmxlQ29tcG9uZW50LCBTaG93RXJyb3JzQ29tcG9uZW50XSxcclxuICBpbXBvcnRzOiBbXHJcbiAgICBDb21tb25Nb2R1bGUsIE1hdFRhYmxlTW9kdWxlLCBNYXRQYWdpbmF0b3JNb2R1bGUsIE1hdEZvcm1GaWVsZE1vZHVsZSwgTWF0SW5wdXRNb2R1bGUsIE1hdERpYWxvZ01vZHVsZSxcclxuICAgIE1hdEJ1dHRvbk1vZHVsZSwgTWF0SWNvbk1vZHVsZSxcclxuICAgIE1hdEdyaWRMaXN0TW9kdWxlLCBNYXRTb3J0TW9kdWxlLCBNYXRDYXJkTW9kdWxlLCBNYXRUb29sdGlwTW9kdWxlLCBNYXREYXRlcGlja2VyTW9kdWxlLCBNYXROYXRpdmVEYXRlTW9kdWxlLFxyXG4gICAgRm9ybXNNb2R1bGUsXHJcbiAgICBSZWFjdGl2ZUZvcm1zTW9kdWxlLFxyXG4gICAgQnV0dG9uTW9kdWxlLFxyXG4gICAgVGV4dGlucHV0TW9kdWxlLFxyXG4gICAgRHJvcGRvd25Nb2R1bGUsXHJcbiAgICBEYXRlcGlja2VyTW9kdWxlLFxyXG4gICAgVGV4dGFyZWFNb2R1bGUsXHJcbiAgICBMYWJlbE1vZHVsZSxcclxuICAgIExvb2t1cE1vZHVsZSxcclxuICAgIENoZWNrYm94TW9kdWxlLFxyXG4gICAgRFhDRGlhbG9nTW9kdWxlLFxyXG4gICAgRGlhbG9nTW9kdWxlLFxyXG4gICAgU3ViSGVhZGluZ01vZHVsZVxyXG4gIF0sXHJcblxyXG4gIGV4cG9ydHM6IFtBc3N1cmVDcnVkVGFibGVDb21wb25lbnRdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBDcnVkVGFibGVNb2R1bGUge1xyXG4gIHN0YXRpYyBmb3JSb290KCkge1xyXG4gICAgcmV0dXJuIHtcclxuICAgICAgbmdNb2R1bGU6IENydWRUYWJsZU1vZHVsZSxcclxuICAgICAgcHJvdmlkZXJzOiBbQ3J1ZEdyaWRIZWxwZXJdXHJcbiAgICB9O1xyXG4gIH1cclxufVxyXG4iXX0=