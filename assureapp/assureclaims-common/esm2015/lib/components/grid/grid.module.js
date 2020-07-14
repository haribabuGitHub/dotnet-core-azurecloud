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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZ3JpZC5tb2R1bGUuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvZ3JpZC9ncmlkLm1vZHVsZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSwyQkFBMkIsQ0FBQztBQUN6RCxPQUFPLEVBQUUsUUFBUSxFQUF1QixNQUFNLGVBQWUsQ0FBQztBQUM5RCxPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0saUJBQWlCLENBQUM7QUFDL0MsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLGtCQUFrQixDQUFDO0FBQ2pELE9BQU8sRUFBRSxtQkFBbUIsRUFBRSxNQUFNLG1DQUFtQyxDQUFDO0FBQ3hFLE9BQU8sRUFBRSxXQUFXLEVBQUUsTUFBTSxrQ0FBa0MsQ0FBQztBQUMvRCxPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0saUJBQWlCLENBQUM7QUFDL0MsT0FBTyxFQUNMLGVBQWUsRUFBc0IsZUFBZSxFQUFFLFlBQVksRUFDbEUsaUJBQWlCLEVBQUUsa0JBQWtCLEVBQUUsZUFBZSxFQUN2RCxNQUFNLGFBQWEsQ0FBQztBQUNyQixPQUFPLEVBQ0wsYUFBYSxFQUFFLGFBQWEsRUFBRSxlQUFlLEVBQUUsY0FBYyxFQUM3RCxxQkFBcUIsRUFBRSxjQUFjLEVBQUUsYUFBYSxFQUFFLGdCQUFnQixFQUN2RSxNQUFNLG1CQUFtQixDQUFDO0FBQzNCLE9BQU8sRUFBRSxnQkFBZ0IsRUFBRSxNQUFNLHNCQUFzQixDQUFDO0FBQ3hELE9BQU8sRUFBRSxtQkFBbUIsRUFBRSxXQUFXLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUNsRSxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sNEJBQTRCLENBQUM7QUFDN0QsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLCtCQUErQixDQUFDO0FBQ2hFLE9BQU8sRUFBRSxNQUFNLEVBQUcsTUFBTSwyQkFBMkIsQ0FBQztBQTRCcEQsTUFBTSxPQUFPLFVBQVU7Ozs7SUFDckIsTUFBTSxDQUFDLE9BQU87UUFDWixPQUFPO1lBQ0wsUUFBUSxFQUFFLFVBQVU7WUFDcEIsU0FBUyxFQUFFLENBQUMsV0FBVyxFQUFFLE1BQU0sQ0FBQztTQUNqQyxDQUFDO0lBQ0osQ0FBQzs7O1lBaENGLFFBQVEsU0FBQztnQkFDUixZQUFZLEVBQUUsQ0FBQyxhQUFhLEVBQUUsbUJBQW1CLEVBQUUsZUFBZSxDQUFDO2dCQUNuRSxPQUFPLEVBQUU7b0JBQ1AsWUFBWTtvQkFDWixZQUFZO29CQUNaLFdBQVc7b0JBQ1gsbUJBQW1CO29CQUNuQixnQkFBZ0I7b0JBQ2hCLGFBQWE7b0JBQ2IsY0FBYztvQkFDZCxxQkFBcUI7b0JBQ3JCLGNBQWM7b0JBQ2QsZUFBZTtvQkFDZixhQUFhO29CQUNiLGFBQWE7b0JBQ2IsZ0JBQWdCO29CQUNoQixpQkFBaUIsRUFBRSxrQkFBa0IsRUFBRSxlQUFlO29CQUN0RCxZQUFZO29CQUNaLGVBQWU7b0JBQ2YsZUFBZTtvQkFDZixlQUFlO29CQUNmLFlBQVk7b0JBQ1osWUFBWSxDQUFDLGNBQWMsQ0FBQyxFQUFFLENBQUM7aUJBQ2hDO2dCQUNELE9BQU8sRUFBRSxDQUFDLGFBQWEsQ0FBQzthQUN6QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEJ1dHRvbk1vZHVsZSB9IGZyb20gJy4vLi4vYnV0dG9uL2J1dHRvbi5tb2R1bGUnO1xuaW1wb3J0IHsgTmdNb2R1bGUsIE1vZHVsZVdpdGhQcm92aWRlcnMgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcbmltcG9ydCB7IENvbW1vbk1vZHVsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbic7XG5pbXBvcnQgeyBHcmlkQ29tcG9uZW50IH0gZnJvbSAnLi9ncmlkLmNvbXBvbmVudCc7XG5pbXBvcnQgeyBDZWxscmVuZGVyQ29tcG9uZW50IH0gZnJvbSAnLi9jZWxscmVuZGVyL2NlbGxyZW5kZXIuY29tcG9uZW50JztcbmltcG9ydCB7IEdyaWRTZXJ2aWNlIH0gZnJvbSAnLi4vLi4vc2VydmljZXMvZ3JpZC9ncmlkLnNlcnZpY2UnO1xuaW1wb3J0IHsgQWdHcmlkTW9kdWxlIH0gZnJvbSAnYWctZ3JpZC1hbmd1bGFyJztcbmltcG9ydCB7XG4gIERYQ0RpYWxvZ01vZHVsZSwgRHhjUGFnaW5hdG9yTW9kdWxlLCBEWENTZWxlY3RNb2R1bGUsIER4Y0JveE1vZHVsZSxcbiAgRHhjQ2hlY2tib3hNb2R1bGUsIERYQ0lucHV0VGV4dE1vZHVsZSwgRHhjQnV0dG9uTW9kdWxlXG59IGZyb20gJ2R4Yy1uZ3gtY2RrJztcbmltcG9ydCB7XG4gIE1hdE1lbnVNb2R1bGUsIE1hdExpc3RNb2R1bGUsIE1hdFNlbGVjdE1vZHVsZSwgTWF0Q2hpcHNNb2R1bGUsXG4gIE1hdEF1dG9jb21wbGV0ZU1vZHVsZSwgTWF0SW5wdXRNb2R1bGUsIE1hdEljb25Nb2R1bGUsIE1hdFRvb2x0aXBNb2R1bGVcbn0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwnO1xuaW1wb3J0IHsgSHR0cENsaWVudE1vZHVsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbi9odHRwJztcbmltcG9ydCB7IFJlYWN0aXZlRm9ybXNNb2R1bGUsIEZvcm1zTW9kdWxlIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xuaW1wb3J0IHsgU2VhcmNoQ29tcG9uZW50IH0gZnJvbSAnLi4vc2VhcmNoL3NlYXJjaC5jb21wb25lbnQnO1xuaW1wb3J0IHsgUGFnaW5hdG9yTW9kdWxlIH0gZnJvbSAnLi4vcGFnaW5hdG9yL3BhZ2luYXRvci5tb2R1bGUnO1xuaW1wb3J0IHsgSGVscGVyICB9IGZyb20gJy4uLy4uL2hlbHBlcnMvZ3JpZC9oZWxwZXInO1xuXG5ATmdNb2R1bGUoe1xuICBkZWNsYXJhdGlvbnM6IFtHcmlkQ29tcG9uZW50LCBDZWxscmVuZGVyQ29tcG9uZW50LCBTZWFyY2hDb21wb25lbnRdLFxuICBpbXBvcnRzOiBbXG4gICAgQ29tbW9uTW9kdWxlLFxuICAgIENvbW1vbk1vZHVsZSxcbiAgICBGb3Jtc01vZHVsZSxcbiAgICBSZWFjdGl2ZUZvcm1zTW9kdWxlLFxuICAgIEh0dHBDbGllbnRNb2R1bGUsXG4gICAgTWF0SWNvbk1vZHVsZSxcbiAgICBNYXRJbnB1dE1vZHVsZSxcbiAgICBNYXRBdXRvY29tcGxldGVNb2R1bGUsXG4gICAgTWF0Q2hpcHNNb2R1bGUsXG4gICAgTWF0U2VsZWN0TW9kdWxlLFxuICAgIE1hdExpc3RNb2R1bGUsXG4gICAgTWF0TWVudU1vZHVsZSxcbiAgICBNYXRUb29sdGlwTW9kdWxlLFxuICAgIER4Y0NoZWNrYm94TW9kdWxlLCBEWENJbnB1dFRleHRNb2R1bGUsIER4Y0J1dHRvbk1vZHVsZSxcbiAgICBEeGNCb3hNb2R1bGUsXG4gICAgRFhDU2VsZWN0TW9kdWxlLFxuICAgIERYQ0RpYWxvZ01vZHVsZSxcbiAgICBQYWdpbmF0b3JNb2R1bGUsXG4gICAgQnV0dG9uTW9kdWxlLFxuICAgIEFnR3JpZE1vZHVsZS53aXRoQ29tcG9uZW50cyhbXSksXG4gIF0sXG4gIGV4cG9ydHM6IFtHcmlkQ29tcG9uZW50XVxufSlcbmV4cG9ydCBjbGFzcyBHcmlkTW9kdWxlIHtcbiAgc3RhdGljIGZvclJvb3QoKTogTW9kdWxlV2l0aFByb3ZpZGVycyB7XG4gICAgcmV0dXJuIHtcbiAgICAgIG5nTW9kdWxlOiBHcmlkTW9kdWxlLFxuICAgICAgcHJvdmlkZXJzOiBbR3JpZFNlcnZpY2UsIEhlbHBlcl1cbiAgICB9O1xuICB9XG59XG4iXX0=