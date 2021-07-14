import { DxcDialogModule } from './../dxc-dialog/dxc-dialog.module';
import { DxcLabelModule } from './../dxc-label/dxc-label.module';
import { DxcInputTextModule } from './../dxc-text-input/dxc-input-text.module';
import { DxcSelectModule } from './../dxc-select/select-module';
import { DxcCheckboxModule } from './../dxc-checkbox/dxc-checkbox.module';
import { DxcTreeModule } from '../dxc-tree/dxc-tree.module';
import { DxcButtonModule } from './../dxc-button/dxc-button.module';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTabsModule } from '@angular/material/tabs';
import { MatAutocompleteModule } from '@angular/material/autocomplete';
import { MatOptionModule } from '@angular/material/core';
import { MatChipsModule } from '@angular/material/chips';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatTooltipModule } from '@angular/material/tooltip';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { DxcGridModule } from '../dxc-grid/dxc-grid.module';
import { CellrenderComponent } from '../dxc-grid/cellrender/cellrender.component';
import { SimplecellclickComponent } from '../dxc-grid/simplecellclickrenderer/simplecellclick.component';
import { LookupService } from './../services/lookup/lookup.service';
import { DxcBaselookupComponent } from './baselookup/dxc-baselookup.component';
import { DxcCodeLookupComponent } from './codelookup/dxc-codelookup.component';
import { DxcCrudLookupComponent } from './crudlookup/dxc-crudlookup.component';
import { DxcUserLookupComponent } from './userlookup/dxc-userlookup.component';
import { DxcOrghlookupComponent } from './orghlookup/dxc-orghlookup.component';
import { DxcOrghlookupSearchComponent } from './orghlookup/orghlookup-search/dxc-orghlookup-search.component';
export class DxcLookupModule {
    static forRoot() {
        return {
            ngModule: DxcLookupModule
        };
    }
}
DxcLookupModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DxcBaselookupComponent, DxcCodeLookupComponent, DxcCrudLookupComponent, DxcUserLookupComponent, DxcOrghlookupComponent, DxcOrghlookupSearchComponent],
                imports: [
                    CommonModule,
                    FormsModule,
                    ReactiveFormsModule,
                    MatAutocompleteModule,
                    MatOptionModule,
                    MatChipsModule,
                    MatIconModule,
                    MatFormFieldModule,
                    DxcGridModule,
                    MatTabsModule,
                    DxcDialogModule,
                    DxcButtonModule,
                    DxcTreeModule,
                    DxcDialogModule,
                    DxcCheckboxModule,
                    DxcSelectModule,
                    DxcInputTextModule,
                    DxcLabelModule,
                    MatTabsModule,
                    MatSidenavModule,
                    MatTooltipModule
                ],
                exports: [DxcCodeLookupComponent, DxcCrudLookupComponent, DxcUserLookupComponent, DxcOrghlookupComponent],
                providers: [LookupService],
                entryComponents: [
                    CellrenderComponent,
                    SimplecellclickComponent
                ]
            },] }
];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWxvb2t1cC5tb2R1bGUuanMiLCJzb3VyY2VSb290IjoiQzovUHJvamVjdC9Bc3N1cmVDbGFpbXNEZXYvQXNzdXJlQ2xhaW1zRGV2L25neC1hc3N1cmVhcHAvaGFsc3RhY2stYW5ndWxhci1tYXN0ZXIvcHJvamVjdHMvZHhjLW5neC1jZGsvc3JjLyIsInNvdXJjZXMiOlsibGliL2R4Yy1sb29rdXAvZHhjLWxvb2t1cC5tb2R1bGUudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLG1DQUFtQyxDQUFDO0FBQ3BFLE9BQU8sRUFBRSxjQUFjLEVBQUUsTUFBTSxpQ0FBaUMsQ0FBQztBQUNqRSxPQUFPLEVBQUUsa0JBQWtCLEVBQUUsTUFBTSwyQ0FBMkMsQ0FBQztBQUMvRSxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sK0JBQStCLENBQUM7QUFDaEUsT0FBTyxFQUFFLGlCQUFpQixFQUFFLE1BQU0sdUNBQXVDLENBQUM7QUFDMUUsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLDZCQUE2QixDQUFDO0FBQzVELE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxtQ0FBbUMsQ0FBQztBQUNwRSxPQUFPLEVBQUUsUUFBUSxFQUF1QixNQUFNLGVBQWUsQ0FBQztBQUM5RCxPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0saUJBQWlCLENBQUM7QUFDL0MsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLHdCQUF3QixDQUFDO0FBQ3ZELE9BQU8sRUFBRSxxQkFBcUIsRUFBRSxNQUFNLGdDQUFnQyxDQUFDO0FBQ3ZFLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSx3QkFBd0IsQ0FBQztBQUN6RCxPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0seUJBQXlCLENBQUM7QUFDekQsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLHdCQUF3QixDQUFDO0FBQ3ZELE9BQU8sRUFBRSxrQkFBa0IsRUFBRSxNQUFNLDhCQUE4QixDQUFDO0FBQ2xFLE9BQU8sRUFBRSxnQkFBZ0IsRUFBRSxNQUFNLDJCQUEyQixDQUFDO0FBQzdELE9BQU8sRUFBRSxnQkFBZ0IsRUFBRSxNQUFNLDJCQUEyQixDQUFDO0FBQzdELE9BQU8sRUFBRSxXQUFXLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUNsRSxPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0sNkJBQTZCLENBQUM7QUFDNUQsT0FBTyxFQUFFLG1CQUFtQixFQUFFLE1BQU0sNkNBQTZDLENBQUM7QUFDbEYsT0FBTyxFQUFFLHdCQUF3QixFQUFFLE1BQU0sK0RBQStELENBQUM7QUFDekcsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLHFDQUFxQyxDQUFDO0FBQ3BFLE9BQU8sRUFBRSxzQkFBc0IsRUFBRSxNQUFNLHVDQUF1QyxDQUFDO0FBQy9FLE9BQU8sRUFBRSxzQkFBc0IsRUFBRSxNQUFNLHVDQUF1QyxDQUFDO0FBQy9FLE9BQU8sRUFBRSxzQkFBc0IsRUFBRSxNQUFNLHVDQUF1QyxDQUFDO0FBQy9FLE9BQU8sRUFBRSxzQkFBc0IsRUFBRSxNQUFNLHVDQUF1QyxDQUFDO0FBQy9FLE9BQU8sRUFBRSxzQkFBc0IsRUFBRSxNQUFNLHVDQUF1QyxDQUFDO0FBQy9FLE9BQU8sRUFBRSw0QkFBNEIsRUFBRSxNQUFNLGdFQUFnRSxDQUFDO0FBa0M5RyxNQUFNLE9BQU8sZUFBZTtJQUMxQixNQUFNLENBQUMsT0FBTztRQUNaLE9BQU87WUFDTCxRQUFRLEVBQUUsZUFBZTtTQUMxQixDQUFDO0lBQ0osQ0FBQzs7O1lBckNGLFFBQVEsU0FBQztnQkFDUixZQUFZLEVBQUUsQ0FBQyxzQkFBc0IsRUFBRSxzQkFBc0IsRUFBRSxzQkFBc0IsRUFBRSxzQkFBc0IsRUFBRSxzQkFBc0IsRUFBRSw0QkFBNEIsQ0FBQztnQkFDcEssT0FBTyxFQUFFO29CQUNQLFlBQVk7b0JBQ1osV0FBVztvQkFDWCxtQkFBbUI7b0JBQ25CLHFCQUFxQjtvQkFDckIsZUFBZTtvQkFDZixjQUFjO29CQUNkLGFBQWE7b0JBQ2Isa0JBQWtCO29CQUNsQixhQUFhO29CQUNiLGFBQWE7b0JBQ2IsZUFBZTtvQkFDZixlQUFlO29CQUNmLGFBQWE7b0JBQ2IsZUFBZTtvQkFDZixpQkFBaUI7b0JBQ2pCLGVBQWU7b0JBQ2Ysa0JBQWtCO29CQUNsQixjQUFjO29CQUNkLGFBQWE7b0JBQ2IsZ0JBQWdCO29CQUNoQixnQkFBZ0I7aUJBQ2pCO2dCQUNELE9BQU8sRUFBRSxDQUFDLHNCQUFzQixFQUFFLHNCQUFzQixFQUFFLHNCQUFzQixFQUFFLHNCQUFzQixDQUFDO2dCQUN6RyxTQUFTLEVBQUUsQ0FBQyxhQUFhLENBQUM7Z0JBQzFCLGVBQWUsRUFBRTtvQkFDZixtQkFBbUI7b0JBQ25CLHdCQUF3QjtpQkFDekI7YUFDRiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IER4Y0RpYWxvZ01vZHVsZSB9IGZyb20gJy4vLi4vZHhjLWRpYWxvZy9keGMtZGlhbG9nLm1vZHVsZSc7XHJcbmltcG9ydCB7IER4Y0xhYmVsTW9kdWxlIH0gZnJvbSAnLi8uLi9keGMtbGFiZWwvZHhjLWxhYmVsLm1vZHVsZSc7XHJcbmltcG9ydCB7IER4Y0lucHV0VGV4dE1vZHVsZSB9IGZyb20gJy4vLi4vZHhjLXRleHQtaW5wdXQvZHhjLWlucHV0LXRleHQubW9kdWxlJztcclxuaW1wb3J0IHsgRHhjU2VsZWN0TW9kdWxlIH0gZnJvbSAnLi8uLi9keGMtc2VsZWN0L3NlbGVjdC1tb2R1bGUnO1xyXG5pbXBvcnQgeyBEeGNDaGVja2JveE1vZHVsZSB9IGZyb20gJy4vLi4vZHhjLWNoZWNrYm94L2R4Yy1jaGVja2JveC5tb2R1bGUnO1xyXG5pbXBvcnQgeyBEeGNUcmVlTW9kdWxlIH0gZnJvbSAnLi4vZHhjLXRyZWUvZHhjLXRyZWUubW9kdWxlJztcclxuaW1wb3J0IHsgRHhjQnV0dG9uTW9kdWxlIH0gZnJvbSAnLi8uLi9keGMtYnV0dG9uL2R4Yy1idXR0b24ubW9kdWxlJztcclxuaW1wb3J0IHsgTmdNb2R1bGUsIE1vZHVsZVdpdGhQcm92aWRlcnMgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgQ29tbW9uTW9kdWxlIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uJztcclxuaW1wb3J0IHsgTWF0VGFic01vZHVsZSB9IGZyb20gJ0Bhbmd1bGFyL21hdGVyaWFsL3RhYnMnO1xyXG5pbXBvcnQgeyBNYXRBdXRvY29tcGxldGVNb2R1bGUgfSBmcm9tICdAYW5ndWxhci9tYXRlcmlhbC9hdXRvY29tcGxldGUnO1xyXG5pbXBvcnQgeyBNYXRPcHRpb25Nb2R1bGUgfSBmcm9tICdAYW5ndWxhci9tYXRlcmlhbC9jb3JlJztcclxuaW1wb3J0IHsgTWF0Q2hpcHNNb2R1bGUgfSBmcm9tICdAYW5ndWxhci9tYXRlcmlhbC9jaGlwcyc7XHJcbmltcG9ydCB7IE1hdEljb25Nb2R1bGUgfSBmcm9tICdAYW5ndWxhci9tYXRlcmlhbC9pY29uJztcclxuaW1wb3J0IHsgTWF0Rm9ybUZpZWxkTW9kdWxlIH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwvZm9ybS1maWVsZCc7XHJcbmltcG9ydCB7IE1hdFNpZGVuYXZNb2R1bGUgfSBmcm9tICdAYW5ndWxhci9tYXRlcmlhbC9zaWRlbmF2JztcclxuaW1wb3J0IHsgTWF0VG9vbHRpcE1vZHVsZSB9IGZyb20gJ0Bhbmd1bGFyL21hdGVyaWFsL3Rvb2x0aXAnO1xyXG5pbXBvcnQgeyBGb3Jtc01vZHVsZSwgUmVhY3RpdmVGb3Jtc01vZHVsZSB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgRHhjR3JpZE1vZHVsZSB9IGZyb20gJy4uL2R4Yy1ncmlkL2R4Yy1ncmlkLm1vZHVsZSc7XHJcbmltcG9ydCB7IENlbGxyZW5kZXJDb21wb25lbnQgfSBmcm9tICcuLi9keGMtZ3JpZC9jZWxscmVuZGVyL2NlbGxyZW5kZXIuY29tcG9uZW50JztcclxuaW1wb3J0IHsgU2ltcGxlY2VsbGNsaWNrQ29tcG9uZW50IH0gZnJvbSAnLi4vZHhjLWdyaWQvc2ltcGxlY2VsbGNsaWNrcmVuZGVyZXIvc2ltcGxlY2VsbGNsaWNrLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IExvb2t1cFNlcnZpY2UgfSBmcm9tICcuLy4uL3NlcnZpY2VzL2xvb2t1cC9sb29rdXAuc2VydmljZSc7XHJcbmltcG9ydCB7IER4Y0Jhc2Vsb29rdXBDb21wb25lbnQgfSBmcm9tICcuL2Jhc2Vsb29rdXAvZHhjLWJhc2Vsb29rdXAuY29tcG9uZW50JztcclxuaW1wb3J0IHsgRHhjQ29kZUxvb2t1cENvbXBvbmVudCB9IGZyb20gJy4vY29kZWxvb2t1cC9keGMtY29kZWxvb2t1cC5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBEeGNDcnVkTG9va3VwQ29tcG9uZW50IH0gZnJvbSAnLi9jcnVkbG9va3VwL2R4Yy1jcnVkbG9va3VwLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IER4Y1VzZXJMb29rdXBDb21wb25lbnQgfSBmcm9tICcuL3VzZXJsb29rdXAvZHhjLXVzZXJsb29rdXAuY29tcG9uZW50JztcclxuaW1wb3J0IHsgRHhjT3JnaGxvb2t1cENvbXBvbmVudCB9IGZyb20gJy4vb3JnaGxvb2t1cC9keGMtb3JnaGxvb2t1cC5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBEeGNPcmdobG9va3VwU2VhcmNoQ29tcG9uZW50IH0gZnJvbSAnLi9vcmdobG9va3VwL29yZ2hsb29rdXAtc2VhcmNoL2R4Yy1vcmdobG9va3VwLXNlYXJjaC5jb21wb25lbnQnO1xyXG5cclxuQE5nTW9kdWxlKHtcclxuICBkZWNsYXJhdGlvbnM6IFtEeGNCYXNlbG9va3VwQ29tcG9uZW50LCBEeGNDb2RlTG9va3VwQ29tcG9uZW50LCBEeGNDcnVkTG9va3VwQ29tcG9uZW50LCBEeGNVc2VyTG9va3VwQ29tcG9uZW50LCBEeGNPcmdobG9va3VwQ29tcG9uZW50LCBEeGNPcmdobG9va3VwU2VhcmNoQ29tcG9uZW50XSxcclxuICBpbXBvcnRzOiBbXHJcbiAgICBDb21tb25Nb2R1bGUsXHJcbiAgICBGb3Jtc01vZHVsZSxcclxuICAgIFJlYWN0aXZlRm9ybXNNb2R1bGUsXHJcbiAgICBNYXRBdXRvY29tcGxldGVNb2R1bGUsXHJcbiAgICBNYXRPcHRpb25Nb2R1bGUsXHJcbiAgICBNYXRDaGlwc01vZHVsZSxcclxuICAgIE1hdEljb25Nb2R1bGUsXHJcbiAgICBNYXRGb3JtRmllbGRNb2R1bGUsXHJcbiAgICBEeGNHcmlkTW9kdWxlLFxyXG4gICAgTWF0VGFic01vZHVsZSxcclxuICAgIER4Y0RpYWxvZ01vZHVsZSxcclxuICAgIER4Y0J1dHRvbk1vZHVsZSxcclxuICAgIER4Y1RyZWVNb2R1bGUsXHJcbiAgICBEeGNEaWFsb2dNb2R1bGUsXHJcbiAgICBEeGNDaGVja2JveE1vZHVsZSxcclxuICAgIER4Y1NlbGVjdE1vZHVsZSxcclxuICAgIER4Y0lucHV0VGV4dE1vZHVsZSxcclxuICAgIER4Y0xhYmVsTW9kdWxlLFxyXG4gICAgTWF0VGFic01vZHVsZSxcclxuICAgIE1hdFNpZGVuYXZNb2R1bGUsXHJcbiAgICBNYXRUb29sdGlwTW9kdWxlXHJcbiAgXSxcclxuICBleHBvcnRzOiBbRHhjQ29kZUxvb2t1cENvbXBvbmVudCwgRHhjQ3J1ZExvb2t1cENvbXBvbmVudCwgRHhjVXNlckxvb2t1cENvbXBvbmVudCwgRHhjT3JnaGxvb2t1cENvbXBvbmVudF0sXHJcbiAgcHJvdmlkZXJzOiBbTG9va3VwU2VydmljZV0sXHJcbiAgZW50cnlDb21wb25lbnRzOiBbXHJcbiAgICBDZWxscmVuZGVyQ29tcG9uZW50LFxyXG4gICAgU2ltcGxlY2VsbGNsaWNrQ29tcG9uZW50XHJcbiAgXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjTG9va3VwTW9kdWxlIHtcclxuICBzdGF0aWMgZm9yUm9vdCgpOiBNb2R1bGVXaXRoUHJvdmlkZXJzPGFueT4ge1xyXG4gICAgcmV0dXJuIHtcclxuICAgICAgbmdNb2R1bGU6IER4Y0xvb2t1cE1vZHVsZVxyXG4gICAgfTtcclxuICB9XHJcbn1cclxuIl19