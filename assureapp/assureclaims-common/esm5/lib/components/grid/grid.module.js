/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/grid/grid.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { ButtonModule } from './../button/button.module';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { GridComponent } from './grid.component';
import { CellrenderComponent } from './cellrender/cellrender.component';
import { GridService } from '../../services/grid/grid.service';
import { AgGridModule } from 'ag-grid-angular';
import { DXCDialogModule, DXCSelectModule, DxcBoxModule, DxcCheckboxModule, DXCInputTextModule, DxcButtonModule } from 'dxc-ngx-cdk';
import { MatMenuModule, MatListModule, MatSelectModule, MatChipsModule, MatAutocompleteModule, MatInputModule, MatIconModule, MatTooltipModule } from '@angular/material';
import { HttpClientModule } from '@angular/common/http';
import { ReactiveFormsModule, FormsModule } from '@angular/forms';
import { SearchComponent } from '../search/search.component';
import { PaginatorModule } from '../paginator/paginator.module';
import { Helper } from '../../helpers/grid/helper';
var GridModule = /** @class */ (function () {
    function GridModule() {
    }
    /**
     * @return {?}
     */
    GridModule.forRoot = /**
     * @return {?}
     */
    function () {
        return {
            ngModule: GridModule,
            providers: [GridService, Helper]
        };
    };
    GridModule.decorators = [
        { type: NgModule, args: [{
                    declarations: [GridComponent, CellrenderComponent, SearchComponent],
                    imports: [
                        CommonModule,
                        CommonModule,
                        FormsModule,
                        ReactiveFormsModule,
                        HttpClientModule,
                        MatIconModule,
                        MatInputModule,
                        MatAutocompleteModule,
                        MatChipsModule,
                        MatSelectModule,
                        MatListModule,
                        MatMenuModule,
                        MatTooltipModule,
                        DxcCheckboxModule, DXCInputTextModule, DxcButtonModule,
                        DxcBoxModule,
                        DXCSelectModule,
                        DXCDialogModule,
                        PaginatorModule,
                        ButtonModule,
                        AgGridModule.withComponents([]),
                    ],
                    exports: [GridComponent]
                },] }
    ];
    return GridModule;
}());
export { GridModule };
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZ3JpZC5tb2R1bGUuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvZ3JpZC9ncmlkLm1vZHVsZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSwyQkFBMkIsQ0FBQztBQUN6RCxPQUFPLEVBQUUsUUFBUSxFQUF1QixNQUFNLGVBQWUsQ0FBQztBQUM5RCxPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0saUJBQWlCLENBQUM7QUFDL0MsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLGtCQUFrQixDQUFDO0FBQ2pELE9BQU8sRUFBRSxtQkFBbUIsRUFBRSxNQUFNLG1DQUFtQyxDQUFDO0FBQ3hFLE9BQU8sRUFBRSxXQUFXLEVBQUUsTUFBTSxrQ0FBa0MsQ0FBQztBQUMvRCxPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0saUJBQWlCLENBQUM7QUFDL0MsT0FBTyxFQUNMLGVBQWUsRUFBc0IsZUFBZSxFQUFFLFlBQVksRUFDbEUsaUJBQWlCLEVBQUUsa0JBQWtCLEVBQUUsZUFBZSxFQUN2RCxNQUFNLGFBQWEsQ0FBQztBQUNyQixPQUFPLEVBQ0wsYUFBYSxFQUFFLGFBQWEsRUFBRSxlQUFlLEVBQUUsY0FBYyxFQUM3RCxxQkFBcUIsRUFBRSxjQUFjLEVBQUUsYUFBYSxFQUFFLGdCQUFnQixFQUN2RSxNQUFNLG1CQUFtQixDQUFDO0FBQzNCLE9BQU8sRUFBRSxnQkFBZ0IsRUFBRSxNQUFNLHNCQUFzQixDQUFDO0FBQ3hELE9BQU8sRUFBRSxtQkFBbUIsRUFBRSxXQUFXLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUNsRSxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sNEJBQTRCLENBQUM7QUFDN0QsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLCtCQUErQixDQUFDO0FBQ2hFLE9BQU8sRUFBRSxNQUFNLEVBQUcsTUFBTSwyQkFBMkIsQ0FBQztBQUVwRDtJQUFBO0lBaUNBLENBQUM7Ozs7SUFOUSxrQkFBTzs7O0lBQWQ7UUFDRSxPQUFPO1lBQ0wsUUFBUSxFQUFFLFVBQVU7WUFDcEIsU0FBUyxFQUFFLENBQUMsV0FBVyxFQUFFLE1BQU0sQ0FBQztTQUNqQyxDQUFDO0lBQ0osQ0FBQzs7Z0JBaENGLFFBQVEsU0FBQztvQkFDUixZQUFZLEVBQUUsQ0FBQyxhQUFhLEVBQUUsbUJBQW1CLEVBQUUsZUFBZSxDQUFDO29CQUNuRSxPQUFPLEVBQUU7d0JBQ1AsWUFBWTt3QkFDWixZQUFZO3dCQUNaLFdBQVc7d0JBQ1gsbUJBQW1CO3dCQUNuQixnQkFBZ0I7d0JBQ2hCLGFBQWE7d0JBQ2IsY0FBYzt3QkFDZCxxQkFBcUI7d0JBQ3JCLGNBQWM7d0JBQ2QsZUFBZTt3QkFDZixhQUFhO3dCQUNiLGFBQWE7d0JBQ2IsZ0JBQWdCO3dCQUNoQixpQkFBaUIsRUFBRSxrQkFBa0IsRUFBRSxlQUFlO3dCQUN0RCxZQUFZO3dCQUNaLGVBQWU7d0JBQ2YsZUFBZTt3QkFDZixlQUFlO3dCQUNmLFlBQVk7d0JBQ1osWUFBWSxDQUFDLGNBQWMsQ0FBQyxFQUFFLENBQUM7cUJBQ2hDO29CQUNELE9BQU8sRUFBRSxDQUFDLGFBQWEsQ0FBQztpQkFDekI7O0lBUUQsaUJBQUM7Q0FBQSxBQWpDRCxJQWlDQztTQVBZLFVBQVUiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBCdXR0b25Nb2R1bGUgfSBmcm9tICcuLy4uL2J1dHRvbi9idXR0b24ubW9kdWxlJztcbmltcG9ydCB7IE5nTW9kdWxlLCBNb2R1bGVXaXRoUHJvdmlkZXJzIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XG5pbXBvcnQgeyBDb21tb25Nb2R1bGUgfSBmcm9tICdAYW5ndWxhci9jb21tb24nO1xuaW1wb3J0IHsgR3JpZENvbXBvbmVudCB9IGZyb20gJy4vZ3JpZC5jb21wb25lbnQnO1xuaW1wb3J0IHsgQ2VsbHJlbmRlckNvbXBvbmVudCB9IGZyb20gJy4vY2VsbHJlbmRlci9jZWxscmVuZGVyLmNvbXBvbmVudCc7XG5pbXBvcnQgeyBHcmlkU2VydmljZSB9IGZyb20gJy4uLy4uL3NlcnZpY2VzL2dyaWQvZ3JpZC5zZXJ2aWNlJztcbmltcG9ydCB7IEFnR3JpZE1vZHVsZSB9IGZyb20gJ2FnLWdyaWQtYW5ndWxhcic7XG5pbXBvcnQge1xuICBEWENEaWFsb2dNb2R1bGUsIER4Y1BhZ2luYXRvck1vZHVsZSwgRFhDU2VsZWN0TW9kdWxlLCBEeGNCb3hNb2R1bGUsXG4gIER4Y0NoZWNrYm94TW9kdWxlLCBEWENJbnB1dFRleHRNb2R1bGUsIER4Y0J1dHRvbk1vZHVsZVxufSBmcm9tICdkeGMtbmd4LWNkayc7XG5pbXBvcnQge1xuICBNYXRNZW51TW9kdWxlLCBNYXRMaXN0TW9kdWxlLCBNYXRTZWxlY3RNb2R1bGUsIE1hdENoaXBzTW9kdWxlLFxuICBNYXRBdXRvY29tcGxldGVNb2R1bGUsIE1hdElucHV0TW9kdWxlLCBNYXRJY29uTW9kdWxlLCBNYXRUb29sdGlwTW9kdWxlXG59IGZyb20gJ0Bhbmd1bGFyL21hdGVyaWFsJztcbmltcG9ydCB7IEh0dHBDbGllbnRNb2R1bGUgfSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XG5pbXBvcnQgeyBSZWFjdGl2ZUZvcm1zTW9kdWxlLCBGb3Jtc01vZHVsZSB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcbmltcG9ydCB7IFNlYXJjaENvbXBvbmVudCB9IGZyb20gJy4uL3NlYXJjaC9zZWFyY2guY29tcG9uZW50JztcbmltcG9ydCB7IFBhZ2luYXRvck1vZHVsZSB9IGZyb20gJy4uL3BhZ2luYXRvci9wYWdpbmF0b3IubW9kdWxlJztcbmltcG9ydCB7IEhlbHBlciAgfSBmcm9tICcuLi8uLi9oZWxwZXJzL2dyaWQvaGVscGVyJztcblxuQE5nTW9kdWxlKHtcbiAgZGVjbGFyYXRpb25zOiBbR3JpZENvbXBvbmVudCwgQ2VsbHJlbmRlckNvbXBvbmVudCwgU2VhcmNoQ29tcG9uZW50XSxcbiAgaW1wb3J0czogW1xuICAgIENvbW1vbk1vZHVsZSxcbiAgICBDb21tb25Nb2R1bGUsXG4gICAgRm9ybXNNb2R1bGUsXG4gICAgUmVhY3RpdmVGb3Jtc01vZHVsZSxcbiAgICBIdHRwQ2xpZW50TW9kdWxlLFxuICAgIE1hdEljb25Nb2R1bGUsXG4gICAgTWF0SW5wdXRNb2R1bGUsXG4gICAgTWF0QXV0b2NvbXBsZXRlTW9kdWxlLFxuICAgIE1hdENoaXBzTW9kdWxlLFxuICAgIE1hdFNlbGVjdE1vZHVsZSxcbiAgICBNYXRMaXN0TW9kdWxlLFxuICAgIE1hdE1lbnVNb2R1bGUsXG4gICAgTWF0VG9vbHRpcE1vZHVsZSxcbiAgICBEeGNDaGVja2JveE1vZHVsZSwgRFhDSW5wdXRUZXh0TW9kdWxlLCBEeGNCdXR0b25Nb2R1bGUsXG4gICAgRHhjQm94TW9kdWxlLFxuICAgIERYQ1NlbGVjdE1vZHVsZSxcbiAgICBEWENEaWFsb2dNb2R1bGUsXG4gICAgUGFnaW5hdG9yTW9kdWxlLFxuICAgIEJ1dHRvbk1vZHVsZSxcbiAgICBBZ0dyaWRNb2R1bGUud2l0aENvbXBvbmVudHMoW10pLFxuICBdLFxuICBleHBvcnRzOiBbR3JpZENvbXBvbmVudF1cbn0pXG5leHBvcnQgY2xhc3MgR3JpZE1vZHVsZSB7XG4gIHN0YXRpYyBmb3JSb290KCk6IE1vZHVsZVdpdGhQcm92aWRlcnMge1xuICAgIHJldHVybiB7XG4gICAgICBuZ01vZHVsZTogR3JpZE1vZHVsZSxcbiAgICAgIHByb3ZpZGVyczogW0dyaWRTZXJ2aWNlLCBIZWxwZXJdXG4gICAgfTtcbiAgfVxufVxuIl19