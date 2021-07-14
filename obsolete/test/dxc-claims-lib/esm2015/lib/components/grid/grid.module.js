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
import { MatMenuModule, MatListModule, MatSelectModule, MatChipsModule, MatAutocompleteModule, MatInputModule, MatIconModule, MatTooltipModule, MatCardModule } from '@angular/material';
import { HttpClientModule } from '@angular/common/http';
import { ReactiveFormsModule, FormsModule } from '@angular/forms';
import { SearchComponent } from '../search/search.component';
import { PaginatorModule } from '../paginator/paginator.module';
import { Helper } from '../../helpers/grid/helper';
import { InfiniteScrollModule } from 'ngx-infinite-scroll';
import { SimplecellclickComponent } from './simplecellclickrenderer/simplecellclick.component';
export class GridModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: GridModule,
            providers: [GridService, Helper]
        };
    }
}
GridModule.decorators = [
    { type: NgModule, args: [{
                declarations: [GridComponent, CellrenderComponent, SearchComponent, SimplecellclickComponent],
                imports: [
                    CommonModule,
                    CommonModule,
                    InfiniteScrollModule,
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
                    MatCardModule,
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZ3JpZC5tb2R1bGUuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2dyaWQvZ3JpZC5tb2R1bGUudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0sMkJBQTJCLENBQUM7QUFDekQsT0FBTyxFQUFFLFFBQVEsRUFBdUIsTUFBTSxlQUFlLENBQUM7QUFDOUQsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLGlCQUFpQixDQUFDO0FBQy9DLE9BQU8sRUFBRSxhQUFhLEVBQUUsTUFBTSxrQkFBa0IsQ0FBQztBQUNqRCxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSxtQ0FBbUMsQ0FBQztBQUN4RSxPQUFPLEVBQUUsV0FBVyxFQUFFLE1BQU0sa0NBQWtDLENBQUM7QUFDL0QsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLGlCQUFpQixDQUFDO0FBQy9DLE9BQU8sRUFDTCxlQUFlLEVBQXNCLGVBQWUsRUFBRSxZQUFZLEVBQ2xFLGlCQUFpQixFQUFFLGtCQUFrQixFQUFFLGVBQWUsRUFDdkQsTUFBTSxhQUFhLENBQUM7QUFDckIsT0FBTyxFQUNMLGFBQWEsRUFBRSxhQUFhLEVBQUUsZUFBZSxFQUFFLGNBQWMsRUFDN0QscUJBQXFCLEVBQUUsY0FBYyxFQUFFLGFBQWEsRUFBRSxnQkFBZ0IsRUFBRSxhQUFhLEVBQ3RGLE1BQU0sbUJBQW1CLENBQUM7QUFDM0IsT0FBTyxFQUFFLGdCQUFnQixFQUFFLE1BQU0sc0JBQXNCLENBQUM7QUFDeEQsT0FBTyxFQUFFLG1CQUFtQixFQUFFLFdBQVcsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ2xFLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSw0QkFBNEIsQ0FBQztBQUM3RCxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sK0JBQStCLENBQUM7QUFDaEUsT0FBTyxFQUFFLE1BQU0sRUFBRyxNQUFNLDJCQUEyQixDQUFDO0FBQ3BELE9BQU8sRUFBRSxvQkFBb0IsRUFBRSxNQUFNLHFCQUFxQixDQUFDO0FBQzNELE9BQU8sRUFBRSx3QkFBd0IsRUFBRSxNQUFNLHFEQUFxRCxDQUFDO0FBOEIvRixNQUFNLE9BQU8sVUFBVTs7OztJQUNyQixNQUFNLENBQUMsT0FBTztRQUNaLE9BQU87WUFDTCxRQUFRLEVBQUUsVUFBVTtZQUNwQixTQUFTLEVBQUUsQ0FBQyxXQUFXLEVBQUUsTUFBTSxDQUFDO1NBQ2pDLENBQUM7SUFDSixDQUFDOzs7WUFsQ0YsUUFBUSxTQUFDO2dCQUNSLFlBQVksRUFBRSxDQUFDLGFBQWEsRUFBRSxtQkFBbUIsRUFBRSxlQUFlLEVBQUUsd0JBQXdCLENBQUM7Z0JBQzdGLE9BQU8sRUFBRTtvQkFDUCxZQUFZO29CQUNaLFlBQVk7b0JBQ1osb0JBQW9CO29CQUNwQixXQUFXO29CQUNYLG1CQUFtQjtvQkFDbkIsZ0JBQWdCO29CQUNoQixhQUFhO29CQUNiLGNBQWM7b0JBQ2QscUJBQXFCO29CQUNyQixjQUFjO29CQUNkLGVBQWU7b0JBQ2YsYUFBYTtvQkFDYixhQUFhO29CQUNiLGdCQUFnQjtvQkFDaEIsYUFBYTtvQkFDYixpQkFBaUIsRUFBRSxrQkFBa0IsRUFBRSxlQUFlO29CQUN0RCxZQUFZO29CQUNaLGVBQWU7b0JBQ2YsZUFBZTtvQkFDZixlQUFlO29CQUNmLFlBQVk7b0JBQ1osWUFBWSxDQUFDLGNBQWMsQ0FBQyxFQUFFLENBQUM7aUJBQ2hDO2dCQUNELE9BQU8sRUFBRSxDQUFDLGFBQWEsQ0FBQzthQUN6QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEJ1dHRvbk1vZHVsZSB9IGZyb20gJy4vLi4vYnV0dG9uL2J1dHRvbi5tb2R1bGUnO1xyXG5pbXBvcnQgeyBOZ01vZHVsZSwgTW9kdWxlV2l0aFByb3ZpZGVycyB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBDb21tb25Nb2R1bGUgfSBmcm9tICdAYW5ndWxhci9jb21tb24nO1xyXG5pbXBvcnQgeyBHcmlkQ29tcG9uZW50IH0gZnJvbSAnLi9ncmlkLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IENlbGxyZW5kZXJDb21wb25lbnQgfSBmcm9tICcuL2NlbGxyZW5kZXIvY2VsbHJlbmRlci5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBHcmlkU2VydmljZSB9IGZyb20gJy4uLy4uL3NlcnZpY2VzL2dyaWQvZ3JpZC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgQWdHcmlkTW9kdWxlIH0gZnJvbSAnYWctZ3JpZC1hbmd1bGFyJztcclxuaW1wb3J0IHtcclxuICBEWENEaWFsb2dNb2R1bGUsIER4Y1BhZ2luYXRvck1vZHVsZSwgRFhDU2VsZWN0TW9kdWxlLCBEeGNCb3hNb2R1bGUsXHJcbiAgRHhjQ2hlY2tib3hNb2R1bGUsIERYQ0lucHV0VGV4dE1vZHVsZSwgRHhjQnV0dG9uTW9kdWxlXHJcbn0gZnJvbSAnZHhjLW5neC1jZGsnO1xyXG5pbXBvcnQge1xyXG4gIE1hdE1lbnVNb2R1bGUsIE1hdExpc3RNb2R1bGUsIE1hdFNlbGVjdE1vZHVsZSwgTWF0Q2hpcHNNb2R1bGUsXHJcbiAgTWF0QXV0b2NvbXBsZXRlTW9kdWxlLCBNYXRJbnB1dE1vZHVsZSwgTWF0SWNvbk1vZHVsZSwgTWF0VG9vbHRpcE1vZHVsZSwgTWF0Q2FyZE1vZHVsZVxyXG59IGZyb20gJ0Bhbmd1bGFyL21hdGVyaWFsJztcclxuaW1wb3J0IHsgSHR0cENsaWVudE1vZHVsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbi9odHRwJztcclxuaW1wb3J0IHsgUmVhY3RpdmVGb3Jtc01vZHVsZSwgRm9ybXNNb2R1bGUgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcbmltcG9ydCB7IFNlYXJjaENvbXBvbmVudCB9IGZyb20gJy4uL3NlYXJjaC9zZWFyY2guY29tcG9uZW50JztcclxuaW1wb3J0IHsgUGFnaW5hdG9yTW9kdWxlIH0gZnJvbSAnLi4vcGFnaW5hdG9yL3BhZ2luYXRvci5tb2R1bGUnO1xyXG5pbXBvcnQgeyBIZWxwZXIgIH0gZnJvbSAnLi4vLi4vaGVscGVycy9ncmlkL2hlbHBlcic7XHJcbmltcG9ydCB7IEluZmluaXRlU2Nyb2xsTW9kdWxlIH0gZnJvbSAnbmd4LWluZmluaXRlLXNjcm9sbCc7XHJcbmltcG9ydCB7IFNpbXBsZWNlbGxjbGlja0NvbXBvbmVudCB9IGZyb20gJy4vc2ltcGxlY2VsbGNsaWNrcmVuZGVyZXIvc2ltcGxlY2VsbGNsaWNrLmNvbXBvbmVudCc7XHJcblxyXG5ATmdNb2R1bGUoe1xyXG4gIGRlY2xhcmF0aW9uczogW0dyaWRDb21wb25lbnQsIENlbGxyZW5kZXJDb21wb25lbnQsIFNlYXJjaENvbXBvbmVudCwgU2ltcGxlY2VsbGNsaWNrQ29tcG9uZW50XSxcclxuICBpbXBvcnRzOiBbXHJcbiAgICBDb21tb25Nb2R1bGUsXHJcbiAgICBDb21tb25Nb2R1bGUsXHJcbiAgICBJbmZpbml0ZVNjcm9sbE1vZHVsZSxcclxuICAgIEZvcm1zTW9kdWxlLFxyXG4gICAgUmVhY3RpdmVGb3Jtc01vZHVsZSxcclxuICAgIEh0dHBDbGllbnRNb2R1bGUsXHJcbiAgICBNYXRJY29uTW9kdWxlLFxyXG4gICAgTWF0SW5wdXRNb2R1bGUsXHJcbiAgICBNYXRBdXRvY29tcGxldGVNb2R1bGUsXHJcbiAgICBNYXRDaGlwc01vZHVsZSxcclxuICAgIE1hdFNlbGVjdE1vZHVsZSxcclxuICAgIE1hdExpc3RNb2R1bGUsXHJcbiAgICBNYXRNZW51TW9kdWxlLFxyXG4gICAgTWF0VG9vbHRpcE1vZHVsZSxcclxuICAgIE1hdENhcmRNb2R1bGUsXHJcbiAgICBEeGNDaGVja2JveE1vZHVsZSwgRFhDSW5wdXRUZXh0TW9kdWxlLCBEeGNCdXR0b25Nb2R1bGUsXHJcbiAgICBEeGNCb3hNb2R1bGUsXHJcbiAgICBEWENTZWxlY3RNb2R1bGUsXHJcbiAgICBEWENEaWFsb2dNb2R1bGUsXHJcbiAgICBQYWdpbmF0b3JNb2R1bGUsXHJcbiAgICBCdXR0b25Nb2R1bGUsXHJcbiAgICBBZ0dyaWRNb2R1bGUud2l0aENvbXBvbmVudHMoW10pLFxyXG4gIF0sXHJcbiAgZXhwb3J0czogW0dyaWRDb21wb25lbnRdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBHcmlkTW9kdWxlIHtcclxuICBzdGF0aWMgZm9yUm9vdCgpOiBNb2R1bGVXaXRoUHJvdmlkZXJzIHtcclxuICAgIHJldHVybiB7XHJcbiAgICAgIG5nTW9kdWxlOiBHcmlkTW9kdWxlLFxyXG4gICAgICBwcm92aWRlcnM6IFtHcmlkU2VydmljZSwgSGVscGVyXVxyXG4gICAgfTtcclxuICB9XHJcbn1cclxuIl19