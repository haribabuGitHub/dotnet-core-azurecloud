import { Component, ContentChild, Input } from '@angular/core';
import { ControlContainer, FormGroup } from '@angular/forms';
export class DxcModalFormComponent {
    constructor() { }
    ngOnInit() {
    }
}
DxcModalFormComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-modal-form',
                template: `
   <form id="frmData" name="frmData" aria-describedby="header1"
  [formGroup]="claimsForm" style="height: 100%;"
    [attr.claimsFormDirty]="claimsForm.dirty">
    <ng-content></ng-content>
</form>
  `
            },] }
];
DxcModalFormComponent.ctorParameters = () => [];
DxcModalFormComponent.propDecorators = {
    claimsForm: [{ type: Input, args: ['formName',] }],
    formGroup: [{ type: ContentChild, args: [ControlContainer, { static: true },] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLW1vZGFsLWZvcm0uY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6IkM6L1Byb2plY3QvQXNzdXJlQ2xhaW1zRGV2L0Fzc3VyZUNsYWltc0Rldi9uZ3gtYXNzdXJlYXBwL2hhbHN0YWNrLWFuZ3VsYXItbWFzdGVyL3Byb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy8iLCJzb3VyY2VzIjpbImxpYi9keGMtbW9kYWwtZm9ybS9keGMtbW9kYWwtZm9ybS5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUFFLFNBQVMsRUFBRSxZQUFZLEVBQTRCLEtBQUssRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUN6RixPQUFPLEVBQUUsZ0JBQWdCLEVBQUUsU0FBUyxFQUFFLE1BQU0sZ0JBQWdCLENBQUE7QUFZNUQsTUFBTSxPQUFPLHFCQUFxQjtJQUloQyxnQkFBZ0IsQ0FBQztJQUVqQixRQUFRO0lBQ1IsQ0FBQzs7O1lBakJGLFNBQVMsU0FBQztnQkFDVCxRQUFRLEVBQUUsZ0JBQWdCO2dCQUMxQixRQUFRLEVBQUU7Ozs7OztHQU1UO2FBQ0Y7Ozs7eUJBRUUsS0FBSyxTQUFDLFVBQVU7d0JBQ2hCLFlBQVksU0FBQyxnQkFBZ0IsRUFBRSxFQUFFLE1BQU0sRUFBRSxJQUFJLEVBQUUiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIENvbnRlbnRDaGlsZCwgT25Jbml0LCBBZnRlckNvbnRlbnRJbml0LCBJbnB1dCB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBDb250cm9sQ29udGFpbmVyLCBGb3JtR3JvdXAgfSBmcm9tICdAYW5ndWxhci9mb3JtcydcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLW1vZGFsLWZvcm0nLFxyXG4gIHRlbXBsYXRlOiBgXHJcbiAgIDxmb3JtIGlkPVwiZnJtRGF0YVwiIG5hbWU9XCJmcm1EYXRhXCIgYXJpYS1kZXNjcmliZWRieT1cImhlYWRlcjFcIlxyXG4gIFtmb3JtR3JvdXBdPVwiY2xhaW1zRm9ybVwiIHN0eWxlPVwiaGVpZ2h0OiAxMDAlO1wiXHJcbiAgICBbYXR0ci5jbGFpbXNGb3JtRGlydHldPVwiY2xhaW1zRm9ybS5kaXJ0eVwiPlxyXG4gICAgPG5nLWNvbnRlbnQ+PC9uZy1jb250ZW50PlxyXG48L2Zvcm0+XHJcbiAgYFxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjTW9kYWxGb3JtQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0IHtcclxuICBASW5wdXQoJ2Zvcm1OYW1lJykgY2xhaW1zRm9ybTogRm9ybUdyb3VwO1xyXG4gIEBDb250ZW50Q2hpbGQoQ29udHJvbENvbnRhaW5lciwgeyBzdGF0aWM6IHRydWUgfSkgZm9ybUdyb3VwOiBGb3JtR3JvdXA7XHJcblxyXG4gIGNvbnN0cnVjdG9yKCkgeyB9XHJcblxyXG4gIG5nT25Jbml0KCk6IHZvaWQge1xyXG4gIH1cclxuXHJcbn1cclxuIl19