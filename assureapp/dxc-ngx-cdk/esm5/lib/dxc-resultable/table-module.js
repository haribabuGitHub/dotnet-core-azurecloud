/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-resultable/table-module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { NgModule } from '@angular/core';
import { DataRowOutlet, DxcResultTable, HeaderOutlet } from './table';
import { DxcCellOutlet, DxcRowDef } from './row';
import { CommonModule } from '@angular/common';
import { DxcHeaderRowComponent } from './components/dxc-header-row/dxc-header-row.component';
import { DxcRowComponent } from './components/dxc-row/dxc-row.component';
import { DxcCellDef } from './directives/dxc-cell-def.directive';
import { DxcColumnDef } from './directives/dxc-column-def.directive';
import { FormsModule } from '@angular/forms';
import { DxcTableModule } from '../dxc-table/dxc-table.module';
import { DxcPaginatorModule } from '../dxc-paginator/dxc-paginator.module';
import { Ordering } from './directives/sorting.directive';
/** @type {?} */
var DECLARATIONS = [
    DxcResultTable,
    DxcRowDef,
    DxcCellDef,
    DxcCellOutlet,
    DxcColumnDef,
    DxcHeaderRowComponent,
    HeaderOutlet,
    DataRowOutlet,
    DxcRowComponent,
    Ordering
];
/** @type {?} */
var EXPORTED_DECLARATIONS = [
    DxcResultTable,
    DxcCellDef,
    DxcColumnDef,
    Ordering
];
var DxcResultsetTableModule = /** @class */ (function () {
    function DxcResultsetTableModule() {
    }
    DxcResultsetTableModule.decorators = [
        { type: NgModule, args: [{
                    exports: [
                        EXPORTED_DECLARATIONS
                    ],
                    imports: [
                        FormsModule,
                        CommonModule,
                        DxcTableModule,
                        DxcPaginatorModule
                    ],
                    declarations: DECLARATIONS,
                    entryComponents: [
                        DxcRowComponent,
                        DxcHeaderRowComponent
                    ]
                },] }
    ];
    return DxcResultsetTableModule;
}());
export { DxcResultsetTableModule };
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidGFibGUtbW9kdWxlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXJlc3VsdGFibGUvdGFibGUtbW9kdWxlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUN6QyxPQUFPLEVBQUUsYUFBYSxFQUFFLGNBQWMsRUFBRSxZQUFZLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDdEUsT0FBTyxFQUFFLGFBQWEsRUFBRSxTQUFTLEVBQUUsTUFBTSxPQUFPLENBQUM7QUFDakQsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLGlCQUFpQixDQUFDO0FBQy9DLE9BQU8sRUFBRSxxQkFBcUIsRUFBRSxNQUFNLHNEQUFzRCxDQUFDO0FBQzdGLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSx3Q0FBd0MsQ0FBQztBQUN6RSxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0scUNBQXFDLENBQUM7QUFDakUsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLHVDQUF1QyxDQUFDO0FBQ3JFLE9BQU8sRUFBRSxXQUFXLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUM3QyxPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0sK0JBQStCLENBQUM7QUFDL0QsT0FBTyxFQUFFLGtCQUFrQixFQUFFLE1BQU0sdUNBQXVDLENBQUM7QUFDM0UsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLGdDQUFnQyxDQUFDOztJQUVwRCxZQUFZLEdBQUc7SUFDbkIsY0FBYztJQUNkLFNBQVM7SUFDVCxVQUFVO0lBQ1YsYUFBYTtJQUNiLFlBQVk7SUFDWixxQkFBcUI7SUFDckIsWUFBWTtJQUNaLGFBQWE7SUFDYixlQUFlO0lBQ2YsUUFBUTtDQUNUOztJQUVLLHFCQUFxQixHQUFHO0lBQzVCLGNBQWM7SUFDZCxVQUFVO0lBQ1YsWUFBWTtJQUNaLFFBQVE7Q0FDVDtBQUVEO0lBQUE7SUFpQnVDLENBQUM7O2dCQWpCdkMsUUFBUSxTQUFDO29CQUNSLE9BQU8sRUFBRTt3QkFDUCxxQkFBcUI7cUJBQ3RCO29CQUNELE9BQU8sRUFBRTt3QkFDUCxXQUFXO3dCQUNYLFlBQVk7d0JBQ1osY0FBYzt3QkFDZCxrQkFBa0I7cUJBQ25CO29CQUNELFlBQVksRUFBRSxZQUFZO29CQUMxQixlQUFlLEVBQUU7d0JBQ2YsZUFBZTt3QkFDZixxQkFBcUI7cUJBQ3RCO2lCQUNBOztJQUVvQyw4QkFBQztDQUFBLEFBakJ4QyxJQWlCd0M7U0FBM0IsdUJBQXVCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgTmdNb2R1bGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgRGF0YVJvd091dGxldCwgRHhjUmVzdWx0VGFibGUsIEhlYWRlck91dGxldCB9IGZyb20gJy4vdGFibGUnO1xyXG5pbXBvcnQgeyBEeGNDZWxsT3V0bGV0LCBEeGNSb3dEZWYgfSBmcm9tICcuL3Jvdyc7XHJcbmltcG9ydCB7IENvbW1vbk1vZHVsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbic7XHJcbmltcG9ydCB7IER4Y0hlYWRlclJvd0NvbXBvbmVudCB9IGZyb20gJy4vY29tcG9uZW50cy9keGMtaGVhZGVyLXJvdy9keGMtaGVhZGVyLXJvdy5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBEeGNSb3dDb21wb25lbnQgfSBmcm9tICcuL2NvbXBvbmVudHMvZHhjLXJvdy9keGMtcm93LmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IER4Y0NlbGxEZWYgfSBmcm9tICcuL2RpcmVjdGl2ZXMvZHhjLWNlbGwtZGVmLmRpcmVjdGl2ZSc7XHJcbmltcG9ydCB7IER4Y0NvbHVtbkRlZiB9IGZyb20gJy4vZGlyZWN0aXZlcy9keGMtY29sdW1uLWRlZi5kaXJlY3RpdmUnO1xyXG5pbXBvcnQgeyBGb3Jtc01vZHVsZSB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgRHhjVGFibGVNb2R1bGUgfSBmcm9tICcuLi9keGMtdGFibGUvZHhjLXRhYmxlLm1vZHVsZSc7XHJcbmltcG9ydCB7IER4Y1BhZ2luYXRvck1vZHVsZSB9IGZyb20gJy4uL2R4Yy1wYWdpbmF0b3IvZHhjLXBhZ2luYXRvci5tb2R1bGUnO1xyXG5pbXBvcnQgeyBPcmRlcmluZyB9IGZyb20gJy4vZGlyZWN0aXZlcy9zb3J0aW5nLmRpcmVjdGl2ZSc7XHJcblxyXG5jb25zdCBERUNMQVJBVElPTlMgPSBbXHJcbiAgRHhjUmVzdWx0VGFibGUsXHJcbiAgRHhjUm93RGVmLFxyXG4gIER4Y0NlbGxEZWYsXHJcbiAgRHhjQ2VsbE91dGxldCxcclxuICBEeGNDb2x1bW5EZWYsXHJcbiAgRHhjSGVhZGVyUm93Q29tcG9uZW50LFxyXG4gIEhlYWRlck91dGxldCxcclxuICBEYXRhUm93T3V0bGV0LFxyXG4gIER4Y1Jvd0NvbXBvbmVudCxcclxuICBPcmRlcmluZ1xyXG5dO1xyXG5cclxuY29uc3QgRVhQT1JURURfREVDTEFSQVRJT05TID0gW1xyXG4gIER4Y1Jlc3VsdFRhYmxlLFxyXG4gIER4Y0NlbGxEZWYsICBcclxuICBEeGNDb2x1bW5EZWYsICBcclxuICBPcmRlcmluZ1xyXG5dO1xyXG5cclxuQE5nTW9kdWxlKHtcclxuICBleHBvcnRzOiBbXHJcbiAgICBFWFBPUlRFRF9ERUNMQVJBVElPTlNcclxuICBdLFxyXG4gIGltcG9ydHM6IFtcclxuICAgIEZvcm1zTW9kdWxlLFxyXG4gICAgQ29tbW9uTW9kdWxlLFxyXG4gICAgRHhjVGFibGVNb2R1bGUsXHJcbiAgICBEeGNQYWdpbmF0b3JNb2R1bGVcclxuICBdLFxyXG4gIGRlY2xhcmF0aW9uczogREVDTEFSQVRJT05TLFxyXG4gIGVudHJ5Q29tcG9uZW50czogW1xyXG4gICAgRHhjUm93Q29tcG9uZW50LFxyXG4gICAgRHhjSGVhZGVyUm93Q29tcG9uZW50XHJcbiAgXVxyXG4gIH0pXHJcblxyXG5leHBvcnQgY2xhc3MgRHhjUmVzdWx0c2V0VGFibGVNb2R1bGUgeyB9XHJcbiJdfQ==