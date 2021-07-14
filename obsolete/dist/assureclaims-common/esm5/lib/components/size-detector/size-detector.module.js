/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/size-detector/size-detector.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { SCREEN_SIZE } from './../size-detector.enum';
import { ResizeService } from './../size-detector.service';
import { SizeDetectorComponent } from './size-detector.component';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
var SizeDetectorModule = /** @class */ (function () {
    function SizeDetectorModule() {
    }
    /**
     * @return {?}
     */
    SizeDetectorModule.forRoot = /**
     * @return {?}
     */
    function () {
        return {
            ngModule: SizeDetectorModule,
            providers: [ResizeService, SCREEN_SIZE]
        };
    };
    SizeDetectorModule.decorators = [
        { type: NgModule, args: [{
                    declarations: [SizeDetectorComponent],
                    imports: [
                        CommonModule
                    ],
                    exports: [SizeDetectorComponent]
                },] }
    ];
    return SizeDetectorModule;
}());
export { SizeDetectorModule };
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2l6ZS1kZXRlY3Rvci5tb2R1bGUuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvc2l6ZS1kZXRlY3Rvci9zaXplLWRldGVjdG9yLm1vZHVsZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxXQUFXLEVBQUUsTUFBTSx5QkFBeUIsQ0FBQztBQUN0RCxPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0sNEJBQTRCLENBQUM7QUFDM0QsT0FBTyxFQUFFLHFCQUFxQixFQUFFLE1BQU0sMkJBQTJCLENBQUM7QUFDbEUsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUN6QyxPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0saUJBQWlCLENBQUM7QUFFL0M7SUFBQTtJQWNBLENBQUM7Ozs7SUFOUSwwQkFBTzs7O0lBQWQ7UUFDRSxPQUFPO1lBQ0wsUUFBUSxFQUFFLGtCQUFrQjtZQUM1QixTQUFTLEVBQUUsQ0FBQyxhQUFhLEVBQUUsV0FBVyxDQUFDO1NBQ3hDLENBQUM7SUFDSixDQUFDOztnQkFiRixRQUFRLFNBQUM7b0JBQ1IsWUFBWSxFQUFFLENBQUMscUJBQXFCLENBQUM7b0JBQ3JDLE9BQU8sRUFBRTt3QkFDUCxZQUFZO3FCQUNiO29CQUNDLE9BQU8sRUFBRSxDQUFDLHFCQUFxQixDQUFDO2lCQUNuQzs7SUFRRCx5QkFBQztDQUFBLEFBZEQsSUFjQztTQVBZLGtCQUFrQiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IFNDUkVFTl9TSVpFIH0gZnJvbSAnLi8uLi9zaXplLWRldGVjdG9yLmVudW0nO1xyXG5pbXBvcnQgeyBSZXNpemVTZXJ2aWNlIH0gZnJvbSAnLi8uLi9zaXplLWRldGVjdG9yLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBTaXplRGV0ZWN0b3JDb21wb25lbnQgfSBmcm9tICcuL3NpemUtZGV0ZWN0b3IuY29tcG9uZW50JztcclxuaW1wb3J0IHsgTmdNb2R1bGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgQ29tbW9uTW9kdWxlIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uJztcclxuXHJcbkBOZ01vZHVsZSh7XHJcbiAgZGVjbGFyYXRpb25zOiBbU2l6ZURldGVjdG9yQ29tcG9uZW50XSxcclxuICBpbXBvcnRzOiBbXHJcbiAgICBDb21tb25Nb2R1bGVcclxuICBdXHJcbiAgLCBleHBvcnRzOiBbU2l6ZURldGVjdG9yQ29tcG9uZW50XVxyXG59KVxyXG5leHBvcnQgY2xhc3MgU2l6ZURldGVjdG9yTW9kdWxlIHtcclxuICBzdGF0aWMgZm9yUm9vdCgpIHtcclxuICAgIHJldHVybiB7XHJcbiAgICAgIG5nTW9kdWxlOiBTaXplRGV0ZWN0b3JNb2R1bGUsXHJcbiAgICAgIHByb3ZpZGVyczogW1Jlc2l6ZVNlcnZpY2UsIFNDUkVFTl9TSVpFXVxyXG4gICAgfTtcclxuICB9XHJcbn1cclxuIl19