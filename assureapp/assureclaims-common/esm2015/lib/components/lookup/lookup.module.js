/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/lookup/lookup.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { LabelModule } from './../label/label.module';
import { TextinputModule } from './../textinput/textinput.module';
import { DropdownModule } from './../dropdown/dropdown.module';
import { CheckboxModule } from './../checkbox/checkbox.module';
import { TreeModule } from './../tree/tree.module';
import { ButtonModule } from './../button/button.module';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTabsModule, MatAutocompleteModule, MatOptionModule, MatChipsModule, MatIconModule, MatFormFieldModule, MatSidenavModule } from '@angular/material';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { GridModule } from '../grid/grid.module';
import { LookupService } from '../../services/lookup/lookup.service';
import { BaselookupComponent } from './baselookup/baselookup.component';
import { CodeLookupComponent } from './codelookup/codelookup.component';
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
                declarations: [CodeLookupComponent, BaselookupComponent, OrghlookupComponent, OrghlookupSearchComponent, UserLookupComponent],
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
                    CheckboxModule,
                    DropdownModule,
                    TextinputModule,
                    LabelModule,
                    MatTabsModule,
                    MatSidenavModule
                ],
                exports: [CodeLookupComponent, UserLookupComponent, OrghlookupComponent],
                providers: [LookupService]
            },] }
];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibG9va3VwLm1vZHVsZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9sb29rdXAvbG9va3VwLm1vZHVsZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxXQUFXLEVBQUUsTUFBTSx5QkFBeUIsQ0FBQztBQUN0RCxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0saUNBQWlDLENBQUM7QUFDbEUsT0FBTyxFQUFFLGNBQWMsRUFBRSxNQUFNLCtCQUErQixDQUFDO0FBQy9ELE9BQU8sRUFBRSxjQUFjLEVBQUUsTUFBTSwrQkFBK0IsQ0FBQztBQUMvRCxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sdUJBQXVCLENBQUM7QUFDbkQsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLDJCQUEyQixDQUFDO0FBQ3pELE9BQU8sRUFBRSxRQUFRLEVBQXVCLE1BQU0sZUFBZSxDQUFDO0FBQzlELE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSxpQkFBaUIsQ0FBQztBQUMvQyxPQUFPLEVBQUUsYUFBYSxFQUFFLHFCQUFxQixFQUFFLGVBQWUsRUFBRSxjQUFjLEVBQUUsYUFBYSxFQUFFLGtCQUFrQixFQUFFLGdCQUFnQixFQUFFLE1BQU0sbUJBQW1CLENBQUM7QUFDL0osT0FBTyxFQUFFLFdBQVcsRUFBRSxtQkFBbUIsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ2xFLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxxQkFBcUIsQ0FBQztBQUNqRCxPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0sc0NBQXNDLENBQUM7QUFDckUsT0FBTyxFQUFFLG1CQUFtQixFQUFFLE1BQU0sbUNBQW1DLENBQUM7QUFDeEUsT0FBTyxFQUFFLG1CQUFtQixFQUFFLE1BQU0sbUNBQW1DLENBQUM7QUFDeEUsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLGFBQWEsQ0FBQztBQUM5QyxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSxtQ0FBbUMsQ0FBQztBQUN4RSxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSxtQ0FBbUMsQ0FBQztBQUN4RSxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSw0REFBNEQsQ0FBQztBQTRCdkcsTUFBTSxPQUFPLFlBQVk7Ozs7SUFDdkIsTUFBTSxDQUFDLE9BQU87UUFDWixPQUFPO1lBQ0wsUUFBUSxFQUFFLFlBQVk7U0FDdkIsQ0FBQztJQUNKLENBQUM7OztZQS9CRixRQUFRLFNBQUM7Z0JBQ1IsWUFBWSxFQUFFLENBQUMsbUJBQW1CLEVBQUUsbUJBQW1CLEVBQUUsbUJBQW1CLEVBQUUseUJBQXlCLEVBQUUsbUJBQW1CLENBQUM7Z0JBQzdILE9BQU8sRUFBRTtvQkFDUCxZQUFZO29CQUNaLFdBQVc7b0JBQ1gsbUJBQW1CO29CQUNuQixxQkFBcUI7b0JBQ3JCLGVBQWU7b0JBQ2YsY0FBYztvQkFDZCxhQUFhO29CQUNiLGtCQUFrQjtvQkFDbEIsVUFBVTtvQkFDVixhQUFhO29CQUNiLGVBQWU7b0JBQ2YsWUFBWTtvQkFDWixVQUFVO29CQUNWLGNBQWM7b0JBQ2QsY0FBYztvQkFDZCxlQUFlO29CQUNmLFdBQVc7b0JBQ1gsYUFBYTtvQkFDYixnQkFBZ0I7aUJBQ2pCO2dCQUNELE9BQU8sRUFBRSxDQUFDLG1CQUFtQixFQUFFLG1CQUFtQixFQUFFLG1CQUFtQixDQUFDO2dCQUN4RSxTQUFTLEVBQUUsQ0FBQyxhQUFhLENBQUM7YUFDM0IiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBMYWJlbE1vZHVsZSB9IGZyb20gJy4vLi4vbGFiZWwvbGFiZWwubW9kdWxlJztcclxuaW1wb3J0IHsgVGV4dGlucHV0TW9kdWxlIH0gZnJvbSAnLi8uLi90ZXh0aW5wdXQvdGV4dGlucHV0Lm1vZHVsZSc7XHJcbmltcG9ydCB7IERyb3Bkb3duTW9kdWxlIH0gZnJvbSAnLi8uLi9kcm9wZG93bi9kcm9wZG93bi5tb2R1bGUnO1xyXG5pbXBvcnQgeyBDaGVja2JveE1vZHVsZSB9IGZyb20gJy4vLi4vY2hlY2tib3gvY2hlY2tib3gubW9kdWxlJztcclxuaW1wb3J0IHsgVHJlZU1vZHVsZSB9IGZyb20gJy4vLi4vdHJlZS90cmVlLm1vZHVsZSc7XHJcbmltcG9ydCB7IEJ1dHRvbk1vZHVsZSB9IGZyb20gJy4vLi4vYnV0dG9uL2J1dHRvbi5tb2R1bGUnO1xyXG5pbXBvcnQgeyBOZ01vZHVsZSwgTW9kdWxlV2l0aFByb3ZpZGVycyB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBDb21tb25Nb2R1bGUgfSBmcm9tICdAYW5ndWxhci9jb21tb24nO1xyXG5pbXBvcnQgeyBNYXRUYWJzTW9kdWxlLCBNYXRBdXRvY29tcGxldGVNb2R1bGUsIE1hdE9wdGlvbk1vZHVsZSwgTWF0Q2hpcHNNb2R1bGUsIE1hdEljb25Nb2R1bGUsIE1hdEZvcm1GaWVsZE1vZHVsZSwgTWF0U2lkZW5hdk1vZHVsZSB9IGZyb20gJ0Bhbmd1bGFyL21hdGVyaWFsJztcclxuaW1wb3J0IHsgRm9ybXNNb2R1bGUsIFJlYWN0aXZlRm9ybXNNb2R1bGUgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcbmltcG9ydCB7IEdyaWRNb2R1bGUgfSBmcm9tICcuLi9ncmlkL2dyaWQubW9kdWxlJztcclxuaW1wb3J0IHsgTG9va3VwU2VydmljZSB9IGZyb20gJy4uLy4uL3NlcnZpY2VzL2xvb2t1cC9sb29rdXAuc2VydmljZSc7XHJcbmltcG9ydCB7IEJhc2Vsb29rdXBDb21wb25lbnQgfSBmcm9tICcuL2Jhc2Vsb29rdXAvYmFzZWxvb2t1cC5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBDb2RlTG9va3VwQ29tcG9uZW50IH0gZnJvbSAnLi9jb2RlbG9va3VwL2NvZGVsb29rdXAuY29tcG9uZW50JztcclxuaW1wb3J0IHsgRFhDRGlhbG9nTW9kdWxlIH0gZnJvbSAnZHhjLW5neC1jZGsnO1xyXG5pbXBvcnQgeyBVc2VyTG9va3VwQ29tcG9uZW50IH0gZnJvbSAnLi91c2VybG9va3VwL3VzZXJsb29rdXAuY29tcG9uZW50JztcclxuaW1wb3J0IHsgT3JnaGxvb2t1cENvbXBvbmVudCB9IGZyb20gJy4vb3JnaGxvb2t1cC9vcmdobG9va3VwLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IE9yZ2hsb29rdXBTZWFyY2hDb21wb25lbnQgfSBmcm9tICcuL29yZ2hsb29rdXAvb3JnaGxvb2t1cC1zZWFyY2gvb3JnaGxvb2t1cC1zZWFyY2guY29tcG9uZW50JztcclxuXHJcbkBOZ01vZHVsZSh7XHJcbiAgZGVjbGFyYXRpb25zOiBbQ29kZUxvb2t1cENvbXBvbmVudCwgQmFzZWxvb2t1cENvbXBvbmVudCwgT3JnaGxvb2t1cENvbXBvbmVudCwgT3JnaGxvb2t1cFNlYXJjaENvbXBvbmVudCwgVXNlckxvb2t1cENvbXBvbmVudF0sXHJcbiAgaW1wb3J0czogW1xyXG4gICAgQ29tbW9uTW9kdWxlLFxyXG4gICAgRm9ybXNNb2R1bGUsXHJcbiAgICBSZWFjdGl2ZUZvcm1zTW9kdWxlLFxyXG4gICAgTWF0QXV0b2NvbXBsZXRlTW9kdWxlLFxyXG4gICAgTWF0T3B0aW9uTW9kdWxlLFxyXG4gICAgTWF0Q2hpcHNNb2R1bGUsXHJcbiAgICBNYXRJY29uTW9kdWxlLFxyXG4gICAgTWF0Rm9ybUZpZWxkTW9kdWxlLFxyXG4gICAgR3JpZE1vZHVsZSxcclxuICAgIE1hdFRhYnNNb2R1bGUsXHJcbiAgICBEWENEaWFsb2dNb2R1bGUsXHJcbiAgICBCdXR0b25Nb2R1bGUsXHJcbiAgICBUcmVlTW9kdWxlLFxyXG4gICAgQ2hlY2tib3hNb2R1bGUsXHJcbiAgICBEcm9wZG93bk1vZHVsZSxcclxuICAgIFRleHRpbnB1dE1vZHVsZSxcclxuICAgIExhYmVsTW9kdWxlLFxyXG4gICAgTWF0VGFic01vZHVsZSxcclxuICAgIE1hdFNpZGVuYXZNb2R1bGVcclxuICBdLFxyXG4gIGV4cG9ydHM6IFtDb2RlTG9va3VwQ29tcG9uZW50LCBVc2VyTG9va3VwQ29tcG9uZW50LCBPcmdobG9va3VwQ29tcG9uZW50XSxcclxuICBwcm92aWRlcnM6IFtMb29rdXBTZXJ2aWNlXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgTG9va3VwTW9kdWxlIHtcclxuICBzdGF0aWMgZm9yUm9vdCgpOiBNb2R1bGVXaXRoUHJvdmlkZXJzIHtcclxuICAgIHJldHVybiB7XHJcbiAgICAgIG5nTW9kdWxlOiBMb29rdXBNb2R1bGVcclxuICAgIH07XHJcbiAgfVxyXG59XHJcbiJdfQ==