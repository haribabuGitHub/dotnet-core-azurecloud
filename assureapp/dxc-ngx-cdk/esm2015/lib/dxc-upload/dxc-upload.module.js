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
export class DXCUploadModule {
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXVwbG9hZC5tb2R1bGUuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtdXBsb2FkL2R4Yy11cGxvYWQubW9kdWxlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUN6QyxPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0saUJBQWlCLENBQUM7QUFDL0MsT0FBTyxFQUFFLGVBQWUsRUFBRSxnQkFBZ0IsRUFBRSxNQUFNLG1CQUFtQixDQUFDO0FBQ3RFLE9BQU8sRUFBRSx1QkFBdUIsRUFBRSxNQUFNLHNDQUFzQyxDQUFDO0FBQy9FLE9BQU8sRUFBRSxrQkFBa0IsRUFBRSxNQUFNLHdCQUF3QixDQUFDO0FBQzVELE9BQU8sRUFBRSx1QkFBdUIsRUFBRSxNQUFNLGlEQUFpRCxDQUFDO0FBQzFGLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLHFEQUFxRCxDQUFDO0FBQ2hHLE9BQU8sRUFBRSx3QkFBd0IsRUFBRSxNQUFNLHFFQUFxRSxDQUFDO0FBQy9HLE9BQU8sRUFBRSx1QkFBdUIsRUFBRSxNQUFNLHFGQUFxRixDQUFDO0FBQzlILE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLHVFQUF1RSxDQUFDO0FBQ2xILE9BQU8sRUFBRSx3QkFBd0IsRUFBRSxNQUFNLCtDQUErQyxDQUFDO0FBQ3pGLE9BQU8sRUFBRSx1QkFBdUIsRUFBRSxNQUFNLDhEQUE4RCxDQUFDO0FBQ3ZHLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxpQ0FBaUMsQ0FBQztBQUNsRSxPQUFPLEVBQUUsZ0JBQWdCLEVBQUUsTUFBTSxtQ0FBbUMsQ0FBQztBQUNyRSxPQUFPLEVBQUUsd0JBQXdCLEVBQWlCLE1BQU0sbUJBQW1CLENBQUM7QUFrQzVFLE1BQU0sT0FBTyxlQUFlOzs7WUEvQjNCLFFBQVEsU0FBQztnQkFDUixZQUFZLEVBQUU7b0JBQ1osa0JBQWtCO29CQUNsQix1QkFBdUI7b0JBQ3ZCLHVCQUF1QjtvQkFDdkIsd0JBQXdCO29CQUN4Qix5QkFBeUI7b0JBQ3pCLHlCQUF5QjtvQkFDekIsd0JBQXdCO29CQUN4Qix1QkFBdUI7aUJBQ3hCO2dCQUNELE9BQU8sRUFBRTtvQkFDUCxZQUFZO29CQUNaLGVBQWU7b0JBQ2YsZ0JBQWdCO29CQUNoQixlQUFlO29CQUNmLGdCQUFnQjtvQkFDaEIsdUJBQXVCO29CQUN2Qix3QkFBd0I7aUJBQ3pCO2dCQUNELE9BQU8sRUFBRTtvQkFDUCxrQkFBa0I7b0JBQ2xCLHVCQUF1QjtvQkFDdkIsdUJBQXVCO29CQUN2Qix3QkFBd0I7b0JBQ3hCLHlCQUF5QjtvQkFDekIseUJBQXlCO29CQUN6Qix3QkFBd0I7b0JBQ3hCLHVCQUF1QjtpQkFDeEI7YUFDRiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IE5nTW9kdWxlIH0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgQ29tbW9uTW9kdWxlIH0gZnJvbSBcIkBhbmd1bGFyL2NvbW1vblwiO1xyXG5pbXBvcnQgeyBNYXRCdXR0b25Nb2R1bGUsIE1hdFRvb2x0aXBNb2R1bGUgfSBmcm9tIFwiQGFuZ3VsYXIvbWF0ZXJpYWxcIjtcclxuaW1wb3J0IHsgQnJvd3NlckFuaW1hdGlvbnNNb2R1bGUgfSBmcm9tICdAYW5ndWxhci9wbGF0Zm9ybS1icm93c2VyL2FuaW1hdGlvbnMnO1xyXG5pbXBvcnQgeyBEeGNVcGxvYWRDb21wb25lbnQgfSBmcm9tIFwiLi9keGMtdXBsb2FkLmNvbXBvbmVudFwiO1xyXG5pbXBvcnQgeyBEeGNEcmFnQW5kRHJvcENvbXBvbmVudCB9IGZyb20gXCIuL2R4Yy1kcmFnLWFuZC1kcm9wL2R4Yy1kcmFnLWFuZC1kcm9wLmNvbXBvbmVudFwiO1xyXG5pbXBvcnQgeyBEeGNGaWxlc1RvVXBsb2FkQ29tcG9uZW50IH0gZnJvbSBcIi4vZHhjLWZpbGVzLXRvLXVwbG9hZC9keGMtZmlsZXMtdG8tdXBsb2FkLmNvbXBvbmVudFwiO1xyXG5pbXBvcnQgeyBEeGNGaWxlc1ByZXZpZXdDb21wb25lbnQgfSBmcm9tIFwiLi9keGMtZmlsZXMtdG8tdXBsb2FkL2R4Yy1maWxlcy1wcmV2aWV3L2R4Yy1maWxlcy1wcmV2aWV3LmNvbXBvbmVudFwiO1xyXG5pbXBvcnQgeyBEeGNGaWxlUHJldmlld0NvbXBvbmVudCB9IGZyb20gXCIuL2R4Yy1maWxlcy10by11cGxvYWQvZHhjLWZpbGVzLXByZXZpZXcvZHhjLWZpbGUtcHJldmlldy9keGMtZmlsZS1wcmV2aWV3LmNvbXBvbmVudFwiO1xyXG5pbXBvcnQgeyBEeGNVcGxvYWRCdXR0b25zQ29tcG9uZW50IH0gZnJvbSBcIi4vZHhjLWZpbGVzLXRvLXVwbG9hZC9keGMtdXBsb2FkLWJ1dHRvbnMvZHhjLXVwbG9hZC1idXR0b25zLmNvbXBvbmVudFwiO1xyXG5pbXBvcnQgeyBEeGNUcmFuc2FjdGlvbnNDb21wb25lbnQgfSBmcm9tIFwiLi9keGMtdHJhbnNhY3Rpb25zL2R4Yy10cmFuc2FjdGlvbnMuY29tcG9uZW50XCI7XHJcbmltcG9ydCB7IER4Y1RyYW5zYWN0aW9uQ29tcG9uZW50IH0gZnJvbSBcIi4vZHhjLXRyYW5zYWN0aW9ucy9keGMtdHJhbnNhY3Rpb24vZHhjLXRyYW5zYWN0aW9uLmNvbXBvbmVudFwiO1xyXG5pbXBvcnQgeyBEeGNCdXR0b25Nb2R1bGUgfSBmcm9tIFwiLi4vZHhjLWJ1dHRvbi9keGMtYnV0dG9uLm1vZHVsZVwiO1xyXG5pbXBvcnQgeyBEeGNTcGlubmVyTW9kdWxlIH0gZnJvbSBcIi4uL2R4Yy1zcGlubmVyL2R4Yy1zcGlubmVyLm1vZHVsZVwiO1xyXG5pbXBvcnQgeyBNYXRQcm9ncmVzc1NwaW5uZXJNb2R1bGUsIE1hdEljb25Nb2R1bGUgfSBmcm9tICdAYW5ndWxhci9tYXRlcmlhbCc7XHJcblxyXG5cclxuQE5nTW9kdWxlKHtcclxuICBkZWNsYXJhdGlvbnM6IFtcclxuICAgIER4Y1VwbG9hZENvbXBvbmVudCxcclxuICAgIER4Y0RyYWdBbmREcm9wQ29tcG9uZW50LFxyXG4gICAgRHhjRmlsZVByZXZpZXdDb21wb25lbnQsXHJcbiAgICBEeGNGaWxlc1ByZXZpZXdDb21wb25lbnQsXHJcbiAgICBEeGNVcGxvYWRCdXR0b25zQ29tcG9uZW50LFxyXG4gICAgRHhjRmlsZXNUb1VwbG9hZENvbXBvbmVudCxcclxuICAgIER4Y1RyYW5zYWN0aW9uc0NvbXBvbmVudCxcclxuICAgIER4Y1RyYW5zYWN0aW9uQ29tcG9uZW50XHJcbiAgXSxcclxuICBpbXBvcnRzOiBbXHJcbiAgICBDb21tb25Nb2R1bGUsXHJcbiAgICBNYXRCdXR0b25Nb2R1bGUsXHJcbiAgICBNYXRUb29sdGlwTW9kdWxlLFxyXG4gICAgRHhjQnV0dG9uTW9kdWxlLFxyXG4gICAgRHhjU3Bpbm5lck1vZHVsZSxcclxuICAgIEJyb3dzZXJBbmltYXRpb25zTW9kdWxlLFxyXG4gICAgTWF0UHJvZ3Jlc3NTcGlubmVyTW9kdWxlXHJcbiAgXSxcclxuICBleHBvcnRzOiBbXHJcbiAgICBEeGNVcGxvYWRDb21wb25lbnQsXHJcbiAgICBEeGNEcmFnQW5kRHJvcENvbXBvbmVudCxcclxuICAgIER4Y0ZpbGVQcmV2aWV3Q29tcG9uZW50LFxyXG4gICAgRHhjRmlsZXNQcmV2aWV3Q29tcG9uZW50LFxyXG4gICAgRHhjVXBsb2FkQnV0dG9uc0NvbXBvbmVudCxcclxuICAgIER4Y0ZpbGVzVG9VcGxvYWRDb21wb25lbnQsXHJcbiAgICBEeGNUcmFuc2FjdGlvbnNDb21wb25lbnQsXHJcbiAgICBEeGNUcmFuc2FjdGlvbkNvbXBvbmVudFxyXG4gIF1cclxufSlcclxuZXhwb3J0IGNsYXNzIERYQ1VwbG9hZE1vZHVsZSB7fVxyXG4iXX0=