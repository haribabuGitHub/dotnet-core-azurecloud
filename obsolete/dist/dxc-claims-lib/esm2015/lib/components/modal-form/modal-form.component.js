/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/modal-form/modal-form.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, ContentChild, Input } from '@angular/core';
import { ControlContainer, FormGroup } from '@angular/forms';
export class ModalFormComponent {
    constructor() { }
    /**
     * @return {?}
     */
    ngOnInit() {
    }
}
ModalFormComponent.decorators = [
    { type: Component, args: [{
                selector: 'modal-form',
                template: `
   <form id="frmData" name="frmData" aria-describedby="header1"
  [formGroup]="claimsForm" style="height: 100%;"
    [attr.claimsFormDirty]="claimsForm.dirty">
    <ng-content></ng-content>
</form>
  `
            }] }
];
/** @nocollapse */
ModalFormComponent.ctorParameters = () => [];
ModalFormComponent.propDecorators = {
    claimsForm: [{ type: Input, args: ['formName',] }],
    formGroup: [{ type: ContentChild, args: [ControlContainer, { static: true },] }]
};
if (false) {
    /** @type {?} */
    ModalFormComponent.prototype.claimsForm;
    /** @type {?} */
    ModalFormComponent.prototype.formGroup;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibW9kYWwtZm9ybS5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL21vZGFsLWZvcm0vbW9kYWwtZm9ybS5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFFLFlBQVksRUFBNEIsS0FBSyxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQ3pGLE9BQU8sRUFBRSxnQkFBZ0IsRUFBRSxTQUFTLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQTtBQVk1RCxNQUFNLE9BQU8sa0JBQWtCO0lBSTdCLGdCQUFnQixDQUFDOzs7O0lBRWpCLFFBQVE7SUFDUixDQUFDOzs7WUFqQkYsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxZQUFZO2dCQUN0QixRQUFRLEVBQUU7Ozs7OztHQU1UO2FBQ0Y7Ozs7O3lCQUVFLEtBQUssU0FBQyxVQUFVO3dCQUNoQixZQUFZLFNBQUMsZ0JBQWdCLEVBQUUsRUFBRSxNQUFNLEVBQUUsSUFBSSxFQUFFOzs7O0lBRGhELHdDQUF5Qzs7SUFDekMsdUNBQXVFIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29tcG9uZW50LCBDb250ZW50Q2hpbGQsIE9uSW5pdCwgQWZ0ZXJDb250ZW50SW5pdCwgSW5wdXQgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgQ29udHJvbENvbnRhaW5lciwgRm9ybUdyb3VwIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnXHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ21vZGFsLWZvcm0nLFxyXG4gIHRlbXBsYXRlOiBgXHJcbiAgIDxmb3JtIGlkPVwiZnJtRGF0YVwiIG5hbWU9XCJmcm1EYXRhXCIgYXJpYS1kZXNjcmliZWRieT1cImhlYWRlcjFcIlxyXG4gIFtmb3JtR3JvdXBdPVwiY2xhaW1zRm9ybVwiIHN0eWxlPVwiaGVpZ2h0OiAxMDAlO1wiXHJcbiAgICBbYXR0ci5jbGFpbXNGb3JtRGlydHldPVwiY2xhaW1zRm9ybS5kaXJ0eVwiPlxyXG4gICAgPG5nLWNvbnRlbnQ+PC9uZy1jb250ZW50PlxyXG48L2Zvcm0+XHJcbiAgYFxyXG59KVxyXG5leHBvcnQgY2xhc3MgTW9kYWxGb3JtQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0IHtcclxuICBASW5wdXQoJ2Zvcm1OYW1lJykgY2xhaW1zRm9ybTogRm9ybUdyb3VwO1xyXG4gIEBDb250ZW50Q2hpbGQoQ29udHJvbENvbnRhaW5lciwgeyBzdGF0aWM6IHRydWUgfSkgZm9ybUdyb3VwOiBGb3JtR3JvdXA7XHJcblxyXG4gIGNvbnN0cnVjdG9yKCkgeyB9XHJcblxyXG4gIG5nT25Jbml0KCk6IHZvaWQge1xyXG4gIH1cclxuXHJcbn1cclxuIl19