/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/label/label.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { RequiredFormat } from './../../models/startup/configuration.model';
import { ConfigurationsetupService } from './../../services/startup/configurationsetup.service';
import { Component, Input, ChangeDetectionStrategy, ChangeDetectorRef, ViewChild } from '@angular/core';
export class LabelComponent {
    /**
     * @param {?} changeDetecorRef
     * @param {?} configService
     */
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
        this.infoHide = (/**
         * @return {?}
         */
        () => {
            if (this.matTooltip) {
                this.matTooltip.hide();
            }
        });
        this.infoShow = (/**
         * @return {?}
         */
        () => {
            if (this.matTooltip) {
                this.matTooltip.show();
            }
        });
        this.requiredFormat = this.configService.configservice !== undefined ? this.configService.configservice.REQUIRED : 0;
    }
    /**
     * @return {?}
     */
    ngOnInit() {
    }
    /**
     * @param {?} change
     * @return {?}
     */
    ngOnChanges(change) {
        if (change.text !== undefined
            && (change.text.currentValue !== change.text.previousValue)) {
            this.changeDetecorRef.markForCheck();
        }
    }
}
LabelComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-label',
                template: "<div class=\"row ml-0 mr-0 mt-2\">\r\n  <span class=\"col-md col-sm padding-zero\">\r\n    <label id=\"cl_{{id}}\" for=\"{{text}}\" class=\"control-label text-decoration label-mx-width\" matTooltip=\"{{text}}\"\r\n      attr.aria-label=\"{{text}}\" [class.borderlineformat]=\"required && requiredFormat === requiredFormatList.BORDER\"\r\n      [class.underlineformat]=\"required && requiredFormat === requiredFormatList.UNDERLINE\">{{text}}</label>\r\n    <span class=\"col-md col-sm label-accociate padding-zero\">\r\n      <span class=\"required label-required-icon\" *ngIf=\"required && requiredFormat === requiredFormatList.STAR\">*</span>\r\n      <span class=\"label-help-container\">\r\n        <sup id=\"info_{{id}}\" class=\"icon-dxc-wrapper\" *ngIf=\"infoToolTip\" tabindex=\"0\"\r\n          [attr.aria-label]=\"infoToolTipText\" role=\"info\">\r\n          <mat-icon #tooltip1=\"matTooltip\" class=\"mat-icon material-icons infoicon label-icon\"\r\n            [matTooltip]=\"infoToolTipText\" [matTooltipPosition]=\"infoToolTipPos\">info</mat-icon>\r\n        </sup>\r\n      </span>\r\n    </span>\r\n  </span>\r\n\r\n</div>\r\n",
                changeDetection: ChangeDetectionStrategy.OnPush,
                styles: [".text-decoration{overflow:hidden;white-space:nowrap;text-overflow:ellipsis}.underlineformat{text-decoration:underline;font-weight:800}.borderlineformat{border-left:5px solid red}.required{vertical-align:top;color:red;font-size:100%;font-weight:700}.tooltip{vertical-align:top;font-size:100%;font-weight:700}.infoicon{font-size:17px!important;line-height:2.003}.label-mx-width{max-width:calc(100% - 30px)!important;float:left}.padding-zero{padding:0!important}.label-accociate{position:relative;float:left;margin:0!important;width:30px}.label-accociate .label-help-container,.label-accociate .label-required-icon{position:absolute!important}.label-accociate .label-required-icon{top:-4px!important;left:0!important}.label-accociate .label-help-container{left:10px!important;top:-1px!important}.label-accociate .label-icon{height:16px!important;width:16px!important}"]
            }] }
];
/** @nocollapse */
LabelComponent.ctorParameters = () => [
    { type: ChangeDetectorRef },
    { type: ConfigurationsetupService }
];
LabelComponent.propDecorators = {
    text: [{ type: Input }],
    id: [{ type: Input }],
    required: [{ type: Input }],
    infoToolTip: [{ type: Input, args: ['infotooltip',] }],
    infoToolTipText: [{ type: Input, args: ['infotooltiptext',] }],
    infoToolTipPos: [{ type: Input, args: ['infotooltippos',] }],
    showInfoToolTip: [{ type: Input, args: ['showinfotooltip',] }],
    matTooltip: [{ type: ViewChild, args: ['tooltip1', { static: false },] }]
};
if (false) {
    /** @type {?} */
    LabelComponent.prototype.text;
    /** @type {?} */
    LabelComponent.prototype.id;
    /** @type {?} */
    LabelComponent.prototype.required;
    /** @type {?} */
    LabelComponent.prototype.infoToolTip;
    /** @type {?} */
    LabelComponent.prototype.infoToolTipText;
    /** @type {?} */
    LabelComponent.prototype.infoToolTipPos;
    /** @type {?} */
    LabelComponent.prototype.showInfoToolTip;
    /** @type {?} */
    LabelComponent.prototype.matTooltip;
    /** @type {?} */
    LabelComponent.prototype.requiredFormat;
    /** @type {?} */
    LabelComponent.prototype.requiredFormatList;
    /** @type {?} */
    LabelComponent.prototype.infoHide;
    /** @type {?} */
    LabelComponent.prototype.infoShow;
    /**
     * @type {?}
     * @private
     */
    LabelComponent.prototype.changeDetecorRef;
    /**
     * @type {?}
     * @private
     */
    LabelComponent.prototype.configService;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibGFiZWwuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9sYWJlbC9sYWJlbC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFDQSxPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0sNENBQTRDLENBQUM7QUFDNUUsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0scURBQXFELENBQUM7QUFDaEcsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQTRCLHVCQUF1QixFQUFFLGlCQUFpQixFQUFFLFNBQVMsRUFBYyxNQUFNLGVBQWUsQ0FBQztBQVF0SixNQUFNLE9BQU8sY0FBYzs7Ozs7SUFjekIsWUFBb0IsZ0JBQW1DLEVBQzdDLGFBQXdDO1FBRDlCLHFCQUFnQixHQUFoQixnQkFBZ0IsQ0FBbUI7UUFDN0Msa0JBQWEsR0FBYixhQUFhLENBQTJCO1FBZHpDLFNBQUksR0FBRyxFQUFFLENBQUM7UUFFVixhQUFRLEdBQUcsS0FBSyxDQUFDO1FBQ0osZ0JBQVcsR0FBRyxLQUFLLENBQUM7UUFDaEIsb0JBQWUsR0FBRyxFQUFFLENBQUM7UUFDdEIsbUJBQWMsR0FBRyxPQUFPLENBQUM7UUFDeEIsb0JBQWUsR0FBRyxLQUFLLENBQUM7UUFJbEQsbUJBQWMsR0FBRyxjQUFjLENBQUMsSUFBSSxDQUFDO1FBQ3JDLHVCQUFrQixHQUFHLGNBQWMsQ0FBQztRQWtCcEMsYUFBUTs7O1FBQUcsR0FBRyxFQUFFO1lBQ2QsSUFBSSxJQUFJLENBQUMsVUFBVSxFQUFFO2dCQUNuQixJQUFJLENBQUMsVUFBVSxDQUFDLElBQUksRUFBRSxDQUFDO2FBQ3hCO1FBQ0gsQ0FBQyxFQUFBO1FBQ0QsYUFBUTs7O1FBQUcsR0FBRyxFQUFFO1lBQ2QsSUFBSSxJQUFJLENBQUMsVUFBVSxFQUFFO2dCQUNuQixJQUFJLENBQUMsVUFBVSxDQUFDLElBQUksRUFBRSxDQUFDO2FBQ3hCO1FBQ0gsQ0FBQyxFQUFBO1FBdkJDLElBQUksQ0FBQyxjQUFjLEdBQUcsSUFBSSxDQUFDLGFBQWEsQ0FBQyxhQUFhLEtBQUssU0FBUyxDQUFDLENBQUMsQ0FBQyxJQUFJLENBQUMsYUFBYSxDQUFDLGFBQWEsQ0FBQyxRQUFRLENBQUMsQ0FBQyxDQUFDLENBQUMsQ0FBQztJQUN2SCxDQUFDOzs7O0lBRUQsUUFBUTtJQUNSLENBQUM7Ozs7O0lBRUQsV0FBVyxDQUFDLE1BQXFCO1FBQy9CLElBQUksTUFBTSxDQUFDLElBQUksS0FBSyxTQUFTO2VBQ3hCLENBQUMsTUFBTSxDQUFDLElBQUksQ0FBQyxZQUFZLEtBQUssTUFBTSxDQUFDLElBQUksQ0FBQyxhQUFhLENBQUMsRUFBRTtZQUM3RCxJQUFJLENBQUMsZ0JBQWdCLENBQUMsWUFBWSxFQUFFLENBQUM7U0FDdEM7SUFFSCxDQUFDOzs7WUFsQ0YsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxrQkFBa0I7Z0JBQzVCLGtvQ0FBcUM7Z0JBRXJDLGVBQWUsRUFBRSx1QkFBdUIsQ0FBQyxNQUFNOzthQUNoRDs7OztZQVBxRixpQkFBaUI7WUFEOUYseUJBQXlCOzs7bUJBVS9CLEtBQUs7aUJBQ0wsS0FBSzt1QkFDTCxLQUFLOzBCQUNMLEtBQUssU0FBQyxhQUFhOzhCQUNuQixLQUFLLFNBQUMsaUJBQWlCOzZCQUN2QixLQUFLLFNBQUMsZ0JBQWdCOzhCQUN0QixLQUFLLFNBQUMsaUJBQWlCO3lCQUV2QixTQUFTLFNBQUMsVUFBVSxFQUFFLEVBQUUsTUFBTSxFQUFFLEtBQUssRUFBRTs7OztJQVJ4Qyw4QkFBbUI7O0lBQ25CLDRCQUFvQjs7SUFDcEIsa0NBQTBCOztJQUMxQixxQ0FBMEM7O0lBQzFDLHlDQUErQzs7SUFDL0Msd0NBQWtEOztJQUNsRCx5Q0FBa0Q7O0lBRWxELG9DQUFxRDs7SUFFckQsd0NBQXFDOztJQUNyQyw0Q0FBb0M7O0lBa0JwQyxrQ0FJQzs7SUFDRCxrQ0FJQzs7Ozs7SUF6QlcsMENBQTJDOzs7OztJQUNyRCx1Q0FBZ0QiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBOR19WQUxVRV9BQ0NFU1NPUiB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgUmVxdWlyZWRGb3JtYXQgfSBmcm9tICcuLy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi9zZXJ2aWNlcy9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgQ29tcG9uZW50LCBPbkluaXQsIElucHV0LCBPbkNoYW5nZXMsIFNpbXBsZUNoYW5nZXMsIENoYW5nZURldGVjdGlvblN0cmF0ZWd5LCBDaGFuZ2VEZXRlY3RvclJlZiwgVmlld0NoaWxkLCBFbGVtZW50UmVmIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IE1hdFRvb2x0aXAgfSBmcm9tICdAYW5ndWxhci9tYXRlcmlhbCc7XHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLWNsYWltcy1sYWJlbCcsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL2xhYmVsLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9sYWJlbC5jb21wb25lbnQuc2NzcyddLFxyXG4gIGNoYW5nZURldGVjdGlvbjogQ2hhbmdlRGV0ZWN0aW9uU3RyYXRlZ3kuT25QdXNoXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBMYWJlbENvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCwgT25DaGFuZ2VzIHtcclxuICBASW5wdXQoKSB0ZXh0ID0gJyc7XHJcbiAgQElucHV0KCkgaWQ6IHN0cmluZztcclxuICBASW5wdXQoKSByZXF1aXJlZCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgnaW5mb3Rvb2x0aXAnKSBpbmZvVG9vbFRpcCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgnaW5mb3Rvb2x0aXB0ZXh0JykgaW5mb1Rvb2xUaXBUZXh0ID0gJyc7XHJcbiAgQElucHV0KCdpbmZvdG9vbHRpcHBvcycpIGluZm9Ub29sVGlwUG9zID0gJ3JpZ2h0JztcclxuICBASW5wdXQoJ3Nob3dpbmZvdG9vbHRpcCcpIHNob3dJbmZvVG9vbFRpcCA9IGZhbHNlO1xyXG5cclxuICBAVmlld0NoaWxkKCd0b29sdGlwMScsIHsgc3RhdGljOiBmYWxzZSB9KSBtYXRUb29sdGlwO1xyXG5cclxuICByZXF1aXJlZEZvcm1hdCA9IFJlcXVpcmVkRm9ybWF0LlNUQVI7XHJcbiAgcmVxdWlyZWRGb3JtYXRMaXN0ID0gUmVxdWlyZWRGb3JtYXQ7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgY2hhbmdlRGV0ZWNvclJlZjogQ2hhbmdlRGV0ZWN0b3JSZWYsXHJcbiAgICBwcml2YXRlIGNvbmZpZ1NlcnZpY2U6IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UpIHtcclxuICAgIHRoaXMucmVxdWlyZWRGb3JtYXQgPSB0aGlzLmNvbmZpZ1NlcnZpY2UuY29uZmlnc2VydmljZSAhPT0gdW5kZWZpbmVkID8gdGhpcy5jb25maWdTZXJ2aWNlLmNvbmZpZ3NlcnZpY2UuUkVRVUlSRUQgOiAwO1xyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgfVxyXG5cclxuICBuZ09uQ2hhbmdlcyhjaGFuZ2U6IFNpbXBsZUNoYW5nZXMpIHtcclxuICAgIGlmIChjaGFuZ2UudGV4dCAhPT0gdW5kZWZpbmVkXHJcbiAgICAgICYmIChjaGFuZ2UudGV4dC5jdXJyZW50VmFsdWUgIT09IGNoYW5nZS50ZXh0LnByZXZpb3VzVmFsdWUpKSB7XHJcbiAgICAgIHRoaXMuY2hhbmdlRGV0ZWNvclJlZi5tYXJrRm9yQ2hlY2soKTtcclxuICAgIH1cclxuXHJcbiAgfVxyXG5cclxuICBpbmZvSGlkZSA9ICgpID0+IHtcclxuICAgIGlmICh0aGlzLm1hdFRvb2x0aXApIHtcclxuICAgICAgdGhpcy5tYXRUb29sdGlwLmhpZGUoKTtcclxuICAgIH1cclxuICB9XHJcbiAgaW5mb1Nob3cgPSAoKSA9PiB7XHJcbiAgICBpZiAodGhpcy5tYXRUb29sdGlwKSB7XHJcbiAgICAgIHRoaXMubWF0VG9vbHRpcC5zaG93KCk7XHJcbiAgICB9XHJcbiAgfVxyXG59XHJcbiJdfQ==