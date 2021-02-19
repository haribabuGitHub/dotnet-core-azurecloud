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
var ActivationCodeModule = /** @class */ (function () {
    function ActivationCodeModule() {
    }
    /**
     * @return {?}
     */
    ActivationCodeModule.forRoot = /**
     * @return {?}
     */
    function () {
        return {
            ngModule: ActivationCodeModule
        };
    };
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
    return ActivationCodeModule;
}());
export { ActivationCodeModule };
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiYWN0aXZhdGlvbi1jb2RlLm1vZHVsZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvYWN0aXZhdGlvbi1jb2RlL2FjdGl2YXRpb24tY29kZS5tb2R1bGUudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0sMkJBQTJCLENBQUM7QUFDekQsT0FBTyxFQUFFLFdBQVcsRUFBRSxNQUFNLHlCQUF5QixDQUFDO0FBQ3RELE9BQU8sRUFBRSxnQkFBZ0IsRUFBRSxNQUFNLHFDQUFxQyxDQUFDO0FBQ3ZFLE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSwyQkFBMkIsQ0FBQztBQUN6RCxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0saUNBQWlDLENBQUM7QUFDbEUsT0FBTyxFQUFFLG1CQUFtQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFFckQsT0FBTyxFQUFFLFFBQVEsRUFBdUIsTUFBTSxlQUFlLENBQUM7QUFDOUQsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLGlCQUFpQixDQUFDO0FBQy9DLE9BQU8sRUFBRSx1QkFBdUIsRUFBRSxNQUFNLDZCQUE2QixDQUFDO0FBRXRFO0lBQUE7SUFpQkMsQ0FBQzs7OztJQUxPLDRCQUFPOzs7SUFBZDtRQUNFLE9BQU87WUFDTCxRQUFRLEVBQUUsb0JBQW9CO1NBQy9CLENBQUM7SUFDSixDQUFDOztnQkFoQkYsUUFBUSxTQUFDO29CQUNSLE9BQU8sRUFBRTt3QkFDUCxZQUFZO3dCQUNaLG1CQUFtQjt3QkFDbkIsZUFBZTt3QkFDZixXQUFXLEVBQUUsWUFBWTt3QkFDekIsWUFBWSxFQUFFLGdCQUFnQjtxQkFDL0I7b0JBQ0QsWUFBWSxFQUFFLENBQUMsdUJBQXVCLENBQUM7b0JBQ3ZDLE9BQU8sRUFBRSxDQUFDLHVCQUF1QixDQUFDO2lCQUNuQzs7SUFPQSwyQkFBQztDQUFBLEFBakJGLElBaUJFO1NBTlcsb0JBQW9CIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQnV0dG9uTW9kdWxlIH0gZnJvbSAnLi8uLi9idXR0b24vYnV0dG9uLm1vZHVsZSc7XG5pbXBvcnQgeyBMYWJlbE1vZHVsZSB9IGZyb20gJy4vLi4vbGFiZWwvbGFiZWwubW9kdWxlJztcbmltcG9ydCB7IFNob3dFcnJvcnNNb2R1bGUgfSBmcm9tICcuLy4uL3Nob3ctZXJyb3JzL3Nob3ctZXJyb3JzLm1vZHVsZSc7XG5pbXBvcnQgeyBEaWFsb2dNb2R1bGUgfSBmcm9tICcuLy4uL2RpYWxvZy9kaWFsb2cubW9kdWxlJztcbmltcG9ydCB7IFRleHRpbnB1dE1vZHVsZSB9IGZyb20gJy4vLi4vdGV4dGlucHV0L3RleHRpbnB1dC5tb2R1bGUnO1xuaW1wb3J0IHsgUmVhY3RpdmVGb3Jtc01vZHVsZSB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcbmltcG9ydCB7IEFjdGl2YXRpb25jb2RlU2VydmljZSB9IGZyb20gJy4vYWN0aXZhdGlvbmNvZGUuc2VydmljZSc7XG5pbXBvcnQgeyBOZ01vZHVsZSwgTW9kdWxlV2l0aFByb3ZpZGVycyB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xuaW1wb3J0IHsgQ29tbW9uTW9kdWxlIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uJztcbmltcG9ydCB7IEFjdGl2YXRpb25jb2RlQ29tcG9uZW50IH0gZnJvbSAnLi9hY3RpdmF0aW9uLWNvZGUuY29tcG9uZW50JztcblxuQE5nTW9kdWxlKHtcbiAgaW1wb3J0czogW1xuICAgIENvbW1vbk1vZHVsZSxcbiAgICBSZWFjdGl2ZUZvcm1zTW9kdWxlLFxuICAgIFRleHRpbnB1dE1vZHVsZSxcbiAgICBMYWJlbE1vZHVsZSwgQnV0dG9uTW9kdWxlLFxuICAgIERpYWxvZ01vZHVsZSwgU2hvd0Vycm9yc01vZHVsZVxuICBdLFxuICBkZWNsYXJhdGlvbnM6IFtBY3RpdmF0aW9uY29kZUNvbXBvbmVudF0sXG4gIGV4cG9ydHM6IFtBY3RpdmF0aW9uY29kZUNvbXBvbmVudF1cbn0pXG5leHBvcnQgY2xhc3MgQWN0aXZhdGlvbkNvZGVNb2R1bGUge1xuICBzdGF0aWMgZm9yUm9vdCgpIHtcbiAgICByZXR1cm4ge1xuICAgICAgbmdNb2R1bGU6IEFjdGl2YXRpb25Db2RlTW9kdWxlXG4gICAgfTtcbiAgfVxuIH1cbiJdfQ==