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
import { LookupService } from '../../services/lookup/lookup.service';
import { BaselookupComponent } from './baselookup/baselookup.component';
import { CodeLookupComponent } from './codelookup/codelookup.component';
import { DXCDialogModule } from 'dxc-ngx-cdk';
import { UserLookupComponent } from './userlookup/userlookup.component';
import { OrghlookupComponent } from './orghlookup/orghlookup.component';
import { OrghlookupSearchComponent } from './orghlookup/orghlookup-search/orghlookup-search.component';
var LookupModule = /** @class */ (function () {
    function LookupModule() {
    }
    /**
     * @return {?}
     */
    LookupModule.forRoot = /**
     * @return {?}
     */
    function () {
        return {
            ngModule: LookupModule
        };
    };
    LookupModule.decorators = [
        { type: NgModule, args: [{
                    declarations: [CodeLookupComponent, BaselookupComponent, OrghlookupComponent, OrghlookupSearchComponent,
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
                    exports: [CodeLookupComponent, UserLookupComponent, OrghlookupComponent],
                    providers: [LookupService],
                    entryComponents: [
                        CellrenderComponent
                    ]
                },] }
    ];
    return LookupModule;
}());
export { LookupModule };
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibG9va3VwLm1vZHVsZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9sb29rdXAvbG9va3VwLm1vZHVsZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSwyQkFBMkIsQ0FBQztBQUN6RCxPQUFPLEVBQUUsV0FBVyxFQUFFLE1BQU0seUJBQXlCLENBQUM7QUFDdEQsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLGlDQUFpQyxDQUFDO0FBQ2xFLE9BQU8sRUFBRSxjQUFjLEVBQUUsTUFBTSwrQkFBK0IsQ0FBQztBQUMvRCxPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0sK0JBQStCLENBQUM7QUFDL0QsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLHVCQUF1QixDQUFDO0FBQ25ELE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSwyQkFBMkIsQ0FBQztBQUN6RCxPQUFPLEVBQUUsUUFBUSxFQUF1QixNQUFNLGVBQWUsQ0FBQztBQUM5RCxPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0saUJBQWlCLENBQUM7QUFDL0MsT0FBTyxFQUFFLGFBQWEsRUFBRSxxQkFBcUIsRUFBRSxlQUFlLEVBQUUsY0FBYyxFQUFFLGFBQWEsRUFBRSxrQkFBa0IsRUFBRSxnQkFBZ0IsRUFBRSxnQkFBZ0IsRUFBRSxNQUFNLG1CQUFtQixDQUFDO0FBQ2pMLE9BQU8sRUFBRSxXQUFXLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUNsRSxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0scUJBQXFCLENBQUM7QUFDakQsT0FBTyxFQUFFLG1CQUFtQixFQUFFLE1BQU0seUNBQXlDLENBQUM7QUFDOUUsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLHNDQUFzQyxDQUFDO0FBQ3JFLE9BQU8sRUFBRSxtQkFBbUIsRUFBRSxNQUFNLG1DQUFtQyxDQUFDO0FBQ3hFLE9BQU8sRUFBRSxtQkFBbUIsRUFBRSxNQUFNLG1DQUFtQyxDQUFDO0FBQ3hFLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxhQUFhLENBQUM7QUFDOUMsT0FBTyxFQUFFLG1CQUFtQixFQUFFLE1BQU0sbUNBQW1DLENBQUM7QUFDeEUsT0FBTyxFQUFFLG1CQUFtQixFQUFFLE1BQU0sbUNBQW1DLENBQUM7QUFDeEUsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0sNERBQTRELENBQUM7QUFFdkc7SUFBQTtJQXNDQSxDQUFDOzs7O0lBTFEsb0JBQU87OztJQUFkO1FBQ0UsT0FBTztZQUNMLFFBQVEsRUFBRSxZQUFZO1NBQ3ZCLENBQUM7SUFDSixDQUFDOztnQkFyQ0YsUUFBUSxTQUFDO29CQUNSLFlBQVksRUFBRSxDQUFDLG1CQUFtQixFQUFFLG1CQUFtQixFQUFFLG1CQUFtQixFQUFFLHlCQUF5Qjt3QkFDcEcsbUJBQW1CLENBQUM7b0JBQ3ZCLE9BQU8sRUFBRTt3QkFDUCxZQUFZO3dCQUNaLFdBQVc7d0JBQ1gsbUJBQW1CO3dCQUNuQixxQkFBcUI7d0JBQ3JCLGVBQWU7d0JBQ2YsY0FBYzt3QkFDZCxhQUFhO3dCQUNiLGtCQUFrQjt3QkFDbEIsVUFBVTt3QkFDVixhQUFhO3dCQUNiLGVBQWU7d0JBQ2YsWUFBWTt3QkFDWixVQUFVO3dCQUNWLFlBQVk7d0JBQ1osY0FBYzt3QkFDZCxjQUFjO3dCQUNkLGVBQWU7d0JBQ2YsV0FBVzt3QkFDWCxhQUFhO3dCQUNiLGdCQUFnQjt3QkFDaEIsZ0JBQWdCO3FCQUNqQjtvQkFDRCxPQUFPLEVBQUUsQ0FBQyxtQkFBbUIsRUFBRSxtQkFBbUIsRUFBRSxtQkFBbUIsQ0FBQztvQkFDeEUsU0FBUyxFQUFFLENBQUMsYUFBYSxDQUFDO29CQUMxQixlQUFlLEVBQUU7d0JBQ2YsbUJBQW1CO3FCQUNwQjtpQkFDRjs7SUFPRCxtQkFBQztDQUFBLEFBdENELElBc0NDO1NBTlksWUFBWSIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IERpYWxvZ01vZHVsZSB9IGZyb20gJy4vLi4vZGlhbG9nL2RpYWxvZy5tb2R1bGUnO1xyXG5pbXBvcnQgeyBMYWJlbE1vZHVsZSB9IGZyb20gJy4vLi4vbGFiZWwvbGFiZWwubW9kdWxlJztcclxuaW1wb3J0IHsgVGV4dGlucHV0TW9kdWxlIH0gZnJvbSAnLi8uLi90ZXh0aW5wdXQvdGV4dGlucHV0Lm1vZHVsZSc7XHJcbmltcG9ydCB7IERyb3Bkb3duTW9kdWxlIH0gZnJvbSAnLi8uLi9kcm9wZG93bi9kcm9wZG93bi5tb2R1bGUnO1xyXG5pbXBvcnQgeyBDaGVja2JveE1vZHVsZSB9IGZyb20gJy4vLi4vY2hlY2tib3gvY2hlY2tib3gubW9kdWxlJztcclxuaW1wb3J0IHsgVHJlZU1vZHVsZSB9IGZyb20gJy4vLi4vdHJlZS90cmVlLm1vZHVsZSc7XHJcbmltcG9ydCB7IEJ1dHRvbk1vZHVsZSB9IGZyb20gJy4vLi4vYnV0dG9uL2J1dHRvbi5tb2R1bGUnO1xyXG5pbXBvcnQgeyBOZ01vZHVsZSwgTW9kdWxlV2l0aFByb3ZpZGVycyB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBDb21tb25Nb2R1bGUgfSBmcm9tICdAYW5ndWxhci9jb21tb24nO1xyXG5pbXBvcnQgeyBNYXRUYWJzTW9kdWxlLCBNYXRBdXRvY29tcGxldGVNb2R1bGUsIE1hdE9wdGlvbk1vZHVsZSwgTWF0Q2hpcHNNb2R1bGUsIE1hdEljb25Nb2R1bGUsIE1hdEZvcm1GaWVsZE1vZHVsZSwgTWF0U2lkZW5hdk1vZHVsZSwgTWF0VG9vbHRpcE1vZHVsZSB9IGZyb20gJ0Bhbmd1bGFyL21hdGVyaWFsJztcclxuaW1wb3J0IHsgRm9ybXNNb2R1bGUsIFJlYWN0aXZlRm9ybXNNb2R1bGUgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcbmltcG9ydCB7IEdyaWRNb2R1bGUgfSBmcm9tICcuLi9ncmlkL2dyaWQubW9kdWxlJztcclxuaW1wb3J0IHsgQ2VsbHJlbmRlckNvbXBvbmVudCB9IGZyb20gJy4uL2dyaWQvY2VsbHJlbmRlci9jZWxscmVuZGVyLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IExvb2t1cFNlcnZpY2UgfSBmcm9tICcuLi8uLi9zZXJ2aWNlcy9sb29rdXAvbG9va3VwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBCYXNlbG9va3VwQ29tcG9uZW50IH0gZnJvbSAnLi9iYXNlbG9va3VwL2Jhc2Vsb29rdXAuY29tcG9uZW50JztcclxuaW1wb3J0IHsgQ29kZUxvb2t1cENvbXBvbmVudCB9IGZyb20gJy4vY29kZWxvb2t1cC9jb2RlbG9va3VwLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IERYQ0RpYWxvZ01vZHVsZSB9IGZyb20gJ2R4Yy1uZ3gtY2RrJztcclxuaW1wb3J0IHsgVXNlckxvb2t1cENvbXBvbmVudCB9IGZyb20gJy4vdXNlcmxvb2t1cC91c2VybG9va3VwLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IE9yZ2hsb29rdXBDb21wb25lbnQgfSBmcm9tICcuL29yZ2hsb29rdXAvb3JnaGxvb2t1cC5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBPcmdobG9va3VwU2VhcmNoQ29tcG9uZW50IH0gZnJvbSAnLi9vcmdobG9va3VwL29yZ2hsb29rdXAtc2VhcmNoL29yZ2hsb29rdXAtc2VhcmNoLmNvbXBvbmVudCc7XHJcblxyXG5ATmdNb2R1bGUoe1xyXG4gIGRlY2xhcmF0aW9uczogW0NvZGVMb29rdXBDb21wb25lbnQsIEJhc2Vsb29rdXBDb21wb25lbnQsIE9yZ2hsb29rdXBDb21wb25lbnQsIE9yZ2hsb29rdXBTZWFyY2hDb21wb25lbnQsXHJcbiAgICAgVXNlckxvb2t1cENvbXBvbmVudF0sXHJcbiAgaW1wb3J0czogW1xyXG4gICAgQ29tbW9uTW9kdWxlLFxyXG4gICAgRm9ybXNNb2R1bGUsXHJcbiAgICBSZWFjdGl2ZUZvcm1zTW9kdWxlLFxyXG4gICAgTWF0QXV0b2NvbXBsZXRlTW9kdWxlLFxyXG4gICAgTWF0T3B0aW9uTW9kdWxlLFxyXG4gICAgTWF0Q2hpcHNNb2R1bGUsXHJcbiAgICBNYXRJY29uTW9kdWxlLFxyXG4gICAgTWF0Rm9ybUZpZWxkTW9kdWxlLFxyXG4gICAgR3JpZE1vZHVsZSxcclxuICAgIE1hdFRhYnNNb2R1bGUsXHJcbiAgICBEWENEaWFsb2dNb2R1bGUsXHJcbiAgICBCdXR0b25Nb2R1bGUsXHJcbiAgICBUcmVlTW9kdWxlLFxyXG4gICAgRGlhbG9nTW9kdWxlLFxyXG4gICAgQ2hlY2tib3hNb2R1bGUsXHJcbiAgICBEcm9wZG93bk1vZHVsZSxcclxuICAgIFRleHRpbnB1dE1vZHVsZSxcclxuICAgIExhYmVsTW9kdWxlLFxyXG4gICAgTWF0VGFic01vZHVsZSxcclxuICAgIE1hdFNpZGVuYXZNb2R1bGUsXHJcbiAgICBNYXRUb29sdGlwTW9kdWxlXHJcbiAgXSxcclxuICBleHBvcnRzOiBbQ29kZUxvb2t1cENvbXBvbmVudCwgVXNlckxvb2t1cENvbXBvbmVudCwgT3JnaGxvb2t1cENvbXBvbmVudF0sXHJcbiAgcHJvdmlkZXJzOiBbTG9va3VwU2VydmljZV0sXHJcbiAgZW50cnlDb21wb25lbnRzOiBbXHJcbiAgICBDZWxscmVuZGVyQ29tcG9uZW50XHJcbiAgXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgTG9va3VwTW9kdWxlIHtcclxuICBzdGF0aWMgZm9yUm9vdCgpOiBNb2R1bGVXaXRoUHJvdmlkZXJzIHtcclxuICAgIHJldHVybiB7XHJcbiAgICAgIG5nTW9kdWxlOiBMb29rdXBNb2R1bGVcclxuICAgIH07XHJcbiAgfVxyXG59XHJcbiJdfQ==