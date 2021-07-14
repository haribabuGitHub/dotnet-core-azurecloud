import { DxcButtonModule } from './../dxc-button/dxc-button.module';
import { DxcLabelModule } from './../dxc-label/dxc-label.module';
import { DxcPageErrorsModule } from './../dxc-page-errors/dxc-page-errors.module';
import { DxcDialogModule } from './../dxc-dialog/dxc-dialog.module';
import { DxcInputTextModule } from './../dxc-text-input/dxc-input-text.module';
import { ReactiveFormsModule } from '@angular/forms';
import { MatIconModule } from '@angular/material/icon';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DxcActivationcodeComponent } from './dxc-activation-code.component';
export class DxcActivationCodeModule {
    static forRoot() {
        return {
            ngModule: DxcActivationCodeModule
        };
    }
}
DxcActivationCodeModule.decorators = [
    { type: NgModule, args: [{
                imports: [
                    CommonModule,
                    ReactiveFormsModule,
                    DxcInputTextModule,
                    DxcLabelModule, DxcButtonModule,
                    DxcDialogModule, DxcPageErrorsModule,
                    MatIconModule
                ],
                declarations: [DxcActivationcodeComponent],
                exports: [DxcActivationcodeComponent]
            },] }
];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWFjdGl2YXRpb24tY29kZS5tb2R1bGUuanMiLCJzb3VyY2VSb290IjoiQzovUHJvamVjdC9Bc3N1cmVDbGFpbXNEZXYvQXNzdXJlQ2xhaW1zRGV2L25neC1hc3N1cmVhcHAvaGFsc3RhY2stYW5ndWxhci1tYXN0ZXIvcHJvamVjdHMvZHhjLW5neC1jZGsvc3JjLyIsInNvdXJjZXMiOlsibGliL2R4Yy1hY3RpdmF0aW9uLWNvZGUvZHhjLWFjdGl2YXRpb24tY29kZS5tb2R1bGUudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLG1DQUFtQyxDQUFDO0FBQ3BFLE9BQU8sRUFBRSxjQUFjLEVBQUUsTUFBTSxpQ0FBaUMsQ0FBQztBQUNqRSxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSw2Q0FBNkMsQ0FBQztBQUNsRixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sbUNBQW1DLENBQUM7QUFDcEUsT0FBTyxFQUFFLGtCQUFrQixFQUFFLE1BQU0sMkNBQTJDLENBQUM7QUFDL0UsT0FBTyxFQUFFLG1CQUFtQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDckQsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLHdCQUF3QixDQUFDO0FBQ3ZELE9BQU8sRUFBRSxRQUFRLEVBQXVCLE1BQU0sZUFBZSxDQUFDO0FBQzlELE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSxpQkFBaUIsQ0FBQztBQUMvQyxPQUFPLEVBQUUsMEJBQTBCLEVBQUUsTUFBTSxpQ0FBaUMsQ0FBQztBQWM3RSxNQUFNLE9BQU8sdUJBQXVCO0lBQ2xDLE1BQU0sQ0FBQyxPQUFPO1FBQ1osT0FBTztZQUNMLFFBQVEsRUFBRSx1QkFBdUI7U0FDbEMsQ0FBQztJQUNKLENBQUM7OztZQWpCRixRQUFRLFNBQUM7Z0JBQ1IsT0FBTyxFQUFFO29CQUNQLFlBQVk7b0JBQ1osbUJBQW1CO29CQUNuQixrQkFBa0I7b0JBQ2xCLGNBQWMsRUFBRSxlQUFlO29CQUMvQixlQUFlLEVBQUUsbUJBQW1CO29CQUNwQyxhQUFhO2lCQUNkO2dCQUNELFlBQVksRUFBRSxDQUFDLDBCQUEwQixDQUFDO2dCQUMxQyxPQUFPLEVBQUUsQ0FBQywwQkFBMEIsQ0FBQzthQUN0QyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IER4Y0J1dHRvbk1vZHVsZSB9IGZyb20gJy4vLi4vZHhjLWJ1dHRvbi9keGMtYnV0dG9uLm1vZHVsZSc7XHJcbmltcG9ydCB7IER4Y0xhYmVsTW9kdWxlIH0gZnJvbSAnLi8uLi9keGMtbGFiZWwvZHhjLWxhYmVsLm1vZHVsZSc7XHJcbmltcG9ydCB7IER4Y1BhZ2VFcnJvcnNNb2R1bGUgfSBmcm9tICcuLy4uL2R4Yy1wYWdlLWVycm9ycy9keGMtcGFnZS1lcnJvcnMubW9kdWxlJztcclxuaW1wb3J0IHsgRHhjRGlhbG9nTW9kdWxlIH0gZnJvbSAnLi8uLi9keGMtZGlhbG9nL2R4Yy1kaWFsb2cubW9kdWxlJztcclxuaW1wb3J0IHsgRHhjSW5wdXRUZXh0TW9kdWxlIH0gZnJvbSAnLi8uLi9keGMtdGV4dC1pbnB1dC9keGMtaW5wdXQtdGV4dC5tb2R1bGUnO1xyXG5pbXBvcnQgeyBSZWFjdGl2ZUZvcm1zTW9kdWxlIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBNYXRJY29uTW9kdWxlIH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwvaWNvbic7XHJcbmltcG9ydCB7IE5nTW9kdWxlLCBNb2R1bGVXaXRoUHJvdmlkZXJzIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IENvbW1vbk1vZHVsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbic7XHJcbmltcG9ydCB7IER4Y0FjdGl2YXRpb25jb2RlQ29tcG9uZW50IH0gZnJvbSAnLi9keGMtYWN0aXZhdGlvbi1jb2RlLmNvbXBvbmVudCc7XHJcblxyXG5ATmdNb2R1bGUoe1xyXG4gIGltcG9ydHM6IFtcclxuICAgIENvbW1vbk1vZHVsZSxcclxuICAgIFJlYWN0aXZlRm9ybXNNb2R1bGUsXHJcbiAgICBEeGNJbnB1dFRleHRNb2R1bGUsXHJcbiAgICBEeGNMYWJlbE1vZHVsZSwgRHhjQnV0dG9uTW9kdWxlLFxyXG4gICAgRHhjRGlhbG9nTW9kdWxlLCBEeGNQYWdlRXJyb3JzTW9kdWxlLFxyXG4gICAgTWF0SWNvbk1vZHVsZVxyXG4gIF0sXHJcbiAgZGVjbGFyYXRpb25zOiBbRHhjQWN0aXZhdGlvbmNvZGVDb21wb25lbnRdLFxyXG4gIGV4cG9ydHM6IFtEeGNBY3RpdmF0aW9uY29kZUNvbXBvbmVudF1cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y0FjdGl2YXRpb25Db2RlTW9kdWxlIHtcclxuICBzdGF0aWMgZm9yUm9vdCgpIHtcclxuICAgIHJldHVybiB7XHJcbiAgICAgIG5nTW9kdWxlOiBEeGNBY3RpdmF0aW9uQ29kZU1vZHVsZVxyXG4gICAgfTtcclxuICB9XHJcbiB9XHJcbiJdfQ==