/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/label/label.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { RequiredFormat } from './../../models/startup/configuration.model';
import { ConfigurationsetupService } from './../../services/startup/configurationsetup.service';
import { Component, Input, ChangeDetectionStrategy, ChangeDetectorRef, ViewChild } from '@angular/core';
var LabelComponent = /** @class */ (function () {
    function LabelComponent(changeDetecorRef, configService) {
        var _this = this;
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
        function () {
            if (_this.matTooltip) {
                _this.matTooltip.hide();
            }
        });
        this.infoShow = (/**
         * @return {?}
         */
        function () {
            if (_this.matTooltip) {
                _this.matTooltip.show();
            }
        });
        this.requiredFormat = this.configService.configservice !== undefined ? this.configService.configservice.REQUIRED : 0;
    }
    /**
     * @return {?}
     */
    LabelComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
    };
    /**
     * @param {?} change
     * @return {?}
     */
    LabelComponent.prototype.ngOnChanges = /**
     * @param {?} change
     * @return {?}
     */
    function (change) {
        if (change.text !== undefined
            && (change.text.currentValue !== change.text.previousValue)) {
            this.changeDetecorRef.markForCheck();
        }
    };
    LabelComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-claims-label',
                    template: "<div class=\"row ml-0 mr-0 mt-2\">\r\n  <span class=\"col-md col-sm padding-zero\">\r\n    <label id=\"cl_{{id}}\" for=\"{{text}}\" class=\"control-label text-decoration label-mx-width\" matTooltip=\"{{text}}\"\r\n      attr.aria-label=\"{{text}}\" [class.borderlineformat]=\"required && requiredFormat === requiredFormatList.BORDER\"\r\n      [class.underlineformat]=\"required && requiredFormat === requiredFormatList.UNDERLINE\">{{text}}</label>\r\n    <span class=\"col-md col-sm label-accociate padding-zero\">\r\n      <span class=\"required label-required-icon\" *ngIf=\"required && requiredFormat === requiredFormatList.STAR\">*</span>\r\n      <span class=\"label-help-container\">\r\n        <sup id=\"info_{{id}}\" class=\"icon-dxc-wrapper\" *ngIf=\"infoToolTip\" tabindex=\"0\"\r\n          [attr.aria-label]=\"infoToolTipText\" role=\"info\">\r\n          <mat-icon #tooltip1=\"matTooltip\" class=\"mat-icon material-icons infoicon label-icon\"\r\n            [matTooltip]=\"infoToolTipText\" [matTooltipPosition]=\"infoToolTipPos\">info</mat-icon>\r\n        </sup>\r\n      </span>\r\n    </span>\r\n  </span>\r\n\r\n</div>\r\n",
                    changeDetection: ChangeDetectionStrategy.OnPush,
                    styles: [".text-decoration{overflow:hidden;white-space:nowrap;text-overflow:ellipsis}.underlineformat{text-decoration:underline;font-weight:800}.borderlineformat{border-left:5px solid red}.required{vertical-align:top;color:red;font-size:100%;font-weight:700}.tooltip{vertical-align:top;font-size:100%;font-weight:700}.infoicon{font-size:17px!important;line-height:2.003}.label-mx-width{max-width:calc(100% - 30px)!important;float:left}.padding-zero{padding:0!important}.label-accociate{position:relative;float:left;margin:0!important;width:30px}.label-accociate .label-help-container,.label-accociate .label-required-icon{position:absolute!important}.label-accociate .label-required-icon{top:-4px!important;left:0!important}.label-accociate .label-help-container{left:10px!important;top:-1px!important}.label-accociate .label-icon{height:16px!important;width:16px!important}"]
                }] }
    ];
    /** @nocollapse */
    LabelComponent.ctorParameters = function () { return [
        { type: ChangeDetectorRef },
        { type: ConfigurationsetupService }
    ]; };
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
    return LabelComponent;
}());
export { LabelComponent };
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibGFiZWwuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9sYWJlbC9sYWJlbC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFDQSxPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0sNENBQTRDLENBQUM7QUFDNUUsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0scURBQXFELENBQUM7QUFDaEcsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQTRCLHVCQUF1QixFQUFFLGlCQUFpQixFQUFFLFNBQVMsRUFBYyxNQUFNLGVBQWUsQ0FBQztBQUV0SjtJQW9CRSx3QkFBb0IsZ0JBQW1DLEVBQzdDLGFBQXdDO1FBRGxELGlCQUdDO1FBSG1CLHFCQUFnQixHQUFoQixnQkFBZ0IsQ0FBbUI7UUFDN0Msa0JBQWEsR0FBYixhQUFhLENBQTJCO1FBZHpDLFNBQUksR0FBRyxFQUFFLENBQUM7UUFFVixhQUFRLEdBQUcsS0FBSyxDQUFDO1FBQ0osZ0JBQVcsR0FBRyxLQUFLLENBQUM7UUFDaEIsb0JBQWUsR0FBRyxFQUFFLENBQUM7UUFDdEIsbUJBQWMsR0FBRyxPQUFPLENBQUM7UUFDeEIsb0JBQWUsR0FBRyxLQUFLLENBQUM7UUFJbEQsbUJBQWMsR0FBRyxjQUFjLENBQUMsSUFBSSxDQUFDO1FBQ3JDLHVCQUFrQixHQUFHLGNBQWMsQ0FBQztRQWtCcEMsYUFBUTs7O1FBQUc7WUFDVCxJQUFJLEtBQUksQ0FBQyxVQUFVLEVBQUU7Z0JBQ25CLEtBQUksQ0FBQyxVQUFVLENBQUMsSUFBSSxFQUFFLENBQUM7YUFDeEI7UUFDSCxDQUFDLEVBQUE7UUFDRCxhQUFROzs7UUFBRztZQUNULElBQUksS0FBSSxDQUFDLFVBQVUsRUFBRTtnQkFDbkIsS0FBSSxDQUFDLFVBQVUsQ0FBQyxJQUFJLEVBQUUsQ0FBQzthQUN4QjtRQUNILENBQUMsRUFBQTtRQXZCQyxJQUFJLENBQUMsY0FBYyxHQUFHLElBQUksQ0FBQyxhQUFhLENBQUMsYUFBYSxLQUFLLFNBQVMsQ0FBQyxDQUFDLENBQUMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxhQUFhLENBQUMsUUFBUSxDQUFDLENBQUMsQ0FBQyxDQUFDLENBQUM7SUFDdkgsQ0FBQzs7OztJQUVELGlDQUFROzs7SUFBUjtJQUNBLENBQUM7Ozs7O0lBRUQsb0NBQVc7Ozs7SUFBWCxVQUFZLE1BQXFCO1FBQy9CLElBQUksTUFBTSxDQUFDLElBQUksS0FBSyxTQUFTO2VBQ3hCLENBQUMsTUFBTSxDQUFDLElBQUksQ0FBQyxZQUFZLEtBQUssTUFBTSxDQUFDLElBQUksQ0FBQyxhQUFhLENBQUMsRUFBRTtZQUM3RCxJQUFJLENBQUMsZ0JBQWdCLENBQUMsWUFBWSxFQUFFLENBQUM7U0FDdEM7SUFFSCxDQUFDOztnQkFsQ0YsU0FBUyxTQUFDO29CQUNULFFBQVEsRUFBRSxrQkFBa0I7b0JBQzVCLGtvQ0FBcUM7b0JBRXJDLGVBQWUsRUFBRSx1QkFBdUIsQ0FBQyxNQUFNOztpQkFDaEQ7Ozs7Z0JBUHFGLGlCQUFpQjtnQkFEOUYseUJBQXlCOzs7dUJBVS9CLEtBQUs7cUJBQ0wsS0FBSzsyQkFDTCxLQUFLOzhCQUNMLEtBQUssU0FBQyxhQUFhO2tDQUNuQixLQUFLLFNBQUMsaUJBQWlCO2lDQUN2QixLQUFLLFNBQUMsZ0JBQWdCO2tDQUN0QixLQUFLLFNBQUMsaUJBQWlCOzZCQUV2QixTQUFTLFNBQUMsVUFBVSxFQUFFLEVBQUUsTUFBTSxFQUFFLEtBQUssRUFBRTs7SUErQjFDLHFCQUFDO0NBQUEsQUE5Q0QsSUE4Q0M7U0F4Q1ksY0FBYzs7O0lBQ3pCLDhCQUFtQjs7SUFDbkIsNEJBQW9COztJQUNwQixrQ0FBMEI7O0lBQzFCLHFDQUEwQzs7SUFDMUMseUNBQStDOztJQUMvQyx3Q0FBa0Q7O0lBQ2xELHlDQUFrRDs7SUFFbEQsb0NBQXFEOztJQUVyRCx3Q0FBcUM7O0lBQ3JDLDRDQUFvQzs7SUFrQnBDLGtDQUlDOztJQUNELGtDQUlDOzs7OztJQXpCVywwQ0FBMkM7Ozs7O0lBQ3JELHVDQUFnRCIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IE5HX1ZBTFVFX0FDQ0VTU09SIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBSZXF1aXJlZEZvcm1hdCB9IGZyb20gJy4vLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLy4uLy4uL3NlcnZpY2VzL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIE9uQ2hhbmdlcywgU2ltcGxlQ2hhbmdlcywgQ2hhbmdlRGV0ZWN0aW9uU3RyYXRlZ3ksIENoYW5nZURldGVjdG9yUmVmLCBWaWV3Q2hpbGQsIEVsZW1lbnRSZWYgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgTWF0VG9vbHRpcCB9IGZyb20gJ0Bhbmd1bGFyL21hdGVyaWFsJztcclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtY2xhaW1zLWxhYmVsJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vbGFiZWwuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2xhYmVsLmNvbXBvbmVudC5zY3NzJ10sXHJcbiAgY2hhbmdlRGV0ZWN0aW9uOiBDaGFuZ2VEZXRlY3Rpb25TdHJhdGVneS5PblB1c2hcclxufSlcclxuZXhwb3J0IGNsYXNzIExhYmVsQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0LCBPbkNoYW5nZXMge1xyXG4gIEBJbnB1dCgpIHRleHQgPSAnJztcclxuICBASW5wdXQoKSBpZDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHJlcXVpcmVkID0gZmFsc2U7XHJcbiAgQElucHV0KCdpbmZvdG9vbHRpcCcpIGluZm9Ub29sVGlwID0gZmFsc2U7XHJcbiAgQElucHV0KCdpbmZvdG9vbHRpcHRleHQnKSBpbmZvVG9vbFRpcFRleHQgPSAnJztcclxuICBASW5wdXQoJ2luZm90b29sdGlwcG9zJykgaW5mb1Rvb2xUaXBQb3MgPSAncmlnaHQnO1xyXG4gIEBJbnB1dCgnc2hvd2luZm90b29sdGlwJykgc2hvd0luZm9Ub29sVGlwID0gZmFsc2U7XHJcblxyXG4gIEBWaWV3Q2hpbGQoJ3Rvb2x0aXAxJywgeyBzdGF0aWM6IGZhbHNlIH0pIG1hdFRvb2x0aXA7XHJcblxyXG4gIHJlcXVpcmVkRm9ybWF0ID0gUmVxdWlyZWRGb3JtYXQuU1RBUjtcclxuICByZXF1aXJlZEZvcm1hdExpc3QgPSBSZXF1aXJlZEZvcm1hdDtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBjaGFuZ2VEZXRlY29yUmVmOiBDaGFuZ2VEZXRlY3RvclJlZixcclxuICAgIHByaXZhdGUgY29uZmlnU2VydmljZTogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSkge1xyXG4gICAgdGhpcy5yZXF1aXJlZEZvcm1hdCA9IHRoaXMuY29uZmlnU2VydmljZS5jb25maWdzZXJ2aWNlICE9PSB1bmRlZmluZWQgPyB0aGlzLmNvbmZpZ1NlcnZpY2UuY29uZmlnc2VydmljZS5SRVFVSVJFRCA6IDA7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICB9XHJcblxyXG4gIG5nT25DaGFuZ2VzKGNoYW5nZTogU2ltcGxlQ2hhbmdlcykge1xyXG4gICAgaWYgKGNoYW5nZS50ZXh0ICE9PSB1bmRlZmluZWRcclxuICAgICAgJiYgKGNoYW5nZS50ZXh0LmN1cnJlbnRWYWx1ZSAhPT0gY2hhbmdlLnRleHQucHJldmlvdXNWYWx1ZSkpIHtcclxuICAgICAgdGhpcy5jaGFuZ2VEZXRlY29yUmVmLm1hcmtGb3JDaGVjaygpO1xyXG4gICAgfVxyXG5cclxuICB9XHJcblxyXG4gIGluZm9IaWRlID0gKCkgPT4ge1xyXG4gICAgaWYgKHRoaXMubWF0VG9vbHRpcCkge1xyXG4gICAgICB0aGlzLm1hdFRvb2x0aXAuaGlkZSgpO1xyXG4gICAgfVxyXG4gIH1cclxuICBpbmZvU2hvdyA9ICgpID0+IHtcclxuICAgIGlmICh0aGlzLm1hdFRvb2x0aXApIHtcclxuICAgICAgdGhpcy5tYXRUb29sdGlwLnNob3coKTtcclxuICAgIH1cclxuICB9XHJcbn1cclxuIl19