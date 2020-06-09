/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-upload/dxc-upload.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { NgModule } from "@angular/core";
import { CommonModule } from "@angular/common";
import { MatButtonModule, MatTooltipModule } from "@angular/material";
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { DxcUploadComponent } from "./dxc-upload.component";
import { DxcDragAndDropComponent } from "./dxc-drag-and-drop/dxc-drag-and-drop.component";
import { DxcFilesToUploadComponent } from "./dxc-files-to-upload/dxc-files-to-upload.component";
import { DxcFilesPreviewComponent } from "./dxc-files-to-upload/dxc-files-preview/dxc-files-preview.component";
import { DxcFilePreviewComponent } from "./dxc-files-to-upload/dxc-files-preview/dxc-file-preview/dxc-file-preview.component";
import { DxcUploadButtonsComponent } from "./dxc-files-to-upload/dxc-upload-buttons/dxc-upload-buttons.component";
import { DxcTransactionsComponent } from "./dxc-transactions/dxc-transactions.component";
import { DxcTransactionComponent } from "./dxc-transactions/dxc-transaction/dxc-transaction.component";
import { DxcButtonModule } from "../dxc-button/dxc-button.module";
import { DxcSpinnerModule } from "../dxc-spinner/dxc-spinner.module";
import { MatProgressSpinnerModule } from '@angular/material';
var DXCUploadModule = /** @class */ (function () {
    function DXCUploadModule() {
    }
    DXCUploadModule.decorators = [
        { type: NgModule, args: [{
                    declarations: [
                        DxcUploadComponent,
                        DxcDragAndDropComponent,
                        DxcFilePreviewComponent,
                        DxcFilesPreviewComponent,
                        DxcUploadButtonsComponent,
                        DxcFilesToUploadComponent,
                        DxcTransactionsComponent,
                        DxcTransactionComponent
                    ],
                    imports: [
                        CommonModule,
                        MatButtonModule,
                        MatTooltipModule,
                        DxcButtonModule,
                        DxcSpinnerModule,
                        BrowserAnimationsModule,
                        MatProgressSpinnerModule
                    ],
                    exports: [
                        DxcUploadComponent,
                        DxcDragAndDropComponent,
                        DxcFilePreviewComponent,
                        DxcFilesPreviewComponent,
                        DxcUploadButtonsComponent,
                        DxcFilesToUploadComponent,
                        DxcTransactionsComponent,
                        DxcTransactionComponent
                    ]
                },] }
    ];
    return DXCUploadModule;
}());
export { DXCUploadModule };
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXVwbG9hZC5tb2R1bGUuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXVwbG9hZC9keGMtdXBsb2FkLm1vZHVsZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDekMsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLGlCQUFpQixDQUFDO0FBQy9DLE9BQU8sRUFBRSxlQUFlLEVBQUUsZ0JBQWdCLEVBQUUsTUFBTSxtQkFBbUIsQ0FBQztBQUN0RSxPQUFPLEVBQUUsdUJBQXVCLEVBQUUsTUFBTSxzQ0FBc0MsQ0FBQztBQUMvRSxPQUFPLEVBQUUsa0JBQWtCLEVBQUUsTUFBTSx3QkFBd0IsQ0FBQztBQUM1RCxPQUFPLEVBQUUsdUJBQXVCLEVBQUUsTUFBTSxpREFBaUQsQ0FBQztBQUMxRixPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSxxREFBcUQsQ0FBQztBQUNoRyxPQUFPLEVBQUUsd0JBQXdCLEVBQUUsTUFBTSxxRUFBcUUsQ0FBQztBQUMvRyxPQUFPLEVBQUUsdUJBQXVCLEVBQUUsTUFBTSxxRkFBcUYsQ0FBQztBQUM5SCxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSx1RUFBdUUsQ0FBQztBQUNsSCxPQUFPLEVBQUUsd0JBQXdCLEVBQUUsTUFBTSwrQ0FBK0MsQ0FBQztBQUN6RixPQUFPLEVBQUUsdUJBQXVCLEVBQUUsTUFBTSw4REFBOEQsQ0FBQztBQUN2RyxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0saUNBQWlDLENBQUM7QUFDbEUsT0FBTyxFQUFFLGdCQUFnQixFQUFFLE1BQU0sbUNBQW1DLENBQUM7QUFDckUsT0FBTyxFQUFFLHdCQUF3QixFQUFpQixNQUFNLG1CQUFtQixDQUFDO0FBRzVFO0lBQUE7SUErQjhCLENBQUM7O2dCQS9COUIsUUFBUSxTQUFDO29CQUNSLFlBQVksRUFBRTt3QkFDWixrQkFBa0I7d0JBQ2xCLHVCQUF1Qjt3QkFDdkIsdUJBQXVCO3dCQUN2Qix3QkFBd0I7d0JBQ3hCLHlCQUF5Qjt3QkFDekIseUJBQXlCO3dCQUN6Qix3QkFBd0I7d0JBQ3hCLHVCQUF1QjtxQkFDeEI7b0JBQ0QsT0FBTyxFQUFFO3dCQUNQLFlBQVk7d0JBQ1osZUFBZTt3QkFDZixnQkFBZ0I7d0JBQ2hCLGVBQWU7d0JBQ2YsZ0JBQWdCO3dCQUNoQix1QkFBdUI7d0JBQ3ZCLHdCQUF3QjtxQkFDekI7b0JBQ0QsT0FBTyxFQUFFO3dCQUNQLGtCQUFrQjt3QkFDbEIsdUJBQXVCO3dCQUN2Qix1QkFBdUI7d0JBQ3ZCLHdCQUF3Qjt3QkFDeEIseUJBQXlCO3dCQUN6Qix5QkFBeUI7d0JBQ3pCLHdCQUF3Qjt3QkFDeEIsdUJBQXVCO3FCQUN4QjtpQkFDRjs7SUFDNkIsc0JBQUM7Q0FBQSxBQS9CL0IsSUErQitCO1NBQWxCLGVBQWUiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBOZ01vZHVsZSB9IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IENvbW1vbk1vZHVsZSB9IGZyb20gXCJAYW5ndWxhci9jb21tb25cIjtcclxuaW1wb3J0IHsgTWF0QnV0dG9uTW9kdWxlLCBNYXRUb29sdGlwTW9kdWxlIH0gZnJvbSBcIkBhbmd1bGFyL21hdGVyaWFsXCI7XHJcbmltcG9ydCB7IEJyb3dzZXJBbmltYXRpb25zTW9kdWxlIH0gZnJvbSAnQGFuZ3VsYXIvcGxhdGZvcm0tYnJvd3Nlci9hbmltYXRpb25zJztcclxuaW1wb3J0IHsgRHhjVXBsb2FkQ29tcG9uZW50IH0gZnJvbSBcIi4vZHhjLXVwbG9hZC5jb21wb25lbnRcIjtcclxuaW1wb3J0IHsgRHhjRHJhZ0FuZERyb3BDb21wb25lbnQgfSBmcm9tIFwiLi9keGMtZHJhZy1hbmQtZHJvcC9keGMtZHJhZy1hbmQtZHJvcC5jb21wb25lbnRcIjtcclxuaW1wb3J0IHsgRHhjRmlsZXNUb1VwbG9hZENvbXBvbmVudCB9IGZyb20gXCIuL2R4Yy1maWxlcy10by11cGxvYWQvZHhjLWZpbGVzLXRvLXVwbG9hZC5jb21wb25lbnRcIjtcclxuaW1wb3J0IHsgRHhjRmlsZXNQcmV2aWV3Q29tcG9uZW50IH0gZnJvbSBcIi4vZHhjLWZpbGVzLXRvLXVwbG9hZC9keGMtZmlsZXMtcHJldmlldy9keGMtZmlsZXMtcHJldmlldy5jb21wb25lbnRcIjtcclxuaW1wb3J0IHsgRHhjRmlsZVByZXZpZXdDb21wb25lbnQgfSBmcm9tIFwiLi9keGMtZmlsZXMtdG8tdXBsb2FkL2R4Yy1maWxlcy1wcmV2aWV3L2R4Yy1maWxlLXByZXZpZXcvZHhjLWZpbGUtcHJldmlldy5jb21wb25lbnRcIjtcclxuaW1wb3J0IHsgRHhjVXBsb2FkQnV0dG9uc0NvbXBvbmVudCB9IGZyb20gXCIuL2R4Yy1maWxlcy10by11cGxvYWQvZHhjLXVwbG9hZC1idXR0b25zL2R4Yy11cGxvYWQtYnV0dG9ucy5jb21wb25lbnRcIjtcclxuaW1wb3J0IHsgRHhjVHJhbnNhY3Rpb25zQ29tcG9uZW50IH0gZnJvbSBcIi4vZHhjLXRyYW5zYWN0aW9ucy9keGMtdHJhbnNhY3Rpb25zLmNvbXBvbmVudFwiO1xyXG5pbXBvcnQgeyBEeGNUcmFuc2FjdGlvbkNvbXBvbmVudCB9IGZyb20gXCIuL2R4Yy10cmFuc2FjdGlvbnMvZHhjLXRyYW5zYWN0aW9uL2R4Yy10cmFuc2FjdGlvbi5jb21wb25lbnRcIjtcclxuaW1wb3J0IHsgRHhjQnV0dG9uTW9kdWxlIH0gZnJvbSBcIi4uL2R4Yy1idXR0b24vZHhjLWJ1dHRvbi5tb2R1bGVcIjtcclxuaW1wb3J0IHsgRHhjU3Bpbm5lck1vZHVsZSB9IGZyb20gXCIuLi9keGMtc3Bpbm5lci9keGMtc3Bpbm5lci5tb2R1bGVcIjtcclxuaW1wb3J0IHsgTWF0UHJvZ3Jlc3NTcGlubmVyTW9kdWxlLCBNYXRJY29uTW9kdWxlIH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwnO1xyXG5cclxuXHJcbkBOZ01vZHVsZSh7XHJcbiAgZGVjbGFyYXRpb25zOiBbXHJcbiAgICBEeGNVcGxvYWRDb21wb25lbnQsXHJcbiAgICBEeGNEcmFnQW5kRHJvcENvbXBvbmVudCxcclxuICAgIER4Y0ZpbGVQcmV2aWV3Q29tcG9uZW50LFxyXG4gICAgRHhjRmlsZXNQcmV2aWV3Q29tcG9uZW50LFxyXG4gICAgRHhjVXBsb2FkQnV0dG9uc0NvbXBvbmVudCxcclxuICAgIER4Y0ZpbGVzVG9VcGxvYWRDb21wb25lbnQsXHJcbiAgICBEeGNUcmFuc2FjdGlvbnNDb21wb25lbnQsXHJcbiAgICBEeGNUcmFuc2FjdGlvbkNvbXBvbmVudFxyXG4gIF0sXHJcbiAgaW1wb3J0czogW1xyXG4gICAgQ29tbW9uTW9kdWxlLFxyXG4gICAgTWF0QnV0dG9uTW9kdWxlLFxyXG4gICAgTWF0VG9vbHRpcE1vZHVsZSxcclxuICAgIER4Y0J1dHRvbk1vZHVsZSxcclxuICAgIER4Y1NwaW5uZXJNb2R1bGUsXHJcbiAgICBCcm93c2VyQW5pbWF0aW9uc01vZHVsZSxcclxuICAgIE1hdFByb2dyZXNzU3Bpbm5lck1vZHVsZVxyXG4gIF0sXHJcbiAgZXhwb3J0czogW1xyXG4gICAgRHhjVXBsb2FkQ29tcG9uZW50LFxyXG4gICAgRHhjRHJhZ0FuZERyb3BDb21wb25lbnQsXHJcbiAgICBEeGNGaWxlUHJldmlld0NvbXBvbmVudCxcclxuICAgIER4Y0ZpbGVzUHJldmlld0NvbXBvbmVudCxcclxuICAgIER4Y1VwbG9hZEJ1dHRvbnNDb21wb25lbnQsXHJcbiAgICBEeGNGaWxlc1RvVXBsb2FkQ29tcG9uZW50LFxyXG4gICAgRHhjVHJhbnNhY3Rpb25zQ29tcG9uZW50LFxyXG4gICAgRHhjVHJhbnNhY3Rpb25Db21wb25lbnRcclxuICBdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEWENVcGxvYWRNb2R1bGUge31cclxuIl19