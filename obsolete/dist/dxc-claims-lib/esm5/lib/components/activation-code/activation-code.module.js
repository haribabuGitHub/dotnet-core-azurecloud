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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiYWN0aXZhdGlvbi1jb2RlLm1vZHVsZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvYWN0aXZhdGlvbi1jb2RlL2FjdGl2YXRpb24tY29kZS5tb2R1bGUudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0sMkJBQTJCLENBQUM7QUFDekQsT0FBTyxFQUFFLFdBQVcsRUFBRSxNQUFNLHlCQUF5QixDQUFDO0FBQ3RELE9BQU8sRUFBRSxnQkFBZ0IsRUFBRSxNQUFNLHFDQUFxQyxDQUFDO0FBQ3ZFLE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSwyQkFBMkIsQ0FBQztBQUN6RCxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0saUNBQWlDLENBQUM7QUFDbEUsT0FBTyxFQUFFLG1CQUFtQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFFckQsT0FBTyxFQUFFLFFBQVEsRUFBdUIsTUFBTSxlQUFlLENBQUM7QUFDOUQsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLGlCQUFpQixDQUFDO0FBQy9DLE9BQU8sRUFBRSx1QkFBdUIsRUFBRSxNQUFNLDZCQUE2QixDQUFDO0FBRXRFO0lBQUE7SUFpQkMsQ0FBQzs7OztJQUxPLDRCQUFPOzs7SUFBZDtRQUNFLE9BQU87WUFDTCxRQUFRLEVBQUUsb0JBQW9CO1NBQy9CLENBQUM7SUFDSixDQUFDOztnQkFoQkYsUUFBUSxTQUFDO29CQUNSLE9BQU8sRUFBRTt3QkFDUCxZQUFZO3dCQUNaLG1CQUFtQjt3QkFDbkIsZUFBZTt3QkFDZixXQUFXLEVBQUUsWUFBWTt3QkFDekIsWUFBWSxFQUFFLGdCQUFnQjtxQkFDL0I7b0JBQ0QsWUFBWSxFQUFFLENBQUMsdUJBQXVCLENBQUM7b0JBQ3ZDLE9BQU8sRUFBRSxDQUFDLHVCQUF1QixDQUFDO2lCQUNuQzs7SUFPQSwyQkFBQztDQUFBLEFBakJGLElBaUJFO1NBTlcsb0JBQW9CIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQnV0dG9uTW9kdWxlIH0gZnJvbSAnLi8uLi9idXR0b24vYnV0dG9uLm1vZHVsZSc7XHJcbmltcG9ydCB7IExhYmVsTW9kdWxlIH0gZnJvbSAnLi8uLi9sYWJlbC9sYWJlbC5tb2R1bGUnO1xyXG5pbXBvcnQgeyBTaG93RXJyb3JzTW9kdWxlIH0gZnJvbSAnLi8uLi9zaG93LWVycm9ycy9zaG93LWVycm9ycy5tb2R1bGUnO1xyXG5pbXBvcnQgeyBEaWFsb2dNb2R1bGUgfSBmcm9tICcuLy4uL2RpYWxvZy9kaWFsb2cubW9kdWxlJztcclxuaW1wb3J0IHsgVGV4dGlucHV0TW9kdWxlIH0gZnJvbSAnLi8uLi90ZXh0aW5wdXQvdGV4dGlucHV0Lm1vZHVsZSc7XHJcbmltcG9ydCB7IFJlYWN0aXZlRm9ybXNNb2R1bGUgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcbmltcG9ydCB7IEFjdGl2YXRpb25jb2RlU2VydmljZSB9IGZyb20gJy4vYWN0aXZhdGlvbmNvZGUuc2VydmljZSc7XHJcbmltcG9ydCB7IE5nTW9kdWxlLCBNb2R1bGVXaXRoUHJvdmlkZXJzIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IENvbW1vbk1vZHVsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbic7XHJcbmltcG9ydCB7IEFjdGl2YXRpb25jb2RlQ29tcG9uZW50IH0gZnJvbSAnLi9hY3RpdmF0aW9uLWNvZGUuY29tcG9uZW50JztcclxuXHJcbkBOZ01vZHVsZSh7XHJcbiAgaW1wb3J0czogW1xyXG4gICAgQ29tbW9uTW9kdWxlLFxyXG4gICAgUmVhY3RpdmVGb3Jtc01vZHVsZSxcclxuICAgIFRleHRpbnB1dE1vZHVsZSxcclxuICAgIExhYmVsTW9kdWxlLCBCdXR0b25Nb2R1bGUsXHJcbiAgICBEaWFsb2dNb2R1bGUsIFNob3dFcnJvcnNNb2R1bGVcclxuICBdLFxyXG4gIGRlY2xhcmF0aW9uczogW0FjdGl2YXRpb25jb2RlQ29tcG9uZW50XSxcclxuICBleHBvcnRzOiBbQWN0aXZhdGlvbmNvZGVDb21wb25lbnRdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBBY3RpdmF0aW9uQ29kZU1vZHVsZSB7XHJcbiAgc3RhdGljIGZvclJvb3QoKSB7XHJcbiAgICByZXR1cm4ge1xyXG4gICAgICBuZ01vZHVsZTogQWN0aXZhdGlvbkNvZGVNb2R1bGVcclxuICAgIH07XHJcbiAgfVxyXG4gfVxyXG4iXX0=