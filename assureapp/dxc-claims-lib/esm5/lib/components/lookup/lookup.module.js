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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibG9va3VwLm1vZHVsZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvbG9va3VwL2xvb2t1cC5tb2R1bGUudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0sMkJBQTJCLENBQUM7QUFDekQsT0FBTyxFQUFFLFdBQVcsRUFBRSxNQUFNLHlCQUF5QixDQUFDO0FBQ3RELE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxpQ0FBaUMsQ0FBQztBQUNsRSxPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0sK0JBQStCLENBQUM7QUFDL0QsT0FBTyxFQUFFLGNBQWMsRUFBRSxNQUFNLCtCQUErQixDQUFDO0FBQy9ELE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSx1QkFBdUIsQ0FBQztBQUNuRCxPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0sMkJBQTJCLENBQUM7QUFDekQsT0FBTyxFQUFFLFFBQVEsRUFBdUIsTUFBTSxlQUFlLENBQUM7QUFDOUQsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLGlCQUFpQixDQUFDO0FBQy9DLE9BQU8sRUFBRSxhQUFhLEVBQUUscUJBQXFCLEVBQUUsZUFBZSxFQUFFLGNBQWMsRUFBRSxhQUFhLEVBQUUsa0JBQWtCLEVBQUUsZ0JBQWdCLEVBQUUsZ0JBQWdCLEVBQUUsTUFBTSxtQkFBbUIsQ0FBQztBQUNqTCxPQUFPLEVBQUUsV0FBVyxFQUFFLG1CQUFtQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDbEUsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLHFCQUFxQixDQUFDO0FBQ2pELE9BQU8sRUFBRSxtQkFBbUIsRUFBRSxNQUFNLHlDQUF5QyxDQUFDO0FBQzlFLE9BQU8sRUFBRSxhQUFhLEVBQUUsTUFBTSxzQ0FBc0MsQ0FBQztBQUNyRSxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSxtQ0FBbUMsQ0FBQztBQUN4RSxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSxtQ0FBbUMsQ0FBQztBQUN4RSxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sYUFBYSxDQUFDO0FBQzlDLE9BQU8sRUFBRSxtQkFBbUIsRUFBRSxNQUFNLG1DQUFtQyxDQUFDO0FBQ3hFLE9BQU8sRUFBRSxtQkFBbUIsRUFBRSxNQUFNLG1DQUFtQyxDQUFDO0FBQ3hFLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLDREQUE0RCxDQUFDO0FBRXZHO0lBQUE7SUFzQ0EsQ0FBQzs7OztJQUxRLG9CQUFPOzs7SUFBZDtRQUNFLE9BQU87WUFDTCxRQUFRLEVBQUUsWUFBWTtTQUN2QixDQUFDO0lBQ0osQ0FBQzs7Z0JBckNGLFFBQVEsU0FBQztvQkFDUixZQUFZLEVBQUUsQ0FBQyxtQkFBbUIsRUFBRSxtQkFBbUIsRUFBRSxtQkFBbUIsRUFBRSx5QkFBeUI7d0JBQ3BHLG1CQUFtQixDQUFDO29CQUN2QixPQUFPLEVBQUU7d0JBQ1AsWUFBWTt3QkFDWixXQUFXO3dCQUNYLG1CQUFtQjt3QkFDbkIscUJBQXFCO3dCQUNyQixlQUFlO3dCQUNmLGNBQWM7d0JBQ2QsYUFBYTt3QkFDYixrQkFBa0I7d0JBQ2xCLFVBQVU7d0JBQ1YsYUFBYTt3QkFDYixlQUFlO3dCQUNmLFlBQVk7d0JBQ1osVUFBVTt3QkFDVixZQUFZO3dCQUNaLGNBQWM7d0JBQ2QsY0FBYzt3QkFDZCxlQUFlO3dCQUNmLFdBQVc7d0JBQ1gsYUFBYTt3QkFDYixnQkFBZ0I7d0JBQ2hCLGdCQUFnQjtxQkFDakI7b0JBQ0QsT0FBTyxFQUFFLENBQUMsbUJBQW1CLEVBQUUsbUJBQW1CLEVBQUUsbUJBQW1CLENBQUM7b0JBQ3hFLFNBQVMsRUFBRSxDQUFDLGFBQWEsQ0FBQztvQkFDMUIsZUFBZSxFQUFFO3dCQUNmLG1CQUFtQjtxQkFDcEI7aUJBQ0Y7O0lBT0QsbUJBQUM7Q0FBQSxBQXRDRCxJQXNDQztTQU5ZLFlBQVkiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBEaWFsb2dNb2R1bGUgfSBmcm9tICcuLy4uL2RpYWxvZy9kaWFsb2cubW9kdWxlJztcclxuaW1wb3J0IHsgTGFiZWxNb2R1bGUgfSBmcm9tICcuLy4uL2xhYmVsL2xhYmVsLm1vZHVsZSc7XHJcbmltcG9ydCB7IFRleHRpbnB1dE1vZHVsZSB9IGZyb20gJy4vLi4vdGV4dGlucHV0L3RleHRpbnB1dC5tb2R1bGUnO1xyXG5pbXBvcnQgeyBEcm9wZG93bk1vZHVsZSB9IGZyb20gJy4vLi4vZHJvcGRvd24vZHJvcGRvd24ubW9kdWxlJztcclxuaW1wb3J0IHsgQ2hlY2tib3hNb2R1bGUgfSBmcm9tICcuLy4uL2NoZWNrYm94L2NoZWNrYm94Lm1vZHVsZSc7XHJcbmltcG9ydCB7IFRyZWVNb2R1bGUgfSBmcm9tICcuLy4uL3RyZWUvdHJlZS5tb2R1bGUnO1xyXG5pbXBvcnQgeyBCdXR0b25Nb2R1bGUgfSBmcm9tICcuLy4uL2J1dHRvbi9idXR0b24ubW9kdWxlJztcclxuaW1wb3J0IHsgTmdNb2R1bGUsIE1vZHVsZVdpdGhQcm92aWRlcnMgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgQ29tbW9uTW9kdWxlIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uJztcclxuaW1wb3J0IHsgTWF0VGFic01vZHVsZSwgTWF0QXV0b2NvbXBsZXRlTW9kdWxlLCBNYXRPcHRpb25Nb2R1bGUsIE1hdENoaXBzTW9kdWxlLCBNYXRJY29uTW9kdWxlLCBNYXRGb3JtRmllbGRNb2R1bGUsIE1hdFNpZGVuYXZNb2R1bGUsIE1hdFRvb2x0aXBNb2R1bGUgfSBmcm9tICdAYW5ndWxhci9tYXRlcmlhbCc7XHJcbmltcG9ydCB7IEZvcm1zTW9kdWxlLCBSZWFjdGl2ZUZvcm1zTW9kdWxlIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBHcmlkTW9kdWxlIH0gZnJvbSAnLi4vZ3JpZC9ncmlkLm1vZHVsZSc7XHJcbmltcG9ydCB7IENlbGxyZW5kZXJDb21wb25lbnQgfSBmcm9tICcuLi9ncmlkL2NlbGxyZW5kZXIvY2VsbHJlbmRlci5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBMb29rdXBTZXJ2aWNlIH0gZnJvbSAnLi4vLi4vc2VydmljZXMvbG9va3VwL2xvb2t1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgQmFzZWxvb2t1cENvbXBvbmVudCB9IGZyb20gJy4vYmFzZWxvb2t1cC9iYXNlbG9va3VwLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IENvZGVMb29rdXBDb21wb25lbnQgfSBmcm9tICcuL2NvZGVsb29rdXAvY29kZWxvb2t1cC5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBEWENEaWFsb2dNb2R1bGUgfSBmcm9tICdkeGMtbmd4LWNkayc7XHJcbmltcG9ydCB7IFVzZXJMb29rdXBDb21wb25lbnQgfSBmcm9tICcuL3VzZXJsb29rdXAvdXNlcmxvb2t1cC5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBPcmdobG9va3VwQ29tcG9uZW50IH0gZnJvbSAnLi9vcmdobG9va3VwL29yZ2hsb29rdXAuY29tcG9uZW50JztcclxuaW1wb3J0IHsgT3JnaGxvb2t1cFNlYXJjaENvbXBvbmVudCB9IGZyb20gJy4vb3JnaGxvb2t1cC9vcmdobG9va3VwLXNlYXJjaC9vcmdobG9va3VwLXNlYXJjaC5jb21wb25lbnQnO1xyXG5cclxuQE5nTW9kdWxlKHtcclxuICBkZWNsYXJhdGlvbnM6IFtDb2RlTG9va3VwQ29tcG9uZW50LCBCYXNlbG9va3VwQ29tcG9uZW50LCBPcmdobG9va3VwQ29tcG9uZW50LCBPcmdobG9va3VwU2VhcmNoQ29tcG9uZW50LFxyXG4gICAgIFVzZXJMb29rdXBDb21wb25lbnRdLFxyXG4gIGltcG9ydHM6IFtcclxuICAgIENvbW1vbk1vZHVsZSxcclxuICAgIEZvcm1zTW9kdWxlLFxyXG4gICAgUmVhY3RpdmVGb3Jtc01vZHVsZSxcclxuICAgIE1hdEF1dG9jb21wbGV0ZU1vZHVsZSxcclxuICAgIE1hdE9wdGlvbk1vZHVsZSxcclxuICAgIE1hdENoaXBzTW9kdWxlLFxyXG4gICAgTWF0SWNvbk1vZHVsZSxcclxuICAgIE1hdEZvcm1GaWVsZE1vZHVsZSxcclxuICAgIEdyaWRNb2R1bGUsXHJcbiAgICBNYXRUYWJzTW9kdWxlLFxyXG4gICAgRFhDRGlhbG9nTW9kdWxlLFxyXG4gICAgQnV0dG9uTW9kdWxlLFxyXG4gICAgVHJlZU1vZHVsZSxcclxuICAgIERpYWxvZ01vZHVsZSxcclxuICAgIENoZWNrYm94TW9kdWxlLFxyXG4gICAgRHJvcGRvd25Nb2R1bGUsXHJcbiAgICBUZXh0aW5wdXRNb2R1bGUsXHJcbiAgICBMYWJlbE1vZHVsZSxcclxuICAgIE1hdFRhYnNNb2R1bGUsXHJcbiAgICBNYXRTaWRlbmF2TW9kdWxlLFxyXG4gICAgTWF0VG9vbHRpcE1vZHVsZVxyXG4gIF0sXHJcbiAgZXhwb3J0czogW0NvZGVMb29rdXBDb21wb25lbnQsIFVzZXJMb29rdXBDb21wb25lbnQsIE9yZ2hsb29rdXBDb21wb25lbnRdLFxyXG4gIHByb3ZpZGVyczogW0xvb2t1cFNlcnZpY2VdLFxyXG4gIGVudHJ5Q29tcG9uZW50czogW1xyXG4gICAgQ2VsbHJlbmRlckNvbXBvbmVudFxyXG4gIF1cclxufSlcclxuZXhwb3J0IGNsYXNzIExvb2t1cE1vZHVsZSB7XHJcbiAgc3RhdGljIGZvclJvb3QoKTogTW9kdWxlV2l0aFByb3ZpZGVycyB7XHJcbiAgICByZXR1cm4ge1xyXG4gICAgICBuZ01vZHVsZTogTG9va3VwTW9kdWxlXHJcbiAgICB9O1xyXG4gIH1cclxufVxyXG4iXX0=