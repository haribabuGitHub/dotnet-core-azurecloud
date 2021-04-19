/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/accordion/accordion.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, EventEmitter, Input, Output } from '@angular/core';
export class AccordionComponent {
    constructor() {
        this.isExpanded = false;
        this.disabled = false;
        this.onClick = new EventEmitter();
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        // this.cdr.detectChanges();
    }
    /**
     * @return {?}
     */
    ngOnChanges() {
        // this.cdr.detectChanges();
    }
    /**
     * @param {?} event
     * @return {?}
     */
    onAccordionClick(event) {
        this.onClick.emit(event);
    }
}
AccordionComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-accordion',
                template: "<dxc-accordion [iconSrc]=\"iconSrc\" [iconPosition]=\"iconPosition\" [assistiveText]=\"assistiveText\" [theme]=\"theme\"\r\n    [margin]=\"margin\" [padding]=\"padding\" [disabled]=\"disabled\" [isExpanded]=\"isExpanded\" [label]=\"label\"\r\n    id=\"{{accordionId}}\" (onClick)=\"onAccordionClick(this)\">\r\n    <ng-content></ng-content>\r\n</dxc-accordion>",
                styles: [""]
            }] }
];
/** @nocollapse */
AccordionComponent.ctorParameters = () => [];
AccordionComponent.propDecorators = {
    accordionId: [{ type: Input, args: ['id',] }],
    isExpanded: [{ type: Input, args: ['isexpanded',] }],
    label: [{ type: Input }],
    disabled: [{ type: Input }],
    margin: [{ type: Input }],
    padding: [{ type: Input }],
    theme: [{ type: Input }],
    iconSrc: [{ type: Input, args: ['iconsrc',] }],
    iconPosition: [{ type: Input, args: ['iconpostion',] }],
    assistiveText: [{ type: Input, args: ['assistivetext',] }],
    onClick: [{ type: Output }]
};
if (false) {
    /** @type {?} */
    AccordionComponent.prototype.accordionId;
    /** @type {?} */
    AccordionComponent.prototype.isExpanded;
    /** @type {?} */
    AccordionComponent.prototype.label;
    /** @type {?} */
    AccordionComponent.prototype.disabled;
    /** @type {?} */
    AccordionComponent.prototype.margin;
    /** @type {?} */
    AccordionComponent.prototype.padding;
    /** @type {?} */
    AccordionComponent.prototype.theme;
    /** @type {?} */
    AccordionComponent.prototype.iconSrc;
    /** @type {?} */
    AccordionComponent.prototype.iconPosition;
    /** @type {?} */
    AccordionComponent.prototype.assistiveText;
    /** @type {?} */
    AccordionComponent.prototype.onClick;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiYWNjb3JkaW9uLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvYWNjb3JkaW9uL2FjY29yZGlvbi5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFFLFlBQVksRUFBRSxLQUFLLEVBQXFCLE1BQU0sRUFBRSxNQUFNLGVBQWUsQ0FBQztBQU8xRixNQUFNLE9BQU8sa0JBQWtCO0lBRTdCO1FBR3FCLGVBQVUsR0FBWSxLQUFLLENBQUM7UUFFeEMsYUFBUSxHQUFZLEtBQUssQ0FBQztRQVF6QixZQUFPLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7SUFiL0MsQ0FBQzs7OztJQWVqQixRQUFRO1FBQ04sNEJBQTRCO0lBQzlCLENBQUM7Ozs7SUFFRCxXQUFXO1FBQ1QsNEJBQTRCO0lBQzlCLENBQUM7Ozs7O0lBRUQsZ0JBQWdCLENBQUMsS0FBSztRQUNwQixJQUFJLENBQUMsT0FBTyxDQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsQ0FBQztJQUMzQixDQUFDOzs7WUFoQ0YsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxzQkFBc0I7Z0JBQ2hDLG9YQUF5Qzs7YUFFMUM7Ozs7OzBCQUtFLEtBQUssU0FBQyxJQUFJO3lCQUNWLEtBQUssU0FBQyxZQUFZO29CQUNsQixLQUFLO3VCQUNMLEtBQUs7cUJBQ0wsS0FBSztzQkFDTCxLQUFLO29CQUNMLEtBQUs7c0JBQ0wsS0FBSyxTQUFDLFNBQVM7MkJBQ2YsS0FBSyxTQUFDLGFBQWE7NEJBQ25CLEtBQUssU0FBQyxlQUFlO3NCQUVyQixNQUFNOzs7O0lBWFAseUNBQWlDOztJQUNqQyx3Q0FBaUQ7O0lBQ2pELG1DQUF1Qjs7SUFDdkIsc0NBQW1DOztJQUNuQyxvQ0FBd0I7O0lBQ3hCLHFDQUF5Qjs7SUFDekIsbUNBQXVCOztJQUN2QixxQ0FBa0M7O0lBQ2xDLDBDQUEyQzs7SUFDM0MsMkNBQThDOztJQUU5QyxxQ0FBK0QiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIEV2ZW50RW1pdHRlciwgSW5wdXQsIE9uQ2hhbmdlcywgT25Jbml0LCBPdXRwdXQgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLWNsYWltcy1hY2NvcmRpb24nLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9hY2NvcmRpb24uY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2FjY29yZGlvbi5jb21wb25lbnQuc2NzcyddXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBBY2NvcmRpb25Db21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQsIE9uQ2hhbmdlcyB7XHJcblxyXG4gIGNvbnN0cnVjdG9yKCkgeyB9XHJcblxyXG4gIEBJbnB1dCgnaWQnKSBhY2NvcmRpb25JZDogc3RyaW5nO1xyXG4gIEBJbnB1dCgnaXNleHBhbmRlZCcpIGlzRXhwYW5kZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBASW5wdXQoKSBsYWJlbDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVkOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQElucHV0KCkgbWFyZ2luOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcGFkZGluZzogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHRoZW1lOiBzdHJpbmc7XHJcbiAgQElucHV0KCdpY29uc3JjJykgaWNvblNyYzogc3RyaW5nO1xyXG4gIEBJbnB1dCgnaWNvbnBvc3Rpb24nKSBpY29uUG9zaXRpb246IHN0cmluZztcclxuICBASW5wdXQoJ2Fzc2lzdGl2ZXRleHQnKSBhc3Npc3RpdmVUZXh0OiBzdHJpbmc7XHJcblxyXG4gIEBPdXRwdXQoKSBvbkNsaWNrOiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIC8vIHRoaXMuY2RyLmRldGVjdENoYW5nZXMoKTtcclxuICB9XHJcblxyXG4gIG5nT25DaGFuZ2VzKCkge1xyXG4gICAgLy8gdGhpcy5jZHIuZGV0ZWN0Q2hhbmdlcygpO1xyXG4gIH1cclxuXHJcbiAgb25BY2NvcmRpb25DbGljayhldmVudCkge1xyXG4gICAgdGhpcy5vbkNsaWNrLmVtaXQoZXZlbnQpO1xyXG4gIH1cclxuXHJcbn1cclxuIl19