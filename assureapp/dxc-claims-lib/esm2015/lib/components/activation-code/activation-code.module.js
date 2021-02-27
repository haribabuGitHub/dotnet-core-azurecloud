/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/activation-code/activation-code.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { ButtonModule } from './../button/button.module';
import { LabelModule } from './../label/label.module';
import { ShowErrorsModule } from './../show-errors/show-errors.module';
import { DialogModule } from './../dialog/dialog.module';
import { TextinputModule } from './../textinput/textinput.module';
import { ReactiveFormsModule } from '@angular/forms';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivationcodeComponent } from './activation-code.component';
export class ActivationCodeModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: ActivationCodeModule
        };
    }
}
ActivationCodeModule.decorators = [
    { type: NgModule, args: [{
                imports: [
                    CommonModule,
                    ReactiveFormsModule,
                    TextinputModule,
                    LabelModule, ButtonModule,
                    DialogModule, ShowErrorsModule
                ],
                declarations: [ActivationcodeComponent],
                exports: [ActivationcodeComponent]
            },] }
];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiYWN0aXZhdGlvbi1jb2RlLm1vZHVsZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvYWN0aXZhdGlvbi1jb2RlL2FjdGl2YXRpb24tY29kZS5tb2R1bGUudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0sMkJBQTJCLENBQUM7QUFDekQsT0FBTyxFQUFFLFdBQVcsRUFBRSxNQUFNLHlCQUF5QixDQUFDO0FBQ3RELE9BQU8sRUFBRSxnQkFBZ0IsRUFBRSxNQUFNLHFDQUFxQyxDQUFDO0FBQ3ZFLE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSwyQkFBMkIsQ0FBQztBQUN6RCxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0saUNBQWlDLENBQUM7QUFDbEUsT0FBTyxFQUFFLG1CQUFtQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFFckQsT0FBTyxFQUFFLFFBQVEsRUFBdUIsTUFBTSxlQUFlLENBQUM7QUFDOUQsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLGlCQUFpQixDQUFDO0FBQy9DLE9BQU8sRUFBRSx1QkFBdUIsRUFBRSxNQUFNLDZCQUE2QixDQUFDO0FBYXRFLE1BQU0sT0FBTyxvQkFBb0I7Ozs7SUFDL0IsTUFBTSxDQUFDLE9BQU87UUFDWixPQUFPO1lBQ0wsUUFBUSxFQUFFLG9CQUFvQjtTQUMvQixDQUFDO0lBQ0osQ0FBQzs7O1lBaEJGLFFBQVEsU0FBQztnQkFDUixPQUFPLEVBQUU7b0JBQ1AsWUFBWTtvQkFDWixtQkFBbUI7b0JBQ25CLGVBQWU7b0JBQ2YsV0FBVyxFQUFFLFlBQVk7b0JBQ3pCLFlBQVksRUFBRSxnQkFBZ0I7aUJBQy9CO2dCQUNELFlBQVksRUFBRSxDQUFDLHVCQUF1QixDQUFDO2dCQUN2QyxPQUFPLEVBQUUsQ0FBQyx1QkFBdUIsQ0FBQzthQUNuQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEJ1dHRvbk1vZHVsZSB9IGZyb20gJy4vLi4vYnV0dG9uL2J1dHRvbi5tb2R1bGUnO1xuaW1wb3J0IHsgTGFiZWxNb2R1bGUgfSBmcm9tICcuLy4uL2xhYmVsL2xhYmVsLm1vZHVsZSc7XG5pbXBvcnQgeyBTaG93RXJyb3JzTW9kdWxlIH0gZnJvbSAnLi8uLi9zaG93LWVycm9ycy9zaG93LWVycm9ycy5tb2R1bGUnO1xuaW1wb3J0IHsgRGlhbG9nTW9kdWxlIH0gZnJvbSAnLi8uLi9kaWFsb2cvZGlhbG9nLm1vZHVsZSc7XG5pbXBvcnQgeyBUZXh0aW5wdXRNb2R1bGUgfSBmcm9tICcuLy4uL3RleHRpbnB1dC90ZXh0aW5wdXQubW9kdWxlJztcbmltcG9ydCB7IFJlYWN0aXZlRm9ybXNNb2R1bGUgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XG5pbXBvcnQgeyBBY3RpdmF0aW9uY29kZVNlcnZpY2UgfSBmcm9tICcuL2FjdGl2YXRpb25jb2RlLnNlcnZpY2UnO1xuaW1wb3J0IHsgTmdNb2R1bGUsIE1vZHVsZVdpdGhQcm92aWRlcnMgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcbmltcG9ydCB7IENvbW1vbk1vZHVsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbic7XG5pbXBvcnQgeyBBY3RpdmF0aW9uY29kZUNvbXBvbmVudCB9IGZyb20gJy4vYWN0aXZhdGlvbi1jb2RlLmNvbXBvbmVudCc7XG5cbkBOZ01vZHVsZSh7XG4gIGltcG9ydHM6IFtcbiAgICBDb21tb25Nb2R1bGUsXG4gICAgUmVhY3RpdmVGb3Jtc01vZHVsZSxcbiAgICBUZXh0aW5wdXRNb2R1bGUsXG4gICAgTGFiZWxNb2R1bGUsIEJ1dHRvbk1vZHVsZSxcbiAgICBEaWFsb2dNb2R1bGUsIFNob3dFcnJvcnNNb2R1bGVcbiAgXSxcbiAgZGVjbGFyYXRpb25zOiBbQWN0aXZhdGlvbmNvZGVDb21wb25lbnRdLFxuICBleHBvcnRzOiBbQWN0aXZhdGlvbmNvZGVDb21wb25lbnRdXG59KVxuZXhwb3J0IGNsYXNzIEFjdGl2YXRpb25Db2RlTW9kdWxlIHtcbiAgc3RhdGljIGZvclJvb3QoKSB7XG4gICAgcmV0dXJuIHtcbiAgICAgIG5nTW9kdWxlOiBBY3RpdmF0aW9uQ29kZU1vZHVsZVxuICAgIH07XG4gIH1cbiB9XG4iXX0=