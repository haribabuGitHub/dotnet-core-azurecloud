/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/label/label.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, ChangeDetectionStrategy, ChangeDetectorRef } from '@angular/core';
export class LabelComponent {
    /**
     * @param {?} changeDetecorRef
     */
    constructor(changeDetecorRef) {
        this.changeDetecorRef = changeDetecorRef;
        this.text = '';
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
                template: "<label for=\"{{text}}\" class=\"control-label text-decoration\" matTooltip=\"{{text}}\" attr.aria-label=\"{{text}}\">{{text}}</label>\r\n",
                changeDetection: ChangeDetectionStrategy.OnPush,
                styles: [".text-decoration{display:inline-block;overflow:hidden;white-space:nowrap;text-overflow:ellipsis}"]
            }] }
];
/** @nocollapse */
LabelComponent.ctorParameters = () => [
    { type: ChangeDetectorRef }
];
LabelComponent.propDecorators = {
    text: [{ type: Input }]
};
if (false) {
    /** @type {?} */
    LabelComponent.prototype.text;
    /**
     * @type {?}
     * @private
     */
    LabelComponent.prototype.changeDetecorRef;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibGFiZWwuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vYXNzdXJlY2xhaW1zLWNvbW1vbi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2xhYmVsL2xhYmVsLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUE0Qix1QkFBdUIsRUFBRSxpQkFBaUIsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQVEvSCxNQUFNLE9BQU8sY0FBYzs7OztJQUV6QixZQUFvQixnQkFBbUM7UUFBbkMscUJBQWdCLEdBQWhCLGdCQUFnQixDQUFtQjtRQUQ5QyxTQUFJLEdBQUcsRUFBRSxDQUFDO0lBQ3dDLENBQUM7Ozs7SUFFNUQsUUFBUTtJQUNSLENBQUM7Ozs7O0lBRUQsV0FBVyxDQUFDLE1BQXFCO1FBQy9CLElBQUksTUFBTSxDQUFDLElBQUksS0FBSyxTQUFTO2VBQ3hCLENBQUMsTUFBTSxDQUFDLElBQUksQ0FBQyxZQUFZLEtBQUssTUFBTSxDQUFDLElBQUksQ0FBQyxhQUFhLENBQUMsRUFBRTtZQUM3RCxJQUFJLENBQUMsZ0JBQWdCLENBQUMsWUFBWSxFQUFFLENBQUM7U0FDdEM7SUFDSCxDQUFDOzs7WUFsQkYsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSwyQkFBMkI7Z0JBQ3JDLHFKQUFxQztnQkFFckMsZUFBZSxFQUFFLHVCQUF1QixDQUFDLE1BQU07O2FBQ2hEOzs7O1lBUHFGLGlCQUFpQjs7O21CQVNwRyxLQUFLOzs7O0lBQU4sOEJBQW1COzs7OztJQUNQLDBDQUEyQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgT25DaGFuZ2VzLCBTaW1wbGVDaGFuZ2VzLCBDaGFuZ2VEZXRlY3Rpb25TdHJhdGVneSwgQ2hhbmdlRGV0ZWN0b3JSZWYgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnYXNzdXJlY2xhaW1zLWNvbW1vbi1sYWJlbCcsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL2xhYmVsLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9sYWJlbC5jb21wb25lbnQuc2NzcyddLFxyXG4gIGNoYW5nZURldGVjdGlvbjogQ2hhbmdlRGV0ZWN0aW9uU3RyYXRlZ3kuT25QdXNoXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBMYWJlbENvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCwgT25DaGFuZ2VzIHtcclxuICBASW5wdXQoKSB0ZXh0ID0gJyc7XHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBjaGFuZ2VEZXRlY29yUmVmOiBDaGFuZ2VEZXRlY3RvclJlZikgeyB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gIH1cclxuXHJcbiAgbmdPbkNoYW5nZXMoY2hhbmdlOiBTaW1wbGVDaGFuZ2VzKSB7XHJcbiAgICBpZiAoY2hhbmdlLnRleHQgIT09IHVuZGVmaW5lZFxyXG4gICAgICAmJiAoY2hhbmdlLnRleHQuY3VycmVudFZhbHVlICE9PSBjaGFuZ2UudGV4dC5wcmV2aW91c1ZhbHVlKSkge1xyXG4gICAgICB0aGlzLmNoYW5nZURldGVjb3JSZWYubWFya0ZvckNoZWNrKCk7XHJcbiAgICB9XHJcbiAgfVxyXG59XHJcbiJdfQ==