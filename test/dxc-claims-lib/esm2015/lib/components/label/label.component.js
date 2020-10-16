/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/label/label.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { RequiredFormat } from './../../models/startup/configuration.model';
import { ConfigurationsetupService } from './../../services/startup/configurationsetup.service';
import { Component, Input, ChangeDetectionStrategy, ChangeDetectorRef } from '@angular/core';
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
        this.requiredFormat = RequiredFormat.STAR;
        this.requiredFormatList = RequiredFormat;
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
                template: "<label id=\"cl_{{id}}\" for=\"{{text}}\" class=\"control-label text-decoration\" matTooltip=\"{{text}}\"\r\n  attr.aria-label=\"{{text}}\" [class.borderlineformat]=\"required &&\r\nrequiredFormat === requiredFormatList.BORDER\" [class.underlineformat]=\"required &&\r\nrequiredFormat === requiredFormatList.UNDERLINE\">{{text}}</label>\r\n<span class=\"required\" *ngIf=\"required && requiredFormat === requiredFormatList.STAR\">*</span>\r\n",
                changeDetection: ChangeDetectionStrategy.OnPush,
                styles: [".text-decoration{overflow:hidden;white-space:nowrap;text-overflow:ellipsis}.underlineformat{text-decoration:underline;font-weight:800}.borderlineformat{border-left:5px solid red}.required{vertical-align:top;color:red;font-size:100%;font-weight:700}"]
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
    required: [{ type: Input }]
};
if (false) {
    /** @type {?} */
    LabelComponent.prototype.text;
    /** @type {?} */
    LabelComponent.prototype.id;
    /** @type {?} */
    LabelComponent.prototype.required;
    /** @type {?} */
    LabelComponent.prototype.requiredFormat;
    /** @type {?} */
    LabelComponent.prototype.requiredFormatList;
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibGFiZWwuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9sYWJlbC9sYWJlbC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0sNENBQTRDLENBQUM7QUFDNUUsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0scURBQXFELENBQUM7QUFDaEcsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQTRCLHVCQUF1QixFQUFFLGlCQUFpQixFQUFFLE1BQU0sZUFBZSxDQUFDO0FBUS9ILE1BQU0sT0FBTyxjQUFjOzs7OztJQVF6QixZQUFvQixnQkFBbUMsRUFBVSxhQUF3QztRQUFyRixxQkFBZ0IsR0FBaEIsZ0JBQWdCLENBQW1CO1FBQVUsa0JBQWEsR0FBYixhQUFhLENBQTJCO1FBUGhHLFNBQUksR0FBRyxFQUFFLENBQUM7UUFFVixhQUFRLEdBQUcsS0FBSyxDQUFDO1FBRTFCLG1CQUFjLEdBQUcsY0FBYyxDQUFDLElBQUksQ0FBQztRQUNyQyx1QkFBa0IsR0FBRyxjQUFjLENBQUM7UUFHbEMsSUFBSSxDQUFDLGNBQWMsR0FBSSxJQUFJLENBQUMsYUFBYSxDQUFDLGFBQWEsS0FBSyxTQUFTLENBQUMsQ0FBQyxDQUFDLElBQUksQ0FBQyxhQUFhLENBQUMsYUFBYSxDQUFDLFFBQVEsQ0FBQyxDQUFDLENBQUMsQ0FBQyxDQUFDO0lBQ3hILENBQUM7Ozs7SUFFRCxRQUFRO0lBQ1IsQ0FBQzs7Ozs7SUFFRCxXQUFXLENBQUMsTUFBcUI7UUFDL0IsSUFBSSxNQUFNLENBQUMsSUFBSSxLQUFLLFNBQVM7ZUFDeEIsQ0FBQyxNQUFNLENBQUMsSUFBSSxDQUFDLFlBQVksS0FBSyxNQUFNLENBQUMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxFQUFFO1lBQzdELElBQUksQ0FBQyxnQkFBZ0IsQ0FBQyxZQUFZLEVBQUUsQ0FBQztTQUN0QztJQUNILENBQUM7OztZQTFCRixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLGtCQUFrQjtnQkFDNUIscWNBQXFDO2dCQUVyQyxlQUFlLEVBQUUsdUJBQXVCLENBQUMsTUFBTTs7YUFDaEQ7Ozs7WUFQcUYsaUJBQWlCO1lBRDlGLHlCQUF5Qjs7O21CQVUvQixLQUFLO2lCQUNMLEtBQUs7dUJBQ0wsS0FBSzs7OztJQUZOLDhCQUFtQjs7SUFDbkIsNEJBQW9COztJQUNwQixrQ0FBMEI7O0lBRTFCLHdDQUFxQzs7SUFDckMsNENBQW9DOzs7OztJQUV4QiwwQ0FBMkM7Ozs7O0lBQUUsdUNBQWdEIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgUmVxdWlyZWRGb3JtYXQgfSBmcm9tICcuLy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi9zZXJ2aWNlcy9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgQ29tcG9uZW50LCBPbkluaXQsIElucHV0LCBPbkNoYW5nZXMsIFNpbXBsZUNoYW5nZXMsIENoYW5nZURldGVjdGlvblN0cmF0ZWd5LCBDaGFuZ2VEZXRlY3RvclJlZiB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtY2xhaW1zLWxhYmVsJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vbGFiZWwuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2xhYmVsLmNvbXBvbmVudC5zY3NzJ10sXHJcbiAgY2hhbmdlRGV0ZWN0aW9uOiBDaGFuZ2VEZXRlY3Rpb25TdHJhdGVneS5PblB1c2hcclxufSlcclxuZXhwb3J0IGNsYXNzIExhYmVsQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0LCBPbkNoYW5nZXMge1xyXG4gIEBJbnB1dCgpIHRleHQgPSAnJztcclxuICBASW5wdXQoKSBpZDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHJlcXVpcmVkID0gZmFsc2U7XHJcblxyXG4gIHJlcXVpcmVkRm9ybWF0ID0gUmVxdWlyZWRGb3JtYXQuU1RBUjtcclxuICByZXF1aXJlZEZvcm1hdExpc3QgPSBSZXF1aXJlZEZvcm1hdDtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBjaGFuZ2VEZXRlY29yUmVmOiBDaGFuZ2VEZXRlY3RvclJlZiwgcHJpdmF0ZSBjb25maWdTZXJ2aWNlOiBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlKSB7XHJcbiAgICB0aGlzLnJlcXVpcmVkRm9ybWF0ID0gIHRoaXMuY29uZmlnU2VydmljZS5jb25maWdzZXJ2aWNlICE9PSB1bmRlZmluZWQgPyB0aGlzLmNvbmZpZ1NlcnZpY2UuY29uZmlnc2VydmljZS5SRVFVSVJFRCA6IDA7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICB9XHJcblxyXG4gIG5nT25DaGFuZ2VzKGNoYW5nZTogU2ltcGxlQ2hhbmdlcykge1xyXG4gICAgaWYgKGNoYW5nZS50ZXh0ICE9PSB1bmRlZmluZWRcclxuICAgICAgJiYgKGNoYW5nZS50ZXh0LmN1cnJlbnRWYWx1ZSAhPT0gY2hhbmdlLnRleHQucHJldmlvdXNWYWx1ZSkpIHtcclxuICAgICAgdGhpcy5jaGFuZ2VEZXRlY29yUmVmLm1hcmtGb3JDaGVjaygpO1xyXG4gICAgfVxyXG4gIH1cclxufVxyXG4iXX0=