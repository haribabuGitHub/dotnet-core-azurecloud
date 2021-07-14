import { NgModule } from "@angular/core";
import { CommonModule } from "@angular/common";
import { MatTooltipModule } from "@angular/material/tooltip";
import { MatButtonModule } from "@angular/material/button";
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
import { MatProgressSpinnerModule } from "@angular/material/progress-spinner";
export class DxcUploadModule {
}
DxcUploadModule.decorators = [
    { type: NgModule, args: [{
                declarations: [
                    DxcUploadComponent,
                    DxcDragAndDropComponent,
                    DxcFilePreviewComponent,
                    DxcFilesPreviewComponent,
                    DxcUploadButtonsComponent,
                    DxcFilesToUploadComponent,
                    DxcTransactionsComponent,
                    DxcTransactionComponent,
                ],
                imports: [
                    CommonModule,
                    MatButtonModule,
                    MatTooltipModule,
                    DxcButtonModule,
                    DxcSpinnerModule,
                    MatProgressSpinnerModule,
                ],
                exports: [
                    DxcUploadComponent,
                    DxcDragAndDropComponent,
                    DxcFilePreviewComponent,
                    DxcFilesPreviewComponent,
                    DxcUploadButtonsComponent,
                    DxcFilesToUploadComponent,
                    DxcTransactionsComponent,
                    DxcTransactionComponent,
                ],
            },] }
];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXVwbG9hZC5tb2R1bGUuanMiLCJzb3VyY2VSb290IjoiQzovUHJvamVjdC9Bc3N1cmVDbGFpbXNEZXYvQXNzdXJlQ2xhaW1zRGV2L25neC1hc3N1cmVhcHAvaGFsc3RhY2stYW5ndWxhci1tYXN0ZXIvcHJvamVjdHMvZHhjLW5neC1jZGsvc3JjLyIsInNvdXJjZXMiOlsibGliL2R4Yy11cGxvYWQvZHhjLXVwbG9hZC5tb2R1bGUudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUN6QyxPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0saUJBQWlCLENBQUM7QUFDL0MsT0FBTyxFQUFFLGdCQUFnQixFQUFFLE1BQU0sMkJBQTJCLENBQUM7QUFDN0QsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLDBCQUEwQixDQUFDO0FBQzNELE9BQU8sRUFBRSxrQkFBa0IsRUFBRSxNQUFNLHdCQUF3QixDQUFDO0FBQzVELE9BQU8sRUFBRSx1QkFBdUIsRUFBRSxNQUFNLGlEQUFpRCxDQUFDO0FBQzFGLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLHFEQUFxRCxDQUFDO0FBQ2hHLE9BQU8sRUFBRSx3QkFBd0IsRUFBRSxNQUFNLHFFQUFxRSxDQUFDO0FBQy9HLE9BQU8sRUFBRSx1QkFBdUIsRUFBRSxNQUFNLHFGQUFxRixDQUFDO0FBQzlILE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLHVFQUF1RSxDQUFDO0FBQ2xILE9BQU8sRUFBRSx3QkFBd0IsRUFBRSxNQUFNLCtDQUErQyxDQUFDO0FBQ3pGLE9BQU8sRUFBRSx1QkFBdUIsRUFBRSxNQUFNLDhEQUE4RCxDQUFDO0FBQ3ZHLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxpQ0FBaUMsQ0FBQztBQUNsRSxPQUFPLEVBQUUsZ0JBQWdCLEVBQUUsTUFBTSxtQ0FBbUMsQ0FBQztBQUNyRSxPQUFPLEVBQUUsd0JBQXdCLEVBQUUsTUFBTSxvQ0FBb0MsQ0FBQztBQWdDOUUsTUFBTSxPQUFPLGVBQWU7OztZQTlCM0IsUUFBUSxTQUFDO2dCQUNSLFlBQVksRUFBRTtvQkFDWixrQkFBa0I7b0JBQ2xCLHVCQUF1QjtvQkFDdkIsdUJBQXVCO29CQUN2Qix3QkFBd0I7b0JBQ3hCLHlCQUF5QjtvQkFDekIseUJBQXlCO29CQUN6Qix3QkFBd0I7b0JBQ3hCLHVCQUF1QjtpQkFDeEI7Z0JBQ0QsT0FBTyxFQUFFO29CQUNQLFlBQVk7b0JBQ1osZUFBZTtvQkFDZixnQkFBZ0I7b0JBQ2hCLGVBQWU7b0JBQ2YsZ0JBQWdCO29CQUNoQix3QkFBd0I7aUJBQ3pCO2dCQUNELE9BQU8sRUFBRTtvQkFDUCxrQkFBa0I7b0JBQ2xCLHVCQUF1QjtvQkFDdkIsdUJBQXVCO29CQUN2Qix3QkFBd0I7b0JBQ3hCLHlCQUF5QjtvQkFDekIseUJBQXlCO29CQUN6Qix3QkFBd0I7b0JBQ3hCLHVCQUF1QjtpQkFDeEI7YUFDRiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IE5nTW9kdWxlIH0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgQ29tbW9uTW9kdWxlIH0gZnJvbSBcIkBhbmd1bGFyL2NvbW1vblwiO1xyXG5pbXBvcnQgeyBNYXRUb29sdGlwTW9kdWxlIH0gZnJvbSBcIkBhbmd1bGFyL21hdGVyaWFsL3Rvb2x0aXBcIjtcclxuaW1wb3J0IHsgTWF0QnV0dG9uTW9kdWxlIH0gZnJvbSBcIkBhbmd1bGFyL21hdGVyaWFsL2J1dHRvblwiO1xyXG5pbXBvcnQgeyBEeGNVcGxvYWRDb21wb25lbnQgfSBmcm9tIFwiLi9keGMtdXBsb2FkLmNvbXBvbmVudFwiO1xyXG5pbXBvcnQgeyBEeGNEcmFnQW5kRHJvcENvbXBvbmVudCB9IGZyb20gXCIuL2R4Yy1kcmFnLWFuZC1kcm9wL2R4Yy1kcmFnLWFuZC1kcm9wLmNvbXBvbmVudFwiO1xyXG5pbXBvcnQgeyBEeGNGaWxlc1RvVXBsb2FkQ29tcG9uZW50IH0gZnJvbSBcIi4vZHhjLWZpbGVzLXRvLXVwbG9hZC9keGMtZmlsZXMtdG8tdXBsb2FkLmNvbXBvbmVudFwiO1xyXG5pbXBvcnQgeyBEeGNGaWxlc1ByZXZpZXdDb21wb25lbnQgfSBmcm9tIFwiLi9keGMtZmlsZXMtdG8tdXBsb2FkL2R4Yy1maWxlcy1wcmV2aWV3L2R4Yy1maWxlcy1wcmV2aWV3LmNvbXBvbmVudFwiO1xyXG5pbXBvcnQgeyBEeGNGaWxlUHJldmlld0NvbXBvbmVudCB9IGZyb20gXCIuL2R4Yy1maWxlcy10by11cGxvYWQvZHhjLWZpbGVzLXByZXZpZXcvZHhjLWZpbGUtcHJldmlldy9keGMtZmlsZS1wcmV2aWV3LmNvbXBvbmVudFwiO1xyXG5pbXBvcnQgeyBEeGNVcGxvYWRCdXR0b25zQ29tcG9uZW50IH0gZnJvbSBcIi4vZHhjLWZpbGVzLXRvLXVwbG9hZC9keGMtdXBsb2FkLWJ1dHRvbnMvZHhjLXVwbG9hZC1idXR0b25zLmNvbXBvbmVudFwiO1xyXG5pbXBvcnQgeyBEeGNUcmFuc2FjdGlvbnNDb21wb25lbnQgfSBmcm9tIFwiLi9keGMtdHJhbnNhY3Rpb25zL2R4Yy10cmFuc2FjdGlvbnMuY29tcG9uZW50XCI7XHJcbmltcG9ydCB7IER4Y1RyYW5zYWN0aW9uQ29tcG9uZW50IH0gZnJvbSBcIi4vZHhjLXRyYW5zYWN0aW9ucy9keGMtdHJhbnNhY3Rpb24vZHhjLXRyYW5zYWN0aW9uLmNvbXBvbmVudFwiO1xyXG5pbXBvcnQgeyBEeGNCdXR0b25Nb2R1bGUgfSBmcm9tIFwiLi4vZHhjLWJ1dHRvbi9keGMtYnV0dG9uLm1vZHVsZVwiO1xyXG5pbXBvcnQgeyBEeGNTcGlubmVyTW9kdWxlIH0gZnJvbSBcIi4uL2R4Yy1zcGlubmVyL2R4Yy1zcGlubmVyLm1vZHVsZVwiO1xyXG5pbXBvcnQgeyBNYXRQcm9ncmVzc1NwaW5uZXJNb2R1bGUgfSBmcm9tIFwiQGFuZ3VsYXIvbWF0ZXJpYWwvcHJvZ3Jlc3Mtc3Bpbm5lclwiO1xyXG5cclxuQE5nTW9kdWxlKHtcclxuICBkZWNsYXJhdGlvbnM6IFtcclxuICAgIER4Y1VwbG9hZENvbXBvbmVudCxcclxuICAgIER4Y0RyYWdBbmREcm9wQ29tcG9uZW50LFxyXG4gICAgRHhjRmlsZVByZXZpZXdDb21wb25lbnQsXHJcbiAgICBEeGNGaWxlc1ByZXZpZXdDb21wb25lbnQsXHJcbiAgICBEeGNVcGxvYWRCdXR0b25zQ29tcG9uZW50LFxyXG4gICAgRHhjRmlsZXNUb1VwbG9hZENvbXBvbmVudCxcclxuICAgIER4Y1RyYW5zYWN0aW9uc0NvbXBvbmVudCxcclxuICAgIER4Y1RyYW5zYWN0aW9uQ29tcG9uZW50LFxyXG4gIF0sXHJcbiAgaW1wb3J0czogW1xyXG4gICAgQ29tbW9uTW9kdWxlLFxyXG4gICAgTWF0QnV0dG9uTW9kdWxlLFxyXG4gICAgTWF0VG9vbHRpcE1vZHVsZSxcclxuICAgIER4Y0J1dHRvbk1vZHVsZSxcclxuICAgIER4Y1NwaW5uZXJNb2R1bGUsXHJcbiAgICBNYXRQcm9ncmVzc1NwaW5uZXJNb2R1bGUsXHJcbiAgXSxcclxuICBleHBvcnRzOiBbXHJcbiAgICBEeGNVcGxvYWRDb21wb25lbnQsXHJcbiAgICBEeGNEcmFnQW5kRHJvcENvbXBvbmVudCxcclxuICAgIER4Y0ZpbGVQcmV2aWV3Q29tcG9uZW50LFxyXG4gICAgRHhjRmlsZXNQcmV2aWV3Q29tcG9uZW50LFxyXG4gICAgRHhjVXBsb2FkQnV0dG9uc0NvbXBvbmVudCxcclxuICAgIER4Y0ZpbGVzVG9VcGxvYWRDb21wb25lbnQsXHJcbiAgICBEeGNUcmFuc2FjdGlvbnNDb21wb25lbnQsXHJcbiAgICBEeGNUcmFuc2FjdGlvbkNvbXBvbmVudCxcclxuICBdLFxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjVXBsb2FkTW9kdWxlIHt9XHJcbiJdfQ==