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
import { GridHelper } from '../../helpers/grid/helper';
import { InfiniteScrollModule } from 'ngx-infinite-scroll';
import { SimplecellclickComponent } from './simplecellclickrenderer/simplecellclick.component';
export class GridModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: GridModule,
            providers: [GridService, GridHelper]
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
                exports: [GridComponent],
                entryComponents: [
                    CellrenderComponent,
                    SimplecellclickComponent
                ]
            },] }
];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZ3JpZC5tb2R1bGUuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2dyaWQvZ3JpZC5tb2R1bGUudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0sMkJBQTJCLENBQUM7QUFDekQsT0FBTyxFQUFFLFFBQVEsRUFBdUIsTUFBTSxlQUFlLENBQUM7QUFDOUQsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLGlCQUFpQixDQUFDO0FBQy9DLE9BQU8sRUFBRSxhQUFhLEVBQUUsTUFBTSxrQkFBa0IsQ0FBQztBQUNqRCxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSxtQ0FBbUMsQ0FBQztBQUN4RSxPQUFPLEVBQUUsV0FBVyxFQUFFLE1BQU0sa0NBQWtDLENBQUM7QUFDL0QsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLGlCQUFpQixDQUFDO0FBQy9DLE9BQU8sRUFDTCxlQUFlLEVBQXNCLGVBQWUsRUFBRSxZQUFZLEVBQ2xFLGlCQUFpQixFQUFFLGtCQUFrQixFQUFFLGVBQWUsRUFDdkQsTUFBTSxhQUFhLENBQUM7QUFDckIsT0FBTyxFQUNMLGFBQWEsRUFBRSxhQUFhLEVBQUUsZUFBZSxFQUFFLGNBQWMsRUFDN0QscUJBQXFCLEVBQUUsY0FBYyxFQUFFLGFBQWEsRUFBRSxnQkFBZ0IsRUFBRSxhQUFhLEVBQ3RGLE1BQU0sbUJBQW1CLENBQUM7QUFDM0IsT0FBTyxFQUFFLGdCQUFnQixFQUFFLE1BQU0sc0JBQXNCLENBQUM7QUFDeEQsT0FBTyxFQUFFLG1CQUFtQixFQUFFLFdBQVcsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ2xFLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSw0QkFBNEIsQ0FBQztBQUM3RCxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sK0JBQStCLENBQUM7QUFDaEUsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLDJCQUEyQixDQUFDO0FBQ3ZELE9BQU8sRUFBRSxvQkFBb0IsRUFBRSxNQUFNLHFCQUFxQixDQUFDO0FBQzNELE9BQU8sRUFBRSx3QkFBd0IsRUFBRSxNQUFNLHFEQUFxRCxDQUFDO0FBa0MvRixNQUFNLE9BQU8sVUFBVTs7OztJQUNyQixNQUFNLENBQUMsT0FBTztRQUNaLE9BQU87WUFDTCxRQUFRLEVBQUUsVUFBVTtZQUNwQixTQUFTLEVBQUUsQ0FBQyxXQUFXLEVBQUUsVUFBVSxDQUFDO1NBQ3JDLENBQUM7SUFDSixDQUFDOzs7WUF0Q0YsUUFBUSxTQUFDO2dCQUNSLFlBQVksRUFBRSxDQUFDLGFBQWEsRUFBRSxtQkFBbUIsRUFBRSxlQUFlLEVBQUUsd0JBQXdCLENBQUM7Z0JBQzdGLE9BQU8sRUFBRTtvQkFDUCxZQUFZO29CQUNaLFlBQVk7b0JBQ1osb0JBQW9CO29CQUNwQixXQUFXO29CQUNYLG1CQUFtQjtvQkFDbkIsZ0JBQWdCO29CQUNoQixhQUFhO29CQUNiLGNBQWM7b0JBQ2QscUJBQXFCO29CQUNyQixjQUFjO29CQUNkLGVBQWU7b0JBQ2YsYUFBYTtvQkFDYixhQUFhO29CQUNiLGdCQUFnQjtvQkFDaEIsYUFBYTtvQkFDYixpQkFBaUIsRUFBRSxrQkFBa0IsRUFBRSxlQUFlO29CQUN0RCxZQUFZO29CQUNaLGVBQWU7b0JBQ2YsZUFBZTtvQkFDZixlQUFlO29CQUNmLFlBQVk7b0JBQ1osWUFBWSxDQUFDLGNBQWMsQ0FBQyxFQUFFLENBQUM7aUJBQ2hDO2dCQUNELE9BQU8sRUFBRSxDQUFDLGFBQWEsQ0FBQztnQkFDeEIsZUFBZSxFQUFFO29CQUNmLG1CQUFtQjtvQkFDbkIsd0JBQXdCO2lCQUN6QjthQUNGIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQnV0dG9uTW9kdWxlIH0gZnJvbSAnLi8uLi9idXR0b24vYnV0dG9uLm1vZHVsZSc7XHJcbmltcG9ydCB7IE5nTW9kdWxlLCBNb2R1bGVXaXRoUHJvdmlkZXJzIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IENvbW1vbk1vZHVsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbic7XHJcbmltcG9ydCB7IEdyaWRDb21wb25lbnQgfSBmcm9tICcuL2dyaWQuY29tcG9uZW50JztcclxuaW1wb3J0IHsgQ2VsbHJlbmRlckNvbXBvbmVudCB9IGZyb20gJy4vY2VsbHJlbmRlci9jZWxscmVuZGVyLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IEdyaWRTZXJ2aWNlIH0gZnJvbSAnLi4vLi4vc2VydmljZXMvZ3JpZC9ncmlkLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBBZ0dyaWRNb2R1bGUgfSBmcm9tICdhZy1ncmlkLWFuZ3VsYXInO1xyXG5pbXBvcnQge1xyXG4gIERYQ0RpYWxvZ01vZHVsZSwgRHhjUGFnaW5hdG9yTW9kdWxlLCBEWENTZWxlY3RNb2R1bGUsIER4Y0JveE1vZHVsZSxcclxuICBEeGNDaGVja2JveE1vZHVsZSwgRFhDSW5wdXRUZXh0TW9kdWxlLCBEeGNCdXR0b25Nb2R1bGVcclxufSBmcm9tICdkeGMtbmd4LWNkayc7XHJcbmltcG9ydCB7XHJcbiAgTWF0TWVudU1vZHVsZSwgTWF0TGlzdE1vZHVsZSwgTWF0U2VsZWN0TW9kdWxlLCBNYXRDaGlwc01vZHVsZSxcclxuICBNYXRBdXRvY29tcGxldGVNb2R1bGUsIE1hdElucHV0TW9kdWxlLCBNYXRJY29uTW9kdWxlLCBNYXRUb29sdGlwTW9kdWxlLCBNYXRDYXJkTW9kdWxlXHJcbn0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwnO1xyXG5pbXBvcnQgeyBIdHRwQ2xpZW50TW9kdWxlIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBSZWFjdGl2ZUZvcm1zTW9kdWxlLCBGb3Jtc01vZHVsZSB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgU2VhcmNoQ29tcG9uZW50IH0gZnJvbSAnLi4vc2VhcmNoL3NlYXJjaC5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBQYWdpbmF0b3JNb2R1bGUgfSBmcm9tICcuLi9wYWdpbmF0b3IvcGFnaW5hdG9yLm1vZHVsZSc7XHJcbmltcG9ydCB7IEdyaWRIZWxwZXIgfSBmcm9tICcuLi8uLi9oZWxwZXJzL2dyaWQvaGVscGVyJztcclxuaW1wb3J0IHsgSW5maW5pdGVTY3JvbGxNb2R1bGUgfSBmcm9tICduZ3gtaW5maW5pdGUtc2Nyb2xsJztcclxuaW1wb3J0IHsgU2ltcGxlY2VsbGNsaWNrQ29tcG9uZW50IH0gZnJvbSAnLi9zaW1wbGVjZWxsY2xpY2tyZW5kZXJlci9zaW1wbGVjZWxsY2xpY2suY29tcG9uZW50JztcclxuXHJcbkBOZ01vZHVsZSh7XHJcbiAgZGVjbGFyYXRpb25zOiBbR3JpZENvbXBvbmVudCwgQ2VsbHJlbmRlckNvbXBvbmVudCwgU2VhcmNoQ29tcG9uZW50LCBTaW1wbGVjZWxsY2xpY2tDb21wb25lbnRdLFxyXG4gIGltcG9ydHM6IFtcclxuICAgIENvbW1vbk1vZHVsZSxcclxuICAgIENvbW1vbk1vZHVsZSxcclxuICAgIEluZmluaXRlU2Nyb2xsTW9kdWxlLFxyXG4gICAgRm9ybXNNb2R1bGUsXHJcbiAgICBSZWFjdGl2ZUZvcm1zTW9kdWxlLFxyXG4gICAgSHR0cENsaWVudE1vZHVsZSxcclxuICAgIE1hdEljb25Nb2R1bGUsXHJcbiAgICBNYXRJbnB1dE1vZHVsZSxcclxuICAgIE1hdEF1dG9jb21wbGV0ZU1vZHVsZSxcclxuICAgIE1hdENoaXBzTW9kdWxlLFxyXG4gICAgTWF0U2VsZWN0TW9kdWxlLFxyXG4gICAgTWF0TGlzdE1vZHVsZSxcclxuICAgIE1hdE1lbnVNb2R1bGUsXHJcbiAgICBNYXRUb29sdGlwTW9kdWxlLFxyXG4gICAgTWF0Q2FyZE1vZHVsZSxcclxuICAgIER4Y0NoZWNrYm94TW9kdWxlLCBEWENJbnB1dFRleHRNb2R1bGUsIER4Y0J1dHRvbk1vZHVsZSxcclxuICAgIER4Y0JveE1vZHVsZSxcclxuICAgIERYQ1NlbGVjdE1vZHVsZSxcclxuICAgIERYQ0RpYWxvZ01vZHVsZSxcclxuICAgIFBhZ2luYXRvck1vZHVsZSxcclxuICAgIEJ1dHRvbk1vZHVsZSxcclxuICAgIEFnR3JpZE1vZHVsZS53aXRoQ29tcG9uZW50cyhbXSksXHJcbiAgXSxcclxuICBleHBvcnRzOiBbR3JpZENvbXBvbmVudF0sICBcclxuICBlbnRyeUNvbXBvbmVudHM6IFtcclxuICAgIENlbGxyZW5kZXJDb21wb25lbnQsXHJcbiAgICBTaW1wbGVjZWxsY2xpY2tDb21wb25lbnRcclxuICBdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBHcmlkTW9kdWxlIHtcclxuICBzdGF0aWMgZm9yUm9vdCgpOiBNb2R1bGVXaXRoUHJvdmlkZXJzIHtcclxuICAgIHJldHVybiB7XHJcbiAgICAgIG5nTW9kdWxlOiBHcmlkTW9kdWxlLFxyXG4gICAgICBwcm92aWRlcnM6IFtHcmlkU2VydmljZSwgR3JpZEhlbHBlcl1cclxuICAgIH07XHJcbiAgfVxyXG59XHJcbiJdfQ==