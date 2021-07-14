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
                selector: 'assureclaims-common-label',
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibGFiZWwuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vYXNzdXJlY2xhaW1zLWNvbW1vbi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2xhYmVsL2xhYmVsLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxjQUFjLEVBQUUsTUFBTSw0Q0FBNEMsQ0FBQztBQUM1RSxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSxxREFBcUQsQ0FBQztBQUNoRyxPQUFPLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBNEIsdUJBQXVCLEVBQUUsaUJBQWlCLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFRL0gsTUFBTSxPQUFPLGNBQWM7Ozs7O0lBUXpCLFlBQW9CLGdCQUFtQyxFQUFVLGFBQXdDO1FBQXJGLHFCQUFnQixHQUFoQixnQkFBZ0IsQ0FBbUI7UUFBVSxrQkFBYSxHQUFiLGFBQWEsQ0FBMkI7UUFQaEcsU0FBSSxHQUFHLEVBQUUsQ0FBQztRQUVWLGFBQVEsR0FBRyxLQUFLLENBQUM7UUFFMUIsbUJBQWMsR0FBRyxjQUFjLENBQUMsSUFBSSxDQUFDO1FBQ3JDLHVCQUFrQixHQUFHLGNBQWMsQ0FBQztRQUdsQyxJQUFJLENBQUMsY0FBYyxHQUFJLElBQUksQ0FBQyxhQUFhLENBQUMsYUFBYSxLQUFLLFNBQVMsQ0FBQyxDQUFDLENBQUMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxhQUFhLENBQUMsUUFBUSxDQUFDLENBQUMsQ0FBQyxDQUFDLENBQUM7SUFDeEgsQ0FBQzs7OztJQUVELFFBQVE7SUFDUixDQUFDOzs7OztJQUVELFdBQVcsQ0FBQyxNQUFxQjtRQUMvQixJQUFJLE1BQU0sQ0FBQyxJQUFJLEtBQUssU0FBUztlQUN4QixDQUFDLE1BQU0sQ0FBQyxJQUFJLENBQUMsWUFBWSxLQUFLLE1BQU0sQ0FBQyxJQUFJLENBQUMsYUFBYSxDQUFDLEVBQUU7WUFDN0QsSUFBSSxDQUFDLGdCQUFnQixDQUFDLFlBQVksRUFBRSxDQUFDO1NBQ3RDO0lBQ0gsQ0FBQzs7O1lBMUJGLFNBQVMsU0FBQztnQkFDVCxRQUFRLEVBQUUsMkJBQTJCO2dCQUNyQyxxY0FBcUM7Z0JBRXJDLGVBQWUsRUFBRSx1QkFBdUIsQ0FBQyxNQUFNOzthQUNoRDs7OztZQVBxRixpQkFBaUI7WUFEOUYseUJBQXlCOzs7bUJBVS9CLEtBQUs7aUJBQ0wsS0FBSzt1QkFDTCxLQUFLOzs7O0lBRk4sOEJBQW1COztJQUNuQiw0QkFBb0I7O0lBQ3BCLGtDQUEwQjs7SUFFMUIsd0NBQXFDOztJQUNyQyw0Q0FBb0M7Ozs7O0lBRXhCLDBDQUEyQzs7Ozs7SUFBRSx1Q0FBZ0QiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBSZXF1aXJlZEZvcm1hdCB9IGZyb20gJy4vLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLy4uLy4uL3NlcnZpY2VzL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIE9uQ2hhbmdlcywgU2ltcGxlQ2hhbmdlcywgQ2hhbmdlRGV0ZWN0aW9uU3RyYXRlZ3ksIENoYW5nZURldGVjdG9yUmVmIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2Fzc3VyZWNsYWltcy1jb21tb24tbGFiZWwnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9sYWJlbC5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vbGFiZWwuY29tcG9uZW50LnNjc3MnXSxcclxuICBjaGFuZ2VEZXRlY3Rpb246IENoYW5nZURldGVjdGlvblN0cmF0ZWd5Lk9uUHVzaFxyXG59KVxyXG5leHBvcnQgY2xhc3MgTGFiZWxDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQsIE9uQ2hhbmdlcyB7XHJcbiAgQElucHV0KCkgdGV4dCA9ICcnO1xyXG4gIEBJbnB1dCgpIGlkOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcmVxdWlyZWQgPSBmYWxzZTtcclxuXHJcbiAgcmVxdWlyZWRGb3JtYXQgPSBSZXF1aXJlZEZvcm1hdC5TVEFSO1xyXG4gIHJlcXVpcmVkRm9ybWF0TGlzdCA9IFJlcXVpcmVkRm9ybWF0O1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGNoYW5nZURldGVjb3JSZWY6IENoYW5nZURldGVjdG9yUmVmLCBwcml2YXRlIGNvbmZpZ1NlcnZpY2U6IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UpIHtcclxuICAgIHRoaXMucmVxdWlyZWRGb3JtYXQgPSAgdGhpcy5jb25maWdTZXJ2aWNlLmNvbmZpZ3NlcnZpY2UgIT09IHVuZGVmaW5lZCA/IHRoaXMuY29uZmlnU2VydmljZS5jb25maWdzZXJ2aWNlLlJFUVVJUkVEIDogMDtcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gIH1cclxuXHJcbiAgbmdPbkNoYW5nZXMoY2hhbmdlOiBTaW1wbGVDaGFuZ2VzKSB7XHJcbiAgICBpZiAoY2hhbmdlLnRleHQgIT09IHVuZGVmaW5lZFxyXG4gICAgICAmJiAoY2hhbmdlLnRleHQuY3VycmVudFZhbHVlICE9PSBjaGFuZ2UudGV4dC5wcmV2aW91c1ZhbHVlKSkge1xyXG4gICAgICB0aGlzLmNoYW5nZURldGVjb3JSZWYubWFya0ZvckNoZWNrKCk7XHJcbiAgICB9XHJcbiAgfVxyXG59XHJcbiJdfQ==