import { RequiredFormat } from './../models/startup/configuration.model';
import { ConfigurationsetupService } from './../services/startup/configurationsetup.service';
import { Component, Input, ChangeDetectionStrategy, ChangeDetectorRef, ViewChild } from '@angular/core';
export class DxcLabelComponent {
    constructor(changeDetecorRef, configService) {
        this.changeDetecorRef = changeDetecorRef;
        this.configService = configService;
        this.text = '';
        this.required = false;
        this.infoToolTip = false;
        this.infoToolTipText = '';
        this.infoToolTipPos = 'right';
        this.showInfoToolTip = false;
        this.requiredFormat = RequiredFormat.STAR;
        this.requiredFormatList = RequiredFormat;
        this.infoHide = () => {
            if (this.matTooltip) {
                this.matTooltip.hide();
            }
        };
        this.infoShow = () => {
            if (this.matTooltip) {
                this.matTooltip.show();
            }
        };
        this.requiredFormat = this.configService.configservice !== undefined ? this.configService.configservice.REQUIRED : 0;
    }
    ngOnInit() {
    }
    ngOnChanges(change) {
        if (change.text !== undefined
            && (change.text.currentValue !== change.text.previousValue)) {
            this.changeDetecorRef.markForCheck();
        }
    }
}
DxcLabelComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-label',
                template: "<div class=\"row ml-0 mr-0 mt-2\">\r\n  <span class=\"col-md col-sm padding-zero\">\r\n    <label id=\"cl_{{id}}\" for=\"{{text}}\" class=\"control-label text-decoration label-mx-width\" matTooltip=\"{{text}}\"\r\n      attr.aria-label=\"{{text}}\" [class.borderlineformat]=\"required && requiredFormat === requiredFormatList.BORDER\"\r\n      [class.underlineformat]=\"required && requiredFormat === requiredFormatList.UNDERLINE\">{{text}}</label>\r\n    <span class=\"col-md col-sm label-accociate padding-zero\">\r\n      <span class=\"required label-required-icon\" *ngIf=\"required && requiredFormat === requiredFormatList.STAR\">*</span>\r\n      <span class=\"label-help-container\">\r\n        <sup id=\"info_{{id}}\" class=\"icon-dxc-wrapper\" *ngIf=\"infoToolTip\" tabindex=\"0\"\r\n          [attr.aria-label]=\"infoToolTipText\" role=\"info\">\r\n          <mat-icon #tooltip1=\"matTooltip\" class=\"mat-icon material-icons infoicon label-icon\"\r\n            [matTooltip]=\"infoToolTipText\" [matTooltipPosition]=\"infoToolTipPos\">info</mat-icon>\r\n        </sup>\r\n      </span>\r\n    </span>\r\n  </span>\r\n\r\n</div>\r\n",
                changeDetection: ChangeDetectionStrategy.OnPush,
                styles: [".text-decoration{overflow:hidden;text-overflow:ellipsis;white-space:nowrap}.underlineformat{font-weight:800;text-decoration:underline}.borderlineformat{border-left:5px solid red}.required{color:red}.required,.tooltip{font-size:100%;font-weight:700;vertical-align:top}.infoicon{font-size:17px!important;line-height:2.003}.label-mx-width{float:left;max-width:calc(100% - 30px)!important}.padding-zero{padding:0!important}.label-accociate{float:left;margin:0!important;position:relative;width:30px}.label-accociate .label-help-container,.label-accociate .label-required-icon{position:absolute!important}.label-accociate .label-required-icon{left:0!important;top:-4px!important}.label-accociate .label-help-container{left:10px!important;top:-1px!important}.label-accociate .label-icon{height:16px!important;width:16px!important}"]
            },] }
];
DxcLabelComponent.ctorParameters = () => [
    { type: ChangeDetectorRef },
    { type: ConfigurationsetupService }
];
DxcLabelComponent.propDecorators = {
    text: [{ type: Input }],
    id: [{ type: Input }],
    required: [{ type: Input }],
    infoToolTip: [{ type: Input, args: ['infotooltip',] }],
    infoToolTipText: [{ type: Input, args: ['infotooltiptext',] }],
    infoToolTipPos: [{ type: Input, args: ['infotooltippos',] }],
    showInfoToolTip: [{ type: Input, args: ['showinfotooltip',] }],
    matTooltip: [{ type: ViewChild, args: ['tooltip1', { static: false },] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWxhYmVsLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJDOi9Qcm9qZWN0L0Fzc3VyZUNsYWltc0Rldi9Bc3N1cmVDbGFpbXNEZXYvbmd4LWFzc3VyZWFwcC9oYWxzdGFjay1hbmd1bGFyLW1hc3Rlci9wcm9qZWN0cy9keGMtbmd4LWNkay9zcmMvIiwic291cmNlcyI6WyJsaWIvZHhjLWxhYmVsL2R4Yy1sYWJlbC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQ0EsT0FBTyxFQUFFLGNBQWMsRUFBRSxNQUFNLHlDQUF5QyxDQUFDO0FBQ3pFLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLGtEQUFrRCxDQUFDO0FBQzdGLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUE0Qix1QkFBdUIsRUFBRSxpQkFBaUIsRUFBRSxTQUFTLEVBQWMsTUFBTSxlQUFlLENBQUM7QUFRdEosTUFBTSxPQUFPLGlCQUFpQjtJQWM1QixZQUFvQixnQkFBbUMsRUFDN0MsYUFBd0M7UUFEOUIscUJBQWdCLEdBQWhCLGdCQUFnQixDQUFtQjtRQUM3QyxrQkFBYSxHQUFiLGFBQWEsQ0FBMkI7UUFkekMsU0FBSSxHQUFHLEVBQUUsQ0FBQztRQUVWLGFBQVEsR0FBRyxLQUFLLENBQUM7UUFDSixnQkFBVyxHQUFHLEtBQUssQ0FBQztRQUNoQixvQkFBZSxHQUFHLEVBQUUsQ0FBQztRQUN0QixtQkFBYyxHQUFHLE9BQU8sQ0FBQztRQUN4QixvQkFBZSxHQUFHLEtBQUssQ0FBQztRQUlsRCxtQkFBYyxHQUFHLGNBQWMsQ0FBQyxJQUFJLENBQUM7UUFDckMsdUJBQWtCLEdBQUcsY0FBYyxDQUFDO1FBa0JwQyxhQUFRLEdBQUcsR0FBRyxFQUFFO1lBQ2QsSUFBSSxJQUFJLENBQUMsVUFBVSxFQUFFO2dCQUNuQixJQUFJLENBQUMsVUFBVSxDQUFDLElBQUksRUFBRSxDQUFDO2FBQ3hCO1FBQ0gsQ0FBQyxDQUFBO1FBQ0QsYUFBUSxHQUFHLEdBQUcsRUFBRTtZQUNkLElBQUksSUFBSSxDQUFDLFVBQVUsRUFBRTtnQkFDbkIsSUFBSSxDQUFDLFVBQVUsQ0FBQyxJQUFJLEVBQUUsQ0FBQzthQUN4QjtRQUNILENBQUMsQ0FBQTtRQXZCQyxJQUFJLENBQUMsY0FBYyxHQUFHLElBQUksQ0FBQyxhQUFhLENBQUMsYUFBYSxLQUFLLFNBQVMsQ0FBQyxDQUFDLENBQUMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxhQUFhLENBQUMsUUFBUSxDQUFDLENBQUMsQ0FBQyxDQUFDLENBQUM7SUFDdkgsQ0FBQztJQUVELFFBQVE7SUFDUixDQUFDO0lBRUQsV0FBVyxDQUFDLE1BQXFCO1FBQy9CLElBQUksTUFBTSxDQUFDLElBQUksS0FBSyxTQUFTO2VBQ3hCLENBQUMsTUFBTSxDQUFDLElBQUksQ0FBQyxZQUFZLEtBQUssTUFBTSxDQUFDLElBQUksQ0FBQyxhQUFhLENBQUMsRUFBRTtZQUM3RCxJQUFJLENBQUMsZ0JBQWdCLENBQUMsWUFBWSxFQUFFLENBQUM7U0FDdEM7SUFFSCxDQUFDOzs7WUFsQ0YsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxXQUFXO2dCQUNyQixrb0NBQXlDO2dCQUV6QyxlQUFlLEVBQUUsdUJBQXVCLENBQUMsTUFBTTs7YUFDaEQ7OztZQVBxRixpQkFBaUI7WUFEOUYseUJBQXlCOzs7bUJBVS9CLEtBQUs7aUJBQ0wsS0FBSzt1QkFDTCxLQUFLOzBCQUNMLEtBQUssU0FBQyxhQUFhOzhCQUNuQixLQUFLLFNBQUMsaUJBQWlCOzZCQUN2QixLQUFLLFNBQUMsZ0JBQWdCOzhCQUN0QixLQUFLLFNBQUMsaUJBQWlCO3lCQUV2QixTQUFTLFNBQUMsVUFBVSxFQUFFLEVBQUUsTUFBTSxFQUFFLEtBQUssRUFBRSIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IE5HX1ZBTFVFX0FDQ0VTU09SIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBSZXF1aXJlZEZvcm1hdCB9IGZyb20gJy4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLy4uL3NlcnZpY2VzL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIE9uQ2hhbmdlcywgU2ltcGxlQ2hhbmdlcywgQ2hhbmdlRGV0ZWN0aW9uU3RyYXRlZ3ksIENoYW5nZURldGVjdG9yUmVmLCBWaWV3Q2hpbGQsIEVsZW1lbnRSZWYgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgTWF0VG9vbHRpcCB9IGZyb20gJ0Bhbmd1bGFyL21hdGVyaWFsL3Rvb2x0aXAnO1xyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1sYWJlbCcsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL2R4Yy1sYWJlbC5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vZHhjLWxhYmVsLmNvbXBvbmVudC5zY3NzJ10sXHJcbiAgY2hhbmdlRGV0ZWN0aW9uOiBDaGFuZ2VEZXRlY3Rpb25TdHJhdGVneS5PblB1c2hcclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y0xhYmVsQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0LCBPbkNoYW5nZXMge1xyXG4gIEBJbnB1dCgpIHRleHQgPSAnJztcclxuICBASW5wdXQoKSBpZDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHJlcXVpcmVkID0gZmFsc2U7XHJcbiAgQElucHV0KCdpbmZvdG9vbHRpcCcpIGluZm9Ub29sVGlwID0gZmFsc2U7XHJcbiAgQElucHV0KCdpbmZvdG9vbHRpcHRleHQnKSBpbmZvVG9vbFRpcFRleHQgPSAnJztcclxuICBASW5wdXQoJ2luZm90b29sdGlwcG9zJykgaW5mb1Rvb2xUaXBQb3MgPSAncmlnaHQnO1xyXG4gIEBJbnB1dCgnc2hvd2luZm90b29sdGlwJykgc2hvd0luZm9Ub29sVGlwID0gZmFsc2U7XHJcblxyXG4gIEBWaWV3Q2hpbGQoJ3Rvb2x0aXAxJywgeyBzdGF0aWM6IGZhbHNlIH0pIG1hdFRvb2x0aXA7XHJcblxyXG4gIHJlcXVpcmVkRm9ybWF0ID0gUmVxdWlyZWRGb3JtYXQuU1RBUjtcclxuICByZXF1aXJlZEZvcm1hdExpc3QgPSBSZXF1aXJlZEZvcm1hdDtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBjaGFuZ2VEZXRlY29yUmVmOiBDaGFuZ2VEZXRlY3RvclJlZixcclxuICAgIHByaXZhdGUgY29uZmlnU2VydmljZTogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSkge1xyXG4gICAgdGhpcy5yZXF1aXJlZEZvcm1hdCA9IHRoaXMuY29uZmlnU2VydmljZS5jb25maWdzZXJ2aWNlICE9PSB1bmRlZmluZWQgPyB0aGlzLmNvbmZpZ1NlcnZpY2UuY29uZmlnc2VydmljZS5SRVFVSVJFRCA6IDA7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICB9XHJcblxyXG4gIG5nT25DaGFuZ2VzKGNoYW5nZTogU2ltcGxlQ2hhbmdlcykge1xyXG4gICAgaWYgKGNoYW5nZS50ZXh0ICE9PSB1bmRlZmluZWRcclxuICAgICAgJiYgKGNoYW5nZS50ZXh0LmN1cnJlbnRWYWx1ZSAhPT0gY2hhbmdlLnRleHQucHJldmlvdXNWYWx1ZSkpIHtcclxuICAgICAgdGhpcy5jaGFuZ2VEZXRlY29yUmVmLm1hcmtGb3JDaGVjaygpO1xyXG4gICAgfVxyXG5cclxuICB9XHJcblxyXG4gIGluZm9IaWRlID0gKCkgPT4ge1xyXG4gICAgaWYgKHRoaXMubWF0VG9vbHRpcCkge1xyXG4gICAgICB0aGlzLm1hdFRvb2x0aXAuaGlkZSgpO1xyXG4gICAgfVxyXG4gIH1cclxuICBpbmZvU2hvdyA9ICgpID0+IHtcclxuICAgIGlmICh0aGlzLm1hdFRvb2x0aXApIHtcclxuICAgICAgdGhpcy5tYXRUb29sdGlwLnNob3coKTtcclxuICAgIH1cclxuICB9XHJcbn1cclxuIl19