/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/lookup/lookup.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { DialogModule } from './../dialog/dialog.module';
import { LabelModule } from './../label/label.module';
import { TextinputModule } from './../textinput/textinput.module';
import { DropdownModule } from './../dropdown/dropdown.module';
import { CheckboxModule } from './../checkbox/checkbox.module';
import { TreeModule } from './../tree/tree.module';
import { ButtonModule } from './../button/button.module';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTabsModule, MatAutocompleteModule, MatOptionModule, MatChipsModule, MatIconModule, MatFormFieldModule, MatSidenavModule, MatTooltipModule } from '@angular/material';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { GridModule } from '../grid/grid.module';
import { CellrenderComponent } from '../grid/cellrender/cellrender.component';
import { SimplecellclickComponent } from '../grid/simplecellclickrenderer/simplecellclick.component';
import { LookupService } from '../../services/lookup/lookup.service';
import { BaselookupComponent } from './baselookup/baselookup.component';
import { CodeLookupComponent } from './codelookup/codelookup.component';
import { CrudLookupComponent } from './crudlookup/crudlookup.component';
import { DXCDialogModule } from 'dxc-ngx-cdk';
import { UserLookupComponent } from './userlookup/userlookup.component';
import { OrghlookupComponent } from './orghlookup/orghlookup.component';
import { OrghlookupSearchComponent } from './orghlookup/orghlookup-search/orghlookup-search.component';
export class LookupModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: LookupModule
        };
    }
}
LookupModule.decorators = [
    { type: NgModule, args: [{
                declarations: [CodeLookupComponent, CrudLookupComponent, BaselookupComponent, OrghlookupComponent, OrghlookupSearchComponent,
                    UserLookupComponent],
                imports: [
                    CommonModule,
                    FormsModule,
                    ReactiveFormsModule,
                    MatAutocompleteModule,
                    MatOptionModule,
                    MatChipsModule,
                    MatIconModule,
                    MatFormFieldModule,
                    GridModule,
                    MatTabsModule,
                    DXCDialogModule,
                    ButtonModule,
                    TreeModule,
                    DialogModule,
                    CheckboxModule,
                    DropdownModule,
                    TextinputModule,
                    LabelModule,
                    MatTabsModule,
                    MatSidenavModule,
                    MatTooltipModule
                ],
                exports: [CodeLookupComponent, CrudLookupComponent, UserLookupComponent, OrghlookupComponent],
                providers: [LookupService],
                entryComponents: [
                    CellrenderComponent,
                    SimplecellclickComponent
                ]
            },] }
];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibG9va3VwLm1vZHVsZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvbG9va3VwL2xvb2t1cC5tb2R1bGUudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0sMkJBQTJCLENBQUM7QUFDekQsT0FBTyxFQUFFLFdBQVcsRUFBRSxNQUFNLHlCQUF5QixDQUFDO0FBQ3RELE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxpQ0FBaUMsQ0FBQztBQUNsRSxPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0sK0JBQStCLENBQUM7QUFDL0QsT0FBTyxFQUFFLGNBQWMsRUFBRSxNQUFNLCtCQUErQixDQUFDO0FBQy9ELE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSx1QkFBdUIsQ0FBQztBQUNuRCxPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0sMkJBQTJCLENBQUM7QUFDekQsT0FBTyxFQUFFLFFBQVEsRUFBdUIsTUFBTSxlQUFlLENBQUM7QUFDOUQsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLGlCQUFpQixDQUFDO0FBQy9DLE9BQU8sRUFBRSxhQUFhLEVBQUUscUJBQXFCLEVBQUUsZUFBZSxFQUFFLGNBQWMsRUFBRSxhQUFhLEVBQUUsa0JBQWtCLEVBQUUsZ0JBQWdCLEVBQUUsZ0JBQWdCLEVBQUUsTUFBTSxtQkFBbUIsQ0FBQztBQUNqTCxPQUFPLEVBQUUsV0FBVyxFQUFFLG1CQUFtQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDbEUsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLHFCQUFxQixDQUFDO0FBQ2pELE9BQU8sRUFBRSxtQkFBbUIsRUFBRSxNQUFNLHlDQUF5QyxDQUFDO0FBQzlFLE9BQU8sRUFBRSx3QkFBd0IsRUFBRSxNQUFNLDJEQUEyRCxDQUFDO0FBQ3JHLE9BQU8sRUFBRSxhQUFhLEVBQUUsTUFBTSxzQ0FBc0MsQ0FBQztBQUNyRSxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSxtQ0FBbUMsQ0FBQztBQUN4RSxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSxtQ0FBbUMsQ0FBQztBQUN4RSxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSxtQ0FBbUMsQ0FBQztBQUN4RSxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sYUFBYSxDQUFDO0FBQzlDLE9BQU8sRUFBRSxtQkFBbUIsRUFBRSxNQUFNLG1DQUFtQyxDQUFDO0FBQ3hFLE9BQU8sRUFBRSxtQkFBbUIsRUFBRSxNQUFNLG1DQUFtQyxDQUFDO0FBQ3hFLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLDREQUE0RCxDQUFDO0FBbUN2RyxNQUFNLE9BQU8sWUFBWTs7OztJQUN2QixNQUFNLENBQUMsT0FBTztRQUNaLE9BQU87WUFDTCxRQUFRLEVBQUUsWUFBWTtTQUN2QixDQUFDO0lBQ0osQ0FBQzs7O1lBdENGLFFBQVEsU0FBQztnQkFDUixZQUFZLEVBQUUsQ0FBQyxtQkFBbUIsRUFBRSxtQkFBbUIsRUFBRSxtQkFBbUIsRUFBRSxtQkFBbUIsRUFBRSx5QkFBeUI7b0JBQ3pILG1CQUFtQixDQUFDO2dCQUN2QixPQUFPLEVBQUU7b0JBQ1AsWUFBWTtvQkFDWixXQUFXO29CQUNYLG1CQUFtQjtvQkFDbkIscUJBQXFCO29CQUNyQixlQUFlO29CQUNmLGNBQWM7b0JBQ2QsYUFBYTtvQkFDYixrQkFBa0I7b0JBQ2xCLFVBQVU7b0JBQ1YsYUFBYTtvQkFDYixlQUFlO29CQUNmLFlBQVk7b0JBQ1osVUFBVTtvQkFDVixZQUFZO29CQUNaLGNBQWM7b0JBQ2QsY0FBYztvQkFDZCxlQUFlO29CQUNmLFdBQVc7b0JBQ1gsYUFBYTtvQkFDYixnQkFBZ0I7b0JBQ2hCLGdCQUFnQjtpQkFDakI7Z0JBQ0QsT0FBTyxFQUFFLENBQUMsbUJBQW1CLEVBQUUsbUJBQW1CLEVBQUUsbUJBQW1CLEVBQUUsbUJBQW1CLENBQUM7Z0JBQzdGLFNBQVMsRUFBRSxDQUFDLGFBQWEsQ0FBQztnQkFDMUIsZUFBZSxFQUFFO29CQUNmLG1CQUFtQjtvQkFDbkIsd0JBQXdCO2lCQUN6QjthQUNGIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgRGlhbG9nTW9kdWxlIH0gZnJvbSAnLi8uLi9kaWFsb2cvZGlhbG9nLm1vZHVsZSc7XHJcbmltcG9ydCB7IExhYmVsTW9kdWxlIH0gZnJvbSAnLi8uLi9sYWJlbC9sYWJlbC5tb2R1bGUnO1xyXG5pbXBvcnQgeyBUZXh0aW5wdXRNb2R1bGUgfSBmcm9tICcuLy4uL3RleHRpbnB1dC90ZXh0aW5wdXQubW9kdWxlJztcclxuaW1wb3J0IHsgRHJvcGRvd25Nb2R1bGUgfSBmcm9tICcuLy4uL2Ryb3Bkb3duL2Ryb3Bkb3duLm1vZHVsZSc7XHJcbmltcG9ydCB7IENoZWNrYm94TW9kdWxlIH0gZnJvbSAnLi8uLi9jaGVja2JveC9jaGVja2JveC5tb2R1bGUnO1xyXG5pbXBvcnQgeyBUcmVlTW9kdWxlIH0gZnJvbSAnLi8uLi90cmVlL3RyZWUubW9kdWxlJztcclxuaW1wb3J0IHsgQnV0dG9uTW9kdWxlIH0gZnJvbSAnLi8uLi9idXR0b24vYnV0dG9uLm1vZHVsZSc7XHJcbmltcG9ydCB7IE5nTW9kdWxlLCBNb2R1bGVXaXRoUHJvdmlkZXJzIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IENvbW1vbk1vZHVsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbic7XHJcbmltcG9ydCB7IE1hdFRhYnNNb2R1bGUsIE1hdEF1dG9jb21wbGV0ZU1vZHVsZSwgTWF0T3B0aW9uTW9kdWxlLCBNYXRDaGlwc01vZHVsZSwgTWF0SWNvbk1vZHVsZSwgTWF0Rm9ybUZpZWxkTW9kdWxlLCBNYXRTaWRlbmF2TW9kdWxlLCBNYXRUb29sdGlwTW9kdWxlIH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwnO1xyXG5pbXBvcnQgeyBGb3Jtc01vZHVsZSwgUmVhY3RpdmVGb3Jtc01vZHVsZSB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgR3JpZE1vZHVsZSB9IGZyb20gJy4uL2dyaWQvZ3JpZC5tb2R1bGUnO1xyXG5pbXBvcnQgeyBDZWxscmVuZGVyQ29tcG9uZW50IH0gZnJvbSAnLi4vZ3JpZC9jZWxscmVuZGVyL2NlbGxyZW5kZXIuY29tcG9uZW50JztcclxuaW1wb3J0IHsgU2ltcGxlY2VsbGNsaWNrQ29tcG9uZW50IH0gZnJvbSAnLi4vZ3JpZC9zaW1wbGVjZWxsY2xpY2tyZW5kZXJlci9zaW1wbGVjZWxsY2xpY2suY29tcG9uZW50JztcclxuaW1wb3J0IHsgTG9va3VwU2VydmljZSB9IGZyb20gJy4uLy4uL3NlcnZpY2VzL2xvb2t1cC9sb29rdXAuc2VydmljZSc7XHJcbmltcG9ydCB7IEJhc2Vsb29rdXBDb21wb25lbnQgfSBmcm9tICcuL2Jhc2Vsb29rdXAvYmFzZWxvb2t1cC5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBDb2RlTG9va3VwQ29tcG9uZW50IH0gZnJvbSAnLi9jb2RlbG9va3VwL2NvZGVsb29rdXAuY29tcG9uZW50JztcclxuaW1wb3J0IHsgQ3J1ZExvb2t1cENvbXBvbmVudCB9IGZyb20gJy4vY3J1ZGxvb2t1cC9jcnVkbG9va3VwLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IERYQ0RpYWxvZ01vZHVsZSB9IGZyb20gJ2R4Yy1uZ3gtY2RrJztcclxuaW1wb3J0IHsgVXNlckxvb2t1cENvbXBvbmVudCB9IGZyb20gJy4vdXNlcmxvb2t1cC91c2VybG9va3VwLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IE9yZ2hsb29rdXBDb21wb25lbnQgfSBmcm9tICcuL29yZ2hsb29rdXAvb3JnaGxvb2t1cC5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBPcmdobG9va3VwU2VhcmNoQ29tcG9uZW50IH0gZnJvbSAnLi9vcmdobG9va3VwL29yZ2hsb29rdXAtc2VhcmNoL29yZ2hsb29rdXAtc2VhcmNoLmNvbXBvbmVudCc7XHJcblxyXG5ATmdNb2R1bGUoe1xyXG4gIGRlY2xhcmF0aW9uczogW0NvZGVMb29rdXBDb21wb25lbnQsIENydWRMb29rdXBDb21wb25lbnQsIEJhc2Vsb29rdXBDb21wb25lbnQsIE9yZ2hsb29rdXBDb21wb25lbnQsIE9yZ2hsb29rdXBTZWFyY2hDb21wb25lbnQsXHJcbiAgICAgVXNlckxvb2t1cENvbXBvbmVudF0sXHJcbiAgaW1wb3J0czogW1xyXG4gICAgQ29tbW9uTW9kdWxlLFxyXG4gICAgRm9ybXNNb2R1bGUsXHJcbiAgICBSZWFjdGl2ZUZvcm1zTW9kdWxlLFxyXG4gICAgTWF0QXV0b2NvbXBsZXRlTW9kdWxlLFxyXG4gICAgTWF0T3B0aW9uTW9kdWxlLFxyXG4gICAgTWF0Q2hpcHNNb2R1bGUsXHJcbiAgICBNYXRJY29uTW9kdWxlLFxyXG4gICAgTWF0Rm9ybUZpZWxkTW9kdWxlLFxyXG4gICAgR3JpZE1vZHVsZSxcclxuICAgIE1hdFRhYnNNb2R1bGUsXHJcbiAgICBEWENEaWFsb2dNb2R1bGUsXHJcbiAgICBCdXR0b25Nb2R1bGUsXHJcbiAgICBUcmVlTW9kdWxlLFxyXG4gICAgRGlhbG9nTW9kdWxlLFxyXG4gICAgQ2hlY2tib3hNb2R1bGUsXHJcbiAgICBEcm9wZG93bk1vZHVsZSxcclxuICAgIFRleHRpbnB1dE1vZHVsZSxcclxuICAgIExhYmVsTW9kdWxlLFxyXG4gICAgTWF0VGFic01vZHVsZSxcclxuICAgIE1hdFNpZGVuYXZNb2R1bGUsXHJcbiAgICBNYXRUb29sdGlwTW9kdWxlXHJcbiAgXSxcclxuICBleHBvcnRzOiBbQ29kZUxvb2t1cENvbXBvbmVudCwgQ3J1ZExvb2t1cENvbXBvbmVudCwgVXNlckxvb2t1cENvbXBvbmVudCwgT3JnaGxvb2t1cENvbXBvbmVudF0sXHJcbiAgcHJvdmlkZXJzOiBbTG9va3VwU2VydmljZV0sXHJcbiAgZW50cnlDb21wb25lbnRzOiBbXHJcbiAgICBDZWxscmVuZGVyQ29tcG9uZW50LFxyXG4gICAgU2ltcGxlY2VsbGNsaWNrQ29tcG9uZW50XHJcbiAgXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgTG9va3VwTW9kdWxlIHtcclxuICBzdGF0aWMgZm9yUm9vdCgpOiBNb2R1bGVXaXRoUHJvdmlkZXJzIHtcclxuICAgIHJldHVybiB7XHJcbiAgICAgIG5nTW9kdWxlOiBMb29rdXBNb2R1bGVcclxuICAgIH07XHJcbiAgfVxyXG59XHJcbiJdfQ==