import { DxcLabelModule } from './../dxc-label/dxc-label.module';
import { DxcInputTextModule } from './../dxc-text-input/dxc-input-text.module';
import { DxcSelectModule } from './../dxc-select/select-module';
import { DxcLookupModule } from './../dxc-lookup/dxc-lookup.module';
import { DxcDateModule } from './../dxc-date/dxc-date.module';
import { DxcTextareaModule } from './../dxc-textarea/dxc-textarea.module';
import { DxcCheckboxModule } from './../dxc-checkbox/dxc-checkbox.module';
import { DxcPageErrorsModule } from './../dxc-page-errors/dxc-page-errors.module';
import { DxcButtonModule } from './../dxc-button/dxc-button.module';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DxcCrudTableComponent } from './dxc-crud-table.component';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { CrudGridHelper } from './../helpers/crud-grid/crud-grid-helper';
import { DxcDialogModule } from './../dxc-dialog/dxc-dialog.module';
import { DxcSubHeadingModule } from './../dxc-sub-heading/dxc-sub-heading.module';
import { MatTableModule } from '@angular/material/table';
import { MatPaginatorModule } from '@angular/material/paginator';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatDialogModule } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatGridListModule } from '@angular/material/grid-list';
import { MatSortModule } from '@angular/material/sort';
import { MatCardModule } from '@angular/material/card';
import { MatTooltipModule } from '@angular/material/tooltip';
import { FormatterPipe } from './data-formatter/formatter.pipe';
// import { MatDatepickerModule } from '@angular/material/datepicker';
// import { MatNativeDateModule } from '@angular/material/core';
export class DxcCrudTableModule {
    static forRoot() {
        return {
            ngModule: DxcCrudTableModule,
            providers: [CrudGridHelper]
        };
    }
}
DxcCrudTableModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DxcCrudTableComponent, FormatterPipe],
                imports: [
                    CommonModule, MatTableModule, MatPaginatorModule, MatFormFieldModule, MatInputModule, MatDialogModule,
                    MatButtonModule, MatIconModule,
                    MatGridListModule, MatSortModule, MatCardModule, MatTooltipModule,
                    //MatDatepickerModule, MatNativeDateModule,
                    FormsModule,
                    ReactiveFormsModule,
                    DxcButtonModule,
                    DxcInputTextModule,
                    DxcSelectModule,
                    DxcDateModule,
                    DxcTextareaModule,
                    DxcLabelModule,
                    DxcLookupModule,
                    DxcCheckboxModule,
                    DxcDialogModule,
                    DxcDialogModule,
                    DxcSubHeadingModule,
                    DxcPageErrorsModule
                ],
                exports: [DxcCrudTableComponent]
            },] }
];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWNydWQtdGFibGUubW9kdWxlLmpzIiwic291cmNlUm9vdCI6IkM6L1Byb2plY3QvQXNzdXJlQ2xhaW1zRGV2L0Fzc3VyZUNsYWltc0Rldi9uZ3gtYXNzdXJlYXBwL2hhbHN0YWNrLWFuZ3VsYXItbWFzdGVyL3Byb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy8iLCJzb3VyY2VzIjpbImxpYi9keGMtY3J1ZC10YWJsZS9keGMtY3J1ZC10YWJsZS5tb2R1bGUudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUFFLGNBQWMsRUFBRSxNQUFNLGlDQUFpQyxDQUFDO0FBQ2pFLE9BQU8sRUFBRSxrQkFBa0IsRUFBRSxNQUFNLDJDQUEyQyxDQUFDO0FBQy9FLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSwrQkFBK0IsQ0FBQztBQUNoRSxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sbUNBQW1DLENBQUM7QUFDcEUsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLCtCQUErQixDQUFDO0FBQzlELE9BQU8sRUFBRSxpQkFBaUIsRUFBRSxNQUFNLHVDQUF1QyxDQUFDO0FBQzFFLE9BQU8sRUFBRSxpQkFBaUIsRUFBRSxNQUFNLHVDQUF1QyxDQUFDO0FBQzFFLE9BQU8sRUFBRSxtQkFBbUIsRUFBRSxNQUFNLDZDQUE2QyxDQUFDO0FBQ2xGLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxtQ0FBbUMsQ0FBQztBQUNwRSxPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQ3pDLE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSxpQkFBaUIsQ0FBQztBQUMvQyxPQUFPLEVBQUUscUJBQXFCLEVBQUUsTUFBTSw0QkFBNEIsQ0FBQztBQUNuRSxPQUFPLEVBQUUsV0FBVyxFQUFFLG1CQUFtQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDbEUsT0FBTyxFQUFFLGNBQWMsRUFBRSxNQUFNLHlDQUF5QyxDQUFDO0FBQ3pFLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxtQ0FBbUMsQ0FBQztBQUNwRSxPQUFPLEVBQUUsbUJBQW1CLEVBQUMsTUFBTyw2Q0FBNkMsQ0FBQTtBQUNqRixPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0seUJBQXlCLENBQUM7QUFDekQsT0FBTyxFQUFFLGtCQUFrQixFQUFFLE1BQU0sNkJBQTZCLENBQUM7QUFDakUsT0FBTyxFQUFFLGtCQUFrQixFQUFFLE1BQU0sOEJBQThCLENBQUM7QUFDbEUsT0FBTyxFQUFFLGNBQWMsRUFBRSxNQUFNLHlCQUF5QixDQUFDO0FBQ3pELE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSwwQkFBMEIsQ0FBQztBQUMzRCxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sMEJBQTBCLENBQUM7QUFDM0QsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLHdCQUF3QixDQUFDO0FBQ3ZELE9BQU8sRUFBRSxpQkFBaUIsRUFBRSxNQUFNLDZCQUE2QixDQUFDO0FBQ2hFLE9BQU8sRUFBRSxhQUFhLEVBQUUsTUFBTSx3QkFBd0IsQ0FBQztBQUN2RCxPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0sd0JBQXdCLENBQUM7QUFDdkQsT0FBTyxFQUFFLGdCQUFnQixFQUFFLE1BQU0sMkJBQTJCLENBQUM7QUFDN0QsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLGlDQUFpQyxDQUFDO0FBQ2hFLHNFQUFzRTtBQUN0RSxnRUFBZ0U7QUEwQmhFLE1BQU0sT0FBTyxrQkFBa0I7SUFDN0IsTUFBTSxDQUFDLE9BQU87UUFDWixPQUFPO1lBQ0wsUUFBUSxFQUFFLGtCQUFrQjtZQUM1QixTQUFTLEVBQUUsQ0FBQyxjQUFjLENBQUM7U0FDNUIsQ0FBQztJQUNKLENBQUM7OztZQTlCRixRQUFRLFNBQUM7Z0JBQ1IsWUFBWSxFQUFFLENBQUMscUJBQXFCLEVBQUUsYUFBYSxDQUFDO2dCQUNwRCxPQUFPLEVBQUU7b0JBQ1AsWUFBWSxFQUFFLGNBQWMsRUFBRSxrQkFBa0IsRUFBRSxrQkFBa0IsRUFBRSxjQUFjLEVBQUUsZUFBZTtvQkFDckcsZUFBZSxFQUFFLGFBQWE7b0JBQzlCLGlCQUFpQixFQUFFLGFBQWEsRUFBRSxhQUFhLEVBQUUsZ0JBQWdCO29CQUNqRSwyQ0FBMkM7b0JBQzNDLFdBQVc7b0JBQ1gsbUJBQW1CO29CQUNuQixlQUFlO29CQUNmLGtCQUFrQjtvQkFDbEIsZUFBZTtvQkFDZixhQUFhO29CQUNiLGlCQUFpQjtvQkFDakIsY0FBYztvQkFDZCxlQUFlO29CQUNmLGlCQUFpQjtvQkFDakIsZUFBZTtvQkFDZixlQUFlO29CQUNmLG1CQUFtQjtvQkFDbkIsbUJBQW1CO2lCQUNwQjtnQkFDRCxPQUFPLEVBQUUsQ0FBQyxxQkFBcUIsQ0FBQzthQUNqQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IER4Y0xhYmVsTW9kdWxlIH0gZnJvbSAnLi8uLi9keGMtbGFiZWwvZHhjLWxhYmVsLm1vZHVsZSc7XHJcbmltcG9ydCB7IER4Y0lucHV0VGV4dE1vZHVsZSB9IGZyb20gJy4vLi4vZHhjLXRleHQtaW5wdXQvZHhjLWlucHV0LXRleHQubW9kdWxlJztcclxuaW1wb3J0IHsgRHhjU2VsZWN0TW9kdWxlIH0gZnJvbSAnLi8uLi9keGMtc2VsZWN0L3NlbGVjdC1tb2R1bGUnO1xyXG5pbXBvcnQgeyBEeGNMb29rdXBNb2R1bGUgfSBmcm9tICcuLy4uL2R4Yy1sb29rdXAvZHhjLWxvb2t1cC5tb2R1bGUnO1xyXG5pbXBvcnQgeyBEeGNEYXRlTW9kdWxlIH0gZnJvbSAnLi8uLi9keGMtZGF0ZS9keGMtZGF0ZS5tb2R1bGUnO1xyXG5pbXBvcnQgeyBEeGNUZXh0YXJlYU1vZHVsZSB9IGZyb20gJy4vLi4vZHhjLXRleHRhcmVhL2R4Yy10ZXh0YXJlYS5tb2R1bGUnO1xyXG5pbXBvcnQgeyBEeGNDaGVja2JveE1vZHVsZSB9IGZyb20gJy4vLi4vZHhjLWNoZWNrYm94L2R4Yy1jaGVja2JveC5tb2R1bGUnO1xyXG5pbXBvcnQgeyBEeGNQYWdlRXJyb3JzTW9kdWxlIH0gZnJvbSAnLi8uLi9keGMtcGFnZS1lcnJvcnMvZHhjLXBhZ2UtZXJyb3JzLm1vZHVsZSc7XHJcbmltcG9ydCB7IER4Y0J1dHRvbk1vZHVsZSB9IGZyb20gJy4vLi4vZHhjLWJ1dHRvbi9keGMtYnV0dG9uLm1vZHVsZSc7XHJcbmltcG9ydCB7IE5nTW9kdWxlIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IENvbW1vbk1vZHVsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbic7XHJcbmltcG9ydCB7IER4Y0NydWRUYWJsZUNvbXBvbmVudCB9IGZyb20gJy4vZHhjLWNydWQtdGFibGUuY29tcG9uZW50JztcclxuaW1wb3J0IHsgRm9ybXNNb2R1bGUsIFJlYWN0aXZlRm9ybXNNb2R1bGUgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcbmltcG9ydCB7IENydWRHcmlkSGVscGVyIH0gZnJvbSAnLi8uLi9oZWxwZXJzL2NydWQtZ3JpZC9jcnVkLWdyaWQtaGVscGVyJztcclxuaW1wb3J0IHsgRHhjRGlhbG9nTW9kdWxlIH0gZnJvbSAnLi8uLi9keGMtZGlhbG9nL2R4Yy1kaWFsb2cubW9kdWxlJztcclxuaW1wb3J0IHsgRHhjU3ViSGVhZGluZ01vZHVsZX0gZnJvbSAgJy4vLi4vZHhjLXN1Yi1oZWFkaW5nL2R4Yy1zdWItaGVhZGluZy5tb2R1bGUnXHJcbmltcG9ydCB7IE1hdFRhYmxlTW9kdWxlIH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwvdGFibGUnO1xyXG5pbXBvcnQgeyBNYXRQYWdpbmF0b3JNb2R1bGUgfSBmcm9tICdAYW5ndWxhci9tYXRlcmlhbC9wYWdpbmF0b3InO1xyXG5pbXBvcnQgeyBNYXRGb3JtRmllbGRNb2R1bGUgfSBmcm9tICdAYW5ndWxhci9tYXRlcmlhbC9mb3JtLWZpZWxkJztcclxuaW1wb3J0IHsgTWF0SW5wdXRNb2R1bGUgfSBmcm9tICdAYW5ndWxhci9tYXRlcmlhbC9pbnB1dCc7XHJcbmltcG9ydCB7IE1hdERpYWxvZ01vZHVsZSB9IGZyb20gJ0Bhbmd1bGFyL21hdGVyaWFsL2RpYWxvZyc7XHJcbmltcG9ydCB7IE1hdEJ1dHRvbk1vZHVsZSB9IGZyb20gJ0Bhbmd1bGFyL21hdGVyaWFsL2J1dHRvbic7XHJcbmltcG9ydCB7IE1hdEljb25Nb2R1bGUgfSBmcm9tICdAYW5ndWxhci9tYXRlcmlhbC9pY29uJztcclxuaW1wb3J0IHsgTWF0R3JpZExpc3RNb2R1bGUgfSBmcm9tICdAYW5ndWxhci9tYXRlcmlhbC9ncmlkLWxpc3QnO1xyXG5pbXBvcnQgeyBNYXRTb3J0TW9kdWxlIH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwvc29ydCc7XHJcbmltcG9ydCB7IE1hdENhcmRNb2R1bGUgfSBmcm9tICdAYW5ndWxhci9tYXRlcmlhbC9jYXJkJztcclxuaW1wb3J0IHsgTWF0VG9vbHRpcE1vZHVsZSB9IGZyb20gJ0Bhbmd1bGFyL21hdGVyaWFsL3Rvb2x0aXAnO1xyXG5pbXBvcnQgeyBGb3JtYXR0ZXJQaXBlIH0gZnJvbSAnLi9kYXRhLWZvcm1hdHRlci9mb3JtYXR0ZXIucGlwZSc7XHJcbi8vIGltcG9ydCB7IE1hdERhdGVwaWNrZXJNb2R1bGUgfSBmcm9tICdAYW5ndWxhci9tYXRlcmlhbC9kYXRlcGlja2VyJztcclxuLy8gaW1wb3J0IHsgTWF0TmF0aXZlRGF0ZU1vZHVsZSB9IGZyb20gJ0Bhbmd1bGFyL21hdGVyaWFsL2NvcmUnO1xyXG5cclxuQE5nTW9kdWxlKHtcclxuICBkZWNsYXJhdGlvbnM6IFtEeGNDcnVkVGFibGVDb21wb25lbnQsIEZvcm1hdHRlclBpcGVdLFxyXG4gIGltcG9ydHM6IFtcclxuICAgIENvbW1vbk1vZHVsZSwgTWF0VGFibGVNb2R1bGUsIE1hdFBhZ2luYXRvck1vZHVsZSwgTWF0Rm9ybUZpZWxkTW9kdWxlLCBNYXRJbnB1dE1vZHVsZSwgTWF0RGlhbG9nTW9kdWxlLFxyXG4gICAgTWF0QnV0dG9uTW9kdWxlLCBNYXRJY29uTW9kdWxlLFxyXG4gICAgTWF0R3JpZExpc3RNb2R1bGUsIE1hdFNvcnRNb2R1bGUsIE1hdENhcmRNb2R1bGUsIE1hdFRvb2x0aXBNb2R1bGUsIFxyXG4gICAgLy9NYXREYXRlcGlja2VyTW9kdWxlLCBNYXROYXRpdmVEYXRlTW9kdWxlLFxyXG4gICAgRm9ybXNNb2R1bGUsXHJcbiAgICBSZWFjdGl2ZUZvcm1zTW9kdWxlLFxyXG4gICAgRHhjQnV0dG9uTW9kdWxlLFxyXG4gICAgRHhjSW5wdXRUZXh0TW9kdWxlLFxyXG4gICAgRHhjU2VsZWN0TW9kdWxlLFxyXG4gICAgRHhjRGF0ZU1vZHVsZSxcclxuICAgIER4Y1RleHRhcmVhTW9kdWxlLFxyXG4gICAgRHhjTGFiZWxNb2R1bGUsXHJcbiAgICBEeGNMb29rdXBNb2R1bGUsXHJcbiAgICBEeGNDaGVja2JveE1vZHVsZSxcclxuICAgIER4Y0RpYWxvZ01vZHVsZSxcclxuICAgIER4Y0RpYWxvZ01vZHVsZSxcclxuICAgIER4Y1N1YkhlYWRpbmdNb2R1bGUsXHJcbiAgICBEeGNQYWdlRXJyb3JzTW9kdWxlXHJcbiAgXSxcclxuICBleHBvcnRzOiBbRHhjQ3J1ZFRhYmxlQ29tcG9uZW50XVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjQ3J1ZFRhYmxlTW9kdWxlIHtcclxuICBzdGF0aWMgZm9yUm9vdCgpIHtcclxuICAgIHJldHVybiB7XHJcbiAgICAgIG5nTW9kdWxlOiBEeGNDcnVkVGFibGVNb2R1bGUsXHJcbiAgICAgIHByb3ZpZGVyczogW0NydWRHcmlkSGVscGVyXVxyXG4gICAgfTtcclxuICB9XHJcbn1cclxuIl19