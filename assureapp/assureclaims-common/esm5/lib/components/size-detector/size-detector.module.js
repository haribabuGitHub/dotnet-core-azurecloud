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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2l6ZS1kZXRlY3Rvci5tb2R1bGUuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvc2l6ZS1kZXRlY3Rvci9zaXplLWRldGVjdG9yLm1vZHVsZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxXQUFXLEVBQUUsTUFBTSx5QkFBeUIsQ0FBQztBQUN0RCxPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0sNEJBQTRCLENBQUM7QUFDM0QsT0FBTyxFQUFFLHFCQUFxQixFQUFFLE1BQU0sMkJBQTJCLENBQUM7QUFDbEUsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUN6QyxPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0saUJBQWlCLENBQUM7QUFFL0M7SUFBQTtJQWNBLENBQUM7Ozs7SUFOUSwwQkFBTzs7O0lBQWQ7UUFDRSxPQUFPO1lBQ0wsUUFBUSxFQUFFLGtCQUFrQjtZQUM1QixTQUFTLEVBQUUsQ0FBQyxhQUFhLEVBQUUsV0FBVyxDQUFDO1NBQ3hDLENBQUM7SUFDSixDQUFDOztnQkFiRixRQUFRLFNBQUM7b0JBQ1IsWUFBWSxFQUFFLENBQUMscUJBQXFCLENBQUM7b0JBQ3JDLE9BQU8sRUFBRTt3QkFDUCxZQUFZO3FCQUNiO29CQUNDLE9BQU8sRUFBRSxDQUFDLHFCQUFxQixDQUFDO2lCQUNuQzs7SUFRRCx5QkFBQztDQUFBLEFBZEQsSUFjQztTQVBZLGtCQUFrQiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IFNDUkVFTl9TSVpFIH0gZnJvbSAnLi8uLi9zaXplLWRldGVjdG9yLmVudW0nO1xuaW1wb3J0IHsgUmVzaXplU2VydmljZSB9IGZyb20gJy4vLi4vc2l6ZS1kZXRlY3Rvci5zZXJ2aWNlJztcbmltcG9ydCB7IFNpemVEZXRlY3RvckNvbXBvbmVudCB9IGZyb20gJy4vc2l6ZS1kZXRlY3Rvci5jb21wb25lbnQnO1xuaW1wb3J0IHsgTmdNb2R1bGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcbmltcG9ydCB7IENvbW1vbk1vZHVsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbic7XG5cbkBOZ01vZHVsZSh7XG4gIGRlY2xhcmF0aW9uczogW1NpemVEZXRlY3RvckNvbXBvbmVudF0sXG4gIGltcG9ydHM6IFtcbiAgICBDb21tb25Nb2R1bGVcbiAgXVxuICAsIGV4cG9ydHM6IFtTaXplRGV0ZWN0b3JDb21wb25lbnRdXG59KVxuZXhwb3J0IGNsYXNzIFNpemVEZXRlY3Rvck1vZHVsZSB7XG4gIHN0YXRpYyBmb3JSb290KCkge1xuICAgIHJldHVybiB7XG4gICAgICBuZ01vZHVsZTogU2l6ZURldGVjdG9yTW9kdWxlLFxuICAgICAgcHJvdmlkZXJzOiBbUmVzaXplU2VydmljZSwgU0NSRUVOX1NJWkVdXG4gICAgfTtcbiAgfVxufVxuIl19