/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/accordion/accordion.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, EventEmitter, Input, Output } from '@angular/core';
var AccordionComponent = /** @class */ (function () {
    function AccordionComponent() {
        this.isExpanded = false;
        this.disabled = false;
        this.onClick = new EventEmitter();
    }
    /**
     * @return {?}
     */
    AccordionComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        // this.cdr.detectChanges();
    };
    /**
     * @return {?}
     */
    AccordionComponent.prototype.ngOnChanges = /**
     * @return {?}
     */
    function () {
        // this.cdr.detectChanges();
    };
    /**
     * @param {?} event
     * @return {?}
     */
    AccordionComponent.prototype.onAccordionClick = /**
     * @param {?} event
     * @return {?}
     */
    function (event) {
        this.onClick.emit(event);
    };
    AccordionComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-claims-accordion',
                    template: "<dxc-accordion [iconSrc]=\"iconSrc\" [iconPosition]=\"iconPosition\" [assistiveText]=\"assistiveText\" [theme]=\"theme\"\r\n    [margin]=\"margin\" [padding]=\"padding\" [disabled]=\"disabled\" [isExpanded]=\"isExpanded\" [label]=\"label\"\r\n    id=\"{{accordionId}}\" (onClick)=\"onAccordionClick(this)\">\r\n    <ng-content></ng-content>\r\n</dxc-accordion>",
                    styles: [""]
                }] }
    ];
    /** @nocollapse */
    AccordionComponent.ctorParameters = function () { return []; };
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
    return AccordionComponent;
}());
export { AccordionComponent };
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiYWNjb3JkaW9uLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvYWNjb3JkaW9uL2FjY29yZGlvbi5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFFLFlBQVksRUFBRSxLQUFLLEVBQXFCLE1BQU0sRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUUxRjtJQU9FO1FBR3FCLGVBQVUsR0FBWSxLQUFLLENBQUM7UUFFeEMsYUFBUSxHQUFZLEtBQUssQ0FBQztRQVF6QixZQUFPLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7SUFiL0MsQ0FBQzs7OztJQWVqQixxQ0FBUTs7O0lBQVI7UUFDRSw0QkFBNEI7SUFDOUIsQ0FBQzs7OztJQUVELHdDQUFXOzs7SUFBWDtRQUNFLDRCQUE0QjtJQUM5QixDQUFDOzs7OztJQUVELDZDQUFnQjs7OztJQUFoQixVQUFpQixLQUFLO1FBQ3BCLElBQUksQ0FBQyxPQUFPLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxDQUFDO0lBQzNCLENBQUM7O2dCQWhDRixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLHNCQUFzQjtvQkFDaEMsb1hBQXlDOztpQkFFMUM7Ozs7OzhCQUtFLEtBQUssU0FBQyxJQUFJOzZCQUNWLEtBQUssU0FBQyxZQUFZO3dCQUNsQixLQUFLOzJCQUNMLEtBQUs7eUJBQ0wsS0FBSzswQkFDTCxLQUFLO3dCQUNMLEtBQUs7MEJBQ0wsS0FBSyxTQUFDLFNBQVM7K0JBQ2YsS0FBSyxTQUFDLGFBQWE7Z0NBQ25CLEtBQUssU0FBQyxlQUFlOzBCQUVyQixNQUFNOztJQWNULHlCQUFDO0NBQUEsQUFsQ0QsSUFrQ0M7U0E3Qlksa0JBQWtCOzs7SUFJN0IseUNBQWlDOztJQUNqQyx3Q0FBaUQ7O0lBQ2pELG1DQUF1Qjs7SUFDdkIsc0NBQW1DOztJQUNuQyxvQ0FBd0I7O0lBQ3hCLHFDQUF5Qjs7SUFDekIsbUNBQXVCOztJQUN2QixxQ0FBa0M7O0lBQ2xDLDBDQUEyQzs7SUFDM0MsMkNBQThDOztJQUU5QyxxQ0FBK0QiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIEV2ZW50RW1pdHRlciwgSW5wdXQsIE9uQ2hhbmdlcywgT25Jbml0LCBPdXRwdXQgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLWNsYWltcy1hY2NvcmRpb24nLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9hY2NvcmRpb24uY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2FjY29yZGlvbi5jb21wb25lbnQuc2NzcyddXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBBY2NvcmRpb25Db21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQsIE9uQ2hhbmdlcyB7XHJcblxyXG4gIGNvbnN0cnVjdG9yKCkgeyB9XHJcblxyXG4gIEBJbnB1dCgnaWQnKSBhY2NvcmRpb25JZDogc3RyaW5nO1xyXG4gIEBJbnB1dCgnaXNleHBhbmRlZCcpIGlzRXhwYW5kZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBASW5wdXQoKSBsYWJlbDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVkOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQElucHV0KCkgbWFyZ2luOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcGFkZGluZzogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHRoZW1lOiBzdHJpbmc7XHJcbiAgQElucHV0KCdpY29uc3JjJykgaWNvblNyYzogc3RyaW5nO1xyXG4gIEBJbnB1dCgnaWNvbnBvc3Rpb24nKSBpY29uUG9zaXRpb246IHN0cmluZztcclxuICBASW5wdXQoJ2Fzc2lzdGl2ZXRleHQnKSBhc3Npc3RpdmVUZXh0OiBzdHJpbmc7XHJcblxyXG4gIEBPdXRwdXQoKSBvbkNsaWNrOiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIC8vIHRoaXMuY2RyLmRldGVjdENoYW5nZXMoKTtcclxuICB9XHJcblxyXG4gIG5nT25DaGFuZ2VzKCkge1xyXG4gICAgLy8gdGhpcy5jZHIuZGV0ZWN0Q2hhbmdlcygpO1xyXG4gIH1cclxuXHJcbiAgb25BY2NvcmRpb25DbGljayhldmVudCkge1xyXG4gICAgdGhpcy5vbkNsaWNrLmVtaXQoZXZlbnQpO1xyXG4gIH1cclxuXHJcbn1cclxuIl19