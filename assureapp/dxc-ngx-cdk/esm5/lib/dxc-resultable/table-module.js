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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidGFibGUtbW9kdWxlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vQGRpYWFzL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy1yZXN1bHRhYmxlL3RhYmxlLW1vZHVsZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDekMsT0FBTyxFQUFFLGFBQWEsRUFBRSxjQUFjLEVBQUUsWUFBWSxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQ3RFLE9BQU8sRUFBRSxhQUFhLEVBQUUsU0FBUyxFQUFFLE1BQU0sT0FBTyxDQUFDO0FBQ2pELE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSxpQkFBaUIsQ0FBQztBQUMvQyxPQUFPLEVBQUUscUJBQXFCLEVBQUUsTUFBTSxzREFBc0QsQ0FBQztBQUM3RixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sd0NBQXdDLENBQUM7QUFDekUsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLHFDQUFxQyxDQUFDO0FBQ2pFLE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSx1Q0FBdUMsQ0FBQztBQUNyRSxPQUFPLEVBQUUsV0FBVyxFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDN0MsT0FBTyxFQUFFLGNBQWMsRUFBRSxNQUFNLCtCQUErQixDQUFDO0FBQy9ELE9BQU8sRUFBRSxrQkFBa0IsRUFBRSxNQUFNLHVDQUF1QyxDQUFDO0FBQzNFLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxnQ0FBZ0MsQ0FBQzs7SUFFcEQsWUFBWSxHQUFHO0lBQ25CLGNBQWM7SUFDZCxTQUFTO0lBQ1QsVUFBVTtJQUNWLGFBQWE7SUFDYixZQUFZO0lBQ1oscUJBQXFCO0lBQ3JCLFlBQVk7SUFDWixhQUFhO0lBQ2IsZUFBZTtJQUNmLFFBQVE7Q0FDVDs7SUFFSyxxQkFBcUIsR0FBRztJQUM1QixjQUFjO0lBQ2QsVUFBVTtJQUNWLFlBQVk7SUFDWixRQUFRO0NBQ1Q7QUFFRDtJQUFBO0lBaUJ1QyxDQUFDOztnQkFqQnZDLFFBQVEsU0FBQztvQkFDUixPQUFPLEVBQUU7d0JBQ1AscUJBQXFCO3FCQUN0QjtvQkFDRCxPQUFPLEVBQUU7d0JBQ1AsV0FBVzt3QkFDWCxZQUFZO3dCQUNaLGNBQWM7d0JBQ2Qsa0JBQWtCO3FCQUNuQjtvQkFDRCxZQUFZLEVBQUUsWUFBWTtvQkFDMUIsZUFBZSxFQUFFO3dCQUNmLGVBQWU7d0JBQ2YscUJBQXFCO3FCQUN0QjtpQkFDQTs7SUFFb0MsOEJBQUM7Q0FBQSxBQWpCeEMsSUFpQndDO1NBQTNCLHVCQUF1QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IE5nTW9kdWxlIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IERhdGFSb3dPdXRsZXQsIER4Y1Jlc3VsdFRhYmxlLCBIZWFkZXJPdXRsZXQgfSBmcm9tICcuL3RhYmxlJztcclxuaW1wb3J0IHsgRHhjQ2VsbE91dGxldCwgRHhjUm93RGVmIH0gZnJvbSAnLi9yb3cnO1xyXG5pbXBvcnQgeyBDb21tb25Nb2R1bGUgfSBmcm9tICdAYW5ndWxhci9jb21tb24nO1xyXG5pbXBvcnQgeyBEeGNIZWFkZXJSb3dDb21wb25lbnQgfSBmcm9tICcuL2NvbXBvbmVudHMvZHhjLWhlYWRlci1yb3cvZHhjLWhlYWRlci1yb3cuY29tcG9uZW50JztcclxuaW1wb3J0IHsgRHhjUm93Q29tcG9uZW50IH0gZnJvbSAnLi9jb21wb25lbnRzL2R4Yy1yb3cvZHhjLXJvdy5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBEeGNDZWxsRGVmIH0gZnJvbSAnLi9kaXJlY3RpdmVzL2R4Yy1jZWxsLWRlZi5kaXJlY3RpdmUnO1xyXG5pbXBvcnQgeyBEeGNDb2x1bW5EZWYgfSBmcm9tICcuL2RpcmVjdGl2ZXMvZHhjLWNvbHVtbi1kZWYuZGlyZWN0aXZlJztcclxuaW1wb3J0IHsgRm9ybXNNb2R1bGUgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcbmltcG9ydCB7IER4Y1RhYmxlTW9kdWxlIH0gZnJvbSAnLi4vZHhjLXRhYmxlL2R4Yy10YWJsZS5tb2R1bGUnO1xyXG5pbXBvcnQgeyBEeGNQYWdpbmF0b3JNb2R1bGUgfSBmcm9tICcuLi9keGMtcGFnaW5hdG9yL2R4Yy1wYWdpbmF0b3IubW9kdWxlJztcclxuaW1wb3J0IHsgT3JkZXJpbmcgfSBmcm9tICcuL2RpcmVjdGl2ZXMvc29ydGluZy5kaXJlY3RpdmUnO1xyXG5cclxuY29uc3QgREVDTEFSQVRJT05TID0gW1xyXG4gIER4Y1Jlc3VsdFRhYmxlLFxyXG4gIER4Y1Jvd0RlZixcclxuICBEeGNDZWxsRGVmLFxyXG4gIER4Y0NlbGxPdXRsZXQsXHJcbiAgRHhjQ29sdW1uRGVmLFxyXG4gIER4Y0hlYWRlclJvd0NvbXBvbmVudCxcclxuICBIZWFkZXJPdXRsZXQsXHJcbiAgRGF0YVJvd091dGxldCxcclxuICBEeGNSb3dDb21wb25lbnQsXHJcbiAgT3JkZXJpbmdcclxuXTtcclxuXHJcbmNvbnN0IEVYUE9SVEVEX0RFQ0xBUkFUSU9OUyA9IFtcclxuICBEeGNSZXN1bHRUYWJsZSxcclxuICBEeGNDZWxsRGVmLCAgXHJcbiAgRHhjQ29sdW1uRGVmLCAgXHJcbiAgT3JkZXJpbmdcclxuXTtcclxuXHJcbkBOZ01vZHVsZSh7XHJcbiAgZXhwb3J0czogW1xyXG4gICAgRVhQT1JURURfREVDTEFSQVRJT05TXHJcbiAgXSxcclxuICBpbXBvcnRzOiBbXHJcbiAgICBGb3Jtc01vZHVsZSxcclxuICAgIENvbW1vbk1vZHVsZSxcclxuICAgIER4Y1RhYmxlTW9kdWxlLFxyXG4gICAgRHhjUGFnaW5hdG9yTW9kdWxlXHJcbiAgXSxcclxuICBkZWNsYXJhdGlvbnM6IERFQ0xBUkFUSU9OUyxcclxuICBlbnRyeUNvbXBvbmVudHM6IFtcclxuICAgIER4Y1Jvd0NvbXBvbmVudCxcclxuICAgIER4Y0hlYWRlclJvd0NvbXBvbmVudFxyXG4gIF1cclxuICB9KVxyXG5cclxuZXhwb3J0IGNsYXNzIER4Y1Jlc3VsdHNldFRhYmxlTW9kdWxlIHsgfVxyXG4iXX0=